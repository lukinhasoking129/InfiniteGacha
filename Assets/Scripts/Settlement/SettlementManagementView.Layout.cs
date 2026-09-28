using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class SettlementManagementView
{
    Font font;
    AnimeUiTheme theme;
    Text heading, subtitle, location, status;
    RectTransform rows;
    readonly Dictionary<Text, string> staticCaptions = new Dictionary<Text, string>();
    void Build()
    {
        theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        Stretch((RectTransform)transform);
        var overlay = gameObject.AddComponent<Canvas>(); overlay.overrideSorting = true; overlay.sortingOrder = 920;
        gameObject.AddComponent<GraphicRaycaster>(); gameObject.AddComponent<Image>().color = new Color(.01f, .025f, .04f, 1);
        var safe = Node("SettlementSafeArea", transform); Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        var panel = Node("HouseholdPanel", safe); Stretch(panel, .035f, .025f, .965f, .975f);
        var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>(); layout.padding = new RectOffset(18, 18, 12, 12);
        layout.spacing = 10; layout.childControlHeight = true; layout.childForceExpandHeight = false;
        var titleRow = ListRow("Header", panel, 84); heading = Description(titleRow, ""); heading.fontSize = 26;
        ActionButton(titleRow, "CloseSettlement", "settlement.close", Hide, true);
        subtitle = Label("AccountProgress", panel, 42);
        var tabs = ListRow("SettlementTabs", panel, 84);
        string[] keys = { "overview", "residents", "comfort", "food", "access", "replays" };
        for (int i = 0; i < keys.Length; i++) { int id = i; ActionButton(tabs, "SettlementTab-" + i, "settlement.tab." + keys[i], () => SelectTab(id), true); }
        var selector = ListRow("RoomSelector", panel, 84); location = Description(selector, "");
        ActionButton(selector, "NextDormitory", "settlement.dormitory", CycleDormitory, true);
        ActionButton(selector, "NextFloor", "settlement.nextFloor", CycleFloor, true);
        var scroller = Node("HouseholdScroll", panel); scroller.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1;
        var viewport = Node("HouseholdViewport", scroller); Stretch(viewport); viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color = new Color(.035f, .05f, .075f, .8f);
        rows = Node("HouseholdRows", viewport); rows.anchorMin = new Vector2(0, 1); rows.anchorMax = Vector2.one;
        rows.pivot = new Vector2(.5f, 1); rows.offsetMin = rows.offsetMax = Vector2.zero;
        var list = rows.gameObject.AddComponent<VerticalLayoutGroup>(); list.padding = new RectOffset(12, 12, 12, 12);
        list.spacing = 10; list.childControlHeight = true; list.childForceExpandHeight = false;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = scroller.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false; scroll.viewport = viewport; scroll.content = rows;
        status = Label("HouseholdFeedback", panel, 52);
    }
    RectTransform ListRow(string name) => ListRow(name, rows, 90);
    RectTransform ListRow(string name, Transform parent, float height)
    {
        var row = Node(name, parent); var size = row.gameObject.AddComponent<LayoutElement>(); size.layoutPriority = 10;
        size.preferredHeight = height; size.minHeight = height; size.flexibleHeight = 0;
        var group = row.gameObject.AddComponent<HorizontalLayoutGroup>(); group.spacing = 14; group.padding = new RectOffset(8, 8, 6, 6);
        group.childForceExpandWidth = true; group.childControlWidth = true; group.childControlHeight = true;
        return row;
    }
    Text Description(Transform row, string value)
    {
        var text = Label("Description", row, -1); text.text = value;
        var size = text.GetComponent<LayoutElement>(); size.flexibleWidth = 2; size.minWidth = 150;
        return text;
    }
    void TextRow(string text) { var label = Label("Hint", rows, 74); label.text = text; }
    Text Label(string name, Transform parent, float height)
    {
        var node = Node(name, parent); var text = node.gameObject.AddComponent<Text>(); text.font = font;
        text.color = theme != null ? theme.secondaryText : Color.white; text.fontSize = 20; text.raycastTarget = false;
        text.alignment = TextAnchor.MiddleLeft; text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate; text.resizeTextForBestFit = true; text.resizeTextMinSize = 15; text.resizeTextMaxSize = 22;
        var size = node.gameObject.AddComponent<LayoutElement>(); if (height >= 0) size.preferredHeight = height;
        return text;
    }
    Button ActionButton(Transform parent, string name, string caption, Action action, bool key = false)
    {
        var root = Node(name, parent); var size = root.gameObject.AddComponent<LayoutElement>(); size.minWidth = 88; size.flexibleWidth = 1; size.minHeight = 72;
        var image = root.gameObject.AddComponent<Image>(); image.color = new Color(.08f, .17f, .23f, 1);
        var button = root.gameObject.AddComponent<Button>(); button.targetGraphic = image; var colors = button.colors;
        colors.highlightedColor = new Color(.4f, .85f, 1); colors.pressedColor = new Color(.20f, .50f, .70f); colors.disabledColor = new Color(.25f, .28f, .32f); button.colors = colors;
        var border = root.gameObject.AddComponent<Outline>(); border.effectDistance = new Vector2(1, -1); border.effectColor = theme != null ? theme.nexusAccent : Color.cyan;
        var text = Label("Caption", root, -1); Stretch(text.rectTransform, .05f, .05f, .95f, .95f); text.alignment = TextAnchor.MiddleCenter;
        text.text = key ? SettlementText.Get(caption) : caption; if (key) staticCaptions[text] = caption;
        button.onClick.AddListener(() => { GameEventBus.Publish(new UiClick()); action(); }); return button;
    }
    static RectTransform Node(string name, Transform parent)
    { var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false); go.layer = parent.gameObject.layer; return (RectTransform)go.transform; }
    static void Stretch(RectTransform rect, float x0 = 0, float y0 = 0, float x1 = 1, float y1 = 1)
    { rect.anchorMin = new Vector2(x0, y0); rect.anchorMax = new Vector2(x1, y1); rect.offsetMin = rect.offsetMax = Vector2.zero; }
}
