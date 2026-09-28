using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public sealed partial class MemorialHallView
{
    Transform panel, rowRoot;
    Text heading, subtitle, details, status, tributeText;
    RawImage portrait;
    ScrollRect informationScroll;
    InputField search;
    Button collect, tribute, flip;
    GameObject tributePanel;
    Font font;
    AnimeUiTheme theme;

    void Build(Transform canvas)
    {
        theme = Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");
        var root = (RectTransform)transform;
        Stretch(root);
        var overlay = gameObject.AddComponent<Canvas>(); overlay.overrideSorting = true; overlay.sortingOrder = 900;
        gameObject.AddComponent<GraphicRaycaster>();
        gameObject.AddComponent<Image>().color = new Color(.009f, .014f, .031f, 1f);
        RectTransform safe = Node("SafeArea", root); safe.gameObject.AddComponent<SafeAreaInset>();
        RectTransform card = Node("MemorialPanel", safe); Stretch(card, .035f, .04f, .965f, .96f); panel = card;
        var layout = card.gameObject.AddComponent<VerticalLayoutGroup>(); layout.padding = new RectOffset(20,20,18,18);
        layout.spacing = 12; layout.childControlHeight = true; layout.childForceExpandHeight = false;
        heading = Label("HallTitle", card, 28, 42); heading.fontStyle = FontStyle.Bold;
        subtitle = Label("Subtitle", card, 18, 36);
        RectTransform filters = Row("Filters", card, 56);
        Action("FilterAll", filters, () => Filter(0), "memorial.filter.all");
        Action("FilterLoot", filters, () => Filter(1), "memorial.filter.loot");
        Action("FilterLost", filters, () => Filter(2), "memorial.filter.lost");
        RectTransform input = Node("Search", filters); Flex(input, 2); input.gameObject.AddComponent<Image>().color = new Color(.07f,.10f,.16f);
        search = input.gameObject.AddComponent<InputField>(); search.lineType = InputField.LineType.SingleLine;
        Text inputText = Label("InputText", input, 17); Stretch(inputText.rectTransform, .04f,.04f,.96f,.96f);
        Text placeholder = Label("Placeholder", input, 15); Stretch(placeholder.rectTransform,.04f,.04f,.96f,.96f);
        placeholder.text = GameText.Get("memorial.filter.search"); placeholder.color = new Color(.66f,.70f,.8f);
        search.textComponent = inputText; search.placeholder = placeholder; search.onValueChanged.AddListener(_ => RefreshList());
        RectTransform main = Row("Main", card, -1); Flex(main, 1, true);
        RectTransform listPanel = Node("Names", main); Flex(listPanel, 1.2f);
        RectTransform viewport = Node("Viewport", listPanel); viewport.gameObject.AddComponent<Image>().color = new Color(.02f,.032f,.060f);
        Stretch(viewport,0,.13f,1,1);
        viewport.gameObject.AddComponent<Mask>().showMaskGraphic = true;
        RectTransform rows = Node("Rows", viewport); rows.anchorMin = new Vector2(0,1); rows.anchorMax = Vector2.one; rows.pivot = new Vector2(.5f,1);
        rows.offsetMin = rows.offsetMax = Vector2.zero; rowRoot = rows;
        var rowLayout = rows.gameObject.AddComponent<VerticalLayoutGroup>(); rowLayout.spacing = 8; rowLayout.padding = new RectOffset(8,8,8,8);
        rowLayout.childForceExpandHeight = false; rowLayout.childControlHeight = true;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        ScrollRect scroll = listPanel.gameObject.AddComponent<ScrollRect>(); scroll.horizontal = false; scroll.viewport = viewport; scroll.content = rows;
        RectTransform pages=Row("Pages",listPanel,-1); Stretch(pages,0,0,1,.11f);
        Action("Previous",pages,()=>TurnPage(-1),"memorial.previous");
        Action("Next",pages,()=>TurnPage(1),"memorial.next");
        RectTransform art = Node("PortraitPane", main); Flex(art, 1f); portrait = Node("Portrait", art).gameObject.AddComponent<RawImage>();
        portrait.color = Color.white; portrait.raycastTarget = false;
        var aspect=portrait.gameObject.AddComponent<AspectRatioFitter>(); aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent; aspect.aspectRatio=1;
        RectTransform information = Node("Information", main); Flex(information, 1.4f);
        information.gameObject.AddComponent<Image>().color=new Color(.02f,.025f,.045f,.01f);
        information.gameObject.AddComponent<RectMask2D>();
        details = Label("Details", information, 18);
        details.rectTransform.anchorMin=new Vector2(0,1);details.rectTransform.anchorMax=Vector2.one;
        details.rectTransform.pivot=new Vector2(.5f,1);
        details.rectTransform.offsetMin=new Vector2(12,0);details.rectTransform.offsetMax=new Vector2(-12,0);
        details.alignment = TextAnchor.UpperLeft;
        details.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        informationScroll=information.gameObject.AddComponent<ScrollRect>();
        informationScroll.horizontal=false;informationScroll.viewport=information;informationScroll.content=details.rectTransform;
        informationScroll.movementType=ScrollRect.MovementType.Clamped;
        status = Label("Status", card, 16, 44); status.color = new Color(.83f,.80f,.90f);
        RectTransform actions = Row("Actions", card, 64);
        flip = Action("Flip", actions, Flip, "memorial.model");
        tribute = Action("Tribute", actions, Tribute, "memorial.tribute");
        collect = Action("Collect", actions, Collect, "memorial.collect");
        Action("Close", actions, Hide, "memorial.close");
        tributePanel = Node("TributeOverlay", root).gameObject;
        tributePanel.AddComponent<Image>().color = new Color(.025f,.016f,.04f,.99f);
        RectTransform tributeCard = Node("TributeCard", tributePanel.transform); Stretch(tributeCard,.12f,.2f,.88f,.8f);
        var tributeLayout = tributeCard.gameObject.AddComponent<VerticalLayoutGroup>(); tributeLayout.spacing = 24; tributeLayout.padding = new RectOffset(36,36,36,36);
        tributeLayout.childControlHeight=true;tributeLayout.childForceExpandHeight=false;
        tributeText = Label("TributeText", tributeCard, 24); Flex(tributeText.rectTransform,1,true);
        tributeText.resizeTextForBestFit = true; tributeText.resizeTextMinSize = 16; tributeText.resizeTextMaxSize = 24;
        Action("TributeClose", tributeCard, () => tributePanel.SetActive(false), "memorial.tributeClose",64);
        tributePanel.SetActive(false);
    }

    static RectTransform Node(string name, Transform parent)
    {
        var node = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); node.gameObject.layer=parent.gameObject.layer;node.SetParent(parent,false); Stretch(node); return node;
    }
    static void Stretch(RectTransform rect, float x0=0, float y0=0, float x1=1, float y1=1)
    { rect.anchorMin = new Vector2(x0,y0); rect.anchorMax = new Vector2(x1,y1); rect.offsetMin = rect.offsetMax = Vector2.zero; }
    static void Flex(RectTransform rect, float value, bool vertical = false)
    { var e = rect.gameObject.AddComponent<LayoutElement>(); if(vertical)e.flexibleHeight=value;else e.flexibleWidth=value; }
    static RectTransform Row(string name, Transform parent, float height)
    {
        RectTransform r=Node(name,parent); var group=r.gameObject.AddComponent<HorizontalLayoutGroup>(); group.spacing=12;
        group.childControlWidth=true;group.childForceExpandWidth=true;group.childControlHeight=true;group.childForceExpandHeight=true;
        if(height>0){var element=r.gameObject.AddComponent<LayoutElement>();element.layoutPriority=10; element.minHeight=height;element.preferredHeight=height;element.flexibleHeight=0;}
        return r;
    }
    Text Label(string name, Transform parent, int size, float height=-1)
    {
        Text t=Node(name,parent).gameObject.AddComponent<Text>(); t.font=font;t.fontSize=size;t.color=new Color(.90f,.92f,.98f);
        t.alignment=TextAnchor.MiddleLeft;t.supportRichText=false;t.raycastTarget=false;
        t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;
        if(height>0)t.gameObject.AddComponent<LayoutElement>().preferredHeight=height;
        return t;
    }
    Button Action(string name, Transform parent, UnityAction click, string key, float height=-1)
    {
        RectTransform r=Node(name,parent); var image=r.gameObject.AddComponent<Image>(); image.color=new Color(.055f,.08f,.14f);
        var button=r.gameObject.AddComponent<Button>();button.targetGraphic=image;
        var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(.85f,.84f,1);colors.pressedColor=new Color(.62f,.56f,.79f);colors.disabledColor=new Color(.35f,.35f,.4f);button.colors=colors;
        Text caption=Label("Caption",r,17);Stretch(caption.rectTransform,.05f,.07f,.95f,.93f);caption.text=GameText.Get(key);
        caption.resizeTextForBestFit=true;caption.resizeTextMinSize=12;caption.resizeTextMaxSize=17;caption.alignment=TextAnchor.MiddleCenter;
        var element=r.gameObject.AddComponent<LayoutElement>();element.minHeight=48;element.flexibleWidth=1;if(height>0)element.preferredHeight=height;
        AnimeUiPolish.AddVisibleFrame(r,theme==null?new Color(.58f,.50f,.75f):theme.synthesisAccent);
        if(parent!=rowRoot)captions.Add(button,key);
        button.onClick.AddListener(() => { GameEventBus.Publish(new UiClick(name)); click(); });return button;
    }
}
