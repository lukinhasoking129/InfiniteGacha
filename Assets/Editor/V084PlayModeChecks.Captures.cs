using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V084PlayModeChecks
{
    static void Capture(GachaUI ui,string name)
    {
        if(!SessionState.GetBool(Graphics,false))return;
        Directory.CreateDirectory("Docs/0.84.0/Captures");
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2340,1080)})
        {
            var canvas=ui.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;var previous=canvas.worldCamera;float distance=canvas.planeDistance;
            var active=RenderTexture.active;var go=new GameObject("FarmAcceptanceCamera");var camera=go.AddComponent<Camera>();
            var target=new RenderTexture(size.x,size.y,24);var frame=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
            try
            {
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;
                camera.targetTexture=target;target.Create();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
                frame.ReadPixels(new Rect(0,0,size.x,size.y),0,0);frame.Apply();
                File.WriteAllBytes("Docs/0.84.0/Captures/"+name+"-"+size.x+"x"+size.y+".png",frame.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;Canvas.ForceUpdateCanvases();
                RenderTexture.active=active;target.Release();Object.Destroy(target);Object.Destroy(frame);Object.Destroy(go);
            }
        }
        // These are actual current-state locked/unlocked captures, NOT an old
        // executable's before screenshot or real Android/iOS device evidence.
    }
}
