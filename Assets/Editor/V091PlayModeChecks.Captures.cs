using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V091PlayModeChecks
{
    static void Capture(GachaUI ui,string state)
    {
        if(!SessionState.GetBool(Graphics,false))return;
        foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
        foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(2520,1080),new Vector2Int(2340,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
            CaptureAt(ui,state,locale,size);
    }
    static void CaptureAt(GachaUI ui,string state,string locale,Vector2Int size)
    {
        GameText.SetLocale(locale,false);var canvas=ui.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;var previous=canvas.worldCamera;float distance=canvas.planeDistance;
        var active=RenderTexture.active;var node=new GameObject("HeroRosterAcceptanceCamera");var camera=node.AddComponent<Camera>();
        var target=new RenderTexture(size.x,size.y,24);var frame=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
        bool previousTouch=GameInput.ForceTouchForTests;
        try
        {
            GameInput.ForceTouchForTests=size.x==2340 || size.x==2556 || size.x==2360;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();ui.NavigationUI.HeroCollection.RebuildLayoutNow();
            if(state=="Selected")ui.NavigationUI.HeroCollection.Select(ui.NavigationUI.HeroCollection.Selected);
            Canvas.ForceUpdateCanvases();
            checks+=V0911PlayModeChecks.ValidateLayout(ui.NavigationUI.HeroCollection);
            foreach(var button in ui.NavigationUI.HeroCollection.GetComponentsInChildren<Button>())
            {
                if(button.GetComponentInParent<RectMask2D>()!=null)continue;
                var rect=(RectTransform)button.transform;Check(rect.rect.height>=48,"Small target "+button.name);
                var caption=button.GetComponentInChildren<Text>();if(caption==null)continue;
                float required=caption.cachedTextGeneratorForLayout.GetPreferredHeight(caption.text,caption.GetGenerationSettings(caption.rectTransform.rect.size))/caption.pixelsPerUnit;
                Check(required<=caption.rectTransform.rect.height+2,"Truncated label "+button.name+" "+locale+" "+size);
            }
            camera.Render();RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,size.x,size.y),0,0);frame.Apply();
            Directory.CreateDirectory(folder+"/Captures");File.WriteAllBytes(folder+"/Captures/"+state+"-"+locale+"-"+size.x+"x"+size.y+".png",frame.EncodeToPNG());
        }
        finally
        {
            GameInput.ForceTouchForTests=previousTouch;canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;Canvas.ForceUpdateCanvases();ui.NavigationUI.HeroCollection.RebuildLayoutNow();RenderTexture.active=active;camera.targetTexture=null;
            target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(frame);UnityEngine.Object.DestroyImmediate(node);
        }
    }
}
