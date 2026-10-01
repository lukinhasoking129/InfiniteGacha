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
        var frame=card.gameObject.AddComponent<SummonCardFrameGraphic>();frame.color=rank;frame.raycastTarget=false;
        var icon=SummonUiElements.Rect("EquipmentIcon",card,new Vector2(.1f,.39f),new Vector2(.9f,.86f));
        EquipmentAppearanceView.Build(icon,item);
        // A tap on the icon, or the explicit action, opens the full existing record.
        var hit=SummonUiElements.Plate("IconDetails",icon,Vector2.zero,Vector2.one,Color.clear);
        hit.gameObject.AddComponent<SummonItemIconClick>().Open=()=>details?.Invoke(item);
        SummonUiElements.Label("ItemName",card,new Vector2(.08f,.23f),new Vector2(.92f,.37f),item.displayName,25);
        SummonUiElements.Label("Rank",card,new Vector2(.08f,.14f),new Vector2(.92f,.22f),EquipmentGachaRules.RankTag(item),24).color=rank;
        SummonUiElements.Label("Kind",card,new Vector2(.08f,.875f),new Vector2(.92f,.96f),best?GameText.Get("summon.ceremony.best"):GameText.LocalizeLiteral(EquipmentGachaRules.KindText(item)),18).color=rank;
        SummonUiElements.Button("ItemDetails",card,new Vector2(.08f,.025f),new Vector2(.92f,.13f),GameText.Get("summon.ceremony.details"),()=>details?.Invoke(item));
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
