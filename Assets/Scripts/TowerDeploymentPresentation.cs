using System;

/// Mirrors no admission formula: availability is always delegated to CanDeploy.
public static class TowerDeploymentPresentation
{
    public static string Description(MissionRun run,int index)
    {
        if(!TowerChallengeRules.IsFloor20(run)||index<1||index>=run.encounter.teams.Count)return "";
        if(run.encounter.teams[index].deployed)return TowerMissionView.T("deployed",GameText.Arg("team",index+1));
        if(TowerChallengeRules.CanDeploy(run,index))return TowerMissionView.T("deployNow",GameText.Arg("team",index+1));
        float threshold=index==1?TowerChallengeContent.Data.secondTeamSeconds:TowerChallengeContent.Data.thirdTeamSeconds;
        return TowerMissionView.T(index==1?"deployRule2":"deployRule3",GameText.Arg("seconds",Math.Max(0,(int)Math.Ceiling(threshold-run.elapsed))),GameText.Arg("hits",TowerChallengeRules.BlockedHits(run)));
    }
}
