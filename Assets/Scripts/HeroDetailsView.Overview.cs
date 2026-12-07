using System;
using UnityEngine;
using UnityEngine.UI;

// Presentation only. Health/EXP denominators come from the official fields;
// mental metrics are raw values, without fabricated percentages or thresholds.
public sealed partial class HeroDetailsView
{
    void PopulateOverview(Transform parent)
    {
        var h = projection.Hero;
        OverviewDemand(parent);
        var pair = AdaptivePair("OverviewVitalsAndCondition", parent, 340);
        var vitals = Block(pair, "OverviewStatus", T("physical"));
        Progress(vitals, "Health", T("health"), h.currentHealth, h.maxHealth, new Color(.40f, .78f, .72f));
        Progress(vitals, "Experience", T("experience"), h.experience, CampaignRules.ExperienceRequired(h), ui.Accent);
        var condition = Block(pair, "OverviewCondition", T("mental"));
        Line(condition, "MentalStateValue", MentalStateLabel(h.mentalState), true);
        var metrics = ui.Stack("MentalValues", condition, true, 0);
        Metric(metrics, "fatigue", h.fatigue.ToString());
        Metric(metrics, "stress", h.stress.ToString());
        Metric(metrics, "trauma", h.trauma.ToString());
        var stats = Block(parent, "OverviewAttributes", T("section.Attributes"));
        AttributeTiles(stats);
        var gear = Block(parent, "OverviewEquipment", T("section.Equipment"));
        var equipment = AdaptivePair("OverviewEquipmentGrid", gear, 290);
        foreach (var slot in new[] { EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.StoredSecondary, EquipmentSlot.Armor })
            EquipmentSummary(equipment, slot);
        if (!preferences.compactOverview)
        {
            var development = Block(parent, "OverviewDevelopment", T("development"));
            var values = AdaptivePair("DevelopmentValues", development, 250);
            Metric(values, "potential", projection.Potential);
            Metric(values, "growth", projection.Growth);
            Metric(values, "skillsCount", (h.abilities?.Count ?? 0).ToString());
            if (h.awakeningLevel > 0) Metric(values, "awakening", h.awakeningName);
        }
    }
    RectTransform AdaptivePair(string id, Transform parent, float minimumWidth)
    {
        var root = RosterUiElements.Rect(id, parent);
        var layout = root.gameObject.AddComponent<HeroDetailsAdaptiveGrid>();
        layout.MinimumColumnWidth = minimumWidth; layout.Gap = 12;
        RosterUiElements.Size(root).preferredHeight = -1;
        return root;
    }
    void Metric(Transform parent, string id, string value)
    {
        var stack = ui.Stack("Metric" + id, parent, false, 0);
        RosterUiElements.Size(stack, -1, 0, 1);
        Line(stack, "MetricLabel", T(id));
        Line(stack, "MetricValue", value, true);
    }
    void Progress(Transform parent, string id, string caption, int current, int maximum, Color accent)
    {
        var row = ui.Stack(id + "Readout", parent, true, 0);
        var label = Line(row, "ProgressLabel", caption); RosterUiElements.Size(label.transform, -1, 0, 1);
        Line(row, id + "Value", current + " / " + maximum, true);
        var track = RosterUiElements.Rect(id + "Track", parent); RosterUiElements.Size(track, 7);
        ui.Plate(track, new Color(.09f, .13f, .18f)).raycastTarget = false;
        var fill = RosterUiElements.Rect(id + "Fill", track);
        fill.anchorMin = Vector2.zero; fill.anchorMax = new Vector2(ProgressFraction(current, maximum), 1);
        fill.offsetMin = fill.offsetMax = Vector2.zero;
        ui.Plate(fill, accent).raycastTarget = false;
    }
    public static float ProgressFraction(int current, int maximum) => maximum <= 0 ? 0 : Mathf.Clamp01((float)current / maximum);
    // Same official states, shared localized labels; no refresh of mental rules.
    public static string MentalStateLabel(MentalState state) => GameText.Get("synthesis95.state." + state);
    void EquipmentSummary(Transform parent, EquipmentSlot slot)
    {
        var item = EquipmentGachaRules.Find(GameSaveService.Current, TeamPreparationProjection.EquipmentId(projection.Hero, slot));
        var cell = ui.Stack("OverviewEquipment" + slot, parent, false, 12);
        var plate = ui.Plate(cell, new Color(.045f, .065f, .095f));
        RosterUiElements.Size(cell).minHeight = ui.Target;
        var headerRow = ui.Stack("EquipmentSummaryHeader", cell, true, 0);
        var slotText = Line(headerRow, "EquipmentSlotLabel", TeamPreparationView.T("slot." + slot));
        RosterUiElements.Size(slotText.transform, -1, 0, 1);
        if (item != null)
        {
            var rank = Line(headerRow, "EquipmentRank", item.RankLabel, true);
            rank.color = EquipmentAppearanceView.RankColor(item.rank);
        }
        var row = ui.Stack("EquipmentSummaryIdentity", cell, true, 0);
        var icon = RosterUiElements.Rect("OverviewItemIcon", row); RosterUiElements.Size(icon, 76, 76);
        if (item != null)
        {
            var graphic = icon.gameObject.AddComponent<ItemIconGraphic>(); graphic.raycastTarget = false;
            graphic.Configure(new ItemCollectionRow { kind = item.kind == EquipmentKind.Weapon ? ItemCollectionKind.Weapon : ItemCollectionKind.Armor,
                family = (int)EquipmentTaxonomyRules.Family(item.weapon), armorFamily = (int)EquipmentTaxonomyRules.Family(item.armor), source = item }, EquipmentAppearanceView.RankColor(item.rank));
        }
        var name = Line(row, "OverviewItemName", item == null ? T("emptySlot") : item.displayName, true);
        RosterUiElements.Size(name.transform, -1, 0, 1);
        var button = cell.gameObject.AddComponent<Button>(); button.targetGraphic = plate;
        cell.gameObject.AddComponent<GameAudioUiEmitter>();
        button.onClick.AddListener(() => { if (item != null) OpenEquipmentRecord(item); else SelectSection(HeroDetailsSection.Equipment); });
        button.onClick.AddListener(() => GameEventBus.Publish(new UiClick("OverviewEquipment" + slot)));
    }
    float NavigationHeight(float width, float target)
    {
        float captionWidth = Mathf.Max(40, (width - (tabs.Count - 1) * 4) / tabs.Count - 16);
        float height = target;
        foreach (var tab in tabs.Values)
        {
            var text = tab.GetComponentInChildren<Text>();
            float measured = text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, text.GetGenerationSettings(new Vector2(captionWidth, 10000))) / text.pixelsPerUnit;
            height = Mathf.Max(height, measured + 24);
        }
        return height;
    }
    void ApplyTypography()
    {
        foreach (var text in GetComponentsInChildren<Text>(true))
        {
            bool buttonLabel = text.transform.parent.GetComponent<Button>() != null;
            int delta = buttonLabel ? 0 : text.fontStyle == FontStyle.Bold ? 2 : 0;
            if (text.name == "StatValue") delta = 10;
            if (text.name == "MetricValue" || text.name == "MentalStateValue") delta = 5;
            if (text.name == "IdentityName") delta = 9;
            if (text.name == "MetricLabel" || text.name == "EquipmentSlotLabel" || text.name == "ProgressLabel")
            { delta = -1; text.color = new Color(.64f, .73f, .82f); }
            text.fontSize = ui.FontSize + delta;
            if (text.name != "Label")
            {
                var element = text.GetComponent<LayoutElement>();
                if (element != null) element.minHeight = text.fontSize * 1.5f;
            }
        }
        heading.fontSize = ui.FontSize; identityText.color = new Color(.90f, .94f, 1);
        assignmentText.color = new Color(.76f, .84f, .91f);
    }
}
