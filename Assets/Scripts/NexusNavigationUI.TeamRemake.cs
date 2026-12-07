using UnityEngine;

public sealed partial class NexusNavigationUI
{
    TeamPreparationView teamsView, preparationView;
    NexusPage teamOrigin = NexusPage.Mission;
    bool returnToDungeon, enteringFromDungeon;
    public TeamPreparationView TeamsView => teamsView;
    public TeamPreparationView PreparationView => preparationView;
    bool BuildModernTeamPage(Transform canvas, bool preparation)
    {
        var root = RosterUiElements.Rect(preparation ? "PreparationPanel" : "PartyFormation", canvas);
        root.anchorMin = new Vector2(.02f,.025f); root.anchorMax = new Vector2(.98f,.985f); root.offsetMin = root.offsetMax = Vector2.zero;
        NexusPageRegion.Bind(root);
        root.gameObject.AddComponent<UnityEngine.UI.Image>().color = new Color(.018f,.027f,.053f,.99f);
        var view = root.gameObject.AddComponent<TeamPreparationView>();
        if (preparation) { preparationPanel = root.gameObject; preparationView = view; } else { partyPanel = root.gameObject; teamsView = view; }
        view.Initialize(party, font, canvas.GetComponent<Canvas>(), preparation, () => Show(NexusPage.Nexus),
            () => Show(preparation ? NexusPage.Party : NexusPage.Preparation), ReturnFromTeams, ShowLeaderSuggestion,
            () => { ui.Expedition.RestActiveTeam(); view.SetStatus(GameText.LocalizeLiteral(ui.Expedition.LastMessage)); },
            CyclePreparedCargo, CyclePreparedConsumable, () => { var h = PreparationHero(); if (h != null && CanPrepareHero(h.instanceId)) ui.Expedition.ToggleGrip(h.instanceId); RefreshPreparation(); },
            slot => { var h = PreparationHero(); if (h != null) OpenEquipmentSelection(h, slot); },
            RunTeamDuel,
            () => ui.inventory.NotifyProgressChanged(), null, null);
        root.gameObject.SetActive(false); return true;
    }
    void RememberTeamOrigin(NexusPage destination)
    {
        if (destination != NexusPage.Preparation && destination != NexusPage.Party) return;
        if (CurrentPage != NexusPage.Preparation && CurrentPage != NexusPage.Party && CurrentPage != NexusPage.Heroes)
        {
            returnToDungeon = enteringFromDungeon;
            teamOrigin = CurrentPage == NexusPage.Mission ? NexusPage.Mission : NexusPage.Nexus;
            if (!enteringFromDungeon) preparationView?.SetActivityContext(null);
        }
    }
    void SetTeamPageStatus(string message)
    { if (partyMessage != null) partyMessage.text = message; teamsView?.SetStatus(GameText.LocalizeLiteral(message)); }
    void ReturnFromTeams() { Show(teamOrigin); if (returnToDungeon && dungeonManagement != null) dungeonManagement.Resume(); }
    public void PrepareDungeonTeam(int index)
    {
        if (!RequireTutorialPage(NexusPage.Preparation)) return;
        // Explicit activation is part of this named action, never a query.
        if (index != party.ActiveTeamIndex && !party.SwitchTeam(index, out _)) return;
        enteringFromDungeon = true; Show(NexusPage.Preparation); enteringFromDungeon = false;
        preparationView?.SetActivityContext(DungeonText.Get("title"));
    }
    int duelTeam = -1;
    void RunTeamDuel(string value)
    {
        bool stake = value.StartsWith("stake:", System.StringComparison.Ordinal);
        string id = stake ? value.Substring(6) : value;
        if (!TeamPreparationProjection.Editable(GameSaveService.Current, party.ActiveTeamIndex) || !party.Contains(id)) return;
        if (duelTeam != party.ActiveTeamIndex || duelSynthesisStake != stake || !party.Contains(duelFirstHeroId)) duelFirstHeroId = null;
        duelTeam = party.ActiveTeamIndex; duelSynthesisStake = stake; SelectDuelist(id);
    }
}
