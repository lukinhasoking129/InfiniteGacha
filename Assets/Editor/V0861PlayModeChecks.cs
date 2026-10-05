using System;
using UnityEngine;
using UnityEngine.UI;

/// Uses the save-isolated v085 real UI runner; no duplicate scene/harness.
public static class V0861PlayModeChecks
{
    public static void RunHeadlessBatch() => V085PlayModeChecks.RunHeadlessBatch();
    public static void RunBatch() => V085PlayModeChecks.RunBatch();

    public static void CheckReopenings(Action<bool, string> check)
    {
        check(Application.isPlaying, "Popup lifecycle test requires PlayMode");
        var root = new GameObject("V0861LifecycleCanvas", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        try
        {
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 940;
            var popup = new GameObject("V0861EquipmentDetails", typeof(RectTransform), typeof(Image));
            popup.transform.SetParent(root.transform, false); popup.SetActive(false);
            var layer = UiPopupLayer.Install(popup);
            for (int i = 0; i < 500; i++)
            {
                UiPopupLayer.Show(popup);
                check(layer.Overlay.sortingOrder == UiPopupOrder.FirstPopup, "Runtime reopening ratchets priority");
                popup.SetActive(false);
                check(layer.Overlay.sortingOrder == UiPopupOrder.FirstPopup, "Native OnDisable did not reset priority");
                check(popup.GetComponents<Canvas>().Length == 1 && popup.GetComponents<GraphicRaycaster>().Length == 1 &&
                    popup.transform.childCount == 1, "Runtime reopening duplicates components/backdrop");
            }
        }
        finally { UnityEngine.Object.Destroy(root); }
    }
}
