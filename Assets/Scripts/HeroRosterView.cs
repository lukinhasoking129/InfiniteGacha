using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Heroes collection. Presentation state and pooled views are isolated from rules.
public sealed partial class HeroRosterView : MonoBehaviour
{
    InventoryManager inventory;
    PartyManager party;
    Action<string> favorite, toggleMember;
    Action<HeroInstance> details;
    Action leaderSuggestion;
    Action<HeroInstance> demand;
    RosterUiElements ui;
    RectTransform layout, collection, summary, summaryRows, tokensRoot;
    RectTransform tagsRow;
    ScrollRect tagsScroll;
    ScrollRect scroll;
    Text count, message, empty;
    InputField search;
    Button sortButton;
    readonly List<Button> scopes = new List<Button>();
    readonly HeroRosterQuery query = new HeroRosterQuery();
    HeroRosterPreferences preferences;
    HeroInstance selected;
    bool initialized, refreshGeometry, drawer, applying;
    float lastWidth, saveAt;
    GameObject optionsRoot, drawerRoot;
    Action rebuildDialog;
    readonly Dictionary<Text,string> chrome=new Dictionary<Text,string>();
    int fontPercent,touchPercent;
    public HeroRosterPreferences Preferences => preferences;
    public IReadOnlyList<HeroInstance> Results => query.Results;
    public HeroInstance Selected => selected;
    public ScrollRect CollectionScroll => scroll;
    public int ActiveCardCount { get { int n=0; foreach(var card in cards) if(card.gameObject.activeSelf)n++; return n; } }
    public int PooledCardCount => cards.Count;

