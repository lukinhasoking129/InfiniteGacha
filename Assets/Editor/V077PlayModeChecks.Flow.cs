using System.Collections;
using System.IO;
using UnityEngine;

public static partial class V077PlayModeChecks
{
    static IEnumerator Run(GachaUI ui)
    {
        autoExisted=PlayerPrefs.HasKey("InfiniteGacha_AutoEnter");previousAuto=PlayerPrefs.GetInt("InfiniteGacha_AutoEnter",0);
        store=GameSaveService.OpenFreshAccountValidationStore(810);
        Check(!GameSaveService.HasSaveOnDisk,"Test slot contains prior campaign");
        Click("NewGame","Startup");yield return null;yield return null;
        for(int wait=0;wait<200;wait++)
        {
            ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
            if(ui?.StartupUI!=null&&!ui.StartupUI.Visible&&ui.GetComponent<FtueController>()!=null)break;
            yield return null;
        }
        yield return null;yield return null;
        var s=GameSaveService.Current;var guide=ui.GetComponent<FtueController>();
        Check(FtueRules.Active(s)&&s.ftue.step==FtueStep.Opening&&s.ftue.prologueState==FtuePrologueState.Pending,"Production default lacks prologue");
        Check(ui.NavigationUI.CurrentPage==NexusPage.Nexus,"Started on Tower instead of onboarding");
        Click("FtueOpeningNext");yield return null;Click("FtueOpeningNext");yield return new WaitForSecondsRealtime(.35f);
        Check(Find("FtuePrologueTransition")!=null,"Opening did not automatically present contextual entry");Capture(ui,"01-Integrated-Entry");
        Check(s.activeMission==null&&s.heroes.Count==1&&!TutorialNavigationRules.Allows(s,NexusPage.Mission),"Tower/paid summons unlocked before prologue");
        int gold=s.gold,gems=s.gems,rng=s.randomState;
        Click("PrologueSkip");yield return null;Check(!s.ftue.skipped,"Skip did not ask confirmation");Capture(ui,"02-Skip-Confirmation");
        Click("TutorialSkipCancel");yield return null;
        guide.ContinueTutorial();yield return null;Click("PrologueBegin");yield return null;
        MissionRun run=s.activeMission;Check(run!=null&&run.isFtuePrologue&&run.floor==0&&ui.Expedition.ArenaOpen,"No real integrated battle");
        File.WriteAllText("Docs/0.77.0/play-initial-run.json",JsonUtility.ToJson(run,true));
        Check(ui.NavigationUI.CurrentPage!=NexusPage.Mission,"Integrated launch needed manual Tower visit");Capture(ui,"03-Prologue-Briefing");
        Click("Enter","MissionBriefingPopup");ui.Expedition.enabled=false;yield return null;
        int ticks=0;
        while(run.phase==MissionPhase.Active&&ticks++<10000)
        {
            MissionReplayRules.CaptureInput(s,run,0,0,false,false,true);
            MissionSimulation.Step(run,MissionReplayRules.FixedDelta,0,0,false,false,true);
            if(ticks==40){ui.GetComponent<ExpeditionArenaView>().RenderState(run,false);yield return null;Capture(ui,"04-Prologue-Combat");}
            if(ticks%400==0)yield return null;
        }
        File.WriteAllText("Docs/0.77.0/play-final-run.json",JsonUtility.ToJson(run,true));
        Check(run.phase==MissionPhase.Victory,"Natural starter failed/stalled: "+run.phase+" / "+run.lastEvent);
        var recorded=MissionReplayRules.Complete(s,run);
        Check(recorded!=null&&recorded.totalTicks>=ticks&&recorded.floor==0,"Actual UI battle did not record every tick");
        var playback=MissionReplayRules.CreatePlayback(recorded,out var cursor,out string replayError);
        Check(playback!=null,"UI prologue replay unavailable: "+replayError);
        int replayGuard=0;while(MissionReplayRules.StepPlayback(playback,cursor)&&replayGuard++<10000){}
        Check(cursor.finished&&cursor.checksumMatches,"Actual UI prologue replay diverged");
        ui.GetComponent<ExpeditionArenaView>().RenderState(run,false);yield return null;Click("Return");ui.Expedition.enabled=true;yield return new WaitForSecondsRealtime(.35f);
        Check(s.activeMission==null&&s.ftue.prologueState==FtuePrologueState.Completed&&!ui.Expedition.ArenaOpen,"Prologue return did not resolve");
        Check(s.ftue.step==FtueStep.Summon&&s.randomState==rng&&s.gems==gems,"Prologue reactivated legacy tutorial/gem reward");
        Check(ui.Expedition.ReturnSummaryView.Visible,"Prologue return did not present mission summary");
        Click("ContinueMissionReturn");yield return null;
        Check(ui.NavigationUI.CurrentPage==NexusPage.Nexus,"Return does not lead naturally to first summon");Capture(ui,"05-Aftermath");
        guide.ContinueTutorial();yield return null;Check(ui.Ceremony.Busy&&s.heroes.Count==3,"First ceremony unavailable after battle");
        Click("SkipAll","SummonCeremony");yield return null;Click("NextReveal","SummonCeremony");yield return new WaitForSecondsRealtime(.35f);
        Check(s.ftue.step==FtueStep.Construction&&s.ftue.starterClaimed,"Normal FTUE did not resume");
        guide.ConfirmSkipTutorial();yield return null;Click("TutorialSkipConfirm");yield return null;
        Check(s.ftue.skipped&&s.ftue.prologueState==FtuePrologueState.Completed,"Skip overwrote completed prologue");
        ui.GetComponent<WorldDialogueController>()?.Close();Click("TabMission");yield return null;
        Check(Find("TutorialReplay")!=null&&Find("Name","TutorialReplay").GetComponent<UnityEngine.UI.Text>().text==GameText.Get("prologue77.archive.completed"),"Old Tower row ambiguous");Capture(ui,"06-Tower-Archive");
        Click("Replay","TutorialReplay");yield return null;Check(Find("PrologueReplayConfirmation")!=null&&s.activeMission==null,"Replay launched without conscious confirmation");
        Capture(ui,"07-Archive-Confirmation");Click("PrologueReplayCancel");yield return null;
        Check(s.gold>=gold&&s.saveVersion==46&&s.missionReplays.Count==1,"Progress/save schema/recording lost");
        File.WriteAllText("Docs/0.77.0/play-battle.txt","Seed 810; ticks="+ticks+"; default New Game, real pointer events; Tower never visited before prologue completion.");
    }
}
