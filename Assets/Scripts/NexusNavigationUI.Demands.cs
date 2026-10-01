using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject demandModal, preparationDemand;
    Text preparationDemandText;

    void AddDemandWarning(RectTransform row, HeroInstance hero)
    {
        if (!hero.deploymentRefusalActive) return;
        var layout = row.GetComponent<LayoutElement>();
        float priorHeight = Mathf.Max(96, layout.preferredHeight), warningHeight = 106;
        float height = priorHeight + warningHeight;
        // Reserve a warning band without overlapping the existing card controls.
        for (int i = 0; i < row.childCount; i++)
        {
            var child = row.GetChild(i) as RectTransform;
            if (child == null || child.name == "__VisibleFrame" || child.GetComponent<LayoutElement>() != null) continue;
            child.anchorMin = new Vector2(child.anchorMin.x, (child.anchorMin.y * priorHeight + warningHeight) / height);
            child.anchorMax = new Vector2(child.anchorMax.x, (child.anchorMax.y * priorHeight + warningHeight) / height);
        }
        layout.minHeight = layout.preferredHeight = height;
        var warning = Rect("DeploymentDemandWarning", row, .018f, .025f, .982f, (warningHeight - 3) / height);
        warning.gameObject.AddComponent<Image>().color = new Color(.16f, .095f, .06f, 1);
        var text = Label(warning, "DemandProgress", HeroDemandText.Full(GameSaveService.Current, hero), .02f, .07f, .78f, .93f, 14, TextAnchor.MiddleLeft);
        text.supportRichText = false; text.horizontalOverflow = HorizontalWrapMode.Wrap;
        Button(warning, "DemandHelp", GameText.Get("demand66.help"), .80f, .19f, .98f, .81f, () => ShowDemandDetails(hero));
    }

    void ShowDemandDetails(HeroInstance hero)
    {
        HideDemandDetails();
        var modal = Rect("HeroDemandModal", ui.gemsText.GetComponentInParent<Canvas>().transform, .13f, .16f, .87f, .80f);
        demandModal = modal.gameObject;
        var layer = demandModal.AddComponent<Canvas>(); layer.overrideSorting = true; layer.sortingOrder = 350;
        demandModal.AddComponent<GraphicRaycaster>();
        var backdrop = Rect("Backdrop", modal, 0, 0, 1, 1);
        backdrop.gameObject.AddComponent<Image>().color = new Color(.025f, .035f, .065f, 1);
        AnimeUiPolish.AddVisibleFrame(backdrop, new Color(.95f, .65f, .30f));
        Label(modal, "Title", TemplateTextService.Get(GameSaveService.Current, "demand66.title", hero), .05f, .80f, .95f, .96f, 22);
        var scroll = RowsScroll(modal, "DemandScroll", .05f, .23f, .95f, .77f, out var content);
        var details = Row(content, "DemandDetails");
        details.GetComponent<LayoutElement>().minHeight = details.GetComponent<LayoutElement>().preferredHeight = 220;
        var text = Label(details, "ProgressAndAction", HeroDemandText.Full(GameSaveService.Current, hero), .03f, .06f, .97f, .94f, 20);
        text.supportRichText = false; text.horizontalOverflow = HorizontalWrapMode.Wrap;
        Button(modal, "DemandAction", GameText.Get("demand66.action"), .05f, .04f, .58f, .18f, () => GoToDemandAction(hero));
        Button(modal, "DemandClose", GameText.Get("demand66.close"), .63f, .04f, .95f, .18f, HideDemandDetails);
        RebuildRows(content, scroll);
    }

    void ShowTeamDemands()
    {
        HideDemandDetails();
        var modal = Rect("HeroDemandModal", ui.gemsText.GetComponentInParent<Canvas>().transform, .13f, .12f, .87f, .82f);
        demandModal = modal.gameObject;
        var layer = demandModal.AddComponent<Canvas>(); layer.overrideSorting = true; layer.sortingOrder = 350;
        demandModal.AddComponent<GraphicRaycaster>();
        Rect("Backdrop", modal, 0, 0, 1, 1).gameObject.AddComponent<Image>().color = new Color(.025f, .035f, .065f, 1);
        Label(modal, "Title", GameText.Get("demand66.teamHelp"), .05f, .84f, .95f, .96f, 22);
        var scroll = RowsScroll(modal, "DemandScroll", .05f, .20f, .95f, .82f, out var content);
        var preset = GameSaveService.Current.partyPresets[party.ActiveTeamIndex];
        foreach (var hero in GameSaveService.Current.heroes)
        {
            if (hero == null || !hero.deploymentRefusalActive ||
                !(preset.heroIds.Contains(hero.instanceId) || preset.outOfControlHeroIds != null && preset.outOfControlHeroIds.Contains(hero.instanceId))) continue;
            var row = Row(content, "Hero_" + hero.instanceId);
            Label(row, "Hero", hero.displayName, .03f, .1f, .66f, .9f, 16);
            Button(row, "OpenDemand", GameText.Get("demand66.help"), .68f, .14f, .97f, .86f, () => ShowDemandDetails(hero));
            AddDemandWarning(row, hero);
        }
        Button(modal, "DemandClose", GameText.Get("demand66.close"), .3f, .04f, .7f, .16f, HideDemandDetails);
        RebuildRows(content, scroll);
    }

    void HideDemandDetails()
    { if (demandModal != null) { demandModal.SetActive(false); Destroy(demandModal); demandModal = null; } }

    void GoToDemandAction(HeroInstance hero)
    {
        HideDemandDetails();
        switch (hero.deploymentDemandType)
        {
            case "Trust":
                combatShopHeroIndex = Mathf.Max(0, GameSaveService.Current.heroes.IndexOf(hero));
                Show(NexusPage.CombatShop); break;
            case "Training":
                if (!RequireTutorialAction("Training")) break;
                Show(NexusPage.Nexus);
                var building = NexusBaseRules.FindFirst(GameSaveService.Current, NexusBuildingType.TrainingGround);
                if (building == null) { OnBaseFeedback(GameText.Get("demand66.buildTraining")); break; }
                trainingBuildingId = building.instanceId; CloseBasePopups();
                trainingSelectionPanel.SetActive(true); trainingSelectionPanel.transform.SetAsLastSibling(); RefreshTrainingSelection(); break;
            case "Rest":
                int team = party.TeamForHero(hero.instanceId);
                if (team < 0) { Show(NexusPage.Heroes); break; }
                if (team != party.ActiveTeamIndex) party.SwitchTeam(team, out _);
                preparedHeroId = hero.instanceId; Show(NexusPage.Preparation); break;
            default: Show(NexusPage.Party); break;
        }
    }

    void RefreshPreparationDemand(HeroInstance hero)
    {
        if (preparationDemand == null)
        {
            var warning = Rect("PreparationDemandWarning", preparationPanel.transform, .53f, .075f, .97f, .165f);
            preparationDemand = warning.gameObject;
            warning.gameObject.AddComponent<Image>().color = new Color(.16f, .095f, .06f, 1);
            preparationDemandText = Label(warning, "DemandProgress", "", .035f, .04f, .70f, .96f, 12);
            preparationDemandText.supportRichText = false;
            Button(warning, "DemandHelp", GameText.Get("demand66.help"), .73f, .04f, .97f, .96f, () => ShowDemandDetails(PreparationHero()));
        }
        bool active = hero != null && hero.deploymentRefusalActive;
        preparationDemand.SetActive(active); trainingStatus.gameObject.SetActive(!active);
        if (active) preparationDemandText.text = HeroDemandText.Progress(GameSaveService.Current, hero);
    }
}
