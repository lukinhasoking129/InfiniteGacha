using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Existing V070/V088 scenarios now exercise direct choices and the projection
// instead of assuming cyclic buttons or a GameObject for every inventory item.
public static class V092InventoryRegression
{
    static void Click(string name)
    {
        var b=GameObject.Find(name)?.GetComponent<Button>();if(b==null||!b.interactable)throw new InvalidOperationException("Missing "+name);
        ExecuteEvents.Execute(b.gameObject,new PointerEventData(EventSystem.current){pointerId=0,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
    }
    public static IEnumerator Families(ItemInventoryView view,GameSaveData save,Action<bool,string> check)
    {
        view.Preferences.equipment.RestoreDefault();view.SetMaterials(false);view.RefreshData();yield return null;
        foreach(int category in new[]{0,1})
        {
            view.OpenFilters();yield return null;Click("CategoryFilter");yield return null;Click("ItemChoice_"+category);yield return null;
            var families=category==0?Enum.GetValues(typeof(WeaponFamily)):Enum.GetValues(typeof(ArmorFamily));
            foreach(var value in families)
            {
                int family=Convert.ToInt32(value);if(family==0)continue;
                Click(category==0?"TypeFilter":"ArmorFamilyFilter");yield return null;Click("ItemChoice_"+family);yield return null;
                var actual=view.Results.Select(r=>r.id).OrderBy(x=>x).ToArray();
                var expected=save.equipmentInventory.Where(i=>i!=null&&EquipmentInventoryFilter.Matches(i,category+1,family)).Select(i=>"equipment:"+i.instanceId).OrderBy(x=>x).ToArray();
                check(actual.SequenceEqual(expected),"Family projection "+category+"/"+family);
                check(view.Results.All(r=>r.source is EquipmentInstance),"Cargo/consumable leaked into family");
            }
            Click("CloseItemDialog");yield return null;
        }
        view.Preferences.equipment.RestoreDefault();view.RefreshData();yield return null;
        view.SetMaterials(true);yield return null;check(view.Results.Count==MaterialInventoryProjection.All(save).Count,"Complete materials projection");
        view.OpenFilters();yield return null;Click("MaterialTypeFilter");yield return null;Click("ItemChoice_0");yield return null;
        check(view.Results.All(r=>r.type==(int)MaterialStockType.Resource),"Material direct type filter");Click("CloseItemDialog");yield return null;
        view.Preferences.stock.RestoreDefault();view.SetMaterials(false);view.RefreshData();
    }
}
