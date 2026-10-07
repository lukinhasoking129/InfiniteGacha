using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Integrated items collection. No gameplay decisions, RNG or per-cell 3D previews.
public sealed partial class ItemInventoryView : MonoBehaviour
{
    RosterUiElements ui;
    Canvas canvas;
    ItemInventoryPreferences preferences;
    ItemCollectionPreferences Current=>preferences.materials?preferences.stock:preferences.equipment;
    readonly ItemCollectionQuery query=new ItemCollectionQuery();
    List<ItemCollectionRow> all=new List<ItemCollectionRow>();
    RectTransform layout,body,collection,content,summary,summaryRows,summaryActions,tags;
    ScrollRect scroll;
    InputField search;
    Text count,message,empty;
    Button equipmentTab,materialsTab,summaryButton,orderButton,clearButton,scopeButton;
    readonly List<Button> scopes=new List<Button>();
    ItemCollectionRow selected;
    bool initialized,applying,geometry,drawer,restoreScroll;
    float width,height,saveAt;
    bool lastTouch;
    float lastScale;
    GameObject modalRoot,drawerRoot;
    Action<EquipmentInstance> details;
    Action<HeroInstance> heroDetails;
    Action<string,string,EquipmentSlot> commitEquipment;
    Action<string,EquipmentSlot> commitUnequip;
    Action<string> route;
    public IReadOnlyList<ItemCollectionRow> Results=>query.Results;
    public ItemInventoryPreferences Preferences=>preferences;
    public ItemCollectionRow Selected=>selected;
    public ScrollRect CollectionScroll=>scroll;
    public int ActiveCellCount {get {int n=0;foreach(var cell in pool)if(cell.gameObject.activeSelf)n++;return n;}}
    public int PooledCellCount=>pool.Count;
    static string T(string key,params TextArgument[] args)=>GameText.Get("items92."+key,args);
    public void Initialize(Canvas target,Font font,Action<EquipmentInstance> openDetails,Action<HeroInstance> openHero,
        Action<string,string,EquipmentSlot> equip,Action<string,EquipmentSlot> unequip,Action<string> openRoute)
    {
        canvas=target;ui=new RosterUiElements(font,canvas);details=openDetails;heroDetails=openHero;
        commitEquipment=equip;commitUnequip=unequip;route=openRoute;
        preferences=GameSaveService.Current.itemInventoryPreferences??new ItemInventoryPreferences();preferences.Normalize();
        var safe=RosterUiElements.Rect("ItemSafeArea",transform);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        BuildChrome(safe);initialized=true;restoreScroll=true;lastTouch=GameInput.TouchMode;lastScale=canvas.scaleFactor;
        GameText.Changed+=Localize;PlayerAccessibility.Changed+=Accessibility;RefreshData();
    }
    public void RefreshData()
    {
        if(!initialized)return;
        all=preferences.materials?ItemInventoryProjection.Materials(GameSaveService.Current):ItemInventoryProjection.Equipment(GameSaveService.Current);
        if(selected!=null)selected=all.Find(r=>r.id==selected.id);
        Query(false);
    }
    public void SetMaterials(bool value)
    {
        if(!initialized||preferences.materials==value)return;
        Current.scroll=Mathf.Max(0,content.anchoredPosition.y);preferences.materials=value;selected=null;
        CloseModal();CloseDrawer();restoreScroll=true;RefreshData();SaveLater();
    }
    public void Select(ItemCollectionRow row)
    {
        if(row==null)return;selected=row;Current.selectedId=row.id;RefreshSummary();BindVisible();SaveLater();
        if(drawer&&drawerRoot==null)OpenDrawer();
    }
    public void SelectId(string id)
    {var row=all.Find(r=>r.id==id);if(row!=null)Select(row);}
    void Query(bool resetScroll)
    {
        query.Fill(all,Current);
        if(selected==null&&!string.IsNullOrEmpty(Current.selectedId))selected=all.Find(r=>r.id==Current.selectedId);
        // A filtered-out selection is cleared, never replaced by an unrelated recycled cell.
        if(selected!=null&&!query.Results.Exists(r=>r.id==selected.id)) {selected=null;Current.selectedId="";CloseDrawer();}
        applying=true;search.SetTextWithoutNotify(Current.filter.search);((Text)search.placeholder).text=T(preferences.materials?"materialSearch":"search");applying=false;
        count.text=T(preferences.materials?"materialCount":"equipmentCount",GameText.Arg("total",all.Count),GameText.Arg("found",query.Results.Count));
        orderButton.GetComponentInChildren<Text>().text=T("order."+Current.order)+(Current.descending?" ↓":" ↑");
        equipmentTab.GetComponent<Image>().color=preferences.materials?ui.Ink:new Color(.09f,.20f,.28f);
        materialsTab.GetComponent<Image>().color=preferences.materials?new Color(.09f,.20f,.28f):ui.Ink;
        for(int i=0;i<scopes.Count;i++)
        {scopes[i].gameObject.SetActive(!preferences.materials);scopes[i].GetComponent<Image>().color=(int)Current.filter.scope==i?new Color(.12f,.24f,.31f):ui.Ink;}
        empty.gameObject.SetActive(query.Results.Count==0);empty.text=T(all.Count==0?"empty":"noMatch");
        scopeButton.GetComponentInChildren<Text>().text=T("scope."+Current.filter.scope);
        scopeButton.gameObject.SetActive(!preferences.materials);
        BuildTags();RefreshSummary();RefreshChrome();geometry=true;if(resetScroll){restoreScroll=false;Current.scroll=0;content.anchoredPosition=Vector2.zero;}
        if(selected==null)summaryButton.interactable=false;else summaryButton.interactable=true;
    }
    void Changed() {SaveLater();Query(true);}
    void SaveLater() {saveAt=Time.unscaledTime+1;}
    void Persist()
    {if(!initialized)return;Current.scroll=Mathf.Max(0,content.anchoredPosition.y);GameSaveService.Current.itemInventoryPreferences=preferences;GameSaveService.Save();}
    public void SetMessage(string text) {if(message!=null){message.text=GameText.LocalizeLiteral(text);message.gameObject.SetActive(!string.IsNullOrWhiteSpace(text));}}
    public void HidePopups() {CloseModal();CloseDrawer();}
    void LateUpdate()
    {
        if(!initialized)return;
        if(lastTouch!=GameInput.TouchMode||Mathf.Abs(lastScale-canvas.scaleFactor)>.001f)
        {lastTouch=GameInput.TouchMode;lastScale=canvas.scaleFactor;ui=new RosterUiElements(ui.Font,canvas);RefreshChrome();geometry=true;}
        if(Mathf.Abs(width-layout.rect.width)>1||Mathf.Abs(height-scroll.viewport.rect.height)>1)
        {width=layout.rect.width;height=scroll.viewport.rect.height;geometry=true;}
        bool next=Current.hideSummary||selected==null||ItemCollectionLayout.Drawer(width,ui.FontSize,GameInput.TouchMode);
        if(next!=drawer){drawer=next;summary.gameObject.SetActive(!drawer);geometry=true;}
        if(geometry){Canvas.ForceUpdateCanvases();RestoreScroll();Reflow();geometry=false;BindVisible();}
        if(saveAt>0&&Time.unscaledTime>=saveAt){saveAt=0;Persist();}
    }
    public void RebuildLayoutNow()
    {
        if(!initialized)return;
        ui=new RosterUiElements(ui.Font,canvas);RefreshChrome();Canvas.ForceUpdateCanvases();width=layout.rect.width;height=scroll.viewport.rect.height;
        drawer=Current.hideSummary||selected==null||ItemCollectionLayout.Drawer(width,ui.FontSize,GameInput.TouchMode);
        summary.gameObject.SetActive(!drawer);Canvas.ForceUpdateCanvases();RestoreScroll();Reflow();geometry=false;BindVisible();
    }
    void RestoreScroll(){if(restoreScroll){content.anchoredPosition=new Vector2(0,Current.scroll);restoreScroll=false;}}
    void Localize() {if(!initialized)return;RefreshChrome();RefreshData();CloseModal();}
    void Accessibility()
    {if(!initialized)return;ui=new RosterUiElements(ui.Font,canvas);RefreshChrome();RefreshData();CloseModal();}
    void OnDisable() {HidePopups();if(saveAt>0){saveAt=0;Persist();}}
    void OnDestroy() {GameText.Changed-=Localize;PlayerAccessibility.Changed-=Accessibility;HidePopups();}
}
