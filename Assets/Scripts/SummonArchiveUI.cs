using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class SummonArchiveUI : MonoBehaviour
{
    Canvas canvas; GachaSystem gacha;
    GameObject toolbar,modal;
    Text banner;
    RectTransform rows;
    int category, starFilter;
    string filter="";
    public void Initialize(Canvas target,GachaSystem rules)
    {
        canvas=target;gacha=rules;
        toolbar=SummonUiElements.Rect("SummonUtilities",canvas.transform,new Vector2(.055f,.637f),new Vector2(.945f,.705f)).gameObject;
        banner=SummonUiElements.Label("Banner",toolbar.transform,new Vector2(0,0),new Vector2(.51f,1),"",18);
        SummonUiElements.Button("Probabilities",toolbar.transform,new Vector2(.52f,0),new Vector2(.68f,1),GameText.Get("summon.archive.rates"),ShowRates);
        SummonUiElements.Button("History",toolbar.transform,new Vector2(.69f,0),new Vector2(.84f,1),GameText.Get("summon.archive.history"),ShowHistory);
        SummonUiElements.Button("Album",toolbar.transform,new Vector2(.85f,0),Vector2.one,GameText.Get("summon.archive.album"),ShowAlbum);
        toolbar.SetActive(false);
    }
    public void SetVisible(bool visible)
    {
        if(toolbar==null)return;
        toolbar.SetActive(visible);
        if(!visible)Close();
        else RefreshBanner();
    }
    void RefreshBanner()
    {
        SummonBannerDefinition value=SummonBannerRules.Current(GameSaveService.Current);
        banner.text=GameText.Get(WorldIdentityRules.IsGenerated(GameSaveService.Current)?"world.banner":"summon.archive.banner",GameText.Arg("name",value.name),GameText.Arg("stars",value.stars),
            GameText.Arg("chance",value.percentWithinRarity),GameText.Arg("pity",gacha.AdvancedPullsSinceLastLegendary));
    }
    RectTransform Open(string title)
    {
        Close();modal=SummonUiElements.Modal("SummonArchive",canvas);
        RectTransform safe=SummonUiElements.Rect("SafeContent",modal.transform,Vector2.zero,Vector2.one);
        safe.gameObject.AddComponent<SafeAreaInset>();
        SummonUiElements.Label("Heading",safe,new Vector2(.05f,.86f),new Vector2(.76f,.97f),title,32);
        SummonUiElements.Button("Close",safe,new Vector2(.79f,.87f),new Vector2(.95f,.96f),GameText.Get("summon.ceremony.done"),Close);
        return safe;
    }
    public void Close(){if(modal!=null){modal.SetActive(false);Destroy(modal);modal=null;}}
    public void ShowRates()
    {
        RectTransform safe=Open(GameText.Get("summon.archive.rates"));
        GameSaveData save=GameSaveService.Current;
        int level=SummonTransparencyRules.PortalLevel(save);
        SummonUiElements.Label("Pity",safe,new Vector2(.06f,.74f),new Vector2(.94f,.83f),
            GameText.Get("summon.archive.pity",GameText.Arg("pity",gacha.AdvancedPullsSinceLastLegendary),GameText.Arg("level",level)),24);
        for(int t=0;t<3;t++)
        {
            var tier=(SummonTier)t;
            int[] rates=SummonTransparencyRules.RarityCounts(tier,level,SummonTransparencyRules.NextIsGuaranteed(gacha,tier));
            string label=GameText.Get("summon.archive.tier."+t)+"\n\n";
            for(int r=0;r<5;r++)label+=(r+1)+"★   "+(rates[r]/100f).ToString("0.00",CultureInfo.InvariantCulture)+"%\n";
            label+="\n"+GameText.Get("summon.archive.magic",GameText.Arg("chance",ProceduralHeroGenerator.MagicChancePerTenThousand(tier)/100f));
            SummonUiElements.Label("Rates"+t,safe,new Vector2(.05f+t*.30f,.27f),new Vector2(.33f+t*.30f,.72f),label,26);
        }
        string conditions=GameText.Get("summon.archive.conditions");
        if(WorldIdentityRules.IsGenerated(GameSaveService.Current)) conditions+="\n"+GameText.Get("world.banner.eligibility");
        SummonUiElements.Label("Conditions",safe,new Vector2(.07f,.06f),new Vector2(.93f,.23f),conditions,20);
    }
    void MakeRows(Transform safe,float top)
    {
        RectTransform area=SummonUiElements.Rect("ArchiveList",safe,new Vector2(.055f,.07f),new Vector2(.945f,top));
        var scroll=area.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.vertical=true;
        scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=40;
        RectTransform viewport=SummonUiElements.Rect("Viewport",area,Vector2.zero,Vector2.one);
        viewport.gameObject.AddComponent<RectMask2D>();viewport.gameObject.AddComponent<Image>().color=new Color(.025f,.04f,.065f);
        rows=SummonUiElements.Rect("Rows",viewport,new Vector2(0,1),Vector2.one);rows.pivot=new Vector2(.5f,1);
        var layout=rows.gameObject.AddComponent<VerticalLayoutGroup>();layout.spacing=8;
        layout.padding=new RectOffset(12,12,12,12);layout.childControlHeight=layout.childControlWidth=true;
        layout.childForceExpandHeight=false;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport=viewport;scroll.content=rows;
    }
    Image Row(string name,string text,Color color)
    {
        Image plate=SummonUiElements.Plate(name,rows,Vector2.zero,Vector2.one,new Color(.035f,.06f,.09f));
        plate.gameObject.AddComponent<LayoutElement>().preferredHeight=76;
        Text label=SummonUiElements.Label("Entry",plate.transform,new Vector2(.025f,.04f),new Vector2(.975f,.96f),text,20);
        label.alignment=TextAnchor.MiddleLeft;label.color=Color.Lerp(color,new Color(.94f,.96f,.99f),.35f);
        return plate;
    }
    public void ShowHistory()
    {
        RectTransform safe=Open(GameText.Get("summon.archive.history"));MakeRows(safe,.81f);
        var history=GameSaveService.Current.summonHistory;
        if(history.Count==0)Row("Empty",GameText.Get("summon.archive.empty"),Color.white);
        for(int i=history.Count-1;i>=0;i--)
        {
            SummonHistoryEntry h=history[i];
            Row("Pull"+h.sequence,"#"+h.sequence+"  •  "+h.name+"  "+new string('★',h.stars)+"  •  "+
                GameText.Get("summon.archive.tier."+(int)h.tier)+"\n"+GameText.LocalizeLiteral(h.className)+"  •  "+h.origin+
                (string.IsNullOrEmpty(h.relationshipCircleId)?"":"  •  "+GameText.Get("summon.ceremony.linked")),ResultSlot.RarityColor(h.stars));
        }
    }
    void OnDestroy(){Close();if(toolbar!=null)Destroy(toolbar);}
}
