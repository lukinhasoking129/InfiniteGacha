using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static partial class V059DomainChecks
{
    static int checks;
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static NexusBuildingState Add(GameSaveData save, NexusBuildingType type, int x, int z, int level = 1)
    {
        var b = new NexusBuildingState { instanceId = "base59-" + type + "-" + save.nexusBuildings.Count,
            type = type, gridX = x, gridZ = z, level = level }; save.nexusBuildings.Add(b); return b;
    }
    public static GameSaveData Fixture(int heroes = 6)
    {
        var s = V057DomainChecks.Fixture(heroes); s.nexusBuildings.Clear();
        Add(s, NexusBuildingType.NexusCore, 0, 0); Add(s, NexusBuildingType.TowerGate, 0, 9);
        Add(s, NexusBuildingType.Inn, -3, 0); Add(s, NexusBuildingType.Altar, 3, 0);
        Add(s, NexusBuildingType.Temple, 3, 2); Add(s, NexusBuildingType.TrainingGround, -3, 2);
        Add(s, NexusBuildingType.Forge, 0, -3); Add(s, NexusBuildingType.MagicResearchLaboratory, -2, -3);
        s.gems = s.nexusMaterials = s.trainingSupplies = 10000; s.gold = 12000;
        s.facilityPerformanceResearchLevel = 1; s.activeMission = null;
        s.campaignDay = 1; s.lastHousingEvaluationDay = 0;
        SettlementRules.Install(s); return s;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolation flag required");
            SettlementContent.Validate(SettlementContent.Data);
            Migration(); Plaza(); Dormitories(); Complexes(); Rewards(); NeedsAndDeterminism();
            Directory.CreateDirectory("Docs/0.59.0"); File.WriteAllText("Docs/0.59.0/base-domain-checks.txt", "PASS " + checks + "\nVersioned base rules, migration, food, access, movement/fusion, rewards.\n");
            Debug.Log("V059_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Migration()
    {
        var old = V058DomainChecks.Fixture(); var before = JsonUtility.ToJson(old.heroes[0]);
        var buildings = JsonUtility.ToJson(new BuildingBox { entries = old.nexusBuildings });
        int rng = old.randomState, gems = old.gems, gold = old.gold, count = old.equipmentInventory.Count;
        int format = old.saveVersion, floor = old.highestTowerFloor;
        SettlementRules.Install(old);
        Check(old.gems == gems && old.gold == gold && old.randomState == rng && old.equipmentInventory.Count == count && old.highestTowerFloor == floor, "Migration lost progression");
        Check(before == JsonUtility.ToJson(old.heroes[0]) && old.saveVersion == format, "Migration changed hero or save envelope version");
        Check(buildings == JsonUtility.ToJson(new BuildingBox { entries = old.nexusBuildings }), "Migration changed existing buildings");
        string migrated = JsonUtility.ToJson(old); SettlementRules.Install(old);
        Check(migrated == JsonUtility.ToJson(old), "Installation not idempotent");
        var loaded = JsonUtility.FromJson<GameSaveData>(migrated); loaded.Upgrade();
        Check(loaded.settlement.accountExperience == old.settlement.accountExperience && loaded.settlement.residents.Count == old.settlement.residents.Count, "Reload lost nested base state");
        var future = JsonUtility.FromJson<GameSaveData>(migrated); future.settlement.rulesVersion = 2;
        string futureBefore = JsonUtility.ToJson(future); SettlementRules.Install(future);
        Check(futureBefore == JsonUtility.ToJson(future), "A future base schema was silently downgraded");
        // Inspect the personal save and backup in memory only. Never write either file.
        var report = new List<string>();
        string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "Low/DefaultCompany/InfiniteGacha/";
        foreach (string name in new[] { "infinite_gacha_save.json", "infinite_gacha_save.backup.json" })
        {
            string path = Path.Combine(root, name); if (!File.Exists(path)) continue;
            var personal = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path)); int pg = personal.gems, po = personal.gold, pr = personal.randomState;
            int heroes = personal.heroes.Count, items = personal.equipmentInventory.Count, replays = personal.missionReplays.Count;
            personal.Upgrade(); string protectedBefore = ProtectedProgress(personal); SettlementRules.Install(personal);
            Check(personal.gems == pg && personal.gold == po && personal.randomState == pr && personal.heroes.Count == heroes && personal.equipmentInventory.Count == items && personal.missionReplays.Count == replays, "Personal clone lost data");
            Check(protectedBefore == ProtectedProgress(personal), "Personal clone changed protected campaign/team/replay content");
            report.Add(name + ": coins/RNG/" + heroes + " heroes/" + items + " items/" + replays + " replays intact (read only)");
        }
        Directory.CreateDirectory("Docs/0.59.0"); File.WriteAllText("Docs/0.59.0/personal-migration-readonly.txt", string.Join("\n", report));
    }
    static string ProtectedProgress(GameSaveData save)
    {
        var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
        copy.settlement = null; copy.nexusBuildings = new List<NexusBuildingState>();
        return JsonUtility.ToJson(copy);
    }
    [Serializable] sealed class BuildingBox { public List<NexusBuildingState> entries; }
    static void Plaza()
    {
        var s = Fixture(); var core = NexusBaseRules.FindFirst(s, NexusBuildingType.NexusCore);
        Check(core.level == 1 && SettlementRules.RequiredInstallations(s, 2) == 3, "Half rule invalid");
        var installations = s.nexusBuildings.FindAll(SettlementRules.CountsForPlaza);
        for (int i = 0; i < 2; i++) { installations[i].level = 2; SettlementRules.RecordUpgrade(s, installations[i]); }
        Check(core.level == 1, "Plaza rose before half");
        installations[2].level = 2; SettlementRules.RecordUpgrade(s, installations[2]);
        Check(core.level == 2 && s.settlement.accountLevel == 1 && s.settlement.accountExperience == s.settlement.plazaExperience, "Plaza/account XP relation invalid");
        for (int i = 0; i < 3; i++) { installations[i].level = 3; SettlementRules.RecordUpgrade(s, installations[i]); }
        Check(core.level == 2 && SettlementRules.RequiredInstallations(s, 3) == 4, "Majority should exceed half");
        installations[3].level = 3; SettlementRules.RecordUpgrade(s, installations[3]);
        Check(core.level == 3 && s.settlement.accountLevel == 2 && SettlementRules.SectionCount(s) == 2, "Slow account/new section did not unlock");
        int xp = s.settlement.accountExperience; SettlementRules.RecordUpgrade(s, installations[3]);
        Check(xp == s.settlement.accountExperience && SettlementRules.SectionAt(s, 0, 20) == 1 && SettlementRules.IsWalkableArea(s, -1, 11), "Duplicate XP or unreachable section");
        int cash = s.gems; Check(!NexusBaseRules.TryUpgrade(s, core.instanceId, out _) && s.gems == cash, "Manual Plaza upgrade spends gems");
        Check(NexusBuildingCatalog.Get(NexusBuildingType.NexusCore).goldPerHour == 0, "Passive gold retained");
        var gate = NexusBaseRules.FindFirst(s, NexusBuildingType.TowerGate);
        Check(!NexusBaseRules.TryUpgrade(s, gate.instanceId, out _) && !NexusBaseRules.TryMove(s, gate.instanceId, 1, 1, out _), "Gate upgraded or moved freely");
        s.facilityPerformanceResearchLevel = 0;
        int style = s.nexusGroundStyle;
        Check(!NexusBaseRules.TryMove(s, installations[0].instanceId, -2, 0, out _) && NexusBaseRules.CycleGroundStyle(s) == style, "Locked customizer bypassed");
        Check(!NexusBaseRules.CanStartBuild(s, NexusBuildingType.BathHouse, out _), "Research unlock ignored");
        Check(NexusBaseRules.TryAutomaticPosition(s, "Residence", out _, out _, out _) == false || NexusBuildingCatalog.IsRetired(NexusBuildingType.Residence), "Retired structure visible");
        var early = Fixture();
        NexusBaseRules.FindFirst(early, NexusBuildingType.NexusCore).level = 2;
        early.settlement.accountExperience = 200; SettlementRules.Normalize(early);
        Check(SettlementRules.SectionCount(early) == 2 && NexusBaseRules.CoreLevel(early) == 2, "Early section fixture invalid");
        for (int z = 5; z <= 20; z++) Check(SettlementRules.IsWalkableArea(early, -1, z), "Gap in early northern bridge at " + z);
        early.settlement.accountExperience = 1200; SettlementRules.Normalize(early);
        Check(SettlementRules.SectionCount(early) == 3, "Eastern section missing");
        for (int x = 5; x <= 20; x++) Check(SettlementRules.IsWalkableArea(early, x, -1), "Gap in early eastern bridge at " + x);
    }
}
