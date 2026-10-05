using UnityEngine;
using UnityEngine.UI;

/// Restores the existing PartyManager actions on the team-scoped Preparation page.
public sealed partial class NexusNavigationUI
{
    Button preparationDuty, preparationLeader, preparationSuggestion;
    GameObject preparationSuggestionModal;

    void BuildPreparationLeadership(Transform panel)
    {
        var row = Rect("PreparationLeadership", panel, .53f, .355f, .97f, .455f);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 10; layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true;
        preparationDuty = Button(row, "PreparationDuty", "", 0, 0, 1, 1, ChangePreparationDuty);
        preparationLeader = Button(row, "PreparationMakeLeader", "", 0, 0, 1, 1, MakePreparationLeader);
        preparationSuggestion = Button(row, "PreparationLeaderSuggestion", "", 0, 0, 1, 1, ShowLeaderSuggestion);
        foreach (var button in new[] { preparationDuty, preparationLeader, preparationSuggestion })
        { var size = button.gameObject.AddComponent<LayoutElement>(); size.minHeight = 48; size.flexibleWidth = 1; }
    }

    void RefreshPreparationLeadership()
    {
        var hero = PreparationTeamRoster.Selected(preparationMembers, preparedHeroId);
        var save = GameSaveService.Current;
        bool canEdit = hero != null && save.activeMission == null &&
            !HeroDeploymentRules.IsTeamLocked(save, party.ActiveTeamIndex, out _);
        preparationDuty.interactable = canEdit;
        preparationLeader.interactable = canEdit && party.MemberAt(0)?.instanceId != hero.instanceId;
        preparationSuggestion.interactable = hero != null;
        preparationDuty.GetComponentInChildren<Text>().text = GameText.Get("prepare80.changeDuty");
        preparationLeader.GetComponentInChildren<Text>().text = GameText.Get(hero != null && party.MemberAt(0)?.instanceId == hero.instanceId ? "prepare80.isLeader" : "prepare80.makeLeader");
        preparationSuggestion.GetComponentInChildren<Text>().text = GameText.Get("prepare80.suggestion");
    }

    void ChangePreparationDuty()
    {
        var hero = PreparationHero(); if (hero == null || !CanPrepareHero(hero.instanceId)) return;
        party.CycleDuty(hero.instanceId, out string message);
        ui.Expedition.SetMessage(message); RefreshPreparation();
    }

    void MakePreparationLeader()
    {
        var hero = PreparationHero(); if (hero == null || !CanPrepareHero(hero.instanceId)) return;
        party.MakeLeader(hero.instanceId, out string message);
        ui.Expedition.SetMessage(message); RefreshPreparation();
    }

    void ShowPreparationSuggestion(string suggestion)
    {
        HidePreparationSuggestion();
        var root = SummonUiElements.Modal("PreparationSuggestionModal", ui.gemsText.GetComponentInParent<Canvas>());
        preparationSuggestionModal = root; root.GetComponent<Canvas>().sortingOrder = 350;
        var safe = SummonUiElements.Rect("SafeContent", root.transform, Vector2.zero, Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>();
        var panel = SummonUiElements.Plate("SuggestionPanel", safe, new Vector2(.16f, .20f), new Vector2(.84f, .80f), new Color(.027f, .045f, .075f));
        Label(panel.transform, "Heading", GameText.Get("prepare80.suggestionHeading", GameText.Arg("team", party.ActiveTeamIndex + 1)), .04f, .80f, .96f, .95f, 24);
        var scroll = RowsScroll(panel.transform, "SuggestionScroll", .04f, .23f, .96f, .77f, out var rows);
        var row = Row(rows, "Suggestion");
        row.GetComponent<LayoutElement>().minHeight = row.GetComponent<LayoutElement>().preferredHeight = 180;
        var text = Label(row, "SuggestionText", GameText.LocalizeLiteral(suggestion), .03f, .04f, .97f, .96f, 20);
        Button(panel.transform, "ClosePreparationSuggestion", GameText.Get("demand66.close"), .30f, .04f, .70f, .19f, HidePreparationSuggestion);
        RebuildRows(rows, scroll);
        var size = row.GetComponent<LayoutElement>();
        size.minHeight = size.preferredHeight = Mathf.Max(180, (text.preferredHeight + 12) / .92f);
        RebuildRows(rows, scroll);
    }

    void HidePreparationSuggestion()
    { if (preparationSuggestionModal != null) { preparationSuggestionModal.SetActive(false); Destroy(preparationSuggestionModal); preparationSuggestionModal = null; } }
}
