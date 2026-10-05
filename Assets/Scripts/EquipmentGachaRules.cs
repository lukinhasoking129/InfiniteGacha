using System;
using System.Collections.Generic;

public enum EquipmentKind { Weapon, Armor }
public enum EquipmentRank { F, E, D, C, B, A, S, Z }
public enum EquipmentRankModifier { Minus = -1, Standard = 0, Plus = 1, PlusPlus = 2 }

[Serializable]
public sealed class EquipmentInstance
{
    public string instanceId;
    public string displayName;
    public EquipmentKind kind;
    public HeroWeapon weapon;
    public HeroArmor armor;
    // starGrade existed before equipment ranks. It remains serialized only so
    // old saves can be converted without losing their items.
    public int starGrade = 1;
    public int rankVersion;
    public EquipmentRank rank;
    public EquipmentRankModifier rankModifier;
    public int enhancementLevel;
    public int strengthBonus;
    public int intelligenceBonus;
    public int resistanceBonus;
    public int agilityBonus;
    public int appearanceSeed;
    public int compositionVersion;
    public string origin;
    public string material;
    public string condition;
    public string appearance;
    public string description;
    public string specialEffectId;
    public string specialEffectName;
    public string specialEffectDescription;
    public int specialEffectPower;
    // Personal equipment may only be wielded by its bonded hero until the bond
    // is explicitly removed. It remains in the shared inventory and save.
    public string personalHeroId;
    // Physical state persists between missions. Zeroed legacy values are
    // initialized during migration instead of being interpreted as broken.
    public int conditionVersion;
    public int durability;
    public int maxDurability;
    public int sharpness = 100;
    public int rust;

    public string RankLabel => EquipmentGachaRules.RankLabel(this);
}

/// <summary>
/// Deterministic equipment altar. It owns gold costs, rarity, persistent items
/// and unique assignment, while Unity only presents the resulting inventory.
/// </summary>
public static class EquipmentGachaRules
{
    public static int CostPerPull => BalanceCatalog.Economy.equipmentSummonGoldCost;
    // Equipment is intentionally harsher than hero summoning: ordinary pulls
    // mostly produce serviceable low-rank gear and exceptional pieces remain
    // memorable. The pity protects extreme bad luck without flooding B+ gear.
    public static int HighRankPity => BalanceCatalog.Economy.equipmentHighRankPity;
    public static int EpicPity => HighRankPity;
    public static EquipmentRank MaxGachaRank => (EquipmentRank)BalanceCatalog.Economy.equipmentMaxGachaRank;

    public static bool Pull(GameSaveData save, int count, out List<EquipmentInstance> results, out string message, bool compose = false)
    {
        results = new List<EquipmentInstance>();
        if (save == null || count <= 0) { message = "Invocação de equipamento inválida."; return false; }
        int cost = CostPerPull * count;
        if (save.gold < cost) { message = "Ouro insuficiente: são necessários " + cost + "."; return false; }
        EnsureCollections(save);
        int seed = save.equipmentRandomState != 0 ? save.equipmentRandomState : unchecked(save.randomState ^ 0x5EED71A3);
        var random = new DeterministicRandom(seed);
        bool rolledEOrBetter = false;
        for (int i = 0; i < count; i++)
        {
            EquipmentRank minimumRank = count >= 10 && i == count - 1 && !rolledEOrBetter ? EquipmentRank.E : EquipmentRank.F;
            if (save.equipmentPullsSinceEpic + 1 >= HighRankPity && minimumRank < EquipmentRank.B) minimumRank = EquipmentRank.B;
            EquipmentRank rank = RollRank(random, minimumRank);
            EquipmentRankModifier modifier = RollModifier(random);
            EquipmentInstance item = CreateItem(random, save.totalEquipmentPulls + i + 1, rank, modifier);
            if (compose) ComposedKeepsakeRules.InstallEquipment(item,save);
            results.Add(item);
            save.equipmentInventory.Add(item);
            rolledEOrBetter |= rank >= EquipmentRank.E;
            save.equipmentPullsSinceEpic = rank >= EquipmentRank.B ? 0 : save.equipmentPullsSinceEpic + 1;
        }
        save.gold -= cost;
        save.totalEquipmentPulls += results.Count;
        save.equipmentRandomState = random.State;
        save.recentEquipmentIds.Clear();
        foreach (EquipmentInstance item in results) save.recentEquipmentIds.Add(item.instanceId);
        message = "O Altar materializou " + results.Count + " equipamento(s). Ouro -" + cost + ".";
        return true;
    }

    public static bool Equip(GameSaveData save, string heroId, string equipmentId, out string message)
    {
        EquipmentInstance item = Find(save, equipmentId);
        return Equip(save, heroId, equipmentId,
            item != null && item.kind == EquipmentKind.Armor ? EquipmentSlot.Armor : EquipmentSlot.MainHand, out message);
    }

