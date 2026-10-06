using System;
using System.Collections.Generic;

// Additive presentation DTO. No campaign, combat or replay rule reads this.
public enum ItemCollectionKind { Weapon, Armor, Cargo, Consumable, Material }
public enum ItemCollectionScope { All, Available, Equipped, Retained }
public enum ItemCollectionOrder { Name, Rank, Enhancement, Durability, Quantity, Strength, Intelligence, Resistance, Agility }
public enum ItemCollectionGrouping { Category, Rank, Availability, None }
[Serializable]
public sealed class ItemCollectionFilter
{
    public string search = "", owner = "", effect = "";
    public ItemCollectionScope scope;
    public int category=-1, family=-1, armorFamily=-1, rank=-1, team=-1, state=-1, type=-1, use=-1;
    public ItemCollectionFilter Copy() => (ItemCollectionFilter)MemberwiseClone();
    public void Clear() { search=owner=effect=""; scope=ItemCollectionScope.All; category=family=armorFamily=rank=team=state=type=use=-1; }
}
[Serializable]
public sealed class ItemCollectionSavedView
{
    public string name;
    public ItemCollectionFilter filter;
    public ItemCollectionOrder order;
    public ItemCollectionGrouping grouping;
    public bool descending, compact, hideSummary, showLocation=true, showState=true;
    public int size=1;
}
[Serializable]
public sealed class ItemCollectionPreferences
{
    public int schemaVersion=1;
    public ItemCollectionFilter filter=new ItemCollectionFilter();
    public ItemCollectionOrder order=ItemCollectionOrder.Name;
    public ItemCollectionGrouping grouping=ItemCollectionGrouping.Category;
    public bool descending, compact, hideSummary, showLocation=true, showState=true;
    public int size=1;
    public string selectedId="";
    public float scroll;
    public List<ItemCollectionSavedView> views=new List<ItemCollectionSavedView>();
    public void Normalize()
    {
        if(schemaVersion!=1) { RestoreDefault(); schemaVersion=1; }
        if(filter==null)filter=new ItemCollectionFilter();
        if(views==null)views=new List<ItemCollectionSavedView>();
        filter.search=filter.search??"";filter.owner=filter.owner??"";filter.effect=filter.effect??"";
        if(!Enum.IsDefined(typeof(ItemCollectionOrder),order))order=ItemCollectionOrder.Name;
        if(!Enum.IsDefined(typeof(ItemCollectionGrouping),grouping))grouping=ItemCollectionGrouping.Category;
        if(!Enum.IsDefined(typeof(ItemCollectionScope),filter.scope))filter.scope=ItemCollectionScope.All;
        if(filter.category< -1||filter.category>(int)ItemCollectionKind.Material)filter.category=-1;
        if(filter.rank< -1||filter.rank>8)filter.rank=-1;
        if(filter.state< -1||filter.state>2)filter.state=-1;
        if(filter.type< -1||filter.type>6)filter.type=-1;
        if(filter.use< -1||filter.use>7)filter.use=-1;
        size=Math.Max(0,Math.Min(2,size));scroll=Math.Max(0,scroll);
    }
    public bool SaveView(string requested)
    {
        Normalize();string name=(requested??"").Trim();if(name.Length==0)return false;
        if(name.Length>40)name=name.Substring(0,40);
        var view=new ItemCollectionSavedView {name=name,filter=filter.Copy(),order=order,grouping=grouping,
            descending=descending,compact=compact,hideSummary=hideSummary,size=size,showLocation=showLocation,showState=showState};
        int index=views.FindIndex(v=>v!=null&&string.Equals(v.name,name,StringComparison.OrdinalIgnoreCase));
        if(index>=0)views[index]=view;else if(views.Count<20)views.Add(view);else return false;
        return true;
    }
    public void LoadView(ItemCollectionSavedView v)
    {if(v?.filter==null)return;filter=v.filter.Copy();order=v.order;grouping=v.grouping;descending=v.descending;
        compact=v.compact;hideSummary=v.hideSummary;size=v.size;showLocation=v.showLocation;showState=v.showState;Normalize();}
    public void RestoreDefault()
    {filter=new ItemCollectionFilter();order=ItemCollectionOrder.Name;grouping=ItemCollectionGrouping.Category;
        descending=compact=hideSummary=false;showLocation=showState=true;size=1;selectedId="";scroll=0;}
}
[Serializable]
public sealed class ItemInventoryPreferences
{
    public bool materials;
    public ItemCollectionPreferences equipment=new ItemCollectionPreferences(), stock=new ItemCollectionPreferences();
    public void Normalize()
    {if(equipment==null)equipment=new ItemCollectionPreferences();if(stock==null)stock=new ItemCollectionPreferences();equipment.Normalize();stock.Normalize();}
}
