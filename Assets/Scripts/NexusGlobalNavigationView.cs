using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Single persistent chrome. Routes exclusively through NexusNavigationUI.Show.
public sealed partial class NexusGlobalNavigationView : MonoBehaviour
{
    GachaUI owner; NexusNavigationUI navigation; Canvas canvas; RosterUiElements ui;
    RectTransform safe, header, dock, identityBox, wallet;
    Text identity; Button gold, gems, help, settings, more; GameObject moreMarker;
    readonly Button[] destinations = new Button[8];
    readonly Text[] captions = new Text[8];
    readonly GameObject[] markers = new GameObject[8];
    readonly List<UiPopupLayer> popups = new List<UiPopupLayer>(16);
    NexusNavigationPreferences prefs;
    NexusPage page; int tutorialStamp=-1; bool initialized, observedTouch;
    Vector2 observedSize; int observedFont, observedTouchPercent; float observedScale;
    GameObject modal; RectTransform menuRows; Button modalClose;
    readonly NexusNavigationPreferences[] isolatedPrefs = new NexusNavigationPreferences[2];
    public Button Destination(NexusPage value) => destinations[(int)value];
    public bool ModalVisible => modal!=null && modal.activeInHierarchy;
    public int VisibleShortcuts { get; private set; }
    public float HeaderHeight { get; private set; }
    public float DockHeight { get; private set; }
    public static string T(string key,params TextArgument[] args) => GameText.Get("navigation100."+key,args);
    static readonly string[] Names = { "TabAltar", "TabHeroes", "TabEquipment", "TabParty", "TabNexus", "TabPreparation", "TabMission", "TabCombatShop" };
    static readonly string[] Keys = { "navigation100.summon", "navigation100.heroes", "navigation100.items", "navigation100.teams", "navigation100.base", "navigation100.prepare", "navigation100.tower", "navigation100.shop" };
    public void Initialize(GachaUI host,NexusNavigationUI router,Canvas target)
    {
        owner=host; navigation=router; canvas=target; ui=new RosterUiElements(host.gemsText.font,canvas);
        gameObject.AddComponent<SummonUiScope>();
        safe=RosterUiElements.Rect("GlobalNavigationSafeArea",transform); RosterUiElements.Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        header=ui.Stack("SharedStatus",safe,true,8); ui.Plate(header,new Color(.016f,.028f,.043f,.97f)); header.gameObject.AddComponent<NexusHudInputShield>();
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        header.GetComponent<HorizontalLayoutGroup>().enabled=false;
        identityBox=ui.Stack("WorldIdentity",header); RosterUiElements.Size(identityBox,-1,0,1);
        identity=ui.Text("WorldName",identityBox,"",ui.FontSize,true);
        identityBox.GetComponent<VerticalLayoutGroup>().enabled=false;
        identity.alignment=TextAnchor.MiddleLeft;
        wallet=ui.Stack("SharedWallet",header,true); wallet.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        gold=ui.Button("NavigationGold",wallet,"",ResourceDetails); gems=ui.Button("NavigationGems",wallet,"",ResourceDetails);
        AddGlyph(gold,8,new Color(.89f,.72f,.39f)); AddGlyph(gems,9,new Color(.5f,.81f,.9f));
        help=ui.Button("GlobalGuide",header,NexusLivingContent.Name,()=>{if(!ModalVisible && CanNavigate())NexusCompanionUI.Instance?.ShowHelp();});
        settings=ui.Button("GlobalSettings",header,T("settings"),()=>{if(!ModalVisible && CanNavigate())owner.StartupUI.OpenInGameSettings();});
        ConfigureContent(help);ConfigureContent(settings);
        dock=ui.Stack("GlobalNavigationDock",safe,true,8); ui.Plate(dock,new Color(.016f,.028f,.043f,.98f)); dock.gameObject.AddComponent<NexusHudInputShield>();
        for (int i=0;i<8;i++)
        {
            int id=i; var button=ui.Button(Names[i],dock,GameText.Get(Keys[i]),()=>Navigate((NexusPage)id));
            destinations[i]=button; captions[i]=button.GetComponentInChildren<Text>();
            AddGlyph(button,i==4?0:i==0?1:i==1?3:i==2?4:i==5?6:i==7?5:i==3?2:7,new Color(.61f,.76f,.82f));
            var marker=RosterUiElements.Rect("CurrentDestination",button.transform);
            marker.anchorMin=Vector2.zero; marker.anchorMax=new Vector2(1,0); marker.offsetMin=new Vector2(10,0); marker.offsetMax=new Vector2(-10,3);
            ui.Plate(marker,new Color(.53f,.83f,.9f)).raycastTarget=false; markers[i]=marker.gameObject;
        }
        more=ui.Button("GlobalMore",dock,T("more"),OpenMenu);
        AddGlyph(more,11,new Color(.61f,.76f,.82f));
        var moreLine=RosterUiElements.Rect("CurrentDestination",more.transform);
        moreLine.anchorMin=Vector2.zero; moreLine.anchorMax=new Vector2(1,0); moreLine.offsetMin=new Vector2(10,0); moreLine.offsetMax=new Vector2(-10,3);
        ui.Plate(moreLine,new Color(.53f,.83f,.9f)).raycastTarget=false; moreMarker=moreLine.gameObject;
        LoadPreferences(); initialized=true; GameText.Changed+=Localize; PlayerAccessibility.Changed+=Layout;
        RefreshResources(); SetPage(router.CurrentPage); Layout();
    }
    void LoadPreferences()
    {
        observedTouch=GameInput.TouchMode; int id=observedTouch?1:0;
        prefs=GameSaveService.IsValidationSession ? isolatedPrefs[id] ?? (isolatedPrefs[id]=NexusNavigationPreferences.FromLegacy(GameSaveService.Current.nexusHudPreferences)) :
            NexusNavigationPreferences.Read(observedTouch,GameSaveService.Current.nexusHudPreferences,false);
    }
    static void AddGlyph(Button button,int code,Color tint)
    {
        var rect=RosterUiElements.Rect("NavigationGlyph",button.transform); rect.anchorMin=rect.anchorMax=new Vector2(0,.5f);
        rect.sizeDelta=new Vector2(24,24); rect.anchoredPosition=new Vector2(22,0);
        var glyph=rect.gameObject.AddComponent<NexusHudGlyph>(); glyph.Code=code; glyph.color=tint; glyph.raycastTarget=false;
        button.GetComponentInChildren<Text>().rectTransform.offsetMin=new Vector2(40,8);
        button.GetComponent<RosterButtonLabelSizer>().HorizontalInset=48;
        ConfigureContent(button).Glyph=rect;
    }
    static NexusNavigationButtonContent ConfigureContent(Button button)
    {
        var content=button.GetComponent<NexusNavigationButtonContent>() ?? button.gameObject.AddComponent<NexusNavigationButtonContent>();
        content.Label=button.GetComponentInChildren<Text>();return content;
    }
    public void SetPage(NexusPage value)
    {
        page=value; RefreshDestinations();
        bool pinned=destinations[(int)value].transform.parent==dock;
        more.GetComponentInChildren<Text>().text=pinned?T("more"):T("moreCurrent",GameText.Arg("page",GameText.Get(Keys[(int)value])));
        moreMarker.SetActive(!pinned); more.GetComponent<Image>().color=pinned?new Color(.035f,.054f,.078f):new Color(.10f,.24f,.29f);
        more.GetComponent<NexusNavigationButtonContent>().Apply();
    }
    public void RefreshResources()
    {
        if (identity==null) return; var s=GameSaveService.Current;
        string name=NexusHudProjection.Identity(s); bool changed=identity.text!=name;
        identity.text=name;
        gold.GetComponentInChildren<Text>().text=NexusBaseHudView.T("gold",GameText.Arg("value",s.gold));
        gems.GetComponentInChildren<Text>().text=NexusBaseHudView.T("gems",GameText.Arg("value",s.gems));
        if(initialized && (changed || gold.GetComponentInChildren<Text>().preferredWidth+56>gold.GetComponent<LayoutElement>().preferredWidth ||
            gems.GetComponentInChildren<Text>().preferredWidth+56>gems.GetComponent<LayoutElement>().preferredWidth))Layout();
    }
    public void RefreshDestinations()
    {
        if (!initialized) return; var s=GameSaveService.Current;
        for (int i=0;i<8;i++)
        {
            bool selected=(int)page==i, allowed=TutorialNavigationRules.Allows(s,(NexusPage)i);
            // Blocked controls remain actionable to explain the exact official condition.
            captions[i].text=(allowed?"":"⌑ ")+GameText.Get(Keys[i]);
            markers[i].SetActive(selected);
            destinations[i].GetComponent<Image>().color=selected?new Color(.10f,.24f,.29f):new Color(.035f,.054f,.078f);
            captions[i].color=allowed?new Color(.9f,.94f,.96f):new Color(.66f,.71f,.77f);
            destinations[i].GetComponent<NexusNavigationButtonContent>().Apply();
        }
    }
    void Navigate(NexusPage target)
    {
        // The opening pointer cannot execute a menu action on the same frame.
        if (Time.frameCount==openedFrame || !CanNavigate()) return;
        CloseModal();
        if(target==navigation.CurrentPage)return;
        navigation.Show(target);
    }
    public bool CanNavigate()
    {
        if (owner.SummonPresentationBusy || owner.Expedition.ArenaOpen || owner.StartupUI.Visible || MissionReturnSummaryView.AnyVisible) return false;
        popups.Clear(); canvas.GetComponentsInChildren(false,popups);
        foreach(var popup in popups) if (popup.gameObject.activeInHierarchy && popup.gameObject!=modal) return false;
        return owner.GetComponent<FtueController>()?.ModalVisible!=true;
    }
    void Localize()
    {
        CloseModal();
        help.GetComponentInChildren<Text>().text=NexusLivingContent.Name;
        settings.GetComponentInChildren<Text>().text=T("settings");
        RefreshResources(); Layout();
    }
    void Update()
    {
        if (!initialized) return;
        if (observedTouch!=GameInput.TouchMode) { CloseModal(); LoadPreferences(); Layout(); }
        if (observedSize!=safe.rect.size || observedFont!=PlayerAccessibility.FontPercent || observedTouchPercent!=PlayerAccessibility.TouchButtonPercent || observedScale!=canvas.scaleFactor) Layout();
        bool visible=owner.StartupUI!=null && !owner.StartupUI.Visible && !owner.Expedition.ArenaOpen && !owner.SummonPresentationBusy &&
            (page!=NexusPage.Nexus || navigation.BaseHud?.Reduced!=true);
        header.gameObject.SetActive(visible); dock.gameObject.SetActive(visible); wallet.gameObject.SetActive(visible);
        int stamp=(int)(GameSaveService.Current.ftue?.step??FtueStep.Complete)*1000+GameSaveService.Current.tutorialStage;
        if (stamp!=tutorialStamp) { tutorialStamp=stamp; Layout(); }
        if (ModalVisible && Input.GetKeyDown(KeyCode.Escape)) CloseModal();
    }
    void OnDisable() { CloseModal(); }
    void OnDestroy() { initialized=false; CloseModal(); GameText.Changed-=Localize; PlayerAccessibility.Changed-=Layout; }
}
