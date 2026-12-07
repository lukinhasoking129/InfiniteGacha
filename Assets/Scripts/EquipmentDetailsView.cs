using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// One retained presentation per existing facade; no router, inventory or timer.
public sealed partial class EquipmentDetailsView : MonoBehaviour
{
    RosterUiElements ui;
    EquipmentDetailsUI owner;
    EquipmentInstance source;
    EquipmentDetailsContext context;
    EquipmentDetailsPreferences prefs;
    EquipmentDetailsProjection projection;
    RectTransform safe, header, identity, identityFrame, visual, tabsRoot, body, footer;
    RectTransform identityArt, identityInfo;
    Text rankBadge, improvementBadge, permissionBadge;
    Text title, subtitle, location, warning, visualNote;
    Button close, options, sectionPicker, modelButton;
    ItemIconGraphic icon;
    EquipmentDistinctIcon distinct;
    RawImage modelImage;
    PreviewRenderer.PreviewHandle model;
    Quaternion modelRotation;
    readonly Dictionary<EquipmentDetailsSection,ScrollRect> pages=new Dictionary<EquipmentDetailsSection,ScrollRect>();
    readonly Dictionary<EquipmentDetailsSection,Button> tabs=new Dictionary<EquipmentDetailsSection,Button>();
    GameObject dialog;
    GameObject priorFocus;
    Vector2 lastSize;
    int lastFont;
    bool lastTouch;
    float lastCanvasScale;
    string presentationStamp;
    public EquipmentDetailsSection Section {get;private set;}
    public EquipmentDetailsProjection Projection=>projection;
    public bool ModelVisible=>model!=null;
    public ScrollRect CurrentScroll=>pages.TryGetValue(Section,out var page)?page:null;
    public static string T(string id,params TextArgument[] args)=>GameText.Get("gear111."+id,args);
    public void Initialize(EquipmentDetailsUI facade,Font font)
    {
        owner=facade;ui=new RosterUiElements(font,GetComponentInParent<Canvas>().rootCanvas);
        gameObject.AddComponent<SummonUiScope>();
        var area=RosterUiElements.Rect("EquipmentOsSafeArea",transform);RosterUiElements.Stretch(area);area.gameObject.AddComponent<SafeAreaInset>();
        safe=RosterUiElements.Rect("EquipmentSafeArea",area);RosterUiElements.Stretch(safe,24);
        header=ui.Stack("EquipmentHeader",safe,true);title=ui.Text("Name",header,"",32,true);RosterUiElements.Size(title.transform,-1,-1,1);
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        options=ui.Button("EquipmentVisualization",header,T("view"),OpenPreferences,195);
        close=ui.Button("Close",header,T("close"),owner.Hide,150);
        var identityScroll=ui.Scroll("EquipmentIdentityScroll",safe,out identity);identityFrame=(RectTransform)identityScroll.transform;identity.name="EquipmentIdentity";
        identity.GetComponent<VerticalLayoutGroup>().enabled=false;identity.GetComponent<ContentSizeFitter>().enabled=false;
        ui.Plate(identity,new Color(.027f,.039f,.064f));
        identityArt=ui.Stack("EquipmentIdentityArt",identity,false,14);identityInfo=ui.Stack("EquipmentIdentityInfo",identity,false,14);
        visual=RosterUiElements.Rect("EquipmentVisual",identityArt);RosterUiElements.Size(visual,390);
        icon=visual.gameObject.AddComponent<ItemIconGraphic>();icon.raycastTarget=false;
        var special=RosterUiElements.Rect("EquipmentDistinctTypeIcon",visual);RosterUiElements.Stretch(special);distinct=special.gameObject.AddComponent<EquipmentDistinctIcon>();distinct.raycastTarget=false;
        var raw=RosterUiElements.Rect("EquipmentLiveModel",visual);RosterUiElements.Stretch(raw);modelImage=raw.gameObject.AddComponent<RawImage>();modelImage.raycastTarget=true;raw.gameObject.AddComponent<EquipmentModelDrag>().Rotate=RotateModel;raw.gameObject.SetActive(false);
        var aspect=raw.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        var artActions=ActionRow(identityArt,"EquipmentArtActions");
        modelButton=ui.Button("EquipmentView3D",artActions,T("view3D"),ToggleModel,180);
        visualNote=ui.Button("EquipmentVisualInfo",identityArt,T("illustrationShort"),()=>ExplainVisual()).GetComponentInChildren<Text>();
        subtitle=ui.Text("EquipmentIdentityTags",identityInfo,"");
        var badges=ui.Stack("EquipmentRankBadges",identityInfo,true);
        rankBadge=Badge(badges,"EquipmentRankBadge");improvementBadge=Badge(badges,"EquipmentImprovementBadge");
        permissionBadge=ui.Text("EquipmentReadOnlyBadge",identityInfo,"",0,true);permissionBadge.color=new Color(.98f,.79f,.47f);
        location=ui.Text("EquipmentLocation",identityInfo,"");
        tabsRoot=ui.Stack("EquipmentSections",safe,true);
        foreach(EquipmentDetailsSection section in Enum.GetValues(typeof(EquipmentDetailsSection)))
        {var selected=section;tabs.Add(section,ui.Button("EquipmentTab"+section,tabsRoot,T("section."+section),()=>SelectSection(selected)));}
        sectionPicker=ui.Button("EquipmentSectionPicker",tabsRoot,"",OpenSections);
        body=RosterUiElements.Rect("EquipmentSectionBody",safe);
        footer=ui.Stack("EquipmentFooter",safe,true);warning=ui.Text("EquipmentPermissionNotice",footer,"");
        GameText.Changed+=LanguageChanged;PlayerAccessibility.Changed+=LanguageChanged;
    }
    public void Show(EquipmentInstance item,EquipmentDetailsContext origin)
    {
        bool same=source!=null&&source.instanceId==item.instanceId;
        if(!same)identity.anchoredPosition=Vector2.zero;
        ReleaseModel();CloseDialog();source=item;context=origin??new EquipmentDetailsContext();prefs=EquipmentDetailsPreferences.Read();
        priorFocus=EventSystem.current?.currentSelectedGameObject;
        projection=new EquipmentDetailsProjection(GameSaveService.Current,source,context.readOnly);
        string stamp=JsonUtility.ToJson(projection.Item)+LocationText()+projection.ReadOnly+(GameSaveService.Current.activeMission!=null)+JsonUtility.ToJson(prefs)+context.heroId+context.slot+GameText.Locale+PlayerAccessibility.FontPercent;
        RefreshIdentity();if(stamp!=presentationStamp)foreach(var p in pages)Fill(p.Key,p.Value.content);presentationStamp=stamp;
        SelectSection(same?Section:EquipmentDetailsSection.Overview);EventSystem.current?.SetSelectedGameObject(close.gameObject);
    }
    void RefreshIdentity()
    {
        var item=projection.Item;
        title.text=GameText.LocalizeLiteral(item.displayName);title.color=Color.white;
        subtitle.text=T(item.kind==EquipmentKind.Weapon?"category.weapon":"category.armor")+" · "+projection.Type+"\n"+T("familyLabel",GameText.Arg("value",projection.Family));
        rankBadge.text=T("rank",GameText.Arg("value",item.RankLabel));improvementBadge.text=T("improvement",GameText.Arg("value",item.enhancementLevel));
        rankBadge.transform.parent.GetComponent<Image>().color=Color.Lerp(new Color(.05f,.07f,.10f),EquipmentAppearanceView.RankColor(item.rank),.25f);
        permissionBadge.text=projection.ReadOnly?T("readOnlyShort"):"";permissionBadge.gameObject.SetActive(projection.ReadOnly);
        icon.Configure(projection.Row,EquipmentAppearanceView.RankColor(item.rank));
        bool specialized=item.kind==EquipmentKind.Weapon&&EquipmentDistinctIcon.Supports(item.weapon);
        distinct.gameObject.SetActive(specialized);icon.enabled=!specialized;distinct.Configure(item.weapon);
        location.text=LocationText();warning.text=projection.Row.retained?T("retained"):"";
        if(item.durability<=0||item.kind==EquipmentKind.Weapon&&item.sharpness<35||item.rust>=40)warning.text+=(warning.text.Length>0?"\n":"")+projection.Condition;
        warning.color=new Color(.98f,.79f,.47f);
        modelButton.interactable=item.kind==EquipmentKind.Weapon&&MeshyWeaponPresentation.Supports(item.weapon)&&PreviewRenderer.Instance!=null;
    }
    string LocationText()
    {
        var row=projection.Row;var item=projection.Item;
        string result=row.retained?T("retained"):row.equipped?T("bearer",GameText.Arg("name",row.ownerName),GameText.Arg("slot",GameText.Get("items92.slot."+row.slotLabel))):T("arsenal");
        if(row.team>=0)result+="\n"+TeamPreparationProjection.TeamName(GameSaveService.Current,row.team);
        if(!string.IsNullOrEmpty(item.personalHeroId))result+="\n"+T("bond",GameText.Arg("name",GameSaveService.Current.heroes?.Find(h=>h!=null&&h.instanceId==item.personalHeroId)?.displayName??T("unknownOwner")));
        return result;
    }
    public void SelectSection(EquipmentDetailsSection section)
    {
        Section=section;if(section!=EquipmentDetailsSection.Overview)ReleaseModel();
        if(!pages.ContainsKey(section)){var page=ui.Scroll("EquipmentPage"+section,body,out var rows);RosterUiElements.Stretch((RectTransform)page.transform);pages.Add(section,page);Fill(section,rows);}
        foreach(var p in pages)p.Value.gameObject.SetActive(p.Key==section);
        foreach(var tab in tabs){tab.Value.GetComponent<Image>().color=tab.Key==section?new Color(.10f,.26f,.32f):new Color(.035f,.052f,.084f);tab.Value.GetComponentInChildren<Text>().text=(tab.Key==section?"› ":"")+T("shortSection."+tab.Key);}
        sectionPicker.GetComponentInChildren<Text>().text=T("section."+section)+" ▾";Layout();
    }
    public void Layout()
    {
        LayoutRefinement();
    }
    static void Place(RectTransform r,float x,float y,float w,float h){r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(Mathf.Max(1,w),Mathf.Max(1,h));}
    void LateUpdate(){if(projection!=null&&(safe.rect.size!=lastSize||lastFont!=PlayerAccessibility.FontPercent||lastTouch!=GameInput.TouchMode||Mathf.Abs(lastCanvasScale-GetComponentInParent<Canvas>().rootCanvas.scaleFactor)>.001f))Layout();}
    void LanguageChanged(){if(source==null||!gameObject.activeInHierarchy)return;close.GetComponentInChildren<Text>().text=T("close");options.GetComponentInChildren<Text>().text=T("view");RefreshIdentity();modelButton.GetComponentInChildren<Text>().text=T(ModelVisible?"backToIllustration":"view3D");visualNote.text=T(ModelVisible?(MeshyWeaponPresentation.IsExact(projection.Item.weapon)?"specificModelShort":"familyModelShort"):"illustrationShort");foreach(var p in pages)Fill(p.Key,p.Value.content);SelectSection(Section);}
    public bool Back(){if(dialog!=null){CloseDialog();return true;}if(ModelVisible){ReleaseModel();return true;}return false;}
    public void Closed(){ReleaseModel();CloseDialog();context?.onReturn?.Invoke();if(priorFocus!=null&&priorFocus.activeInHierarchy)EventSystem.current?.SetSelectedGameObject(priorFocus);}
    void OnDisable(){ReleaseModel();CloseDialog();}
    void OnDestroy(){GameText.Changed-=LanguageChanged;PlayerAccessibility.Changed-=LanguageChanged;ReleaseModel();}
    static void Clear(Transform rows){foreach(Transform child in rows){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
    Text Line(Transform rows,string id,string value,bool bold=false){return ui.Text(id,rows,value,0,bold);}
    RectTransform Card(Transform rows,string id,string heading)
    {var card=ui.Stack(id,rows,false,16);RosterUiElements.Size(card,-1,0,1).minWidth=0;ui.Plate(card,new Color(.038f,.052f,.079f));Line(card,id+"Heading",heading,true).color=ui.Accent;return card;}
    void Value(Transform rows,string id,string value){var row=ActionRow(rows,"EquipmentValue"+id);var label=Line(row,"Label",T(id));RosterUiElements.Size(label.transform,-1,-1,1);var number=Line(row,"Value",value,true);number.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(number.transform,-1,270);}
}
