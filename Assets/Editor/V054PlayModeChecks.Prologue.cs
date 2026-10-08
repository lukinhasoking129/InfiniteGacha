using System.Collections;
using UnityEngine;

public static partial class V054PlayModeChecks
{
    static IEnumerator PlayPrologue(GachaUI ui, Canvas canvas)
    {
        var save=GameSaveService.Current;
        Check(PrologueFlowRules.Entry(save),"Natural opening skipped prologue");
        Check(ui.NavigationUI.CurrentPage==NexusPage.Nexus,"Prologue entry requires Tower");
        Click("PrologueBegin","FtuePrologueTransition");yield return null;
        MissionRun run=save.activeMission;
        Check(run!=null&&run.isFtuePrologue&&run.floor==0,"Default prologue did not start real battle");
        Click("Enter","MissionBriefingPopup");ui.Expedition.enabled=false;yield return null;
        int ticks=0;
        while(run.phase==MissionPhase.Active&&ticks++<10000)
        {
            MissionReplayRules.CaptureInput(save,run,0,0,false,false,true);
            MissionSimulation.Step(run,MissionReplayRules.FixedDelta,0,0,false,false,true);
            if(ticks%400==0)yield return null;
        }
        Check(run.phase==MissionPhase.Victory,"Fresh prologue failed/stalled");
        ui.GetComponent<ExpeditionArenaView>().RenderState(run,false);yield return null;Click("Return");
        ui.Expedition.enabled=true;yield return new WaitForSecondsRealtime(.3f);
        Check(ui.Expedition.ReturnSummaryView.Visible,"Prologue return summary missing");
        Click("ContinueMissionReturn");yield return null;
        Check(save.ftue.prologueState==FtuePrologueState.Completed&&save.ftue.step==FtueStep.Summon,"Prologue does not hand off to summon");
    }
}
