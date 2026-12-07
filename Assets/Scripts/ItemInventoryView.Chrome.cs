using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    readonly Dictionary<Text,string> captions=new Dictionary<Text,string>();
    readonly Dictionary<Button,float> toolbarWidths=new Dictionary<Button,float>();
    bool buildingChrome;
    Button LocalButton(string name,Transform parent,string key,UnityEngine.Events.UnityAction action,float w=-1)
    {var button=ui.Button(name,parent,T(key),action,w);if(buildingChrome){captions[button.GetComponentInChildren<Text>()]=key;if(w>0)toolbarWidths[button]=w;}return button;}
    void BuildChrome(RectTransform safe)
    {
        buildingChrome=true;
        layout=ui.Stack("ItemsCollectionLayout",safe,false,18);layout.anchorMin=new Vector2(.025f,.04f);layout.anchorMax=new Vector2(.975f,.815f);
        layout.offsetMin=layout.offsetMax=Vector2.zero;ui.Plate(layout,new Color(.024f,.035f,.058f,.97f));
        NexusPageRegion.Bind(layout);
        var header=ui.Stack("ItemsHeading",layout,true);ui.RowSize(header);
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        equipmentTab=LocalButton("ItemsEquipmentTab",header,"equipment",()=>SetMaterials(false),175);
        materialsTab=LocalButton("ItemsMaterialsTab",header,"materials",()=>SetMaterials(true),140);
        count=ui.Text("ItemCount",header,"",ui.FontSize-2);count.color=new Color(.60f,.70f,.80f);RosterUiElements.Size(count.transform,-1,0,1);
        summaryButton=LocalButton("ItemSummary",header,"summary",ToggleSummary,120);
        LocalButton("ItemActions",header,"actions",OpenActions,110);
        var tools=ui.Stack("ItemTools",layout,true);ui.RowSize(tools);tools.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        search=ui.Input("ItemSearch",tools,T("search"),value=>{if(applying)return;Current.filter.search=value;Changed();});
        scopeButton=LocalButton("ItemScope",tools,"scope.All",OpenScope,155);
        LocalButton("ItemFilters",tools,"filters",OpenFilters,120);
        orderButton=LocalButton("ItemOrder",tools,"sort",OpenOrder,150);
        LocalButton("ItemView",tools,"view",OpenView,150);
        tags=ui.Stack("ItemFilterTags",layout,true);ui.RowSize(tags);tags.gameObject.SetActive(false);
        // Tags are a compact summary; individual removable chips live in the filter modal too.
        body=ui.Stack("ItemBody",layout,true);RosterUiElements.Size(body,-1,0,1).flexibleHeight=1;
        body.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        collection=ui.Stack("ItemCollection",body);RosterUiElements.Size(collection,-1,0,1).flexibleHeight=1;
        scroll=ui.Scroll("EquipmentRows",collection,out content,false);
        scroll.onValueChanged.AddListener(_=>{if(!geometry){BindVisible();Current.scroll=Mathf.Max(0,content.anchoredPosition.y);SaveLater();}});
        empty=ui.Text("EmptyItems",collection,"");
        summary=ui.Stack("SelectedItem",body,false,12);RosterUiElements.Size(summary,-1,ItemCollectionLayout.SummaryWidth(layout.rect.width)).flexibleHeight=1;
        ui.Plate(summary,new Color(.04f,.055f,.082f,.97f));ui.Scroll("ItemSummaryScroll",summary,out summaryRows);
        summaryActions=ui.Stack("SelectedItemActions",summary,true);ui.RowSize(summaryActions);summaryActions.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var footer=ui.Stack("ItemCollectionFooter",layout,true);ui.RowSize(footer);footer.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        message=ui.Text("ItemsMessage",footer,"",ui.FontSize-2);RosterUiElements.Size(message.transform,-1,0,1);message.gameObject.SetActive(false);
        var hint=ui.Text("ItemSelectionHint",footer,T("selectionHint"),ui.FontSize-3);RosterUiElements.Size(hint.transform,-1,0,1);captions[hint]="selectionHint";
        ui.Button("ItemsScrollUp",footer,"↑",()=>MovePage(-1),ui.Target);
        ui.Button("ItemsScrollDown",footer,"↓",()=>MovePage(1),ui.Target);
        summary.gameObject.SetActive(false);drawer=true;buildingChrome=false;
    }
    void RefreshChrome()
    {
        // These minima were established at creation-time Canvas scale; update them too.
        foreach(string name in new[]{"ItemsHeading","ItemTools","ItemFilterTags","ItemCollectionFooter"})
        {var row=layout.Find(name);if(row!=null)ui.RowSize(row);}
        if(summaryActions!=null)ui.RowSize(summaryActions);
        if(search!=null)RosterUiElements.Size(search.transform,Mathf.Max(ui.Target,ui.FontSize*1.5f+24),-1,1);
        foreach(var pair in captions)if(pair.Key!=null){pair.Key.text=T(pair.Value);pair.Key.fontSize=ui.FontSize;}
        orderButton.GetComponentInChildren<Text>().text=T("order."+Current.order)+(Current.descending?" ↓":" ↑");
        scopeButton.GetComponentInChildren<Text>().text=T("scope."+Current.filter.scope);
        foreach(var pair in toolbarWidths)
        {
            var caption=pair.Key.GetComponentInChildren<Text>();var settings=caption.GetGenerationSettings(new Vector2(10000,100));settings.horizontalOverflow=HorizontalWrapMode.Overflow;
            float measured=caption.cachedTextGeneratorForLayout.GetPreferredWidth(caption.text,settings)/caption.pixelsPerUnit;
            var element=pair.Key.GetComponent<LayoutElement>();element.minWidth=element.preferredWidth=Mathf.Max(pair.Value,measured+24,ui.Target);
        }
        foreach(string arrow in new[]{"ItemsScrollUp","ItemsScrollDown"})
        {var button=layout.Find("ItemCollectionFooter/"+arrow);if(button!=null){var element=button.GetComponent<LayoutElement>();element.minWidth=element.preferredWidth=ui.Target;}}
        foreach(var button in GetComponentsInChildren<Button>(true))
        {var size=button.GetComponent<LayoutElement>();if(size!=null)size.minHeight=size.preferredHeight=ui.Target;}
        foreach(var scroller in GetComponentsInChildren<ScrollRect>(true))
        {
            if(scroller.verticalScrollbar==null)continue;
            float gutter=GameInput.TouchMode?ui.Target:22;scroller.viewport.offsetMax=new Vector2(-gutter,0);
            ((RectTransform)scroller.verticalScrollbar.transform).offsetMin=new Vector2(-gutter,0);
        }
        if(count!=null)count.fontSize=ui.FontSize-2;
        if(search!=null){search.textComponent.fontSize=ui.FontSize;((Text)search.placeholder).fontSize=ui.FontSize;((Text)search.placeholder).text=T(preferences.materials?"materialSearch":"search");}
    }
    void OpenScope()
    {
        var values=new List<Choice>();foreach(ItemCollectionScope value in System.Enum.GetValues(typeof(ItemCollectionScope)))values.Add(new Choice((int)value,T("scope."+value)));
        Choose(T("availability"),values,value=>{Current.filter.scope=(ItemCollectionScope)value;Changed();},null);
    }
    void ToggleSummary()
    {
        if(selected==null){SetMessage(T("select"));return;}
        if(ItemCollectionLayout.Drawer(layout.rect.width,ui.FontSize,GameInput.TouchMode)){OpenDrawer();return;}
        Current.hideSummary=!Current.hideSummary;SaveLater();geometry=true;
    }
    void MovePage(int direction)
    {float max=Mathf.Max(0,content.rect.height-scroll.viewport.rect.height);content.anchoredPosition=new Vector2(0,Mathf.Clamp(content.anchoredPosition.y+direction*scroll.viewport.rect.height*.8f,0,max));BindVisible();}
    List<KeyValuePair<string,Action>> ActiveFilters()
    {
        var f=Current.filter;var active=new List<KeyValuePair<string,Action>>();
        Action<string,Action> add=(label,action)=>active.Add(new KeyValuePair<string,Action>(label,action));
        if(f.search.Length>0)add(f.search,()=>f.search="");
        if(f.scope!=ItemCollectionScope.All)add(T("scope."+f.scope),()=>f.scope=ItemCollectionScope.All);
        if(f.category>=0)add(T("category."+(ItemCollectionKind)f.category),()=>f.category=-1);
        if(f.family>=0)add(GameText.Get("items88.weapon."+(WeaponFamily)f.family),()=>f.family=-1);
        if(f.armorFamily>=0)add(GameText.Get("items88.armor."+(ArmorFamily)f.armorFamily),()=>f.armorFamily=-1);
        if(f.rank>=0)add(f.rank==8?T("unranked"):((EquipmentRank)f.rank).ToString(),()=>f.rank=-1);
        if(f.owner.Length>0)add(GameSaveService.Current.heroes?.Find(h=>h!=null&&h.instanceId==f.owner)?.displayName??all.Find(r=>r.HasOwner(f.owner))?.ownerName??f.owner,()=>f.owner="");
        if(f.team>=0)add(T("team",GameText.Arg("number",f.team+1)),()=>f.team=-1);
        if(f.state>=0)add(T("state."+f.state),()=>f.state=-1);
        if(f.type>=0)add(GameText.Get("items70.type."+(MaterialStockType)f.type),()=>f.type=-1);
        if(f.use>=0)add(GameText.Get("items70.use."+MaterialInventoryProjection.Uses[f.use]),()=>f.use=-1);
        if(f.effect.Length>0)add(f.effect,()=>f.effect="");
        return active;
    }
    void BuildTags()
    {
        foreach(Transform child in tags){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        var active=ActiveFilters();tags.gameObject.SetActive(active.Count>0);
        if(active.Count==0)return;
        // Bound the permanent toolbar to one concise chip. Full removable chips use a scrollable modal.
        var first=active[0];string shortLabel=first.Key.Length>32?first.Key.Substring(0,30)+"…":first.Key;var chip=ui.Button("RemoveFirstItemFilter",tags,shortLabel+" ×",()=>{first.Value();Changed();});
        RosterUiElements.Size(chip.transform,ui.Target,-1,1);
        if(active.Count>1)ui.Button("MoreItemFilters",tags,T("activeFilters",GameText.Arg("count",active.Count-1)),OpenFilters,180);
        clearButton=ui.Button("ClearItemFilters",tags,T("clear"),()=>{Current.filter.Clear();Changed();},180);
    }
}
