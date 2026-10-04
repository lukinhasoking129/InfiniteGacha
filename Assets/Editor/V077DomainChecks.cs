using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V077DomainChecks
{
    static int checks;
    static void Check(bool pass,string reason) { checks++; if(!pass)throw new InvalidOperationException(reason); }
    public static int CompletePrologue(GameSaveData save)
    {
        Check(PrologueFlowRules.Start(save,out string message),"Prologue launch: "+message);
        MissionRun run=save.activeMission;
        Directory.CreateDirectory("Docs/0.77.0");File.WriteAllText("Docs/0.77.0/domain-initial-run.json",JsonUtility.ToJson(run,true));
        Check(run.isTutorial && run.isFtuePrologue && !run.isTutorialReplay && run.floor==0,"Not a first-time prologue battle");
        int rng=save.randomState,gems=save.gems,highest=save.highestTowerFloor;
        run.briefingAcknowledged=true; MissionReplayRules.Begin(save,run);
        int ticks=0;
        while(run.phase==MissionPhase.Active && ticks++<10000)
        {MissionReplayRules.CaptureInput(save,run,0,0,false,false,true);MissionSimulation.Step(run,MissionReplayRules.FixedDelta,0,0,false,false,true);}
        Check(run.phase==MissionPhase.Victory,"Actual prologue failed/stalled: "+run.phase+" / "+run.lastEvent);
        File.WriteAllText("Docs/0.77.0/domain-final-run.json",JsonUtility.ToJson(run,true));
        MissionReplayRules.Complete(save,run);
        Check(CampaignRules.SettleMission(save,out message),"Settle prologue: "+message);
        Check(save.gems==gems && save.highestTowerFloor==highest,"Prologue inflated gem economy/Tower progress");
        Check(save.randomState==rng && save.ftue.prologueState==FtuePrologueState.Completed && !PrologueFlowRules.Pending(save),"Prologue did not resolve cleanly");
        Check(save.tutorialCompleted && save.ftue.step==FtueStep.Summon,"Legacy lessons reactivated");
        return ticks;
    }
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            using(GameSaveService.OpenFreshAccountValidationStore(810))
            {
                GameSaveService.StartNewGame(); var s=GameSaveService.Current;
                Check(PrologueFlowRules.Installed(s)&&s.ftue.prologueState==FtuePrologueState.Pending,"Default initialization bypassed prologue");
                Check(!PrologueFlowRules.Start(s,out _) && !CampaignRules.StartMission(s,out _),"Battle starts before opening");
                FtuePlayerCommands.NextOpening(s);FtuePlayerCommands.NextOpening(s);
                Check(PrologueFlowRules.Entry(s)&&!TutorialNavigationRules.Allows(s,NexusPage.Mission),"Natural opening does not lead to prologue");
                string party=string.Join(",",s.partyHeroIds);int rng=s.randomState;
                Check(PrologueFlowRules.Start(s,out _)&&PrologueFlowRules.Start(s,out _)&&s.missionsStarted==1,"Resume duplicates encounter");
                Check(s.randomState==rng&&string.Join(",",s.partyHeroIds)==party,"Entry rerolled campaign/party");
                GameSaveService.Save();string snapshot=JsonUtility.ToJson(s);GameSaveService.Reload();s=GameSaveService.Current;
                Check(JsonUtility.ToJson(s)==snapshot&&s.activeMission.isFtuePrologue,"In-flight checkpoint lost");
                int ticks=CompletePrologue(s);
                Check(!PrologueFlowRules.Start(s,out _),"Completed prologue replayed as first clear");
                Check(s.missionReplays.Count==1&&s.missionReplays[0].totalTicks==ticks&&s.missionReplays[0].floor==0,"Prologue recording fragmented: count="+s.missionReplays.Count+", ticks="+(s.missionReplays.Count==0?0:s.missionReplays[0].totalTicks)+"/"+ticks+", floor="+(s.missionReplays.Count==0?-1:s.missionReplays[0].floor));
                var record=s.missionReplays[0];var playback=MissionReplayRules.CreatePlayback(record,out var cursor,out string error);
                Check(playback!=null,"Prologue recording unavailable: "+error);
                int guard=0;while(MissionReplayRules.StepPlayback(playback,cursor)&&guard++<10000){}
                File.WriteAllText("Docs/0.77.0/replay-final-run.json",JsonUtility.ToJson(playback,true));
                Check(cursor.finished&&cursor.checksumMatches,"Prologue replay diverged");
                GameSaveService.Save();GameSaveService.Reload();Check(GameSaveService.Current.ftue.prologueState==FtuePrologueState.Completed,"Completion lost on restart");
                Directory.CreateDirectory("Docs/0.77.0");File.WriteAllText("Docs/0.77.0/prologue-battle.txt","Seed 810; real simulation ticks="+ticks+"; replay checksum matches; no forced victory.");
            }
            using(GameSaveService.OpenFreshAccountValidationStore(811))
            {
                GameSaveService.StartNewGame();var s=GameSaveService.Current;int rng=s.randomState,gold=s.gold,gems=s.gems;
                TutorialNavigationRules.SkipExplicitly(s);
                Check(s.ftue.prologueState==FtuePrologueState.Skipped&&!TutorialNavigationRules.Pending(s),"Explicit skip leaves pending battle");
                Check(s.randomState==rng&&s.gold==gold&&s.gems==gems&&s.activeMission==null,"Skip grants resources/outcome");
                s.ftue.skipped=false;FtuePlayerCommands.NextOpening(s);FtuePlayerCommands.NextOpening(s);
                Check(!PrologueFlowRules.Entry(s),"Resume silently reenables skipped prologue");
            }
            var legacy=V054DomainChecks.NewFixture(810);legacy.Upgrade();string before=JsonUtility.ToJson(legacy);legacy.Upgrade();
            Check(!PrologueFlowRules.Installed(legacy)&&before==JsonUtility.ToJson(legacy),"Existing account retrofitted/reset");
            string priorJson=before.Replace(",\"prologueVersion\":0","").Replace(",\"prologueState\":0","");
            var prior=JsonUtility.FromJson<GameSaveData>(priorJson);int priorRng=prior.randomState,priorGold=prior.gold,priorGems=prior.gems;
            var priorStep=prior.ftue.step;prior.Upgrade();
            Check(!PrologueFlowRules.Installed(prior)&&prior.ftue.step==priorStep&&prior.randomState==priorRng&&prior.gold==priorGold&&prior.gems==priorGems,"v076 missing fields migration changed progress");
            var loss=V054DomainChecks.NewFixture(810);loss.ftue.prologueVersion=1;loss.ftue.prologueState=FtuePrologueState.Running;
            PrologueFlowRules.Settled(loss,new MissionRun{isFtuePrologue=true},false);
            Check(loss.ftue.prologueState==FtuePrologueState.Failed&&!PrologueFlowRules.Pending(loss),"Defeat hard-locks next lesson");
            foreach(var entry in GameText.ReadDocument("pt-BR").entries)
                if(entry.key.StartsWith("prologue77."))Check(GameText.HasKey(entry.key,"en"),"Missing EN "+entry.key);
            Check(GameSaveData.LatestVersion==46,"Unnecessary save schema bump");
            File.WriteAllText("Docs/0.77.0/domain-result.txt","PASS "+checks);Debug.Log("V077_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
