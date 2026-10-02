using System;
using System.Collections.Generic;

public enum ConsumableSize { Small, Medium, Large }
public enum CargoItemType { LeatherWaistBag }

[Serializable]
public sealed class CargoItemInstance
{
    public string instanceId;
    public CargoItemType type;
    public string displayName;
    public EquipmentRank rank;
    public int smallConsumableCapacity;
    public int mediumConsumableCapacity;
    public int generalItemCapacity;
    public int protectionPercent;
    public int durability = 100;
}

[Serializable]
public sealed class MissionConsumableState
{
    public string instanceId;
    public string displayName;
    public PotionType type;
    public ConsumableSize size;
    public int potency;
    public float durationSeconds;
    public int breakChancePercent;
    public int slotIndex;
    public bool used;
    public bool broken;
}

/// <summary>
/// Authoritative carried-item rules. A hero has one small slot naturally.
/// A leather waist bag turns that into three load units: three small doses or
/// one medium flask. Repeated ids represent individual doses from a stack.
/// </summary>
public static class CargoItemRules
{
    public const int CurrentLoadoutVersion = 1;
    public const int LeatherBagGoldCost = 180;
    public const int LeatherBagLeatherCost = 3;
    public const int LeatherBagWoodCost = 2;

    public static void UpgradeSave(GameSaveData save)
    {
        if (save == null) return;
        if (save.cargoItems == null) save.cargoItems = new List<CargoItemInstance>();
        if (save.potions == null) save.potions = new List<PotionInstance>();
        foreach (PotionInstance potion in save.potions) EnsurePotion(potion);
        foreach (CargoItemInstance item in save.cargoItems) EnsureCargo(item);
        save.cargoItems.RemoveAll(item => item == null || string.IsNullOrWhiteSpace(item.instanceId));
        if (save.heroes == null) return;

        // Old saves could point several heroes at the same one-dose stack.
        // Preserve loadouts in roster order but never create phantom copies.
        var reserved = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null) continue;
            EnsureHero(hero);
            var valid = new List<string>();
            int units = 0;
            int medium = 0;
            int capacity = ConsumableUnitCapacity(save, hero);
            int mediumCapacity = MediumConsumableCapacity(save, hero);
            foreach (string id in hero.carriedConsumableIds)
            {
                PotionInstance potion = MagicFacilityRules.Find(save, id);
                if (potion == null) continue;
                int already = reserved.TryGetValue(id, out int count) ? count : 0;
                int cost = UnitCost(potion.size);
                if (already >= potion.quantity || units + cost > capacity ||
                    potion.size == ConsumableSize.Medium && medium >= mediumCapacity ||
                    potion.size == ConsumableSize.Large) continue;
                valid.Add(id);
                reserved[id] = already + 1;
                units += cost;
                if (potion.size == ConsumableSize.Medium) medium++;
            }
            hero.carriedConsumableIds = valid;
            SyncLegacyAlias(hero);
        }
    }

    public static void EnsurePotion(PotionInstance potion)
    {
        if (potion == null) return;
        if (potion.carryVersion <= 0)
        {
            potion.size = potion.rank >= EquipmentRank.B ? ConsumableSize.Medium : ConsumableSize.Small;
            potion.fragilityPercent = potion.size == ConsumableSize.Medium ? 10 : 7;
            potion.carryVersion = 1;
        }
        potion.fragilityPercent = Math.Max(1, Math.Min(40, potion.fragilityPercent));
    }

    public static void EnsureHero(HeroInstance hero)
    {
        if (hero == null) return;
        if (hero.carriedConsumableIds == null) hero.carriedConsumableIds = new List<string>();
        if (hero.carriedGeneralItemIds == null) hero.carriedGeneralItemIds = new List<string>();
        if (hero.consumableLoadoutVersion < CurrentLoadoutVersion)
        {
            if (!string.IsNullOrWhiteSpace(hero.equippedConsumableId) &&
                !hero.carriedConsumableIds.Contains(hero.equippedConsumableId))
                hero.carriedConsumableIds.Add(hero.equippedConsumableId);
            hero.consumableLoadoutVersion = CurrentLoadoutVersion;
        }
        SyncLegacyAlias(hero);
    }

    static void EnsureCargo(CargoItemInstance item)
    {
        if (item == null) return;
        if (string.IsNullOrWhiteSpace(item.displayName)) item.displayName = "Bolsa de cintura de couro";
        if (item.smallConsumableCapacity <= 0) item.smallConsumableCapacity = 3;
        if (item.mediumConsumableCapacity <= 0) item.mediumConsumableCapacity = 1;
        if (item.generalItemCapacity <= 0) item.generalItemCapacity = 2;
        if (item.protectionPercent <= 0) item.protectionPercent = 45;
        item.durability = Math.Max(1, Math.Min(100, item.durability <= 0 ? 100 : item.durability));
    }

    public static CargoItemInstance Find(GameSaveData save, string id) =>
        save == null || save.cargoItems == null || string.IsNullOrWhiteSpace(id) ? null :
        save.cargoItems.Find(item => item != null && item.instanceId == id);

    public static int ConsumableUnitCapacity(GameSaveData save, HeroInstance hero)
    {
        CargoItemInstance cargo = hero == null ? null : Find(save, hero.equippedCargoId);
        return cargo == null ? 1 : Math.Max(1, cargo.smallConsumableCapacity);
    }

    public static int MediumConsumableCapacity(GameSaveData save, HeroInstance hero)
    {
        CargoItemInstance cargo = hero == null ? null : Find(save, hero.equippedCargoId);
        return cargo == null ? 0 : Math.Max(0, cargo.mediumConsumableCapacity);
    }

    public static int GeneralItemCapacity(GameSaveData save, HeroInstance hero)
    {
        CargoItemInstance cargo = hero == null ? null : Find(save, hero.equippedCargoId);
        return cargo == null ? 0 : Math.Max(0, cargo.generalItemCapacity);
    }

    public static int UsedUnits(GameSaveData save, HeroInstance hero)
    {
        EnsureHero(hero);
        int result = 0;
        foreach (string id in hero.carriedConsumableIds)
        {
            PotionInstance potion = MagicFacilityRules.Find(save, id);
            if (potion != null) result += UnitCost(potion.size);
        }
        return result;
    }

    public static bool TryCycleCargo(GameSaveData save, HeroInstance hero, out string message)
    {
        if (save == null || hero == null || !hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        if (save.activeMission != null) { message = "Itens de carga só podem ser trocados antes da missão."; return false; }
        if (save.cargoItems == null || save.cargoItems.Count == 0)
        { message = "Nenhum item de carga. Fabrique uma bolsa na coleção de equipamentos."; return false; }
        int current = save.cargoItems.FindIndex(item => item != null && item.instanceId == hero.equippedCargoId);
        int next = (current + 1) % (save.cargoItems.Count + 1);
        if (next >= save.cargoItems.Count)
        {
            hero.equippedCargoId = null;
            TrimToCapacity(save, hero);
            message = hero.displayName + " removeu o item de carga; excesso de consumíveis retornou ao estoque.";
            return true;
        }
        CargoItemInstance selected = save.cargoItems[next];
        foreach (HeroInstance other in save.heroes)
            if (other != null && other != hero && other.equippedCargoId == selected.instanceId)
            { message = selected.displayName + " já está com " + other.displayName + "."; return false; }
        hero.equippedCargoId = selected.instanceId;
        message = hero.displayName + " equipou " + selected.displayName + ": 3 pequenos ou 1 médio, mais 2 itens gerais.";
        return true;
    }

    public static bool TryCycleConsumable(GameSaveData save, HeroInstance hero, out string message)
    {
        if (save == null || hero == null || !hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        if (save.activeMission != null) { message = "Consumíveis só podem ser preparados antes da missão."; return false; }
        EnsureHero(hero);
        if (save.potions == null || save.potions.Count == 0)
        { message = "Não há consumíveis no estoque."; return false; }
        int start = 0;
        if (hero.carriedConsumableIds.Count > 0)
        {
            int last = save.potions.FindIndex(item => item != null && item.instanceId == hero.carriedConsumableIds[hero.carriedConsumableIds.Count - 1]);
            start = Math.Max(0, last + 1);
        }
        for (int offset = 0; offset < save.potions.Count; offset++)
        {
            PotionInstance potion = save.potions[(start + offset) % save.potions.Count];
            if (CanAddConsumable(save, hero, potion, out _))
            {
                hero.carriedConsumableIds.Add(potion.instanceId);
                SyncLegacyAlias(hero);
                message = potion.displayName + " adicionado à carga de " + hero.displayName + ". " + DescribeLoadout(save, hero);
                return true;
            }
        }
        if (hero.carriedConsumableIds.Count > 0)
        {
            hero.carriedConsumableIds.Clear();
            SyncLegacyAlias(hero);
            message = "Carga de consumíveis removida. Clique novamente para montar outra combinação.";
            return true;
        }
        message = "Nenhuma dose disponível cabe na carga atual. Uma poção média requer bolsa de cintura.";
        return false;
    }

    public static bool CanAddConsumable(GameSaveData save, HeroInstance hero, PotionInstance potion, out string reason)
    {
        if (save == null || hero == null || potion == null || potion.quantity <= 0)
        { reason = "Dose indisponível."; return false; }
        EnsurePotion(potion); EnsureHero(hero);
        if (potion.size == ConsumableSize.Large) { reason = "Consumíveis grandes exigem um contentor maior."; return false; }
        if (potion.size == ConsumableSize.Medium && MediumConsumableCapacity(save, hero) <= 0)
        { reason = "Uma poção média requer bolsa de cintura."; return false; }
        if (UsedUnits(save, hero) + UnitCost(potion.size) > ConsumableUnitCapacity(save, hero))
        { reason = "A carga está cheia."; return false; }
        if (potion.size == ConsumableSize.Medium && hero.carriedConsumableIds.Count > 0)
        { reason = "A bolsa leva três pequenos ou um médio, sem mistura."; return false; }
        int assigned = AssignedCopies(save, potion.instanceId);
        if (assigned >= potion.quantity) { reason = "Todas as doses deste lote já foram separadas."; return false; }
        reason = ""; return true;
    }

    public static bool TryCraftLeatherWaistBag(GameSaveData save, out string message)
    {
        if (save == null) { message = "Dados do Nexus indisponíveis."; return false; }
        if (save.activeMission != null) { message = "Retorne da missão antes de costurar a bolsa."; return false; }
        bool facility = NexusBaseRules.FindFirst(save, NexusBuildingType.Carpentry) != null ||
            NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) != null;
        if (!facility) { message = "A bolsa requer Carpintaria ou Oficina de Equipamentos construída."; return false; }
        if (save.gold < LeatherBagGoldCost) { message = "A bolsa exige " + LeatherBagGoldCost + " ouro."; return false; }
        if (RankedMaterialRules.Count(save, RankedMaterialKind.Leather, EquipmentRank.F) < LeatherBagLeatherCost ||
            RankedMaterialRules.Count(save, RankedMaterialKind.Wood, EquipmentRank.F) < LeatherBagWoodCost)
        { message = "A bolsa exige Couro Curtido x3 e Madeira Comum x2."; return false; }
        RankedMaterialRules.TryConsume(save, RankedMaterialKind.Leather, EquipmentRank.F, LeatherBagLeatherCost, out _);
        RankedMaterialRules.TryConsume(save, RankedMaterialKind.Wood, EquipmentRank.F, LeatherBagWoodCost, out _);
        save.gold -= LeatherBagGoldCost;
        if (save.cargoItems == null) save.cargoItems = new List<CargoItemInstance>();
        save.cargoCraftingSequence = Math.Max(0, save.cargoCraftingSequence) + 1;
        var item = new CargoItemInstance
        {
            instanceId = "cargo_leather_belt_" + save.cargoCraftingSequence.ToString("D4"),
            type = CargoItemType.LeatherWaistBag,
            displayName = "Bolsa de cintura de couro",
            rank = ProductionRankRules.Clamp(EquipmentRank.E, ProductionRankRules.Limit(
                NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) ?? NexusBaseRules.FindFirst(save, NexusBuildingType.Carpentry),
                ProductionRankRules.WorkerSkill(save, NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) ??
                    NexusBaseRules.FindFirst(save, NexusBuildingType.Carpentry), HeroAptitudeType.Carpentry, out _),
                CraftingMode.Automatic, CraftingDifficulty.Normal, (int)RankedMaterialRules.FixedRank(RankedMaterialKind.Leather))),
            smallConsumableCapacity = 3,
            mediumConsumableCapacity = 1,
            generalItemCapacity = 2,
            protectionPercent = 45,
            durability = 100
        };
        save.cargoItems.Add(item);
        message = "Bolsa de cintura de couro criada • 3 consumíveis pequenos OU 1 médio • 2 itens gerais.";
        return true;
    }

    public static string DescribeLoadout(GameSaveData save, HeroInstance hero)
    {
        if (hero == null) return "CARGA INDISPONÍVEL";
        EnsureHero(hero);
        int capacity = ConsumableUnitCapacity(save, hero);
        if (hero.carriedConsumableIds.Count == 0) return "CARGA 0/" + capacity + " • nenhum consumível";
        var names = new List<string>();
        foreach (string id in hero.carriedConsumableIds)
        {
            PotionInstance potion = MagicFacilityRules.Find(save, id);
            if (potion != null) names.Add(potion.displayName + " (" + SizeName(potion.size) + ")");
        }
        return "CARGA " + UsedUnits(save, hero) + "/" + capacity + " • " + string.Join(" • ", names.ToArray());
    }

    public static string CargoDescription(GameSaveData save, HeroInstance hero)
    {
        CargoItemInstance cargo = hero == null ? null : Find(save, hero.equippedCargoId);
        return cargo == null ? "ITEM DE CARGA • NENHUM (1 pequeno)" :
            "ITEM DE CARGA • " + cargo.displayName.ToUpperInvariant() + " • 3 pequenos OU 1 médio • gerais 2";
    }

    public static List<MissionConsumableState> BuildMissionLoadout(GameSaveData save, HeroInstance hero)
    {
        EnsureHero(hero);
        var result = new List<MissionConsumableState>();
        CargoItemInstance cargo = Find(save, hero == null ? null : hero.equippedCargoId);
        for (int i = 0; hero != null && i < hero.carriedConsumableIds.Count; i++)
        {
            PotionInstance potion = MagicFacilityRules.Find(save, hero.carriedConsumableIds[i]);
            if (potion == null) continue;
            EnsurePotion(potion);
            int chance = Math.Max(1, potion.fragilityPercent - (cargo == null ? 0 : cargo.protectionPercent / 12));
            result.Add(new MissionConsumableState
            {
                instanceId = potion.instanceId, displayName = potion.displayName, type = potion.type,
                size = potion.size, potency = potion.potency, durationSeconds = potion.durationSeconds,
                breakChancePercent = chance, slotIndex = i
            });
        }
        return result;
    }

    public static void SyncActiveConsumable(CombatUnit unit)
    {
        if (unit == null) return;
        MissionConsumableState state = unit.carriedConsumables == null ? null :
            unit.carriedConsumables.Find(item => item != null && !item.used && !item.broken);
        if (state == null)
        {
            unit.consumableId = null; unit.consumablePotency = 0; unit.consumableDuration = 0;
            unit.consumableUsed = true; return;
        }
        unit.consumableId = state.instanceId; unit.consumableType = state.type;
        unit.consumablePotency = state.potency; unit.consumableDuration = state.durationSeconds;
        unit.consumableUsed = false;
    }

    public static MissionConsumableState ActiveConsumable(CombatUnit unit) => unit == null || unit.carriedConsumables == null ? null :
        unit.carriedConsumables.Find(item => item != null && !item.used && !item.broken && item.instanceId == unit.consumableId);

    public static void ActivateConsumable(CombatUnit unit, MissionConsumableState state)
    {
        if (unit == null || state == null) return;
        unit.consumableId = state.instanceId; unit.consumableType = state.type;
        unit.consumablePotency = state.potency; unit.consumableDuration = state.durationSeconds;
        unit.consumableUsed = false;
    }

    public static bool BreaksDuringHandling(MissionRun run, CombatUnit unit, MissionConsumableState state)
    {
        if (run == null || unit == null || state == null) return false;
        int seed = unchecked(run.seed ^ unit.visualSeed * 48611 ^ state.slotIndex * 104729 ^ unit.consumableHandlingSequence * 7919);
        unit.consumableHandlingSequence++;
        return new DeterministicRandom(seed).Range(0, 100) < Math.Max(0, state.breakChancePercent);
    }

    public static MissionConsumableState TryBreakFromImpact(MissionRun run, CombatUnit unit, int damage)
    {
        if (run == null || unit == null || unit.enemy || unit.carriedConsumables == null ||
            damage < Math.Max(5, unit.maxHp / 9)) return null;
        MissionConsumableState state = unit.carriedConsumables.Find(item => item != null && !item.used && !item.broken);
        if (state == null) return null;
        int chance = Math.Max(1, state.breakChancePercent / 3);
        int seed = unchecked(run.seed ^ unit.visualSeed * 13007 ^ unit.injuryHitCount * 65537 ^ state.slotIndex * 7919);
        if (new DeterministicRandom(seed).Range(0, 100) >= chance) return null;
        state.broken = true;
        SyncActiveConsumable(unit);
        return state;
    }

    public static void SettleMissionLoadout(GameSaveData save, HeroInstance hero, CombatUnit unit, List<string> consequences)
    {
        if (save == null || hero == null || unit == null || unit.carriedConsumables == null) return;
        EnsureHero(hero);
        foreach (MissionConsumableState state in unit.carriedConsumables)
        {
            if (state == null || !state.used && !state.broken) continue;
            PotionInstance potion = MagicFacilityRules.Find(save, state.instanceId);
            if (potion != null) potion.quantity = Math.Max(0, potion.quantity - 1);
            int carriedIndex = hero.carriedConsumableIds.FindIndex(id => id == state.instanceId);
            if (carriedIndex >= 0) hero.carriedConsumableIds.RemoveAt(carriedIndex);
            if (consequences != null) consequences.Add(hero.displayName + (state.broken ?
                " quebrou acidentalmente " + state.displayName + " durante o manuseio." :
                " consumiu " + state.displayName + " durante a missão."));
        }
        SyncLegacyAlias(hero);
    }

    static void TrimToCapacity(GameSaveData save, HeroInstance hero)
    {
        EnsureHero(hero);
        while (hero.carriedConsumableIds.Count > 0 && UsedUnits(save, hero) > ConsumableUnitCapacity(save, hero))
            hero.carriedConsumableIds.RemoveAt(hero.carriedConsumableIds.Count - 1);
        if (MediumConsumableCapacity(save, hero) <= 0)
            hero.carriedConsumableIds.RemoveAll(id =>
            {
                PotionInstance potion = MagicFacilityRules.Find(save, id);
                return potion != null && potion.size != ConsumableSize.Small;
            });
        SyncLegacyAlias(hero);
    }

    static int AssignedCopies(GameSaveData save, string potionId)
    {
        int count = 0;
        if (save == null || save.heroes == null) return count;
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null) continue;
            EnsureHero(hero);
            foreach (string id in hero.carriedConsumableIds) if (id == potionId) count++;
        }
        return count;
    }

    static void SyncLegacyAlias(HeroInstance hero)
    {
        if (hero == null) return;
        hero.equippedConsumableId = hero.carriedConsumableIds != null && hero.carriedConsumableIds.Count > 0 ?
            hero.carriedConsumableIds[0] : null;
    }

    static int UnitCost(ConsumableSize size) => size == ConsumableSize.Small ? 1 : size == ConsumableSize.Medium ? 3 : 5;
    public static string SizeName(ConsumableSize size) => size == ConsumableSize.Small ? "pequeno" : size == ConsumableSize.Medium ? "médio" : "grande";
}
