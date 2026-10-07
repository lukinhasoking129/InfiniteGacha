using UnityEngine;
using UnityEngine.UI;

public sealed partial class SummonHubView
{
    RectTransform artworkSlot;
    Color Accent=>prefs.equipment?new Color(.94f,.77f,.43f):prefs.altar==0?new Color(.87f,.67f,.42f):prefs.altar==1?new Color(.49f,.8f,.87f):new Color(.79f,.65f,.95f);
    Text Type(string name,Transform parent,string value,int offset=0,bool bold=false)
    {var text=ui.Text(name,parent,value,ui.FontSize+offset,bold);typeSizes[text]=offset;text.gameObject.AddComponent<SummonTextLayout>();return text;}
    void BuildSelection()
    {
        var safe=RosterUiElements.Rect("SummonSafeArea",transform);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        layout=ui.Stack("SummonLayout",safe,false,18);RosterUiElements.Stretch(layout);ui.Plate(layout,new Color(.015f,.022f,.041f,.98f));layout.GetComponent<VerticalLayoutGroup>().spacing=12;
        var toolbar=ui.Stack("SummonToolbar",layout,true);ui.RowSize(toolbar);toolbar.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        heroesTab=ui.Button("SummonHeroesTab",toolbar,T("heroes"),()=>Select(false,Tier),175);
        itemsTab=ui.Button("SummonItemsTab",toolbar,T("equipment"),()=>Select(true,Tier),225);
        var spacer=RosterUiElements.Rect("Space",toolbar);RosterUiElements.Size(spacer,-1,0,1);
        ui.Button("SummonAlbum",toolbar,T("album"),owner.OpenSummonAlbum,125);
        ui.Button("SummonProbabilities",toolbar,T("rates"),OpenRates,205);
        ui.Button("SummonHistory",toolbar,T("history"),OpenHistory,140);
        ui.Button("SummonPresentation",toolbar,T("presentation"),OpenPresentation,190);
        selectors=ui.Stack("AltarSelector",layout,true);ui.RowSize(selectors);
        for(int i=0;i<3;i++){int index=i;altars[i]=ui.Button("SummonAltar_"+i,selectors,P("altar."+i),()=>Select(false,(SummonTier)index));}
        body=RosterUiElements.Rect("SummonBody",layout);RosterUiElements.Size(body).flexibleHeight=1;body.gameObject.AddComponent<RectMask2D>();
        visual=RosterUiElements.Rect("AltarVisual",body);RosterUiElements.Stretch(visual);
        var backdrop=visual.gameObject.AddComponent<RawImage>();backdrop.texture=Resources.Load<Texture2D>("UI/NexusManhwaBackdrop-v1");backdrop.color=new Color(.3f,.34f,.45f,.45f);backdrop.raycastTarget=false;
        artworkSlot=RosterUiElements.Rect("HeroAltarArtworkSlot",visual);Anchor(artworkSlot,.38f,0,1,1);
        var artwork=RosterUiElements.Rect("HeroAltarIllustration",artworkSlot);RosterUiElements.Stretch(artwork);banner=artwork.gameObject.AddComponent<SummonBannerArt>();
        BuildEquipmentShowcase();
        var shade=RosterUiElements.Rect("BannerReadability",visual);RosterUiElements.Stretch(shade);Surface(shade,SummonSurfaceKind.BannerShade,Color.white);
        information=ui.Stack("AltarInformation",body,false,16);Anchor(information,0,.02f,.38f,.98f);
        var scroll=ui.Scroll("AltarInfoScroll",information,out var info);scroll.GetComponent<Image>().color=Color.clear;
        info.GetComponent<VerticalLayoutGroup>().spacing=8;info.GetComponent<VerticalLayoutGroup>().padding=new RectOffset(6,6,2,6);
        eyebrow=Type("AltarEyebrow",info,"",-3,true);
        title=Type("AltarTitle",info,"",19,true);
        description=Type("AltarDescription",info,"",0);description.color=new Color(.78f,.84f,.85f);
        range=Type("AltarRange",info,"",0,true);
        var guarantee=ui.Stack("GuaranteeCard",info,false,12);guarantee.GetComponent<VerticalLayoutGroup>().spacing=4;ui.Plate(guarantee,new Color(.035f,.052f,.077f,.93f));
        guaranteeTitle=Type("GuaranteeTitle",guarantee,"",-4,true);
        pity=Type("AltarPity",guarantee,"",7,true);
        progressTrack=RosterUiElements.Rect("GuaranteeProgressTrack",guarantee);RosterUiElements.Size(progressTrack,7);ui.Plate(progressTrack,new Color(.22f,.27f,.32f));
        var fill=RosterUiElements.Rect("GuaranteeProgress",progressTrack);RosterUiElements.Stretch(fill);progressFill=ui.Plate(fill);progressFill.raycastTarget=false;
        guaranteeHint=Type("GuaranteeHint",guarantee,"",-4);guaranteeHint.color=new Color(.75f,.81f,.83f);
        ui.Button("SummonAltarDetails",info,P("altarDetails"),OpenAltarDetails);
        footer=ui.Stack("SummonFooter",layout,false,10);ui.Plate(footer,new Color(.034f,.048f,.068f));footer.GetComponent<VerticalLayoutGroup>().spacing=8;
        var statusRow=ui.Stack("SummonStatusRow",footer,true);ui.RowSize(statusRow);statusRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        capacity=Type("SummonCapacity",statusRow,"",-2);RosterUiElements.Size(capacity.transform,-1,0,1);
        resolve=ui.Button("SummonResolveCapacity",statusRow,T("resolve"),()=>owner.NavigationUI.Show(prefs.equipment?NexusPage.Equipment:NexusPage.Nexus),330);
        var actions=ui.Stack("SummonActionRow",footer,true);actions.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var wallet=ui.Stack("SummonWallet",actions,false,4);RosterUiElements.Size(wallet,-1,0,1);
        saldo=Type("SummonBalance",wallet,"",0,true);
        // Flow-measured height: a percentage of the banner height clipped this notice in ultrawide.
        artNote=Type("AltarArtDisclosure",wallet,"",-4);artNote.color=new Color(.73f,.8f,.82f);
        notice=Type("AltarNotice",wallet,"",-3);notice.color=new Color(.98f,.73f,.49f);
        one=BuildPull(actions,"One",1,out oneStatus);ten=BuildPull(actions,"Ten",10,out tenStatus);
    }
    Button BuildPull(Transform parent,string name,int count,out Text status)
    {
        var column=ui.Stack("Pull"+name+"Column",parent,false);column.GetComponent<VerticalLayoutGroup>().spacing=4;RosterUiElements.Size(column,-1,370);
        var button=ui.Button(count==1?"SummonPullOne":"SummonPullTen",column,"",()=>Request(count));RosterUiElements.Size(button.transform,78);
        var label=button.GetComponentInChildren<Text>();label.rectTransform.offsetMin=new Vector2(55,10);label.rectTransform.offsetMax=new Vector2(-12,-10);
        button.GetComponent<RosterButtonLabelSizer>().HorizontalInset=67;
        var symbol=RosterUiElements.Rect("CurrencySymbol",button.transform);symbol.anchorMin=symbol.anchorMax=new Vector2(0,.5f);symbol.sizeDelta=new Vector2(30,30);symbol.anchoredPosition=new Vector2(30,0);Surface(symbol,SummonSurfaceKind.Coin,Color.white);
        var border=RosterUiElements.Rect("ActionEdge",button.transform);RosterUiElements.Stretch(border);Surface(border,SummonSurfaceKind.Action,Color.white);
        status=Type("Pull"+name+"Status",column,"",-3);status.alignment=TextAnchor.MiddleCenter;
        return button;
    }
    void BuildEquipmentShowcase()
    {
        var showcase=RosterUiElements.Rect("EquipmentAltarShowcase",visual);Anchor(showcase,.38f,.08f,.99f,.97f);equipmentShowcase=showcase.gameObject;
        EquipmentArt(showcase,"Bow",WeaponFamily.Bow,.01f,.24f,.39f,.87f);
        EquipmentArt(showcase,"Shield",WeaponFamily.Shield,.55f,.07f,.98f,.61f);
        EquipmentArt(showcase,"Axe",WeaponFamily.Axe,.55f,.39f,.95f,.94f);
        EquipmentArt(showcase,"Sword",WeaponFamily.Sword,.15f,.02f,.8f,.97f);
    }
    void EquipmentArt(Transform parent,string name,WeaponFamily family,float x,float y,float x2,float y2)
    {
        var rect=RosterUiElements.Rect("Showcase"+name,parent);Anchor(rect,x,y,x2,y2);var icon=rect.gameObject.AddComponent<ItemIconGraphic>();icon.raycastTarget=false;
        icon.Configure(new ItemCollectionRow{kind=ItemCollectionKind.Weapon,family=(int)family},new Color(.94f,.77f,.43f));
    }
    static SummonSurfaceGraphic Surface(RectTransform rect,SummonSurfaceKind kind,Color color)
    {var graphic=rect.gameObject.AddComponent<SummonSurfaceGraphic>();graphic.Kind=kind;graphic.color=color;graphic.raycastTarget=false;return graphic;}
    void StyleChoice(Button button,bool selected)
    {
        button.GetComponent<Image>().color=selected?new Color(.15f,.23f,.29f):new Color(.038f,.056f,.084f);
        var edge=button.transform.Find("SelectionEdge");if(edge==null){var rect=RosterUiElements.Rect("SelectionEdge",button.transform);RosterUiElements.Stretch(rect);edge=rect;Surface(rect,SummonSurfaceKind.Selection,Accent);}
        edge.GetComponent<SummonSurfaceGraphic>().color=Accent;edge.gameObject.SetActive(selected);
    }
    void StyleAction(Button button,bool prominent,bool gems)
    {
        bool enabled=button.interactable;button.GetComponent<Image>().color=enabled?(prominent?new Color(.95f,.9f,.76f):new Color(.13f,.21f,.27f)):new Color(.15f,.18f,.22f);
        button.GetComponentInChildren<Text>().color=enabled&&prominent?new Color(.08f,.11f,.15f):new Color(.92f,.93f,.93f);
        var colors=button.colors;colors.disabledColor=Color.white;button.colors=colors;
        var symbol=button.transform.Find("CurrencySymbol").GetComponent<SummonSurfaceGraphic>();symbol.Kind=gems?SummonSurfaceKind.Gem:SummonSurfaceKind.Coin;symbol.color=enabled&&prominent?new Color(.29f,.22f,.1f):Accent;symbol.SetVerticesDirty();
        button.transform.Find("ActionEdge").GetComponent<SummonSurfaceGraphic>().color=enabled?Accent:new Color(.36f,.4f,.45f);
    }
    public void RebuildLayoutNow()
    {
        if(!initialized)return;ui=new RosterUiElements(ui.Font,canvas);Canvas.ForceUpdateCanvases();
        information.anchorMax=new Vector2(layout.rect.width<1500?.43f:.38f,.98f);
        artworkSlot.anchorMin=new Vector2(information.anchorMax.x,0);
        foreach(var text in GetComponentsInChildren<Text>(true))
        {text.fontSize=ui.FontSize+(typeSizes.TryGetValue(text,out int offset)?offset:0);if(text.transform.parent.GetComponent<LayoutGroup>()!=null&&text.GetComponent<SummonTextLayout>()==null)text.gameObject.AddComponent<SummonTextLayout>();}
        foreach(var button in GetComponentsInChildren<Button>(true))
        {var e=button.GetComponent<LayoutElement>();if(e!=null)e.minHeight=e.preferredHeight=Mathf.Max(ui.Target,button==one||button==ten?78:50);var sizer=button.GetComponent<RosterButtonLabelSizer>();if(sizer!=null)sizer.VerticalInset=24;}
        Refresh();LayoutRebuilder.ForceRebuildLayoutImmediate(layout);LayoutRebuilder.ForceRebuildLayoutImmediate(layout);banner.RefreshCrop();
        if(modal!=null){var panel=modal.transform.Find("SummonDialogPanel") as RectTransform;LayoutRebuilder.ForceRebuildLayoutImmediate(panel);LayoutRebuilder.ForceRebuildLayoutImmediate(panel);}
    }
}
