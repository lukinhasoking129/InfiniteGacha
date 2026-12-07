using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// A popup owns its Canvas, raycaster and child backdrop. Sorting is resolved
/// only on opening/explicit reactivation, never by a hierarchy-polling Update.
/// Keep the original parent/anchors so nested confirmations and safe areas work.
[DisallowMultipleComponent]
public sealed class UiPopupLayer : MonoBehaviour
{
    // An Escape that closes the top layer must not close its origin later in
    // the same frame, independently of MonoBehaviour update order.
    public static int LastClosedFrame { get; private set; } = -1;
    readonly List<Canvas> canvases = new List<Canvas>(32);
    Canvas overlay;
    Image backdrop;
    public Canvas Overlay { get { Configure(); return overlay; } }
    public Image Backdrop { get { Configure(); return backdrop; } }

    public static UiPopupLayer Install(GameObject root)
    {
        if (root == null) return null;
        var layer = root.GetComponent<UiPopupLayer>();
        if (layer == null) layer = root.AddComponent<UiPopupLayer>();
        layer.Configure();
        return layer;
    }

    public static void Show(GameObject root)
    {
        var layer = Install(root);
        if (layer == null) return;
        root.SetActive(true);
        layer.BringToFront();
    }

    void Configure()
    {
        if (overlay != null) return;
        // Unity's missing native components can be managed "fake null" objects.
        // ?? bypasses UnityEngine.Object's null check and skips AddComponent.
        overlay = GetComponent<Canvas>();
        if (overlay == null) overlay = gameObject.AddComponent<Canvas>();
        overlay.overrideSorting = true;
        overlay.sortingOrder = UiPopupOrder.FirstPopup;
        if (GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();

        // A Graphic on the same object as an override-sorting Canvas can remain
        // registered with the parent Canvas. Put the blocker INSIDE our Canvas.
        var original = GetComponent<Image>();
        if (original != null)
        {
            var node = new GameObject("PopupBackdrop", typeof(RectTransform), typeof(Image));
            node.layer = gameObject.layer;
            node.transform.SetParent(transform, false);
            node.transform.SetAsFirstSibling();
            var rect = (RectTransform)node.transform;
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            backdrop = node.GetComponent<Image>();
            backdrop.sprite = original.sprite; backdrop.color = original.color;
            backdrop.material = original.material; backdrop.type = original.type;
            backdrop.preserveAspect = original.preserveAspect; backdrop.fillCenter = original.fillCenter;
            backdrop.fillMethod = original.fillMethod; backdrop.fillAmount = original.fillAmount;
            backdrop.fillOrigin = original.fillOrigin; backdrop.fillClockwise = original.fillClockwise;
            backdrop.maskable = original.maskable; backdrop.raycastTarget = true;
            foreach (var source in GetComponents<Shadow>())
            {
                if (!source.enabled) continue;
                var effect = source is Outline ? (Shadow)node.AddComponent<Outline>() : node.AddComponent<Shadow>();
                effect.effectColor = source.effectColor; effect.effectDistance = source.effectDistance;
                effect.useGraphicAlpha = source.useGraphicAlpha; source.enabled = false;
            }
            original.raycastTarget = false; original.enabled = false;
        }
    }

    void OnEnable() => BringToFront();
    void OnDisable()
    {
        LastClosedFrame = Time.frameCount;
        // Closed popups must not leave a high-water mark in the next opening.
        if (overlay != null) overlay.sortingOrder = UiPopupOrder.FirstPopup;
    }

    public void BringToFront()
    {
        Configure();
        if (!gameObject.activeInHierarchy) return;
        var scope = overlay.rootCanvas;
        canvases.Clear(); scope.GetComponentsInChildren(false, canvases);
        int layerId = scope.sortingLayerID;
        int layerValue = SortingLayer.GetLayerValueFromID(layerId);
        int highest = scope == overlay ? -1 : scope.sortingOrder;
        foreach (var candidate in canvases)
        {
            if (!candidate.isActiveAndEnabled || candidate.transform == transform || candidate.transform.IsChildOf(transform)) continue;
            if (candidate != scope && !candidate.overrideSorting) continue;
            int value = SortingLayer.GetLayerValueFromID(candidate.sortingLayerID);
            if (value > layerValue) { layerValue = value; layerId = candidate.sortingLayerID; highest = candidate.sortingOrder; }
            else if (value == layerValue) highest = Mathf.Max(highest, candidate.sortingOrder);
        }
        int current = overlay.sortingLayerID == layerId ? overlay.sortingOrder : UiPopupOrder.FirstPopup;
        overlay.sortingLayerID = layerId;
        overlay.overrideSorting = true;
        overlay.sortingOrder = UiPopupOrder.Above(current, highest);
        transform.SetAsLastSibling();
        canvases.Clear();
    }
}
