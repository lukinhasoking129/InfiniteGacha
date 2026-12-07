using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// GachaUI - Gerencia a interface do gacha: botões de pull, exibição de resultados UI (grid/scroll)
/// e previews (por padrão via RenderTexture/RawImage em ResultSlot).
///
/// Para evitar que objetos 3D sejam instanciados "no fundo" do mundo, a flag
/// enableWorldPreviews está desativada por padrão. Se quiser reativar previews em world space,
/// marque enableWorldPreviews = true no Inspector (mas atenção: isso volta a instanciar objetos na cena).
public partial class GachaUI : MonoBehaviour
{
    [Header("Managers & Data")]
    public GachaSystem gacha;
    public CurrencyManager currency;
    public InventoryManager inventory;

    public static int StandardCost => BalanceCatalog.Economy.standardSummonGoldCost;
    [Header("Costs")]
    public int costPerPull;
    public static int AdvancedCost => BalanceCatalog.Economy.advancedSummonGemCost;
    public static int PremiumCost => BalanceCatalog.Economy.premiumSummonGemCost;

    [Header("UI References")]
    public Text gemsText;
    public Transform resultsContainer;      // Content do Scroll View (GridLayoutGroup)
    public GameObject resultSlotPrefab;     // prefab UI do slot (com ResultSlot)
    public ScrollRect resultsScrollRect;    // ScrollRect do Scroll View
    public bool clearPreviousResults = true;

    [Header("World 3D Previews (disabled by default)")]
    [Tooltip("Quando false, NÃO irão ser instanciados modelos 3D no mundo — apenas os previews em panel (RenderTexture).")]
    public bool enableWorldPreviews = false;
    public Transform results3DParent;       // opcional - usado apenas se enableWorldPreviews == true
    public Transform previewSpawnPoint;     // opcional - usado apenas se enableWorldPreviews == true
    public float previewSpacing = 1.2f;
    public float previewScale = 1f;
    public float previewLift = 0.5f;

    // estado runtime
    private GameObject currentPreviewInstance;
    private Text emptyResultsText;
    private Text resultsStatus;
    private SummonResultsView resultsView;
    private EquipmentSummonUI equipmentSummonUI;
    private bool altarVisible;
    private bool equipmentMode;
    readonly List<Button> pullButtons = new List<Button>();
    readonly List<HeroInstance> lastSummonResults = new List<HeroInstance>();
    public NexusNavigationUI NavigationUI { get; private set; }
    public NexusStartupUI StartupUI { get; private set; }
    public PartyManager Party { get; private set; }
    public ExpeditionController Expedition { get; private set; }
    public const string UiVersion = "0.123.0";

