using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V095PlayModeChecks
{
    static void Capture(GachaUI target, string state)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        foreach (var size in new[] { new Vector2Int(1366, 768), new Vector2Int(1920, 1080), new Vector2Int(2520, 1080), new Vector2Int(2340, 1080), new Vector2Int(2556, 1179), new Vector2Int(2360, 1640) })
            CaptureAt(target, state, size);
    }
    static void CaptureAt(GachaUI target, string state, Vector2Int size)
    {
        var canvas = target.gemsText.GetComponentInParent<Canvas>(); var mode = canvas.renderMode; var previous = canvas.worldCamera; float distance = canvas.planeDistance;
        var active = RenderTexture.active; bool touch = GameInput.ForceTouchForTests;
        var node = new GameObject("SynthesisAcceptanceCamera"); var camera = node.AddComponent<Camera>();
        var rt = new RenderTexture(size.x, size.y, 24); var image = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
        try
        {
            GameInput.ForceTouchForTests = size.x == 2340 || size.x == 2556 || size.x == 2360;
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black; camera.cullingMask = 1 << canvas.gameObject.layer;
            rt.Create(); camera.targetTexture = rt; canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); target.NavigationUI.Synthesis.SendMessage("Rebuild"); Canvas.ForceUpdateCanvases();
            foreach (var g in target.NavigationUI.Synthesis.GetComponentsInChildren<Graphic>()) Check(g.GetComponent<CanvasRenderer>() != null, "Missing clipped renderer " + g.name);
            foreach (var b in target.NavigationUI.Synthesis.GetComponentsInChildren<Button>()) Check(((RectTransform)b.transform).rect.height >= 48, "Small target " + b.name);
            foreach (var t in target.NavigationUI.Synthesis.GetComponentsInChildren<Text>())
            {
                if (string.IsNullOrEmpty(t.text)) continue;
                float required = t.cachedTextGeneratorForLayout.GetPreferredHeight(t.text, t.GetGenerationSettings(t.rectTransform.rect.size)) / t.pixelsPerUnit;
                Check(required <= t.rectTransform.rect.height + 2, "Truncated " + t.name + " " + size + " " + GameText.Locale);
            }
            foreach (var group in target.NavigationUI.Synthesis.GetComponentsInChildren<HorizontalOrVerticalLayoutGroup>())
            {
                var rects = new System.Collections.Generic.List<RectTransform>();
                foreach (Transform child in group.transform)
                {
                    var element = child.GetComponent<LayoutElement>();
                    if (child.gameObject.activeInHierarchy && !(element != null && element.ignoreLayout) && child is RectTransform rect) rects.Add(rect);
                }
                for (int i = 0; i < rects.Count; i++) for (int j = i + 1; j < rects.Count; j++)
                {
                    var a = OwnRectBounds(group.transform, rects[i]);
                    var b = OwnRectBounds(group.transform, rects[j]);
                    float x = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x);
                    float y = Mathf.Min(a.max.y, b.max.y) - Mathf.Max(a.min.y, b.min.y);
                    Check(x <= 2 || y <= 2, "Overlapping layout siblings " + rects[i].name + "/" + rects[j].name + " " + size);
                }
            }
            camera.Render(); RenderTexture.active = rt; image.ReadPixels(new Rect(0, 0, size.x, size.y), 0, 0); image.Apply();
            string captureRoot = Path.Combine(ReportRoot, "Captures"); Directory.CreateDirectory(captureRoot);
            File.WriteAllBytes(Path.Combine(captureRoot, state + "-" + GameText.Locale + "-" + size.x + "x" + size.y + ".png"), image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = previous; canvas.planeDistance = distance; GameInput.ForceTouchForTests = touch; RenderTexture.active = active;
            camera.targetTexture = null; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(image); UnityEngine.Object.DestroyImmediate(node);
            target.NavigationUI.Synthesis.SendMessage("Rebuild");
        }
    }
    static Bounds OwnRectBounds(Transform parent, RectTransform rect)
    {
        // Scroll content legitimately extends beyond its clipped viewport.
        // Compare each sibling's own rectangle, not all descendant geometry.
        var corners = new Vector3[4]; rect.GetWorldCorners(corners);
        var bounds = new Bounds(parent.InverseTransformPoint(corners[0]), Vector3.zero);
        for (int i = 1; i < 4; i++) bounds.Encapsulate(parent.InverseTransformPoint(corners[i]));
        return bounds;
    }
}
