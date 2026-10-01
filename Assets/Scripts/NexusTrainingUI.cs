using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Player-facing roster selector for resource-driven group training.</summary>
public sealed partial class NexusNavigationUI
{
    GameObject trainingSelectionPanel;
    RectTransform trainingSelectionRows;
    ScrollRect trainingSelectionScroll;
    Text trainingSelectionStatus;
    readonly Button[] trainingFocusButtons = new Button[4];
    string trainingBuildingId;

    void BuildTrainingUI(Transform parent)
    {
        RectTransform panel = Rect("TrainingRoster", parent, 0.075f, 0.055f, 0.925f, 0.925f);
        trainingSelectionPanel = panel.gameObject;
        Canvas modalCanvas = panel.gameObject.AddComponent<Canvas>();
        modalCanvas.overrideSorting = true;
        modalCanvas.sortingOrder = 240;
        panel.gameObject.AddComponent<GraphicRaycaster>();
        RectTransform backdrop = Rect("ModalBackdrop", panel, 0, 0, 1, 1);
        Image backdropImage = backdrop.gameObject.AddComponent<Image>();
        backdropImage.color = new Color(0.012f, 0.026f, 0.046f, 0.995f);
        backdropImage.raycastTarget = true;
        Outline outline = backdrop.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.88f, 0.46f, 0.18f, 0.95f);
        outline.effectDistance = new Vector2(3f, -3f);

