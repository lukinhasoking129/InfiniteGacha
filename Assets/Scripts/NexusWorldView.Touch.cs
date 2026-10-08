using UnityEngine;

public sealed partial class NexusWorldView
{
    bool touchCameraGesture;
    void UpdateTouchCamera()
    {
        if (Input.touchCount == 0) touchCameraGesture = false;
        bool blocked = NexusHudInputShield.TouchBlocked();
        if (blocked || !GameInput.TouchMode || Input.touchCount != 2 || target == null || worldCamera == null) return;
        Touch first = Input.GetTouch(0), second = Input.GetTouch(1);
        RectTransform area = target.rectTransform;
        if (!RectTransformUtility.RectangleContainsScreenPoint(area, first.position) ||
            !RectTransformUtility.RectangleContainsScreenPoint(area, second.position)) return;
        touchCameraGesture = true;
        float zoomChange = TouchGestureMath.PinchZoom(first.position - first.deltaPosition,
            second.position - second.deltaPosition, first.position, second.position);
        cameraZoom = Mathf.Clamp(cameraZoom - zoomChange * 0.8f, 8.5f, 21f);
        cameraYaw = Mathf.Repeat(cameraYaw + (first.deltaPosition.x + second.deltaPosition.x) * 0.14f, 360f);
        ApplyCameraPose();
        MarkCameraDirty();
    }
}
