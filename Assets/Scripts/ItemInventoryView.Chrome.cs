using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    readonly Dictionary<Text,string> captions=new Dictionary<Text,string>();
    bool buildingChrome;
    Button LocalButton(string name,Transform parent,string key,UnityEngine.Events.UnityAction action,float w=-1)
    {var button=ui.Button(name,parent,T(key),action,w);if(buildingChrome)captions[button.GetComponentInChildren<Text>()]=key;return button;}
    void BuildChrome(RectTransform safe)
    {
        buildingChrome=true;
        layout=ui.Stack("ItemsCollectionLayout",safe,false,18);layout.anchorMin=new Vector2(.025f,.055f);layout.anchorMax=new Vector2(.975f,.815f);
        layout.offsetMin=layout.offsetMax=Vector2.zero;ui.Plate(layout,new Color(.024f,.035f,.058f,.97f));
        var header=ui.Stack("ItemsHeading",layout,true);ui.RowSize(header);
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        equipmentTab=LocalButton("ItemsEquipmentTab",header,"equipment",()=>SetMaterials(false),180);
        materialsTab=LocalButton("ItemsMaterialsTab",header,"materials",()=>SetMaterials(true),150);
        count=ui.Text("ItemCount",header,"",ui.FontSize,true);RosterUiElements.Size(count.transform,-1,0,1);
        summaryButton=LocalButton("ItemSummary",header,"summary",ToggleSummary,120);
        ui.Button("ItemsScrollUp",header,"↑",()=>MovePage(-1),ui.Target);
        ui.Button("ItemsScrollDown",header,"↓",()=>MovePage(1),ui.Target);
        var tools=ui.Stack("ItemTools",layout,true);ui.RowSize(tools);tools.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        search=ui.Input("ItemSearch",tools,T("search"),value=>{if(applying)return;Current.filter.search=value;Changed();});
        LocalButton("ItemFilters",tools,"filters",OpenFilters,120);
        orderButton=LocalButton("ItemOrder",tools,"sort",OpenOrder,150);
        LocalButton("ItemView",tools,"view",OpenView,150);
        LocalButton("ItemActions",tools,"actions",OpenActions,110);
        var quick=ui.Stack("ItemScopes",layout,true);ui.RowSize(quick);quick.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        for(int i=0;i<4;i++){int value=i;scopes.Add(LocalButton("ItemScope"+i,quick,"scope."+(ItemCollectionScope)i,
            ()=>{Current.filter.scope=(ItemCollectionScope)value;Changed();},150));}
        LocalButton("ClearItemFilters",quick,"clear",()=>{Current.filter.Clear();Changed();},160);
        tags=ui.Stack("ItemFilterTags",layout,true);ui.RowSize(tags);tags.gameObject.SetActive(false);
        // Tags are a compact summary; individual removable chips live in the filter modal too.
        body=ui.Stack("ItemBody",layout,true);RosterUiElements.Size(body,-1,0,1).flexibleHeight=1;
        body.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        collection=ui.Stack("ItemCollection",body);RosterUiElements.Size(collection,-1,0,1).flexibleHeight=1;
        scroll=ui.Scroll("EquipmentRows",collection,out content,false);
        scroll.onValueChanged.AddListener(_=>{if(!geometry){BindVisible();Current.scroll=Mathf.Max(0,content.anchoredPosition.y);SaveLater();}});
        empty=ui.Text("EmptyItems",collection,"");
        summary=ui.Stack("SelectedItem",body,false,12);RosterUiElements.Size(summary,-1,Mathf.Min(400,layout.rect.width*.28f)).flexibleHeight=1;
        ui.Plate(summary,new Color(.04f,.055f,.082f,.97f));ui.Scroll("ItemSummaryScroll",summary,out summaryRows);
        message=ui.Text("ItemsMessage",layout,"",ui.FontSize-2);RosterUiElements.Size(message.transform,Mathf.Max(28,ui.FontSize*1.4f));
        summary.gameObject.SetActive(false);drawer=true;buildingChrome=false;
    }
    void RefreshChrome()
    {
        foreach(var pair in captions)if(pair.Key!=null){pair.Key.text=T(pair.Value);pair.Key.fontSize=ui.FontSize;}
        foreach(var button in GetComponentsInChildren<Button>(true))
        {var size=button.GetComponent<LayoutElement>();if(size!=null)size.minHeight=size.preferredHeight=ui.Target;}
        foreach(var scroller in GetComponentsInChildren<ScrollRect>(true))
        {
            if(scroller.verticalScrollbar==null)continue;
            float gutter=GameInput.TouchMode?ui.Target:22;scroller.viewport.offsetMax=new Vector2(-gutter,0);
            ((RectTransform)scroller.verticalScrollbar.transform).offsetMin=new Vector2(-gutter,0);
        }
        if(count!=null)count.fontSize=ui.FontSize;
        if(search!=null){search.textComponent.fontSize=ui.FontSize;((Text)search.placeholder).fontSize=ui.FontSize;}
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
        var first=active[0];ui.Button("RemoveFirstItemFilter",tags,first.Key+" ×",()=>{first.Value();Changed();});
        if(active.Count>1)ui.Button("MoreItemFilters",tags,T("activeFilters",GameText.Arg("count",active.Count-1)),OpenFilters,180);
    }
}
