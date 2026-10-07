using System;
using UnityEngine;
using UnityEngine.UI;

/// Selection only. Awards/currency/RNG remain owned by the existing two flows.
public sealed partial class SummonHubView : MonoBehaviour
{
    GachaUI owner;
    Canvas canvas;
    RosterUiElements ui;
    SummonPresentationPreferences prefs;
    RectTransform layout,body,visual,information,footer;
    Text title,description,saldo,pity,capacity,notice,range,eyebrow;
    Button heroesTab,itemsTab,one,ten;
    readonly Button[] altars=new Button[3];
    readonly System.Collections.Generic.Dictionary<string,Text> captions=new System.Collections.Generic.Dictionary<string,Text>();
    SummonPortalGraphic portal;
    SummonSilhouetteGraphic heroInsignia;
    ItemIconGraphic equipmentInsignia;
    GameObject modal;
    bool initialized;
    float lastWidth;
    int rateKey=int.MinValue;
    int[] baseRates;
    public SummonPresentationPreferences Preferences=>prefs;
    public bool Equipment=>prefs.equipment;
    public SummonTier Tier=>(SummonTier)prefs.altar;
    public static string T(string key,params TextArgument[] args)=>GameText.Get("summon93."+key,args);
    public void Initialize(GachaUI target,Canvas targetCanvas)
    {
        owner=target;canvas=targetCanvas;ui=new RosterUiElements(target.gemsText.font,canvas);
        prefs=SummonPresentationPreferences.Read(GameSaveService.Current);
        gameObject.AddComponent<SummonUiScope>();
        var safe=RosterUiElements.Rect("SummonSafeArea",transform);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        layout=ui.Stack("SummonLayout",safe,false,22);RosterUiElements.Stretch(layout);ui.Plate(layout,new Color(.015f,.022f,.041f,.98f));
        var toolbar=ui.Stack("SummonToolbar",layout,true);ui.RowSize(toolbar);toolbar.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        heroesTab=ui.Button("SummonHeroesTab",toolbar,T("heroes"),()=>Select(false,Tier),180);
        itemsTab=ui.Button("SummonItemsTab",toolbar,T("equipment"),()=>Select(true,Tier),220);
        var spacer=RosterUiElements.Rect("Space",toolbar);RosterUiElements.Size(spacer,-1,0,1);
        ui.Button("SummonProbabilities",toolbar,T("rates"),OpenRates,210);
        ui.Button("SummonHistory",toolbar,T("history"),OpenHistory,160);
        ui.Button("SummonPresentation",toolbar,T("presentation"),OpenPresentation,220);
        body=ui.Stack("SummonBody",layout,true);RosterUiElements.Size(body).flexibleHeight=1;body.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight=true;body.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var selectors=ui.Stack("AltarSelector",body,false,10);ui.Plate(selectors,new Color(.026f,.037f,.062f));RosterUiElements.Size(selectors,-1,240);
        ui.Scroll("AltarSelectorScroll",selectors,out var altarChoices);
        ui.Text("AltarHeading",altarChoices,T("choose"),ui.FontSize-2,true);
        for(int i=0;i<3;i++){int index=i;altars[i]=ui.Button("SummonAltar_"+i,altarChoices,AltarName((SummonTier)i),()=>Select(prefs.equipment,(SummonTier)index));}
        ui.Button("SummonAlbum",selectors,T("album"),owner.OpenSummonAlbum);
        visual=RosterUiElements.Rect("AltarVisual",body);RosterUiElements.Size(visual,-1,0,1);
        var backdrop=visual.gameObject.AddComponent<RawImage>();backdrop.texture=Resources.Load<Texture2D>("UI/NexusManhwaBackdrop-v1");backdrop.color=new Color(.34f,.41f,.58f,.5f);backdrop.raycastTarget=false;
        var portalRect=RosterUiElements.Rect("AltarPortal",visual);portalRect.anchorMin=new Vector2(.09f,.11f);portalRect.anchorMax=new Vector2(.91f,.88f);portalRect.offsetMin=portalRect.offsetMax=Vector2.zero;
        portal=portalRect.gameObject.AddComponent<SummonPortalGraphic>();portal.raycastTarget=false;portal.Stars=3;portal.HeroId="altar-display";portal.ResetReveal();
        var icon=RosterUiElements.Rect("AltarInsignia",visual);icon.anchorMin=new Vector2(.37f,.34f);icon.anchorMax=new Vector2(.63f,.67f);icon.offsetMin=icon.offsetMax=Vector2.zero;
        var heroIcon=RosterUiElements.Rect("Hero",icon);RosterUiElements.Stretch(heroIcon);
        heroInsignia=heroIcon.gameObject.AddComponent<SummonSilhouetteGraphic>();heroInsignia.raycastTarget=false;heroInsignia.color=new Color(.61f,.74f,.88f,.72f);
        var equipmentIcon=RosterUiElements.Rect("Equipment",icon);RosterUiElements.Stretch(equipmentIcon);
        equipmentInsignia=equipmentIcon.gameObject.AddComponent<ItemIconGraphic>();equipmentInsignia.raycastTarget=false;
        eyebrow=ui.Text("AltarEyebrow",visual,T("heroes"),ui.FontSize-2,true);Anchor(eyebrow.rectTransform,.05f,.9f,.95f,.98f);eyebrow.alignment=TextAnchor.MiddleCenter;
        range=ui.Text("AltarRange",visual,"",ui.FontSize,true);Anchor(range.rectTransform,.04f,.01f,.96f,.19f);range.alignment=TextAnchor.MiddleCenter;
        information=ui.Stack("AltarInformation",body,false,20);ui.Plate(information,new Color(.022f,.033f,.055f));RosterUiElements.Size(information,-1,440);
        var infoScroll=ui.Scroll("AltarInfoScroll",information,out var info);
        title=ui.Text("AltarTitle",info,"",ui.FontSize+13,true);
        description=ui.Text("AltarDescription",info,"",ui.FontSize);
        pity=ui.Text("AltarPity",info,"",ui.FontSize,true);
        capacity=ui.Text("SummonCapacity",info,"",ui.FontSize-2);
        ui.Button("SummonResolveCapacity",info,T("resolve"),()=>owner.NavigationUI.Show(prefs.equipment?NexusPage.Equipment:NexusPage.Nexus));
        notice=ui.Text("AltarNotice",info,"",ui.FontSize-2);
        footer=ui.Stack("SummonFooter",layout,true);ui.RowSize(footer);footer.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        saldo=ui.Text("SummonBalance",footer,"",ui.FontSize);RosterUiElements.Size(saldo.transform,-1,0,1);
        one=ui.Button("SummonPullOne",footer,"",()=>Request(1),310);
        ten=ui.Button("SummonPullTen",footer,"",()=>Request(10),330);
        foreach(var text in GetComponentsInChildren<Text>(true))if(text.transform.parent.GetComponent<Button>()!=null)captions[text.transform.parent.name]=text;
        initialized=true;GameText.Changed+=OnLanguageChanged;PlayerAccessibility.Changed+=RebuildLayoutNow;Refresh();
    }
    public static string AltarName(SummonTier tier)=>GameText.Get("summon.archive.tier."+(int)tier);
    public void Select(bool equipment,SummonTier tier)
    {
        if(owner.SummonPresentationBusy)return;
        if(equipment&&owner.NavigationUI!=null&&!owner.NavigationUI.RequireTutorialAction("ItemSummon"))return;
        prefs.equipment=equipment;if(!equipment)prefs.altar=(int)tier;Persist();owner.SetAltarMode(equipment);Refresh();
    }
    public void SetVisible(bool visible)
    {gameObject.SetActive(visible);if(visible)Refresh();else CloseModal();}
    public void Refresh()
    {
        if(!initialized)return;var save=GameSaveService.Current;
        RefreshLabels();
        heroesTab.GetComponent<Image>().color=!prefs.equipment?new Color(.13f,.23f,.31f):ui.Ink;
        itemsTab.GetComponent<Image>().color=prefs.equipment?new Color(.13f,.23f,.31f):ui.Ink;
        for(int i=0;i<3;i++){bool selected=i==(prefs.equipment?0:prefs.altar);altars[i].gameObject.SetActive(!prefs.equipment||i==0);captions["SummonAltar_"+i].text=(selected?"✓ ":"")+(prefs.equipment?T("arsenal"):AltarName((SummonTier)i));altars[i].GetComponent<Image>().color=selected?new Color(.12f,.22f,.31f):ui.Ink;}
        Color accent=prefs.equipment?new Color(.79f,.63f,.34f):prefs.altar==2?new Color(.73f,.6f,.92f):ui.Accent;
        portal.color=accent;portal.Stars=prefs.equipment?3:prefs.altar+2;portal.Reduced=true;
        heroInsignia.gameObject.SetActive(!prefs.equipment);
        equipmentInsignia.gameObject.SetActive(prefs.equipment);
        if(prefs.equipment)equipmentInsignia.Configure(new ItemCollectionRow{kind=ItemCollectionKind.Weapon,family=(int)WeaponFamily.Sword},accent);
        title.text=prefs.equipment?T("arsenal"):AltarName(Tier);title.color=accent;
        eyebrow.text=T(prefs.equipment?"equipment":"heroes");
        description.text=T(prefs.equipment?"equipmentDescription":"description."+prefs.altar);
        int key=prefs.equipment?-1:prefs.altar*100+SummonTransparencyRules.PortalLevel(save);
        if(key!=rateKey){rateKey=key;baseRates=prefs.equipment?SummonSelectionProjection.EquipmentRates(false):SummonTransparencyRules.RarityCounts(Tier,SummonTransparencyRules.PortalLevel(save));}
        int[] rates=baseRates;
        int low=Array.FindIndex(rates,n=>n>0),high=Array.FindLastIndex(rates,n=>n>0);
        range.text=prefs.equipment?T("rankRange",GameText.Arg("from",((EquipmentRank)low).ToString()),GameText.Arg("to",((EquipmentRank)high).ToString())):T("starRange",GameText.Arg("from",low+1),GameText.Arg("to",high+1));
        int progress=prefs.equipment?save.equipmentPullsSinceEpic:owner.gacha.AdvancedPullsSinceLastLegendary;
        int threshold=prefs.equipment?EquipmentGachaRules.HighRankPity:owner.gacha.advancedPityThreshold;
        pity.text=!prefs.equipment&&Tier==SummonTier.Standard?T("commonGuarantee"):T(prefs.equipment?"itemPity":"heroPity",GameText.Arg("current",progress),GameText.Arg("target",threshold));
        capacity.text=prefs.equipment?T("familyArt"):T("capacity",GameText.Arg("count",NexusHousingRules.LivingCount(save)),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(save)));
        saldo.text=T("balance",GameText.Arg("gold",save.gold),GameText.Arg("gems",save.gems));
        BindAction(one,1);ten.gameObject.SetActive(SummonSelectionProjection.ValidQuantity(prefs.equipment,Tier,10));BindAction(ten,10);
        notice.text=SummonSelectionProjection.Unavailable(save,owner.gacha,prefs.equipment,Tier,1)??T("ready");
        notice.color=one.interactable?new Color(.64f,.75f,.81f):new Color(.98f,.73f,.49f);
        description.gameObject.SetActive(!prefs.hideSecondary);capacity.gameObject.SetActive(!prefs.hideSecondary);
    }
    void BindAction(Button button,int count)
    {
        int cost=SummonSelectionProjection.Cost(prefs.equipment,Tier,count);string currency=GameText.Get(SummonSelectionProjection.Gems(prefs.equipment,Tier)?"summon.repeat.gems":"summon.repeat.gold");
        button.GetComponentInChildren<Text>().text=T("pull",GameText.Arg("count",count),GameText.Arg("cost",cost),GameText.Arg("currency",currency));
        button.interactable=!owner.SummonPresentationBusy&&SummonSelectionProjection.Unavailable(GameSaveService.Current,owner.gacha,prefs.equipment,Tier,count)==null;
    }
    public void Request(int count)
    {
        if(owner.SummonPresentationBusy)return;string reason=SummonSelectionProjection.Unavailable(GameSaveService.Current,owner.gacha,prefs.equipment,Tier,count);
        if(reason!=null){notice.text=reason;return;}
        if(prefs.equipment)owner.EquipmentSummons.PullFromSelection(count);else owner.PullFromSelection(count,Tier);Refresh();
    }
    void Persist(){GameSaveService.Current.summonPresentation=prefs;GameSaveService.Save();}
    void RefreshLabels()
    {
        Caption("SummonHeroesTab","heroes");Caption("SummonItemsTab","equipment");Caption("SummonProbabilities","rates");Caption("SummonHistory","history");Caption("SummonPresentation","presentation");Caption("SummonAlbum","album");Caption("SummonResolveCapacity",prefs.equipment?"inventory":"resolve");
        var heading=FindNamed(transform,"AltarHeading");if(heading!=null)heading.GetComponent<Text>().text=T("choose");
    }
    void Caption(string name,string key){if(captions.TryGetValue(name,out var text))text.text=T(key);}
    static Transform FindNamed(Transform parent,string name)
    {foreach(Transform child in parent){if(child.name==name)return child;var found=FindNamed(child,name);if(found!=null)return found;}return null;}
    void OnLanguageChanged()
    {
        Refresh();if(modal==null)return;string name=modal.name;
        float position=modal.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition;
        if(name=="SummonRatesDialog")OpenRates();else if(name=="SummonHistoryDialog")ShowHistory(historyAll);else OpenPresentation();
        Canvas.ForceUpdateCanvases();modal.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition=position;
    }
    void LateUpdate(){if(initialized&&Mathf.Abs(layout.rect.width-lastWidth)>2){lastWidth=layout.rect.width;RebuildLayoutNow();}}
    public void RebuildLayoutNow()
    {
        if(!initialized)return;ui=new RosterUiElements(ui.Font,canvas);Canvas.ForceUpdateCanvases();
        bool narrow=layout.rect.width<1450;RosterUiElements.Size(body.Find("AltarSelector"),-1,narrow?190:240);RosterUiElements.Size(information,-1,narrow?390:440);
        foreach(var text in GetComponentsInChildren<Text>(true))
        {text.fontSize=ui.FontSize+(text==title?13:text==eyebrow||text==notice||text==capacity?-2:0);if(text.transform.parent.GetComponent<LayoutGroup>()!=null&&text.GetComponent<SummonTextLayout>()==null)text.gameObject.AddComponent<SummonTextLayout>();}
        foreach(var button in GetComponentsInChildren<Button>(true)) {var e=button.GetComponent<LayoutElement>();if(e!=null)e.minHeight=e.preferredHeight=ui.Target;var sizer=button.GetComponent<RosterButtonLabelSizer>();if(sizer!=null)sizer.VerticalInset=24;}
        Refresh();
        // Final widths must precede wrapping-height measurement after a canvas resize.
        LayoutRebuilder.ForceRebuildLayoutImmediate(layout);LayoutRebuilder.ForceRebuildLayoutImmediate(layout);
        if(modal!=null){var panel=modal.transform.Find("SummonDialogPanel") as RectTransform;LayoutRebuilder.ForceRebuildLayoutImmediate(panel);LayoutRebuilder.ForceRebuildLayoutImmediate(panel);}
    }
    static void Anchor(RectTransform r,float x,float y,float x2,float y2){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x2,y2);r.offsetMin=r.offsetMax=Vector2.zero;}
    void OnDisable(){CloseModal();}
    void OnDestroy(){GameText.Changed-=OnLanguageChanged;PlayerAccessibility.Changed-=RebuildLayoutNow;CloseModal();}
}
