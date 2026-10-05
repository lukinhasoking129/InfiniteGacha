using UnityEngine;

public sealed partial class ExpeditionController
{
    MissionReturnSummaryView returnView;
    public MissionReturnSummaryView ReturnSummaryView => returnView;
    void InitializeMissionReturn(Canvas canvas)
    {
        returnView = MissionReturnSummaryView.Create(canvas, ContinueMissionReturn);
    }
    void LateUpdate()
    {
        // Also presents delegated/offline exploration returns after closing the
        // current battle or startup screen; background farm ticks never enqueue.
        if (owner?.StartupUI == null || owner.StartupUI.Visible || ArenaOpen || IsReplayPlayback ||
            GameSaveService.Current.activeMission != null || owner.SummonPresentationBusy || returnView == null || returnView.Visible) return;
        if (MissionReturnSummaryRules.Pending(GameSaveService.Current) != null) ShowMissionReturn();
    }
    public void ShowMissionReturn()
    {
        var receipt = MissionReturnSummaryRules.Pending(GameSaveService.Current);
        if (receipt == null || returnView == null) return;
        owner.GetComponent<FtueController>()?.OccludeGuide(true);
        returnView.Show(receipt);
    }
    void ContinueMissionReturn(MissionReturnSummary receipt)
    {
        if (!MissionReturnSummaryRules.Acknowledge(GameSaveService.Current, receipt)) return;
        GameSaveService.Save();
        returnView.Hide();
        if (MissionReturnSummaryRules.Pending(GameSaveService.Current) != null) { ShowMissionReturn(); return; }
        owner.NavigationUI.ShowNexusMessage(GameText.Get("missionReturn.base"));
        owner.GetComponent<FtueController>()?.OccludeGuide(false);
    }
}