    public static bool Equip(GameSaveData save, string heroId, string equipmentId, EquipmentSlot slot, out string message)
    {
        HeroInstance hero = FindHero(save, heroId);
        EquipmentInstance item = Find(save, equipmentId);
        if (save == null || save.activeMission != null) { message = "Conclua a expedição antes de trocar equipamentos."; return false; }
        if (hero == null || !hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        if (item == null) { message = "Equipamento não encontrado no inventário."; return false; }
        if (!string.IsNullOrEmpty(item.personalHeroId) && item.personalHeroId != hero.instanceId)
        {
            HeroInstance owner = FindHero(save, item.personalHeroId);
            message = item.displayName + " é equipamento pessoal de " + (owner == null ? "outro herói" : owner.displayName) + ".";
            return false;
        }
        foreach (HeroInstance other in save.heroes)
        {
            if (other == null || other == hero) continue;
            if (other.equippedMainHandId == item.instanceId || other.equippedWeaponId == item.instanceId ||
                other.equippedOffHandId == item.instanceId || other.equippedArmorId == item.instanceId ||
                other.storedSecondaryWeaponId == item.instanceId)
            { message = item.displayName + " já está equipado por " + other.displayName + "."; return false; }
        }
        if (item.kind == EquipmentKind.Armor)
        {
            if (slot != EquipmentSlot.Armor) { message = "Armaduras só podem ocupar o slot de armadura."; return false; }
            hero.equippedArmorId = item.instanceId;
        }
        else
        {
            if (slot == EquipmentSlot.Armor) { message = "Escolha um slot de arma."; return false; }
            if (slot == EquipmentSlot.StoredSecondary && !CanStoreAsSecondary(item.weapon))
            {
                message = GameText.Get("equipment79.notStorable", GameText.Arg("weapon", CampaignRules.WeaponName(item.weapon)));
                return false;
            }
            if (item.weapon == HeroWeapon.Shield && slot != EquipmentSlot.OffHand)
            { message = "Escudos ocupam o slot SECUNDÁRIA."; return false; }
            WeaponHandedness hands = Handedness(item.weapon);
            if (slot == EquipmentSlot.OffHand && hands != WeaponHandedness.OneHanded)
            { message = CampaignRules.WeaponName(item.weapon) + " não pode ser usada na mão secundária."; return false; }
            EquipmentInstance main = Find(save, hero.equippedMainHandId);
            if (slot == EquipmentSlot.OffHand && main != null &&
                (Handedness(main.weapon) == WeaponHandedness.TwoHanded ||
                 Handedness(main.weapon) == WeaponHandedness.Versatile && hero.weaponGripMode == WeaponGripMode.TwoHanded))
            { message = "A arma principal está sendo usada com duas mãos. Mude a empunhadura primeiro."; return false; }
            if (hero.equippedMainHandId == item.instanceId) { hero.equippedMainHandId = null; hero.equippedWeaponId = null; }
            if (hero.equippedOffHandId == item.instanceId) hero.equippedOffHandId = null;
            if (hero.storedSecondaryWeaponId == item.instanceId) hero.storedSecondaryWeaponId = null;
            if (slot == EquipmentSlot.MainHand)
            {
                hero.equippedMainHandId = item.instanceId;
                hero.equippedWeaponId = item.instanceId;
                hero.weaponGripMode = hands == WeaponHandedness.OneHanded ||
                    hands == WeaponHandedness.Versatile && !string.IsNullOrEmpty(hero.equippedOffHandId)
                    ? WeaponGripMode.OneHanded : WeaponGripMode.TwoHanded;
                if (hands == WeaponHandedness.TwoHanded) hero.equippedOffHandId = null;
            }
            else if (slot == EquipmentSlot.OffHand) hero.equippedOffHandId = item.instanceId;
            else hero.storedSecondaryWeaponId = item.instanceId;
        }
        RefreshHeroBonuses(save, hero);
        hero.weaponSlotVersion = 1;
        message = hero.displayName + " equipou " + item.displayName + " " + RankTag(item) + " em " + SlotName(slot) + ".";
        return true;
    }

    public static bool Unequip(GameSaveData save, string heroId, EquipmentKind kind, out string message)
    {
        return Unequip(save, heroId, kind == EquipmentKind.Weapon ? EquipmentSlot.MainHand : EquipmentSlot.Armor, out message);
    }

    public static bool Unequip(GameSaveData save, string heroId, EquipmentSlot slot, out string message)
    {
        HeroInstance hero = FindHero(save, heroId);
        if (save == null || save.activeMission != null) { message = "Conclua a expedição antes de trocar equipamentos."; return false; }
        if (hero == null || !hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        if (slot == EquipmentSlot.MainHand) { hero.equippedMainHandId = null; hero.equippedWeaponId = null; hero.weapon = HeroWeapon.None; hero.weaponSlotVersion = 1; }
        else if (slot == EquipmentSlot.OffHand) { hero.equippedOffHandId = null; hero.offHandWeapon = HeroWeapon.None; }
        else if (slot == EquipmentSlot.StoredSecondary) hero.storedSecondaryWeaponId = null;
        else { hero.equippedArmorId = null; hero.armor = HeroArmor.None; }
        RefreshHeroBonuses(save, hero);
        message = hero.displayName + " removeu o equipamento.";
        return true;
    }

    public static EquipmentInstance Find(GameSaveData save, string id)
    {
        if (save == null || save.equipmentInventory == null || string.IsNullOrEmpty(id)) return null;
        return save.equipmentInventory.Find(item => item != null && item.instanceId == id);
    }

    public static List<EquipmentInstance> AvailableFor(GameSaveData save, HeroInstance hero, EquipmentKind kind)
    {
        return AvailableFor(save, hero, kind == EquipmentKind.Weapon ? EquipmentSlot.MainHand : EquipmentSlot.Armor);
    }

    public static List<EquipmentInstance> AvailableFor(GameSaveData save, HeroInstance hero, EquipmentSlot slot)
    {
        var result = new List<EquipmentInstance>();
        if (save == null || save.equipmentInventory == null || save.heroes == null) return result;
        foreach (EquipmentInstance item in save.equipmentInventory)
        {
            if (item == null) continue;
            if (!string.IsNullOrEmpty(item.personalHeroId) && item.personalHeroId != hero.instanceId) continue;
            if (slot == EquipmentSlot.Armor && item.kind != EquipmentKind.Armor) continue;
            if (slot != EquipmentSlot.Armor && item.kind != EquipmentKind.Weapon) continue;
            if (slot == EquipmentSlot.MainHand && item.weapon == HeroWeapon.Shield) continue;
            if (slot == EquipmentSlot.OffHand && (item.weapon == HeroWeapon.Shield ? false : Handedness(item.weapon) != WeaponHandedness.OneHanded)) continue;
            if (slot == EquipmentSlot.StoredSecondary && !CanStoreAsSecondary(item.weapon)) continue;
            bool used = false;
            foreach (HeroInstance other in save.heroes)
                if (other != null && other != hero && (other.equippedMainHandId == item.instanceId ||
                    other.equippedWeaponId == item.instanceId || other.equippedOffHandId == item.instanceId ||
                    other.equippedArmorId == item.instanceId || other.storedSecondaryWeaponId == item.instanceId))
                { used = true; break; }
            if (!used) result.Add(item);
        }
        result.Sort((a, b) =>
        {
            int rank = b.rank.CompareTo(a.rank);
            if (rank != 0) return rank;
            int modifier = b.rankModifier.CompareTo(a.rankModifier);
            if (modifier != 0) return modifier;
            int enhancement = b.enhancementLevel.CompareTo(a.enhancementLevel);
            return enhancement != 0 ? enhancement : string.Compare(a.displayName, b.displayName, StringComparison.CurrentCultureIgnoreCase);
        });
        return result;
    }

    public static void RefreshAllBonuses(GameSaveData save)
    {
        if (save == null || save.heroes == null) return;
        foreach (HeroInstance hero in save.heroes) RefreshHeroBonuses(save, hero);
    }

    public static void MigrateLegacyEquipment(GameSaveData save)
    {
        if (save == null || save.heroes == null) return;
        EnsureCollections(save);
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null || string.IsNullOrEmpty(hero.instanceId)) continue;
            if (string.IsNullOrEmpty(hero.equippedMainHandId) && !string.IsNullOrEmpty(hero.equippedWeaponId))
                hero.equippedMainHandId = hero.equippedWeaponId;
            if (hero.weapon != HeroWeapon.None && hero.weaponSlotVersion < 2 && string.IsNullOrEmpty(hero.equippedMainHandId) && string.IsNullOrEmpty(hero.equippedOffHandId))
            {
                string id = "legacy_weapon_" + hero.instanceId;
                EquipmentInstance item = Find(save, id);
                if (item == null)
                {
                    item = new EquipmentInstance { instanceId = id, displayName = WeaponBaseName(hero.weapon) + " • Legado",
                        kind = EquipmentKind.Weapon, weapon = hero.weapon, starGrade = Math.Max(1, hero.starGrade) };
                    save.equipmentInventory.Add(item);
                }
                if (hero.weapon == HeroWeapon.Shield) hero.equippedOffHandId = id;
                else { hero.equippedMainHandId = id; hero.equippedWeaponId = id; }
            }
            if (hero.armor != HeroArmor.None && string.IsNullOrEmpty(hero.equippedArmorId))
            {
                string id = "legacy_armor_" + hero.instanceId;
                EquipmentInstance item = Find(save, id);
                if (item == null)
                {
                    item = new EquipmentInstance { instanceId = id, displayName = ArmorBaseName(hero.armor) + " • Legado",
                        kind = EquipmentKind.Armor, armor = hero.armor, starGrade = Math.Max(1, hero.starGrade) };
                    save.equipmentInventory.Add(item);
                }
                hero.equippedArmorId = id;
            }
            if (hero.weaponSlotVersion < 1)
            {
                EquipmentInstance main = Find(save, hero.equippedMainHandId);
                hero.weaponGripMode = main != null && Handedness(main.weapon) != WeaponHandedness.OneHanded &&
                    string.IsNullOrEmpty(hero.equippedOffHandId) ? WeaponGripMode.TwoHanded : WeaponGripMode.OneHanded;
                hero.weaponSlotVersion = 1;
            }
        }
    }

