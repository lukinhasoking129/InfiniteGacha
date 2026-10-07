using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// Local composition only. Shared roster/theme primitives are not globally changed.
public sealed partial class SynthesisView
{
    static readonly Color Panel = new Color(.026f, .038f, .064f, .96f);
    static readonly Color Muted = new Color(.67f, .75f, .84f);
    static readonly Color Warning = new Color(.99f, .72f, .57f);
    bool comparisonExpanded;
    bool WideReview => SynthesisDisplaySummary.UseColumns(((RectTransform)transform).rect.width, ui.FontSize, GameInput.TouchMode);

    void RestoreReviewScroll(float position)
    {
        if (reviewScroll == null) return;
        Canvas.ForceUpdateCanvases(); reviewScroll.verticalNormalizedPosition = position;
    }

    RectTransform CompactRow(string name, Transform parent)
    {
        var row = ui.Stack(name, parent, true);
        row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        row.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
        ui.RowSize(row); return row;
    }
    static void FlexiblePanel(RectTransform rect, float weight)
    {
        // Override LayoutGroup/Text preferred widths: long copy cannot squeeze the portraits.
        var element = RosterUiElements.Size(rect, -1, 0, weight);
        element.minWidth = element.preferredWidth = 0;
    }
    Button Action(string name, Transform parent, string caption, UnityAction callback, bool primary)
    {
        float width = Mathf.Max(primary ? 230 : 140, Mathf.Min(380, ui.FontSize * (primary ? 12 : 9)));
        var button = ui.Button(name, parent, caption, callback, width); Style(button, primary); return button;
    }
    void Style(Button button, bool primary)
    {
        button.GetComponent<Image>().color = primary ? new Color(.19f, .42f, .52f) : new Color(.055f, .078f, .119f);
        var text = button.GetComponentInChildren<Text>(); text.fontSize = ui.FontSize - (primary ? 0 : 2);
        text.color = primary ? Color.white : new Color(.75f, .84f, .92f);
    }
    float PortraitHeight(bool compact)
    {
        float available = ((RectTransform)transform).rect.height;
        return compact ? 170 : SynthesisDisplaySummary.PortraitHeight(available, ui.FontSize);
    }
    void ClassEmblem(RectTransform parent, HeroInstance hero)
    {
        var badge = RosterUiElements.Rect("ClassMedallion", parent);
        badge.anchorMin = badge.anchorMax = new Vector2(0, 1); badge.pivot = new Vector2(0, 1);
        badge.anchoredPosition = new Vector2(12, -12); badge.sizeDelta = Vector2.one * 44;
        var emblem = badge.gameObject.AddComponent<RosterMedallionGraphic>();
        emblem.color = ui.Rarity(hero.starGrade); emblem.SetCode(HeroClassBadgeUI.Code(hero)); emblem.raycastTarget = false;
    }
    void TransferLink(Transform parent)
    {
        var column = ui.Stack("TransferLink", parent);
        RosterUiElements.Size(column, -1, 58);
        var group = column.GetComponent<VerticalLayoutGroup>(); group.childAlignment = TextAnchor.MiddleCenter;
        var seal = RosterUiElements.Rect("TransferSeal", column); RosterUiElements.Size(seal, 64);
        var symbol = seal.gameObject.AddComponent<SynthesisSealGraphic>(); symbol.color = ui.Accent; symbol.raycastTarget = false;
        ui.Text("TransferDirection", column, "←", ui.FontSize + 12, true).alignment = TextAnchor.MiddleCenter;
    }
    void Divider(Transform parent)
    {
        var line = RosterUiElements.Rect("Separator", parent); RosterUiElements.Size(line, 1);
        ui.Plate(line, new Color(.24f, .37f, .46f, .4f)).raycastTarget = false;
    }
    void StatRow(Transform parent, SynthesisChange change)
    {
        var row = ui.Stack("Delta_" + change.key, parent, true);
        row.GetComponent<HorizontalLayoutGroup>().spacing = 12;
        var label = ui.Text("Attribute", row, T(change.key), ui.FontSize - 1); FlexiblePanel(label.rectTransform, 2);
        var values = ui.Text("BeforeAfter", row, change.before + " → " + change.after, ui.FontSize, true); FlexiblePanel(values.rectTransform, 2);
        values.alignment = TextAnchor.MiddleRight;
        var difference = ui.Text("Difference", row, (change.after >= change.before ? "+" : "") + (change.after - change.before), ui.FontSize, true);
        RosterUiElements.Size(difference.rectTransform, -1, 64); difference.alignment = TextAnchor.MiddleRight;
        difference.color = change.after == change.before ? Muted : SynthesisDisplaySummary.IsAdverse(change) ? Warning : ui.Accent;
    }
    void LossWarning(Transform parent, string name, bool consumed)
    {
        var block = ui.Stack("IrreversibleWarning", parent, false, 14);
        ui.Plate(block, new Color(.14f, .07f, .067f, .96f));
        ui.Text("LossHeading", block, T(consumed ? "permanentlyConsumed" : "permanentLoss"), ui.FontSize - 1, true).color = Warning;
        ui.Text("Loss", block, T(consumed ? "lossResult" : "loss", GameText.Arg("hero", name)), ui.FontSize - 1);
    }
    RectTransform Foldout(Transform parent, string name, string title, bool expanded)
    {
        RectTransform details = null;
        var toggle = ui.Button(name, parent, T(expanded ? "collapseSection" : "expandSection", GameText.Arg("section", title)), () =>
        {
            bool show = !details.gameObject.activeSelf;
            details.gameObject.SetActive(show);
            if (name == "CompareAllAttributes") comparisonExpanded = show;
            var label = details.parent.Find(name).GetComponentInChildren<Text>();
            label.text = T(show ? "collapseSection" : "expandSection", GameText.Arg("section", title));
        });
        Style(toggle, false);
        details = ui.Stack(name + "Content", parent); details.gameObject.SetActive(expanded); return details;
    }
}
