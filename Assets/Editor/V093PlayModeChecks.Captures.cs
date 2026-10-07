using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V093PlayModeChecks
{
    static void Capture(GachaUI ui,string state)
    {
        if(!SessionState.GetBool(Graphics,false))return;
        bool selection=state=="Heroes"||state=="Equipment"||state=="Advanced"||state=="Premium"||state=="Probabilities"||state=="Presentation"||state=="HeroCapacityBlocked"||state=="EquipmentGuarantee"||state=="AltarDetails";
        var sizes=selection?new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2340,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)}:new[]{new Vector2Int(1920,1080),new Vector2Int(2340,1080)};
        foreach(string locale in selection?new[]{"pt-BR","en",GameText.PseudoLocale}:new[]{"pt-BR"})foreach(var size in sizes)CaptureAt(ui,state,locale,size);
        if(state=="Heroes"||state=="Presentation")
        {int font=PlayerAccessibility.FontPercent;PlayerAccessibility.SetFontPercent(150);CaptureAt(ui,state+"-Font150",GameText.PseudoLocale,new Vector2Int(1920,1080));CaptureAt(ui,state+"-Font150",GameText.PseudoLocale,new Vector2Int(2340,1080));PlayerAccessibility.SetFontPercent(font);}
        GameText.SetLocale("pt-BR",false);
    }
    static void CaptureAt(GachaUI ui,string state,string locale,Vector2Int size)
    {
        var canvas=ui.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;var previous=canvas.worldCamera;float distance=canvas.planeDistance;
        bool touch=GameInput.ForceTouchForTests;var active=RenderTexture.active;var node=new GameObject("SummonAcceptanceCamera");var camera=node.AddComponent<Camera>();
        var target=new RenderTexture(size.x,size.y,24);var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
        try
        {
            GameText.SetLocale(locale,false);GameInput.ForceTouchForTests=size.x==2340||size.x==2556||size.x==2360;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();ui.SummonHub.RebuildLayoutNow();
            foreach(var summary in UnityEngine.Object.FindObjectsOfType<SummonResultLayout>())summary.Reflow();Canvas.ForceUpdateCanvases();
            if(Output=="Docs/0.94.0"&&state=="AltarDetails")
            {
                var root=ui.SummonHub.transform.Find("SummonSafeArea/SummonLayout");
                foreach(Transform child in root)Debug.Log("V094_LAYOUT "+locale+" "+size+" "+child.name+" "+((RectTransform)child).rect.size+" preferred="+LayoutUtility.GetPreferredHeight((RectTransform)child));
                foreach(var button in ui.SummonHub.GetComponentsInChildren<Button>())Debug.Log("V094_BUTTON "+button.name+" "+((RectTransform)button.transform).rect.size+" preferred="+LayoutUtility.GetPreferredHeight((RectTransform)button.transform));
            }
            if(!ui.Ceremony.Busy&&!ui.EquipmentSummons.Ceremony.Busy)ValidateSelection(ui.SummonHub);
            else
            {var ceremony=GameObject.Find(ui.Ceremony.Busy?"SummonCeremony":"EquipmentSummonCeremony");ValidateCeremonyActions(ceremony.transform);}
            camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();Directory.CreateDirectory(Output+"/Captures");
            File.WriteAllBytes(Output+"/Captures/"+state+"-"+locale+"-"+size.x+"x"+size.y+".png",image.EncodeToPNG());
        }
        finally
        {canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;GameInput.ForceTouchForTests=touch;RenderTexture.active=active;camera.targetTexture=null;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(node);ui.SummonHub.RebuildLayoutNow();}
    }
    static void ValidateSelection(SummonHubView view)
    {
        foreach(var text in view.GetComponentsInChildren<Text>())
        {
            if(string.IsNullOrEmpty(text.text))continue;
            float preferred=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(text.rectTransform.rect.size))/text.pixelsPerUnit;
            Check(preferred<=text.rectTransform.rect.height+2,"Truncated "+text.transform.parent.name+"/"+text.name+" "+GameText.Locale+" required="+preferred+" height="+text.rectTransform.rect.height);
        }
        foreach(var graphic in view.GetComponentsInChildren<Graphic>())Check(graphic.GetComponent<CanvasRenderer>()!=null,"Missing CanvasRenderer "+graphic.name);
        foreach(var button in view.GetComponentsInChildren<Button>())Check(((RectTransform)button.transform).rect.height>=48,"Touch target "+button.name);
        var layout=view.transform.Find("SummonSafeArea/SummonLayout");Rect prior=new Rect();bool first=true;
        foreach(Transform child in layout)
        {if(!child.gameObject.activeSelf)continue;var corners=new Vector3[4];((RectTransform)child).GetWorldCorners(corners);var bounds=new Rect(corners[0],corners[2]-corners[0]);if(!first)Check(!prior.Overlaps(bounds,true),"Overlapping "+child.name);prior=bounds;first=false;}
    }
    public static void CapturePolish(GachaUI ui,string state)=>Capture(ui,state);
    static void ValidateCeremonyActions(Transform root)
    {
        foreach(var button in root.GetComponentsInChildren<Button>())
        {var r=((RectTransform)button.transform).rect;Check(r.height>=48&&r.width>=48,"Ceremony touch target "+button.name+" "+r.size);}
    }
}
