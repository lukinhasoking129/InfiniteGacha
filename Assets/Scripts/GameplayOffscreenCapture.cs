using System;
using System.IO;
using UnityEngine;

/// Explicit full-game render for hidden validation processes. Measures an offscreen
/// workload, NOT window presentation/vsync latency. No use outside isolated probes.
public sealed class GameplayOffscreenCapture : IDisposable
{
    readonly Canvas canvas;
    readonly RenderMode previousMode;
    readonly Camera previousCamera;
    readonly float previousDistance;
    readonly Camera composite;
    readonly RenderTexture target;
    Camera[] sceneCameras;
    public GameplayOffscreenCapture(Canvas canvas)
    {
        this.canvas = canvas; previousMode = canvas.renderMode;
        previousCamera = canvas.worldCamera; previousDistance = canvas.planeDistance;
        composite = new GameObject("ValidationComposite").AddComponent<Camera>();
        composite.enabled = false; composite.clearFlags = CameraClearFlags.SolidColor;
        composite.backgroundColor = Color.black; composite.cullingMask = 1 << canvas.gameObject.layer;
        target = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32) { name = "ValidationComposite1920" };
        target.Create(); composite.targetTexture = target;
        canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = composite; canvas.planeDistance = 1;
        RefreshCameras();
    }
    public void RefreshCameras() { sceneCameras = UnityEngine.Object.FindObjectsOfType<Camera>(); }
    public void Render()
    {
        // Explicitly refresh game-owned world/portrait RTs even when Windows
        // skips automatic rendering of a hidden window. Do not create duplicate cameras.
        foreach (Camera camera in sceneCameras)
            if (camera != null && camera != composite && camera.isActiveAndEnabled && camera.targetTexture != null)
                camera.Render();
        Canvas.ForceUpdateCanvases(); composite.Render();
    }
    public void Capture(string path)
    {
        Render();
        var previous = RenderTexture.active;
        var frame = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        try
        {
            RenderTexture.active = target;
            frame.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); frame.Apply();
            var pixels = frame.GetPixels32(); int min = 255, max = 0, distinct = 0;
            for (int i = 0; i < pixels.Length; i += 97)
            {
                int light = (pixels[i].r * 54 + pixels[i].g * 183 + pixels[i].b * 19) >> 8;
                min = Math.Min(min, light); max = Math.Max(max, light); if (light > 12) distinct++;
            }
            if (max - min < 32 || distinct < 200) throw new InvalidOperationException("Empty rendered benchmark image: " + path);
            File.WriteAllBytes(path, frame.EncodeToPNG());
        }
        finally { RenderTexture.active = previous; UnityEngine.Object.Destroy(frame); }
    }
    public void Dispose()
    {
        canvas.renderMode = previousMode; canvas.worldCamera = previousCamera; canvas.planeDistance = previousDistance;
        target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(composite.gameObject);
    }
}
