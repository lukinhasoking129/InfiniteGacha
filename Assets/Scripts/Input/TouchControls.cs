using UnityEngine;
using UnityEngine.EventSystems;

/// UI-agnostic touch action source. The visible Image/Button supplies the hit target.
public sealed class TouchActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public GameAction action;
    public void OnPointerDown(PointerEventData data) => GameInput.Touch.ButtonDown(action);
    public void OnPointerUp(PointerEventData data) => GameInput.Touch.ButtonUp(action);
    void OnDisable() => GameInput.Touch.ButtonUp(action);
}

public sealed class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    RectTransform rect;
    int ownerPointer = int.MinValue;
    void Awake() => rect = transform as RectTransform;
    public void OnPointerDown(PointerEventData data) { ownerPointer = data.pointerId; OnDrag(data); }
    public void OnDrag(PointerEventData data)
    {
        if (data.pointerId != ownerPointer || rect == null) return;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, data.position, data.pressEventCamera, out Vector2 point))
        {
            Vector2 half = rect.rect.size * 0.5f;
            GameInput.Touch.SetMove(new Vector2(point.x / Mathf.Max(1f, half.x), point.y / Mathf.Max(1f, half.y)));
        }
    }
    public void OnPointerUp(PointerEventData data)
    {
        if (data.pointerId != ownerPointer) return;
        ownerPointer = int.MinValue;
        GameInput.Touch.SetMove(Vector2.zero);
    }
    void OnDisable() { ownerPointer = int.MinValue; GameInput.Touch.SetMove(Vector2.zero); }
}

public static class TouchGestureMath
{
    public static float PinchZoom(Vector2 previousA, Vector2 previousB, Vector2 currentA, Vector2 currentB)
        => (Vector2.Distance(currentA, currentB) - Vector2.Distance(previousA, previousB)) / 80f;
}
