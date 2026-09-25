using UnityEngine;
using UnityEngine.EventSystems;

public sealed class ArenaTargetInput : MonoBehaviour, IPointerClickHandler, IPointerDownHandler,
    IPointerUpHandler, IDragHandler, IEndDragHandler, IScrollHandler, IInitializePotentialDragHandler
{
    public ExpeditionArenaView owner;
    bool rotating;
    bool touchDragging, touchMoved;

    public void OnPointerClick(PointerEventData data)
    {
        if (owner != null && data.button == PointerEventData.InputButton.Left && !touchMoved)
            owner.PickTarget(data.position, data.pressEventCamera);
    }

    public void OnPointerDown(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right)
        {
            rotating = true;
            data.Use();
        }
        else if (GameInput.TouchMode && data.button == PointerEventData.InputButton.Left && data.pointerId >= 0)
        {
            touchDragging = true;
            touchMoved = false;
        }
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right)
        {
            rotating = false;
            data.Use();
        }
        if (data.button == PointerEventData.InputButton.Left) touchDragging = false;
    }

    public void OnDrag(PointerEventData data)
    {
        if (rotating && data.button == PointerEventData.InputButton.Right && owner != null)
        {
            owner.OrbitCamera(data.delta);
            data.Use();
        }
        else if (touchDragging && GameInput.TouchMode && Input.touchCount <= 1 && owner != null)
        {
            if (data.delta.sqrMagnitude > 0.1f) touchMoved = true;
            owner.OrbitCamera(data.delta);
            data.Use();
        }
    }

    public void OnEndDrag(PointerEventData data)
    {
        if (data.button == PointerEventData.InputButton.Right) rotating = false;
        if (data.button == PointerEventData.InputButton.Left) touchDragging = false;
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

    void Update()
    {
        if (!GameInput.TouchMode || Input.touchCount != 2 || owner == null) return;
        Touch first = Input.GetTouch(0), second = Input.GetTouch(1);
        RectTransform rect = transform as RectTransform;
        if (!RectTransformUtility.RectangleContainsScreenPoint(rect, first.position) ||
            !RectTransformUtility.RectangleContainsScreenPoint(rect, second.position)) return;
        owner.ZoomCamera(TouchGestureMath.PinchZoom(first.position - first.deltaPosition,
            second.position - second.deltaPosition, first.position, second.position));
        owner.OrbitCamera((first.deltaPosition + second.deltaPosition) * 0.5f);
        touchMoved = true;
    }

    void OnDisable() { rotating = touchDragging = touchMoved = false; }
}
