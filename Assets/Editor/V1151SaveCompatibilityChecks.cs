using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V1151SaveCompatibilityChecks
{
    [Serializable] sealed class Progress
    {
        public int gold,gems,random,equipmentRandom,floor;
        public HeroInstance[] heroes; public EquipmentInstance[] equipment;
        public PartyPresetState[] parties; public string[] party;
        public TowerFloorRecord[] records; public MissionReplayRecord[] replays;
        public Progress(GameSaveData s)
        {
            gold=s.gold;gems=s.gems;random=s.randomState;equipmentRandom=s.equipmentRandomState;floor=s.highestTowerFloor;
            heroes=s.heroes.ToArray();equipment=s.equipmentInventory.ToArray();parties=s.partyPresets.ToArray();
            party=s.partyHeroIds.ToArray();records=s.towerFloorRecords.ToArray();replays=s.missionReplays.ToArray();
        }
    }
    public static void RunBatch()
    {
        string folder="Docs/0.115.1/SaveCompatibility/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            const string previous="Docs/0.115.0/SaveCompatibility/20261021-001442/previous-format46-fixture.json";
            string source=File.ReadAllText(previous);var old=JsonUtility.FromJson<GameSaveData>(source);
            string expected=JsonUtility.ToJson(new Progress(old));
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);
                GameSaveService.Reload();var loaded=GameSaveService.Current;
                if(loaded.saveVersion!=46||expected!=JsonUtility.ToJson(new Progress(loaded)))throw new InvalidOperationException("Previous progress changed");
                File.WriteAllText(folder+"/loaded-progress.json",JsonUtility.ToJson(new Progress(loaded),true));
            }
            if(source!=File.ReadAllText(previous))throw new InvalidOperationException("Previous fixture mutated");
            File.WriteAllText(folder+"/result.txt","PASS\nPreserved V115 fixture loaded from real isolated disk store; balances, RNG, heroes, equipment, teams, Tower/replay collections unchanged. Empty history is not a populated replay test. Save46; no personal save used.");
            EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
