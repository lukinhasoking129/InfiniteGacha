using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// Explicit presentation-only orbit. One captured UI pointer; no world input,
/// animation clock, camera/controller switching or campaign state.
public sealed class EquipmentModelDrag : MonoBehaviour,IPointerDownHandler,IPointerUpHandler,IDragHandler,IEndDragHandler
{
    public Action<float> Rotate;
    int? pointer;
    public void OnPointerDown(PointerEventData e){if(!pointer.HasValue&&e.button==PointerEventData.InputButton.Left)pointer=e.pointerId;}
    public void OnDrag(PointerEventData e){if(pointer==e.pointerId){Rotate?.Invoke(e.delta.x*.35f);e.Use();}}
    public void OnPointerUp(PointerEventData e){if(pointer==e.pointerId)pointer=null;}
    public void OnEndDrag(PointerEventData e){if(pointer==e.pointerId)pointer=null;}
    void OnDisable()=>pointer=null;
    void OnApplicationFocus(bool focused){if(!focused)pointer=null;}
}