    public static void UpgradeInventory(GameSaveData save)
    {
        if (save == null) return;
        EnsureCollections(save);
        foreach (EquipmentInstance item in save.equipmentInventory)
        {
            if (item == null) continue;
            if (item.rankVersion < 1)
            {
                item.rank = LegacyRank(item.starGrade);
                item.rankModifier = EquipmentRankModifier.Standard;
                item.rankVersion = 1;
            }
            item.rank = (EquipmentRank)Math.Max((int)EquipmentRank.F, Math.Min((int)EquipmentRank.Z, (int)item.rank));
            item.rankModifier = item.rank == EquipmentRank.Z ? EquipmentRankModifier.Standard :
                (EquipmentRankModifier)Math.Max((int)EquipmentRankModifier.Minus,
                    Math.Min((int)EquipmentRankModifier.PlusPlus, (int)item.rankModifier));
            item.enhancementLevel = Math.Max(0, item.enhancementLevel);
            EnsureCondition(item);
            EnsureBaseBonuses(item);
            EnsurePresentation(item);
            EnsureSpecialEffect(item, false);
        }
        // v0.12 improvements were stored on the hero slot. Move them to the
        // exact equipped instance so changing gear cannot carry upgrades over.
        if (save.heroes != null)
        {
            foreach (HeroInstance hero in save.heroes)
            {
                if (hero == null) continue;
                EquipmentInstance weapon = Find(save, hero.equippedMainHandId);
                EquipmentInstance armor = Find(save, hero.equippedArmorId);
                if (weapon != null) weapon.enhancementLevel = Math.Max(weapon.enhancementLevel, hero.weaponRank);
                if (armor != null) armor.enhancementLevel = Math.Max(armor.enhancementLevel, hero.armorRank);
                EquipmentInstance stored = Find(save, hero.storedSecondaryWeaponId);
                // Old versions accepted every weapon in this slot. Keep the
                // item in inventory, but clear an illegal assignment.
                if (stored != null && !CanStoreAsSecondary(stored.weapon)) hero.storedSecondaryWeaponId = null;
                hero.weaponRank = 0;
                hero.armorRank = 0;
            }
        }
    }

    public static void EnsureCondition(EquipmentInstance item)
    {
        if (item == null) return;
        if (item.conditionVersion < 1 || item.maxDurability <= 0)
        {
            item.maxDurability = 70 + (int)item.rank * 18 + Math.Max(0, item.enhancementLevel) * 8;
            item.durability = item.maxDurability;
            item.sharpness = 100;
            item.rust = 0;
            item.conditionVersion = 1;
        }
        item.maxDurability = Math.Max(20, item.maxDurability);
        item.durability = Math.Max(0, Math.Min(item.maxDurability, item.durability));
        item.sharpness = Math.Max(0, Math.Min(100, item.sharpness));
        item.rust = Math.Max(0, Math.Min(100, item.rust));
    }

    public static string PhysicalConditionText(EquipmentInstance item)
    {
        if (item == null) return "Indisponível";
        EnsureCondition(item);
        if (item.durability <= 0) return "QUEBRADO • pode ser usado de forma improvisada até o retorno";
        string edge = item.kind == EquipmentKind.Weapon && item.sharpness < 35 ? " • SEM FIO" : "";
        string rusted = item.rust >= 40 ? " • ENFERRUJADO" : item.rust > 0 ? " • oxidação " + item.rust + "%" : "";
        return "Durabilidade " + item.durability + "/" + item.maxDurability + edge + rusted;
    }

