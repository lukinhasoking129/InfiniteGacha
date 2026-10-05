using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Native Canvas hierarchy/registration without opening the full game scene.
public static class V085DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static void RunBatch()
    {
        GameObject root = null;
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = V085OrderChecks.Run().checks;
            root = new GameObject("V085Canvas", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var source = Child("Source940", root.transform); var sourceCanvas = source.AddComponent<Canvas>();
            sourceCanvas.overrideSorting = true; sourceCanvas.sortingOrder = 940;
            var hidden = Child("Hidden32000", root.transform); var hiddenCanvas = hidden.AddComponent<Canvas>();
            hiddenCanvas.overrideSorting = true; hiddenCanvas.sortingOrder = 32000; hidden.SetActive(false);
            var a = Child("WeaponDetails", root.transform);
            var image = a.AddComponent<Image>(); image.color = new Color(.02f, .04f, .08f, 1);
            var outline = a.AddComponent<Outline>(); outline.effectDistance = new Vector2(3, -3);
            a.SetActive(false); var layer = UiPopupLayer.Install(a);
            UiPopupLayer.Show(a); Canvas.ForceUpdateCanvases();
            Check(layer.Overlay.sortingOrder == 1000 && layer.Overlay.overrideSorting, "Hidden Canvas affected priority");
            Check(a.GetComponent<GraphicRaycaster>() != null, "No popup raycaster");
            Check(!image.enabled && !image.raycastTarget, "Root Graphic still registered outside popup");
            Check(layer.Backdrop != null && layer.Backdrop.raycastTarget && layer.Backdrop.canvas == layer.Overlay, "Backdrop outside popup Canvas");
            Check(layer.Backdrop.color == image.color && layer.Backdrop.transform.GetSiblingIndex() == 0, "Backdrop appearance/depth changed");
            Check(!outline.enabled && layer.Backdrop.GetComponent<Outline>().effectDistance == outline.effectDistance, "Frame lost");
            Check(a.transform.parent == root.transform && ((RectTransform)layer.Backdrop.transform).anchorMax == Vector2.one, "Layout changed");
            var b = Child("HeroDetails", root.transform); b.AddComponent<Image>(); b.SetActive(false);
            UiPopupLayer.Show(b); var bLayer = b.GetComponent<UiPopupLayer>();
            Check(bLayer.Overlay.sortingOrder > layer.Overlay.sortingOrder, "Second detail under first");
            UiPopupLayer.Show(a); Check(layer.Overlay.sortingOrder > bLayer.Overlay.sortingOrder, "Already-open popup not raised");
            b.SetActive(false); UiPopupLayer.Show(b);
            Check(bLayer.Overlay.sortingOrder > layer.Overlay.sortingOrder, "Reopen behind current source");
            int previous = bLayer.Overlay.sortingOrder; UiPopupLayer.Show(b);
            Check(bLayer.Overlay.sortingOrder == previous, "Topmost refresh changes priority");
            var child = Child("EquipmentConfirm", b.transform); child.AddComponent<Image>(); child.SetActive(false);
            UiPopupLayer.Show(child); var childLayer = child.GetComponent<UiPopupLayer>();
            Check(childLayer.Overlay.sortingOrder > bLayer.Overlay.sortingOrder, "Confirmation under selector");
            UiPopupLayer.Show(b); Check(bLayer.Overlay.sortingOrder < childLayer.Overlay.sortingOrder, "Parent obscures its own child");
            child.SetActive(false); b.SetActive(false); a.SetActive(false);
            // This is EditMode: ordinary MonoBehaviours do not receive the
            // play-mode OnDisable callback. Exercise it explicitly here;
            // V0861PlayModeChecks verifies the automatic lifecycle separately.
            var disable = typeof(UiPopupLayer).GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic);
            Check(disable != null, "Missing popup lifecycle callback");
            disable.Invoke(layer, null);
            for (int i = 0; i < 500; i++)
            {
                UiPopupLayer.Show(a); Check(layer.Overlay.sortingOrder == 1000, "Native reopen ratchets");
                a.SetActive(false); disable.Invoke(layer, null);
            }
            Check(a.transform.childCount == 1, "Backdrop duplicated on reopen");
            Check(sourceCanvas.sortingOrder == 940 && hiddenCanvas.sortingOrder == 32000, "Source layer was mutated");
            Check(UiPopupLayer.Install(a) == layer, "Duplicate component installed");
            var summon = SummonUiElements.Modal("SummonShared", canvas); Canvas.ForceUpdateCanvases();
            Check(summon.GetComponent<UiPopupLayer>().Backdrop.canvas == summon.GetComponent<Canvas>(), "Shared ceremony backdrop behind screen");
            Directory.CreateDirectory("Docs/0.85.0");
            File.WriteAllText("Docs/0.85.0/domain-checks.txt", "PASS " + checks + "\nNative Canvas, blocker, nesting, inactive layers and reopen; not visual approval.\n");
            UnityEngine.Object.DestroyImmediate(root); root = null; EditorApplication.Exit(0);
        }
        catch (Exception e)
        { if (root != null) UnityEngine.Object.DestroyImmediate(root); Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static GameObject Child(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)); go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero; return go;
    }
}
