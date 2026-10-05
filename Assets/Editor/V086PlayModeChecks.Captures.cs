using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V086PlayModeChecks
{
    static void Capture(GachaUI ui, string name)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        Directory.CreateDirectory(captureFolder);
        var canvas = ui.gemsText.GetComponentInParent<Canvas>(); var mode = canvas.renderMode;
        var previous = canvas.worldCamera; float distance = canvas.planeDistance; var active = RenderTexture.active;
        var go = new GameObject("ThreatAcceptanceCamera"); var camera = go.AddComponent<Camera>();
        var target = new RenderTexture(1920, 1080, 24); var frame = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = target;
            frame.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); frame.Apply();
            File.WriteAllBytes(Path.Combine(captureFolder, name + ".png"), frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = previous; canvas.planeDistance = distance;
            Canvas.ForceUpdateCanvases(); RenderTexture.active = active; target.Release();
            Object.Destroy(target); Object.Destroy(frame); Object.Destroy(go);
        }
    }
}
