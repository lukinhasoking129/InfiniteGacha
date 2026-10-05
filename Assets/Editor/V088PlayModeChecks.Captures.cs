using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V088PlayModeChecks
{
    static void Capture(GachaUI ui, string name, int width, int height)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        string folder = "Docs/0.88.0/Captures"; Directory.CreateDirectory(folder);
        var canvas = ui.gemsText.GetComponentInParent<Canvas>(); var mode = canvas.renderMode;
        var previous = canvas.worldCamera; float distance = canvas.planeDistance; var active = RenderTexture.active;
        var go = new GameObject("EquipmentFamilyAcceptanceCamera"); var camera = go.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24); var frame = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases();
            foreach (string control in new[] { "CategoryFilter", "TypeFilter", "EquipmentOrder" })
            {
                var button = Named(control); var rect = (RectTransform)button.transform; var text = button.GetComponentInChildren<Text>();
                Check(rect.rect.height >= 48, "Filter target too small");
                float needed = text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, text.GetGenerationSettings(text.rectTransform.rect.size)) / text.pixelsPerUnit;
                Check(needed <= text.rectTransform.rect.height + 3, "Filter label truncated " + control);
            }
            camera.Render(); RenderTexture.active = target; frame.ReadPixels(new Rect(0, 0, width, height), 0, 0); frame.Apply();
            File.WriteAllBytes(Path.Combine(folder, name + "-" + width + "x" + height + ".png"), frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = previous; canvas.planeDistance = distance;
            Canvas.ForceUpdateCanvases(); RenderTexture.active = active; camera.targetTexture = null; target.Release();
            Object.DestroyImmediate(target); Object.DestroyImmediate(frame); Object.DestroyImmediate(go);
        }
    }
}
