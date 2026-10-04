using System;
using System.Collections.Generic;

public static class TowerChallengeCampaign
{
    public static bool StartFloor20(GameSaveData save, out string message)
    {
        message = GameText.Get("tower58.needTeams");
        if (save == null || save.activeMission != null || !save.tutorialCompleted || save.highestTowerFloor < 19) return false;
        if (!DemoBuildRules.AllowsFloor(20, DemoBuildRules.Enabled)) { message = GameText.Get("ftue.demo.limit"); return false; }
        if (!TowerChallengeRules.CanReplay(save, 20)) { message = GameText.Get("tower58.stoneRequired"); return false; }
        if (NexusBaseRules.CoreLevel(save) < TowerRules.RequiredCoreLevel(20))
        { message = GameText.Get("tower58.coreRequired"); return false; }
        int[] indexes = { save.activePartyIndex, save.specialMissionSecondaryPartyIndex, save.specialMissionThirdPartyIndex };
        var selected = new HashSet<string>();
        var indexesSeen = new HashSet<int>();
        var party = new List<HeroInstance>(15);
        for (int teamIndex = 0; teamIndex < indexes.Length; teamIndex++)
        {
            int index = indexes[teamIndex];
            if (index < 0 || index >= 5 || !indexesSeen.Add(index)) return false;
            List<string> ids = teamIndex == 0 ? save.partyHeroIds : save.partyPresets[index].heroIds;
            if (ids == null || ids.Count != 5) return false;
            var candidates = new List<HeroInstance>(5);
            foreach (string id in ids)
            {
                var hero = save.heroes.Find(h => h != null && h.instanceId == id);
                if (hero == null || !hero.isAlive || hero.currentHealth <= 0 || hero.fatigue >= 80 || !selected.Add(id)) return false;
                candidates.Add(hero);
            }
            if (!HeroDeploymentRules.PrepareTeam(save, index, 20, candidates, out List<HeroInstance> willing, out string notice) || willing.Count != 5)
            { message = notice; return false; }
            party.AddRange(willing);
        }
        var record = TowerRules.Record(save, 20, true);
        MissionRun run = MissionSimulation.Create(party, record.seed, 20, save);
        run.replayingFloor = save.highestTowerFloor >= 20;
        run.priorKnownConditionMask = record.knownConditionMask; run.priorKnownEnemyMask = record.knownEnemyMask;
        for (int i = 0; i < 3; i++) run.encounter.teams[i].presetIndex = indexes[i];
        TowerChallengeRules.ConsumeReplayStone(save, 20);
        TowerChallengeRules.AdmitRequestedHeroes(save, run);
        save.activeMission = run; save.missionInProgress = true; save.missionsStarted++;
        ReturnRules.BeginMission(save, DungeonActivityRules.Clock);
        message = GameText.Get("tower58.briefing");
        return true;
    }

    public static bool FulfillRequest(GameSaveData save, int index, out string replayId)
    {
        replayId = null;
        if (!TowerChallengeRules.Enabled(save) || save.activeMission != null || index < 0 || index >= save.towerChallenges.requests.Count) return false;
        RegenerationRequest request = save.towerChallenges.requests[index];
        if (request.fulfilled || !save.heroes.Exists(h => h.instanceId == request.heroId && h.isAlive)) return false;
        if (request.watch)
        {
            var record = save.missionReplays.FindLast(r => r.floor == request.floor && r.completed);
            if (record == null || !TowerChallengeRules.ConsumeReplayStone(save, request.floor)) return false;
            replayId = record.replayId;
            request.fulfilled = true;
            return true;
        }
        save.selectedTowerFloor = request.floor;
        // Actual admission/consumption uses StartMission after the player reviews the party.
        return true;
    }
}
