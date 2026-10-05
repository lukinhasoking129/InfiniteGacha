using System;
using System.Collections.Generic;
using UnityEngine;

/// Persistent mortality/escrow. Annihilation is determined across all deployed teams, including near-death timers.
public static class MemorialRules
{
    public static HeroMemorialRecord Find(GameSaveData save, string id) => save?.heroMemorials?.Find(r => r != null && (r.id == id || r.heroId == id));
    public static bool HasHall(GameSaveData save) => save?.nexusBuildings != null &&
        save.nexusBuildings.Exists(b => b != null && b.type == NexusBuildingType.MemoryHall && b.level > 0);

    public static void UpgradeSave(GameSaveData save)
    {
        if (save == null) return;
        if (save.heroMemorials == null) save.heroMemorials = new List<HeroMemorialRecord>();
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null) continue;
            if (!hero.isAlive)
            {
                hero.currentHealth = 0;
                if (Find(save, hero.instanceId) == null)
                {
                    var record = Snapshot(save, hero, null);
                    record.legacyRecord = true;
                    record.equipmentState = MemorialEquipmentState.LegacyRetained;
                    record.deathUtcTicks = 0; // Unknown historical date, never invent migration as date of death.
                    record.campaignDay = 0;
                    save.heroMemorials.Add(record);
                }
                HeroMemorialRecord retained = Find(save, hero.instanceId);
                // Legacy inventory stays untouched during an active historical run.
                // Once home, release dead slot locks into recoverable, persistent escrow.
                // Never reopen collected/lost records or invent a survivor/date of death.
                if (save.activeMission == null && retained.equipmentState == MemorialEquipmentState.LegacyRetained)
                {
                    TransferEquipment(save, hero, retained);
                    EquipmentGachaRules.RefreshHeroBonuses(save, hero);
                    hero.weaponSlotVersion = 2;
                    retained.equipmentState = MemorialEquipmentState.AwaitingCollection;
                }
            }
        }
        // Existing active runs/replays keep version 0; only the next expedition uses new rules.
        save.mortalityRulesVersion = MortalityRules.CurrentVersion;
    }

    public static void Settle(GameSaveData save, MissionRun run)
    {
        if (save == null || run == null || run.isTutorialReplay || run.mortalitySettled || !MortalityRules.Enabled(run)) return;
        run.mortalitySettled=true;
        if (save.heroMemorials == null) save.heroMemorials = new List<HeroMemorialRecord>();
        CombatUnit carrier = run.heroes.Find(u => u != null && !u.dead &&
            (!u.nearDeath || u.bleedOutTime > 0) && (u.hp > 0 || u.nearDeath));
        foreach (CombatUnit unit in run.heroes)
        {
            if (unit == null || !unit.dead) continue;
            HeroInstance hero = save.heroes.Find(h => h != null && h.instanceId == unit.id);
            if (hero == null || hero.isAlive || Find(save, hero.instanceId) != null) continue;
            HeroMemorialRecord record = Snapshot(save, hero, run);
            record.cause = unit.fatalCause;
            if (record.cause == HeroDeathCause.Unknown) record.cause = !string.IsNullOrEmpty(unit.lastFriendlyAttackerName) ?
                HeroDeathCause.FriendlyFire : run.isSpecialMission && run.phase == MissionPhase.Defeat ?
                HeroDeathCause.SpecialMissionFailure : HeroDeathCause.FatalWound;
            record.causeText = GameText.GetSource(MortalityRules.CauseKey(record.cause));
            record.deathUtcTicks = DateTime.UtcNow.Ticks; // Metadata only, not used by simulation/relic RNG.
            record.survivingCarrierId = carrier?.id;
            record.equipmentState = carrier == null ? MemorialEquipmentState.Lost : MemorialEquipmentState.AwaitingCollection;
            TransferEquipment(save, hero, record);
            TransferConsumables(save, hero, unit, record);
            save.heroMemorials.Add(record);
        }
        if (MortalityRules.Enabled(run)) MissionMentalRules.SettleBereavement(save, run);
    }

    static HeroMemorialRecord Snapshot(GameSaveData save, HeroInstance hero, MissionRun run)
    {
        var record = new HeroMemorialRecord {
            id = "memorial-" + hero.instanceId, heroId = hero.instanceId, name = hero.displayName,
            heroClass = hero.heroClassName, stars = hero.starGrade, floor = hero.deathFloor,
            campaignDay = save.campaignDay, causeText = hero.deathReason,
            appearanceSnapshot = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero)),
            equipmentState = MemorialEquipmentState.LegacyRetained
        };
        PartyPresetState group = save.partyPresets?.Find(p => p != null && p.heroIds != null && p.heroIds.Contains(hero.instanceId));
        record.teamName = group?.name ?? GameText.GetSource("memorial.team.unknown");
        MemorialRelicRules.Generate(record, hero);
        return record;
    }

    static void TransferEquipment(GameSaveData save, HeroInstance hero, HeroMemorialRecord record)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal) { hero.equippedMainHandId, hero.equippedWeaponId,
            hero.equippedOffHandId, hero.equippedArmorId, hero.storedSecondaryWeaponId };
        foreach (string id in ids)
        {
            if (string.IsNullOrEmpty(id)) continue;
            EquipmentInstance item = EquipmentGachaRules.Find(save, id);
            if (item == null) continue;
            // Malformed shared slots must never take an item from a returning living hero.
            if (save.heroes.Exists(h => h != null && h.isAlive && Equipped(h, id))) continue;
            record.equipment.Add(item); save.equipmentInventory.Remove(item);
        }
        CargoItemInstance bag = save.cargoItems?.Find(c => c != null && c.instanceId == hero.equippedCargoId);
        if (bag != null && !save.heroes.Exists(h => h != null && h.isAlive && h.equippedCargoId == bag.instanceId))
        { record.cargo.Add(bag); save.cargoItems.Remove(bag); }
        // The snapshot keeps historical slots; live dead data must not mint replacement equipment in UpgradeInventory.
        hero.equippedMainHandId = hero.equippedWeaponId = hero.equippedOffHandId = hero.equippedArmorId = hero.storedSecondaryWeaponId = hero.equippedCargoId = null;
        hero.weapon = hero.offHandWeapon = HeroWeapon.None; hero.armor = HeroArmor.None;
        hero.weaponSlotVersion = 2;
    }

    static bool Equipped(HeroInstance hero, string id) => hero.equippedMainHandId == id || hero.equippedWeaponId == id ||
        hero.equippedOffHandId == id || hero.equippedArmorId == id || hero.storedSecondaryWeaponId == id;

    static void TransferConsumables(GameSaveData save, HeroInstance hero, CombatUnit unit, HeroMemorialRecord record)
    {
        if (unit.carriedConsumables != null) foreach (MissionConsumableState dose in unit.carriedConsumables)
        {
            if (dose == null || dose.used || dose.broken) continue;
            PotionInstance source = MagicFacilityRules.Find(save, dose.instanceId);
            if (source == null || source.quantity <= 0) continue;
            PotionInstance recovered = record.consumables.Find(p => p.instanceId == dose.instanceId);
            if (recovered == null)
            {
                recovered = JsonUtility.FromJson<PotionInstance>(JsonUtility.ToJson(source));
                recovered.quantity = 0; record.consumables.Add(recovered);
            }
            recovered.quantity++; source.quantity--;
        }
        hero.equippedConsumableId = null;
        hero.carriedConsumableIds?.Clear();
    }

    public static bool Collect(GameSaveData save, string recordId, bool throughCarrier, out string message)
    {
        HeroMemorialRecord record = Find(save, recordId);
        if (save == null || save.activeMission != null || record == null || record.equipmentState != MemorialEquipmentState.AwaitingCollection)
        { message = GameText.Get("memorial.collect.unavailable"); return false; }
        if (!HasHall(save) && !(throughCarrier && !string.IsNullOrEmpty(record.survivingCarrierId)))
        { message = GameText.Get("memorial.collect.hallRequired"); return false; }
        int count = 0;
        foreach (EquipmentInstance item in record.equipment)
        {
            if (EquipmentGachaRules.Find(save, item.instanceId) != null) continue;
            var recovered = JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));
            recovered.personalHeroId = null; // Preserve historical equipment, release the dead equip lock.
            save.equipmentInventory.Add(recovered); count++;
        }
        foreach (CargoItemInstance item in record.cargo)
            if (!save.cargoItems.Exists(c => c != null && c.instanceId == item.instanceId))
            { save.cargoItems.Add(JsonUtility.FromJson<CargoItemInstance>(JsonUtility.ToJson(item))); count++; }
        foreach (PotionInstance dose in record.consumables)
        {
            PotionInstance stack = MagicFacilityRules.Find(save, dose.instanceId);
            if (stack == null) save.potions.Add(JsonUtility.FromJson<PotionInstance>(JsonUtility.ToJson(dose)));
            else stack.quantity += dose.quantity;
            count += dose.quantity;
        }
        record.equipmentState = MemorialEquipmentState.Collected;
        GameEventBus.Publish(new MemorialEquipmentCollected(record.heroId, count));
        message = GameText.Get("memorial.collect.success", GameText.Arg("count", count));
        return true;
    }

    public static bool Tribute(GameSaveData save, string recordId)
    {
        HeroMemorialRecord record=Find(save,recordId);
        if(save==null || save.activeMission!=null || record==null || record.tributeSeen || !HasHall(save))return false;
        record.tributeSeen=true;
        int comfort=1+NexusBaseRules.FindFirst(save,NexusBuildingType.MemoryHall).level/3;
        foreach(HeroInstance hero in save.heroes)
            if(hero!=null && hero.isAlive && hero.bonds!=null && hero.bonds.Exists(b=>b!=null && b.targetHeroId==record.heroId && b.affinity>0))
            { hero.stress=Math.Max(0,hero.stress-comfort);MentalStateRules.Refresh(hero); }
        return true;
    }
}
