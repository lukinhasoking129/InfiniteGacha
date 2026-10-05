using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject nexusPanel;
    GameObject nexusLegacyAdminRoot;
    Text nexusResources, nexusEvent, nexusHeroName, nexusHeroStats, nexusStatus, donorCaption, synthesisCaption;
    RawImage iselPortrait;
    PreviewRenderer.PreviewHandle iselPreview;
    GameObject deathNoticePanel;
    GameObject synthesisChamberPanel;
    GameObject nexusBasePanel;
    GameObject constructionCatalogPanel, baseContextPanel, baseEditPanel, baseHeroCardPanel, demolitionConfirmPanel;
    NexusWorldView nexusWorldView;
    public NexusWorldView AudioWorldView => nexusWorldView;
    Text baseTitle, baseToast, baseContextTitle, baseContextDetails, baseEditStatus, baseHeroName, baseHeroSummary;
    ScrollRect constructionCatalogScroll;
    RectTransform constructionCatalogRows;
    Button baseContextOpen, baseContextCollect, baseContextUpgrade, baseContextMove, baseContextDemolish, baseEditConfirm;
    Button returnToBaseButton;
    Text deathNoticeText;
    Text chamberReceiver, chamberDonor, chamberConsequences, chamberActionCaption;
    Button chamberActionButton;
    readonly Button[] facilityButtons = new Button[4];
    Button enhanceWeaponButton, enhanceArmorButton, treatButton, promoteButton, awakenButton, synthesisButton;
    string nexusHeroId, synthesisDonorId, nexusMessage = "Escolha uma instalação ou desenvolva um herói.";
    HeroInstance selectedBaseHero;
    bool synthesisArmed;
    string lastSynthesisResult;
    float nextProductionRefresh;

    public void ShowNexusMessage(string message)
    {
        if (!string.IsNullOrEmpty(message)) nexusMessage = CampaignEventText.Present(GameSaveService.Current, null, message);
        Show(NexusPage.Nexus);
        if (GameSaveService.Current.recentDeathIds != null && GameSaveService.Current.recentDeathIds.Count > 0)
            ShowDeathNotice(message);
    }

    void BuildNexus(Transform canvas)
    {
        RectTransform panel = Panel("NexusFacilities", canvas);
        nexusPanel = panel.gameObject;
        panel.GetComponent<Image>().color = new Color(0.018f, 0.030f, 0.052f, 0.90f);
        RawImage mural = Rect("NexusMural", panel, 0, 0, 1, 1).gameObject.AddComponent<RawImage>();
        mural.texture = Resources.Load<Texture2D>("Textures/Battlefields/NexusStone");
        // The generated asset is an environmental identity layer: readable,
        // but quiet enough that facility labels remain the focus.
        mural.color = new Color(0.48f, 0.72f, 0.82f, 0.25f);
        mural.raycastTarget = false;
        mural.transform.SetAsFirstSibling();

        // The first playable versions exposed a facility/hero debug dashboard
        // behind the 3D base. Keep its references for save migration and old
        // actions, but never render it in the player-facing flow. The Nexus
        // world, contextual building panels and dedicated synthesis chamber are
        // now the only presentations of these systems.
        RectTransform legacyAdmin = Rect("LegacyNexusAdmin", panel, 0f, 0f, 1f, 1f);
        nexusLegacyAdminRoot = legacyAdmin.gameObject;

        nexusResources = Label(legacyAdmin, "Resources", "", 0.025f, 0.915f, 0.79f, 0.99f, 16, TextAnchor.MiddleCenter);
        nexusResources.resizeTextForBestFit = true; nexusResources.resizeTextMinSize = 10; nexusResources.resizeTextMaxSize = 16;
        returnToBaseButton = Button(legacyAdmin, "OpenBase", "VOLTAR À BASE", 0.815f, 0.92f, 0.975f, 0.985f, ShowNexusBase);
        float[] x = { 0.025f, 0.265f, 0.505f, 0.745f, 0.235f, 0.475f, 0.715f, 0.975f };
        for (int i = 0; i < 4; i++)
        {
            int index = i;
            facilityButtons[i] = Button(legacyAdmin, "Facility_" + i, "INSTALAÇÃO", x[i], 0.735f, x[i + 4], 0.90f,
                () => UpgradeNexusFacility((NexusFacility)index));
        }
        nexusEvent = Label(legacyAdmin, "DailyEvent", "", 0.125f, 0.645f, 0.975f, 0.725f, 13, TextAnchor.MiddleLeft);
        iselPortrait = Rect("IselPortrait", legacyAdmin, 0.025f, 0.625f, 0.115f, 0.73f).gameObject.AddComponent<RawImage>();
        iselPortrait.color = Color.white;

        Button(legacyAdmin, "PreviousNexusHero", "< HERÓI", 0.025f, 0.535f, 0.17f, 0.63f, () => ChangeNexusHero(-1));
        nexusHeroName = Label(legacyAdmin, "NexusHeroName", "", 0.18f, 0.535f, 0.82f, 0.63f, 18, TextAnchor.MiddleCenter);
        nexusHeroName.resizeTextForBestFit = true; nexusHeroName.resizeTextMinSize = 11; nexusHeroName.resizeTextMaxSize = 18;
        Button(legacyAdmin, "NextNexusHero", "HERÓI >", 0.83f, 0.535f, 0.975f, 0.63f, () => ChangeNexusHero(1));
        nexusHeroStats = Label(legacyAdmin, "NexusHeroStats", "", 0.20f, 0.355f, 0.975f, 0.525f, 13, TextAnchor.UpperCenter);

        enhanceWeaponButton = Button(legacyAdmin, "EnhanceWeapon", "ARMA +", 0.025f, 0.235f, 0.205f, 0.34f, () => RunHeroAction(true, false, false, false));
        enhanceArmorButton = Button(legacyAdmin, "EnhanceArmor", "ARMADURA +", 0.217f, 0.235f, 0.397f, 0.34f, () => RunHeroAction(false, false, false, false));
        treatButton = Button(legacyAdmin, "TreatHero", "RECUPERAR", 0.409f, 0.235f, 0.589f, 0.34f, () => RunHeroAction(false, true, false, false));
        promoteButton = Button(legacyAdmin, "PromoteHero", "PROMOVER", 0.601f, 0.235f, 0.781f, 0.34f, () => RunHeroAction(false, false, true, false));
        awakenButton = Button(legacyAdmin, "AwakenHero", "DESPERTAR", 0.793f, 0.235f, 0.975f, 0.34f, () => RunHeroAction(false, false, false, true));

        Button donor = Button(legacyAdmin, "SynthesisDonor", "MATERIAL", 0.025f, 0.115f, 0.49f, 0.215f, ChangeSynthesisDonor);
        donorCaption = donor.GetComponentInChildren<Text>();
        synthesisButton = Button(legacyAdmin, "Synthesize", "SÍNTESE", 0.51f, 0.115f, 0.975f, 0.215f, BeginOrConfirmSynthesis);
        synthesisCaption = synthesisButton.GetComponentInChildren<Text>();
        nexusStatus = Label(legacyAdmin, "NexusStatus", "", 0.025f, 0.015f, 0.975f, 0.105f, 12, TextAnchor.MiddleCenter);
        nexusStatus.resizeTextForBestFit = true; nexusStatus.resizeTextMinSize = 8; nexusStatus.resizeTextMaxSize = 12;

        RectTransform deathPanel = Rect("IselDeathNotice", panel, 0.11f, 0.10f, 0.89f, 0.90f);
        deathNoticePanel = deathPanel.gameObject;
        Image deathBackground = deathPanel.gameObject.AddComponent<Image>();
        deathBackground.color = new Color(0.025f, 0.018f, 0.035f, 1);
        Outline deathOutline = deathPanel.gameObject.AddComponent<Outline>();
        deathOutline.effectColor = new Color(0.65f, 0.20f, 0.26f, 1); deathOutline.effectDistance = new Vector2(3, -3);
        Text deathTitle = Label(deathPanel, "Title", "ISEL • REGISTRO DOS QUE RETORNARAM À DEUSA", 0.05f, 0.84f, 0.95f, 0.96f, 19, TextAnchor.MiddleCenter);
        deathTitle.fontStyle = FontStyle.Bold;
        deathNoticeText = Label(deathPanel, "Message", "", 0.07f, 0.31f, 0.93f, 0.82f, 16, TextAnchor.MiddleCenter);
        deathNoticeText.resizeTextForBestFit = true; deathNoticeText.resizeTextMinSize = 11; deathNoticeText.resizeTextMaxSize = 16;
        Button(deathPanel, "Close", "PRESERVAR MEMÓRIA E FECHAR", 0.27f, 0.055f, 0.73f, 0.16f, () => deathNoticePanel.SetActive(false));
        deathNoticePanel.SetActive(false);
        memorialEntryButton = Button(deathPanel, "OpenMemorial", GameText.Get("memorial.open"), 0.12f, 0.17f, 0.88f, 0.27f, OpenMemorialHall);
        RefreshMemorialAccess();
        BuildNexusBase(panel);
        BuildSynthesisChamber(canvas);
        nexusLegacyAdminRoot.SetActive(false);
    }

    void BuildSynthesisChamber(Transform parent)
    {
        RectTransform chamber = Rect("SynthesisChamber", parent, 0.025f, 0.035f, 0.975f, 0.885f);
        synthesisChamberPanel = chamber.gameObject;
        Canvas chamberCanvas = chamber.gameObject.AddComponent<Canvas>();
        chamberCanvas.overrideSorting = true;
        chamberCanvas.sortingOrder = 120;
        chamber.gameObject.AddComponent<GraphicRaycaster>();
        // A Graphic placed on the same object as a nested Canvas can be batched
        // by the parent canvas. Use a child backdrop so the opaque background,
        // panels and controls are guaranteed to share the modal sorting layer.
        RectTransform backdrop = Rect("OpaqueBackdrop", chamber, 0f, 0f, 1f, 1f);
        Image darkness = backdrop.gameObject.AddComponent<Image>();
        darkness.color = new Color(0.018f, 0.006f, 0.026f, 1f);
        darkness.raycastTarget = true;
        Outline border = backdrop.gameObject.AddComponent<Outline>();
        border.effectColor = new Color(0.46f, 0.12f, 0.48f, 1f); border.effectDistance = new Vector2(4, -4);

        Text title = Label(chamber, "Title", "CÂMARA DE SÍNTESE", 0.08f, 0.86f, 0.92f, 0.97f, 25, TextAnchor.MiddleCenter);
        title.fontStyle = FontStyle.Bold; title.color = new Color(0.92f, 0.72f, 1f);
        Text inscription = Label(chamber, "Inscription", "O Nexus não concede força sem cobrar uma existência.", 0.12f, 0.79f, 0.88f, 0.87f, 13, TextAnchor.MiddleCenter);
        inscription.fontStyle = FontStyle.Italic; inscription.color = new Color(0.70f, 0.58f, 0.74f);

        RectTransform receiverStone = Rect("ReceiverStone", chamber, 0.055f, 0.36f, 0.44f, 0.76f);
        receiverStone.gameObject.AddComponent<Image>().color = new Color(0.045f, 0.025f, 0.075f, 1f);
        Outline receiverOutline = receiverStone.gameObject.AddComponent<Outline>();
        receiverOutline.effectColor = new Color(0.20f, 0.66f, 0.84f, 0.85f); receiverOutline.effectDistance = new Vector2(2f, -2f);
        Label(receiverStone, "Heading", "RECIPIENTE • SOBREVIVE", 0.06f, 0.78f, 0.94f, 0.94f, 15, TextAnchor.MiddleCenter).color = new Color(0.58f, 0.90f, 1f);
        chamberReceiver = Label(receiverStone, "Hero", "", 0.07f, 0.24f, 0.93f, 0.77f, 17, TextAnchor.MiddleCenter);
        chamberReceiver.resizeTextForBestFit = true; chamberReceiver.resizeTextMinSize = 11; chamberReceiver.resizeTextMaxSize = 17;
        Button(receiverStone, "Previous", "◀ ANTERIOR", 0.05f, 0.05f, 0.47f, 0.20f, () => ChangeNexusHero(-1));
        Button(receiverStone, "Next", "PRÓXIMO ▶", 0.53f, 0.05f, 0.95f, 0.20f, () => ChangeNexusHero(1));

        RectTransform donorStone = Rect("DonorStone", chamber, 0.56f, 0.36f, 0.945f, 0.76f);
        donorStone.gameObject.AddComponent<Image>().color = new Color(0.075f, 0.018f, 0.038f, 1f);
        Outline donorOutline = donorStone.gameObject.AddComponent<Outline>();
        donorOutline.effectColor = new Color(0.86f, 0.20f, 0.35f, 0.85f); donorOutline.effectDistance = new Vector2(2f, -2f);
        Label(donorStone, "Heading", "MATERIAL • DESAPARECE", 0.06f, 0.78f, 0.94f, 0.94f, 15, TextAnchor.MiddleCenter).color = new Color(1f, 0.46f, 0.52f);
        chamberDonor = Label(donorStone, "Hero", "", 0.07f, 0.24f, 0.93f, 0.77f, 17, TextAnchor.MiddleCenter);
        chamberDonor.resizeTextForBestFit = true; chamberDonor.resizeTextMinSize = 11; chamberDonor.resizeTextMaxSize = 17;
        Button(donorStone, "Choose", "ESCOLHER OUTRO MATERIAL", 0.12f, 0.05f, 0.88f, 0.20f, ChangeSynthesisDonor);

        Text sigil = Label(chamber, "Sigil", "◇  ╳  ◇", 0.43f, 0.48f, 0.57f, 0.67f, 30, TextAnchor.MiddleCenter);
        sigil.color = new Color(0.78f, 0.25f, 0.86f); sigil.fontStyle = FontStyle.Bold;
        chamberConsequences = Label(chamber, "Consequences", "", 0.07f, 0.19f, 0.93f, 0.35f, 13, TextAnchor.MiddleCenter);
        chamberConsequences.resizeTextForBestFit = true; chamberConsequences.resizeTextMinSize = 9; chamberConsequences.resizeTextMaxSize = 13;
        chamberActionButton = Button(chamber, "Commit", "INICIAR SÍNTESE", 0.25f, 0.075f, 0.75f, 0.18f, BeginOrConfirmSynthesis);
        chamberActionCaption = chamberActionButton.GetComponentInChildren<Text>();
        Button(chamber, "Close", "SAIR DA CÂMARA", 0.78f, 0.075f, 0.95f, 0.18f, CloseSynthesisChamber);
        synthesisChamberPanel.SetActive(false);
    }

    void BuildNexusBase(Transform parent)
    {
        RectTransform overlay = Rect("NexusBaseMap", parent, 0.005f, 0.005f, 0.995f, 0.91f);
        nexusBasePanel = overlay.gameObject;
        overlay.gameObject.AddComponent<SafeAreaInset>();
        Image background = overlay.gameObject.AddComponent<Image>();
        background.color = new Color(0.008f, 0.016f, 0.030f, 1f);
        RectTransform island = Rect("NexusWorldViewport", overlay, 0.005f, 0.005f, 0.995f, 0.995f);
        RawImage liveWorld = island.gameObject.AddComponent<RawImage>();
        liveWorld.color = Color.white;
        liveWorld.raycastTarget = true;
        nexusWorldView = island.gameObject.AddComponent<NexusWorldView>();
        nexusWorldView.Initialize(liveWorld);
        nexusWorldView.Feedback += OnBaseFeedback;
        nexusWorldView.SelectionChanged += OnBaseSelection;
        nexusWorldView.HeroSelected += OnBaseHeroSelected;
        nexusWorldView.EditModeChanged += OnBaseEditChanged;

        baseTitle = Label(overlay, "BaseTitle", "SALA DE ESPERA • BASE PRINCIPAL", 0.025f, 0.91f, 0.40f, 0.985f, 17, TextAnchor.MiddleLeft);
        baseTitle.fontStyle = FontStyle.Bold;
        Button rotateCamera = Button(overlay, "RotateCamera", "↻ CÂMERA", 0.79f, 0.92f, 0.89f, 0.98f, () => nexusWorldView?.RotateCamera());
        Button resetCamera = Button(overlay, "ResetCamera", "CENTRAR", 0.90f, 0.92f, 0.975f, 0.98f, () => nexusWorldView?.ResetCamera());
        AttachTooltip(rotateCamera, "Gira a câmera 90°. A orientação é salva.");
        AttachTooltip(resetCamera, "Restaura posição, zoom e orientação da câmera.");

        RectTransform toastRoot = Rect("Toast", overlay, GameInput.TouchMode ? 0.42f : 0.29f,
            0.875f, 0.77f, 0.95f);
        toastRoot.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.055f, 0.075f, 0.88f);
        baseToast = Label(toastRoot, "Text", GameInput.TouchMode ? GameText.Get("nexus.mobile.controls") :
            "Arraste para mover a câmera • roda do mouse para zoom", 0.035f, 0.06f, 0.965f, 0.94f, 12, TextAnchor.MiddleCenter);
        baseToast.resizeTextForBestFit = true; baseToast.resizeTextMinSize = 9; baseToast.resizeTextMaxSize = 12;

        BuildConstructionCatalog(overlay);
        BuildBaseContextPanel(overlay);
        BuildBaseEditPanel(overlay);
        BuildBaseHeroCard(overlay);
        BuildDemolitionConfirmation(overlay);
        BuildStaffingUI(overlay);
        BuildTrainingUI(overlay);
        BuildProgressionUI(overlay);
        BuildResearchUI(overlay);

        RectTransform quickBar = Rect("QuickBar", overlay, 0.015f, 0.015f, 0.985f, 0.125f);
        quickBar.gameObject.AddComponent<Image>().color = new Color(0.012f, 0.025f, 0.043f, 0.94f);
        Button build = Button(quickBar, "Build", "＋ CONSTRUIR", 0.005f, 0.12f, 0.14f, 0.88f, ToggleConstructionCatalog);
        Button summon = Button(quickBar, "Summon", "◇ INVOCAR", 0.145f, 0.12f, 0.28f, 0.88f, () => Show(NexusPage.Altar));
        Button synthesis = Button(quickBar, "Synthesis", "✦ SÍNTESE", 0.285f, 0.12f, 0.42f, 0.88f, OpenSynthesisTemple);
        Button heroes = Button(quickBar, "Heroes", "♙ HERÓIS", 0.425f, 0.12f, 0.56f, 0.88f, () => Show(NexusPage.Heroes));
        Button items = Button(quickBar, "Items", "▣ ITENS", 0.565f, 0.12f, 0.675f, 0.88f, () => Show(NexusPage.Equipment));
        Button shop = Button(quickBar, "CombatShop", "◆ LOJA", 0.68f, 0.12f, 0.79f, 0.88f, () => Show(NexusPage.CombatShop));
        Button prepare = Button(quickBar, "Prepare", "⚔ PREPARAR", 0.795f, 0.12f, 0.895f, 0.88f, () => Show(NexusPage.Preparation));
        Button tower = Button(quickBar, "Tower", "▲ TORRE", 0.90f, 0.12f, 0.995f, 0.88f, () => Show(NexusPage.Mission));
        RememberTutorialShortcut(build, action: "Build"); RememberTutorialShortcut(summon, NexusPage.Altar);
        RememberTutorialShortcut(synthesis, action: "Synthesis"); RememberTutorialShortcut(heroes, NexusPage.Heroes);
        RememberTutorialShortcut(items, NexusPage.Equipment); RememberTutorialShortcut(shop, NexusPage.CombatShop);
        RememberTutorialShortcut(prepare, NexusPage.Preparation); RememberTutorialShortcut(tower, NexusPage.Mission);
        AttachTooltip(build, "Abra o catálogo para comprar e posicionar estruturas.");
        AttachTooltip(summon, "Acesse as invocações do Portal.");
        AttachTooltip(synthesis, "Entre na Câmara de Síntese. O material escolhido será removido permanentemente.");
        AttachTooltip(heroes, "Veja moradores, atributos e equipe.");
        AttachTooltip(items, "Abra o inventário e os equipamentos.");
        AttachTooltip(shop, "Compre livros de progressão suplementar diretamente no menu global.");
        AttachTooltip(prepare, "Prepare a formação antes de uma atividade.");
        AttachTooltip(tower, "Entre na Torre, escolha uma rota e receba recompensas.");
        nexusWorldView.SetRendering(false);
        nexusBasePanel.SetActive(false);
    }

    void CloseBasePopups()
    {
        if (constructionCatalogPanel != null) constructionCatalogPanel.SetActive(false);
        if (baseContextPanel != null) baseContextPanel.SetActive(false);
        if (baseHeroCardPanel != null) baseHeroCardPanel.SetActive(false);
        if (demolitionConfirmPanel != null) demolitionConfirmPanel.SetActive(false);
        if (trainingSelectionPanel != null) trainingSelectionPanel.SetActive(false);
        if (staffingPanel != null) staffingPanel.SetActive(false);
        if (settlementView != null) settlementView.Hide();
        if (progressionManagement != null) progressionManagement.Hide();
    }

    void ShowNexusBase()
    {
        if (nexusBasePanel == null) return;
        if (synthesisChamberPanel != null) synthesisChamberPanel.SetActive(false);
        if (nexusLegacyAdminRoot != null) nexusLegacyAdminRoot.SetActive(false);
        GameSaveData save = GameSaveService.Current;
        if (baseTitle != null) baseTitle.text = NexusNamingRules.DisplayName(save) + " • BASE PRINCIPAL";
        long now = System.DateTime.UtcNow.Ticks;
        bool changed = NexusEconomyRules.Accrue(save, now);
        string trainingMessage;
        changed |= NexusTrainingRules.Accrue(save, now, out trainingMessage);
        string housingMessage;
        changed |= NexusHousingRules.ApplyDailyNeeds(save, out housingMessage);
        if (!string.IsNullOrEmpty(trainingMessage)) nexusMessage = trainingMessage;
        else if (!string.IsNullOrEmpty(housingMessage)) nexusMessage = housingMessage;
        if (changed) GameSaveService.Save();
        RectTransform nexusRect = nexusPanel == null ? null : nexusPanel.transform as RectTransform;
        if (nexusRect != null) SummonResultsView.Stretch(nexusRect, new Vector2(0.012f, 0.02f), new Vector2(0.988f, 0.885f));
        nexusBasePanel.SetActive(true);
        if (returnToBaseButton != null) returnToBaseButton.gameObject.SetActive(false);
        nexusBasePanel.transform.SetAsLastSibling();
        nexusWorldView?.RefreshBase(save, ui.inventory.GetLivingHeroes());
        nexusWorldView?.SetRendering(true);
        nextProductionRefresh = Time.unscaledTime + 30f;
        RefreshNexusResourceLine();
        if (baseToast != null) baseToast.text = BaseHint();
    }

    void HideNexusBase()
    {
        nexusWorldView?.CancelEditing();
        CloseBasePopups();
        nexusWorldView?.SetRendering(false);
        if (nexusBasePanel != null) nexusBasePanel.SetActive(false);
        if (nexusLegacyAdminRoot != null) nexusLegacyAdminRoot.SetActive(false);
        RectTransform nexusRect = nexusPanel == null ? null : nexusPanel.transform as RectTransform;
        if (nexusRect != null) SummonResultsView.Stretch(nexusRect, new Vector2(0.055f, 0.07f), new Vector2(0.945f, 0.79f));
        if (returnToBaseButton != null) returnToBaseButton.gameObject.SetActive(true);
    }

    void OpenSynthesisTemple()
    {
        if (!RequireTutorialAction("Synthesis")) return;
        HideNexusBase();
        synthesisArmed = false;
        lastSynthesisResult = null;
        nexusMessage = "A Câmara está ativa. Escolha quem permanece e quem será consumido.";
        if (returnToBaseButton != null) returnToBaseButton.gameObject.SetActive(false);
        if (synthesisChamberPanel != null)
        {
            synthesisChamberPanel.SetActive(true);
            synthesisChamberPanel.transform.SetAsLastSibling();
            RefreshSynthesisChamber();
        }
    }

    void CloseSynthesisChamber()
    {
        synthesisArmed = false;
        if (synthesisChamberPanel != null) synthesisChamberPanel.SetActive(false);
        ShowNexusBase();
    }

    void Update()
    {
        UpdateCraftingMinigame();
        if (nexusBasePanel == null || !nexusBasePanel.activeInHierarchy || Time.unscaledTime < nextProductionRefresh) return;
        nextProductionRefresh = Time.unscaledTime + 30f;
        GameSaveData save = GameSaveService.Current;
        long now = System.DateTime.UtcNow.Ticks;
        string trainingMessage;
        bool changed = NexusEconomyRules.Accrue(save, now) | NexusTrainingRules.Accrue(save, now, out trainingMessage);
        if (!string.IsNullOrEmpty(trainingMessage))
        {
            if (progressionManagement != null && progressionManagement.gameObject.activeInHierarchy) progressionManagement.Refresh();
            nexusMessage = trainingMessage;
            if (baseToast != null) baseToast.text = trainingMessage;
        }
        if (changed) GameSaveService.Save();
        RefreshNexusResourceLine();
        if (nexusWorldView != null) RefreshBaseContext(nexusWorldView.SelectedBuilding);
    }

    void CycleTrainingAssignment()
    {
        GameSaveData save = GameSaveService.Current;
        HeroInstance selected = selectedBaseHero != null && selectedBaseHero.isAlive ? selectedBaseHero : NexusHero();
        if (selected == null) { OnBaseFeedback("Selecione um herói vivo no Nexus para treinar."); return; }
        string message;
        bool changed = NexusTrainingRules.Assign(save, selected.instanceId, System.DateTime.UtcNow.Ticks, out message);
        if (changed)
        {
            GameSaveService.Save();
            ui.inventory.NotifyProgressChanged();
        }
        OnBaseFeedback(message);
    }

    void CollectOrCycleTrainingFocus()
    {
        NexusBuildingState selected = nexusWorldView == null ? null : nexusWorldView.SelectedBuilding;
        if (!RequireTutorialBuilding(selected)) return;
        if (selected != null && selected.type == NexusBuildingType.TrainingGround)
        {
            GameSaveData save = GameSaveService.Current;
            save.nexusTrainingFocus = (TrainingFocus)(((int)save.nexusTrainingFocus + 1) % 4);
            GameSaveService.Save();
            OnBaseFeedback("Foco do Campo de Treino: " + CampaignRules.TrainingName(save.nexusTrainingFocus) +
            ". Ele prepara o próximo crescimento; não concede EXP.");
            return;
        }
        if (selected != null && selected.type == NexusBuildingType.Refectory)
        {
            string mealMessage;
            if (NexusEconomyRules.TryCookMeal(GameSaveService.Current, out mealMessage))
            { GameSaveService.Save(); GameEventBus.Publish(new KitchenPrepared()); }
            OnBaseFeedback(mealMessage);
            return;
        }
        if (selected != null && selected.type == NexusBuildingType.AdvancementHall)
        {
            string advancementMessage;
            if (AdvancementRules.TrySynthesizeLowStone(GameSaveService.Current, out advancementMessage))
            {
                GameSaveService.Save();
                ui.inventory.NotifyProgressChanged();
            }
            OnBaseFeedback(advancementMessage);
            return;
        }
        if (selected != null && (selected.type == NexusBuildingType.Forge || selected.type == NexusBuildingType.Smithy ||
            selected.type == NexusBuildingType.Carpentry || selected.type == NexusBuildingType.ReinforcementFacility))
        {
            string fusionMessage;
            if (NexusBaseRules.TryFuseEquipmentWorkshop(GameSaveService.Current, selected.instanceId, out fusionMessage))
            {
                GameSaveService.Save();
                nexusWorldView?.RefreshBase(GameSaveService.Current, ui.inventory.Heroes);
            }
            OnBaseFeedback(fusionMessage);
            return;
        }
        if (selected != null && (selected.type == NexusBuildingType.MagicResearchLaboratory ||
            selected.type == NexusBuildingType.AlchemyLaboratory || selected.type == NexusBuildingType.Library))
        {
            string fusionMessage;
            if (NexusBaseRules.TryFuseMagicHall(GameSaveService.Current, selected.instanceId, out fusionMessage))
            {
                GameSaveService.Save();
                nexusWorldView?.RefreshBase(GameSaveService.Current, ui.inventory.Heroes);
            }
            OnBaseFeedback(fusionMessage);
            return;
        }
        nexusWorldView?.CollectSelected();
    }

    HeroInstance NexusHero()
    {
        HeroInstance selected = ui.inventory.FindByInstanceId(nexusHeroId);
        if (selected != null && selected.isAlive) return selected;
        List<HeroInstance> living = ui.inventory.GetLivingHeroes();
        if (living.Count == 0) return null;
        nexusHeroId = living[0].instanceId;
        return living[0];
    }

    void ChangeNexusHero(int direction)
    {
        List<HeroInstance> living = ui.inventory.GetLivingHeroes();
        if (living.Count == 0) return;
        int index = living.FindIndex(hero => hero.instanceId == nexusHeroId);
        index = (Mathf.Max(0, index) + direction + living.Count) % living.Count;
        nexusHeroId = living[index].instanceId;
        synthesisDonorId = null;
        synthesisArmed = false;
        lastSynthesisResult = null;
        RefreshNexus();
        RefreshSynthesisChamber();
    }

    List<HeroInstance> EligibleDonors(HeroInstance receiver)
    {
        var result = new List<HeroInstance>();
        bool tutorialSynthesis = TutorialRules.Stage(GameSaveService.Current) == TutorialStage.Synthesis;
        foreach (HeroInstance hero in ui.inventory.Heroes)
            if (hero != null && hero.isAlive && !hero.isFavorite && hero != receiver && (tutorialSynthesis || !party.Contains(hero.instanceId))) result.Add(hero);
        return result;
    }

    void ChangeSynthesisDonor()
    {
        HeroInstance receiver = NexusHero();
        List<HeroInstance> donors = EligibleDonors(receiver);
        if (donors.Count == 0) { synthesisDonorId = null; nexusMessage = "Nenhum herói reserva disponível para síntese."; RefreshNexus(); RefreshSynthesisChamber(); return; }
        int index = donors.FindIndex(hero => hero.instanceId == synthesisDonorId);
        synthesisDonorId = donors[(index + 1) % donors.Count].instanceId;
        synthesisArmed = false;
        lastSynthesisResult = null;
        nexusMessage = "Material escolhido. A síntese remove esse herói permanentemente. " + NexusRules.SynthesisPreview(receiver, donors[(index + 1) % donors.Count]);
        RefreshNexus();
        RefreshSynthesisChamber();
    }

    void UpgradeNexusFacility(NexusFacility facility)
    {
        NexusBuildingState building = NexusBaseRules.FindFirst(GameSaveService.Current, BuildingTypeForFacility(facility));
        string message = "Construção indisponível.";
        bool changed = building != null && NexusBaseRules.TryUpgrade(GameSaveService.Current, building.instanceId, out message);
        if (building == null) message = "Construa " + NexusRules.FacilityName(facility) + " antes de melhorá-la.";
        FinishNexusAction(changed, message);
    }

    static NexusBuildingType BuildingTypeForFacility(NexusFacility facility)
    {
        switch (facility)
        {
            case NexusFacility.Storage: return NexusBuildingType.Storage;
            case NexusFacility.Refectory: return NexusBuildingType.Refectory;
            case NexusFacility.TrainingGround: return NexusBuildingType.TrainingGround;
            default: return NexusBuildingType.Inn;
        }
    }

    void RunHeroAction(bool weapon, bool treat, bool promote, bool awaken)
    {
        HeroInstance hero = NexusHero();
        if (hero == null) return;
        string message;
        bool changed = treat ? NexusRules.Treat(GameSaveService.Current, hero.instanceId, out message) :
            promote ? NexusRules.Promote(GameSaveService.Current, hero.instanceId, out message) :
            awaken ? NexusRules.Awaken(GameSaveService.Current, hero.instanceId, out message) :
            NexusRules.EnhanceEquipment(GameSaveService.Current, hero.instanceId, weapon, out message);
        FinishNexusAction(changed, message);
    }

    void BeginOrConfirmSynthesis()
    {
        HeroInstance receiver = NexusHero();
        HeroInstance donor = ui.inventory.FindByInstanceId(synthesisDonorId);
        if (receiver == null || donor == null)
        {
            nexusMessage = "Escolha um herói reserva no botão MATERIAL.";
            synthesisArmed = false;
            RefreshNexus();
            RefreshSynthesisChamber();
            return;
        }
        if (!synthesisArmed)
        {
            synthesisArmed = true;
            nexusMessage = "ATENÇÃO: " + donor.displayName + " desaparecerá. " + NexusRules.SynthesisPreview(receiver, donor) + " Clique CONFIRMAR SÍNTESE.";
            RefreshNexus();
            RefreshSynthesisChamber();
            return;
        }
        string message;
        GameEventBus.Publish(new UiConfirm("synthesize_hero"));
        bool changed = NexusRules.Synthesize(GameSaveService.Current, receiver.instanceId, donor.instanceId, out message);
        synthesisArmed = false;
        synthesisDonorId = null;
        lastSynthesisResult = changed ? message : null;
        FinishNexusAction(changed, message);
        RefreshSynthesisChamber();
    }

    void RefreshSynthesisChamber()
    {
        if (synthesisChamberPanel == null || chamberReceiver == null) return;
        HeroInstance receiver = NexusHero();
        HeroInstance donor = ui.inventory.FindByInstanceId(synthesisDonorId);
        chamberReceiver.text = receiver == null ? "NENHUM HERÓI DISPONÍVEL" :
            receiver.displayName + "  " + receiver.Stars + "\n" + RoleName(receiver.role) + " • Nível " + receiver.level +
            "\nPotencial " + HeroIdentityRules.PotentialLabel(receiver) + "\nAptidões: " + HeroIdentityRules.AptitudesText(receiver);
        chamberDonor.text = !string.IsNullOrEmpty(lastSynthesisResult) ? "MATERIAL CONSUMIDO\n\nA existência foi transferida." : donor == null ? "NENHUM MATERIAL ESCOLHIDO\n\nA transferência não pode começar." :
            donor.displayName + "  " + donor.Stars + "\n" + RoleName(donor.role) + " • Nível " + donor.level +
            "\nAptidões: " + HeroIdentityRules.AptitudesText(donor) + "\nESTE HERÓI SERÁ REMOVIDO";
        chamberConsequences.text = !string.IsNullOrEmpty(lastSynthesisResult) ? lastSynthesisResult : receiver == null || donor == null ?
            "Escolha dois heróis diferentes. Integrantes da equipe e favoritos não podem ser usados como material." :
            "CONSEQUÊNCIAS IRREVERSÍVEIS\n" + donor.displayName + " deixa o elenco permanentemente. " +
            receiver.displayName + " recebe atributos e pouca EXP residual pelas estrelas do material, mas acumula estresse +" + NexusRules.SynthesisMentalCost(receiver, donor) +
            " e trauma; habilidade e traço possuem apenas chances raras.\n" +
            NexusRules.SynthesisPreview(receiver, donor);
        chamberConsequences.color = synthesisArmed ? new Color(1f, 0.42f, 0.46f) : !string.IsNullOrEmpty(lastSynthesisResult) ? new Color(0.58f, 0.94f, 0.82f) : new Color(0.84f, 0.76f, 0.88f);
        chamberActionCaption.text = !string.IsNullOrEmpty(lastSynthesisResult) ? "SÍNTESE CONCLUÍDA" : synthesisArmed ? "CONFIRMAR SACRIFÍCIO" : "INICIAR SÍNTESE";
        chamberActionButton.GetComponent<Image>().color = synthesisArmed ? new Color(0.52f, 0.08f, 0.13f, 1f) : new Color(0.24f, 0.08f, 0.31f, 1f);
        chamberActionButton.interactable = string.IsNullOrEmpty(lastSynthesisResult) && receiver != null && donor != null && GameSaveService.Current.activeMission == null;
    }

    void FinishNexusAction(bool changed, string message)
    {
        nexusMessage = message;
        if (changed)
        {
            GameSaveService.Save();
            ui.inventory.NotifyProgressChanged();
        }
        RefreshNexus();
    }

    void RefreshNexus()
    {
        RefreshMemorialAccess();
        if (nexusResources == null) return;
        EnsureIselPreview();
        GameSaveData save = GameSaveService.Current;
        NexusBaseRules.EnsureLayout(save);
        RefreshNexusResourceLine();
        for (int i = 0; i < facilityButtons.Length; i++)
        {
            NexusFacility facility = (NexusFacility)i;
            NexusBuildingState building = NexusBaseRules.FindFirst(save, BuildingTypeForFacility(facility));
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
            int level = building == null ? 0 : building.level;
            int cost = NexusBaseRules.UpgradeCost(building);
            int gemCost = NexusBaseRules.UpgradeGemCost(building);
            string benefit = definition == null ? "construção necessária" : definition.BenefitAt(level);
            facilityButtons[i].GetComponentInChildren<Text>().text = NexusRules.FacilityName(facility) + "  NV." + level +
                "\n" + benefit + (building == null ? "" : level >= definition.maxLevel ? "  •  MÁXIMO" :
                    "  •  SUBIR: " + cost + " MAT. + " + gemCost + " GEMAS");
            facilityButtons[i].interactable = building != null && save.activeMission == null && level < definition.maxLevel &&
                (building.type == NexusBuildingType.NexusCore || level < NexusBaseRules.CoreLevel(save)) &&
                save.nexusMaterials >= cost && save.gems >= gemCost;
        }
        nexusEvent.text = WorldGenerationRules.ProfileLine(save) + "\nISEL • RELATÓRIO DE NECESSIDADES\n" + CampaignEventText.Present(save, null, NexusRules.AdministratorMessage(save)) +
            (string.IsNullOrEmpty(save.nexusEventText) ? "" : "\nREGISTRO • " + CampaignEventText.Present(save, null, save.nexusEventText));
        nexusEvent.resizeTextForBestFit = true;
        nexusEvent.resizeTextMinSize = 8;
        nexusEvent.resizeTextMaxSize = 13;
        HeroInstance hero = NexusHero();
        bool available = hero != null && save.activeMission == null;
        if (hero == null)
        {
            nexusHeroName.text = "NENHUM HERÓI VIVO";
            nexusHeroStats.text = "Invoque um herói para usar evolução, equipamento, treino e síntese.";
            donorCaption.text = "MATERIAL: NENHUM";
            enhanceWeaponButton.interactable = enhanceArmorButton.interactable = treatButton.interactable = promoteButton.interactable = awakenButton.interactable = synthesisButton.interactable = false;
        }
        else
        {
            nexusHeroName.text = hero.displayName + "  " + hero.Stars + "  •  NÍVEL " + hero.level + "/" + NexusRules.LevelCap(hero) +
                " (EXP " + hero.experience + "/" + CampaignRules.ExperienceRequired(hero) + ")";
            EquipmentInstance equippedWeapon = EquipmentGachaRules.Find(save, hero.equippedMainHandId);
            EquipmentInstance equippedOffhand = EquipmentGachaRules.Find(save, hero.equippedOffHandId);
            EquipmentInstance equippedArmor = EquipmentGachaRules.Find(save, hero.equippedArmorId);
            nexusHeroStats.text = "FUNÇÃO " + RoleName(hero.role).ToUpperInvariant() + "  •  OFÍCIO " + (hero.profession ?? "Novato").ToUpperInvariant() +
                "  •  " + WorldGenerationRules.RaceName(hero.race).ToUpperInvariant() +
                "  •  FOR " + HeroIdentityRules.TotalStrength(hero) + "/" + HeroIdentityRules.MaximumStrength(hero) +
                "  •  INT " + HeroIdentityRules.TotalIntelligence(hero) + "/" + HeroIdentityRules.MaximumIntelligence(hero) +
                "  •  VIT " + HeroIdentityRules.TotalResistance(hero) + "/" + HeroIdentityRules.MaximumResistance(hero) +
                "  •  AGI " + HeroIdentityRules.TotalAgility(hero) + "/" + HeroIdentityRules.MaximumAgility(hero) +
                "\nHABILIDADES: " + HeroIdentityRules.CompactSkillsText(hero, 8).Replace("\n", "  •  ") + "  •  MISSÕES " + hero.missionsCompleted + "  •  MVP " + hero.mvpCount +
                "\nPOTENCIAL " + HeroIdentityRules.PotentialLabel(hero).ToUpperInvariant() + "  •  TALENTOS " + HeroIdentityRules.TalentLabel(hero).ToUpperInvariant() +
                "  •  TRAUMA " + hero.trauma + " (" + MentalStateRules.TraumaName(hero.trauma).ToUpperInvariant() + ")" +
                "\nPRINCIPAL " + (equippedWeapon == null ? CampaignRules.MissionWeaponName(hero).ToUpperInvariant() : EquipmentGachaRules.EquippedRankText(equippedWeapon)) +
                "  •  SECUNDÁRIA " + EquipmentGachaRules.EquippedRankText(equippedOffhand) + "  •  ARMADURA " + EquipmentGachaRules.EquippedRankText(equippedArmor) +
                "  •  DESPERTAR " + hero.awakeningLevel + "/3" +
                (hero.injuryDays > 0 ? "  •  " + NexusRules.InjuryName(hero.injuryType).ToUpperInvariant() + " (" + hero.injuryDays + " DIA(S))" : "  •  SAUDÁVEL") +
                "\nNECESSIDADE • " + NexusRules.HeroNeed(save, hero);
            bool hasEquipmentFacility = NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) != null ||
                NexusBaseRules.FindFirst(save, NexusBuildingType.Forge) != null;
            enhanceWeaponButton.interactable = available && hasEquipmentFacility;
            enhanceArmorButton.interactable = available && hasEquipmentFacility;
            enhanceWeaponButton.GetComponentInChildren<Text>().text = hasEquipmentFacility ? "ARMA +" : "REQUER ARSENAL";
            enhanceArmorButton.GetComponentInChildren<Text>().text = hasEquipmentFacility ? "ARMADURA +" : "REQUER ARSENAL";
            treatButton.interactable = available && hero.injuryDays > 0 && save.trainingSupplies > 0;
            Text promoteCaption = promoteButton.GetComponentInChildren<Text>();
            promoteCaption.text = hero.starGrade < 6 ? "EVOLUIR" : hero.starGrade == 6 ? "ASCENSÃO ★7" : "LIMITE ★7";
            promoteButton.interactable = available && hero.starGrade < HeroIdentityRules.MaxHeroStars;
            awakenButton.interactable = available && hero.awakeningLevel < 3;
            HeroInstance donor = ui.inventory.FindByInstanceId(synthesisDonorId);
            donorCaption.text = donor == null ? "MATERIAL: ESCOLHER RESERVA" : "MATERIAL: " + donor.displayName + " " + donor.Stars;
            synthesisButton.interactable = available && EligibleDonors(hero).Count > 0;
        }
        synthesisCaption.text = synthesisArmed ? "CONFIRMAR • DESTRUIR MATERIAL" : "SÍNTESE • ATRIBUTOS/HERANÇA";
        nexusStatus.text = (!save.tutorialCompleted ? TutorialRules.Guidance(save) + "\n" : "") + nexusMessage;
        if (nexusBasePanel != null && nexusBasePanel.activeSelf)
        {
            nexusWorldView?.RefreshBase(save, ui.inventory.GetLivingHeroes());
            RefreshBaseContext(nexusWorldView == null ? null : nexusWorldView.SelectedBuilding);
            if (constructionCatalogPanel != null && constructionCatalogPanel.activeSelf) RefreshConstructionCatalog();
        }
    }

    void RefreshNexusResourceLine()
    {
        if (nexusResources == null) return;
        GameSaveData save = GameSaveService.Current;
        nexusResources.text = "GEMAS  " + save.gems + "  •  MATERIAIS  " + save.nexusMaterials + "/" + NexusEconomyRules.MaterialsCapacity(save) + "  •  ESSÊNCIA  " + save.heroEssence +
            "  •  HERÓIS  " + NexusHousingRules.LivingCount(save) + "/" + NexusEconomyRules.HeroCapacity(save) +
            "  •  RANQUEADOS  " + RankedMaterialRules.TotalQuantity(save) + "  •  SELOS  " + save.transcendenceSeals + "/10  •  NÚCLEO  " + save.apexCores + "  •  SUPRIMENTOS  " + save.trainingSupplies + "  •  DIA  " + save.campaignDay;
    }

    void EnsureIselPreview()
    {
        if (iselPreview == null && iselPortrait != null && PreviewRenderer.Instance != null)
            iselPreview = PreviewRenderer.Instance.CreateIselPreview(iselPortrait);
    }

    void ReleaseIselPreview()
    {
        if (iselPreview == null) return;
        PreviewRenderer.Instance?.ReleasePreview(iselPreview);
        iselPreview = null;
        if (iselPortrait != null) iselPortrait.texture = null;
    }

    void ShowDeathNotice(string fallback)
    {
        if (deathNoticePanel == null) return;
        var text = new StringBuilder();
        GameSaveData save = GameSaveService.Current;
        foreach (string id in save.recentDeathIds)
        {
            HeroInstance hero = save.heroes.Find(candidate => candidate != null && candidate.instanceId == id);
            if (hero == null) continue;
            if (text.Length > 0) text.AppendLine().AppendLine("— — —").AppendLine();
            text.AppendLine(hero.deathEpitaph);
            text.AppendLine();
            text.Append(hero.deathReason);
        }
        if (save.lastGroupEliminated)
        {
            if (text.Length > 0) text.AppendLine().AppendLine().AppendLine("— — —").AppendLine();
            text.Append(CampaignRules.GroupEliminationMessage(save.lastFloorsClimbed));
        }
        deathNoticeText.text = text.Length == 0 ? fallback : text.ToString();
        RefreshMemorialAccess();
        if (!MemorialRules.HasHall(save))
            deathNoticeText.text += "\n\n" + GameText.Get("lifecycle82.retained");
        deathNoticePanel.SetActive(true);
        deathNoticePanel.transform.SetAsLastSibling();
    }
}

public sealed class NexusTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    System.Action entered, exited;
    bool waiting, shown;
    float heldSince;

    public void Initialize(System.Action onEnter, System.Action onExit)
    {
        entered = onEnter;
        exited = onExit;
    }

    public void OnPointerEnter(PointerEventData eventData)
    { if (!GameInput.TouchMode) entered?.Invoke(); }
    public void OnPointerExit(PointerEventData eventData)
    { waiting = false; if (shown || !GameInput.TouchMode) exited?.Invoke(); shown = false; }
    public void OnPointerDown(PointerEventData eventData)
    { if (GameInput.TouchMode) { waiting = true; heldSince = Time.unscaledTime; } }
    public void OnPointerUp(PointerEventData eventData)
    { waiting = false; if (shown) exited?.Invoke(); shown = false; }
    void Update()
    {
        if (!waiting || shown || Time.unscaledTime - heldSince < 0.55f) return;
        shown = true;
        entered?.Invoke();
    }
    void OnDisable() { waiting = false; if (shown) exited?.Invoke(); shown = false; }
}
