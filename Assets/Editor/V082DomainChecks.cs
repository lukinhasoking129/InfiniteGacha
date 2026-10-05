using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// Isolated lifecycle regressions; never writes to the personal campaign.
public static class V082DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static GameSaveData Fixture()
    {
        var s = V057DomainChecks.Fixture();
        s.ftue = null; s.story = null; s.activeMission = null; s.tutorialCompleted = true;
        s.nexusBuildings.RemoveAll(b => b.type == NexusBuildingType.MemoryHall);
        s.heroMemorials.Clear(); s.gems = 100; s.nexusMaterials = 1000;
        for (int i = 0; i < 2; i++)
        {
            var h = s.heroes[i];
            foreach (var slot in new[] { EquipmentSlot.OffHand, EquipmentSlot.Armor, EquipmentSlot.StoredSecondary })
            {
                var item = new EquipmentInstance { instanceId = "lifecycle82-" + i + "-" + slot,
                    displayName = slot.ToString(), kind = slot == EquipmentSlot.Armor ? EquipmentKind.Armor : EquipmentKind.Weapon,
                    weapon = slot == EquipmentSlot.OffHand ? HeroWeapon.Shield : slot == EquipmentSlot.StoredSecondary ? HeroWeapon.Dagger : HeroWeapon.None,
                    armor = slot == EquipmentSlot.Armor ? HeroArmor.Leather : HeroArmor.None,
                    rankVersion = 1, rank = EquipmentRank.C, strengthBonus = 2, resistanceBonus = 3,
                    conditionVersion = 1, durability = 70, maxDurability = 80, sharpness = 88, rust = 5 };
                s.equipmentInventory.Add(item);
                if (!EquipmentGachaRules.Equip(s, h.instanceId, item.instanceId, slot, out string why)) throw new InvalidOperationException(why);
            }
        }
        s.Upgrade(); return s;
    }
    public static bool BuildHall(GameSaveData s, out string message)
    {
        s.facilityPerformanceResearchLevel = 10;
        for (int x = -5; x <= 5; x++) for (int z = -5; z <= 5; z++)
            if (NexusBaseRules.TryPlace(s, NexusBuildingType.MemoryHall, x, z, out _, out message)) return true;
        message = "No legal Hall position in isolated fixture"; return false;
    }
    public static void SetCurrent(GameSaveData s) => typeof(GameSaveService)
        .GetField("current", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, s);
    public static string[] Gear(HeroInstance h) => new[] { h.equippedMainHandId, h.equippedOffHandId, h.storedSecondaryWeaponId, h.equippedArmorId };
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0; Removal(); Death(); Legacy(); Roster(); Texts();
            Directory.CreateDirectory("Docs/0.82.0");
            File.WriteAllText("Docs/0.82.0/domain-result.txt", "PASS " + checks + "\nFour slots, removal, death escrow, Hall construction, annihilation, legacy migration, living roster, RNG.\n");
            Debug.Log("V082_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Removal()
    {
        var s = Fixture(); SetCurrent(s); var h = s.heroes[0]; var ids = Gear(h);
        string items = JsonUtility.ToJson(s.equipmentInventory[0]); int count = s.equipmentInventory.Count, rng = s.randomState;
        var root = new GameObject("LifecyclePartyFixture");
        try
        {
            var inventory = root.AddComponent<InventoryManager>();
            // Awake is not invoked for this non-ExecuteAlways component in EditMode.
            typeof(InventoryManager).GetField("heroes", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(inventory, s.heroes);
            var party = root.AddComponent<PartyManager>(); party.Initialize(inventory);
            Check(party.SwitchTeam(1, out _) && ids.SequenceEqual(Gear(h)), "Switching teams unequipped another team");
            Check(party.SwitchTeam(0, out _) && party.Toggle(h.instanceId, out _), "Real remove path failed");
            Check(!party.Contains(h.instanceId) && h.isAlive && s.heroes.Contains(h), "Removal deleted hero");
            Check(Gear(h).All(string.IsNullOrEmpty) && string.IsNullOrEmpty(h.equippedWeaponId), "Slot/legacy alias still locked");
            Check(h.weapon == HeroWeapon.None && h.armor == HeroArmor.None && h.offHandWeapon == HeroWeapon.None, "Visible equipment remains");
            Check(h.equipmentStrengthBonus == 0 && h.equipmentResistanceBonus == 0, "Equipment bonuses remain");
            Check(s.equipmentInventory.Count == count && s.equipmentInventory.Select(i => i.instanceId).Distinct().Count() == count, "Gear duplicated/deleted");
            for (int i = 0; i < ids.Length; i++)
            {
                var slot = new[] {EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.StoredSecondary, EquipmentSlot.Armor}[i];
                Check(EquipmentGachaRules.AvailableFor(s, s.heroes[2], slot).Any(item => item.instanceId == ids[i]), "Returned gear unavailable: " + slot);
            }
            s.Upgrade(); Check(s.equipmentInventory.Count == count && Gear(h).All(string.IsNullOrEmpty), "Reload recreated unequipped legacy gear");
            Check(s.randomState == rng && JsonUtility.ToJson(EquipmentGachaRules.Find(s, ids[0])) == items, "Removal modified RNG or item state");
            Check(party.Toggle(h.instanceId, out _) && Gear(h).All(string.IsNullOrEmpty), "Readding equipped gear implicitly");
            s.activeMission = V057DomainChecks.Run(s); string before = JsonUtility.ToJson(s);
            Check(!party.Toggle(h.instanceId, out _) && JsonUtility.ToJson(s) == before, "Removal allowed during mission");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
    static void Death()
    {
        var s = Fixture(); var h = s.heroes[0]; var ids = Gear(h);
        var before = ids.Select(id => JsonUtility.ToJson(EquipmentGachaRules.Find(s, id))).ToArray();
        var run = V057DomainChecks.Run(s); MortalityRules.MarkDead(run, run.heroes[0], HeroDeathCause.Hemorrhage);
        run.phase = MissionPhase.Victory; Check(CampaignRules.SettleMission(s, out _), "Mission did not settle");
        var r = MemorialRules.Find(s, h.instanceId);
        Check(!h.isAlive && r != null && r.equipmentState == MemorialEquipmentState.AwaitingCollection, "Death/archive missing");
        Check(r.equipment.Count == 4 && ids.All(id => EquipmentGachaRules.Find(s, id) == null), "Dead equipment not held in escrow");
        Check(Gear(h).All(string.IsNullOrEmpty) && !MemorialRules.Collect(s, r.id, false, out _), "Unbuilt Hall released gear");
        int rng = s.randomState;
        Check(BuildHall(s, out string why), "Hall could not be constructed: " + why);
        Check(MemorialRules.HasHall(s) && MemorialRules.Collect(s, r.id, false, out _), "Constructed Hall cannot collect");
        Check(r.equipmentState == MemorialEquipmentState.Collected && !MemorialRules.Collect(s, r.id, false, out _), "Collection duplicated");
        for (int i = 0; i < ids.Length; i++) Check(JsonUtility.ToJson(EquipmentGachaRules.Find(s, ids[i])) == before[i], "Recovered equipment changed");
        Check(!h.isAlive && s.randomState == rng && r.appearanceSnapshot.equippedMainHandId == ids[0], "Collection resurrected hero/changed portrait/RNG");
        var wipe = Fixture(); run = V057DomainChecks.Run(wipe); run.isSpecialMission = true; run.phase = MissionPhase.Defeat;
        Check(CampaignRules.SettleMission(wipe, out _) && BuildHall(wipe, out _), "Wipe fixture failed");
        Check(wipe.heroes.All(hero => !hero.isAlive) && wipe.heroMemorials.All(record => record.equipmentState == MemorialEquipmentState.Lost), "Annihilation preserved recoverable gear");
        Check(!MemorialRules.Collect(wipe, wipe.heroMemorials[0].id, false, out _), "Hall recovered annihilated gear");
    }
    static void Legacy()
    {
        using (GameSaveService.OpenIsolatedValidationStore()) LegacyDisk();
    }
    static void LegacyDisk()
    {
        var s = Fixture(); var h = s.heroes[0]; var ids = Gear(h); h.isAlive = false; h.deathFloor = 4;
        s.saveVersion = 46; int gold = s.gold, gems = s.gems, rng = s.randomState;
        string[] items = ids.Select(id => JsonUtility.ToJson(EquipmentGachaRules.Find(s, id))).ToArray();
        s.Upgrade(); var r = MemorialRules.Find(s, h.instanceId);
        Check(r.legacyRecord && r.deathUtcTicks == 0 && r.equipment.Count == 4 && r.equipmentState == MemorialEquipmentState.AwaitingCollection, "Legacy items remain locked / false death date");
        Check(r.appearanceSnapshot.equippedMainHandId == ids[0] && Gear(h).All(string.IsNullOrEmpty), "Legacy visual snapshot lost");
        for (int i = 0; i < ids.Length; i++) Check(JsonUtility.ToJson(r.equipment.Find(item => item.instanceId == ids[i])) == items[i], "Legacy item data changed: " + ids[i]);
        SetCurrent(s); GameSaveService.Save(); GameSaveService.Reload(); s = GameSaveService.Current; r = MemorialRules.Find(s, h.instanceId);
        Check(s.saveVersion == 46 && s.gold == gold && s.gems == gems && s.randomState == rng && !s.heroes[0].isAlive, "Legacy reload lost progress");
        Check(s.heroMemorials.Count == 1 && r.equipment.Count == 4 && ids.All(id => EquipmentGachaRules.Find(s, id) == null), "Legacy escrow duplicated on load");
        Check(!MemorialRules.Collect(s, r.id, false, out _) && BuildHall(s, out _) && MemorialRules.Collect(s, r.id, false, out _), "Legacy recovery still impossible");
        GameSaveService.Save(); GameSaveService.Reload(); s = GameSaveService.Current;
        Check(MemorialRules.Find(s, r.id).equipmentState == MemorialEquipmentState.Collected && ids.All(id => EquipmentGachaRules.Find(s, id) != null), "Recovered items not durable");
    }
    static void Roster()
    {
        var s = Fixture(); var list = new List<HeroInstance>(); s.heroes[0].isAlive = false;
        for (int sort = 0; sort < 3; sort++)
        {
            HeroRosterProjection.Fill(list, s.heroes, s, -1, -1, sort, "");
            Check(list.Count == 2 && list.All(h => h.isAlive) && HeroRosterProjection.LivingCount(s.heroes) == 2, "Dead hero exposed in roster");
        }
        s.heroes.ForEach(h => h.isAlive = false); HeroRosterProjection.Fill(list, s.heroes, s, -1, -1, 0, "");
        Check(list.Count == 0 && HeroRosterProjection.LivingCount(s.heroes) == 0 && s.heroes.Count == 3, "Empty roster deleted archive sources");
    }
    static void Texts()
    {
        foreach (var language in new[] {"pt-BR", "en"})
        {
            GameText.SetLocale(language, false);
            foreach (var key in new[] {"removed", "hallRequired", "retained"})
                Check(GameText.Get("lifecycle82." + key, GameText.Arg("name", "Lia")) != "lifecycle82." + key, "Missing translation");
        }
        GameText.SetLocale("pt-BR", false);
    }
}
