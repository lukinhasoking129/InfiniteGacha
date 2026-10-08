using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Labels live in screen space, not in the low-resolution 3D render. No resident logic changes.
public sealed partial class NexusWorldView
{
    sealed class ScreenLabel { public RectTransform rect; public Text text; public Image plate; }
    RectTransform screenLabelRoot;
    readonly List<ScreenLabel> screenLabels = new List<ScreenLabel>(12);
    sealed class LabelName { public string text, locale; public int level; }
    readonly Dictionary<string,LabelName> labelNames = new Dictionary<string,LabelName>();
    string hudResidentId;
    public int VisibleHudLabelCount { get; private set; }
    public void SetHudResidentLabel(HeroInstance hero) { hudResidentId = hero?.instanceId; UpdateScreenLabels(); }
    public void ClearHudResidentLabel() { hudResidentId = null; UpdateScreenLabels(); }
    void UpdateScreenLabels()
    {
        if (target == null || worldCamera == null || world == null || currentSave == null) return;
        if (screenLabelRoot == null)
        {
            screenLabelRoot = RosterUiElements.Rect("NexusScreenLabels", target.transform); RosterUiElements.Stretch(screenLabelRoot);
            screenLabelRoot.gameObject.AddComponent<SummonUiScope>();
            screenLabelRoot.gameObject.AddComponent<RectMask2D>();
        }
        int count = 0;
        // Keep the legacy text as an activity data sink, but never draw rotated text over residents.
        foreach (var resident in residents)
        {
            if (resident.hero?.instanceId == hudResidentId && !resident.insideBuilding && resident.root != null)
                AddScreenLabel(ref count, resident.root.transform.position + Vector3.up * 2.5f, resident.hero.displayName, true);
        }
        var selected = SelectedBuilding;
        if (selected != null) AddBuildingLabel(ref count, selected, true);
        if (allHudLabels) foreach (var b in currentSave.nexusBuildings)
            if (b != null && b != selected && count < 12) AddBuildingLabel(ref count, b, false);
        for (int i = count; i < screenLabels.Count; i++) screenLabels[i].rect.gameObject.SetActive(false);
        VisibleHudLabelCount = count;
    }
    void AddBuildingLabel(ref int count, NexusBuildingState b, bool selected)
    {
        if (!labelNames.TryGetValue(b.instanceId, out var name) || name.level != b.level || name.locale != GameText.Locale)
        {
            name = new LabelName { text = GameText.LocalizeLiteral(NexusBaseRules.DisplayName(b)), level = b.level, locale = GameText.Locale };
            labelNames[b.instanceId] = name;
        }
        AddScreenLabel(ref count, world.transform.TransformPoint(new Vector3(b.gridX * 2.05f, 2.8f, b.gridZ * 2.05f)), name.text, selected);
    }
    void AddScreenLabel(ref int count, Vector3 point, string value, bool selected)
    {
        var p = worldCamera.WorldToViewportPoint(point);
        if (p.z <= 0 || p.x < .04f || p.x > .96f || p.y < .12f || p.y > .84f || count >= 12) return;
        int fontSize = Mathf.RoundToInt(18 * PlayerAccessibility.FontPercent / 100f);
        float width = Mathf.Min(300 * PlayerAccessibility.FontPercent / 100f, screenLabelRoot.rect.width * .3f);
        // Suppress optional labels that would overlap, rather than making them tiny.
        var local = new Vector2(p.x * screenLabelRoot.rect.width, p.y * screenLabelRoot.rect.height);
        for (int i = 0; i < count; i++)
        {
            var other = screenLabels[i].rect;
            var otherPoint = Vector2.Scale(other.anchorMin, screenLabelRoot.rect.size);
            if (Mathf.Abs(otherPoint.x - local.x) < (width + other.rect.width) * .5f + 8 && Mathf.Abs(otherPoint.y - local.y) < other.rect.height + 12) return;
        }
        if (count == screenLabels.Count)
        {
            var rect = RosterUiElements.Rect("ScreenLabel_" + count, screenLabelRoot);
            var plate = rect.gameObject.AddComponent<Image>(); plate.raycastTarget = false;
            var textRoot = RosterUiElements.Rect("Caption", rect); RosterUiElements.Stretch(textRoot, 9);
            var text = textRoot.gameObject.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.color = new Color(.91f,.96f,1); text.alignment = TextAnchor.MiddleCenter; text.raycastTarget = false;
            text.supportRichText = false;
            screenLabels.Add(new ScreenLabel { rect = rect, text = text, plate = plate });
        }
        var label = screenLabels[count++];
        label.text.fontSize = fontSize;
        if (label.text.text != value) label.text.text = value;
        float measured = label.text.cachedTextGeneratorForLayout.GetPreferredWidth(value, label.text.GetGenerationSettings(Vector2.one * 10000)) / label.text.pixelsPerUnit;
        width = Mathf.Min(width, measured + 24);
        float height = label.text.cachedTextGeneratorForLayout.GetPreferredHeight(value, label.text.GetGenerationSettings(new Vector2(Mathf.Max(1, width - 18),10000))) / label.text.pixelsPerUnit + 18;
        label.rect.anchorMin = label.rect.anchorMax = new Vector2(p.x,p.y); label.rect.pivot = new Vector2(.5f,0);
        label.rect.sizeDelta = new Vector2(width,height); label.rect.anchoredPosition = Vector2.zero;
        label.plate.color = selected ? new Color(.045f,.14f,.21f,.96f) : new Color(.014f,.028f,.045f,.87f);
        label.rect.gameObject.SetActive(true);
    }
}
