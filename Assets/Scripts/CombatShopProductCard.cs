using System;
using UnityEngine;
using UnityEngine.UI;

/// Created once per real product; selection/balance updates do not rebuild it.
public sealed class CombatShopProductCard : MonoBehaviour
{
    Image plate;
    Text nameText, category, price, state;
    CombatShopGlyph glyph;
    Image accentRail;
    string id;
    bool compact;
    float iconSize;
    public void Initialize(RosterUiElements ui, bool compact, Action<string> select, int size = 1)
    {
        this.compact = compact;
        iconSize = (compact ? 56 : 96) + Mathf.Clamp(size, 0, 2) * 16;
        plate = ui.Plate((RectTransform)transform, new Color(.04f, .062f, .10f));
        var button = gameObject.AddComponent<Button>(); button.targetGraphic = plate;
        var colors = button.colors; colors.highlightedColor = new Color(.75f, .88f, 1); colors.pressedColor = new Color(.5f, .75f, .9f); button.colors = colors;
        button.onClick.AddListener(() => { select(id); GameEventBus.Publish(new UiClick("shop_product")); }); gameObject.AddComponent<GameAudioUiEmitter>();
        var rail = RosterUiElements.Rect("SelectionRail", transform); rail.anchorMin = Vector2.zero; rail.anchorMax = new Vector2(0,1);
        rail.offsetMin = Vector2.zero; rail.offsetMax = new Vector2(3,0); accentRail = ui.Plate(rail, ui.Accent); accentRail.raycastTarget = false;
        var content = ui.Stack("Product", transform, compact, 12); RosterUiElements.Stretch(content);
        content.GetComponent<HorizontalOrVerticalLayoutGroup>().spacing = 6;
        if (compact) content.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        var iconRow = ui.Stack("GlyphRow", content, true); RosterUiElements.Size(iconRow, iconSize, compact ? iconSize : -1);
        iconRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        iconRow.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
        ui.Plate(iconRow, new Color(.035f,.052f,.078f));
        var icon = RosterUiElements.Rect("ProductGlyph", iconRow); RosterUiElements.Size(icon, iconSize, iconSize);
        glyph = icon.gameObject.AddComponent<CombatShopGlyph>(); glyph.raycastTarget = false;
        var identity = ui.Stack("Identity", content); RosterUiElements.Size(identity, -1, 0, 1);
        identity.GetComponent<VerticalLayoutGroup>().spacing = 3;
        nameText = ui.Text("Name", identity, "", ui.FontSize, true);
        category = ui.Text("Category", identity, "", ui.FontSize - 4); category.color = new Color(.6f, .72f, .81f);
        RosterUiElements.Size(nameText.transform, ui.FontSize * (compact ? 3 : 3.5f));
        var foot = ui.Stack("CostAndState", content); foot.GetComponent<VerticalLayoutGroup>().spacing = 3;
        if (compact) RosterUiElements.Size(foot, -1, 220);
        price = ui.Text("Price", foot, "", ui.FontSize, true); state = ui.Text("State", foot, "", ui.FontSize - 3);
        RosterUiElements.Size(state.transform, ui.FontSize * 2.5f);
        foreach (var graphic in content.GetComponentsInChildren<Graphic>()) graphic.raycastTarget = false;
    }
    public float MeasureHeight(float width)
    {
        float body = Mathf.Max(80, width - 24), identityWidth = compact ? Mathf.Max(80, body - iconSize - 232) : body;
        float CategoryHeight = category.gameObject.activeSelf ? Height(category, identityWidth) : 0, NameHeight = Height(nameText, identityWidth);
        float PriceHeight = Height(price, compact ? 220 : body), StateHeight = Height(state, compact ? 220 : body);
        RosterUiElements.Size(category.transform, CategoryHeight);
        RosterUiElements.Size(nameText.transform, NameHeight);
        RosterUiElements.Size(price.transform, PriceHeight);
        RosterUiElements.Size(state.transform, StateHeight);
        return 24 + (compact ? Mathf.Max(iconSize, Mathf.Max(CategoryHeight + NameHeight + 3, PriceHeight + StateHeight + 3)) :
            iconSize + CategoryHeight + NameHeight + PriceHeight + StateHeight + 18);
    }
    static float Height(Text text, float width)
    { return Mathf.Max(30, text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, text.GetGenerationSettings(new Vector2(width, 10000))) / text.pixelsPerUnit); }
    public void Bind(CombatShopProduct p, string status, bool selected, bool secondary)
    {
        id = p.Id; glyph.Bind(p); glyph.color = p.IsGift ? new Color(.93f, .74f, .49f) : new Color(.57f, .83f, .91f);
        nameText.text = p.Name; category.text = secondary ? p.CategoryName : "";
        category.gameObject.SetActive(secondary);
        price.text = CombatShopView.Cost(p); state.text = CombatShopView.T("state." + status);
        state.color = status == "available" ? new Color(.63f, .82f, .75f) : new Color(.84f, .73f, .63f);
        plate.color = selected ? new Color(.12f, .23f, .30f) : new Color(.04f, .062f, .10f);
        accentRail.gameObject.SetActive(selected);
    }
}
