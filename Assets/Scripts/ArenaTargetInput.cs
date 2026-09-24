using UnityEngine;
using UnityEngine.EventSystems;

public sealed class ArenaTargetInput : MonoBehaviour, IPointerClickHandler, IPointerDownHandler,
    IPointerUpHandler, IDragHandler, IEndDragHandler, IScrollHandler, IInitializePotentialDragHandler
{
    public ExpeditionArenaView owner;
    bool rotating;

    public void OnPointerClick(PointerEventData data)
    {
        if (owner != null && data.button == PointerEventData.InputButton.Left)
            owner.PickTarget(data.position, data.pressEventCamera);
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right)
        {
            rotating = true;
            data.Use();
        }
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right)
        {
            rotating = false;
            data.Use();
        }
    }

    public void OnDrag(PointerEventData data)
    {
        if (rotating && data.button == PointerEventData.InputButton.Right && owner != null)
        {
            owner.OrbitCamera(data.delta);
            data.Use();
        }
    }

    public void OnEndDrag(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right) rotating = false;
    }

    public void OnScroll(PointerEventData data)
    {
        if (owner != null)
        {
            owner.ZoomCamera(data.scrollDelta.y);
            data.Use();
        }
    }

    public void OnInitializePotentialDrag(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right) data.useDragThreshold = false;
    }

    void OnDisable() => rotating = false;
}