        Text title = Label(panel, "Title", "CAMPO DE TREINO • ESCOLHA OS HERÓIS", 0.035f, 0.91f, 0.72f, 0.985f, 20);
        title.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "FECHAR", 0.78f, 0.915f, 0.965f, 0.98f, CloseTrainingSelection);

        string[] focusNames = { "FÍSICO", "GUARDA", "MOBILIDADE", "ARMAS EQUIPADAS" };
        for (int i = 0; i < trainingFocusButtons.Length; i++)
        {
            int focus = i;
            float left = 0.035f + i * 0.2325f;
            trainingFocusButtons[i] = Button(panel, "Focus_" + i, focusNames[i], left, 0.815f, left + 0.215f, 0.895f,
                () => SelectTrainingFocus((TrainingFocus)focus));
        }

        trainingSelectionStatus = Label(panel, "Status", "", 0.04f, 0.705f, 0.96f, 0.805f, 13, TextAnchor.MiddleCenter);
        trainingSelectionStatus.resizeTextForBestFit = true;
        trainingSelectionStatus.resizeTextMinSize = 10;
        trainingSelectionStatus.resizeTextMaxSize = 13;
        trainingSelectionScroll = RowsScroll(panel, "HeroRows", 0.03f, 0.045f, 0.97f, 0.695f, out trainingSelectionRows);
        trainingSelectionPanel.SetActive(false);
    }

    void OpenTrainingSelection()
    {
        if (!RequireTutorialAction("Training")) return;
        NexusBuildingState building = nexusWorldView == null ? null : nexusWorldView.SelectedBuilding;
        if (building == null || building.type != NexusBuildingType.TrainingGround)
        { OnBaseFeedback("Selecione o Campo de Treino."); return; }
        trainingBuildingId = building.instanceId;
        CloseBasePopups();
        trainingSelectionPanel.SetActive(true);
        trainingSelectionPanel.transform.SetAsLastSibling();
        RefreshTrainingSelection();
    }

    void CloseTrainingSelection()
    {
        if (trainingSelectionPanel != null) trainingSelectionPanel.SetActive(false);
        NexusBuildingState building = NexusBaseRules.Find(GameSaveService.Current, trainingBuildingId);
        trainingBuildingId = null;
        if (building != null)
        {
            RefreshBaseContext(building);
            baseContextPanel.SetActive(true);
            baseContextPanel.transform.SetAsLastSibling();
        }
    }

    void SelectTrainingFocus(TrainingFocus focus)
    {
        GameSaveData save = GameSaveService.Current;
        save.nexusTrainingFocus = focus;
        GameSaveService.Save();
        RefreshTrainingSelection("Foco alterado para " + CampaignRules.TrainingName(focus) + ".");
        trainingSelectionPanel.transform.SetAsLastSibling();
    }

    void RefreshTrainingSelection(string feedback = null)
    {
        if (trainingSelectionRows == null) return;
        GameSaveData save = GameSaveService.Current;
        List<HeroInstance> assigned = NexusTrainingRules.AssignedHeroes(save);
        string summary = assigned.Count + "/" + NexusTrainingRules.Capacity(save) + " vagas • " +
            save.trainingSupplies + " suprimentos • foco: " + CampaignRules.TrainingName(save.nexusTrainingFocus) +
            "\nATRIBUIR já executa uma sessão. Heróis atribuídos podem repetir ou sair do Campo.";
        trainingSelectionStatus.text = string.IsNullOrWhiteSpace(feedback) ? summary : feedback + "\n" + summary;

        for (int i = 0; i < trainingFocusButtons.Length; i++)
        {
            bool active = (int)save.nexusTrainingFocus == i;
            Text caption = trainingFocusButtons[i].GetComponentInChildren<Text>();
            string[] names = { "FÍSICO", "GUARDA", "MOBILIDADE", "ARMAS EQUIPADAS" };
            caption.text = (active ? "● " : "") + names[i];
            trainingFocusButtons[i].GetComponent<Image>().color = active ?
                new Color(0.44f, 0.20f, 0.07f, 1f) : new Color(0.045f, 0.10f, 0.16f, 1f);
        }

        ClearRows(trainingSelectionRows);
        var heroes = new List<HeroInstance>();
        if (save.heroes != null)
            foreach (HeroInstance hero in save.heroes) if (hero != null && hero.isAlive) heroes.Add(hero);
        heroes.Sort((a, b) =>
        {
            int assignedOrder = NexusTrainingRules.IsAssigned(save, b).CompareTo(NexusTrainingRules.IsAssigned(save, a));
            return assignedOrder != 0 ? assignedOrder : string.Compare(a.displayName, b.displayName, System.StringComparison.CurrentCultureIgnoreCase);
        });

        foreach (HeroInstance hero in heroes)
        {
            string heroId = hero.instanceId;
            bool isAssigned = NexusTrainingRules.IsAssigned(save, hero);
            string reason;
            bool canTrain = isAssigned ? NexusTrainingRules.CanTrainAssigned(save, hero, out reason) :
                NexusTrainingRules.CanAssign(save, hero, out reason);
            RectTransform row = Row(trainingSelectionRows, "Trainee_" + heroId);
            row.GetComponent<LayoutElement>().minHeight = row.GetComponent<LayoutElement>().preferredHeight = 92f;
            Text name = Label(row, "Name", (isAssigned ? "● " : "") + hero.displayName + "  " + hero.Stars +
                " • Nvl. " + hero.level + " • " + RoleName(hero.role), 0.025f, 0.57f, 0.63f, 0.95f, 14);
            name.fontStyle = FontStyle.Bold;
            string weapon = CampaignRules.WeaponName(hero.weapon == HeroWeapon.None ? HeroWeapon.Sword : hero.weapon);
            Label(row, "Details", hero.profession + " • arma: " + weapon + " • fadiga " + hero.fatigue +
                " • trauma " + hero.trauma + "\nTendência: " + HeroDevelopmentRules.GrowthBiasText(hero),
                0.025f, 0.08f, 0.63f, 0.58f, 11, TextAnchor.MiddleLeft);
            int groupCost = Mathf.Max(1, NexusTrainingRules.AssignedHeroes(save).Count);
            Button train = Button(row, "Train", isAssigned ? "TREINAR GRUPO\n" + groupCost + " SUPRIMENTO(S)" : "ATRIBUIR AO GRUPO",
                0.65f, 0.18f, isAssigned ? 0.86f : 0.975f, 0.84f,
                () => TrainHeroFromRoster(heroId, isAssigned));
            train.interactable = canTrain;
            if (!canTrain) train.GetComponentInChildren<Text>().text = reason.ToUpperInvariant();
            if (isAssigned)
                Button(row, "Remove", "SAIR", 0.875f, 0.18f, 0.975f, 0.84f, () => RemoveHeroFromTraining(heroId));
        }
        RebuildRows(trainingSelectionRows, trainingSelectionScroll);
        if (trainingSelectionPanel != null && trainingSelectionPanel.activeSelf)
            trainingSelectionPanel.transform.SetAsLastSibling();
    }

    void TrainHeroFromRoster(string heroId, bool alreadyAssigned)
    {
        string message;
        bool changed = alreadyAssigned ? NexusTrainingRules.TrainAssigned(GameSaveService.Current, heroId, out message) :
            NexusTrainingRules.Assign(GameSaveService.Current, heroId, System.DateTime.UtcNow.Ticks, out message);
        if (changed)
        {
            GameSaveService.Save();
            ui.inventory.NotifyProgressChanged();
            nexusWorldView?.RefreshResidents(ui.inventory.GetLivingHeroes());
        }
        RefreshTrainingSelection(message);
    }

    void RemoveHeroFromTraining(string heroId)
    {
        string message;
        bool changed = NexusTrainingRules.Unassign(GameSaveService.Current, heroId, out message);
        if (changed)
        {
            GameSaveService.Save();
            ui.inventory.NotifyProgressChanged();
            nexusWorldView?.RefreshResidents(ui.inventory.GetLivingHeroes());
        }
        RefreshTrainingSelection(message);
    }
}
