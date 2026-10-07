using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Non-destructive runtime skin for UI created from code. Dynamic roster rows
/// and modal buttons receive the same solid anime frame, readable text shadow
/// and pointer feedback without duplicating every screen builder.
/// </summary>
public sealed class AnimeUiPolish : MonoBehaviour
{
    readonly HashSet<int> polishedButtons = new HashSet<int>();
    readonly HashSet<int> polishedPanels = new HashSet<int>();
    readonly HashSet<int> polishedTexts = new HashSet<int>();
    Canvas canvas;
    Texture2D nexusBackdrop;
    AnimeUiTheme theme;
    bool dirty, refreshing;

    static readonly Color Ink = new Color(0.012f, 0.020f, 0.045f, 0.96f);
    static readonly Color Cyan = new Color(0.22f, 0.86f, 1f, 0.98f);
    static readonly Color Violet = new Color(0.62f, 0.40f, 1f, 0.98f);
    static readonly Color Gold = new Color(0.92f, 0.72f, 0.32f, 0.98f);

    public static AnimeUiPolish Apply(Canvas target)
    {
        if (target == null) return null;
        AnimeUiPolish polish = target.GetComponent<AnimeUiPolish>();
        if (polish == null) polish = target.gameObject.AddComponent<AnimeUiPolish>();
        polish.canvas = target;
        CanvasScaler scaler = target.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }
        polish.EnsureAssets();
        polish.Refresh();
        return polish;
    }

    void OnEnable()
    {
        Canvas.willRenderCanvases += ApplyPendingChanges;
    }

    void OnDisable()
    {
        Canvas.willRenderCanvases -= ApplyPendingChanges;
    }

    public void NotifyHierarchyChanged()
    {
        if (!refreshing) dirty = true;
    }

    void ApplyPendingChanges()
    {
        if (!dirty || refreshing) return;
        dirty = false;
        Refresh();
    }

    void EnsureAssets()
    {
        if (nexusBackdrop == null) nexusBackdrop = Resources.Load<Texture2D>("UI/NexusManhwaBackdrop-v1");
        if (theme == null) theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
    }

    void Refresh()
    {
        if (canvas == null) return;
        refreshing = true;
        EnsureAssets();
        EnsureGlobalBackdrop();
        EnsureScreenBackdrops();
        foreach (Button button in canvas.GetComponentsInChildren<Button>(true)) Polish(button);
        foreach (Image image in canvas.GetComponentsInChildren<Image>(true))
        {
            if (image.GetComponent<Button>() != null) continue;
            string name = image.gameObject.name;
            if (name.EndsWith("Panel") || name.Contains("Context") || name.Contains("Catalog") ||
                name.Contains("Chamber") || name.Contains("Card") || name.Contains("Roster") ||
                name.Contains("StatusPanel") || name.Contains("ControlsPanel") || name.Contains("QuickBar") ||
                name.Contains("Stone") || name.Contains("Notice") || name.Contains("Confirmation") ||
                name.Contains("Inventory") || name.Contains("Formation") || name.Contains("Facilities") ||
                name.Contains("MissionPanel") || name.Contains("PreparationPanel") || name.Contains("CombatShop")) PolishPanel(image);
        }
        foreach (Text text in canvas.GetComponentsInChildren<Text>(true)) Polish(text);
        foreach (RectTransform rect in canvas.GetComponentsInChildren<RectTransform>(true))
        {
            if (rect.GetComponentInParent<HeroRosterView>(true) != null || rect.GetComponentInParent<ItemInventoryView>(true) != null || rect.GetComponentInParent<SummonUiScope>(true)!=null) continue;
            AnimeUiHierarchyObserver observer = rect.GetComponent<AnimeUiHierarchyObserver>();
            if (observer == null) observer = rect.gameObject.AddComponent<AnimeUiHierarchyObserver>();
            observer.owner = this;
        }
        refreshing = false;
    }

    void Polish(Button button)
    {
        if (button != null && (button.GetComponentInParent<HeroRosterView>(true) != null || button.GetComponentInParent<ItemInventoryView>(true) != null || button.GetComponentInParent<SummonUiScope>(true)!=null)) return;
        if(button!=null && (button.GetComponentInParent<MissionReturnSummaryView>(true)!=null || button.GetComponentInParent<MemorialHallView>(true)!=null || button.GetComponentInParent<ProgressionManagementView>(true)!=null || button.GetComponentInParent<DungeonManagementView>(true)!=null))return;
        if (button == null || !polishedButtons.Add(button.GetInstanceID())) return;
        if (button.GetComponent<GameAudioUiEmitter>() == null) button.gameObject.AddComponent<GameAudioUiEmitter>();
        Image image = button.targetGraphic as Image ?? button.GetComponent<Image>();
        if (image != null)
        {
            // A flat fill remains visible on URP overlay canvases. The four
            // child edges supply the frame without relying on sliced UI meshes.
            image.sprite = null;
            image.type = Image.Type.Simple;
            image.pixelsPerUnitMultiplier = 1f;
            Color original = image.color;
            image.color = Color.Lerp(new Color(original.r, original.g, original.b, 0.94f), theme != null ? theme.ink : Ink, 0.70f);
        }
        Color accent = AccentFor(button.transform);
        Outline outline = button.GetComponent<Outline>();
        if (outline == null) outline = button.gameObject.AddComponent<Outline>();
        Color subtleAccent = new Color(accent.r, accent.g, accent.b, 0.52f);
        outline.effectColor = subtleAccent;
        outline.effectDistance = new Vector2(1f, -1f);
        outline.useGraphicAlpha = false;
        // Unity's Outline effect is generated from the target graphic mesh and
        // disappeared on a few runtime-created/sliced buttons. Four real child
        // images make the frame deterministic on every canvas and renderer.
        AddVisibleFrame(button.transform, new Color(accent.r, accent.g, accent.b, 0.62f));
        AddButtonAccent(button.transform, accent);
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.76f, 1f, 1f, 1f);
        colors.pressedColor = new Color(0.72f, 0.70f, 1f, 1f);
        colors.selectedColor = new Color(0.82f, 0.94f, 1f, 1f);
        colors.disabledColor = new Color(0.42f, 0.46f, 0.54f, 0.68f);
        colors.fadeDuration = 0.10f;
        button.colors = colors;
        if (button.GetComponent<AnimeButtonMotion>() == null)
            button.gameObject.AddComponent<AnimeButtonMotion>();
    }

    public static void AddVisibleFrame(Transform owner, Color color)
    {
        if (owner == null || owner.Find("__VisibleFrame") != null) return;
        GameObject frame = new GameObject("__VisibleFrame", typeof(RectTransform));
        frame.layer = owner.gameObject.layer;
        frame.transform.SetParent(owner, false);
        RectTransform root = frame.GetComponent<RectTransform>();
        root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one;
        root.offsetMin = new Vector2(-1f, -1f); root.offsetMax = new Vector2(1f, 1f);
        Edge(root, "Top", new Vector2(0, 1), Vector2.one, new Vector2(0, -2), Vector2.zero, color);
        Edge(root, "Bottom", Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 2), color);
        Edge(root, "Left", Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(2, 0), color);
        Edge(root, "Right", new Vector2(1, 0), Vector2.one, new Vector2(-2, 0), Vector2.zero, color);
        root.SetAsFirstSibling();
    }

    static void Edge(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax, Color color)
    {
        GameObject edge = new GameObject(name, typeof(RectTransform), typeof(Image));
        edge.layer = parent.gameObject.layer;
        edge.transform.SetParent(parent, false);
        RectTransform rect = edge.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin; rect.offsetMax = offsetMax;
        Image image = edge.GetComponent<Image>();
        image.color = color; image.raycastTarget = false;
    }

    void PolishPanel(Image image)
    {
        if (image != null && (image.GetComponentInParent<HeroRosterView>(true) != null || image.GetComponentInParent<ItemInventoryView>(true) != null || image.GetComponentInParent<SummonUiScope>(true)!=null)) return;
        if(image!=null && (image.GetComponentInParent<MissionReturnSummaryView>(true)!=null || image.GetComponentInParent<MemorialHallView>(true)!=null || image.GetComponentInParent<ProgressionManagementView>(true)!=null || image.GetComponentInParent<DungeonManagementView>(true)!=null))return;
        if (image == null || !polishedPanels.Add(image.GetInstanceID())) return;
        image.sprite = null;
        image.type = Image.Type.Simple;
        Color source = image.color;
        RectTransform rect = image.rectTransform;
        bool majorPanel = rect != null && rect.anchorMax.x - rect.anchorMin.x > 0.62f && rect.anchorMax.y - rect.anchorMin.y > 0.45f;
        bool tacticalOpaque = image.gameObject.name == "TacticalIntelPanel" || image.gameObject.name == "CommandDockPanel" ||
            image.gameObject.name == "MissionHeaderPanel";
        bool audioOpaque = image.gameObject.name == "AudioPanel" || image.gameObject.name == "ImpactPanel";
        float alpha = tacticalOpaque ? 0.985f : majorPanel ? 0.88f : Mathf.Clamp(source.a, 0.78f, 0.95f);
        Color ink = theme != null ? theme.ink : Ink;
        image.color = audioOpaque ? new Color(0.012f, 0.025f, 0.052f, 1f) : tacticalOpaque ? new Color(0.006f, 0.014f, 0.034f, 0.92f) : new Color(
            Mathf.Lerp(source.r, ink.r, 0.58f),
            Mathf.Lerp(source.g, ink.g, 0.58f),
            Mathf.Lerp(source.b, ink.b, 0.58f), alpha);
        AddPanelChrome(image.transform, AccentFor(image.transform));
    }

    void Polish(Text text)
    {
        if (text != null && (text.GetComponentInParent<HeroRosterView>(true) != null || text.GetComponentInParent<ItemInventoryView>(true) != null || text.GetComponentInParent<SummonUiScope>(true)!=null)) return;
        if(text!=null && (text.GetComponentInParent<MissionReturnSummaryView>(true)!=null || text.GetComponentInParent<MemorialHallView>(true)!=null || text.GetComponentInParent<ProgressionManagementView>(true)!=null || text.GetComponentInParent<DungeonManagementView>(true)!=null))return;
        if (text == null || !polishedTexts.Add(text.GetInstanceID())) return;
        string objectName = text.gameObject.name;
        bool heading = text.fontSize >= 17 || text.fontStyle == FontStyle.Bold || objectName == "Title" || objectName == "Heading";
        if (heading)
        {
            Shadow shadow = text.GetComponent<Shadow>();
            if (shadow == null) shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.005f, 0.010f, 0.025f, 0.88f);
            shadow.effectDistance = new Vector2(1.2f, -1.2f);
            shadow.useGraphicAlpha = true;
            if (text.color.grayscale > 0.62f)
                text.color = Color.Lerp(text.color, new Color(0.72f, 0.92f, 1f, text.color.a), 0.38f);
        }
    }

    void EnsureGlobalBackdrop()
    {
        if (canvas == null || nexusBackdrop == null || canvas.transform.Find("__ManhwaGlobalBackdrop") != null) return;
        GameObject holder = new GameObject("__ManhwaGlobalBackdrop", typeof(RectTransform), typeof(RawImage));
        holder.layer = canvas.gameObject.layer;
        holder.transform.SetParent(canvas.transform, false);
        RectTransform rect = holder.GetComponent<RectTransform>();
        Stretch(rect);
        RawImage image = holder.GetComponent<RawImage>();
        image.texture = nexusBackdrop;
        image.color = new Color(0.62f, 0.68f, 0.86f, 0.58f);
        image.raycastTarget = false;
        AspectRatioFitter aspect = holder.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        aspect.aspectRatio = (float)nexusBackdrop.width / Mathf.Max(1, nexusBackdrop.height);
        holder.transform.SetAsFirstSibling();
    }

    void EnsureScreenBackdrops()
    {
        if (nexusBackdrop == null || canvas == null) return;
        foreach (RectTransform rect in canvas.GetComponentsInChildren<RectTransform>(true))
        {
            string name = rect.gameObject.name;
            if (name != "StartupScreen" && name != "SettingsPanel") continue;
            if (rect.Find("__ManhwaScreenArt") != null) continue;
            GameObject art = new GameObject("__ManhwaScreenArt", typeof(RectTransform), typeof(RawImage));
            art.layer = rect.gameObject.layer;
            art.transform.SetParent(rect, false);
            RectTransform artRect = art.GetComponent<RectTransform>();
            Stretch(artRect);
            RawImage image = art.GetComponent<RawImage>();
            image.texture = nexusBackdrop;
            image.raycastTarget = false;
            image.color = name == "StartupScreen" ? Color.white : new Color(0.40f, 0.44f, 0.68f, 0.40f);
            AspectRatioFitter aspect = art.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = (float)nexusBackdrop.width / Mathf.Max(1, nexusBackdrop.height);
            art.transform.SetAsFirstSibling();
            Image rootImage = rect.GetComponent<Image>();
            if (rootImage != null) rootImage.color = name == "StartupScreen" ? new Color(0.005f, 0.009f, 0.025f, 0.34f) : new Color(0.01f, 0.018f, 0.045f, 0.90f);
        }
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    Color AccentFor(Transform owner)
    {
        string path = owner == null ? string.Empty : owner.name;
        for (Transform cursor = owner == null ? null : owner.parent; cursor != null; cursor = cursor.parent)
            path += "/" + cursor.name;
        path = path.ToLowerInvariant();
        if (path.Contains("synthesis") || path.Contains("chamber") || path.Contains("magic")) return theme != null ? theme.synthesisAccent : Violet;
        if (path.Contains("shop") || path.Contains("book")) return theme != null ? theme.shopAccent : Gold;
        if (path.Contains("training") || path.Contains("forge") || path.Contains("craft")) return theme != null ? theme.trainingAccent : new Color(1f, 0.48f, 0.18f, 0.98f);
        if (path.Contains("demol") || path.Contains("death") || path.Contains("retreat")) return theme != null ? theme.dangerAccent : new Color(1f, 0.28f, 0.38f, 0.98f);
        return theme != null ? theme.nexusAccent : Cyan;
    }

    static void AddButtonAccent(Transform owner, Color color)
    {
        if (owner == null || owner.Find("__ActionAccent") != null) return;
        GameObject accent = new GameObject("__ActionAccent", typeof(RectTransform), typeof(Image));
        accent.layer = owner.gameObject.layer;
        accent.transform.SetParent(owner, false);
        RectTransform rect = accent.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 0.12f); rect.anchorMax = new Vector2(0, 0.88f);
        rect.offsetMin = new Vector2(3f, 0); rect.offsetMax = new Vector2(6f, 0);
        Image image = accent.GetComponent<Image>(); image.color = color; image.raycastTarget = false;
        accent.transform.SetAsFirstSibling();
    }

    static void AddPanelChrome(Transform owner, Color color)
    {
        if (owner == null || owner.Find("__ManhwaChrome") != null) return;
        GameObject chrome = new GameObject("__ManhwaChrome", typeof(RectTransform));
        chrome.layer = owner.gameObject.layer; chrome.transform.SetParent(owner, false);
        RectTransform root = chrome.GetComponent<RectTransform>(); Stretch(root);
        Edge(root, "TopGlow", new Vector2(0, 1), Vector2.one, new Vector2(10, -3), new Vector2(-10, 0), color);
        Edge(root, "LeftGlow", Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(2, 0), new Color(color.r, color.g, color.b, 0.58f));
        GameObject diamond = new GameObject("CornerSigil", typeof(RectTransform), typeof(Image));
        diamond.layer = owner.gameObject.layer; diamond.transform.SetParent(root, false);
        RectTransform mark = diamond.GetComponent<RectTransform>();
        mark.anchorMin = mark.anchorMax = new Vector2(0, 1); mark.sizeDelta = new Vector2(9, 9); mark.anchoredPosition = new Vector2(10, -5);
        mark.localRotation = Quaternion.Euler(0, 0, 45f);
        Image diamondImage = diamond.GetComponent<Image>(); diamondImage.color = color; diamondImage.raycastTarget = false;
        chrome.transform.SetAsFirstSibling();
    }

}

public sealed class AnimeButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    Vector3 restingScale;
    bool hovering;

    void Awake() { restingScale = transform.localScale; }
    void OnEnable() { if (restingScale == Vector3.zero) restingScale = transform.localScale; transform.localScale = restingScale; }
    public void OnPointerEnter(PointerEventData eventData) { if (GameInput.TouchMode) return; hovering = true; transform.localScale = PlayerAccessibility.ReduceMotion ? restingScale : restingScale * 1.025f; }
    public void OnPointerExit(PointerEventData eventData) { hovering = false; transform.localScale = restingScale; }
    public void OnPointerDown(PointerEventData eventData) { transform.localScale = PlayerAccessibility.ReduceMotion ? restingScale : restingScale * 0.985f; }
    public void OnPointerUp(PointerEventData eventData) { transform.localScale = PlayerAccessibility.ReduceMotion ? restingScale : restingScale * (hovering ? 1.025f : 1f); }
}
