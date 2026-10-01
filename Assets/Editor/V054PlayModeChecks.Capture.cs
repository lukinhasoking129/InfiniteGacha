using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V054PlayModeChecks
{
    static void CaptureSet(Canvas canvas, string name)
    {
        Capture(canvas, name, 1280, 720);
        Capture(canvas, name, 1920, 1080);
        Capture(canvas, name, 2556, 1179);
        Capture(canvas, name, 2360, 1640);
        Capture(canvas, name, 2520, 1080);
    }
    static void Capture(Canvas canvas, string name, int width, int height)
    {
        string path = Path.Combine(folder, name + "-" + width + "x" + height + ".png");
        RenderMode mode = canvas.renderMode; Camera previousCamera = canvas.worldCamera; float distance = canvas.planeDistance;
        RenderTexture previous = RenderTexture.active;
        var obj = new GameObject("FtueCaptureCamera"); Camera camera = obj.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
        var frame = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
            camera.cullingMask = 1 << canvas.gameObject.layer; camera.targetTexture = target; target.Create();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            Canvas.ForceUpdateCanvases(); camera.Render();
            foreach (Text text in canvas.GetComponentsInChildren<Text>())
                if ((HasParent(text.transform,"Ftue") || HasParent(text.transform,"Tutorial")) && !text.canvasRenderer.cull && !string.IsNullOrEmpty(text.text))
                    Check(text.cachedTextGenerator.characterCountVisible + 1 >= text.text.Length, "Truncated FTUE text " + text.name + " at " + width);
            foreach (Transform child in canvas.transform)
                if (child.name.StartsWith("Ftue") || child.name.StartsWith("Tutorial")) AuditButtons(child);
            RenderTexture.active = target; frame.ReadPixels(new Rect(0,0,width,height),0,0); frame.Apply();
            File.WriteAllBytes(path, frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = previousCamera; canvas.planeDistance = distance;
            Canvas.ForceUpdateCanvases();
            RenderTexture.active = previous; target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(frame); UnityEngine.Object.Destroy(obj);
        }
    }
    static void AuditButtons(Transform root)
    {
        Button[] buttons = root.GetComponentsInChildren<Button>();
        for (int i=0; i<buttons.Length; i++) for(int j=i+1; j<buttons.Length; j++)
        {
            if(buttons[i].targetGraphic.canvasRenderer.cull || buttons[j].targetGraphic.canvasRenderer.cull) continue;
            Vector3[] a=new Vector3[4], b=new Vector3[4];
            ((RectTransform)buttons[i].transform).GetWorldCorners(a); ((RectTransform)buttons[j].transform).GetWorldCorners(b);
            Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=1 || Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=1,
                "Overlapping FTUE buttons " + buttons[i].name + "/" + buttons[j].name);
        }
    }
}
