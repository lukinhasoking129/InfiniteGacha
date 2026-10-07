using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Selection only. Awards/currency/RNG remain owned by the existing two flows.
public sealed partial class SummonHubView : MonoBehaviour
{
    GachaUI owner;
    Canvas canvas;
    RosterUiElements ui;
    SummonPresentationPreferences prefs;
    RectTransform layout,body,visual,information,footer,selectors,progressTrack;
    Text title,description,saldo,pity,capacity,notice,range,eyebrow,guaranteeTitle,guaranteeHint,artNote,oneStatus,tenStatus;
    Button heroesTab,itemsTab,one,ten,resolve;
    readonly Button[] altars=new Button[3];
    readonly Dictionary<string,Text> captions=new Dictionary<string,Text>();
    readonly Dictionary<Text,int> typeSizes=new Dictionary<Text,int>();
    SummonBannerArt banner;
    GameObject equipmentShowcase;
    Image progressFill;
    GameObject modal;
    bool initialized;
    float lastWidth;
    int rateKey=int.MinValue;
    int[] baseRates;
    public SummonPresentationPreferences Preferences=>prefs;
    public bool Equipment=>prefs.equipment;
    public SummonTier Tier=>(SummonTier)prefs.altar;
    public static string T(string key,params TextArgument[] args)=>GameText.Get("summon93."+key,args);
    public static string P(string key,params TextArgument[] args)=>GameText.Get("summon94."+key,args);
    public static string AltarName(SummonTier tier)=>GameText.Get("summon.archive.tier."+(int)tier);
    public void Initialize(GachaUI target,Canvas targetCanvas)
    {
        owner=target;canvas=targetCanvas;ui=new RosterUiElements(target.gemsText.font,canvas);
        prefs=SummonPresentationPreferences.Read(GameSaveService.Current);
        gameObject.AddComponent<SummonUiScope>();BuildSelection();
        foreach(var text in GetComponentsInChildren<Text>(true))if(text.transform.parent.GetComponent<Button>()!=null)captions[text.transform.parent.name]=text;
        initialized=true;GameText.Changed+=OnLanguageChanged;PlayerAccessibility.Changed+=RebuildLayoutNow;RebuildLayoutNow();
    }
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
        if(!initialized)return;var save=GameSaveService.Current;RefreshLabels();
        StyleChoice(heroesTab,!prefs.equipment);StyleChoice(itemsTab,prefs.equipment);
        selectors.gameObject.SetActive(!prefs.equipment);
        for(int i=0;i<3;i++){bool selected=i==prefs.altar;captions["SummonAltar_"+i].text=(selected?"✓ ":"")+P("altar."+i);StyleChoice(altars[i],selected);}
        Color accent=Accent;
        banner.gameObject.SetActive(!prefs.equipment);banner.SetTier(prefs.altar);equipmentShowcase.SetActive(prefs.equipment);
        title.text=prefs.equipment?T("arsenal"):P("title."+prefs.altar);title.color=new Color(.97f,.95f,.9f);
        eyebrow.text=P(prefs.equipment?"equipmentLabel":"heroLabel");eyebrow.color=accent;
        description.text=P(prefs.equipment?"equipmentTagline":"tagline."+prefs.altar);
        artNote.text=P(prefs.equipment?"equipmentArt":"heroArt");
        int key=prefs.equipment?-1:prefs.altar*100+SummonTransparencyRules.PortalLevel(save);
        if(key!=rateKey){rateKey=key;baseRates=prefs.equipment?SummonSelectionProjection.EquipmentRates(false):SummonTransparencyRules.RarityCounts(Tier,SummonTransparencyRules.PortalLevel(save));}
        int low=Array.FindIndex(baseRates,n=>n>0),high=Array.FindLastIndex(baseRates,n=>n>0);
        range.text=P(prefs.equipment?"ranks":"stars",GameText.Arg("from",prefs.equipment?((EquipmentRank)low).ToString():(low+1).ToString()),GameText.Arg("to",prefs.equipment?((EquipmentRank)high).ToString():(high+1).ToString()));
        int current=prefs.equipment?save.equipmentPullsSinceEpic:owner.gacha.AdvancedPullsSinceLastLegendary;
        int target=prefs.equipment?EquipmentGachaRules.HighRankPity:owner.gacha.advancedPityThreshold;
        bool common=!prefs.equipment&&Tier==SummonTier.Standard;
        guaranteeTitle.text=P(common?"batchGuarantee":"guarantee");
        pity.text=common?P("commonReward"):current+" / "+target;pity.color=accent;
        guaranteeHint.text=P(common?"commonHint":prefs.equipment?"itemHint":"heroHint");
        progressTrack.gameObject.SetActive(!common);
        progressFill.color=accent;progressFill.rectTransform.anchorMax=new Vector2(Mathf.Clamp01((float)current/Mathf.Max(1,target)),1);
        capacity.text=prefs.equipment?P("equipmentCapacity"):P("housing",GameText.Arg("count",NexusHousingRules.LivingCount(save)),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(save)));
        saldo.text=T("balance",GameText.Arg("gold",save.gold),GameText.Arg("gems",save.gems));
        bool multiple=SummonSelectionProjection.ValidQuantity(prefs.equipment,Tier,10);
        ten.transform.parent.gameObject.SetActive(multiple);BindAction(one,oneStatus,1);BindAction(ten,tenStatus,10);
        description.gameObject.SetActive(!prefs.hideSecondary);
        notice.text="";notice.gameObject.SetActive(false);
    }
    void BindAction(Button button,Text status,int count)
    {
        bool gems=SummonSelectionProjection.Gems(prefs.equipment,Tier);
        string currency=GameText.Get(gems?"summon.repeat.gems":"summon.repeat.gold");
        button.GetComponentInChildren<Text>().text=P("pull",GameText.Arg("count",count),GameText.Arg("cost",SummonSelectionProjection.Cost(prefs.equipment,Tier,count)),GameText.Arg("currency",currency));
        button.interactable=!owner.SummonPresentationBusy&&SummonSelectionProjection.Unavailable(GameSaveService.Current,owner.gacha,prefs.equipment,Tier,count)==null;
        status.text=SummonHubStatus.Short(GameSaveService.Current,owner.gacha,prefs.equipment,Tier,count);
        status.color=button.interactable?new Color(.73f,.8f,.82f):new Color(.96f,.72f,.49f);
        StyleAction(button,count==10||!SummonSelectionProjection.ValidQuantity(prefs.equipment,Tier,10),gems);
    }
    public void Request(int count)
    {
        if(owner.SummonPresentationBusy)return;string reason=SummonSelectionProjection.Unavailable(GameSaveService.Current,owner.gacha,prefs.equipment,Tier,count);
        if(reason!=null){notice.text=reason;notice.gameObject.SetActive(true);return;}
        if(prefs.equipment)owner.EquipmentSummons.PullFromSelection(count);else owner.PullFromSelection(count,Tier);Refresh();
    }
    void Persist(){GameSaveService.Current.summonPresentation=prefs;GameSaveService.Save();}
    void RefreshLabels()
    {
        Caption("SummonHeroesTab","heroes");Caption("SummonItemsTab","equipment");Caption("SummonProbabilities","rates");Caption("SummonHistory","history");Caption("SummonPresentation","presentation");Caption("SummonAlbum","album");Caption("SummonResolveCapacity",prefs.equipment?"inventory":"resolve");Caption("SummonAltarDetails","altarDetails",true);
    }
    void Caption(string name,string key,bool polish=false){if(captions.TryGetValue(name,out var text))text.text=polish?P(key):T(key);}
    static Transform FindNamed(Transform parent,string name)
    {foreach(Transform child in parent){if(child.name==name)return child;var found=FindNamed(child,name);if(found!=null)return found;}return null;}
    void OnLanguageChanged()
    {
        Refresh();if(modal==null)return;string name=modal.name;
        float position=modal.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition;
        if(name=="SummonRatesDialog")OpenRates();else if(name=="SummonHistoryDialog")ShowHistory(historyAll);else if(name=="SummonAltarDetailsDialog")OpenAltarDetails();else OpenPresentation();
        Canvas.ForceUpdateCanvases();modal.GetComponentInChildren<ScrollRect>().verticalNormalizedPosition=position;
    }
    void LateUpdate(){if(initialized&&Mathf.Abs(layout.rect.width-lastWidth)>2){lastWidth=layout.rect.width;RebuildLayoutNow();}}
    static void Anchor(RectTransform r,float x,float y,float x2,float y2){r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x2,y2);r.offsetMin=r.offsetMax=Vector2.zero;}
    void OnDisable(){CloseModal();}
    void OnDestroy(){GameText.Changed-=OnLanguageChanged;PlayerAccessibility.Changed-=RebuildLayoutNow;CloseModal();}
}
