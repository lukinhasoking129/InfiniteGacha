using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Text;

/// HeroPreviewPanel - mostra versão grande do herói (RenderTexture via PreviewRenderer),
/// além do nome, raridade, ícone, level e outros status.
/// Esta versão inclui logs de debug para ajudar a identificar se os dados chegam corretamente.
public partial class HeroPreviewPanel : MonoBehaviour
{
    public static HeroPreviewPanel Instance { get; private set; }

    [Header("UI (assign in Inspector)")]
    public GameObject panelRoot;      // root do painel (Active/Inactive)
    public RawImage bigPreviewRaw;    // RawImage grande para RenderTexture
    public Image iconImage;
    public Text nameText;
    public Text rarityText;
    public Text statsText;            // força, intelecto, resistência, agilidade e habilidade
    public Text descriptionText;
    public Button closeButton;

    [Header("Preview settings")]
    public int previewSize = 512;
    public float modelPreviewScale = 1.4f;

    PreviewRenderer.PreviewHandle previewHandle;
    HeroInstance currentData;
    Image panelBackground;
    Image rarityAccent;
    Outline previewOutline;
    ScrollRect statsScroll;
    Button featsButton;
    int? returnSortingOrder;
    public bool Visible => panelRoot != null && panelRoot.activeInHierarchy;
    public void HideSummonDetails(){if(returnSortingOrder.HasValue)Hide();}
    public void ShowFromSummon(HeroInstance hero)
    {
        Show(hero);
        Canvas modal=panelRoot==null?null:panelRoot.GetComponent<Canvas>();
        if(modal!=null){if(!returnSortingOrder.HasValue)returnSortingOrder=modal.sortingOrder;modal.sortingOrder=350;}
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Na cena antiga o script e o painel visual estavam no mesmo GameObject.
        // Desativar esse objeto tambem desativava o controlador e deixava a abertura
        // do modal dependente da ordem dos Canvas. Mantemos o controlador sempre vivo
        // e movemos os controles para um modal irmao criado no Canvas do gacha.
        if (panelRoot == null || panelRoot == gameObject)
        {
            panelRoot = CreateDedicatedModalRoot();
        }

        ConfigureModalLayout();

        // garante que comece desativado
        if (panelRoot != null) panelRoot.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Hide);
        }
    }

    GameObject CreateDedicatedModalRoot()
    {
        Transform modalParent = transform.parent;
        GachaUI gachaUI = FindObjectOfType<GachaUI>();
        if (gachaUI != null && gachaUI.gemsText != null)
        {
            Canvas gachaCanvas = gachaUI.gemsText.GetComponentInParent<Canvas>();
            if (gachaCanvas != null)
                modalParent = gachaCanvas.transform;
        }

        GameObject modalObject = new GameObject(
            "HeroDetailsModal",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Canvas),
            typeof(GraphicRaycaster));

        if (modalParent != null)
        {
            modalObject.layer = modalParent.gameObject.layer;
            modalObject.transform.SetParent(modalParent, false);
        }

        var movedRoots = new HashSet<Transform>();
        MoveControlToModal(nameText != null ? nameText.transform : null, modalObject.transform, movedRoots);
        MoveControlToModal(bigPreviewRaw != null ? bigPreviewRaw.transform : null, modalObject.transform, movedRoots);
        MoveControlToModal(statsText != null ? statsText.transform : null, modalObject.transform, movedRoots);
        MoveControlToModal(descriptionText != null ? descriptionText.transform : null, modalObject.transform, movedRoots);
        MoveControlToModal(closeButton != null ? closeButton.transform : null, modalObject.transform, movedRoots);
        MoveControlToModal(iconImage != null ? iconImage.transform : null, modalObject.transform, movedRoots);
        MoveControlToModal(rarityText != null ? rarityText.transform : null, modalObject.transform, movedRoots);

        Image oldBackground = GetComponent<Image>();
        if (oldBackground != null)
        {
            oldBackground.enabled = false;
            oldBackground.raycastTarget = false;
        }

        HorizontalLayoutGroup oldLayout = GetComponent<HorizontalLayoutGroup>();
        if (oldLayout != null)
            oldLayout.enabled = false;

        return modalObject;
    }

    void MoveControlToModal(Transform control, Transform modalTransform, HashSet<Transform> movedRoots)
    {
        if (control == null || modalTransform == null) return;

        Transform rootBelowController = control;
        while (rootBelowController.parent != null && rootBelowController.parent != transform)
            rootBelowController = rootBelowController.parent;

        if (rootBelowController.parent == transform && movedRoots.Add(rootBelowController))
            rootBelowController.SetParent(modalTransform, false);
    }

    void Update()
    {
        if (panelRoot != null && panelRoot.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            Hide();
    }

    public void Show(HeroInstance data)
    {
        if (data == null)
        {
            Debug.LogWarning("HeroPreviewPanel.Show: data is null");
            return;
        }

        currentData = data;
        RefreshEquipmentActions();

        if (panelRoot == null)
        {
            Debug.LogError("HeroPreviewPanel.Show: panelRoot é null — não é possível abrir o painel.");
            return;
        }

        Debug.Log($"HeroPreviewPanel.Show: abrindo painel para '{data.displayName}' (id='{data.instanceId}')");
        panelRoot.SetActive(true);
        panelRoot.transform.SetAsLastSibling();
        HeroFeatsPanel.Hide(panelRoot.transform);

        Color accent = RarityToColor(data.starGrade);
        if (rarityAccent != null) rarityAccent.color = accent;
        if (previewOutline != null) previewOutline.effectColor = new Color(accent.r, accent.g, accent.b, 0.9f);

        // Nome
        if (nameText != null)
        {
            nameText.text = string.IsNullOrEmpty(data.displayName) ? "(sem nome)" : data.displayName;
            nameText.color = accent;
        }

        // Raridade (texto + cor)
        if (rarityText != null && rarityText != statsText)
        {
            rarityText.text = data.Stars;
            rarityText.color = RarityToColor(data.starGrade);
        }

        // Ícone
        if (iconImage != null)
        {
            if (data.definition != null && data.definition.sprite != null) { iconImage.sprite = data.definition.sprite; iconImage.color = Color.white; }
            else { iconImage.sprite = null; iconImage.color = new Color(1,1,1,0); }
        }

        // Stats
        if (statsText != null)
        {
            statsText.text = BuildStatsText(data);
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(statsText.rectTransform);
            if (statsScroll != null) statsScroll.verticalNormalizedPosition = 1f;
        }
        else
            Debug.LogWarning("HeroPreviewPanel.Show: statsText não atribuído no Inspector — não será mostrado o texto de status.");

        // Descrição
        if (descriptionText != null)
            descriptionText.text = BuildDescriptionText(data);

        // preview grande via PreviewRenderer
        if (previewHandle != null)
        {
            PreviewRenderer.Instance?.ReleasePreview(previewHandle);
            previewHandle = null;
        }

        if (PreviewRenderer.Instance != null && bigPreviewRaw != null)
        {
            previewHandle = PreviewRenderer.Instance.CreateHeroPreview(
                data,
                bigPreviewRaw,
                previewSize,
                modelPreviewScale,
                new Color(0.018f, 0.026f, 0.045f, 1f));
        }
        else if (bigPreviewRaw != null)
        {
            bigPreviewRaw.texture = null;
            bigPreviewRaw.color = new Color(1,1,1,0.2f);
        }

        // debug: imprime todos os campos relevantes no Console para inspecionar valores
        Debug.Log(BuildDebugLog(data));
    }

    public void Hide()
    {
        FindObjectOfType<GachaUI>()?.NavigationUI?.CancelHeroEquipmentDetails(currentData?.instanceId);
        if(returnSortingOrder.HasValue&&panelRoot!=null)
        {panelRoot.GetComponent<Canvas>().sortingOrder=returnSortingOrder.Value;returnSortingOrder=null;}
        if (panelRoot != null) HeroFeatsPanel.Hide(panelRoot.transform);
        if (panelRoot != null) panelRoot.SetActive(false);

        if (previewHandle != null)
        {
            PreviewRenderer.Instance?.ReleasePreview(previewHandle);
            previewHandle = null;
        }
        currentData = null;
    }

    void ConfigureModalLayout()
    {
        if (panelRoot == null) return;

        SetRect(panelRoot.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        var oldLayout = panelRoot.GetComponent<HorizontalLayoutGroup>();
        if (oldLayout != null)
            oldLayout.enabled = false;

        panelBackground = panelRoot.GetComponent<Image>();
        if (panelBackground == null)
            panelBackground = panelRoot.AddComponent<Image>();
        // Fully opaque: details must never compete with the inventory behind it.
        panelBackground.color = new Color(0.012f, 0.020f, 0.035f, 1f);
        panelBackground.raycastTarget = true;

        Canvas modalCanvas = panelRoot.GetComponent<Canvas>();
        if (modalCanvas == null)
            modalCanvas = panelRoot.AddComponent<Canvas>();
        modalCanvas.overrideSorting = true;
        modalCanvas.sortingOrder = 200;

        if (panelRoot.GetComponent<GraphicRaycaster>() == null)
            panelRoot.AddComponent<GraphicRaycaster>();

        if (nameText != null)
        {
            SetRect(nameText.rectTransform, new Vector2(0.055f, 0.86f), new Vector2(0.80f, 0.955f));
            nameText.fontSize = 32;
            nameText.resizeTextForBestFit = true;
            nameText.resizeTextMinSize = 20;
            nameText.resizeTextMaxSize = 32;
            nameText.fontStyle = FontStyle.Bold;
            nameText.alignment = TextAnchor.MiddleLeft;
            nameText.horizontalOverflow = HorizontalWrapMode.Wrap;
            nameText.verticalOverflow = VerticalWrapMode.Truncate;
        }

        if (bigPreviewRaw != null)
        {
            SetRect(bigPreviewRaw.rectTransform, new Vector2(0.055f, 0.16f), new Vector2(0.46f, 0.83f));
            bigPreviewRaw.raycastTarget = false;
            bigPreviewRaw.uvRect = new Rect(0, 0, 1, 1);
            bigPreviewRaw.color = Color.white;

            previewOutline = bigPreviewRaw.GetComponent<Outline>();
            if (previewOutline == null)
                previewOutline = bigPreviewRaw.gameObject.AddComponent<Outline>();
            previewOutline.effectDistance = new Vector2(3f, -3f);
        }

        if (statsText != null)
        {
            statsScroll = CreateStatsScroll();
            statsText.transform.SetParent(statsScroll.viewport, false);
            RectTransform statsRect = statsText.rectTransform;
            statsRect.anchorMin = new Vector2(0, 1);
            statsRect.anchorMax = new Vector2(1, 1);
            statsRect.pivot = new Vector2(0.5f, 1);
            statsRect.anchoredPosition = Vector2.zero;
            statsRect.sizeDelta = new Vector2(-30, 0);
            statsRect.localScale = Vector3.one;
            statsText.fontSize = 14;
            statsText.fontStyle = FontStyle.Normal;
            statsText.alignment = TextAnchor.UpperLeft;
            statsText.color = new Color(0.88f, 0.91f, 0.96f, 1f);
            statsText.horizontalOverflow = HorizontalWrapMode.Wrap;
            statsText.verticalOverflow = VerticalWrapMode.Overflow;
            statsText.supportRichText = true;
            statsText.lineSpacing = 0.95f;
            ContentSizeFitter fitter = statsText.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = statsText.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            statsScroll.content = statsRect;
        }

        if (descriptionText != null)
            descriptionText.gameObject.SetActive(false);

        if (closeButton != null)
        {
            SetRect(closeButton.GetComponent<RectTransform>(), new Vector2(0.84f, 0.885f), new Vector2(0.95f, 0.945f));
            closeButton.navigation = new Navigation { mode = Navigation.Mode.None };

            Image closeImage = closeButton.GetComponent<Image>();
            if (closeImage != null)
                closeImage.color = new Color(0.34f, 0.10f, 0.13f, 1f);

            Text closeText = closeButton.GetComponentInChildren<Text>(true);
            if (closeText != null)
            {
                closeText.text = "FECHAR  ×";
                closeText.fontSize = 15;
                closeText.fontStyle = FontStyle.Bold;
                closeText.color = Color.white;
            }
        }

        if (featsButton == null && statsText != null)
        {
            GameObject objectRoot = new GameObject("OpenFeats", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            objectRoot.transform.SetParent(panelRoot.transform, false);
            SetRect(objectRoot.GetComponent<RectTransform>(), new Vector2(0.66f, 0.86f), new Vector2(0.81f, 0.95f));
            Image image = objectRoot.GetComponent<Image>();
            image.color = new Color(0.11f, 0.27f, 0.36f, 1f);
            featsButton = objectRoot.GetComponent<Button>();
            featsButton.targetGraphic = image;
            featsButton.onClick.AddListener(() => HeroFeatsPanel.Show(currentData, GameSaveService.Current,
                panelRoot.transform, statsText.font));
            GameObject labelRoot = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelRoot.transform.SetParent(objectRoot.transform, false);
            SetRect(labelRoot.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
            Text label = labelRoot.GetComponent<Text>();
            label.text = "FEITOS E TÍTULOS"; label.font = statsText.font; label.fontSize = 15;
            label.color = Color.white; label.alignment = TextAnchor.MiddleCenter; label.raycastTarget = false;
        }

        BuildEquipmentActions();
        Transform existingAccent = panelRoot.transform.Find("RarityAccent");
        if (existingAccent != null)
        {
            rarityAccent = existingAccent.GetComponent<Image>();
        }
        else
        {
            GameObject accentObject = new GameObject("RarityAccent", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            accentObject.transform.SetParent(panelRoot.transform, false);
            rarityAccent = accentObject.GetComponent<Image>();
            rarityAccent.raycastTarget = false;
            SetRect(accentObject.GetComponent<RectTransform>(), new Vector2(0.04f, 0.965f), new Vector2(0.96f, 0.978f));
        }
    }

    ScrollRect CreateStatsScroll()
    {
        Transform existing = panelRoot.transform.Find("StatsScroll");
        if (existing != null)
        {
            ScrollRect found = existing.GetComponent<ScrollRect>();
            if (found != null) return found;
        }
        GameObject root = new GameObject("StatsScroll", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        root.layer = panelRoot.layer;
        root.transform.SetParent(panelRoot.transform, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        SetRect(rect, new Vector2(0.50f, 0.12f), new Vector2(0.95f, 0.83f));
        Image background = root.GetComponent<Image>();
        background.color = new Color(0.025f, 0.045f, 0.068f, 1f);
        background.raycastTarget = true;
        ScrollRect scroll = root.GetComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 32f;
        scroll.viewport = rect;

        GameObject hintObject = new GameObject("ScrollHint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        hintObject.layer = panelRoot.layer;
        hintObject.transform.SetParent(panelRoot.transform, false);
        Text hint = hintObject.GetComponent<Text>();
        hint.font = statsText.font;
        hint.fontSize = 12;
        hint.fontStyle = FontStyle.Italic;
        hint.text = "ROLE PARA VER PERFIL, TRAÇOS, VÍNCULOS E HABILIDADES";
        hint.color = new Color(0.48f, 0.67f, 0.78f, 1f);
        hint.alignment = TextAnchor.MiddleCenter;
        hint.raycastTarget = false;
        SetRect(hint.rectTransform, new Vector2(0.50f, 0.065f), new Vector2(0.95f, 0.11f));
        return scroll;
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

    string BuildStatsText(HeroInstance data)
    {
        if (data == null) return "";

        var sb = new StringBuilder();
        HeroIdentityRules.UpgradeHero(data);
        string accentHex = ColorUtility.ToHtmlStringRGB(RarityToColor(data.starGrade));
        sb.AppendLine($"<color=#{accentHex}><size=22><b>{data.Stars}</b></size></color>   NÍVEL {data.level} (EXP {data.experience}/{CampaignRules.ExperienceRequired(data)})");
        sb.AppendLine($"<b>{HeroClassRules.DisplayClass(data).ToUpperInvariant()}</b>   •   FUNÇÃO {HeroIdentityRules.SquadDutyName(data.squadDuty).ToUpperInvariant()}   •   {(data.isFavorite ? "★ FAVORITO" : "NÃO FAVORITO")}");
        sb.AppendLine($"VOCAÇÃO {TranslateRole(data.role)}   •   {TranslateTemperament(data.temperament)}");
        sb.AppendLine($"<color=#8D9BB3>RAÇA</color>  {WorldGenerationRules.RaceName(data.race)}   •   <color=#8D9BB3>ORIGEM</color>  {data.origin}");
        string growth = data.growthRevealed ? HeroIdentityRules.GrowthName(data.growthType) : "Não revelado";
        sb.AppendLine($"<color=#8D9BB3>IMPULSO</color>  {HeroIdentityRules.DriveName(data.drive)}   •   <color=#8D9BB3>TÁTICA</color>  {HeroIdentityRules.TacticName(data.tactic)}");
        sb.AppendLine($"<color=#8D9BB3>ACEITAÇÃO DA INVOCAÇÃO</color>  {data.summoningAcceptance}/100   •   <color=#8D9BB3>APROVAÇÃO DO MESTRE</color>  {data.masterApproval}/100");
        if (data.magicAffinity != MagicAffinity.None)
            sb.AppendLine($"<color=#8D9BB3>AFINIDADE MÁGICA</color>  {data.magicAffinity}" +
                (data.secondaryMagicAffinity != MagicAffinity.None ? "   •   BASE/SECUNDÁRIA  " + data.secondaryMagicAffinity : ""));
        if (!string.IsNullOrWhiteSpace(data.relationshipCircleId))
            sb.AppendLine($"<color=#8D9BB3>LAÇO PRÉVIO</color>  {data.relationshipCircleName} • círculo de {Math.Max(2, data.relationshipCircleSize)} pessoa(s)");
        if (data.wantsToLeaveParty)
            sb.AppendLine($"<color=#FF9B9B><b>PEDIDO DE SAÍDA</b> • {data.leaveRequestReason}</color>");
        sb.AppendLine($"<color=#8D9BB3>CRESCIMENTO</color>  {growth}   •   <color=#8D9BB3>POTENCIAL</color>  {HeroIdentityRules.PotentialLabel(data)}");
        sb.AppendLine($"<color=#8D9BB3>TALENTOS</color>  {HeroIdentityRules.TalentLabel(data)}   •   Coragem {data.courage}   •   Disciplina {HeroIdentityRules.DisciplineScore(data)}   •   Liderança {HeroIdentityRules.LeadershipScore(data)}");
        sb.AppendLine();
        sb.AppendLine("<color=#8D9BB3><b>ATRIBUTOS</b></color>");
        sb.AppendLine($"CLASSE  <b>{HeroClassRules.DisplayClass(data)}</b>      FUNÇÃO  <b>{HeroIdentityRules.SquadDutyName(data.squadDuty)}</b>");
        sb.AppendLine($"VOCAÇÃO  <b>{TranslateRole(data.role)}</b>      OFÍCIO DE ORIGEM  <b>{data.profession}</b>");
        sb.AppendLine($"FORÇA  <b>{HeroIdentityRules.TotalStrength(data)}/{HeroIdentityRules.MaximumStrength(data)}</b>      INTELECTO  <b>{HeroIdentityRules.TotalIntelligence(data)}/{HeroIdentityRules.MaximumIntelligence(data)}</b>");
        sb.AppendLine($"VITALIDADE  <b>{HeroIdentityRules.TotalResistance(data)}/{HeroIdentityRules.MaximumResistance(data)}</b>      AGILIDADE  <b>{HeroIdentityRules.TotalAgility(data)}/{HeroIdentityRules.MaximumAgility(data)}</b>");
        sb.AppendLine($"HABILIDADE  <b>{HeroIdentityRules.EffectiveSkillLabel(data)}</b>");
        sb.AppendLine();
        sb.AppendLine("<color=#8D9BB3><b>ESTADO E EQUIPAMENTO</b></color>");
        sb.AppendLine($"VIDA  <b>{data.currentHealth}/{data.maxHealth}</b>      ESTRESSE  <b>{data.stress}</b>      FADIGA  <b>{data.fatigue}</b>      TRAUMA  <b>{data.trauma}</b>");
        if(data.killingAversionVersion>0)
            sb.AppendLine(GameText.Get("mental.ethics",GameText.Arg("targets",GameText.Get("mental.targets."+
                ((data.killingAversion&KillingAversion.All)!=0?"all":data.killingAversion==KillingAversion.None?"none":
                (data.killingAversion&(KillingAversion.Humans|KillingAversion.Animals))==(KillingAversion.Humans|KillingAversion.Animals)?"humansAnimals":
                (data.killingAversion&KillingAversion.Humans)!=0?"humans":"animals"))),GameText.Arg("tolerance",data.crisisTolerance)));
        if(!string.IsNullOrEmpty(data.mourningMessage))sb.AppendLine(GameText.LocalizeLiteral(data.mourningMessage));
        if (data.trauma > 0) sb.AppendLine($"<color=#D9A6D9>{MentalStateRules.TraumaName(data.trauma)} • recuperação gradual no Nexus</color>");
        if (data.mentalState != MentalState.Stable)
            sb.AppendLine($"<color=#FFB36B><b>{MentalStateRules.StatusMessage(data)}</b></color>");
        EquipmentInstance equippedWeapon = EquipmentGachaRules.Find(GameSaveService.Current, data.equippedMainHandId);
        EquipmentInstance equippedOffhand = EquipmentGachaRules.Find(GameSaveService.Current, data.equippedOffHandId);
        EquipmentInstance equippedArmor = EquipmentGachaRules.Find(GameSaveService.Current, data.equippedArmorId);
        sb.AppendLine($"PRINCIPAL  <b>{(equippedWeapon == null ? CampaignRules.MissionWeaponName(data) : EquipmentGachaRules.EquippedRankText(equippedWeapon))}</b>");
        sb.AppendLine($"SECUNDÁRIA  <b>{EquipmentGachaRules.EquippedRankText(equippedOffhand)}</b>      ARMADURA  <b>{EquipmentGachaRules.EquippedRankText(equippedArmor)}</b>      LIMITE  <b>{NexusRules.LevelCap(data)}</b>");
        if (!string.IsNullOrWhiteSpace(data.ownedMountType))
            sb.AppendLine($"MONTARIA  <b>{data.ownedMountType}</b>      EXPERIÊNCIA DE CONDUÇÃO  <b>{Math.Max(0, data.ridingExperience)}</b>" +
                (HeroSkillRules.HasLearnedAbility(data, "Hipismo Iniciante") ? "" : "      <color=#FFB36B>sem Hipismo</color>"));
        if (data.injuryDays > 0) sb.AppendLine($"<color=#FF8D7A><b>{NexusRules.InjuryName(data.injuryType).ToUpperInvariant()}</b>  •  {data.injuryDays} dia(s)</color>");
        if (data.awakeningLevel > 0) sb.AppendLine($"<color=#{accentHex}><b>DESPERTAR {data.awakeningLevel}/3</b>  •  {data.awakeningName}</color>");
        if (!data.isAlive)
        {
            sb.AppendLine();
            sb.AppendLine($"<color=#D65757><b>{data.deathEpitaph}</b></color>");
            sb.AppendLine($"<color=#FF9B9B>{data.deathReason}</color>");
        }
        sb.AppendLine();
        sb.AppendLine("<color=#8D9BB3><b>PERFIL</b></color>");
        sb.AppendLine(ModularCharacterFactory.Supports(data.race,data.weapon,data.offHandWeapon) && ModularCharacterFactory.Definition != null
            ? CharacterVisualProfile.Create(data.visualSeed,data.gender,data.role,data.starGrade).Describe(data.armor) : data.appearance);
        sb.AppendLine($"{ComposedIdentityRules.Prose(data,"background")}.");
        sb.AppendLine($"Objetivo: {ComposedIdentityRules.Prose(data,"goal")}.");
        sb.AppendLine($"Hábito: {ComposedIdentityRules.Prose(data,"habit")}.");
        sb.AppendLine($"Medo: {ComposedIdentityRules.Prose(data,"fear")}.");
        sb.AppendLine($"Motivação: {ComposedIdentityRules.Prose(data,"motivation")}.");
        sb.AppendLine($"Confiança no líder: {data.leaderTrust}/100   •   Percepção do Mestre: {data.masterApproval}/100");
        sb.AppendLine($"Última decisão do Mestre: {data.lastMasterDecision}");
        sb.AppendLine($"Aptidões civis: {HeroIdentityRules.AptitudesText(data)}");
        sb.AppendLine($"Afinidades com armas: {HeroIdentityRules.WeaponAffinitiesText(data)}");
        if (NexusResearchRules.HeroSelfAwarenessUnlocked(GameSaveService.Current, data))
            sb.AppendLine(NexusResearchRules.HeroRecommendation(GameSaveService.Current, data));
        if (data.bonds != null && data.bonds.Count > 0)
        {
            sb.AppendLine("Relações:");
            int shown = 0;
            foreach (HeroBond bond in data.bonds)
            {
                if (bond == null || shown >= 4) continue;
                HeroInstance other = FindHero(bond.targetHeroId);
                string name = other == null ? "Pessoa não identificada" : other.displayName;
                string relation = bond.rivalry - bond.affinity >= 45 ? "inimizade declarada" : bond.rivalry > bond.affinity ? "rivalidade" : bond.affinity >= 55 ? "confiança" : "convivência";
                sb.AppendLine($"• {name}: {relation} • afinidade {bond.affinity} • rivalidade {bond.rivalry} • {bond.sharedMissions} missão(ões) conjunta(s)");
                shown++;
            }
            if (data.bonds.Count > shown) sb.AppendLine($"• mais {data.bonds.Count - shown} vínculo(s) registrado(s)");
        }

        if (data.traits != null && data.traits.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("<color=#8D9BB3><b>TRAÇOS</b></color>");
            foreach (HeroTraitInstance trait in data.traits)
                sb.AppendLine(trait.isRevealed ? $"• <b>{trait.displayName}</b> — {trait.description}" : "• <i>Traço ainda desconhecido</i>");
        }

        if (data.abilities != null && data.abilities.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("<color=#8D9BB3><b>HABILIDADES DE COMBATE</b></color>");
            // Procedural lineages may contain thousands of compatible
            // combinations. A bounded summary prevents Unity UI from trying
            // to submit a single >65k-vertex text mesh.
            sb.AppendLine(HeroIdentityRules.CompactSkillsText(data, 24, true));
        }

        if (data.mentalScars != null && data.mentalScars.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("<color=#D9A6D9><b>LESÕES MENTAIS PERSISTENTES</b></color>");
            foreach (string scar in data.mentalScars) sb.AppendLine("• " + scar);
        }
        if (data.healedInjuryHistory != null && data.healedInjuryHistory.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("<color=#8D9BB3><b>HISTÓRICO FÍSICO • SEM PENALIDADE ATUAL</b></color>");
            foreach (string injury in data.healedInjuryHistory) sb.AppendLine("• " + injury);
        }
        if (data.missionHistory != null && data.missionHistory.Count > 0)
        {
            HeroMissionRecord latest = data.missionHistory[data.missionHistory.Count - 1];
            sb.AppendLine();
            sb.AppendLine("<color=#8D9BB3><b>HISTÓRICO DE MISSÕES</b></color>");
            sb.AppendLine($"{data.missionHistory.Count} registro(s) • última: andar {latest.floor}, {latest.missionType}, {latest.outcome}, {latest.enemiesDefeated} derrota(s).");
        }

        return sb.ToString();
    }

    static HeroInstance FindHero(string instanceId)
    {
        if (string.IsNullOrWhiteSpace(instanceId)) return null;
        GameSaveData save = GameSaveService.Current;
        return save == null || save.heroes == null
            ? null
            : save.heroes.Find(hero => hero != null && hero.instanceId == instanceId);
    }

    string BuildDescriptionText(HeroInstance data)
    {
        if (data == null) return "";
        return $"{data.displayName} {ComposedIdentityRules.Prose(data,"background")}. Foi invocado de {data.origin}.";
    }

    string BuildDebugLog(HeroInstance d)
    {
        if (d == null) return "CharacterData: null";
        var sb = new StringBuilder();
        sb.AppendLine("HeroInstance dump:");
        sb.AppendLine($"  instanceId: {d.instanceId}");
        sb.AppendLine($"  sourceCharacterId: {d.sourceCharacterId}");
        sb.AppendLine($"  name: {d.displayName}");
        sb.AppendLine($"  stars: {d.starGrade}");
        sb.AppendLine($"  level: {d.level}");
        sb.AppendLine($"  hp: {d.currentHealth}/{d.maxHealth}");
        sb.AppendLine($"  strength: {d.strength} + {d.equipmentStrengthBonus}");
        sb.AppendLine($"  intelligence: {d.intelligence} + {d.equipmentIntelligenceBonus}");
        sb.AppendLine($"  resistance: {d.resistance} + {d.equipmentResistanceBonus}");
        sb.AppendLine($"  agility: {d.agility}");
        sb.AppendLine($"  skill: {HeroIdentityRules.SkillLabel(d)}");
        sb.AppendLine($"  prefab3D: {(d.definition != null && d.definition.prefab3D != null ? d.definition.prefab3D.name : "null")}");
        return sb.ToString();
    }

    string TranslateRole(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Vanguard: return "Vanguarda";
            case HeroRole.Guardian: return "Guardião";
            case HeroRole.Duelist: return "Duelista";
            case HeroRole.Ranger: return "Atirador";
            case HeroRole.Arcanist: return "Arcanista";
            case HeroRole.Support: return "Suporte";
            default: return role.ToString();
        }
    }

    string TranslateTemperament(HeroTemperament temperament)
    {
        switch (temperament)
        {
            case HeroTemperament.Brave: return "Corajoso";
            case HeroTemperament.Cautious: return "Cauteloso";
            case HeroTemperament.Disciplined: return "Disciplinado";
            case HeroTemperament.Compassionate: return "Compassivo";
            case HeroTemperament.Curious: return "Curioso";
            case HeroTemperament.Rebellious: return "Rebelde";
            case HeroTemperament.Ruthless: return "Implacável";
            default: return temperament.ToString();
        }
    }

    Color RarityToColor(int stars)
    {
        switch (stars)
        {
            case 1: return new Color(0.9f, 0.9f, 0.9f);
            case 2: return new Color(0.3f, 0.8f, 0.3f);
            case 3: return new Color(0.25f, 0.5f, 1f);
            case 4: return new Color(0.6f, 0.2f, 0.9f);
            case 5: return new Color(1f, 0.7f, 0.15f);
            case 6: return new Color(0.86f, 0.98f, 1f);
            case 7: return new Color(1f, 0.28f, 0.55f);
            default: return Color.white;
        }
    }

    void OnDestroy()
    {
        if (panelRoot != null) HeroFeatsPanel.Hide(panelRoot.transform);
        if (previewHandle != null)
        {
            PreviewRenderer.Instance?.ReleasePreview(previewHandle);
            previewHandle = null;
        }
        if (Instance == this) Instance = null;
    }
}
