using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V099PlayModeChecks
{
    static void Capture(GachaUI owner,string name,int width,int height)
    {
        if(!SessionState.GetBool(Graphics,false))return;
        var canvas=owner.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        var mode=canvas.renderMode;var prior=canvas.worldCamera;float distance=canvas.planeDistance;
        var scaler=canvas.GetComponent<CanvasScaler>();bool enabled=scaler.enabled;float scale=canvas.scaleFactor;
        var active=RenderTexture.active;bool touch=GameInput.ForceTouchForTests;
        var node=new GameObject("TowerAcceptanceCamera");var camera=node.AddComponent<Camera>();
        var target=new RenderTexture(width,height,24);var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            GameInput.ForceTouchForTests=width==2340||width==2360;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;
            target.Create();camera.targetTexture=target;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            scaler.enabled=false;canvas.scaleFactor=Mathf.Pow(width/scaler.referenceResolution.x,1-scaler.matchWidthOrHeight)*Mathf.Pow(height/scaler.referenceResolution.y,scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases();owner.NavigationUI.TowerView.ReflowForCapture();Canvas.ForceUpdateCanvases();
            VerifyLayout(owner.NavigationUI.TowerView);camera.Render();RenderTexture.active=target;
            image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();
            string path="Docs/"+SessionState.GetString("V099.OutputVersion","0.99.0")+"/Captures/"+SessionState.GetString("V099.CaptureStamp","");Directory.CreateDirectory(path);
            File.WriteAllBytes(path+"/"+name+"-"+width+"x"+height+"-font"+PlayerAccessibility.FontPercent+".png",image.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode=mode;canvas.worldCamera=prior;canvas.planeDistance=distance;canvas.scaleFactor=scale;scaler.enabled=enabled;
            GameInput.ForceTouchForTests=touch;RenderTexture.active=active;camera.targetTexture=null;target.Release();
            UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(node);
            Canvas.ForceUpdateCanvases();owner.NavigationUI.TowerView.ReflowForCapture();
        }
    }
    static void VerifyLayout(TowerMissionView view)
    {
        foreach(var graphic in view.GetComponentsInChildren<Graphic>())Check(graphic.GetComponent<CanvasRenderer>()!=null,"Missing graphic renderer "+graphic.name);
        foreach(var text in view.GetComponentsInChildren<Text>())
        {
            if(!text.isActiveAndEnabled||string.IsNullOrEmpty(text.text))continue;
            float height=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,text.rectTransform.rect.width),10000)))/text.pixelsPerUnit;
            Check(height<=text.rectTransform.rect.height+3,"Text clipped: "+text.name+" · "+GameText.Locale+" · "+height+"/"+text.rectTransform.rect.height);
        }
        foreach(var button in view.GetComponentsInChildren<Button>())Check(((RectTransform)button.transform).rect.height>=48,"Small target "+button.name);
    }
}
