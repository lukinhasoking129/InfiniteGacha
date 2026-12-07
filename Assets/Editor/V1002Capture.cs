using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static class V1002Capture
{
    public static string Folder;
    public static void Save(GachaUI owner,string name,int width,int height,Action reflow)
    {
        var canvas=owner.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        var mode=canvas.renderMode;var prior=canvas.worldCamera;float distance=canvas.planeDistance;
        var scaler=canvas.GetComponent<CanvasScaler>();bool enabled=scaler.enabled;float scale=canvas.scaleFactor;
        var active=RenderTexture.active;var node=new GameObject("NavigationPolishEvidenceCamera");var camera=node.AddComponent<Camera>();
        var target=new RenderTexture(width,height,24);var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;
            target.Create();camera.targetTexture=target;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            scaler.enabled=false;canvas.scaleFactor=Mathf.Pow(width/scaler.referenceResolution.x,1-scaler.matchWidthOrHeight)*Mathf.Pow(height/scaler.referenceResolution.y,scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases();reflow();Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
            image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();Directory.CreateDirectory(Folder);
            File.WriteAllBytes(Folder+"/"+name+"-"+width+"x"+height+".png",image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode=mode;canvas.worldCamera=prior;canvas.planeDistance=distance;canvas.scaleFactor=scale;scaler.enabled=enabled;
            RenderTexture.active=active;camera.targetTexture=null;target.Release();
            UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(node);
        }
    }
}
