using UnityEngine;

public static partial class V058DomainChecks
{
    static void RequestAndRewardChecks()
    {
        var save = Fixture(58002); var first = Begin(save); Bot(save);
        var replay = MissionReplayRules.Complete(save, first);
        int firstGems = first.gemsCollected + CampaignRules.GemReward(save);
        int firstGold = first.goldCollected + CampaignRules.GoldReward(save);
        Check(CampaignRules.SettleMission(save, out _), "First boss reward not settled");
        Check(save.towerChallenges.requests.Count == 1, "Milestone didn't produce a hero request");
        var request = save.towerChallenges.requests[0];
        request.watch = true;
        Check(TowerChallengeCampaign.FulfillRequest(save, 0, out string id) && id == replay.replayId &&
            save.towerChallenges.regenerationStones == 1 && request.fulfilled, "Watching request did not consume one stone");
        Check(!TowerChallengeCampaign.FulfillRequest(save, 0, out _) && save.towerChallenges.regenerationStones == 1,
            "Watching request consumed twice");
        request.watch = request.fulfilled = false;
        Check(TowerChallengeCampaign.FulfillRequest(save, 0, out id) && id == null && !request.fulfilled &&
            save.towerChallenges.regenerationStones == 1, "Participation accepted before actual entry");
        var second = Begin(save);
        Check(request.fulfilled && save.towerChallenges.regenerationStones == 0, "Participant wasn't admitted/charged exactly once");
        Bot(save);
        Check(second.phase == MissionPhase.Victory && second.gemsCollected + CampaignRules.GemReward(save) == firstGems &&
            second.goldCollected + CampaignRules.GoldReward(save) == firstGold && second.materialsCollected == first.materialsCollected,
            "Playable boss repeat reduced the base rewards");
        Check(CampaignRules.SettleMission(save, out _) && save.towerChallenges.regenerationStones == 0,
            "Repeated boss farmed first-clear stones");
        Check(!CampaignRules.SettleMission(save, out _), "Settlement rewarded twice");

        var invalid = Fixture(); invalid.highestTowerFloor = 20; invalid.towerChallenges.regenerationStones = 1;
        invalid.partyPresets[2].heroIds.RemoveAt(0);
        Check(!CampaignRules.StartMission(invalid, out _) && invalid.towerChallenges.regenerationStones == 1,
            "Invalid party consumed a stone");

        var old = Fixture(); old.saveVersion = 42; old.highestTowerFloor = 30; old.towerChallenges = null;
        old.gems = 731; old.gold = 893;
        var migrated = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(old)); migrated.Upgrade();
        int stones = migrated.towerChallenges.regenerationStones;
        migrated = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(migrated)); migrated.Upgrade();
        Check(stones == 3 && migrated.towerChallenges.regenerationStones == 3 && migrated.gems == 731 && migrated.gold == 893,
            "Legacy migration duplicated stones or changed currency");
        CheckSideActivitiesAt20();
        CheckUndeployedFailureReplay();
    }
    static void CheckSideActivitiesAt20()
    {
        var save = Fixture(); save.highestTowerFloor = 20; save.campaignDay = 15;
        Check(CampaignRules.StartDailyMission(save, out _) && save.activeMission.floor == 20 &&
            !TowerChallengeRules.IsFloor20(save.activeMission) && !save.activeMission.encounter.hiddenTarget,
            "Daily contract at level20 became the three-team encounter");
        save.activeMission = null;
        Check(CampaignRules.StartDailyDungeon(save, out _) && save.activeMission.floor == 20 &&
            !TowerChallengeRules.IsFloor20(save.activeMission) && !save.activeMission.encounter.hiddenTarget,
            "Daily gathering at level20 became the three-team encounter");
        save.activeMission = null;
        Check(CampaignRules.StartExplorationDungeon(save, 20, out _) && !TowerChallengeRules.IsFloor20(save.activeMission) &&
            save.activeMission.isExplorationDungeon && save.activeMission.enemies.Count > 1,
            "Milestone20 exploration became the unique guardian");
        Check(save.towerChallenges.floor20Boss == null, "Side activity prematurely generated the tower boss");
    }
    static void CheckUndeployedFailureReplay()
    {
        var save = Fixture(); var run = Begin(save); int ticks = 0;
        // No HP or outcome injection: neglecting the objectives loses the actual fight.
        while (run.phase == MissionPhase.Active && ticks++ < 6500)
        {
            MissionReplayRules.CaptureInput(save, run, 0, 0, false, false, true);
            MissionSimulation.Step(run, .05f, 0, 0, false, false, true);
        }
        Check(run.phase == MissionPhase.Defeat && run.heroes.TrueForAll(h => h.dead), "Actual failed encounter spared a reserve");
        var record = MissionReplayRules.Complete(save, run);
        var replay = MissionReplayRules.CreatePlayback(record, out var cursor, out _); int guard = 0;
        while (MissionReplayRules.StepPlayback(replay, cursor) && guard++ < 7000) { }
        Check(cursor.finished && cursor.checksumMatches && replay.phase == MissionPhase.Defeat, "Failure replay changed the result");
    }
}
