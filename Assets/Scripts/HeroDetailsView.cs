using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// Shared presentation owned by HeroPreviewPanel. No campaign normalization,
/// timer, automatic preview, or router. Sections are created lazily and retained.
public sealed partial class HeroDetailsView : MonoBehaviour
{
    RosterUiElements ui;
    HeroPreviewPanel owner;
    RectTransform safe, header, identity, navigation, body, footer, visual, portraitFrame;
    ScrollRect identityScroll;
    Text heading, identityText, notice, portraitHint, identityName, assignmentText;
    Button close, preferencesButton, modelButton, sectionMenu, favoriteButton, actionsButton;
    readonly Dictionary<HeroDetailsSection, ScrollRect> pages = new Dictionary<HeroDetailsSection, ScrollRect>();
    readonly Dictionary<HeroDetailsSection, Button> tabs = new Dictionary<HeroDetailsSection, Button>();
    HeroDetailsPreferences preferences;
    HeroDetailsProjection projection;
    HeroInstance source;
    PreviewRenderer.PreviewHandle model;
    RawImage portrait;
    GameObject dialog;
    Vector2 priorSize;
    int priorFont;
    bool priorTouch;
    float priorScale;
    Quaternion modelRotation;
    public HeroDetailsSection Section { get; private set; }
    public HeroDetailsProjection Projection => projection;
    public bool ModelVisible => model != null;
    public ScrollRect CurrentScroll => pages.TryGetValue(Section, out var page) ? page : null;
    public static string T(string id, params TextArgument[] args) => GameText.Get("details101." + id, args);
    public void Initialize(HeroPreviewPanel panel, Font font)
    {
        owner = panel; ui = new RosterUiElements(font, GetComponentInParent<Canvas>().rootCanvas);
        gameObject.AddComponent<SummonUiScope>();
        safe = RosterUiElements.Rect("HeroDetailsSafeArea", transform); RosterUiElements.Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        header = ui.Stack("DetailsHeader", safe, true, 4);
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        heading = ui.Text("HeroName", header, "", ui.FontSize + 9, true); RosterUiElements.Size(heading.transform, -1, 0, 1);
        sectionMenu = ui.Button("DetailsTouchSections", header, T("section.Overview"), OpenSectionMenu, 280);
        preferencesButton = ui.Button("DetailsPresentation", header, T("view"), OpenPreferences, 170);
        close = ui.Button("CloseHeroDetails", header, T("close"), owner.Hide, 155);
        owner.closeButton = close;
        identityScroll = ui.Scroll("HeroIdentityScroll", safe, out identity);
        identity.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(16, 16, 16, 16);
        ui.Plate(identity, new Color(.035f, .047f, .075f));
        identityName = ui.Text("IdentityName", identity, "", ui.FontSize + 9, true);
        visual = RosterUiElements.Rect("HeroVisual", identity); RosterUiElements.Size(visual, 250);
        portraitFrame = RosterUiElements.Rect("PersistentPortraitFrame", visual); RosterUiElements.Stretch(portraitFrame);
        ui.Plate(portraitFrame, new Color(.08f, .105f, .15f));
        var frame = portraitFrame.gameObject.AddComponent<Outline>(); frame.effectDistance = new Vector2(2, -2);
        portrait = RosterUiElements.Rect("PersistentPortrait", portraitFrame).gameObject.AddComponent<RawImage>(); RosterUiElements.Stretch(portrait.rectTransform, 4); portrait.raycastTarget = false;
        var aspect = portrait.gameObject.AddComponent<AspectRatioFitter>(); aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent; aspect.aspectRatio = 1;
        portraitHint = ui.Text("PortraitState", identity, "", ui.FontSize - 2);
        modelButton = ui.Button("DetailsView3D", identity, T("view3D"), ToggleModel);
        var rotation = ui.Stack("ModelControls", identity, true); ui.RowSize(rotation);
        ui.Button("DetailsRotate", rotation, T("rotate"), () => RotateModel(45));
        ui.Button("DetailsResetModel", rotation, T("resetModel"), ResetModel);
        rotation.gameObject.SetActive(false);
        identityText = ui.Text("HeroIdentityText", identity, "");
        assignmentText = ui.Text("HeroAssignment", identity, "");
        favoriteButton = ui.Button("IdentityFavorite", identity, T("favorite"), ToggleIdentityFavorite);
        actionsButton = ui.Button("DetailsActions", identity, T("manageCharacter"), OpenActions);
        navigation = ui.Stack("DetailsSectionNavigation", safe, true, 0);
        navigation.GetComponent<HorizontalLayoutGroup>().spacing = 4;
        foreach (HeroDetailsSection section in Enum.GetValues(typeof(HeroDetailsSection)))
        {
            var value = section; var tab = ui.Button("Section" + section, navigation, T("section." + section), () => SelectSection(value));
            var marker = RosterUiElements.Rect("ActiveSectionMarker", tab.transform);
            marker.anchorMin = Vector2.zero; marker.anchorMax = new Vector2(1, 0); marker.pivot = Vector2.zero;
            marker.offsetMin = Vector2.zero; marker.offsetMax = new Vector2(0, 3);
            ui.Plate(marker, ui.Accent).raycastTarget = false; tabs.Add(section, tab);
        }
        body = RosterUiElements.Rect("DetailsBody", safe);
        footer = ui.Stack("DetailsFooter", safe, true, 5);
        footer.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        notice = ui.Text("DetailsContext", footer, "", ui.FontSize - 2); RosterUiElements.Size(notice.transform, -1, 0, 1);
        GameText.Changed += LocaleChanged; PlayerAccessibility.Changed += LocaleChanged;
    }
    public void Show(HeroInstance hero, bool readOnly)
    {
        bool same = source != null && source.instanceId == hero.instanceId && projection != null && projection.ReadOnly == readOnly;
        source = hero; preferences = HeroDetailsPreferences.Read();
        ui = new RosterUiElements(ui.Font, GetComponentInParent<Canvas>().rootCanvas);
        foreach (var label in GetComponentsInChildren<Text>(true)) label.fontSize = ui.FontSize;
        heading.fontSize = ui.FontSize + 9;
        LocalizeControls();
        projection = new HeroDetailsProjection(GameSaveService.Current, source, readOnly);
        ReleaseModel(); CloseDialog();
        RefreshSections(same); BindIdentity();
        if (!same) Section = HeroDetailsSection.Overview;
        Layout(); SelectSection(Section);
    }
    void BindIdentity()
    {
        var h = projection.Hero;
        heading.text = T("sheetTitle");
        identityName.text = h.displayName;
        identityText.text = h.Stars + "  ·  " + T("level", GameText.Arg("value", h.level)) + "\n" +
            GameText.Get("roster68.race." + h.race) + "\n" + T("classLabel") + ": " + projection.ClassLabel;
        assignmentText.text = projection.TeamLabel + "\n" + T("duty", GameText.Arg("value", GameText.Get("roster68.duty." + h.squadDuty))) +
            (projection.Leader ? "\n" + T("leader") : "");
        favoriteButton.GetComponentInChildren<Text>().text = T(h.isFavorite ? "favoriteState" : "favoriteAction");
        favoriteButton.interactable = !projection.ReadOnly && GameSaveService.Current.activeMission == null;
        portrait.texture = HeroCardPortraitService.LoadCurrent(source);
        portrait.color = portrait.texture == null ? new Color(.13f, .18f, .25f) : Color.white;
        portraitFrame.GetComponent<Image>().color = new Color(.028f, .040f, .065f);
        portraitFrame.GetComponent<Outline>().effectColor = ui.Rarity(h.starGrade);
        portraitHint.text = portrait.texture == null ? T("portraitMissing") : "";
        portraitHint.gameObject.SetActive(portrait.texture == null);
        notice.text = projection.ReadOnly ? T("readOnly") : "";
        if (h.deploymentRefusalActive) notice.text += (notice.text.Length > 0 ? "  ·  " : "") + T("pendingDemand");
        else if (!h.isAlive) notice.text += (notice.text.Length > 0 ? "  ·  " : "") + T("memorial");
        modelButton.GetComponentInChildren<Text>().text = T("view3D");
    }
    void ToggleIdentityFavorite()
    {
        if (projection == null || projection.ReadOnly || GameSaveService.Current.activeMission != null) return;
        FindObjectOfType<GachaUI>()?.NavigationUI?.ToggleFavoriteFromDetails(source.instanceId);
        RefreshData();
    }
    public void RefreshData(bool equipmentOnly = false)
    {
        if (source == null) return;
        bool wasModel = ModelVisible; var rotation = model == null ? Quaternion.identity : model.instance.transform.localRotation;
        projection = new HeroDetailsProjection(GameSaveService.Current, source, projection.ReadOnly);
        RefreshSections(true, equipmentOnly); BindIdentity(); SelectSection(Section);
        if (wasModel) { ReleaseModel(); ToggleModel(); if (model != null) model.instance.transform.localRotation = rotation; }
    }
    void RefreshSections(bool preserve, bool equipmentOnly = false)
    {
        foreach (var entry in pages)
        {
            if (equipmentOnly && entry.Key != HeroDetailsSection.Overview && entry.Key != HeroDetailsSection.Attributes && entry.Key != HeroDetailsSection.Equipment) continue;
            float offset = entry.Value.content.anchoredPosition.y;
            Clear(entry.Value.content); Populate(entry.Key, entry.Value.content);
            Reflow(entry.Value.content); entry.Value.content.anchoredPosition = new Vector2(0, preserve ? offset : 0);
        }
    }
    public void SelectSection(HeroDetailsSection section)
    {
        Section = section;
        if (!pages.ContainsKey(section))
        {
            var scroll = ui.Scroll("DetailsPage" + section, body, out var content);
            RosterUiElements.Stretch((RectTransform)scroll.transform); pages.Add(section, scroll); Populate(section, content); Reflow(content);
        }
        foreach (var page in pages) page.Value.gameObject.SetActive(page.Key == section);
        foreach (var tab in tabs)
        { tab.Value.GetComponent<Image>().color = tab.Key == section ? new Color(.10f, .23f, .30f) : new Color(.025f, .038f, .062f);
          tab.Value.GetComponentInChildren<Text>().text = T("section." + tab.Key);
          tab.Value.transform.Find("ActiveSectionMarker").gameObject.SetActive(tab.Key == section); }
        // Long lists retain portrait identity but do not keep a large visual.
        Layout();
    }
    public void Layout()
    {
        if (safe == null) return;
        var canvas = GetComponentInParent<Canvas>().rootCanvas;
        ui = new RosterUiElements(ui.Font, canvas);
        Vector2 size = safe.rect.size;
        float target = Mathf.Max(ui.Target, ui.FontSize * 2 + 16);
        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            var element = button.GetComponent<LayoutElement>();
            if (element != null) { element.minHeight = target; element.preferredHeight = button.name.StartsWith("OverviewEquipment") ? -1 : target; element.flexibleHeight = 0; }
        }
        foreach (var row in GetComponentsInChildren<HorizontalLayoutGroup>(true))
            if (row.name == "SkillTools" || row.name == "SkillPaging" || row.name == "ModelControls" || row.name == "DialogHeader") RosterUiElements.Size(row.transform, target);
        ApplyTypography();
        float top = target + 18, bottom = string.IsNullOrEmpty(notice.text) ? 0 : target + 8, pad = 20;
        footer.gameObject.SetActive(bottom > 0);
        RosterUiElements.Size(preferencesButton.transform, target, Mathf.Max(170, ui.FontSize * 8.5f));
        float identityWidth = Mathf.Clamp(size.x * (Section == HeroDetailsSection.Overview ? .245f : .20f), Mathf.Max(250, ui.FontSize * 9), Section == HeroDetailsSection.Overview ? 380 : 330);
        float bodyX = pad + identityWidth + 18, bodyWidth = size.x - bodyX - pad;
        bool touchLayout = GameInput.TouchMode || bodyWidth < 720;
        sectionMenu.gameObject.SetActive(touchLayout); navigation.gameObject.SetActive(!touchLayout);
        sectionMenu.GetComponentInChildren<Text>().text = T("section." + Section) + " ▾";
        RosterUiElements.Size(sectionMenu.transform, target, Mathf.Max(280, ui.FontSize * 10));
        Place(header, 20, 10, size.x - 40, top, true, size);
        Place(footer, 20, 10, size.x - 40, bottom, false, size);
        float availableHeight = size.y - top - bottom - 34;
        Place((RectTransform)identityScroll.transform, pad, bottom + 12, identityWidth, availableHeight, false, size);
        float navigationHeight = NavigationHeight(bodyWidth, target);
        Place(navigation, bodyX, top + 22, bodyWidth, navigationHeight, true, size);
        float reservedNavigation = touchLayout ? 0 : navigationHeight + 12;
        Place(body, bodyX, bottom + 12, bodyWidth, availableHeight - reservedNavigation, false, size);
        float portraitHeight = Section == HeroDetailsSection.Overview ? Mathf.Min(220 + preferences.portraitSize * 45, availableHeight * .37f) : 110;
        RosterUiElements.Size(visual, portraitHeight);
        var e = RosterUiElements.Size(identityText.transform); e.minHeight = ui.FontSize * 1.4f; e.preferredHeight = -1;
        foreach (var tab in tabs.Values)
        {
            var element = RosterUiElements.Size(tab.transform, navigationHeight);
            element.flexibleHeight = 0;
            var sizer = tab.GetComponent<RosterButtonLabelSizer>(); sizer.ProtectMinimumHeight = true;
        }
        Reflow(identity); Reflow(navigation); foreach (var page in pages.Values) { Reflow(page.content); Reflow(page.content); }
        priorSize = size; priorFont = PlayerAccessibility.FontPercent; priorTouch = GameInput.TouchMode; priorScale = canvas.scaleFactor;
    }
    static void Place(RectTransform r, float x, float y, float w, float h, bool top, Vector2 size)
    { r.anchorMin = r.anchorMax = top ? new Vector2(0, 1) : Vector2.zero; r.pivot = top ? new Vector2(0, 1) : Vector2.zero; r.anchoredPosition = new Vector2(x, top ? -y : y); r.sizeDelta = new Vector2(Mathf.Max(1, w), Mathf.Max(1, h)); }
    void LateUpdate()
    { if (projection != null && (safe.rect.size != priorSize || priorFont != PlayerAccessibility.FontPercent || priorTouch != GameInput.TouchMode || Mathf.Abs(priorScale - GetComponentInParent<Canvas>().rootCanvas.scaleFactor) > .001f)) Layout(); }
    void LocaleChanged()
    {
        if (source == null || !gameObject.activeInHierarchy) return;
        ui = new RosterUiElements(ui.Font, GetComponentInParent<Canvas>().rootCanvas);
        foreach (var text in GetComponentsInChildren<Text>(true)) text.fontSize = ui.FontSize;
        LocalizeControls(); CloseDialog();
        RefreshData(); Layout();
    }
    void LocalizeControls()
    {
        close.GetComponentInChildren<Text>().text = T("close"); preferencesButton.GetComponentInChildren<Text>().text = T("view");
        identity.Find("ModelControls/DetailsRotate").GetComponentInChildren<Text>().text = T("rotate");
        identity.Find("ModelControls/DetailsResetModel").GetComponentInChildren<Text>().text = T("resetModel");
        actionsButton.GetComponentInChildren<Text>().text = T("manageCharacter");
    }
    public bool Back()
    { if (dialog != null) { CloseDialog(); return true; } if (ModelVisible) { ToggleModel(); return true; } return false; }
    public void ReleaseModel()
    {
        if (model != null) { PreviewRenderer.Instance?.ReleasePreview(model); model = null; }
        if (portrait == null) return;
        portrait.texture = source == null ? null : HeroCardPortraitService.LoadCurrent(source);
        identity.Find("ModelControls").gameObject.SetActive(false);
    }
    public void ToggleModel()
    {
        if (ModelVisible) { ReleaseModel(); modelButton.GetComponentInChildren<Text>().text = T("view3D"); portraitHint.gameObject.SetActive(portrait.texture == null); portraitHint.text = T("portraitMissing"); return; }
        if (PreviewRenderer.Instance == null || projection == null) return;
        // Factory helpers also receive a detached hero; preview is not a mutation.
        var copy = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(projection.Hero)); copy.definition = source.definition;
        model = PreviewRenderer.Instance.CreateHeroPreview(copy, portrait, owner.previewSize, owner.modelPreviewScale, new Color(.025f, .034f, .058f));
        if (model == null) return;
        var rotator = model.instance.GetComponent<PreviewRotator>(); if (rotator != null) rotator.enabled = false;
        modelRotation = model.instance.transform.localRotation;
        identity.Find("ModelControls").gameObject.SetActive(true); modelButton.GetComponentInChildren<Text>().text = T("portrait"); portraitHint.text = T("currentModel"); portraitHint.gameObject.SetActive(true);
    }
    public void RotateModel(float degrees) { if (model != null) model.instance.transform.Rotate(Vector3.up, degrees, Space.World); }
    public void ResetModel() { if (model != null) model.instance.transform.localRotation = modelRotation; }
    void OnDisable() { ReleaseModel(); CloseDialog(); equipmentRecord?.Hide(); }
    void OnDestroy() { GameText.Changed -= LocaleChanged; PlayerAccessibility.Changed -= LocaleChanged; ReleaseModel(); }
    static void Clear(Transform parent) { foreach (Transform child in parent) { child.gameObject.SetActive(false); Destroy(child.gameObject); } }
    void Reflow(RectTransform content)
    {
        // Layout only on state/size changes, never a periodic hierarchy polish.
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
    }
}
