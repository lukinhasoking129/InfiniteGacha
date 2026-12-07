using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

/// Reads the pre-edit campaign only; writes/reloads its copy in the isolated store.
public static class V1211HeroSaveChecks
{
    [Serializable] sealed class Entry { public string Path,SHA256; }
    [Serializable] sealed class Inventory { public Entry[] items; }
    [Serializable] sealed class Progress
    {
        public int gold,gems,random,equipmentRandom,floor,selectedFloor,replaySequence;
        public List<HeroInstance> heroes;public List<EquipmentInstance> equipment;
        public List<string> party;public List<PartyPresetState> teams;
        public List<TowerFloorRecord> tower;public List<MissionReplayRecord> replays;
        public MissionReplayRecord activeReplay;public MissionRun mission;
        public Progress(GameSaveData s)
        {
            gold=s.gold;gems=s.gems;random=s.randomState;equipmentRandom=s.equipmentRandomState;
            floor=s.highestTowerFloor;selectedFloor=s.selectedTowerFloor;replaySequence=s.missionReplaySequence;
            heroes=s.heroes;equipment=s.equipmentInventory;party=s.partyHeroIds;teams=s.partyPresets;
            tower=s.towerFloorRecords;replays=s.missionReplays;activeReplay=s.activeMissionReplay;mission=s.activeMission;
        }
    }
    public static void RunBatch()
    {
        string folder="Docs/0.121.1/SaveCompatibility/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var inventory=JsonUtility.FromJson<Inventory>("{\"items\":"+File.ReadAllText("Docs/0.121.1/Preservation/before.json")+"}");
            var entry=inventory.items.Single(e=>System.IO.Path.GetFileName(e.Path)=="infinite_gacha_save.json");
            if(Hash(entry.Path)!=entry.SHA256)throw new InvalidOperationException("Pre-edit save hash changed; no fallback fixture invented");
            var reader=new GameSaveDiskStore(System.IO.Path.GetDirectoryName(entry.Path));var old=reader.Read(entry.Path);
            if(old==null)throw new InvalidOperationException(reader.LastReadIssue??"Source save absent");
            string expected=JsonUtility.ToJson(new Progress(old));int version=old.saveVersion;
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                new GameSaveDiskStore(System.IO.Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);
                GameSaveService.Reload();var loaded=GameSaveService.Current;
                if(loaded.saveVersion!=version||expected!=JsonUtility.ToJson(new Progress(loaded)))throw new InvalidOperationException("Previous persisted progress changed on isolated load");
                ReviewArchive(loaded,folder);
                if(expected!=JsonUtility.ToJson(new Progress(loaded)))throw new InvalidOperationException("Archive playback mutated isolated campaign");
            }
            if(Hash(entry.Path)!=entry.SHA256)throw new InvalidOperationException("Original save mutated");
            File.WriteAllText(folder+"/result.txt","PASS real pre-edit persisted campaign, SHA256="+entry.SHA256+
                "; format="+version+"; heroes="+old.heroes.Count+"; equipment="+old.equipmentInventory.Count+
                "; teams="+old.partyPresets.Count+"; Tower records="+old.towerFloorRecords.Count+"; archived replays="+old.missionReplays.Count+
                ". Read original only, write/reload isolated copy. Exact balances/RNG/owned heroes/equipment/teams/Tower/replay collections/active mission preserved. No private payload copied into Docs. This is the on-disk campaign hashed before runtime edits, not a recovered historical release fixture or historical replay checksum certification.");
            EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static string Hash(string path)
    {using(var sha=SHA256.Create())using(var input=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","");}
    static void ReviewArchive(GameSaveData save,string folder)
    {
        var rows=new List<string>{"Ordinal,Finished,RecordedIntegrity,RecordedChecksum,CurrentChecksum"};
        int verified=0,index=0;var watch=System.Diagnostics.Stopwatch.StartNew();
        foreach(var record in save.missionReplays)
        {
            index++;var run=MissionReplayRules.CreatePlayback(record,out var cursor,out _);
            if(run==null){rows.Add(index+",False,Unreadable,"+record.finalChecksum+",0");continue;}
            int ticks=0;
            while(MissionReplayRules.StepPlayback(run,cursor)&&ticks++<100000&&watch.Elapsed.TotalSeconds<45){}
            if(cursor.finished&&cursor.checksumMatches)verified++;
            rows.Add(index+","+cursor.finished+","+cursor.integrity+","+record.finalChecksum+","+MissionReplayRules.Checksum(run));
            if(watch.Elapsed.TotalSeconds>=45)break;
        }
        File.WriteAllLines(folder+"/archive-playback.csv",rows);
        File.WriteAllText(folder+"/archive-scope.txt",(verified==save.missionReplays.Count?"[validado]":"[parcial]")+" "+verified+"/"+save.missionReplays.Count+
            " stored integrity checks match on current playback; attempted="+index+
            ". Original records/expected checksums never regenerated. This is not an old-binary comparison; mismatch cannot be attributed to these visual changes without that comparison. New deterministic replay ON/OFF fixtures are recorded separately in Regression.");
    }
}
