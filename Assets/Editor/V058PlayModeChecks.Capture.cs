using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V058PlayModeChecks
{
    static void Capture(string name, int width, int height, Transform panel, bool validate)
    {
        var mode = canvas.renderMode; var oldCamera = canvas.worldCamera; float distance = canvas.planeDistance;
        var prior = RenderTexture.active; var go = new GameObject("GuardianCaptureCamera"); var camera = go.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32); var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render();
            if (validate)
            {
                Check(panel != null, "Missing panel");
                foreach (var text in panel.GetComponentsInChildren<Text>())
                    if (!text.canvasRenderer.cull && !string.IsNullOrEmpty(text.text))
                        Check(text.cachedTextGenerator.characterCountVisible + 1 >= text.text.Length, "Truncated: " + text.name + " / " + width);
                var buttons = panel.GetComponentsInChildren<Button>();
                for (int i = 0; i < buttons.Length; i++)
                {
                    var rect = (RectTransform)buttons[i].transform; Check(rect.rect.width >= 48 && rect.rect.height >= 48, "Small target: " + buttons[i].name + " " + rect.rect.size);
                    var a = Corners(rect);
                    for (int j = i + 1; j < buttons.Length; j++)
                    {
                        var b = Corners((RectTransform)buttons[j].transform);
                        Check(Mathf.Min(a[2].x, b[2].x) - Mathf.Max(a[0].x, b[0].x) <= .001f || Mathf.Min(a[2].y, b[2].y) - Mathf.Max(a[0].y, b[0].y) <= .001f,
                            "Overlapping: " + buttons[i].name + " / " + buttons[j].name);
                    }
                }
            }
            RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
            File.WriteAllBytes(folder + "/" + name + "-" + width + "x" + height + ".png", image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = oldCamera; canvas.planeDistance = distance; Canvas.ForceUpdateCanvases(); RenderTexture.active = prior;
            target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); UnityEngine.Object.Destroy(go);
        }
    }
    static Vector3[] Corners(RectTransform rect) { var points = new Vector3[4]; rect.GetWorldCorners(points); return points; }
}
