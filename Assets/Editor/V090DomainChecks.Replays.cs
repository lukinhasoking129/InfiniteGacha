using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static partial class V090DomainChecks
{
    public static void ReplayBatch()
    {
        try
        {
            checks=0;Require(GameSaveService.IsValidationSession,"Validation session required");
            var run=new MissionRun{phase=MissionPhase.Retreated,seed=90};
            var record=new MissionReplayRecord{integrityVersion=1,finalStateJson=JsonUtility.ToJson(run),finalChecksum=MissionReplayRules.Checksum(run)};
            Require(ReplayIntegrityRules.Verify(run,record)==ReplayIntegrity.Verified,"Known state not verified");
            Require(ReplayIntegrityRules.RecordedSnapshotValid(record),"Final snapshot roundtrip changed");
            record.finalChecksum++;Require(ReplayIntegrityRules.Verify(run,record)==ReplayIntegrity.Mismatch,"Corruption accepted");
            record.integrityVersion=0;Require(ReplayIntegrityRules.Verify(run,record)==ReplayIntegrity.LegacyUnverifiable,"Historical mismatch hidden");
            record.finalChecksum=0;Require(ReplayIntegrityRules.Verify(run,record)==ReplayIntegrity.MissingChecksum,"Zero checksum certified");
            var personal=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"Low","DefaultCompany/InfiniteGacha/infinite_gacha_save.json");
            var report=new StringBuilder("id,expected,actual,integrity,finished\n");int total=0,verified=0;
            if(File.Exists(personal))
            {
                string original=File.ReadAllText(personal);var save=JsonUtility.FromJson<GameSaveData>(original);
                foreach(var replay in save.missionReplays)
                {
                    string prior=JsonUtility.ToJson(replay);var playback=MissionReplayRules.CreatePlayback(replay,out var cursor,out _);
                    Require(playback!=null,"Unreadable personal replay");int guard=0;
                    while(MissionReplayRules.StepPlayback(playback,cursor)&&guard++<100000){}
                    Require(cursor.finished,"Personal replay stuck");Require(JsonUtility.ToJson(replay)==prior,"Historical record modified");
                    if(cursor.checksumMatches)verified++;total++;
                    report.Append(replay.replayId).Append(',').Append(replay.finalChecksum).Append(',').Append(MissionReplayRules.Checksum(playback)).Append(',').Append(cursor.integrity).Append(',').Append(cursor.finished).Append('\n');
                }
                Require(File.ReadAllText(personal)==original,"Personal save modified");
            }
            Directory.CreateDirectory("Docs/0.90.0");File.WriteAllText("Docs/0.90.0/replay-audit.csv",report.ToString());
            File.WriteAllText("Docs/0.90.0/replay-result.txt","PASS "+checks+"; personal="+total+" verified="+verified+". Historical mismatches remain explicitly uncertified, original checksums retained.\n");
            Debug.Log("V090_REPLAY_PASS "+checks);Done();
        }
        catch(Exception e){Fail(e);}
    }
}
