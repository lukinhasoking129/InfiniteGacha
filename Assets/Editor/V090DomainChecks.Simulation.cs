using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public static partial class V090DomainChecks
{
    public static void SimulationBatch()
    {
        try
        {
            Require(GameSaveService.IsValidationSession,"Validation session required");checks=0;
            var report=new StringBuilder("floor,ticks,finalChecksum,replayChecksum,coldReload\n");
            foreach(int floor in new[]{1,5,10})
            {
                var save=SimulationContext.Fresh(90000+floor);save.navigationRulesVersion=1;
                var party=CampaignSimulation.MakeParty(save,floor==10?10:5,2,8);
                var live=MissionSimulation.Create(party,900000+floor,floor,save);live.briefingAcknowledged=true;
                MissionSimulation.BeginBattle(live);MissionReplayRules.Begin(save,live);
                var restored=JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(live));
                int ticks=0;
                for(;ticks<240&&live.phase==MissionPhase.Active;ticks++)
                {
                    bool skill=ticks%29==0;
                    MissionReplayRules.CaptureInput(save,live,0,0,false,skill,true);
                    MissionSimulation.Step(live,MissionReplayRules.FixedDelta,0,0,false,skill,true);
                    if(ticks%7==0)DeterministicNavigation.Invalidate(restored);
                    MissionSimulation.Step(restored,MissionReplayRules.FixedDelta,0,0,false,skill,true);
                    Require(MissionReplayRules.Checksum(live)==MissionReplayRules.Checksum(restored),"Cold reload trajectory drift at "+floor+"/"+ticks);
                    if(ticks==120)restored=JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(restored));
                }
                if(live.phase==MissionPhase.Active){MissionReplayRules.RecordRetreat(save,live,true);MissionSimulation.Retreat(live,true);MissionSimulation.Retreat(restored,true);}
                var record=MissionReplayRules.Complete(save,live);var playback=MissionReplayRules.CreatePlayback(record,out var cursor,out _);
                int guard=0;while(MissionReplayRules.StepPlayback(playback,cursor)&&guard++<300){}
                Require(cursor.finished&&cursor.checksumMatches,"New-policy replay mismatch at "+floor);
                Require(ReplayIntegrityRules.RecordedSnapshotValid(record),"Final snapshot invalid at "+floor);
                report.Append(floor).Append(',').Append(ticks).Append(',').Append(MissionReplayRules.Checksum(live)).Append(',').Append(MissionReplayRules.Checksum(playback)).Append(",true\n");
            }
            Directory.CreateDirectory("Docs/0.90.0");File.WriteAllText("Docs/0.90.0/navigation-simulation.csv",report.ToString());
            File.WriteAllText("Docs/0.90.0/simulation-result.txt","PASS "+checks+"; floors 1/5/10 cold graph, mid-run JSON reload and replay. Forced test retreat after 240 ticks: not complete campaign/playtest.\n");
            Debug.Log("V090_SIMULATION_PASS "+checks);Done();
        }
        catch(Exception e){Fail(e);}
    }
}
