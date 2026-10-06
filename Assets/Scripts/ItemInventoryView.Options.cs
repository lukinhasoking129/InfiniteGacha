using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    struct Choice {public int id;public string text;public Choice(int value,string label){id=value;text=label;}}
    RectTransform Modal(string name,string heading,out GameObject root,bool isDrawer=false)
    {
        var holder=RosterUiElements.Rect(name,transform);RosterUiElements.Stretch(holder);root=holder.gameObject;
        ui.Plate(holder,new Color(.008f,.013f,.024f,.94f));
        var safe=RosterUiElements.Rect("ModalSafeArea",holder);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        var panel=ui.Stack("ModalPanel",safe,false,18);panel.anchorMin=new Vector2(.09f,.07f);panel.anchorMax=new Vector2(.91f,.81f);
        panel.offsetMin=panel.offsetMax=Vector2.zero;ui.Plate(panel);
        var header=ui.Stack("ModalHeading",panel,true);ui.RowSize(header);header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var label=ui.Text("Title",header,heading,ui.FontSize+2,true);RosterUiElements.Size(label.transform,-1,0,1);
        ui.Button("CloseItemDialog",header,T("close"),()=>{if(isDrawer)CloseDrawer();else CloseModal();},150);
        ui.Scroll("ItemDialogScroll",panel,out var rows);UiPopupLayer.Show(root);return rows;
    }
    void CloseModal() {if(modalRoot!=null){modalRoot.SetActive(false);Destroy(modalRoot);modalRoot=null;}}
    void CloseDrawer() {drawerRows=null;if(drawerRoot!=null){drawerRoot.SetActive(false);Destroy(drawerRoot);drawerRoot=null;}}
    void Choose(string heading,List<Choice> values,Action<int> select,Action back)
    {
        CloseModal();var rows=Modal("ItemChoiceDialog",heading,out modalRoot);
        foreach(var choice in values){int id=choice.id;ui.Button("ItemChoice_"+id,rows,choice.text,()=>{CloseModal();select(id);back?.Invoke();});}
    }
    List<Choice> EnumChoices(Type type,string prefix,bool skipZero=false)
    {
        var choices=new List<Choice>{new Choice(-1,T("all"))};
        foreach(var value in Enum.GetValues(type)){int id=Convert.ToInt32(value);if(skipZero&&id==0)continue;
            choices.Add(new Choice(id,GameText.Get(prefix+value)));}return choices;
    }
    void Filter(Transform rows,string id,string label,List<Choice> values,int current,Action<int> assign,Action back=null)
    {
        string selectedText=T("all");foreach(var choice in values)if(choice.id==current)selectedText=choice.text;
        ui.Button(id,rows,label+": "+selectedText,()=>Choose(label,values,value=>{assign(value);Changed();},back??(Action)OpenFilters));
    }
    public void OpenFilters()
    {
        CloseModal();var rows=Modal("ItemFiltersDialog",T("filters"),out modalRoot);var f=Current.filter;
        foreach(var chip in ActiveFilters()){var selectedChip=chip;ui.Button("RemoveItemFilter",rows,chip.Key+" ×",()=>{selectedChip.Value();Changed();OpenFilters();});}
        var ranks=new List<Choice>{new Choice(-1,T("all"))};foreach(EquipmentRank rank in Enum.GetValues(typeof(EquipmentRank)))ranks.Add(new Choice((int)rank,rank.ToString()));
        if(preferences.materials)ranks.Add(new Choice(8,T("unranked")));
        Filter(rows,"ItemRankFilter",T("rankLabel"),ranks,f.rank,value=>f.rank=value);
        if(preferences.materials)
        {
            Filter(rows,"MaterialTypeFilter",T("type"),EnumChoices(typeof(MaterialStockType),"items70.type."),f.type,value=>f.type=value);
            var uses=new List<Choice>{new Choice(-1,T("all"))};for(int i=0;i<MaterialInventoryProjection.Uses.Length;i++)uses.Add(new Choice(i,GameText.Get("items70.use."+MaterialInventoryProjection.Uses[i])));
            Filter(rows,"MaterialUseFilter",T("use"),uses,f.use,value=>f.use=value);
        }
        else
        {
            var categories=EnumChoices(typeof(ItemCollectionKind),"items92.category.");categories.RemoveAll(c=>c.id==(int)ItemCollectionKind.Material);
            Filter(rows,"CategoryFilter",T("category"),categories,f.category,value=>{f.category=value;f.family=f.armorFamily=-1;});
            Filter(rows,"TypeFilter",T("weaponFamily"),EnumChoices(typeof(WeaponFamily),"items88.weapon.",true),f.family,value=>{f.family=value;f.category=value<0?f.category:(int)ItemCollectionKind.Weapon;f.armorFamily=-1;});
            Filter(rows,"ArmorFamilyFilter",T("armorFamily"),EnumChoices(typeof(ArmorFamily),"items88.armor.",true),f.armorFamily,value=>{f.armorFamily=value;f.category=value<0?f.category:(int)ItemCollectionKind.Armor;f.family=-1;});
            Filter(rows,"ItemAvailabilityFilter",T("availability"),EnumChoices(typeof(ItemCollectionScope),"items92.scope."), (int)f.scope,value=>f.scope=value<0?ItemCollectionScope.All:(ItemCollectionScope)value);
            var owners=new List<string>();var labels=new List<Choice>{new Choice(-1,T("all"))};
            foreach(var item in all)
            {
                if(item.carriers!=null)foreach(var carrier in item.carriers)
                {if(!owners.Contains(carrier.heroId)){labels.Add(new Choice(owners.Count,carrier.name??carrier.heroId));owners.Add(carrier.heroId);}}
                else if(!string.IsNullOrEmpty(item.ownerId)&&!owners.Contains(item.ownerId))
                {labels.Add(new Choice(owners.Count,item.ownerName??item.ownerId));owners.Add(item.ownerId);}
            }
            Filter(rows,"ItemOwnerFilter",T("ownerLabel"),labels,owners.IndexOf(f.owner),value=>f.owner=value<0?"":owners[value]);
            var teams=new List<Choice>{new Choice(-1,T("all"))};var presets=GameSaveService.Current.partyPresets;
            if(presets!=null)for(int i=0;i<presets.Count;i++)teams.Add(new Choice(i,T("team",GameText.Arg("number",i+1))+" · "+presets[i].name));
            Filter(rows,"ItemTeamFilter",T("teamLabel"),teams,f.team,value=>f.team=value);
            var states=new List<Choice>{new Choice(-1,T("all"))};for(int i=0;i<3;i++)states.Add(new Choice(i,T("state."+i)));
            Filter(rows,"ItemStateFilter",T("condition"),states,f.state,value=>f.state=value);
            var effects=new List<string>();var effectChoices=new List<Choice>{new Choice(-1,T("all"))};
            foreach(var item in all)if(!string.IsNullOrEmpty(item.effectId)&&!effects.Contains(item.effectId))
            {string label=item.source is EquipmentInstance e?GameText.LocalizeLiteral(e.specialEffectName):item.name;effectChoices.Add(new Choice(effects.Count,label));effects.Add(item.effectId);}
            Filter(rows,"ItemEffectFilter",T("effects"),effectChoices,effects.IndexOf(f.effect),value=>f.effect=value<0?"":effects[value]);
        }
        ui.Button("ClearItemFiltersDialog",rows,T("clear"),()=>{f.Clear();Changed();OpenFilters();});
    }
    public void OpenOrder()
    {
        CloseModal();var rows=Modal("ItemOrderDialog",T("sort"),out modalRoot);
        foreach(ItemCollectionOrder order in Enum.GetValues(typeof(ItemCollectionOrder)))
        {
            if(preferences.materials&&order!=ItemCollectionOrder.Name&&order!=ItemCollectionOrder.Rank&&order!=ItemCollectionOrder.Quantity)continue;
            var value=order;ui.Button("ItemOrder_"+order,rows,T("order."+order),()=>{Current.order=value;Changed();CloseModal();});
        }
        ui.Button("ItemDescending",rows,T(Current.descending?"ascending":"descending"),()=>{Current.descending=!Current.descending;Changed();CloseModal();});
    }
    void ToggleOption(Transform rows,string name,string key,bool value,Action toggle)
    {ui.Button(name,rows,T(key)+" · "+T(value?"on":"off"),()=>{toggle();Changed();OpenView();});}
    public void OpenView()
    {
        CloseModal();var rows=Modal("ItemViewDialog",T("view"),out modalRoot);
        ToggleOption(rows,"ItemCompact","compact",Current.compact,()=>Current.compact=!Current.compact);
        var sizes=new List<Choice>();for(int i=0;i<3;i++)sizes.Add(new Choice(i,T("size."+i)));
        Filter(rows,"ItemCellSize",T("size"),sizes,Current.size,value=>Current.size=value,OpenView);
        Filter(rows,"ItemGrouping",T("grouping"),EnumChoices(typeof(ItemCollectionGrouping),"items92.group."), (int)Current.grouping,value=>Current.grouping=value<0?ItemCollectionGrouping.None:(ItemCollectionGrouping)value,OpenView);
        ToggleOption(rows,"ItemShowLocation","showLocation",Current.showLocation,()=>Current.showLocation=!Current.showLocation);
        ToggleOption(rows,"ItemShowState","showState",Current.showState,()=>Current.showState=!Current.showState);
        ToggleOption(rows,"ItemHideSummary","hideSummary",Current.hideSummary,()=>Current.hideSummary=!Current.hideSummary);
        var name=ui.Input("ItemViewName",rows,T("viewName"),_=>{});
        ui.Button("SaveItemView",rows,T("saveView"),()=>{SetMessage(T(Current.SaveView(name.text)?"viewSaved":"viewError"));SaveLater();OpenView();});
        foreach(var saved in Current.views)
        {
            if(saved==null)continue;var view=saved;var row=ui.Stack("NamedItemView",rows,true);ui.RowSize(row);
            ui.Button("LoadItemView",row,view.name,()=>{Current.LoadView(view);Changed();CloseModal();});
            ui.Button("DeleteItemView",row,T("delete"),()=>{Current.views.Remove(view);SaveLater();OpenView();},140);
        }
        ui.Button("RestoreItemDefault",rows,T("restore"),()=>{Current.RestoreDefault();selected=null;Changed();CloseModal();});
    }
}