    public static bool TryImprove(GameSaveData save, string equipmentId, out string message)
    {
        EquipmentInstance item = Find(save, equipmentId);
        if (save == null || item == null) { message = "Equipamento não encontrado."; return false; }
        if (save.activeMission != null) { message = "Retorne da missão antes de trabalhar no equipamento."; return false; }
        NexusBuildingState workshop = NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop);
        NexusBuildingState reinforcement = NexusBaseRules.FindFirst(save, NexusBuildingType.ReinforcementFacility);
        int facilityLevel = workshop != null ? workshop.level : reinforcement != null ? reinforcement.level : 0;
        if (facilityLevel <= 0)
        { message = "Melhorias exigem uma Instalação de Reforço ou a Oficina de Equipamentos integrada."; return false; }
        int maximumEnhancement = Math.Min(10, facilityLevel + (workshop != null ? 2 : 0));
        if (item.enhancementLevel >= maximumEnhancement)
        { message = "A instalação atual comporta melhoria até +" + maximumEnhancement + "."; return false; }
        int next = item.enhancementLevel + 1;
        int goldCost = 80 + next * 70 + (int)item.rank * 45;
        int materialCost = 2 + next + Math.Max(0, (int)item.rank / 2);
        if (save.gold < goldCost || save.nexusMaterials < materialCost)
        { message = "Melhoria +" + next + " exige " + goldCost + " ouro e " + materialCost + " materiais."; return false; }
        save.gold -= goldCost;
        save.nexusMaterials -= materialCost;
        item.enhancementLevel = next;
        EnsureCondition(item);
        item.maxDurability += 8;
        RefreshAllBonuses(save);
        message = item.displayName + " foi melhorado para +" + next + ". Sua condição física não foi restaurada.";
        return true;
    }

    public static bool TryMaintain(GameSaveData save, string equipmentId, out string message)
    {
        EquipmentInstance item = Find(save, equipmentId);
        if (save == null || item == null) { message = "Equipamento não encontrado."; return false; }
        if (save.activeMission != null) { message = "Retorne da missão antes de realizar manutenção."; return false; }
        NexusBuildingState workshop = NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop);
        NexusBuildingState reinforcement = NexusBaseRules.FindFirst(save, NexusBuildingType.ReinforcementFacility);
        int facilityLevel = workshop != null ? workshop.level : reinforcement != null ? reinforcement.level : 0;
        if (facilityLevel <= 0)
        { message = "Manutenção exige uma Instalação de Reforço ou a Oficina de Equipamentos integrada."; return false; }
        EnsureCondition(item);
        if (item.durability >= item.maxDurability && item.sharpness >= 100 && item.rust <= 0)
        { message = item.displayName + " já está em condição perfeita."; return false; }
        int damage = Math.Max(0, item.maxDurability - item.durability);
        int goldCost = 25 + damage * 2 + Math.Max(0, item.rust) + (int)item.rank * 18;
        int materialCost = Math.Max(1, 1 + damage / 20 + item.rust / 35);
        if (save.gold < goldCost || save.nexusMaterials < materialCost)
        { message = "Manutenção exige " + goldCost + " ouro e " + materialCost + " materiais."; return false; }
        save.gold -= goldCost;
        save.nexusMaterials -= materialCost;
        item.durability = item.maxDurability;
        item.sharpness = 100;
        item.rust = 0;
        message = item.displayName + " recebeu manutenção completa sem alterar seu nível de melhoria.";
        return true;
    }

    public static bool TryRankUp(GameSaveData save, string equipmentId, out string message)
    {
        EquipmentInstance item = Find(save, equipmentId);
        if (save == null || item == null) { message = "Equipamento não encontrado."; return false; }
        if (save.activeMission != null) { message = "Retorne da missão antes de elevar o rank."; return false; }
        if (item.rank >= EquipmentRank.Z) { message = item.displayName + " já alcançou o rank Z."; return false; }
        NexusBuildingState workshop = NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop);
        NexusBuildingState reinforcement = NexusBaseRules.FindFirst(save, NexusBuildingType.ReinforcementFacility);
        int facilityLevel = workshop != null ? workshop.level : reinforcement != null ? reinforcement.level : 0;
        EquipmentRank nextRank = (EquipmentRank)((int)item.rank + 1);
        int requiredLevel = Math.Min(10, 2 + (int)nextRank);
        if (facilityLevel < requiredLevel)
        { message = "Elevar para " + nextRank + " exige Reforço/Oficina nível " + requiredLevel + "."; return false; }
        var facility = workshop ?? reinforcement;
        int artisan = ProductionRankRules.WorkerSkill(save, facility, HeroAptitudeType.Smithing, out _, WorkshopDepartment.Armory);
        EquipmentRank ceiling = ProductionRankRules.Limit(facility, artisan, CraftingMode.Automatic, CraftingDifficulty.Normal, -1);
        if (nextRank > ceiling)
        { message = GameText.Get("production71.ceiling", GameText.Arg("rank", ceiling)); return false; }
        int requiredEnhancement = Math.Min(8, 2 + (int)item.rank / 2);
        if (item.enhancementLevel < requiredEnhancement)
        { message = "Elevar o rank exige melhoria +" + requiredEnhancement + " antes da ascensão."; return false; }
        RankedMaterialInstance catalyst = save.rankedMaterials == null ? null : save.rankedMaterials.Find(material =>
            material != null && material.quantity > 0 && material.rank >= nextRank);
        if (catalyst == null)
        { message = "Requer um material de rank " + nextRank + " ou superior como catalisador."; return false; }
        int goldCost = 350 + (int)nextRank * 260;
        int materialCost = 5 + (int)nextRank * 2;
        if (save.gold < goldCost || save.nexusMaterials < materialCost)
        { message = "Ascensão exige " + goldCost + " ouro e " + materialCost + " materiais."; return false; }
        save.gold -= goldCost;
        save.nexusMaterials -= materialCost;
        RankedMaterialRules.TryConsume(save, catalyst.kind, EquipmentRank.F, 1, out _);
        item.rank = nextRank;
        item.rankModifier = EquipmentRankModifier.Minus;
        item.enhancementLevel = 0;
        EnsureCondition(item);
        item.maxDurability += 18;
        item.durability = item.maxDurability;
        EnsureSpecialEffect(item, item.rank >= EquipmentRank.A);
        RefreshAllBonuses(save);
        message = item.displayName + " ascendeu ao rank " + RankTag(item) + "; a melhoria foi reiniciada para +0.";
        return true;
    }

    public static void RefreshHeroBonuses(GameSaveData save, HeroInstance hero)
    {
        if (hero == null) return;
        hero.equipmentStrengthBonus = hero.equipmentIntelligenceBonus = 0;
        hero.equipmentResistanceBonus = hero.equipmentAgilityBonus = 0;
        EquipmentInstance main = Find(save, hero.equippedMainHandId);
        EquipmentInstance offhand = Find(save, hero.equippedOffHandId);
        if (main == null && !string.IsNullOrEmpty(hero.equippedWeaponId)) main = Find(save, hero.equippedWeaponId);
        hero.equippedMainHandId = main == null ? null : main.instanceId;
        hero.equippedWeaponId = hero.equippedMainHandId;
        hero.weapon = main == null ? HeroWeapon.None : main.weapon;
        if (main == null) hero.weaponSlotVersion = 1;
        hero.offHandWeapon = offhand == null ? HeroWeapon.None : offhand.weapon;
        hero.armor = Find(save, hero.equippedArmorId) == null ? HeroArmor.None : Find(save, hero.equippedArmorId).armor;
        if (main != null && Handedness(main.weapon) == WeaponHandedness.OneHanded) hero.weaponGripMode = WeaponGripMode.OneHanded;
        if (main != null && Handedness(main.weapon) == WeaponHandedness.TwoHanded)
        { hero.weaponGripMode = WeaponGripMode.TwoHanded; hero.equippedOffHandId = null; offhand = null; hero.offHandWeapon = HeroWeapon.None; }
        int mainPercent = main != null && Handedness(main.weapon) == WeaponHandedness.Versatile && hero.weaponGripMode == WeaponGripMode.OneHanded ? 85 : 100;
        ApplyBonus(main, hero, mainPercent);
        ApplyBonus(offhand, hero, 100);
        ApplyBonus(Find(save, hero.equippedArmorId), hero);
    }

    public static string BonusText(EquipmentInstance item)
    {
        if (item == null) return "Sem bônus";
        var parts = new List<string>();
        if (StrengthBonus(item) > 0) parts.Add("FOR +" + StrengthBonus(item));
        if (IntelligenceBonus(item) > 0) parts.Add("INT +" + IntelligenceBonus(item));
        if (ResistanceBonus(item) > 0) parts.Add("RES +" + ResistanceBonus(item));
        if (AgilityBonus(item) > 0) parts.Add("AGI +" + AgilityBonus(item));
        if (!string.IsNullOrWhiteSpace(item.specialEffectName)) parts.Add("EFEITO • " + item.specialEffectName);
        return parts.Count == 0 ? "Sem bônus de atributo" : string.Join("  •  ", parts);
    }

    public static int StrengthBonus(EquipmentInstance item) => EffectiveBonus(item, item == null ? 0 : item.strengthBonus);
    public static int IntelligenceBonus(EquipmentInstance item) => EffectiveBonus(item, item == null ? 0 : item.intelligenceBonus);
    public static int ResistanceBonus(EquipmentInstance item) => EffectiveBonus(item, item == null ? 0 : item.resistanceBonus);
    public static int AgilityBonus(EquipmentInstance item) => EffectiveBonus(item, item == null ? 0 : item.agilityBonus);

    public static string RankLabel(EquipmentInstance item)
    {
        if (item == null) return "—";
        if (item.rank == EquipmentRank.Z) return "Z";
        string suffix = item.rankModifier == EquipmentRankModifier.Minus ? "-" :
            item.rankModifier == EquipmentRankModifier.Plus ? "+" :
            item.rankModifier == EquipmentRankModifier.PlusPlus ? "++" : "";
        return item.rank + suffix;
    }

    public static string EquippedRankText(EquipmentInstance item)
    {
        return item == null ? "NENHUMA" : RankTag(item) + (item.enhancementLevel > 0 ? "  +" + item.enhancementLevel : "");
    }

    public static string RankTag(EquipmentInstance item) => item == null ? "[—]" : "[" + item.RankLabel + "]";

    public static EquipmentInstance CreateCraftedItem(GameSaveData save, EquipmentKind kind, HeroWeapon weapon,
        HeroArmor armor, EquipmentRank rank, EquipmentRankModifier modifier, int seed, string artisan, string quality,
        RankedMaterialKind primaryMaterial = RankedMaterialKind.IronOre,
        RankedMaterialKind secondaryMaterial = RankedMaterialKind.Leather, bool compose = false)
    {
        if (save == null) return null;
        EnsureCollections(save);
        var random = new DeterministicRandom(seed == 0 ? 1 : seed);
        rank = (EquipmentRank)Math.Max((int)EquipmentRank.F, Math.Min((int)EquipmentRank.Z, (int)rank));
        var item = new EquipmentInstance
        {
            instanceId = "crafted_" + Math.Max(1, save.craftingSequence).ToString("D7") + "_" + random.NextUInt().ToString("x8"),
            kind = kind,
            weapon = kind == EquipmentKind.Weapon ? weapon : HeroWeapon.None,
            armor = kind == EquipmentKind.Armor ? armor : HeroArmor.None,
            rankVersion = 1,
            rank = rank,
            rankModifier = rank == EquipmentRank.Z ? EquipmentRankModifier.Standard : modifier,
            enhancementLevel = 0,
            starGrade = Math.Min(5, (int)rank + 1),
            appearanceSeed = unchecked((int)random.NextUInt()),
            origin = "Fabricado por " + (string.IsNullOrWhiteSpace(artisan) ? "artesão não identificado" : artisan),
            condition = quality
        };
        string baseName = kind == EquipmentKind.Weapon ? WeaponVariantName(weapon, random.Range(0, 4)) :
            ArmorVariantName(armor, random.Range(0, 4));
        item.material = RankedMaterialRules.DisplayName(primaryMaterial) +
            (primaryMaterial == secondaryMaterial ? "" : " + " + RankedMaterialRules.DisplayName(secondaryMaterial));
        item.displayName = baseName + " de " + CraftedMaterialTitle(primaryMaterial);
        EnsureBaseBonuses(item);
        EnsurePresentation(item);
        EnsureSpecialEffect(item, rank >= EquipmentRank.A);
        if (!string.IsNullOrWhiteSpace(item.specialEffectName))
            item.displayName = item.specialEffectName + " • " + baseName;
        item.origin = "Fabricado por " + (string.IsNullOrWhiteSpace(artisan) ? "artesão não identificado" : artisan);
        item.condition = quality;
        item.description = quality + ". " + item.description +
            (string.IsNullOrWhiteSpace(item.specialEffectDescription) ? "" : " Efeito especial: " + item.specialEffectDescription);
        save.equipmentInventory.Add(item);
        save.recentEquipmentIds.Clear();
        if (compose) ComposedKeepsakeRules.InstallEquipment(item,save);
        save.recentEquipmentIds.Add(item.instanceId);
        return item;
    }

    public static List<EquipmentInstance> GrantStartingEquipment(GameSaveData save, HeroInstance hero, int seed)
    {
        var granted = new List<EquipmentInstance>();
        if (save == null || hero == null) return granted;
        EnsureCollections(save);
        if (hero.starGrade <= 1)
        {
            hero.equippedMainHandId = hero.equippedWeaponId = hero.equippedOffHandId = hero.storedSecondaryWeaponId = hero.equippedArmorId = null;
            hero.weapon = HeroWeapon.None; hero.offHandWeapon = HeroWeapon.None; hero.armor = HeroArmor.None;
            return granted;
        }
        var random = new DeterministicRandom(seed == 0 ? hero.visualSeed : seed);
        int chance = hero.starGrade == 2 ? 30 : hero.starGrade == 3 ? 62 : 100;
        if (random.Range(0, 100) >= chance) return granted;
        HeroWeapon weapon = hero.role == HeroRole.Ranger ? (random.Range(0, 2) == 0 ? HeroWeapon.Bow : HeroWeapon.Crossbow) :
            hero.role == HeroRole.Arcanist || hero.role == HeroRole.Support ? HeroWeapon.Staff :
            hero.role == HeroRole.Guardian ? HeroWeapon.Spear : hero.role == HeroRole.Duelist ? HeroWeapon.ShortSword : HeroWeapon.LongSword;
        if (hero.summonCoherenceVersion == SummonCoherenceRules.Version) weapon = hero.summonArchetypeWeapon;
        EquipmentRank rank = (EquipmentRank)Math.Max((int)EquipmentRank.F, Math.Min((int)EquipmentRank.A, hero.starGrade - 2));
        EquipmentInstance main = CreateStartingItem(save, random, hero, EquipmentKind.Weapon, weapon, HeroArmor.None, rank);
        granted.Add(main);
        hero.equippedMainHandId = hero.equippedWeaponId = main.instanceId;
        hero.weapon = weapon;
        if (hero.starGrade >= 4 && random.Range(0, 100) < 72)
        {
            HeroArmor armor = hero.role == HeroRole.Arcanist || hero.role == HeroRole.Support ? HeroArmor.Cloth :
                hero.role == HeroRole.Ranger || hero.role == HeroRole.Duelist ? HeroArmor.Leather : HeroArmor.Plate;
            if (hero.summonCoherenceVersion == SummonCoherenceRules.Version) armor = SummonCoherenceRules.Profile(hero).armor;
            EquipmentInstance protection = CreateStartingItem(save, random, hero, EquipmentKind.Armor, HeroWeapon.None, armor, rank);
            granted.Add(protection);
            hero.equippedArmorId = protection.instanceId;
            hero.armor = armor;
        }
        hero.weaponSlotVersion = 2;
        return granted;
    }

    static EquipmentInstance CreateStartingItem(GameSaveData save, DeterministicRandom random, HeroInstance hero,
        EquipmentKind kind, HeroWeapon weapon, HeroArmor armor, EquipmentRank rank)
    {
        var item = new EquipmentInstance
        {
            instanceId = "summoned_" + hero.instanceId + "_" + random.NextUInt().ToString("x8"),
            kind = kind, weapon = weapon, armor = armor, rankVersion = 1, rank = rank,
            rankModifier = EquipmentRankModifier.Standard, starGrade = Math.Min(5, (int)rank + 1),
            appearanceSeed = unchecked((int)random.NextUInt()),
            displayName = kind == EquipmentKind.Weapon ? WeaponVariantName(weapon, random.Range(0, 4)) + " do Invocado" :
                ArmorVariantName(armor, random.Range(0, 4)) + " do Invocado",
            origin = "Trazido através do Portal junto de " + hero.displayName
        };
        EnsureBaseBonuses(item); EnsurePresentation(item); EnsureCondition(item); EnsureSpecialEffect(item, false);
        if (hero.compositionVersion > 0) ComposedKeepsakeRules.InstallEquipment(item,save);
        save.equipmentInventory.Add(item);
        return item;
    }

    public static void EnsureSpecialEffect(EquipmentInstance item, bool guaranteed)
    {
        if (item == null || !string.IsNullOrWhiteSpace(item.specialEffectId)) return;
        int chance = item.rank == EquipmentRank.Z ? 100 : item.rank == EquipmentRank.S ? 86 :
            item.rank == EquipmentRank.A ? 58 : item.rank == EquipmentRank.B ? 18 : 0;
        int seed = item.appearanceSeed == 0 ? StableHash(item.instanceId) : item.appearanceSeed;
        if (!guaranteed && Positive(seed / 17) % 100 >= chance) return;
        string[] weaponIds = { "flame", "lightning", "returning", "frost", "vampiric" };
        string[] armorIds = { "ember_ward", "storm_ward", "frost_ward", "regeneration" };
        item.specialEffectId = item.kind == EquipmentKind.Weapon ? weaponIds[Positive(seed) % weaponIds.Length] :
            armorIds[Positive(seed) % armorIds.Length];
        item.specialEffectPower = Math.Max(2, 2 + (int)item.rank * 2 + (int)item.rankModifier);
        switch (item.specialEffectId)
        {
            case "flame": item.specialEffectName = "Fagulha Carmesim"; item.specialEffectDescription = "Cada golpe acrescenta dano de fogo que ignora parte da defesa."; break;
            case "lightning": item.specialEffectName = "Eco do Trovão"; item.specialEffectDescription = "O impacto descarrega raio e pode saltar para um segundo inimigo próximo."; break;
            case "returning": item.specialEffectName = "Juramento do Retorno"; item.specialEffectDescription = "Pode ser arremessada; uma marca espacial a teleporta de volta à mão e amplia seu alcance tático."; break;
            case "frost": item.specialEffectName = "Mordida Invernal"; item.specialEffectDescription = "Ataques carregam frio concentrado e causam dano adicional."; break;
            case "vampiric": item.specialEffectName = "Fome Rubra"; item.specialEffectDescription = "Uma fração do dano causado retorna como vida ao portador."; break;
            case "ember_ward": item.specialEffectName = "Égide das Brasas"; item.specialEffectDescription = "A trama dissipa parte do impacto e queima energia hostil."; break;
            case "storm_ward": item.specialEffectName = "Manto da Tempestade"; item.specialEffectDescription = "Correntes rúnicas aumentam defesa e mobilidade do portador."; break;
            case "frost_ward": item.specialEffectName = "Couraça do Inverno"; item.specialEffectDescription = "Uma película gelada reforça a defesa contra golpes sucessivos."; break;
            default: item.specialEffectName = "Pulso Restaurador"; item.specialEffectDescription = "O equipamento estabiliza lentamente a vida do portador durante o combate."; break;
        }
    }

    public static int PowerRating(EquipmentInstance item)
    {
        if (item == null) return 0;
        if (item.rank == EquipmentRank.Z) return 18 + Math.Max(0, item.enhancementLevel);
        return Math.Max(1, 1 + (int)item.rank * 2 + (int)item.rankModifier + Math.Max(0, item.enhancementLevel));
    }

    public static string KindText(EquipmentInstance item)
    {
        if (item == null) return "Equipamento";
        return item.kind == EquipmentKind.Weapon ? "Arma • " + CampaignRules.WeaponName(item.weapon) + " • " + HandednessText(item.weapon) :
            "Armadura • " + ArmorBaseName(item.armor);
    }

    public static string StatusText(GameSaveData save, EquipmentInstance item)
    {
        if (save == null || item == null || save.heroes == null) return "Disponível no Arsenal";
        HeroInstance bearer = save.heroes.Find(hero => hero != null &&
            (hero.equippedMainHandId == item.instanceId || hero.equippedWeaponId == item.instanceId ||
             hero.equippedOffHandId == item.instanceId || hero.equippedArmorId == item.instanceId || hero.storedSecondaryWeaponId == item.instanceId));
        HeroInstance personal = string.IsNullOrEmpty(item.personalHeroId) ? null : FindHero(save, item.personalHeroId);
        string bond = personal == null ? "" : " • PESSOAL DE " + personal.displayName.ToUpperInvariant();
        if (bearer == null) return "Disponível no Arsenal" + bond;
        string slot = bearer.storedSecondaryWeaponId == item.instanceId ? "ARMA GUARDADA" : bearer.equippedOffHandId == item.instanceId ? "SECUNDÁRIA" :
            bearer.equippedArmorId == item.instanceId ? "ARMADURA" : "PRINCIPAL";
        return "Equipado por " + bearer.displayName + " • " + slot + bond;
    }

    public static bool SetPersonalEquipment(GameSaveData save, string heroId, string equipmentId, bool personal,
        out string message)
    {
        HeroInstance hero = FindHero(save, heroId);
        EquipmentInstance item = Find(save, equipmentId);
        if (save == null || save.activeMission != null) { message = "Conclua a expedição antes de alterar um vínculo pessoal."; return false; }
        if (hero == null || !hero.isAlive || item == null) { message = "Herói ou equipamento inválido."; return false; }
        if (!personal)
        {
            if (item.personalHeroId != heroId) { message = "Este equipamento não está ligado a " + hero.displayName + "."; return false; }
            item.personalHeroId = null;
            message = item.displayName + " voltou ao inventário compartilhado.";
            return true;
        }
        HeroInstance bearer = save.heroes.Find(candidate => candidate != null && candidate.instanceId != heroId &&
            (candidate.equippedMainHandId == equipmentId || candidate.equippedOffHandId == equipmentId ||
             candidate.equippedArmorId == equipmentId || candidate.storedSecondaryWeaponId == equipmentId));
        if (bearer != null) { message = "Remova primeiro o equipamento de " + bearer.displayName + "."; return false; }
        if (!string.IsNullOrEmpty(item.personalHeroId) && item.personalHeroId != heroId)
        { message = item.displayName + " já possui outro vínculo pessoal."; return false; }
        item.personalHeroId = heroId;
        message = item.displayName + " agora é equipamento pessoal de " + hero.displayName + ".";
        return true;
    }

    static void EnsureCollections(GameSaveData save)
    {
        if (save.equipmentInventory == null) save.equipmentInventory = new List<EquipmentInstance>();
        if (save.recentEquipmentIds == null) save.recentEquipmentIds = new List<string>();
    }

    static HeroInstance FindHero(GameSaveData save, string id)
    {
        return save == null || save.heroes == null || string.IsNullOrEmpty(id) ? null :
            save.heroes.Find(hero => hero != null && hero.instanceId == id);
    }

    static void ApplyBonus(EquipmentInstance item, HeroInstance hero, int percent = 100)
    {
        if (item == null) return;
        hero.equipmentStrengthBonus += StrengthBonus(item) * percent / 100;
        hero.equipmentIntelligenceBonus += IntelligenceBonus(item) * percent / 100;
        hero.equipmentResistanceBonus += ResistanceBonus(item) * percent / 100;
        hero.equipmentAgilityBonus += AgilityBonus(item) * percent / 100;
    }

    public static WeaponHandedness Handedness(HeroWeapon weapon)
        => EquipmentTaxonomyRules.Handedness(weapon);

    public static bool CanStoreAsSecondary(HeroWeapon weapon)
    {
        return EquipmentTaxonomyRules.CanStore(weapon);
    }

    public static string HandednessText(HeroWeapon weapon)
    {
        if (weapon == HeroWeapon.Shield) return "SECUNDÁRIA • ESCUDO";
        WeaponHandedness value = Handedness(weapon);
        return value == WeaponHandedness.OneHanded ? "UMA MÃO" : value == WeaponHandedness.TwoHanded ? "DUAS MÃOS" : "VERSÁTIL • UMA/DUAS MÃOS";
    }

    public static string SlotName(EquipmentSlot slot) => slot == EquipmentSlot.MainHand ? "PRINCIPAL" :
        slot == EquipmentSlot.OffHand ? "SECUNDÁRIA" : slot == EquipmentSlot.StoredSecondary ? "ARMA GUARDADA" : "ARMADURA";

    public static bool SetGrip(GameSaveData save, string heroId, WeaponGripMode grip, out string message)
    {
        HeroInstance hero = FindHero(save, heroId);
        if (save == null || save.activeMission != null) { message = "Conclua a expedição antes de mudar a empunhadura."; return false; }
        EquipmentInstance main = hero == null ? null : Find(save, hero.equippedMainHandId);
        if (hero == null || main == null || Handedness(main.weapon) != WeaponHandedness.Versatile)
        { message = "A arma principal não possui empunhadura versátil."; return false; }
        if (grip == WeaponGripMode.TwoHanded && !string.IsNullOrEmpty(hero.equippedOffHandId))
        { message = "Remova a arma secundária ou o escudo antes de usar duas mãos."; return false; }
        hero.weaponGripMode = grip;
        RefreshHeroBonuses(save, hero);
        message = hero.displayName + " agora usa " + main.displayName + " com " + (grip == WeaponGripMode.TwoHanded ? "duas mãos (+potência)" : "uma mão (-15% bônus, libera SECUNDÁRIA)") + ".";
        return true;
    }

    static int EffectiveBonus(EquipmentInstance item, int baseValue)
    {
        return item == null || baseValue <= 0 ? 0 : baseValue + Math.Max(0, item.enhancementLevel);
    }

    static EquipmentRank RollRank(DeterministicRandom random, EquipmentRank minimum)
    {
        int roll = random.Range(0, 100000);
        EquipmentRank rank = BalanceCatalog.EquipmentRankForRoll(roll);
        // Z nunca faz parte da tabela de invocação.
        return rank < minimum ? minimum : rank;
    }

    static EquipmentRankModifier RollModifier(DeterministicRandom random)
    {
        int roll = random.Range(0, 100);
        return BalanceCatalog.EquipmentModifierForRoll(roll);
    }

    static EquipmentInstance CreateItem(DeterministicRandom random, int sequence, EquipmentRank rank, EquipmentRankModifier modifier)
    {
        bool weaponKind = random.Range(0, 100) < BalanceCatalog.Economy.equipmentWeaponPercent;
        var item = new EquipmentInstance
        {
            instanceId = "equip_" + Math.Max(1, sequence).ToString("D7") + "_" + random.NextUInt().ToString("x8"),
            kind = weaponKind ? EquipmentKind.Weapon : EquipmentKind.Armor,
            rankVersion = 1,
            rank = rank,
            rankModifier = rank == EquipmentRank.Z ? EquipmentRankModifier.Standard : modifier,
            enhancementLevel = 0,
            starGrade = Math.Min(5, (int)rank + 1)
        };
        if (weaponKind)
        {
            item.weapon = (HeroWeapon)random.Range(1, Enum.GetValues(typeof(HeroWeapon)).Length);
            string baseName = WeaponVariantName(item.weapon, random.Range(0, 4));
            item.displayName = baseName + " " + ItemEpithet(random.Range(0, 10));
        }
        else
        {
            item.armor = (HeroArmor)random.Range(1, Enum.GetValues(typeof(HeroArmor)).Length);
            string baseName = ArmorVariantName(item.armor, random.Range(0, 4));
            item.displayName = baseName + " " + ItemEpithet(random.Range(0, 10));
        }
        EnsureBaseBonuses(item);
        item.appearanceSeed = unchecked((int)random.NextUInt());
        EnsurePresentation(item);
        EnsureSpecialEffect(item, false);
        return item;
    }

    static void EnsureBaseBonuses(EquipmentInstance item)
    {
        if (item.strengthBonus != 0 || item.intelligenceBonus != 0 || item.resistanceBonus != 0 || item.agilityBonus != 0) return;
        int power = PowerRating(item);
        if (item.kind == EquipmentKind.Weapon)
        {
            switch (item.weapon)
            {
                case HeroWeapon.Sword: item.strengthBonus = power + 2; item.agilityBonus = power / 3; break;
                case HeroWeapon.Spear: item.strengthBonus = power; item.resistanceBonus = 1 + power / 2; break;
                case HeroWeapon.Bow: item.strengthBonus = power / 3; item.agilityBonus = power + 2; break;
                case HeroWeapon.Staff: item.intelligenceBonus = power + 2; item.resistanceBonus = power / 3; break;
                case HeroWeapon.Mace: item.strengthBonus = power + 2; item.resistanceBonus = 1 + power / 2; break;
                case HeroWeapon.ShortSword: item.strengthBonus = power; item.agilityBonus = power + 2; break;
                case HeroWeapon.LongSword: item.strengthBonus = power + 3; item.agilityBonus = power / 3; break;
                case HeroWeapon.Axe: item.strengthBonus = power + 4; break;
                case HeroWeapon.Shield: item.strengthBonus = power / 3; item.resistanceBonus = power + 3; break;
                case HeroWeapon.Dagger: item.strengthBonus = power / 2; item.agilityBonus = power + 3; break;
                case HeroWeapon.Crossbow: item.strengthBonus = power + 1; item.agilityBonus = 1 + power / 2; break;
                case HeroWeapon.Warhammer: item.strengthBonus = power + 4; item.resistanceBonus = power / 3; break;
                case HeroWeapon.ShortSpear: item.strengthBonus = power; item.agilityBonus = power + 1; item.resistanceBonus = power / 3; break;
                default:
                    switch (EquipmentTaxonomyRules.Family(item.weapon))
                    {
                        case WeaponFamily.Sword: item.strengthBonus = power + 2; item.agilityBonus = power / 2; break;
                        case WeaponFamily.Dagger: case WeaponFamily.Thrown: item.strengthBonus = power / 2; item.agilityBonus = power + 3; break;
                        case WeaponFamily.Axe: case WeaponFamily.Impact: item.strengthBonus = power + 4; item.resistanceBonus = power / 3; break;
                        case WeaponFamily.Polearm: item.strengthBonus = power + 1; item.resistanceBonus = power / 2; break;
                        case WeaponFamily.Bow: case WeaponFamily.Crossbow: item.strengthBonus = power / 2; item.agilityBonus = power + 2; break;
                        case WeaponFamily.Firearm: item.intelligenceBonus = power / 3; item.agilityBonus = power + 2; break;
                        case WeaponFamily.Staff: item.intelligenceBonus = power + 3; item.resistanceBonus = power / 3; break;
                        default: item.strengthBonus = power; break;
                    }
                    break;
            }
        }
        else
        {
            ArmorFamily family = EquipmentTaxonomyRules.Family(item.armor);
            if (family == ArmorFamily.Cloth || family == ArmorFamily.Arcane) { item.intelligenceBonus = 1 + power / 2; item.resistanceBonus = power; }
            else if (family == ArmorFamily.Leather || family == ArmorFamily.Padded || family == ArmorFamily.Modern)
            { item.agilityBonus = 1 + power / 2; item.resistanceBonus = power + 1; }
            else { item.strengthBonus = power / 3; item.resistanceBonus = power + 3; }
        }
    }

    static void EnsurePresentation(EquipmentInstance item)
    {
        if (item == null) return;
        if (item.appearanceSeed == 0) item.appearanceSeed = StableHash(item.instanceId + "|" + item.displayName);
        int seed = item.appearanceSeed;
        string[] materials = item.rank >= EquipmentRank.A
            ? new[] { "aço estelar", "prata da Deusa", "obsidiana viva", "cristal do Nexus" }
            : item.rank >= EquipmentRank.C
                ? new[] { "aço azulado", "ferro negro", "couro de fera", "bronze rúnico" }
                : new[] { "ferro fosco", "aço comum", "couro curtido", "madeira escura" };
        string[] colors = { "azul profundo", "cinza de tempestade", "vermelho escuro", "verde musgo", "marfim", "violeta" };
        string[] details = { "filetes geométricos", "marcas de batalha", "runas quase apagadas", "rebites assimétricos", "um selo do Nexus", "entalhes feitos à mão" };
        string[] conditions = { "Íntegro", "Estável", "Bem conservado", "Marcado pelo uso", "Recém-restaurado" };
        string[] origins = { "Oficina inferior do Nexus", "Espólio de uma expedição perdida", "Arsenal de um mundo esquecido", "Oficina autômata do Nexus", "Fragmento recuperado da Torre" };
        item.material = ValueOr(item.material, Pick(materials, seed, 11));
        item.condition = ValueOr(item.condition, Pick(conditions, seed, 17));
        item.origin = ValueOr(item.origin, Pick(origins, seed, 23));
        string silhouette = item.kind == EquipmentKind.Weapon
            ? WeaponAppearance(item.weapon) : ArmorAppearance(item.armor);
        item.appearance = ValueOr(item.appearance, "Peça de " + item.material + " em tom " + Pick(colors, seed, 31) +
            ", com " + Pick(details, seed, 47) + ". " + silhouette);
        string[] memories = {
            "Ecos de disciplina permanecem presos à peça. Ela responde melhor nas mãos de alguém decidido.",
            "O registro de origem está incompleto, mas o objeto conserva sinais de ter protegido outro grupo de heróis.",
            "Sua estrutura foi recomposta pelo Altar. Pequenas imperfeições tornam este exemplar único.",
            "Há uma vontade silenciosa no material, como se a peça ainda esperasse a batalha para a qual foi criada.",
            "O Nexus reconhece o equipamento como estável, embora parte de sua história continue selada."
        };
        item.description = ValueOr(item.description, Pick(memories, seed, 59));
        // Remove referências administrativas gravadas por versões antigas sem
        // alterar qualquer outra descrição personalizada do equipamento.
        if (item.origin == "Forja administrada por Isel") item.origin = "Oficina autômata do Nexus";
        if (!string.IsNullOrEmpty(item.description) && item.description.StartsWith("Isel encontrou", StringComparison.Ordinal))
            item.description = "Ecos de disciplina permanecem presos à peça. Ela responde melhor nas mãos de alguém decidido.";
    }

    static string WeaponAppearance(HeroWeapon weapon)
    {
        HeroWeapon visual = EquipmentTaxonomyRules.VisualRepresentative(weapon);
        switch (weapon)
        {
            case HeroWeapon.Sword: return "A lâmina possui proporções equilibradas e guarda firme.";
            case HeroWeapon.Spear: return "A haste é longa, equilibrada e termina numa ponta estreita.";
            case HeroWeapon.Bow: return "Os braços curvos mantêm a corda sob tensão precisa.";
            case HeroWeapon.Staff: return "O foco no topo pulsa com uma luz discreta.";
            case HeroWeapon.Mace: return "A cabeça pesada possui aletas próprias para romper proteção.";
            case HeroWeapon.ShortSword: return "A lâmina curta favorece golpes rápidos em espaços fechados.";
            case HeroWeapon.LongSword: return "A lâmina longa exige as duas mãos para alcançar todo o seu potencial.";
            case HeroWeapon.Axe: return "O gume largo concentra o impacto em uma área reduzida.";
            case HeroWeapon.Shield: return "A superfície reforçada foi construída para aparar e empurrar.";
            case HeroWeapon.Dagger: return "A lâmina estreita desaparece facilmente junto ao antebraço.";
            case HeroWeapon.Crossbow: return "O mecanismo de disparo mantém o virote alinhado sob grande tensão.";
            case HeroWeapon.Warhammer: return "A cabeça maciça transfere toda a força para o ponto de impacto.";
            case HeroWeapon.ShortSpear: return "A haste curta cabe junto ao corpo e ainda preserva distância sobre lâminas pequenas.";
            // New family representatives must terminate here, not recurse into themselves.
            case HeroWeapon.Pistol: return GameText.GetSource("summon80.appearance.firearm");
            case HeroWeapon.Chakram: return GameText.GetSource("summon80.appearance.thrown");
            default: return visual == weapon ? EquipmentTaxonomyRules.WeaponName(weapon) : WeaponAppearance(visual);
        }
    }

    static string ArmorAppearance(HeroArmor armor)
    {
        switch (EquipmentTaxonomyRules.Family(armor))
        {
            case ArmorFamily.Cloth: case ArmorFamily.Arcane: return "Camadas flexíveis acompanham o corpo e escondem costuras ou inscrições reforçadas.";
            case ArmorFamily.Padded: return "Múltiplas camadas acolchoadas dissipam impacto sem formar uma carapaça rígida.";
            case ArmorFamily.Leather: return "Placas leves acompanham o corpo sem limitar os movimentos.";
            case ArmorFamily.Mail: return "Milhares de anéis entrelaçados protegem contra cortes mantendo articulação.";
            case ArmorFamily.Scale: case ArmorFamily.Lamellar: return "Escamas ou lâminas pequenas se sobrepõem sobre uma base flexível.";
            case ArmorFamily.Samurai: return "Lâminas laqueadas e cordões formam proteção articulada de tradição oriental.";
            case ArmorFamily.Modern: return "Painéis modernos protegem os órgãos vitais com distribuição compacta de peso.";
            default: return "Segmentos rígidos e sobrepostos protegem peito, ombros e abdômen.";
        }
    }

    static string WeaponVariantName(HeroWeapon weapon, int variant)
    {
        string[][] names = {
            new[] { "Arma", "Arma", "Arma", "Arma" },
            new[] { "Espada", "Sabre", "Lâmina Longa", "Gládio" },
            new[] { "Lança", "Pique", "Alabarda", "Partasana" },
            new[] { "Arco", "Arco Recurvo", "Arco Longo", "Arco de Caça" },
            new[] { "Cajado", "Bastão Arcano", "Cetro", "Catalisador" },
            new[] { "Maça", "Maça de Aletas", "Clava de Ferro", "Maça Pesada" },
            new[] { "Espada Curta", "Xiphos", "Lâmina de Infantaria", "Sabre Curto" },
            new[] { "Espada Longa", "Montante", "Espada Bastarda", "Lâmina de Duas Mãos" },
            new[] { "Machado", "Machado de Batalha", "Machado Barbado", "Machado Duplo" },
            new[] { "Escudo", "Broquel", "Escudo Torre", "Escudo de Guarda" },
            new[] { "Adaga", "Punhal", "Rondel", "Faca de Combate" },
            new[] { "Besta", "Besta Leve", "Besta Pesada", "Besta de Repetição" },
            new[] { "Martelo de Guerra", "Malho", "Martelo de Bico", "Quebra-placas" },
            new[] { "Lança Curta", "Azagaia", "Lança de Corredor", "Dardo de Guerra" }
        };
        int index = (int)weapon;
        if (index >= names.Length) return CampaignRules.WeaponName(weapon);
        index = Math.Max(0, index);
        return names[index][Math.Max(0, Math.Min(3, variant))];
    }

    static string ArmorVariantName(HeroArmor armor, int variant)
    {
        string[][] names = {
            new[] { "Armadura", "Armadura", "Armadura", "Armadura" },
            new[] { "Vestes", "Manto Ritual", "Traje de Combate", "Túnica Rúnica" },
            new[] { "Armadura de Couro", "Gibão", "Couraça Leve", "Traje de Batedor" },
            new[] { "Armadura de Placas", "Couraça", "Armadura Segmentada", "Placas de Guarda" }
        };
        int index = (int)armor;
        if (index >= names.Length) return CampaignRules.ArmorName(armor);
        index = Math.Max(0, index);
        return names[index][Math.Max(0, Math.Min(3, variant))];
    }

    static string ItemEpithet(int value)
    {
        return new[] { "do Vigia", "da Bruma", "do Peregrino", "do Eclipse", "de Cinza",
            "do Juramento", "da Aurora", "do Abismo", "da Sentinela", "de Meral" }[Math.Max(0, Math.Min(9, value))];
    }

    static string CraftedMaterialTitle(RankedMaterialKind kind)
    {
        string name = RankedMaterialRules.DisplayName(kind);
        return name.Replace("Minério de ", "").Replace(" Puro", "").Replace(" Comum", "");
    }

    static string Pick(string[] values, int seed, int salt)
    {
        uint mixed = unchecked((uint)seed + (uint)(salt * 0x45d9f3b));
        mixed ^= mixed >> 16; mixed *= 0x45d9f3b; mixed ^= mixed >> 16;
        return values[(int)(mixed % (uint)values.Length)];
    }

    static int StableHash(string value)
    {
        uint hash = 2166136261;
        if (value != null) foreach (char character in value) { hash ^= character; hash *= 16777619; }
        int result = unchecked((int)hash);
        return result == 0 ? 1 : result;
    }

    static int Positive(int value) => value == int.MinValue ? int.MaxValue : Math.Abs(value);

    static string ValueOr(string value, string fallback) => string.IsNullOrEmpty(value) ? fallback : value;

    static EquipmentRank LegacyRank(int stars)
    {
        int legacy = Math.Max(1, Math.Min(5, stars));
        return (EquipmentRank)(legacy - 1);
    }

    static string WeaponBaseName(HeroWeapon weapon)
    {
        return weapon == HeroWeapon.None ? "Arma" : CampaignRules.WeaponName(weapon);
    }

    static string ArmorBaseName(HeroArmor armor)
    {
        return armor == HeroArmor.None ? "Armadura" : CampaignRules.ArmorName(armor);
    }
}
