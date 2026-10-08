using UnityEngine;

public sealed partial class NexusBaseHudView
{
    int stateStamp;
    void RefreshClock()
    {
        var s = GameSaveService.Current;
        unchecked
        {
            // Cheap state stamps, no hierarchy traversal. Existing service ticks remain independent.
            int stamp = s.gold*31+s.gems*17+s.highestTowerFloor*97+s.heroes.Count*103+s.nexusBuildings.Count*109;
            stamp=stamp*31+(s.dungeons?.farm?.cycles??0); stamp=stamp*31+(s.dungeons?.assignments?.Count??0);
            stamp=stamp*31+(s.progression?.physicalSessions?.Count??0);stamp=stamp*31+(s.nexusTrainingHeroIds?.Count??0);
            stamp=stamp*31+s.heroReactionResearchPoints+s.facilityPerformanceResearchPoints+s.dungeonDepthResearchPoints;
            if (stamp!=stateStamp) {stateStamp=stamp;RefreshState();}
            else if (activityDetailOpen && ModalVisible) {NexusHudProjection.Activities(s,DungeonActivityRules.Clock.UtcNow.Ticks,activities);RefreshActivityRows();}
        }
    }
}
