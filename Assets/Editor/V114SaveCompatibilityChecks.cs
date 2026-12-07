using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V114SaveCompatibilityChecks
{
    [Serializable] sealed class Progress
    {
        public int gold, gems, random, equipmentRandom, floor;
        public HeroInstance[] heroes; public EquipmentInstance[] equipment;
        public PartyPresetState[] parties; public string[] party;
        public TowerFloorRecord[] records; public MissionReplayRecord[] replays;
        public Progress(GameSaveData s)
        {
            gold = s.gold; gems = s.gems; random = s.randomState; equipmentRandom = s.equipmentRandomState; floor = s.highestTowerFloor;
            heroes = s.heroes.ToArray(); equipment = s.equipmentInventory.ToArray(); parties = s.partyPresets.ToArray();
            party = s.partyHeroIds.ToArray(); records = s.towerFloorRecords.ToArray(); replays = s.missionReplays.ToArray();
        }
    }
    public static void RunBatch()
    {
        string folder = "Docs/0.114.0/SaveCompatibility/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"); Directory.CreateDirectory(folder);
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            const string previous = "Docs/0.113.0/SaveCompatibility/20261017-000757/previous-format46-fixture.json";
            if (!File.Exists(previous)) throw new InvalidOperationException("Previous release fixture missing; do not regenerate");
            string sourceText = File.ReadAllText(previous);
            var old = JsonUtility.FromJson<GameSaveData>(sourceText);
            string expected = JsonUtility.ToJson(new Progress(old));
            File.WriteAllText(folder + "/previous-format46-fixture.json", JsonUtility.ToJson(old, true));
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                var disk = new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)); disk.Write(old);
                GameSaveService.Reload(); var loaded = GameSaveService.Current;
                File.WriteAllText(folder + "/loaded-progress.json", JsonUtility.ToJson(new Progress(loaded), true));
                if (loaded.saveVersion != 46 || expected != JsonUtility.ToJson(new Progress(loaded)))
                    throw new InvalidOperationException("Previous format46 progress changed during real disk load");
            }
            if (sourceText != File.ReadAllText(previous)) throw new InvalidOperationException("Previous fixture mutated");
            File.WriteAllText(folder + "/result.txt", "PASS\nActual fixture preserved from v0.113.0, real isolated disk write/reload; balances, RNG, heroes, equipment, teams, Tower and replay collections. Empty history collections are not a populated replay archive test. Save format remains46; no personal save used.");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { File.WriteAllText(folder + "/result.txt", "FAIL\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
}

