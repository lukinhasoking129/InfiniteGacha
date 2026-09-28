using UnityEngine;

public sealed partial class ExpeditionController
{
    public void DeployTeam(int index)
    {
        if (IsReplayPlayback || !TowerChallengeRules.Deploy(Run, index)) return;
        MissionReplayRules.RecordDeploy(GameSaveService.Current, Run, index);
        LastMessage = Run.lastEvent;
        GameSaveService.Save();
    }
    public void TraceBlessingNode(int index)
    {
        if (IsReplayPlayback || !TowerChallengeRules.BlessingAvailable(Run)) return;
        MissionReplayRules.RecordBlessingNode(GameSaveService.Current, Run, index);
        TowerChallengeRules.TraceNode(Run, index);
        LastMessage = Run.lastEvent;
    }
}
