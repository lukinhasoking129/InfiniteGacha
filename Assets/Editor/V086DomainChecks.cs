using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V086DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static GameSaveData Fixture(int seed)
    {
        // Match production order: identity before FTUE freezes starter floors.
        // V055's legacy fixture has already snapshotted floors in the old world;
        // overwriting its identity tests migration, not a newly created account.
        var save = new GameSaveData { worldSeed = seed, randomState = seed, gold = 1000, gems = 0,
            saveVersion = GameSaveData.LatestVersion };
        WorldGenerationRules.UpgradeSave(save);
        WorldIdentityRules.InitializeNew(save, true, true);
        NexusBaseRules.InitializeNewLayout(save); TutorialRules.InitializeNewSave(save);
        WorldIdentityRules.ResolveProcedural(save, TutorialRules.Hero(save));
        FtueRules.InitializeNew(save); save.ftue.skipped = true;
        TutorialRules.Hero(save).appearance = HeroIdentityRules.AppearanceFor(TutorialRules.Hero(save));
        return save;
    }
    public static List<HeroInstance> Party(GameSaveData save) => new List<HeroInstance> { TutorialRules.Hero(save) };
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
        try
        {
            checks = 0; WorldContentValidator.ValidateAll(); FreshStore(); Samples(); Migration(); Replays();
            Directory.CreateDirectory("Docs/0.86.0");
            File.WriteAllText("Docs/0.86.0/domain-checks.txt", "PASS " + checks + "\nActual world/Tower/dungeon/simulation/replay source.\n");
            Debug.Log("V086_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static string Cell(string value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
    static void FreshStore()
    {
        using (GameSaveService.OpenFreshAccountValidationStore(86000))
        {
            var save = GameSaveService.Current;
            Check(WorldEncounterRules.Enabled(save), "Normal new-save initialization bypasses coherent encounters");
            GameSaveService.Save();
            var loaded = new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Read(GameSaveService.SavePath);
            Check(loaded != null, "Isolated save roundtrip failed"); loaded.Upgrade();
            Check(JsonUtility.ToJson(loaded.worldIdentity) == JsonUtility.ToJson(save.worldIdentity) && loaded.worldThreat == save.worldThreat, "Disk roundtrip changed world");
        }
    }
    static void Samples()
    {
        var themes = new HashSet<WorldEnemyArchetype>();
        var rows = new List<string> { "seed,world,declared_threat,floor,biome,encounter,count,primary_count,enemies" };
        for (int seed = 1; seed <= 120; seed++)
        {
            var save = Fixture(seed); int rng = save.randomState;
            var primary = WorldEncounterRules.Primary(save.worldIdentity); themes.Add(primary);
            Check(save.worldEnemyArchetype == primary && save.worldThreat == WorldEncounterRules.Threat(save.worldIdentity), "Competing threat identity");
            Check(JsonUtility.ToJson(save.worldIdentity) == JsonUtility.ToJson(WorldIdentityRules.Generate(seed, true, true)), "World not deterministic");
            int total = 0, matching = 0;
            for (int floor = 1; floor <= 10; floor++)
            {
                var record = TowerRules.Record(save, floor, true);
                string frozen = JsonUtility.ToJson(record);
                var run = MissionSimulation.Create(Party(save), record.seed, floor, save);
                Check(run.enemies.Count > 0 && run.worldEncounterVersion == 1, "Unbound/empty actual encounter: seed=" + seed + ", floor=" + floor + ", enemies=" + run.enemies.Count + ", runVersion=" + run.worldEncounterVersion + ", floorVersion=" + record.worldEncounterVersion);
                Check(run.enemies.All(e => e.enemyArchetype == record.enemyArchetype), "Actual enemies differ from floor");
                Check(run.enemyFactionName == WorldEncounterRules.MissionThreat(run), "Briefing does not match encounter: seed=" + seed + ", floor=" + floor + ", actual=" + run.enemyFactionName + ", expected=" + WorldEncounterRules.MissionThreat(run));
                total += run.enemies.Count; int n = run.enemies.Count(e => e.enemyArchetype == primary); matching += n;
                TowerRules.EnsureDefinition(save, record);
                Check(JsonUtility.ToJson(record) == frozen, "Known floor rewritten");
                var repeat = MissionSimulation.Create(Party(save), record.seed, floor, save);
                Check(string.Join("|", run.enemies.Select(e => JsonUtility.ToJson(e))) == string.Join("|", repeat.enemies.Select(e => JsonUtility.ToJson(e))), "Repeated enemies changed");
                rows.Add(seed + "," + Cell(save.worldName) + "," + Cell(save.worldThreat) + "," + floor + "," + run.battlefield + "," + run.enemyArchetype + "," + run.enemies.Count + "," + n + "," + Cell(string.Join(" | ", run.enemies.Select(e => e.name))));
            }
            Check(matching * 100 / Math.Max(1, total) >= 65, "World threat is not predominant in actual floors 1-10");
            // The final production configure path uses the original save, not RotationSave's legacy shell.
            DungeonActivityRules.Install(save); save.highestTowerFloor = 30;
            foreach (bool weekly in new[] { false, true })
            {
                var run = MissionSimulation.Create(Party(save), seed, 6, save, false);
                DungeonActivityRules.Configure(run, save, weekly, 739900);
                Check(run.enemyArchetype == primary && run.enemyFactionName == WorldEncounterRules.MissionThreat(run), "Daily/weekly forgot identity");
                Check(run.enemies.Take(4).All(e => e.enemyArchetype == primary && !e.mounted), "Daily/weekly guardians mismatch");
            }
            var exploration = MissionSimulation.Create(Party(save), seed, 10, save, false);
            ExplorationDungeonRules.Configure(exploration, save, 10);
            Check(exploration.enemies.Take(4).All(e => e.enemyArchetype == primary), "Exploration ignored world");
            Check(save.randomState == rng, "Encounter selection consumed campaign RNG");
        }
        Check(themes.Count >= 3 && themes.Contains(WorldEnemyArchetype.GiantInsects) && themes.Contains(WorldEnemyArchetype.Undead) && themes.Contains(WorldEnemyArchetype.Goblins), "Required worlds not sampled");
        Directory.CreateDirectory("Docs/0.86.0"); File.WriteAllLines("Docs/0.86.0/actual-enemies.csv", rows);
    }
    static void Migration()
    {
        var save = V055DomainChecks.Fixture(86001);
        save.saveVersion = GameSaveData.LatestVersion;
        save.gold = 54321; save.gems = 1234; var record = TowerRules.Record(save, 6, true);
        var run = MissionSimulation.Create(Party(save), record.seed, 6, save);
        save.activeMission = run; save.missionInProgress = true; // Same persisted lifecycle flag as production.
        save.Upgrade(); // GameSaveService.Save normalizes before writing a historical snapshot.
        string identity = JsonUtility.ToJson(save.worldIdentity), floor = JsonUtility.ToJson(record);
        int checksum = MissionReplayRules.Checksum(run), rng = save.randomState;
        var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save)); copy.Upgrade();
        Check(copy.worldIdentity.encounterVersion == 0 && !WorldEncounterRules.Enabled(copy), "Migration installed new encounter rules");
        Check(copy.worldThreat == save.worldThreat && JsonUtility.ToJson(copy.worldIdentity) == identity, "Migration rewrote legacy identity");
        Check(JsonUtility.ToJson(TowerRules.Record(copy, 6, true)) == floor, "Migration changed historical floor");
        Check(MissionReplayRules.Checksum(copy.activeMission) == checksum, "Migration changed historical run: " + checksum + " -> " + MissionReplayRules.Checksum(copy.activeMission));
        Check(copy.gold == save.gold && copy.gems == save.gems && copy.randomState == rng && copy.heroes.Count == save.heroes.Count, "Migration lost progress");
        var coherent = Fixture(86002); var existing = TowerRules.Record(coherent, 3, true);
        existing.worldEncounterVersion = 0; existing.encounterFactionName = null;
        existing.enemyArchetype = WorldEnemyArchetype.Bandits;
        string frozen = JsonUtility.ToJson(existing); TowerRules.EnsureDefinition(coherent, existing);
        Check(frozen == JsonUtility.ToJson(existing), "Coherent world rewrote an old snapshot");
    }
    static void Replays()
    {
        var save = Fixture(86003); var run = MissionSimulation.Create(Party(save), TowerRules.StableFloorSeed(save, 1), 1, save);
        var record = MissionReplayRules.Begin(save, run);
        var replay = MissionReplayRules.CreatePlayback(record, out _, out _);
        Check(replay != null && replay.worldEncounterVersion == 1 && replay.encounterFactionName == run.encounterFactionName, "Replay lost threat snapshot");
        // Replay loader acknowledges briefing; normalize that presentation command before comparison.
        run.briefingAcknowledged = replay.briefingAcknowledged;
        for (int i = 0; i < 20; i++)
        {
            MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
            MissionSimulation.Step(replay, .05f, 0, 0, false, false, true);
            Check(MissionReplayRules.Checksum(run) == MissionReplayRules.Checksum(replay), "Threat changed deterministic replay");
        }
    }
}
