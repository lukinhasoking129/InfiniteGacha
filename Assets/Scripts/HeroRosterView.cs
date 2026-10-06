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
    float lastWidth,lastViewportHeight,saveAt,lastCanvasScale;
    bool lastTouch;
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
        BuildChrome(safe);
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
        if(team<0)return T("free");
        string name=save.partyPresets[team].name ?? "";
        return HeroRosterLayout.IsDefaultTeamName(name,team+1) ? T("teamNumber",GameText.Arg("number",team+1)) :
            T("team",GameText.Arg("number",team+1),GameText.Arg("name",name));
    }
    public void RefreshData(bool updateSummary=true)
    {
        if(!initialized)return;
        query.Fill(inventory.Heroes,GameSaveService.Current,preferences);
        count.text=T("count",GameText.Arg("living",query.LivingCount),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(GameSaveService.Current)),GameText.Arg("found",query.Results.Count));
        applying=true; search.SetTextWithoutNotify(preferences.filter.search); ((Text)search.placeholder).text=T("search"); applying=false;
        sortButton.GetComponentInChildren<Text>().text=T("order."+preferences.order)+(preferences.descending ? " ↓" : " ↑");
        for(int i=0;i<scopes.Count;i++)
        {
            bool active=i==(int)preferences.filter.scope;var label=scopes[i].GetComponentInChildren<Text>();label.text=T("scope."+(RosterScope)i);
            label.color=active ? Color.white : new Color(.65f,.72f,.81f);
            scopes[i].GetComponent<Image>().color=active ? new Color(.075f,.12f,.19f) : new Color(.05f,.07f,.10f,.6f);
            scopes[i].transform.Find("ActiveTab").gameObject.SetActive(active);
        }
        empty.gameObject.SetActive(query.Results.Count==0);
        empty.text=T(query.LivingCount==0 ? "empty" : "noMatch");
        bool lostSelection=selected!=null && (!selected.isAlive || !inventory.Heroes.ContainsReference(selected));
        if(lostSelection)selected=null;
        BuildTokens(); RefreshTags(); if(updateSummary || lostSelection)RefreshSummary(); refreshGeometry=true; UpdateChrome();
    }
    void ChangeQuery()
    { saveAt=Time.unscaledTime+1; RefreshData(false); scroll.verticalNormalizedPosition=1; }
    public void SetMessage(string value) { if(message!=null)message.text=GameText.LocalizeLiteral(value); }
    public void Select(HeroInstance hero)
    {
        if(hero==null || !hero.isAlive)return; if(selected!=hero)managementOpen=false; selected=hero; ReleaseModel(); RefreshSummary(); Reconcile();
        if(drawer && HeroRosterLayout.UseDrawer(layout.rect.width,ui.FontSize,GameInput.TouchMode))OpenDrawer();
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
        UpdateInputSizing();
        if(Mathf.Abs(layout.rect.width-lastWidth)>1) { lastWidth=layout.rect.width; refreshGeometry=true; }
        if(Mathf.Abs(scroll.viewport.rect.height-lastViewportHeight)>1){lastViewportHeight=scroll.viewport.rect.height;refreshGeometry=true;}
        bool useDrawer=HeroRosterLayout.UseDrawer(layout.rect.width,ui.FontSize,GameInput.TouchMode) || preferences.collapseSummary;
        if(drawer!=useDrawer) { CloseDrawer();drawer=useDrawer; summary.gameObject.SetActive(!drawer);RefreshSummary();refreshGeometry=true; }
        if(refreshGeometry) { Canvas.ForceUpdateCanvases();UpdateChrome();Canvas.ForceUpdateCanvases();Reflow();refreshGeometry=false;Reconcile(); }
        if(saveAt>0 && Time.unscaledTime>=saveAt) { saveAt=0; Persist(); }
        CaptureOneMissingPortrait();
    }
    public void RebuildLayoutNow()
    {
        if(!initialized)return;
        UpdateInputSizing();
        Canvas.ForceUpdateCanvases();bool useDrawer=HeroRosterLayout.UseDrawer(layout.rect.width,ui.FontSize,GameInput.TouchMode) || preferences.collapseSummary;
        if(drawer!=useDrawer){CloseDrawer();drawer=useDrawer;RefreshSummary();}summary.gameObject.SetActive(!drawer);
        UpdateChrome();Canvas.ForceUpdateCanvases();Reflow();refreshGeometry=false;Reconcile();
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
