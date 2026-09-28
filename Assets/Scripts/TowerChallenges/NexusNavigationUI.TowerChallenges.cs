using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    Button thirdTeamButton;
    void BuildThirdTeamButton(Transform parent)
    {
        thirdTeamButton = Button(parent, "SpecialThirdTeam", GameText.Get("tower58.selectThird"), .64f, .745f, .97f, .815f, () =>
        {
            var save = GameSaveService.Current;
            for (int n = 0; n < 5; n++)
            {
                save.specialMissionThirdPartyIndex = (save.specialMissionThirdPartyIndex + 1) % 5;
                if (save.specialMissionThirdPartyIndex != save.activePartyIndex && save.specialMissionThirdPartyIndex != save.specialMissionSecondaryPartyIndex) break;
            }
            GameSaveService.Save(); RefreshMission();
        });
        thirdTeamButton.gameObject.SetActive(false);
    }
    void RefreshTowerChallenges(GameSaveData save, int floor, MissionRun run)
    {
        bool active = TowerChallengeRules.Enabled(save) && floor == 20 && run == null;
        thirdTeamButton.gameObject.SetActive(active);
        specialTeamButton.gameObject.SetActive(active || run == null && TowerRules.RequiresTwoTeams(floor));
        if (active)
        {
            int second = Mathf.Clamp(save.specialMissionSecondaryPartyIndex, 0, 4);
            int third = Mathf.Clamp(save.specialMissionThirdPartyIndex, 0, 4);
            var thirdPreset = save.partyPresets[third];
            specialTeamButton.GetComponentInChildren<Text>().text = GameText.Get("tower58.secondTeam", GameText.Arg("name", save.partyPresets[second].name));
            thirdTeamButton.GetComponentInChildren<Text>().text = GameText.Get("tower58.thirdTeam", GameText.Arg("name", thirdPreset.name), GameText.Arg("count", thirdPreset.heroIds.Count));
            SummonResultsView.Stretch(missionTeam.rectTransform, new Vector2(.64f, .31f), new Vector2(.97f, .73f));
            missionTeam.text = GameText.Get("tower58.needTeams") + "\n\n" + save.partyPresets[save.activePartyIndex].name + " · " + save.partyHeroIds.Count + "/5\n" +
                save.partyPresets[second].name + " · " + save.partyPresets[second].heroIds.Count + "/5\n" + thirdPreset.name + " · " + thirdPreset.heroIds.Count + "/5";
        }
        else SummonResultsView.Stretch(missionTeam.rectTransform, new Vector2(.64f, .31f), new Vector2(.97f, .815f));
        if (run != null || !TowerChallengeRules.Enabled(save)) return;
        AddRouteInformation(GameText.Get("tower58.stones", GameText.Arg("count", save.towerChallenges.regenerationStones)),
            TowerChallengeRules.NeedsStone(save, floor) ? GameText.Get("tower58.replayCost") : GameText.Get("tower58.stoneRequired"));
        AddRouteInformation(GameText.Get("tower58.accountGrade"), TowerChallengeRules.AccountGrade(save.highestTowerFloor));
        if (!TowerChallengeRules.CanReplay(save, floor)) startMissionButton.interactable = false;
        for (int i = 0; i < save.towerChallenges.requests.Count; i++)
        {
            var request = save.towerChallenges.requests[i];
            var hero = save.heroes.Find(h => h.instanceId == request.heroId && h.isAlive);
            if (request.fulfilled || hero == null) continue;
            int captured = i;
            var row = Row(routeRows, "RegenerationRequest" + i);
            Label(row, "Request", GameText.Get("tower58.request", GameText.Arg("name", hero.displayName),
                GameText.Arg("action", GameText.Get(request.watch ? "tower58.watch" : "tower58.participate")), GameText.Arg("floor", request.floor)), .03f, .10f, .70f, .90f, 12);
            Button(row, "AcceptRequest", GameText.Get("tower58.accept"), .72f, .12f, .97f, .88f, () =>
            {
                if (!TowerChallengeCampaign.FulfillRequest(save, captured, out string replayId)) return;
                GameSaveService.Save();
                if (replayId != null) ui.Expedition.StartReplay(replayId); else RefreshMission();
            });
        }
    }
}
