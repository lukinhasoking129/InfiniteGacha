using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Adapts existing runtime-built uGUI while screens migrate to stable keys.</summary>
public sealed class LocalizedCanvas : MonoBehaviour
{
    sealed class TextState
    {
        public string source, shown;
        public int baseSize, minSize, maxSize, appliedSize;
        public Color baseColor, appliedColor;
    }

    sealed class ImageState { public Color source, applied; }

    Canvas canvas;
    int hierarchyCount = -1;
    float nextRefresh;
    readonly List<Text> texts = new List<Text>();
    readonly List<Button> buttons = new List<Button>();
    readonly HashSet<Text> presentTexts = new HashSet<Text>();
    readonly List<Text> staleTexts = new List<Text>();
    readonly HashSet<Image> presentImages = new HashSet<Image>();
    readonly List<Image> staleImages = new List<Image>();
    readonly Dictionary<Text, TextState> states = new Dictionary<Text, TextState>();
    readonly Dictionary<Image, ImageState> imageColors = new Dictionary<Image, ImageState>();

    public static LocalizedCanvas Apply(Canvas target)
    {
        if (target == null) return null;
        LocalizedCanvas instance = target.GetComponent<LocalizedCanvas>();
        if (instance == null) instance = target.gameObject.AddComponent<LocalizedCanvas>();
        instance.canvas = target;
        instance.Refresh(true);
        return instance;
    }

    void OnEnable()
    {
        GameText.Changed += OnPreferenceChanged;
        PlayerAccessibility.Changed += OnPreferenceChanged;
    }

    void OnDisable()
    {
        GameText.Changed -= OnPreferenceChanged;
        PlayerAccessibility.Changed -= OnPreferenceChanged;
    }

    void OnPreferenceChanged() { Refresh(true); }

    void Update()
    {
        if (canvas == null) return;
        // The PT-BR/default presentation needs no polling: gameplay text already
        // arrives in its source language. This avoids canvas walks in combat.
        if (GameText.Locale == GameText.SourceLocale && PlayerAccessibility.FontPercent == 100 &&
            PlayerAccessibility.Palette == 0) return;
        if (canvas.transform.hierarchyCount != hierarchyCount) { Refresh(false); return; }
        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + 1.25f;
        Refresh(false);
    }

    public void Refresh(bool force)
    {
        if (canvas == null) return;
        bool rebuilt = hierarchyCount != canvas.transform.hierarchyCount;
        if (rebuilt)
        {
            hierarchyCount = canvas.transform.hierarchyCount;
            texts.Clear();
            canvas.GetComponentsInChildren(true, texts);
            presentTexts.Clear();
            foreach (Text label in texts) if (label != null) presentTexts.Add(label);
            staleTexts.Clear();
            foreach (Text label in states.Keys) if (label == null || !presentTexts.Contains(label)) staleTexts.Add(label);
            foreach (Text label in staleTexts) states.Remove(label);
            buttons.Clear();
            canvas.GetComponentsInChildren(true, buttons);
            presentImages.Clear();
            foreach (Image image in canvas.GetComponentsInChildren<Image>(true))
                if (image != null)
                {
                    presentImages.Add(image);
                    if (!imageColors.ContainsKey(image))
                        imageColors.Add(image, new ImageState { source = image.color, applied = image.color });
                }
            staleImages.Clear();
            foreach (Image image in imageColors.Keys) if (image == null || !presentImages.Contains(image)) staleImages.Add(image);
            foreach (Image image in staleImages) imageColors.Remove(image);
        }

        float scale = PlayerAccessibility.FontPercent / 100f;
        foreach (Text label in texts)
        {
            if (label == null) continue;
            bool ownsText = label.GetComponentInParent<ItemInventoryView>() != null || label.GetComponentInParent<SummonUiScope>() != null;
            if (!states.TryGetValue(label, out TextState state))
            {
                state = new TextState { source = label.text, shown = null, baseSize = label.fontSize,
                    minSize = label.resizeTextMinSize, maxSize = label.resizeTextMaxSize, baseColor = label.color };
                states.Add(label, state);
            }
            if (label.text != state.shown && label.text != state.source)
                state.source = label.text;
            if (label.fontSize != state.appliedSize && state.appliedSize != 0)
                state.baseSize = label.fontSize;
            if (label.color != state.appliedColor && state.appliedSize != 0)
                state.baseColor = label.color;
            if (force || label.text != state.shown)
            {
                string display = !ownsText && GameText.TryTranslateLiteral(state.source, out string translated) ? translated : state.source;
                if (label.text != display) label.text = display;
                state.shown = display;
            }
            int size = ownsText ? state.baseSize : Mathf.Max(8, Mathf.RoundToInt(state.baseSize * scale));
            if (label.fontSize != size) label.fontSize = size;
            if (!ownsText && label.resizeTextForBestFit)
            {
                label.resizeTextMinSize = Mathf.Max(8, Mathf.RoundToInt(state.minSize * scale));
                label.resizeTextMaxSize = Mathf.Max(label.resizeTextMinSize, Mathf.RoundToInt(state.maxSize * scale));
            }
            state.appliedSize = size;
            Color adapted = PlayerAccessibility.AdaptColor(state.baseColor);
            if (label.color != adapted) label.color = adapted;
            state.appliedColor = adapted;
        }
        foreach (var pair in imageColors)
        {
            if (pair.Key == null) continue;
            if (pair.Key.color != pair.Value.applied) pair.Value.source = pair.Key.color;
            Color adapted = PlayerAccessibility.AdaptColor(pair.Value.source);
            if (pair.Key.color != adapted) pair.Key.color = adapted;
            pair.Value.applied = adapted;
        }
        if (!force && !rebuilt) return;
        foreach (Button button in buttons)
        {
            if (button == null) continue;
            LayoutElement layout = button.GetComponent<LayoutElement>();
            if (layout == null) layout = button.gameObject.AddComponent<LayoutElement>();
            float minimum = 48f * PlayerAccessibility.TouchButtonPercent / 100f;
            layout.minWidth = minimum;
            layout.minHeight = minimum;
        }
    }
}
