using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V080PlayModeChecks
{
    static readonly int[,] sizes = { {1280,720}, {1920,1080}, {2520,1080}, {2556,1179} };
    static void Capture(GachaUI ui, string name)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        Directory.CreateDirectory("Docs/0.80.0/Captures");
        for (int i = 0; i < sizes.GetLength(0); i++) CaptureSize(ui.gemsText.GetComponentInParent<Canvas>(), name, sizes[i,0], sizes[i,1]);
    }
    static void CaptureSize(Canvas canvas, string name, int width, int height)
    {
        var mode = canvas.renderMode; var oldCamera = canvas.worldCamera; float distance = canvas.planeDistance; var oldTarget = RenderTexture.active;
        var obj = new GameObject("Acceptance80Camera"); var camera = obj.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24); var frame = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render();
            var root = GameObject.Find("SummonSpendConfirmation") ?? GameObject.Find("PreparationSuggestionModal") ?? GameObject.Find("PreparationLeadership");
            if (root != null)
            {
                if (root.name == "PreparationLeadership")
                {
                    var scroll = GameObject.Find("PreparationTeamRows")?.GetComponent<ScrollRect>();
                    if (scroll != null)
                    {
                        var bounds = new Vector3[4]; scroll.viewport.GetWorldCorners(bounds);
                        for (int slot = 0; slot < Mathf.Min(2, scroll.content.childCount); slot++)
                        {
                            var member = scroll.content.GetChild(slot) as RectTransform;
                            if (!member.gameObject.activeInHierarchy) continue;
                            var corners = new Vector3[4]; member.GetWorldCorners(corners);
                            Check(corners[0].y >= bounds[0].y - .001f && corners[2].y <= bounds[2].y + .001f, "Clipped preparation member " + slot + " at " + width);
                            Check(camera.WorldToScreenPoint(corners[2]).y - camera.WorldToScreenPoint(corners[0]).y >= 47.9f, "Small preparation member target at " + width);
                        }
                    }
                }
                foreach (var text in root.GetComponentsInChildren<Text>())
                    if (!text.canvasRenderer.cull && !string.IsNullOrEmpty(text.text))
                        Check(text.cachedTextGenerator.characterCountVisible + 1 >= text.text.Length, "Truncated " + root.name + "/" + text.name + " at " + width);
                var buttons = root.GetComponentsInChildren<Button>();
                for (int i = 0; i < buttons.Length; i++)
                {
                    var a = new Vector3[4]; ((RectTransform)buttons[i].transform).GetWorldCorners(a);
                    var min = camera.WorldToScreenPoint(a[0]); var max = camera.WorldToScreenPoint(a[2]);
                    Check(max.x - min.x >= 47.9f && max.y - min.y >= 47.9f, "Target below 48 pixels: " + buttons[i].name + " at " + width);
                    for (int j = i + 1; j < buttons.Length; j++)
                    {
                        var b = new Vector3[4]; ((RectTransform)buttons[j].transform).GetWorldCorners(b);
                        Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x) <= .001f || Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y) <= .001f, "Overlapping controls");
                    }
                }
            }
            RenderTexture.active = target; frame.ReadPixels(new Rect(0,0,width,height),0,0); frame.Apply();
            File.WriteAllBytes("Docs/0.80.0/Captures/" + name + "-" + width + "x" + height + ".png", frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = oldCamera; canvas.planeDistance = distance; Canvas.ForceUpdateCanvases();
            RenderTexture.active = oldTarget; target.Release();
            UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(frame); UnityEngine.Object.Destroy(obj);
        }
    }
}