    void OnApplicationPause(bool paused)
    {
        if (paused && GameSaveService.HasSaveOnDisk && (Expedition == null || !Expedition.ArenaOpen)) GameSaveService.Save();
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused && GameSaveService.HasSaveOnDisk && (Expedition == null || !Expedition.ArenaOpen)) GameSaveService.Save();
    }

    void Start()
    {
        Application.lowMemory += OnLowMemory;
        GameText.Initialize(GameSaveService.Current);
        GameText.Changed += RefreshLocalizedChrome;
        // Serialized v0.29 scenes still contain 100; balance is authoritative
        // in code so migrated projects cannot keep the obsolete cheap summon.
        costPerPull = StandardCost;
        bool hadExistingSave = GameSaveService.HasSaveOnDisk;
        if (gacha == null) Debug.LogWarning("GachaUI: gacha não atribuído.");
        if (currency == null) Debug.LogWarning("GachaUI: currency não atribuído.");
        if (resultsContainer == null) Debug.LogWarning("GachaUI: resultsContainer não atribuído.");
        if (resultSlotPrefab == null) Debug.LogWarning("GachaUI: resultSlotPrefab não atribuído.");
        if (resultsScrollRect == null) Debug.LogWarning("GachaUI: resultsScrollRect não atribuído.");

        // Se world previews estiverem desativados, limpe quaisquer objetos já existentes no results3DParent
        if (!enableWorldPreviews && results3DParent != null)
        {
            for (int i = results3DParent.childCount - 1; i >= 0; i--)
                Destroy(results3DParent.GetChild(i).gameObject);
        }

        ConfigurePrototypeStyle();
        Canvas rootCanvas = gemsText != null ? gemsText.GetComponentInParent<Canvas>() : null;
        InitializeSummonExperience(rootCanvas);
        if (rootCanvas != null)
        {
            equipmentSummonUI = gameObject.AddComponent<EquipmentSummonUI>();
            equipmentSummonUI.Initialize(this, rootCanvas);
            InitializeSummonHub(rootCanvas);
        }
        RefreshGems();
        RestoreRecentResults();
        if (inventory != null && gemsText != null && resultsView != null)
        {
            Party = gameObject.AddComponent<PartyManager>();
            Party.Initialize(inventory);
            Expedition = gameObject.AddComponent<ExpeditionController>();
            Expedition.Initialize(this, gemsText.GetComponentInParent<Canvas>());
            NavigationUI = gameObject.AddComponent<NexusNavigationUI>();
            NavigationUI.Initialize(this, Party, gemsText.GetComponentInParent<Canvas>());
            StartupUI = gameObject.AddComponent<NexusStartupUI>();
            StartupUI.Initialize(this, gemsText.GetComponentInParent<Canvas>(), hadExistingSave);
        }
        if (rootCanvas != null)
        {
            AnimeUiPolish.Apply(rootCanvas);
            LocalizedCanvas.Apply(rootCanvas);
        }
        UpdateResultsStatus();
        GameAudioManager.Create(this);
        CombatPresentationController.Create(this);
        gameObject.AddComponent<HeroSkillNoticeView>().Initialize(rootCanvas, gemsText.font);
        gameObject.AddComponent<DungeonActivityRunner>().Initialize(this);
        gameObject.AddComponent<FtueController>().Initialize(this, rootCanvas);
        if (rootCanvas != null) gameObject.AddComponent<NexusCompanionUI>().Initialize(this, rootCanvas);
        if (rootCanvas != null) gameObject.AddComponent<ReturnHubUI>().Initialize(this, rootCanvas);
        gameObject.AddComponent<ReturnTelemetryListener>().Initialize(this);
        gameObject.AddComponent<WorldDialogueController>().Initialize(this, rootCanvas);
    }

    void OnLowMemory()
    {
        if (GameSaveService.HasSaveOnDisk) GameSaveService.Save();
    }

    void RestoreRecentResults()
    {
        if (inventory == null || inventory.Heroes == null || inventory.Heroes.Count == 0)
            return;

        if (gacha != null)
            inventory.BindDefinitions(gacha.pool);

        int firstIndex = Mathf.Max(0, inventory.Heroes.Count - 10);
        var recentHeroes = new List<HeroInstance>();
        for (int i = firstIndex; i < inventory.Heroes.Count; i++)
        {
            HeroInstance hero = inventory.Heroes[i];
            if (hero != null)
                recentHeroes.Add(hero);
        }

        lastSummonResults.Clear();
        lastSummonResults.AddRange(recentHeroes);
    }

    void ConfigurePrototypeStyle()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
            mainCamera.backgroundColor = new Color(0.018f, 0.026f, 0.045f, 1f);

        Canvas rootCanvas = gemsText != null ? gemsText.GetComponentInParent<Canvas>() : null;
        if (rootCanvas == null) return;

        resultsStatus = GetOrCreateText(rootCanvas.transform, "ResultsStatus", gemsText.font);
        resultsStatus.fontSize = 12;
        resultsStatus.text = $"v{UiVersion}  •  Preparando resultados…  •  F8: diagnóstico";
        resultsStatus.color = new Color(0.65f, 0.78f, 0.9f, 1f);
        resultsStatus.alignment = TextAnchor.MiddleCenter;
        resultsStatus.raycastTarget = false;
        SetRect(resultsStatus.rectTransform, new Vector2(0.02f, 0.005f), new Vector2(0.98f, 0.048f));
        resultsStatus.gameObject.SetActive(false);

        RectTransform canvasRect = rootCanvas.transform as RectTransform;
        if (canvasRect != null)
            canvasRect.localScale = Vector3.one;

        Image backdrop = GetOrCreateImage(rootCanvas.transform, "SummonBackdrop");
        backdrop.color = new Color(0.008f, 0.016f, 0.042f, 0.62f);
        backdrop.raycastTarget = false;
        SetRect(backdrop.rectTransform, Vector2.zero, Vector2.one);
        backdrop.transform.SetAsFirstSibling();

        Image headerRail = GetOrCreateImage(rootCanvas.transform, "GlobalHeaderPanel");
        headerRail.color = new Color(0.012f, 0.026f, 0.060f, 0.90f);
        headerRail.raycastTarget = false;
        SetRect(headerRail.rectTransform, new Vector2(0.018f, 0.885f), new Vector2(0.982f, 0.985f));
        Image headerAccent = GetOrCreateImage(headerRail.transform, "HeaderAccent");
        headerAccent.color = new Color(0.82f, 0.64f, 0.26f, 0.90f);
        headerAccent.raycastTarget = false;
        SetRect(headerAccent.rectTransform, new Vector2(0.015f, 0.02f), new Vector2(0.985f, 0.045f));

        Text title = GetOrCreateText(rootCanvas.transform, "SummonTitle", gemsText.font);
        title.text = GameText.Get("nav.title.summon", GameText.Arg("world", NexusNamingRules.DisplayName(GameSaveService.Current)));
        title.color = new Color(0.58f, 0.86f, 1f, 1f);
        title.fontSize = 25;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.raycastTarget = false;
        SetRect(title.rectTransform, new Vector2(0.32f, 0.89f), new Vector2(0.96f, 0.975f));

        if (gemsText != null)
        {
            gemsText.color = new Color(0.90f, 0.94f, 1f, 1f);
            gemsText.fontSize = 18;
            gemsText.fontStyle = FontStyle.Bold;
            gemsText.alignment = TextAnchor.MiddleLeft;
            gemsText.raycastTarget = false;
            gemsText.resizeTextForBestFit = true;
            gemsText.resizeTextMinSize = 12;
            gemsText.resizeTextMaxSize = 18;
            SetRect(gemsText.rectTransform, new Vector2(0.035f, 0.89f), new Vector2(0.31f, 0.975f));
            gemsText.transform.SetAsLastSibling();
        }

        // Retire the old scroll hierarchy as a unit. Its nested layout and
        // scrollbar drivers were still active after the previous patches.
        if (resultsScrollRect != null)
        {
            RectTransform legacyArea = FindResultsArea(resultsScrollRect.transform);
            if (legacyArea != null && legacyArea != rootCanvas.transform)
                legacyArea.gameObject.SetActive(false);
        }

        resultsView = SummonResultsView.Create(rootCanvas.transform, gemsText.font);
        resultsView.transform.SetSiblingIndex(1);
        resultsContainer = resultsView.Content;
        resultsScrollRect = resultsView.Scroll;
        emptyResultsText = resultsView.EmptyLabel;

        RectTransform buttonsPanel = null;
        pullButtons.Clear();

        foreach (Button button in rootCanvas.GetComponentsInChildren<Button>(true))
        {
            if (button.name != "PullOnce" && button.name != "PullTen")
                continue;

            if (buttonsPanel == null)
                buttonsPanel = button.transform.parent as RectTransform;

            pullButtons.Add(button);
            button.transform.SetParent(rootCanvas.transform, false);
            button.gameObject.SetActive(true);

            Image buttonImage = button.GetComponent<Image>();
            if (buttonImage != null)
                buttonImage.color = new Color(0.09f, 0.31f, 0.43f, 1f);

            SetRect(
                button.transform as RectTransform,
                button.name == "PullOnce" ? new Vector2(0.29f, 0.055f) : new Vector2(0.515f, 0.055f),
                button.name == "PullOnce" ? new Vector2(0.485f, 0.145f) : new Vector2(0.71f, 0.145f));
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            Text label = button.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.text = GameText.Get(button.name == "PullOnce" ? "summon.common.one" : "summon.common.ten");
                label.color = Color.white;
                label.fontStyle = FontStyle.Bold;
                label.fontSize = 15;
                label.alignment = TextAnchor.MiddleCenter;
            }
        }

        if (pullButtons.Exists(button => button != null && button.name == "PullOnce"))
        {
            GameObject advancedObject = new GameObject("PullAdvanced", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            advancedObject.layer = rootCanvas.gameObject.layer;
            advancedObject.transform.SetParent(rootCanvas.transform, false);
            Image advancedImage = advancedObject.GetComponent<Image>();
            advancedImage.color = new Color(0.30f, 0.20f, 0.52f, 1f);
            Button advanced = advancedObject.GetComponent<Button>();
            advanced.targetGraphic = advancedImage;
            advanced.navigation = new Navigation { mode = Navigation.Mode.None };
            advanced.onClick.AddListener(OnPullAdvanced);
            Text label = GetOrCreateText(advancedObject.transform, "Text", gemsText.font);
            label.text = GameText.Get("summon.advanced");
            label.color = Color.white;
            label.fontStyle = FontStyle.Bold;
            label.fontSize = 13;
            label.alignment = TextAnchor.MiddleCenter;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 10;
            label.resizeTextMaxSize = 13;
            label.raycastTarget = false;
            SetRect(label.rectTransform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.96f));
            pullButtons.Add(advanced);

            GameObject premiumObject = new GameObject("PullPremium", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            premiumObject.layer = rootCanvas.gameObject.layer;
            premiumObject.transform.SetParent(rootCanvas.transform, false);
            Image premiumImage = premiumObject.GetComponent<Image>(); premiumImage.color = new Color(0.52f, 0.32f, 0.08f, 1f);
            Button premium = premiumObject.GetComponent<Button>(); premium.targetGraphic = premiumImage;
            premium.navigation = new Navigation { mode = Navigation.Mode.None }; premium.onClick.AddListener(OnPullPremium);
            Text premiumLabel = GetOrCreateText(premiumObject.transform, "Text", gemsText.font);
            premiumLabel.text = GameText.Get("summon.premium");
            premiumLabel.color = Color.white; premiumLabel.fontStyle = FontStyle.Bold; premiumLabel.fontSize = 13;
            premiumLabel.alignment = TextAnchor.MiddleCenter; premiumLabel.resizeTextForBestFit = true;
            premiumLabel.resizeTextMinSize = 9; premiumLabel.resizeTextMaxSize = 13; premiumLabel.raycastTarget = false;
            SetRect(premiumLabel.rectTransform, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.96f));
            pullButtons.Add(premium);
        }

        foreach (Button button in pullButtons)
        {
            Vector2 min = button.name == "PullOnce" ? new Vector2(0.035f, 0.055f) :
                button.name == "PullTen" ? new Vector2(0.275f, 0.055f) : button.name == "PullAdvanced" ? new Vector2(0.515f, 0.055f) : new Vector2(0.755f, 0.055f);
            Vector2 max = button.name == "PullOnce" ? new Vector2(0.255f, 0.145f) :
                button.name == "PullTen" ? new Vector2(0.495f, 0.145f) : button.name == "PullAdvanced" ? new Vector2(0.735f, 0.155f) : new Vector2(0.975f, 0.155f);
            SetRect(button.transform as RectTransform, min, max);
        }

        if (buttonsPanel != null && buttonsPanel != rootCanvas.transform)
        {
            HorizontalLayoutGroup layout = buttonsPanel.GetComponent<HorizontalLayoutGroup>();
            if (layout != null)
                layout.enabled = false;

            ContentSizeFitter fitter = buttonsPanel.GetComponent<ContentSizeFitter>();
            if (fitter != null)
                fitter.enabled = false;

            Image panelImage = buttonsPanel.GetComponent<Image>();
            if (panelImage != null)
            {
                panelImage.color = Color.clear;
                panelImage.raycastTarget = false;
            }

            // Os botoes agora sao filhos diretos do Canvas. O painel antigo possuia
            // ContentSizeFitter e podia voltar a tamanho zero depois do Start.
            buttonsPanel.gameObject.SetActive(false);
        }

        title.transform.SetAsLastSibling();
        if (gemsText != null) gemsText.transform.SetAsLastSibling();
        foreach (Button button in pullButtons)
            button.transform.SetAsLastSibling();
        resultsStatus.transform.SetAsLastSibling();
    }

    static RectTransform FindResultsArea(Transform start)
    {
        RectTransform current = start as RectTransform;
        while (current != null && current.parent != null && current.parent.GetComponent<Canvas>() == null)
            current = current.parent as RectTransform;
        return current;
    }

    static Image GetOrCreateImage(Transform parent, string objectName)
    {
        Transform existing = parent.Find(objectName);
        if (existing != null)
        {
            Image existingImage = existing.GetComponent<Image>();
            if (existingImage != null) return existingImage;
        }

        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.layer = parent.gameObject.layer;
        imageObject.transform.SetParent(parent, false);
        return imageObject.GetComponent<Image>();
    }

    static Text GetOrCreateText(Transform parent, string objectName, Font font)
    {
        Transform existing = parent.Find(objectName);
        if (existing != null)
        {
            Text existingText = existing.GetComponent<Text>();
            if (existingText != null) return existingText;
        }

        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        textObject.layer = parent.gameObject.layer;
        textObject.transform.SetParent(parent, false);
        Text created = textObject.GetComponent<Text>();
        created.font = font;
        return created;
    }

    static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        if (rect == null) return;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
    }

    void OnEnable()
    {
        if (currency != null)
        {
            currency.GemsChanged += OnGemsChanged;
            currency.GoldChanged += OnGoldChanged;
        }
    }

    void OnDisable()
    {
        if (currency != null)
        {
            currency.GemsChanged -= OnGemsChanged;
            currency.GoldChanged -= OnGoldChanged;
        }
    }

    void OnGemsChanged(int value)
    {
        RefreshGems();
    }

    void OnGoldChanged(int value)
    {
        RefreshGems();
    }

    void RefreshGems()
    {
        GameSaveData save = GameSaveService.Current;
        if (gemsText != null && currency != null)
            gemsText.text = GameText.Get("currency.summary", GameText.Arg("gems", currency.gems), GameText.Arg("gold", currency.gold));
        RefreshCurrencyCapacityLink(save);
        NavigationUI?.RefreshGlobalResources();
        foreach (Button button in pullButtons)
        {
            bool premium = button.name == "PullPremium";
            bool advanced = premium || button.name == "PullAdvanced";
            int cost = premium ? PremiumCost : advanced ? AdvancedCost : costPerPull * (button.name == "PullTen" ? 10 : 1);
            int count = button.name == "PullTen" ? 10 : 1;
            bool permitted = advanced ? TutorialRules.CanUseAdvancedSummon(save) : TutorialRules.CanUseStandardSummon(save);
            string housingMessage;
            bool affordable = advanced ? currency != null && currency.CanAfford(cost) : currency != null && currency.CanAffordGold(cost);
            button.interactable = affordable && permitted &&
                NexusEconomyRules.CanReceiveHeroes(save, count, out housingMessage);
        }
        if (equipmentSummonUI != null) equipmentSummonUI.RefreshButtons();
        SummonHub?.Refresh();
    }

    void RefreshLocalizedChrome()
    {
        RefreshGems();
        foreach (Button button in pullButtons)
        {
            if (button == null) continue;
            string key = button.name == "PullOnce" ? "summon.common.one" :
                button.name == "PullTen" ? "summon.common.ten" :
                button.name == "PullAdvanced" ? "summon.advanced" : "summon.premium";
            Text label = button.GetComponentInChildren<Text>(true);
            if (label != null) label.text = GameText.Get(key);
        }
    }

    void OnDestroy()
    {
        Application.lowMemory -= OnLowMemory;
        GameText.Changed -= RefreshLocalizedChrome;
    }

    public void RefreshAfterEquipmentChange()
    {
        if (currency != null) currency.RefreshFromSave();
        RefreshGems();
        UpdateResultsStatus();
    }

    public void SetAltarVisible(bool visible)
    {
        if (resultsView == null) return;
        altarVisible = visible;
        ApplyAltarMode();
        UpdateResultsStatus();
    }

    public void SetAltarMode(bool showEquipment)
    {
        if(SummonPresentationBusy)return;
        if (showEquipment && NavigationUI != null && !NavigationUI.RequireTutorialAction("ItemSummon")) return;
        equipmentMode = showEquipment;
        if(SummonHub!=null)SummonHub.Preferences.equipment=showEquipment;
        ApplyAltarMode();
        UpdateResultsStatus();
    }

    void ApplyAltarMode()
    {
        if(SummonHub!=null)
        {
            if(!altarVisible){Ceremony.Close();heroSpendConfirmation.Close();equipmentSummonUI.ClosePresentation();}
            HideLegacySummonControls();SummonHub.SetVisible(altarVisible);return;
        }
        bool showHeroes = altarVisible && !equipmentMode;
        RefreshSummonExperience(showHeroes);
        bool wasVisible = resultsView.gameObject.activeSelf;
        foreach (Button button in pullButtons) button.gameObject.SetActive(showHeroes);
        if (!showHeroes)
        {
            // ResultSlot releases its camera on disable. Rebuild on the next visit.
            ClearResultsUI();
            resultsView.gameObject.SetActive(false);
        }
        else
        {
            resultsView.gameObject.SetActive(showHeroes);
            if (!wasVisible && lastSummonResults.Count > 0)
                AppendResultsUI(new List<HeroInstance>(lastSummonResults));
            resultsView.Refresh(true);
        }
        if (equipmentSummonUI != null) equipmentSummonUI.SetAltarState(altarVisible, equipmentMode);
    }

    // --- Botões públicos ---
    public void OnPullOnce()
    {
        TryPull(1, false);
    }

    public void OnPullTen()
    {
        TryPull(10, false);
    }

    public void OnPullAdvanced()
    {
        TryPullTier(1, SummonTier.Advanced);
    }

    public void OnPullPremium() { TryPullTier(1, SummonTier.Premium); }

    void TryPull(int count, bool advanced)
    {
        TryPullTier(count, advanced ? SummonTier.Advanced : SummonTier.Standard);
    }

    bool executingSummon;
    void TryPullTier(int count, SummonTier tier)
    {
        if(executingSummon||equipmentSummonUI?.Ceremony?.Busy==true)return;
        executingSummon=true;try{TryPullTierCore(count,tier);}finally{executingSummon=false;}
    }
    void TryPullTierCore(int count, SummonTier tier)
    {
        if (NavigationUI != null && !NavigationUI.RequireTutorialAction("HeroSummon")) return;
        if (Ceremony != null && Ceremony.Busy || heroSpendConfirmation != null && heroSpendConfirmation.Busy) return;
        if (currency == null || gacha == null || count <= 0) return;

        if (resultsView == null || resultSlotPrefab == null || resultsContainer == null)
        {
            Debug.LogError("GachaUI: interface de resultados indisponível; nenhuma gema foi gasta.");
            return;
        }

        GameSaveData save = GameSaveService.Current;
        string housingMessage;
        if (!NexusEconomyRules.CanReceiveHeroes(save, count, out housingMessage))
        {
            Debug.LogWarning(housingMessage);
            return;
        }
        bool advanced = tier != SummonTier.Standard;
        if (advanced && !TutorialRules.CanUseAdvancedSummon(save) || !advanced && !TutorialRules.CanUseStandardSummon(save))
        {
            Debug.LogWarning(TutorialRules.Guidance(save));
            return;
        }
        if (!gacha.CanPull(count))
        {
            Debug.LogWarning("GachaUI: invocacao cancelada porque o pool nao possui entradas validas.");
            return;
        }

        int totalCost = tier == SummonTier.Premium ? PremiumCost : advanced ? AdvancedCost : costPerPull * count;
        bool paid = advanced ? currency.Spend(totalCost) : currency.SpendGold(totalCost);
        if (!paid)
        {
            Debug.Log(advanced ? $"GachaUI: gemas insuficientes para {count} invocação(ões)." :
                $"GachaUI: ouro insuficiente para {count} invocação(ões) comum(ns).");
            return;
        }

        List<HeroInstance> results = gacha.Pull(count, tier);
        if (results.Count != count)
        {
            if (advanced) currency.Add(totalCost); else currency.AddGold(totalCost);
            Debug.LogError("GachaUI: o gacha nao entregou todos os resultados; o custo foi devolvido.");
            return;
        }

        LastHeroSummonCount=count;LastHeroSummonTier=tier;
        HandleResults(results, advanced);
    }

    // --- Processa resultados ---
    void HandleResults(List<HeroInstance> results, bool advanced = false)
    {
        if (results == null || results.Count == 0)
        {
            Debug.Log("GachaUI: Nenhum resultado retornado.");
            return;
        }

        if (inventory != null)
            inventory.AddRange(results);

        if (advanced && results.Count > 0)
        {
            TutorialRules.RecordAdvancedSummon(GameSaveService.Current, results[0]);
            GameSaveService.Save();
            if (currency != null) currency.RefreshFromSave();
        }

        if (clearPreviousResults) lastSummonResults.Clear();
        lastSummonResults.AddRange(results);
        if (NavigationUI != null && NavigationUI.CurrentPage != NexusPage.Altar)
            NavigationUI.Show(NexusPage.Altar);
        else
            AppendResultsUI(results);

        // Se a flag estiver ativa, exibimos também previews world-space (desativado por padrão)
        if (enableWorldPreviews)
            ShowResults3D(results);
        if (Ceremony != null) Ceremony.Begin(results, () => RefreshSummonExperience(altarVisible && !equipmentMode),RequestRepeatHeroSummon);
    }

    // --- UI: adiciona slots ao container (append) ---
    void AppendResultsUI(List<HeroInstance> results)
    {
        if(SummonHub!=null)return; // The fixed portraits are presented by the existing ceremony, not duplicated behind it.
        if (resultsContainer == null || resultSlotPrefab == null)
        {
            Debug.LogWarning("AppendResultsUI: resultsContainer ou resultSlotPrefab não atribuídos.");
            return;
        }

        if (clearPreviousResults)
            ClearResultsUI();

        // instancia e preenche slots
        for (int i = 0; i < results.Count; i++)
        {
            var data = results[i];
            var go = Instantiate(resultSlotPrefab, resultsContainer, false);
            go.transform.localScale = Vector3.one;
            go.SetActive(true);

            // se prefab tem ResultSlot, usa SetData (onde ResultSlot cuidará do preview via PreviewRenderer)
            var slotComp = go.GetComponent<ResultSlot>();
            if (slotComp != null)
            {
                slotComp.SetData(data);
            }
            else
            {
                var txt = go.GetComponentInChildren<Text>();
                var img = go.GetComponentInChildren<Image>();
                if (txt != null) txt.text = ResultSlot.ImmediateRevealText(data);

                CharacterData definition = data?.definition;
                if (img != null && definition != null && definition.sprite != null)
                    img.sprite = definition.sprite;

                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    HeroInstance captured = data;
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() =>
                    {
                        if (HeroPreviewPanel.Instance != null)
                            HeroPreviewPanel.Instance.Show(captured);
                    });
                }
            }

            // garante que o RectTransform do slot coincide com o cellSize do Grid (opcional)
            var rt = go.GetComponent<RectTransform>();
            var grid = resultsContainer.GetComponent<UnityEngine.UI.GridLayoutGroup>();
            if (rt != null && grid != null)
            {
                rt.sizeDelta = grid.cellSize;
            }
        }

        // força rebuild do layout
        var rect = resultsContainer as RectTransform;
        if (rect != null)
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rect);

        if (resultsView != null)
            resultsView.Refresh(true);

        UpdateResultsStatus();
        if (resultsScrollRect != null)
            StartCoroutine(ScrollToTopNextFrame());

        SetEmptyResultsVisible(false);
    }

    public void ClearResultsUI()
    {
        if (resultsContainer == null) return;

        for (int i = resultsContainer.childCount - 1; i >= 0; i--)
        {
            GameObject child = resultsContainer.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }

        SetEmptyResultsVisible(true);
    }

    void SetEmptyResultsVisible(bool visible)
    {
        if (emptyResultsText != null)
            emptyResultsText.gameObject.SetActive(visible);
    }

    IEnumerator ScrollToTopNextFrame()
    {
        yield return null;
        if (resultsScrollRect == null || !resultsScrollRect.gameObject.activeInHierarchy) yield break;
        Canvas.ForceUpdateCanvases();

        RectTransform contentRect = resultsContainer as RectTransform;
        if (contentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

        resultsScrollRect.verticalNormalizedPosition = 1f;
        if (resultsView != null) resultsView.Refresh(true);
        UpdateResultsStatus();
        yield return null;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8)) CopyUiDiagnostics();
    }

    public void UpdateResultsStatus()
    {
        if (resultsStatus == null) return;
        int saved = inventory != null ? inventory.Heroes.Count : 0;
        int equipment = GameSaveService.Current.equipmentInventory == null ? 0 : GameSaveService.Current.equipmentInventory.Count;
        string guidance = GameSaveService.Current.tutorialCompleted ? "" : "  •  " + TutorialRules.Guidance(GameSaveService.Current);
        int heroCapacity = NexusEconomyRules.HeroCapacity(GameSaveService.Current);
        int living = NexusHousingRules.LivingCount(GameSaveService.Current);
        string housing = living >= heroCapacity ? "  •  DORMITÓRIOS LOTADOS" : "  •  Vagas " + living + "/" + heroCapacity;
        resultsStatus.text = $"v{UiVersion}  •  {saved} herói(s){housing}  •  {equipment} equipamento(s)  •  Equipe {Party?.Count ?? 0}/5{guidance}  •  F8: diagnóstico";
    }

    [ContextMenu("Copiar diagnóstico da interface")]
    public void CopyUiDiagnostics()
    {
        string report = $"Infinite Gacha UI v{UiVersion}\nUnity {Application.unityVersion}\nTela {Screen.width}x{Screen.height}\n";
        report += $"Gemas={currency?.gems}, ouro={currency?.gold}, heróis salvos={inventory?.Heroes.Count}, prefab={resultSlotPrefab?.name}\n";
        report += resultsView != null ? resultsView.Describe() : "Interface de resultados não inicializada.\n";
        if (NavigationUI != null) report += NavigationUI.Describe();
        if (equipmentSummonUI != null) report += equipmentSummonUI.Describe();
        if (Expedition != null) report += Expedition.Describe();
        GUIUtility.systemCopyBuffer = report;
        Debug.Log(report);
        if (resultsStatus != null)
        {
            resultsStatus.text = $"v{UiVersion}  •  Diagnóstico copiado — cole na conversa (Ctrl+V).";
            resultsStatus.gameObject.SetActive(true);
            CancelInvoke(nameof(HideResultsStatus));
            Invoke(nameof(HideResultsStatus), 4f);
        }
    }

    void HideResultsStatus()
    {
        if (resultsStatus != null) resultsStatus.gameObject.SetActive(false);
    }

    // --- World 3D previews: só executa se enableWorldPreviews == true ---
    void ShowResults3D(List<HeroInstance> results)
    {
        if (!enableWorldPreviews)
        {
            // Proteção: nada a fazer quando desabilitado.
            Debug.Log("ShowResults3D: world previews desabilitados por enableWorldPreviews = false.");
            return;
        }

        // (Se você ativar enableWorldPreviews, aqui pode ficar sua implementação anterior
        //  para instanciar modelos no mundo. Por enquanto deixei a lógica separada.)
        Debug.Log("ShowResults3D: chamada com enableWorldPreviews = true (implementar se desejar).");
    }

    // --- Preview único (quando clica no botão do slot) ---
    // Se world previews estão desabilitados, Show3DPreview apenas loga (você pode adaptar para abrir o RawImage do slot)
    public void Show3DPreview(HeroInstance data)
    {
        if (!enableWorldPreviews)
        {
            Debug.Log("Show3DPreview: world previews desabilitados. Use o preview dentro do slot (RenderTexture).");
            return;
        }

        // se por algum motivo habilitar, mantenha a antiga lógica (implemente se necessário)
        Camera cam = Camera.main;
        Vector3 spawnPos = previewSpawnPoint != null ? previewSpawnPoint.position : (cam != null ? cam.transform.position + cam.transform.forward * 3f : Vector3.zero);
        CharacterData definition = data?.definition;
        if (definition == null || definition.prefab3D == null)
        {
            Debug.Log("Show3DPreview: heroi sem definicao visual ou prefab3D.");
            return;
        }

        if (currentPreviewInstance != null) Destroy(currentPreviewInstance);

        currentPreviewInstance = (results3DParent != null)
            ? Instantiate(definition.prefab3D, spawnPos, Quaternion.identity, results3DParent)
            : Instantiate(definition.prefab3D, spawnPos, Quaternion.identity);

        currentPreviewInstance.transform.localScale = Vector3.one * previewScale;
        var cols = currentPreviewInstance.GetComponentsInChildren<Collider>();
        foreach (var c in cols) c.enabled = false;

        if (cam != null)
        {
            Vector3 look = cam.transform.position - currentPreviewInstance.transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.0001f) currentPreviewInstance.transform.rotation = Quaternion.LookRotation(look);
        }

        currentPreviewInstance.transform.localScale = Vector3.zero;
        StartCoroutine(PopIn(currentPreviewInstance.transform, Vector3.one * previewScale, 0.2f));
    }

    IEnumerator PopIn(Transform t, Vector3 targetScale, float duration)
    {
        if (t == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            t.localScale = Vector3.Lerp(Vector3.zero, targetScale, p);
            yield return null;
        }
        t.localScale = targetScale;
    }

    // Limpa previews 3D (só aplicável se enableWorldPreviews == true)
    public void Clear3DPreview()
    {
        if (currentPreviewInstance != null) Destroy(currentPreviewInstance);

        if (results3DParent == null) return;
        for (int i = results3DParent.childCount - 1; i >= 0; i--)
            Destroy(results3DParent.GetChild(i).gameObject);
    }

    // OnDrawGizmosSelected removido para evitar confusão visual ao trabalhar apenas com panels.
}
