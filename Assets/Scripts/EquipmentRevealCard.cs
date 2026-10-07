using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Original item insignia/icon, using the same rank and record as the inventory.
public static class EquipmentRevealCard
{
    public static GameObject Create(Transform parent,EquipmentInstance item,bool best,Action<EquipmentInstance> details)
    {
        var card=SummonUiElements.Rect("EquipmentCard_"+item.instanceId,parent,Vector2.zero,Vector2.one);
        Color rank=PlayerAccessibility.AdaptColor(EquipmentAppearanceView.RankColor(item.rank));
        var frame=card.gameObject.AddComponent<SummonCardFrameGraphic>();frame.Plain=true;frame.color=rank;frame.raycastTarget=false;
        var icon=SummonUiElements.Rect("EquipmentIcon",card,new Vector2(.1f,.45f),new Vector2(.9f,.86f));
        var illustration=icon.gameObject.AddComponent<ItemIconGraphic>();illustration.raycastTarget=false;
        illustration.Configure(new ItemCollectionRow{kind=item.kind==EquipmentKind.Weapon?ItemCollectionKind.Weapon:ItemCollectionKind.Armor,family=(int)EquipmentTaxonomyRules.Family(item.weapon),armorFamily=(int)EquipmentTaxonomyRules.Family(item.armor),source=item},rank);
        // A tap on the icon, or the explicit action, opens the full existing record.
        var hit=SummonUiElements.Plate("IconDetails",icon,Vector2.zero,Vector2.one,Color.clear);
        hit.gameObject.AddComponent<SummonItemIconClick>().Open=()=>details?.Invoke(item);
        SummonUiElements.Label("ItemName",card,new Vector2(.08f,.27f),new Vector2(.92f,.40f),item.displayName,25);
        SummonUiElements.Label("Rank",card,new Vector2(.08f,.17f),new Vector2(.92f,.25f),EquipmentGachaRules.RankTag(item),24).color=rank;
        SummonUiElements.Label("Kind",card,new Vector2(.08f,.875f),new Vector2(.92f,.96f),best?GameText.Get("summon.ceremony.best"):GameText.LocalizeLiteral(EquipmentGachaRules.KindText(item)),18).color=rank;
        SummonUiElements.Label("IllustrationNotice",card,new Vector2(.08f,.40f),new Vector2(.92f,.45f),SummonHubView.T("familyArt"),13);
        SummonUiElements.Button("ItemDetails",card,new Vector2(.08f,.025f),new Vector2(.92f,.16f),GameText.Get("summon.ceremony.details"),()=>details?.Invoke(item));
        return card.gameObject;
    }
}
// Explicit Details remains keyboard accessible; the icon is a transparent tap target,
// not a Button whose global theme would hide the equipment with an opaque plate.
public sealed class SummonItemIconClick : MonoBehaviour, IPointerClickHandler
{
    public Action Open;
    public void OnPointerClick(PointerEventData eventData)=>Open?.Invoke();
}