    public void Initialize(InventoryManager roster, PartyManager manager, Font font, Canvas canvas,
        Action<string> favoriteAction, Action<string> teamAction, Action<HeroInstance> detailsAction, Action suggestion, Action<HeroInstance> demandAction)
    {
        inventory = roster; party = manager; favorite = favoriteAction; toggleMember = teamAction; details = detailsAction; leaderSuggestion = suggestion;
        demand=demandAction;
        preferences = GameSaveService.Current.heroRosterPreferences ?? new HeroRosterPreferences(); preferences.Normalize();
        ui = new RosterUiElements(font, canvas);
        var safe = RosterUiElements.Rect("SafeArea", transform); RosterUiElements.Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        layout = ui.Stack("HeroCollectionLayout", safe, false, 14);
        layout.anchorMin = new Vector2(.035f,.06f); layout.anchorMax = new Vector2(.965f,.80f); layout.offsetMin = layout.offsetMax = Vector2.zero;
        ui.Plate(layout);
        count = ui.Text("CollectionCount", layout, "", ui.FontSize + 4, true);
        var toolbar = ui.Stack("Tools", layout, true); RosterUiElements.Size(toolbar, ui.Target);
        search = ui.Input("Search", toolbar, T("search"), value => { if(applying)return; preferences.filter.search=value; ChangeQuery(); });
        LocalButton("RosterFilters", toolbar, "filters", OpenFilters, 190);
        sortButton = ui.Button("RosterOrder", toolbar, T("sort"), OpenOrder, 235);
        LocalButton("RosterViewOptions", toolbar, "view", OpenVisualization, 215);
        var quick = ui.Stack("QuickViews", layout, true); RosterUiElements.Size(quick, ui.Target);
        for (int i=0;i<4;i++)
        {
            int value=i; scopes.Add(ui.Button("RosterScope"+i, quick, T("scope."+(RosterScope)i), () => { preferences.filter.scope=(RosterScope)value; ChangeQuery(); }));
        }
        tagsRow = ui.Stack("FilterTags", layout, true); RosterUiElements.Size(tagsRow, ui.Target);
        ui.Button("PreviousFilterTags",tagsRow,"‹",()=>MoveTags(-1),ui.Target);
        var tagArea=RosterUiElements.Rect("TagViewport",tagsRow);RosterUiElements.Size(tagArea,ui.Target,-1,1);
        ui.Plate(tagArea,new Color(.015f,.025f,.045f,.8f));tagArea.gameObject.AddComponent<RectMask2D>();
        tagsScroll=tagArea.gameObject.AddComponent<ScrollRect>();tagsScroll.horizontal=true;tagsScroll.vertical=false;tagsScroll.viewport=tagArea;tagsScroll.movementType=ScrollRect.MovementType.Clamped;
        tokensRoot=ui.Stack("TagContent",tagArea,true);tokensRoot.anchorMin=Vector2.zero;tokensRoot.anchorMax=new Vector2(0,1);tokensRoot.pivot=new Vector2(0,.5f);tokensRoot.offsetMin=tokensRoot.offsetMax=Vector2.zero;
        tokensRoot.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        tokensRoot.gameObject.AddComponent<ContentSizeFitter>().horizontalFit=ContentSizeFitter.FitMode.PreferredSize;tagsScroll.content=tokensRoot;
        ui.Button("NextFilterTags",tagsRow,"›",()=>MoveTags(1),ui.Target);
        var body = ui.Stack("CollectionBody", layout, true); RosterUiElements.Size(body).flexibleHeight=1;
        collection = ui.Stack("Collection", body); RosterUiElements.Size(collection, -1,-1,1).flexibleHeight=1;
        scroll = ui.Scroll("HeroRows", collection, out content, false);
        scroll.onValueChanged.AddListener(_ => { if(!refreshGeometry) Reconcile(); });
        empty = ui.Text("EmptyCollection", collection, ""); empty.gameObject.SetActive(false);
        var paging = ui.Stack("ScrollActions", collection, true); RosterUiElements.Size(paging, ui.Target);
        LocalButton("RosterScrollUp", paging, "previous", () => MovePage(-1));
        LocalButton("RosterScrollDown", paging, "next", () => MovePage(1));
        summary = ui.Stack("SelectedHeroPanel", body, false, 12); RosterUiElements.Size(summary,-1,400).flexibleHeight=1; ui.Plate(summary);
        ui.Scroll("SelectedHeroScroll", summary, out summaryRows);
        message = ui.Text("RosterMessage", layout, T("selectHint"));
        initialized=true; fontPercent=GameSaveService.Current.accessibilityFontPercent;touchPercent=GameSaveService.Current.accessibilityTouchButtonPercent;
        GameText.Changed+=Localize;PlayerAccessibility.Changed+=Accessibility;RefreshData();
    }
    Button LocalButton(string name,Transform parent,string key,UnityEngine.Events.UnityAction click,float width=-1)
    {var b=ui.Button(name,parent,T(key),click,width);chrome[b.GetComponentInChildren<Text>()]=key;return b;}
    void Localize()
    {
        foreach(var pair in chrome)if(pair.Key!=null)pair.Key.text=T(pair.Value);
        RefreshData();if(optionsRoot!=null)rebuildDialog?.Invoke();
    }
    void Accessibility()
    {
        if(!initialized)return;var save=GameSaveService.Current;
        if(fontPercent==save.accessibilityFontPercent && touchPercent==save.accessibilityTouchButtonPercent)return;
        float ratio=(float)save.accessibilityFontPercent/Mathf.Max(1,fontPercent);
        foreach(var text in GetComponentsInChildren<Text>(true))text.fontSize=Mathf.RoundToInt(text.fontSize*ratio);
        fontPercent=save.accessibilityFontPercent;touchPercent=save.accessibilityTouchButtonPercent;
        ui=new RosterUiElements(ui.Font,GetComponentInParent<Canvas>());
        foreach(var b in GetComponentsInChildren<Button>(true)){var e=b.GetComponent<LayoutElement>();if(e!=null)e.minHeight=e.preferredHeight=ui.Target;}
        RefreshData();if(optionsRoot!=null)rebuildDialog?.Invoke();
    }
    static string T(string key, params TextArgument[] args) => GameText.Get("roster91."+key,args);
    public string TeamLabel(int team)
    {
        var save=GameSaveService.Current;
        return team<0 ? T("free") : T("team",GameText.Arg("number",team+1),GameText.Arg("name",save.partyPresets[team].name ?? ""));
    }
    public void RefreshData()
    {
        if(!initialized)return;
        query.Fill(inventory.Heroes,GameSaveService.Current,preferences);
        count.text=T("count",GameText.Arg("living",query.LivingCount),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(GameSaveService.Current)),GameText.Arg("found",query.Results.Count));
        applying=true; search.SetTextWithoutNotify(preferences.filter.search); ((Text)search.placeholder).text=T("search"); applying=false;
        sortButton.GetComponentInChildren<Text>().text=T("order."+preferences.order)+(preferences.descending ? " ↓" : " ↑");
        for(int i=0;i<scopes.Count;i++)
        { scopes[i].GetComponentInChildren<Text>().text=T("scope."+(RosterScope)i); scopes[i].GetComponent<Image>().color=i==(int)preferences.filter.scope ? new Color(.13f,.35f,.46f) : new Color(.058f,.091f,.15f); }
        empty.gameObject.SetActive(query.Results.Count==0);
        empty.text=T(query.LivingCount==0 ? "empty" : "noMatch");
        if(selected!=null && (!selected.isAlive || !inventory.Heroes.ContainsReference(selected))) selected=null;
        BuildTokens(); RefreshTags(); RefreshSummary(); refreshGeometry=true;
    }
    void ChangeQuery()
    { saveAt=Time.unscaledTime+1; RefreshData(); scroll.verticalNormalizedPosition=1; }
    public void SetMessage(string value) { if(message!=null)message.text=GameText.LocalizeLiteral(value); }
    public void Select(HeroInstance hero)
    {
        if(hero==null || !hero.isAlive)return; selected=hero; ReleaseModel(); RefreshSummary(); Reconcile();
        if(drawer) OpenDrawer();
    }
    public void RevealHero(string id)
    {
        if(refreshGeometry){Canvas.ForceUpdateCanvases();Reflow();refreshGeometry=false;}
        foreach(var token in tokens)if(token.hero?.instanceId==id)
        {content.anchoredPosition=new Vector2(0,Mathf.Clamp(token.y,0,Mathf.Max(0,content.rect.height-scroll.viewport.rect.height)));Reconcile();return;}
    }
    public void ToggleSelectedModel() => ToggleModel();
    public PreviewRenderer.PreviewHandle SelectedModel => liveModel;
    void MovePage(int sign)
    {
        float max=Mathf.Max(0,content.rect.height-scroll.viewport.rect.height);
        content.anchoredPosition=new Vector2(0,Mathf.Clamp(content.anchoredPosition.y+sign*scroll.viewport.rect.height*.82f,0,max)); Reconcile();
    }
    void MoveTags(int sign)
    {
        float max=Mathf.Max(0,tokensRoot.rect.width-tagsScroll.viewport.rect.width);
        tokensRoot.anchoredPosition=new Vector2(Mathf.Clamp(tokensRoot.anchoredPosition.x-sign*tagsScroll.viewport.rect.width*.7f,-max,0),0);
    }
    void LateUpdate()
    {
        if(!initialized)return;
        if(Mathf.Abs(layout.rect.width-lastWidth)>1) { lastWidth=layout.rect.width; refreshGeometry=true; }
        bool useDrawer=GameInput.TouchMode || layout.rect.width<1300;
        if(drawer!=useDrawer) { CloseDrawer();drawer=useDrawer; summary.gameObject.SetActive(!drawer);RefreshSummary();refreshGeometry=true; }
        if(refreshGeometry) { Canvas.ForceUpdateCanvases(); Reflow(); refreshGeometry=false; Reconcile(); }
        if(saveAt>0 && Time.unscaledTime>=saveAt) { saveAt=0; Persist(); }
        CaptureOneMissingPortrait();
    }
    public void RebuildLayoutNow()
    {
        if(!initialized)return;
        Canvas.ForceUpdateCanvases();bool useDrawer=GameInput.TouchMode || layout.rect.width<1300;
        if(drawer!=useDrawer){CloseDrawer();drawer=useDrawer;RefreshSummary();}summary.gameObject.SetActive(!drawer);
        Canvas.ForceUpdateCanvases();Reflow();refreshGeometry=false;Reconcile();
    }
    void Persist()
    { GameSaveService.Current.heroRosterPreferences=preferences; GameSaveService.Save(); }
    void OnEnable() { if(initialized) RefreshData(); }
    void OnDisable()
    {
        ReleaseModel(); CloseOptions(); CloseDrawer();
        if(saveAt>0){saveAt=0;Persist();}
    }
    void OnDestroy() {ReleaseModel();GameText.Changed-=Localize;PlayerAccessibility.Changed-=Accessibility;}
}

internal static class HeroRosterReferenceLookup
{
    public static bool ContainsReference(this IReadOnlyList<HeroInstance> heroes, HeroInstance hero)
    { foreach(var value in heroes) if(ReferenceEquals(hero,value))return true; return false; }
}
