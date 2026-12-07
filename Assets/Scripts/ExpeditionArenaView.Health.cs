using UnityEngine;

public sealed partial class ExpeditionArenaView
{
    bool HealthLossAnimationEnabled=>!PlayerAccessibility.ReduceMotion&&
        (CombatPresentationController.Instance==null||CombatPresentationController.Instance.EffectsEnabled);
    public Vector2 PresentationViewportToScreen(Vector3 viewport)
    {
        var rect=image.rectTransform;var r=rect.rect;var canvas=image.GetComponentInParent<Canvas>().rootCanvas;
        var eventCamera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
        // World is rendered inside a fitted RawImage, not directly to the physical screen.
        return RectTransformUtility.WorldToScreenPoint(eventCamera,rect.TransformPoint(new Vector3(r.xMin+viewport.x*r.width,r.yMin+viewport.y*r.height,0)));
    }
}
