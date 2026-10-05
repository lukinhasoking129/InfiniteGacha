using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V070DomainChecks
{
    static int checks;
    static void Check(bool valid, string message) { checks++; if (!valid) throw new InvalidOperationException(message); }
    public static GameSaveData Fixture()
    {
        var save = V069DomainChecks.Fixture(); save.equipmentInventory.Clear(); save.rankedMaterials.Clear();
        foreach (var hero in save.heroes)
        {
            hero.race = HeroRace.Human; hero.strength = 20; hero.intelligence = 12; hero.resistance = 18; hero.agility = 16;
            hero.equippedMainHandId = hero.equippedWeaponId = hero.equippedArmorId = hero.equippedOffHandId = hero.storedSecondaryWeaponId = null;
            hero.mentalStateVersion = MentalStateRules.CurrentVersion; hero.mentalState = MentalState.Stable;
            EquipmentGachaRules.RefreshHeroBonuses(save, hero);
        }
        save.equipmentInventory.Add(Item("sword", HeroWeapon.Sword, 4));
        save.equipmentInventory.Add(Item("bow", HeroWeapon.Bow, 2));
        save.equipmentInventory.Add(Item("shield", HeroWeapon.Shield, 1));
        save.equipmentInventory.Add(new EquipmentInstance { instanceId = "armor", displayName = "Armadura de teste",
            kind = EquipmentKind.Armor, armor = HeroArmor.Leather, resistanceBonus = 6, agilityBonus = 2,
            rankVersion = 1, conditionVersion = 1, maxDurability = 100, durability = 100, sharpness = 100 });
        foreach (RankedMaterialKind kind in Enum.GetValues(typeof(RankedMaterialKind)))
            RankedMaterialRules.Add(save, kind, RankedMaterialRules.FixedRank(kind), 3, "V070 fixture");
        save.towerChallenges = new TowerChallengeSave { regenerationStones = 2 };
        return save;
    }
    static EquipmentInstance Item(string id, HeroWeapon weapon, int strength) => new EquipmentInstance {
        instanceId = id, displayName = id, kind = EquipmentKind.Weapon, weapon = weapon, strengthBonus = strength,
        rankVersion = 1, conditionVersion = 1, maxDurability = 100, durability = 100, sharpness = 100 };
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0; Equipment(); Stock(); Capacity(); Migration();
            foreach (var entry in GameText.ReadDocument("pt-BR").entries.Where(e => e.key.StartsWith("items70.")))
                Check(GameText.HasKey(entry.key, "en"), "Missing EN: " + entry.key);
            Directory.CreateDirectory("Docs/0.70.0"); File.WriteAllText("Docs/0.70.0/domain-result.txt", "PASS " + checks);
            Debug.Log("V070_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Equipment()
    {
        var save = Fixture(); var hero = save.heroes[0]; string initial = JsonUtility.ToJson(save);
        Check(EquipmentChangePreview.TryCreate(save, hero.instanceId, "sword", EquipmentSlot.MainHand, out var preview, out _), "Sword preview failed");
        Check(preview.before.strength == 20 && preview.after.strength == 24, "Incorrect before/after total");
        Check(JsonUtility.ToJson(save) == initial, "Preview mutated live hero/items/RNG");
        Check(preview.ComparisonText().Contains("20 → 24") && preview.ComparisonText().Contains("+4"), "Unclear delta");
        var actual = JsonUtility.FromJson<GameSaveData>(initial);
        // JsonUtility expands an inline null MissionRun into an empty object.
        // This is an idle fixture, not a loaded/in-progress expedition.
        actual.activeMission = save.activeMission;
        Check(EquipmentGachaRules.Equip(actual, hero.instanceId, "sword", EquipmentSlot.MainHand, out var reason), "Actual equip rejected preview: " + reason);
        Check(preview.after.Equals(EquipmentChangePreview.Attributes.Read(actual.heroes[0])), "Preview differs from authoritative equip");
        Check(EquipmentChangePreview.TryCreate(save, save.heroes[2].instanceId, "armor", EquipmentSlot.Armor, out var armor, out _), "Other team hero blocked");
        Check(armor.after.resistance > armor.before.resistance && armor.after.agility > armor.before.agility, "Armor changes omitted");
        Check(save.activePartyIndex == 0 && save.partyHeroIds.Contains(hero.instanceId), "Preview switched active mission team");
        Check(!EquipmentChangePreview.CanEdit(save, save.heroes[5].instanceId), "Free hero allowed from sheet");
        save.activeMission = new MissionRun();
        Check(!EquipmentChangePreview.TryCreate(save, hero.instanceId, "sword", EquipmentSlot.MainHand, out _, out _), "Mission allowed equip");
        save.activeMission = null; save.equipmentInventory[0].personalHeroId = save.heroes[1].instanceId;
        Check(!EquipmentChangePreview.TryCreate(save, hero.instanceId, "sword", EquipmentSlot.MainHand, out _, out _), "Personal ownership ignored");
        save.equipmentInventory[0].personalHeroId = null; save.heroes[1].equippedMainHandId = "sword";
        Check(!EquipmentChangePreview.TryCreate(save, hero.instanceId, "sword", EquipmentSlot.MainHand, out _, out _), "Other owner's gear stolen");
        save.heroes[1].equippedMainHandId = null;
        EquipmentGachaRules.Equip(save, hero.instanceId, "shield", EquipmentSlot.OffHand, out _);
        Check(EquipmentChangePreview.TryCreate(save, hero.instanceId, "bow", EquipmentSlot.MainHand, out var bow, out _), "Two-hand preview failed");
        Check(bow.offhandReleased && bow.offAfter == null, "Implicit shield removal missing");
        hero.stress = 60; MentalStateRules.Refresh(hero);
        Check(EquipmentChangePreview.TryCreate(save, hero.instanceId, "armor", EquipmentSlot.Armor, out armor, out _), "Mental-state preview failed");
        actual = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
        actual.activeMission = save.activeMission;
        EquipmentGachaRules.Equip(actual, hero.instanceId, "armor", EquipmentSlot.Armor, out _);
        Check(armor.after.Equals(EquipmentChangePreview.Attributes.Read(actual.heroes[0])), "Mental rounding mismatch");
        Check(!preview.SameOutcome(armor), "Stale outcomes accepted");
        Check(EquipmentChangePreview.TryCreate(actual, hero.instanceId, null, EquipmentSlot.Armor, out var removed, out _), "Unequip preview failed");
        Check(removed.armorAfter == null && removed.after.resistance < removed.before.resistance, "Removal delta missing");
    }
    static void Stock()
    {
        var save = Fixture(); string initial = JsonUtility.ToJson(save); var rows = MaterialInventoryProjection.All(save);
        foreach (RankedMaterialKind kind in Enum.GetValues(typeof(RankedMaterialKind)))
            Check(rows.Count(r => r.id == kind.ToString() && r.quantity == 3) == 1, "Stock omitted/duplicated " + kind);
        foreach (var row in rows)
        {
            Check(GameText.HasKey(row.recipeKey, "pt-BR"), "Missing recipe use " + row.id);
            Check(MaterialInventoryProjection.Matches(row, -1, -1, -1), "All filter hides stock");
            Check(MaterialInventoryProjection.Matches(row, (int)row.type, row.rank < 0 ? 8 : row.rank, -1), "Type/rank mismatch");
        }
        var advent = rows.Find(r => r.id == RankedMaterialKind.AdventStone.ToString());
        Check(advent.uses == MaterialUse.Future, "Reserved stone falsely listed as ingredient");
        Check(rows.Exists(r => r.id == "construction" && r.quantity == save.nexusMaterials && r.rank < 0), "Construction stock combined with ranked items");
        Check(rows.Exists(r => r.id == "regeneration" && r.quantity == 2), "Replay catalyst omitted");
        Check(JsonUtility.ToJson(save) == initial, "Stock browse changed save/RNG");
        save.rankedMaterials.Add(new RankedMaterialInstance { kind = RankedMaterialKind.Wood, quantity = 5 });
        Check(MaterialInventoryProjection.All(save).Find(r => r.id == "Wood").quantity == 8, "Legacy split stacks not aggregated");
    }
    static void Capacity()
    {
        var save = Fixture(); save.nexusBuildings.Clear(); save.gold = 1210;
        Check(save.gold == 1210 && NexusEconomyRules.CanReceiveGold(save, 5000), "Uncapped gold rejected");
        var arsenal = new NexusBuildingState { instanceId = "storage", type = NexusBuildingType.Forge, level = 1, storedGold = 50 };
        save.nexusBuildings.Add(arsenal); Check(NexusEconomyRules.MaterialsCapacity(save) == 140, "Arsenal material capacity changed");
        arsenal.level = 2; Check(NexusEconomyRules.MaterialsCapacity(save) == 240, "Upgrade material capacity changed");
        arsenal.type = NexusBuildingType.EquipmentWorkshop; Check(NexusEconomyRules.MaterialsCapacity(save) == 440, "Fusion material capacity changed");
        save.gold = 4000; Check(NexusEconomyRules.TryCollect(save, "storage", out _) && save.gold == 4050 && arsenal.storedGold == 0, "Gold collection discarded overflow");
        save.gold = 3490; arsenal.storedGold = 50; Check(NexusEconomyRules.TryCollect(save, "storage", out _) && save.gold == 3540 && arsenal.storedGold == 0, "Collection still capped at 3500");
    }
    static void Migration()
    {
        var previous = Fixture(); previous.gold = 4321; string initial = JsonUtility.ToJson(previous);
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(previous, false);
            GameSaveService.Reload(); var loaded = GameSaveService.Current;
            Check(GameSaveData.LatestVersion == 46 && loaded.gold == 4321 && loaded.gems == previous.gems, "Schema/balance changed");
            Check(loaded.randomState == previous.randomState && loaded.equipmentRandomState == previous.equipmentRandomState, "RNG changed");
            Check(loaded.heroes.Count == previous.heroes.Count && loaded.equipmentInventory.Count == previous.equipmentInventory.Count, "Inventory lost");
            Check(loaded.partyPresets.SelectMany(p => p.heroIds).SequenceEqual(previous.partyPresets.SelectMany(p => p.heroIds)), "Teams lost");
            Check(loaded.missionReplays.Count == previous.missionReplays.Count && loaded.towerFloorRecords.Count == previous.towerFloorRecords.Count, "Tower/replays lost");
        }
        Check(JsonUtility.ToJson(previous) == initial, "Migration changed input save");
    }
}
