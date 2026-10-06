using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Pure view records: no mutable save objects are consumed by querying or sorting.
public struct ItemCollectionCarrier
{
    public string heroId,name;
    public int team,quantity;
}
public sealed class ItemCollectionRow
{
    public string id,name,rankLabel,ownerId,ownerName,effectId,slotLabel,description;
    public ItemCollectionKind kind;
    public int rank=-1,modifier,enhancement,durability,quantity=1,availableQuantity=1,team=-1,family,armorFamily,type;
    public int uses,strength,intelligence,resistance,agility;
    public bool equipped,retained,missionLocked,broken,bonded;
    public object source;
    public ItemCollectionCarrier[] carriers; // A consumable stack can occupy several heroes' slots.
    public bool Available => (kind==ItemCollectionKind.Consumable||!equipped)&&!retained&&!missionLocked&&availableQuantity>0;
    public string SearchKey,SortKey,GroupKey,LocationLabel;
    public bool HasOwner(string id)
    {if(ownerId==id)return true;if(carriers!=null)foreach(var carrier in carriers)if(carrier.heroId==id)return true;return false;}
    public bool HasTeam(int index)
    {if(team==index)return true;if(carriers!=null)foreach(var carrier in carriers)if(carrier.team==index)return true;return false;}
}
public sealed class ItemCollectionQuery
{
    static readonly string[] Categories={"category.0","category.1","category.2","category.3","category.4"};
    static readonly string[] Ranks={"rank.7","rank.6","rank.5","rank.4","rank.3","rank.2","rank.1","rank.0"};
    readonly Comparison<ItemCollectionRow> comparer;
    ItemCollectionPreferences sorting;
    public ItemCollectionQuery(){comparer=CompareSorted;}
    public readonly List<ItemCollectionRow> Results=new List<ItemCollectionRow>();
    public void Fill(IReadOnlyList<ItemCollectionRow> source,ItemCollectionPreferences preferences)
    {
        Results.Clear();var filter=preferences.filter;string search=Fold(filter.search);
        for(int i=0;i<source.Count;i++)if(Matches(source[i],filter,search))
        {var row=source[i];if(row.SortKey==null)row.SortKey=Fold(row.name);row.GroupKey=Group(row,preferences.grouping);Results.Add(row);}
        sorting=preferences;Results.Sort(comparer);
    }
    int CompareSorted(ItemCollectionRow a,ItemCollectionRow b)=>Compare(a,b,sorting);
    public static string Fold(string value)
    {
        if(string.IsNullOrEmpty(value))return "";
        var result=new StringBuilder(value.Length);
        foreach(char c in value.Trim().Normalize(NormalizationForm.FormD))
            if(CharUnicodeInfo.GetUnicodeCategory(c)!=UnicodeCategory.NonSpacingMark)result.Append(char.ToUpperInvariant(c));
        return result.ToString().Normalize(NormalizationForm.FormC);
    }
    public static bool Matches(ItemCollectionRow r,ItemCollectionFilter f,string search=null)
    {
        if(r==null)return false;
        if(f.category>=0&&(int)r.kind!=f.category||f.family>=0&&(r.kind!=ItemCollectionKind.Weapon||r.family!=f.family)||
            f.armorFamily>=0&&(r.kind!=ItemCollectionKind.Armor||r.armorFamily!=f.armorFamily)||
            f.rank>=0&&(f.rank==8 ? r.rank>=0 : r.rank!=f.rank)||f.team>=0&&!r.HasTeam(f.team)||
            f.type>=0&&r.type!=f.type||f.use>=0&&(r.uses&(1<<f.use))==0)return false;
        if(!string.IsNullOrEmpty(f.owner)&&!r.HasOwner(f.owner)||!string.IsNullOrEmpty(f.effect)&&r.effectId!=f.effect)return false;
        if(f.scope==ItemCollectionScope.Available&&!r.Available||f.scope==ItemCollectionScope.Equipped&&!r.equipped||
            f.scope==ItemCollectionScope.Retained&&!r.retained)return false;
        if(f.state==0&&!r.broken||f.state==1&&!r.bonded||f.state==2&&!r.missionLocked)return false;
        search=search??Fold(f.search);
        return search.Length==0||(r.SearchKey??Fold(r.name)).IndexOf(search,StringComparison.Ordinal)>=0;
    }
    static int Compare(ItemCollectionRow a,ItemCollectionRow b,ItemCollectionPreferences p)
    {
        int group=string.CompareOrdinal(a.GroupKey,b.GroupKey);
        if(group!=0)return p.grouping==ItemCollectionGrouping.Rank&&p.order==ItemCollectionOrder.Rank&&!p.descending?-group:group;
        int result;
        switch(p.order)
        {
            case ItemCollectionOrder.Rank:result=(a.rank*4+a.modifier).CompareTo(b.rank*4+b.modifier);break;
            case ItemCollectionOrder.Enhancement:result=a.enhancement.CompareTo(b.enhancement);break;
            case ItemCollectionOrder.Durability:result=a.durability.CompareTo(b.durability);break;
            case ItemCollectionOrder.Quantity:result=a.quantity.CompareTo(b.quantity);break;
            case ItemCollectionOrder.Strength:result=a.strength.CompareTo(b.strength);break;
            case ItemCollectionOrder.Intelligence:result=a.intelligence.CompareTo(b.intelligence);break;
            case ItemCollectionOrder.Resistance:result=a.resistance.CompareTo(b.resistance);break;
            case ItemCollectionOrder.Agility:result=a.agility.CompareTo(b.agility);break;
            default:result=string.Compare(a.SortKey,b.SortKey,StringComparison.Ordinal);break;
        }
        if(result!=0)return p.descending?-result:result;
        return string.CompareOrdinal(a.id,b.id);
    }
    public static string Group(ItemCollectionRow row,ItemCollectionGrouping grouping)
    {
        switch(grouping)
        {
            case ItemCollectionGrouping.Category:return Categories[(int)row.kind];
            case ItemCollectionGrouping.Rank:return row.rank<0?"unranked":row.rank<Ranks.Length?Ranks[row.rank]:"unranked";
            case ItemCollectionGrouping.Availability:return row.retained?"retained":row.equipped?"equipped":row.Available?"available":"unavailable";
            default:return "";
        }
    }
}
