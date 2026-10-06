using System;

/// No guaranteed payout for entering and immediately leaving. Delivered cargo and victory stay unchanged.
public static class DungeonSettlementRewards
{
    public static int Gold(MissionRun run,bool won) => run.isExplorationDungeon ?
        Math.Max(0,run.dailyMaterialDelivered)*35+(won?400+run.explorationMilestoneFloor*40:0) :
        Math.Max(0,run.dailyMaterialDelivered)*20+(won?90:0);
    public static bool HasActivity(MissionRun run)
    {
        if(run.dailyMaterialDelivered>0||run.roomsCleared>0)return true;
        if(run.heroes!=null)foreach(var u in run.heroes)if(u!=null&&
            (u.weaponPracticeActions>0||u.kills>0||u.healingDone>0||u.huntingActions>0||u.gatheringActions>0))return true;
        return false;
    }
}
