using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    void BuildConstructionCatalog(Transform parent)
    {
        if (baseHud != null) { BuildHudConstructionCatalog(parent); return; }
        RectTransform panel = Rect("ConstructionCatalog", parent, 0.018f, 0.15f, 0.39f, 0.89f);
        constructionCatalogPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.015f, 0.030f, 0.052f, 0.97f);
        Text heading = Label(panel, "Title", "CATÁLOGO DE CONSTRUÇÕES", 0.05f, 0.90f, 0.95f, 0.98f, 16, TextAnchor.MiddleLeft);
        heading.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "FECHAR", 0.72f, 0.905f, 0.95f, 0.975f, ToggleConstructionCatalog);
        constructionCatalogScroll = RowsScroll(panel, "Rows", 0.035f, 0.04f, 0.965f, 0.885f, out constructionCatalogRows);
        constructionCatalogPanel.SetActive(false);
    }

    void BuildBaseContextPanel(Transform parent)
    {
        if (baseHud != null) { BuildHudContextPanel(parent); return; }
        RectTransform panel = Rect("BuildingContext", parent, 0.665f, 0.13f, 0.98f, 0.79f);
        baseContextPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.014f, 0.029f, 0.049f, 0.96f);
        baseContextTitle = Label(panel, "Title", "CONSTRUÇÃO", 0.05f, 0.84f, 0.78f, 0.97f, 17, TextAnchor.MiddleLeft);
        baseContextTitle.fontStyle = FontStyle.Bold;
        baseContextTitle.resizeTextForBestFit = true;
        baseContextTitle.resizeTextMinSize = 11;
        baseContextTitle.resizeTextMaxSize = 17;
        Button(panel, "Close", "×", 0.82f, 0.86f, 0.95f, 0.96f, CloseBasePopups);
        baseContextDetails = Label(panel, "Details", "", 0.055f, 0.51f, 0.945f, 0.83f, 12, TextAnchor.UpperLeft);
        baseContextDetails.resizeTextForBestFit = true;
        baseContextDetails.resizeTextMinSize = 9;
        baseContextDetails.resizeTextMaxSize = 12;
        baseContextOpen = Button(panel, "OpenFunction", "ABRIR", 0.05f, 0.42f, 0.95f, 0.50f, OpenSelectedBuilding);
        baseContextStaff = Button(panel, "Staff", "EQUIPE DE TRABALHO", 0.05f, 0.33f, 0.95f, 0.41f, OpenStaffing);
        baseContextCollect = Button(panel, "Collect", "COLETAR", 0.05f, 0.24f, 0.48f, 0.32f, CollectOrCycleTrainingFocus);
        baseContextUpgrade = Button(panel, "Upgrade", "MELHORAR", 0.52f, 0.24f, 0.95f, 0.32f, () => { if (RequireTutorialAction("Facilities")) nexusWorldView?.UpgradeSelected(); });
        baseContextMove = Button(panel, "Move", "MOVER", 0.05f, 0.15f, 0.48f, 0.23f, () => { if (RequireTutorialAction("Facilities")) nexusWorldView?.BeginMoveSelected(); });
        baseContextDemolish = Button(panel, "Demolish", "DEMOLIR", 0.52f, 0.15f, 0.95f, 0.23f, RequestDemolition);
        Button(panel, "GroundStyle", "PISO", 0.05f, 0.055f, 0.48f, 0.135f, () => nexusWorldView?.CycleGroundStyle());
        Button(panel, "WallStyle", "MUROS", 0.52f, 0.055f, 0.95f, 0.135f, () => nexusWorldView?.CycleWallStyle());
        baseContextPanel.SetActive(false);
    }

    void BuildBaseEditPanel(Transform parent)
    {
        if (baseHud != null) { BuildHudEditPanel(parent); return; }
        RectTransform panel = Rect("EditControls", parent, 0.245f, 0.145f, 0.755f, 0.31f);
        baseEditPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.014f, 0.030f, 0.050f, 0.97f);
        baseEditStatus = Label(panel, "Status", "POSICIONE A CONSTRUÇÃO", 0.04f, 0.53f, 0.96f, 0.94f, 13, TextAnchor.MiddleCenter);
        baseEditStatus.fontStyle = FontStyle.Bold;
        Button(panel, "Rotate", "↻ GIRAR", 0.04f, 0.08f, 0.31f, 0.48f, () => nexusWorldView?.RotateEditing());
        baseEditConfirm = Button(panel, "Confirm", "CONFIRMAR", 0.365f, 0.08f, 0.635f, 0.48f, () => nexusWorldView?.ConfirmEditing());
        Button(panel, "Cancel", "CANCELAR", 0.69f, 0.08f, 0.96f, 0.48f, () => nexusWorldView?.CancelEditing());
        baseEditPanel.SetActive(false);
    }

    void BuildBaseHeroCard(Transform parent)
    {
        if (baseHud != null) { BuildHudHeroCard(parent); return; }
        RectTransform panel = Rect("HeroCard", parent, 0.67f, 0.19f, 0.975f, 0.52f);
        baseHeroCardPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.023f, 0.035f, 0.060f, 0.97f);
        baseHeroName = Label(panel, "Name", "HERÓI", 0.06f, 0.75f, 0.78f, 0.94f, 17, TextAnchor.MiddleLeft);
        baseHeroName.fontStyle = FontStyle.Bold;
        Button(panel, "Close", "×", 0.82f, 0.78f, 0.95f, 0.94f, CloseBasePopups);
        baseHeroSummary = Label(panel, "Summary", "", 0.06f, 0.27f, 0.94f, 0.74f, 12, TextAnchor.UpperLeft);
        baseHeroSummary.resizeTextForBestFit = true;
        baseHeroSummary.resizeTextMinSize = 9;
        baseHeroSummary.resizeTextMaxSize = 12;
        Button(panel, "Details", "VER HERÓIS", 0.15f, 0.07f, 0.85f, 0.24f, OpenSelectedBaseHero);
        baseHeroCardPanel.SetActive(false);
    }

    void BuildDemolitionConfirmation(Transform parent)
    {
        RectTransform panel = Rect("DemolitionConfirmation", parent, 0.285f, 0.36f, 0.715f, 0.65f);
        demolitionConfirmPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.065f, 0.025f, 0.035f, 0.99f);
        Text warning = Label(panel, "Warning", "DEMOLIR CONSTRUÇÃO?\nEsta ação devolve somente parte dos materiais.", 0.08f, 0.42f, 0.92f, 0.90f, 16, TextAnchor.MiddleCenter);
        warning.fontStyle = FontStyle.Bold;
        Button(panel, "Confirm", "DEMOLIR", 0.08f, 0.10f, 0.45f, 0.36f, ConfirmDemolition);
        Button(panel, "Cancel", "CANCELAR", 0.55f, 0.10f, 0.92f, 0.36f, () => demolitionConfirmPanel.SetActive(false));
        demolitionConfirmPanel.SetActive(false);
    }

    void ToggleConstructionCatalog()
    {
        if (!RequireTutorialAction("Build")) return;
        if (constructionCatalogPanel == null || nexusWorldView == null || nexusWorldView.IsEditing) return;
        bool show = !constructionCatalogPanel.activeSelf;
        CloseBasePopups();
        constructionCatalogPanel.SetActive(show);
        if (show)
        {
            RefreshConstructionCatalog();
            constructionCatalogPanel.transform.SetAsLastSibling();
        }
    }

    void RefreshConstructionCatalog()
    {
        if (baseHud != null) { RefreshHudCatalog(); return; }
        if (constructionCatalogRows == null) return;
        ClearRows(constructionCatalogRows);
        GameSaveData save = GameSaveService.Current;
        foreach (NexusBuildingDefinition definition in NexusBuildingCatalog.All)
        {
            if (definition.buildCost <= 0) continue;
            NexusBuildingDefinition captured = definition;
            RectTransform row = Row(constructionCatalogRows, "Build_" + definition.id);
            Text description = Label(row, "Description",
                definition.name.ToUpperInvariant() + "\n" + definition.description + "\n" + definition.StageAt(1),
                0.035f, 0.08f, 0.64f, 0.92f, 12, TextAnchor.MiddleLeft);
            description.resizeTextForBestFit = true;
            description.resizeTextMinSize = 9;
            description.resizeTextMaxSize = 12;
            string reason;
            bool available = NexusBaseRules.CanStartBuild(save, definition.id, out reason);
            string caption = available ? definition.buildCost + " MAT. • " + definition.buildGemCost + " GEMAS\nCONSTRUIR" : reason.ToUpperInvariant();
            Button choose = Button(row, "Choose", caption, 0.66f, 0.13f, 0.965f, 0.87f, () => BeginCatalogPlacement(captured.id));
            choose.interactable = available;
            if(!available)FeatureAvailabilityUI.Apply(choose,"CONSTRUIR",new FeatureAvailability(false,GameText.LocalizeLiteral(reason)));
            AttachTooltip(choose, definition.function + " • " + (available ? "Posicionamento disponível." : reason));
        }
        RebuildRows(constructionCatalogRows, constructionCatalogScroll);
    }

    void BeginCatalogPlacement(string contentId)
    {
        if (!RequireTutorialAction("Build")) return;
        var save = GameSaveService.Current;
        var definition = NexusBuildingCatalog.Get(contentId);
        if (FtueRules.Active(save) && save.ftue.step == FtueStep.Construction && definition?.type != NexusBuildingType.Temple)
        { ui.GetComponent<FtueController>()?.ShowNavigationGate(); return; }
        constructionCatalogPanel.SetActive(false);
        nexusWorldView?.BeginPlacement(contentId);
    }

    void AttachTooltip(Button button, string message)
    {
        if (button == null) return;
        NexusTooltipTrigger trigger = button.gameObject.AddComponent<NexusTooltipTrigger>();
        trigger.Initialize(
            () => { if (baseToast != null) baseToast.text = message; },
            () => { if (baseToast != null) baseToast.text = BaseHint(); });
    }

    static string BaseHint()
    {
        return GameInput.TouchMode ? GameText.Get("nexus.mobile.controls") :
            "Arraste com esquerdo para mover • segure direito para girar 360° • roda para zoom • clique para selecionar";
    }

    void OnBaseSelection(NexusBuildingState building)
    {
        if (building == null)
        {
            if (baseContextPanel != null) baseContextPanel.SetActive(false);
            return;
        }
        if (constructionCatalogPanel != null) constructionCatalogPanel.SetActive(false);
        if (baseHeroCardPanel != null) baseHeroCardPanel.SetActive(false);
        if (staffingPanel != null) staffingPanel.SetActive(false);
        HideResearchUI();
        RefreshBaseContext(building);
        baseContextPanel.SetActive(true);
        baseContextPanel.transform.SetAsLastSibling();
    }

    void RefreshBaseContext(NexusBuildingState building)
    {
        if (building == null || baseContextPanel == null) return;
        GameSaveData save = GameSaveService.Current;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        baseContextTitle.text = NexusBaseRules.DisplayName(building).ToUpperInvariant();
        string livingStatus = building.type == NexusBuildingType.TrainingGround ? "\n\nTREINO • " + NexusTrainingRules.Status(save) :
            building.type == NexusBuildingType.Inn || building.type == NexusBuildingType.Residence ? "\n\nMORADIA • " + NexusHousingRules.Status(save) : "";
        if (building.type == NexusBuildingType.TacticsRoom)
            livingStatus += "\n\nDOUTRINA • nível de pesquisa " + save.tacticsResearchLevel +
                " • formações e comandos avançados são liberados progressivamente";
        else if (building.type == NexusBuildingType.MagicResearchLaboratory || building.type == NexusBuildingType.Library ||
            building.type == NexusBuildingType.MagicHall)
            livingStatus += "\n\nARCANO • selecione um herói na base antes de pesquisar ou refinar conhecimento";
        else if (building.type == NexusBuildingType.AdvancementHall)
        {
            HeroInstance target = selectedBaseHero != null && selectedBaseHero.isAlive ? selectedBaseHero : NexusHero();
            livingStatus += "\n\nRITUAL • " + (target == null ? "selecione um herói no Nexus" :
                target.displayName + " " + target.Stars + " • nível " + target.level + "/" + NexusRules.LevelCap(target) +
                " • exige " + ConversionRules.Requirement(save,target.starGrade)) +
                "\nRECEITA BAIXA • Vento(D-) + Fogo(D-) + Água(D-) → Pedra de Avanço Menor(D)";
        }
        baseContextDetails.text = (definition == null ? "" : definition.description + "\n" + definition.StageAt(building.level) + "\n") +
            NexusBaseRules.SelectionSummary(save, building) + livingStatus + "\n\nTRABALHO • " + NexusStaffingRules.Status(save, building);
        baseContextStaff.interactable = NexusStaffingRules.UnlockedFor(save, building) && save.activeMission == null;
        baseContextStaff.GetComponentInChildren<Text>().text = NexusStaffingRules.UnlockedFor(save, building) ? "EQUIPE DE TRABALHO" : "EQUIPE • REQUER OFICINA";
        bool hasFunction = IsSettlementBuilding(save, building) || building.type == NexusBuildingType.Temple || building.type == NexusBuildingType.AdvancementHall || building.type == NexusBuildingType.ConversionChamber || building.type == NexusBuildingType.MemoryHall ||
            NexusResearchRules.IsResearchFacility(building) ||
            BuildingDestination(building.type).HasValue;
        baseContextOpen.gameObject.SetActive(hasFunction);
        if (hasFunction)
        {
            string functionCaption = definition == null ? "ABRIR" : definition.function.ToUpperInvariant();
            if (building.type == NexusBuildingType.TrainingGround)
            {
                int assigned = NexusTrainingRules.AssignedHeroes(save).Count;
                functionCaption = "GERENCIAR TREINO • " + assigned + "/" + NexusTrainingRules.Capacity(save);
            }
            else if (building.type == NexusBuildingType.AdvancementHall)
            {
                HeroInstance target = selectedBaseHero != null && selectedBaseHero.isAlive ? selectedBaseHero : NexusHero();
                functionCaption = target == null ? "SELECIONE UM HERÓI" : "AVANÇAR • " + target.displayName.ToUpperInvariant();
            }
            else if (NexusResearchRules.IsResearchFacility(building)) functionCaption = "ABRIR PESQUISA";
            baseContextOpen.GetComponentInChildren<Text>().text = functionCaption;
        }
        bool trainingGround = building.type == NexusBuildingType.TrainingGround;
        bool cafeteria = building.type == NexusBuildingType.Refectory;
        bool advancementHall = building.type == NexusBuildingType.AdvancementHall;
        bool recoveryRoom = building.type == NexusBuildingType.Inn;
        if (recoveryRoom)
            baseContextDetails.text += "\n\nAUTONOMIA • Heróis podem escolher por conta própria um condicionamento de resistência ao descansar. O Mestre não pode ordenar dor.";
        bool fusionPart = building.type == NexusBuildingType.Forge || building.type == NexusBuildingType.Smithy ||
            building.type == NexusBuildingType.Carpentry || building.type == NexusBuildingType.ReinforcementFacility;
        bool magicFusionPart = building.type == NexusBuildingType.MagicResearchLaboratory ||
            building.type == NexusBuildingType.AlchemyLaboratory || building.type == NexusBuildingType.Library;
        bool producer = definition != null && (definition.goldPerHour > 0 || definition.materialsPerHour > 0);
        baseContextCollect.gameObject.SetActive(producer || trainingGround || fusionPart || magicFusionPart || cafeteria || advancementHall);
        bool hasProduction = building.storedGold >= 1f || building.storedMaterials >= 1f;
        string fusionReason="";
        bool canFuse = fusionPart && NexusBaseRules.CanFuseEquipmentWorkshop(save, building.instanceId, out fusionReason);
        string magicFusionReason="";
        bool canFuseMagic = magicFusionPart && NexusBaseRules.CanFuseMagicHall(save, building.instanceId, out magicFusionReason);
        baseContextCollect.interactable = trainingGround || hasProduction || canFuse || canFuseMagic || cafeteria || advancementHall;
        baseContextCollect.GetComponentInChildren<Text>().text = advancementHall ? "SINTETIZAR PEDRA MENOR" :
            magicFusionPart ? (canFuseMagic ? "FUNDIR SALÃO MÁGICO" : "FUSÃO INDISPONÍVEL") :
            fusionPart ? (canFuse ? "FUNDIR OFICINA" : "FUSÃO INDISPONÍVEL") : trainingGround ?
            "FOCO • " + CampaignRules.TrainingName(save.nexusTrainingFocus).ToUpperInvariant() : cafeteria ? "COZINHAR CARNE" :
            hasProduction ? "COLETAR" : "PRODUZINDO…";
        bool canEdit = save.activeMission == null;
        int upgradeCost = NexusBaseRules.UpgradeCost(building);
        int upgradeGemCost = NexusBaseRules.UpgradeGemCost(building);
        int maxLevel = definition == null ? NexusBaseRules.MaxBuildingLevel : definition.maxLevel;
        bool automaticPlaza = SettlementRules.Enabled(save) && building.type == NexusBuildingType.NexusCore;
        bool levelAllowed = building.type == NexusBuildingType.NexusCore || building.level < SettlementRules.MaximumInstallationLevel(save);
        bool canUpgrade = canEdit && building.level < maxLevel && levelAllowed && save.nexusMaterials >= upgradeCost &&
            save.gems >= upgradeGemCost;
        baseContextUpgrade.interactable = canUpgrade && !automaticPlaza;
        baseContextUpgrade.GetComponentInChildren<Text>().text = automaticPlaza ? SettlementText.Get("settlement.tab.overview") + " · XP" : !canEdit ? "INDISPONÍVEL EM MISSÃO" :
            building.level >= maxLevel ? "NÍVEL MÁXIMO" : !levelAllowed ? (SettlementRules.Enabled(save) ?
            SettlementText.Format("settlement.plazaRequired", "level", building.level) : "REQUER CENTRO") :
            save.nexusMaterials < upgradeCost ? "FALTAM " + (upgradeCost - save.nexusMaterials) + " MAT." :
            save.gems < upgradeGemCost ? "FALTAM " + (upgradeGemCost - save.gems) + " GEMAS" :
            "MELHORAR • " + upgradeCost + " MAT. + " + upgradeGemCost + " GEMAS";
        bool fixedGate = building.type == NexusBuildingType.TowerGate;
        baseContextMove.interactable = canEdit && SettlementRules.CustomizerUnlocked(save);
        baseContextMove.GetComponentInChildren<Text>().text = !canEdit ? "INDISPONÍVEL EM MISSÃO" : fixedGate ?
            "MUDAR PAREDE • " + NexusBaseRules.GateWallName(building.rotationQuarterTurns) : "MOVER";
        bool mandatory = definition != null && definition.mandatory;
        baseContextDemolish.interactable = canEdit && !mandatory;
        baseContextDemolish.GetComponentInChildren<Text>().text = mandatory ? "ESSENCIAL" : "DEMOLIR";
        if (SettlementRules.Enabled(save)) RefreshSettlementContext(building);
        RefreshFeatureLocks(building,canEdit,fusionPart,magicFusionPart,canFuse,canFuseMagic,fusionReason,magicFusionReason);
        RefreshHudContext(building);
    }

    void OnBaseHeroSelected(HeroInstance hero)
    {
        if (hero == null || baseHeroCardPanel == null) return;
        selectedBaseHero = hero;
        nexusWorldView?.SetHudResidentLabel(hero);
        if (constructionCatalogPanel != null) constructionCatalogPanel.SetActive(false);
        if (baseContextPanel != null) baseContextPanel.SetActive(false);
        baseHeroName.text = hero.displayName.ToUpperInvariant() + "  " + hero.Stars;
        baseHeroSummary.text = "Nível " + hero.level + " • " + RoleName(hero.role) + "\n" +
            "Classe: " + HeroClassRules.DisplayClass(hero) + " • função: " + HeroIdentityRules.SquadDutyName(hero.squadDuty) + "\n" +
            "Ofício: " + (hero.profession ?? "Novato") + " • Potencial: " + HeroIdentityRules.PotentialLabel(hero) + "\n" +
            "Aptidões: " + HeroIdentityRules.AptitudesText(hero) + "\n" +
            WorldGenerationRules.RaceName(hero.race) + " • " + HeroIdentityRules.CompactSkillsText(hero, 5).Replace("\n", " • ") + "\n" +
            (hero.injuryDays > 0 ? NexusRules.InjuryName(hero.injuryType) + " • " + hero.injuryDays + " dia(s)" : "Saudável") +
            "\nMoradia: " + NexusHousingRules.HeroStatus(GameSaveService.Current, hero) +
            "\nAtividade no Nexus: " + nexusWorldView.ActivityForHero(hero) +
            (NexusResearchRules.HeroSelfAwarenessUnlocked(GameSaveService.Current, hero) ?
                "\n" + NexusResearchRules.HeroRecommendation(GameSaveService.Current, hero) : "");
        baseHeroCardPanel.SetActive(true);
        if (baseHud != null) baseHeroSummary.text = NexusHudProjection.Resident(GameSaveService.Current, hero, nexusWorldView.ActivityForHero(hero));
        baseHeroCardPanel.transform.SetAsLastSibling();
    }

    void OpenSelectedBaseHero()
    {
        if (selectedBaseHero == null) return;
        if (HeroProgressionRules.ClassPending(selectedBaseHero))
        {
            CloseBasePopups();
            progressionManagement.Show(GameSaveService.Current,ProgressionViewMode.Advance,selectedBaseHero,
                ()=>ui.inventory.NotifyProgressChanged());return;
        }
        nexusHeroId = selectedBaseHero.instanceId;
        if (HeroPreviewPanel.Instance != null) HeroPreviewPanel.Instance.Show(selectedBaseHero);
        else Show(NexusPage.Heroes);
    }

    void OnBaseEditChanged(bool editing, bool valid)
    {
        if (baseEditPanel == null) return;
        baseEditPanel.SetActive(editing);
        if (!editing) return;
        CloseBasePopups();
        baseEditPanel.SetActive(true);
        bool pinned = nexusWorldView != null && nexusWorldView.PreviewPinned;
        baseEditStatus.text = !pinned ? "CLIQUE NO TERRENO PARA FIXAR A POSIÇÃO" :
            valid ? "POSIÇÃO FIXADA E VÁLIDA • CONFIRME" : "POSIÇÃO INVÁLIDA • CLIQUE EM OUTRO LOCAL";
        if (baseHud != null) baseEditStatus.text=NexusBaseHudView.T(!pinned?"editPlace":valid?"editValid":"editInvalid");
        baseEditStatus.color = !pinned ? new Color(0.95f, 0.82f, 0.42f) :
            valid ? new Color(0.45f, 1f, 0.68f) : new Color(1f, 0.42f, 0.45f);
        if (baseEditConfirm != null) baseEditConfirm.interactable = valid && pinned;
        baseEditPanel.transform.SetAsLastSibling();
    }

    void OnBaseFeedback(string message)
    {
        nexusMessage = message;
        if (baseToast != null) baseToast.text = message;
        baseHud?.Notify(message);
        RefreshNexusResourceLine();
        ui?.RefreshAfterEquipmentChange();
        // Building upgrades (especially Dormitories) must invalidate every
        // capacity-dependent view immediately. Previously those views only
        // refreshed after a mission or roster mutation, which made a newly
        // purchased lodging level appear unusable until returning from Tower.
        if (ui != null && ui.inventory != null) ui.inventory.NotifyProgressChanged();
        if (nexusWorldView != null && nexusWorldView.IsEditing)
            OnBaseEditChanged(true, nexusWorldView.PreviewValid);
        else if (nexusWorldView != null)
            RefreshBaseContext(nexusWorldView.SelectedBuilding);
        if (constructionCatalogPanel != null && constructionCatalogPanel.activeSelf) RefreshConstructionCatalog();
    }

    void RequestDemolition()
    {
        if (!RequireTutorialAction("Facilities")) return;
        NexusBuildingState building = nexusWorldView == null ? null : nexusWorldView.SelectedBuilding;
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        if (building == null) { OnBaseFeedback("Selecione uma construção para demolir."); return; }
        if (definition != null && definition.mandatory) { OnBaseFeedback(definition.name + " é essencial e não pode ser demolida."); return; }
        UiPopupLayer.Show(demolitionConfirmPanel);
    }

    void ConfirmDemolition()
    {
        demolitionConfirmPanel.SetActive(false);
        nexusWorldView?.DemolishSelected();
    }

    void OpenSelectedBuilding()
    {
        NexusBuildingState selectedBuilding = nexusWorldView == null ? null : nexusWorldView.SelectedBuilding;
        if (!RequireTutorialBuilding(selectedBuilding)) return;
        if (OpenProgressionBuilding(selectedBuilding)) return;
        if (IsSettlementBuilding(GameSaveService.Current, selectedBuilding)) { OpenSettlementManagement(); return; }
        if (selectedBuilding != null && selectedBuilding.type == NexusBuildingType.MemoryHall)
        { OpenMemorialHall(); return; }
        HeroInstance researchHero = selectedBaseHero != null && selectedBaseHero.isAlive ? selectedBaseHero : NexusHero();
        if (selectedBuilding != null && NexusResearchRules.IsResearchFacility(selectedBuilding))
        { OpenResearch(selectedBuilding); return; }
        if (selectedBuilding != null && selectedBuilding.type == NexusBuildingType.TacticsRoom)
        {
            bool changed = TacticsResearchRules.TryResearch(GameSaveService.Current, selectedBuilding, out string message);
            if (changed) GameSaveService.Save();
            OnBaseFeedback(message); return;
        }
        if (selectedBuilding != null && selectedBuilding.type == NexusBuildingType.AdvancementHall)
        {
            HeroInstance target = selectedBaseHero != null && selectedBaseHero.isAlive ? selectedBaseHero : NexusHero();
            if (target == null) { OnBaseFeedback("Selecione um herói vivo no Nexus para realizar o avanço."); return; }
            bool changed = NexusRules.Promote(GameSaveService.Current, target.instanceId, out string message);
            if (changed) { GameSaveService.Save(); ui.inventory.NotifyProgressChanged(); }
            OnBaseFeedback(message); return;
        }
        if (nexusWorldView != null && nexusWorldView.SelectedBuilding != null &&
            (nexusWorldView.SelectedBuilding.type == NexusBuildingType.AlchemyLaboratory ||
             nexusWorldView.SelectedBuilding.type == NexusBuildingType.MagicHall))
        {
            OpenPotionCrafting();
            return;
        }
        if (nexusWorldView != null && nexusWorldView.SelectedBuilding != null &&
            nexusWorldView.SelectedBuilding.type == NexusBuildingType.TrainingGround)
        {
            OpenTrainingSelection();
            return;
        }
        if (nexusWorldView != null && nexusWorldView.SelectedBuilding != null &&
            nexusWorldView.SelectedBuilding.type == NexusBuildingType.Temple)
        {
            OpenSynthesisTemple();
            return;
        }
        NexusPage? destination = nexusWorldView == null || nexusWorldView.SelectedBuilding == null
            ? (NexusPage?)null : BuildingDestination(nexusWorldView.SelectedBuilding.type);
        if (destination.HasValue) Show(destination.Value);
        else OnBaseFeedback("Esta construção ainda não possui uma tela própria.");
    }

    static NexusPage? BuildingDestination(NexusBuildingType type)
    {
        switch (type)
        {
            case NexusBuildingType.Altar: return NexusPage.Altar;
            case NexusBuildingType.TowerGate: return NexusPage.Preparation;
            case NexusBuildingType.Inn:
            case NexusBuildingType.Residence: return NexusPage.Heroes;
            case NexusBuildingType.Storage:
            case NexusBuildingType.Forge:
            case NexusBuildingType.Smithy:
            case NexusBuildingType.Carpentry:
            case NexusBuildingType.ReinforcementFacility:
            case NexusBuildingType.EquipmentWorkshop: return NexusPage.Equipment;
            case NexusBuildingType.AlchemyLaboratory:
            case NexusBuildingType.MagicHall: return NexusPage.Equipment;
            case NexusBuildingType.MagicResearchLaboratory:
            case NexusBuildingType.Library:
            case NexusBuildingType.TacticsRoom: return NexusPage.Preparation;
            case NexusBuildingType.TrainingGround:
            case NexusBuildingType.Refectory: return NexusPage.Preparation;
            default: return null;
        }
    }

}
