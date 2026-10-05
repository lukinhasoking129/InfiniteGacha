using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Regression for a native missing Canvas, not a mock of Unity null semantics.
public static class V0861DomainChecks
{
    static int checks, fakeNullCases, reproducedExceptions;
    static void Check(bool ok, string why)
    { checks++; if (!ok) throw new InvalidOperationException(why); }

    public static void RunBatch()
    {
        GameObject root = null;
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = fakeNullCases = reproducedExceptions = 0;
            root = new GameObject("V0861PopupCanvas", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 940;
            string before = JsonUtility.ToJson(GameSaveService.Current);
            Check(UiPopupLayer.Install(null) == null, "Null root must remain a no-op");
            UiPopupLayer.Show(null);
            foreach (bool active in new[] { false, true })
            {
                var popup = Child(active ? "EquipmentDetailsActive" : "EquipmentDetails", root.transform);
                var image = popup.AddComponent<Image>(); image.color = new Color(.02f, .04f, .08f, .985f);
                popup.SetActive(active);
                Canvas missing = popup.GetComponent<Canvas>();
                Check(missing == null, "Fixture unexpectedly has a Canvas");
                if (!ReferenceEquals(missing, null))
                {
                    fakeNullCases++;
                    // The old ?? expression keeps this object instead of adding
                    // a Canvas. Catch the exact former error without logging it.
                    Canvas oldResult = missing ?? null;
                    try { oldResult.overrideSorting = true; }
                    catch (MissingComponentException) { reproducedExceptions++; }
                    Check(reproducedExceptions == fakeNullCases, "Fake-null fixture did not reproduce the reported exception");
                }
                var layer = UiPopupLayer.Install(popup);
                Check(layer != null && layer.Overlay != null, "Install failed to create a real Canvas");
                Check(layer.Overlay == popup.GetComponent<Canvas>(), "Layer cached a missing component");
                Check(popup.activeSelf == active, "Install changed popup visibility");
                Check(popup.GetComponents<Canvas>().Length == 1 && popup.GetComponents<GraphicRaycaster>().Length == 1,
                    "Canvas/raycaster missing or duplicated");
                Check(layer.Backdrop != null && layer.Backdrop.color == image.color, "Backdrop lost");
                for (int i = 0; i < 100; i++)
                {
                    Check(UiPopupLayer.Install(popup) == layer, "Repeated Install changed the layer");
                    UiPopupLayer.Show(popup); Canvas.ForceUpdateCanvases();
                    Check(layer.Overlay.sortingOrder > canvas.sortingOrder, "Popup behind its source");
                    Check(layer.Backdrop.canvas == layer.Overlay, "Backdrop registered outside popup Canvas");
                    Check(popup.GetComponents<Canvas>().Length == 1 && popup.transform.childCount == 1,
                        "Repeated opening duplicates components/backdrop");
                    popup.SetActive(false);
                }
            }
            var existing = Child("ExistingCanvas", root.transform);
            var supplied = existing.AddComponent<Canvas>(); existing.SetActive(false);
            Check(UiPopupLayer.Install(existing).Overlay == supplied, "Existing Canvas replaced");
            Check(existing.GetComponent<UiPopupLayer>().Backdrop == null, "Backdrop fabricated without a source Image");
            Check(JsonUtility.ToJson(GameSaveService.Current) == before, "Presentation mutated save/RNG");
            Directory.CreateDirectory("Docs/0.86.1");
            File.WriteAllText("Docs/0.86.1/popup-canvas-domain.txt", "PASS " + checks +
                "\nNative fake-null cases: " + fakeNullCases + "; legacy exceptions reproduced: " + reproducedExceptions +
                "\nMissing/pre-existing Canvas, active/inactive roots and 200 reopenings. Not a visual/device certification.\n");
            Debug.Log("V0861_DOMAIN_PASS " + checks);
            UnityEngine.Object.DestroyImmediate(root); root = null; EditorApplication.Exit(0);
        }
        catch (Exception e)
        { if (root != null) UnityEngine.Object.DestroyImmediate(root); Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static GameObject Child(string name, Transform parent)
    {
        var node = new GameObject(name, typeof(RectTransform)); node.transform.SetParent(parent, false);
        var rect = (RectTransform)node.transform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero; return node;
    }
}
