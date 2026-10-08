using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V096PlayModeChecks
{
    public static void CapturePolishState(GachaUI target,string state) => CaptureAt(target,state,new Vector2Int(1920,1080));
    static void Capture(GachaUI target,string state)
    {
        if(!UnityEditor.SessionState.GetBool(Graphics,false))return;
        foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(2520,1080),new Vector2Int(2340,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})CaptureAt(target,state,size);
    }
    static void CaptureAt(GachaUI target,string state,Vector2Int size)
    {
        // Direct single-resolution calls must obey the same graphics guard as
        // Capture(). A null-device headless run cannot produce visual evidence.
        if(!UnityEditor.SessionState.GetBool(Graphics,false))return;
        var canvas=target.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;var previous=canvas.worldCamera;float distance=canvas.planeDistance;
        var scaler=canvas.GetComponent<CanvasScaler>();bool scalerEnabled=scaler.enabled;float scale=canvas.scaleFactor;
        var node=new GameObject("BaseHudAcceptanceCamera");var camera=node.AddComponent<Camera>();var rt=new RenderTexture(size.x,size.y,24);var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);var active=RenderTexture.active;
        bool touch=GameInput.ForceTouchForTests;
        try
        {
            GameInput.ForceTouchForTests=size.x==2340||size.x==2556||size.x==2360;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;
            rt.Create();camera.targetTexture=rt;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            // A camera render in the same frame does not run CanvasScaler.Update.
            // Use the production reference/match rule for this target, not the batch GameView size.
            scaler.enabled=false;canvas.scaleFactor=Mathf.Pow(size.x/scaler.referenceResolution.x,1-scaler.matchWidthOrHeight)*Mathf.Pow(size.y/scaler.referenceResolution.y,scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases();target.NavigationUI.BaseHud.Layout();Canvas.ForceUpdateCanvases();
            foreach(var context in target.NavigationUI.BaseHud.transform.parent.GetComponentsInChildren<NexusHudContextLayout>())context.Apply();Canvas.ForceUpdateCanvases();
            target.NavigationUI.AudioWorldView.RenderHudValidationFrame();
            if(state=="building" && size.x==1920)
            {
                var context=target.NavigationUI.BaseHud.transform.parent.Find("BuildingContext") as RectTransform;
                Check(context!=null && context.rect.height<((RectTransform)canvas.transform).rect.height*.5f,"Collapsed building context remains oversized at 1080p");
            }
            foreach(var g in target.NavigationUI.BaseHud.GetComponentsInChildren<Graphic>())Check(g.GetComponent<CanvasRenderer>()!=null,"Missing clipped renderer "+g.name);
            foreach(var b in target.NavigationUI.BaseHud.GetComponentsInChildren<Button>())Check(((RectTransform)b.transform).rect.height>=48,"Small HUD target "+b.name);
            foreach(var t in target.NavigationUI.BaseHud.GetComponentsInChildren<Text>())
            {
                if(string.IsNullOrEmpty(t.text))continue;
                float required=t.cachedTextGeneratorForLayout.GetPreferredHeight(t.text,t.GetGenerationSettings(t.rectTransform.rect.size))/t.pixelsPerUnit;
                Check(required<=t.rectTransform.rect.height+2,"Truncated "+t.transform.parent.name+"/"+t.name+" "+size+" "+GameText.Locale+" required="+required+" actual="+t.rectTransform.rect.height);
            }
            string folder="Docs/"+UnityEditor.SessionState.GetString("V096.OutputVersion","0.96.0");
            camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();Directory.CreateDirectory(folder+"/Captures");
            File.WriteAllBytes(folder+"/Captures/"+state+"-"+GameText.Locale+"-"+size.x+"x"+size.y+".png",image.EncodeToPNG());
            if(state=="normal")RecordCoverage(target.NavigationUI.BaseHud,canvas,size);
        }
        finally
        {
            canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;canvas.scaleFactor=scale;scaler.enabled=scalerEnabled;GameInput.ForceTouchForTests=touch;RenderTexture.active=active;
            camera.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(image);UnityEngine.Object.DestroyImmediate(node);target.NavigationUI.BaseHud.Layout();
        }
    }
    static void RecordCoverage(NexusBaseHudView hud,Canvas canvas,Vector2Int size)
    {
        var area=(RectTransform)canvas.transform;var rects=new List<Rect>();var corners=new Vector3[4];
        foreach(var r in hud.Footprint)
        {
            if(!r.gameObject.activeInHierarchy)continue;r.GetWorldCorners(corners);var low=area.InverseTransformPoint(corners[0]);var high=area.InverseTransformPoint(corners[2]);rects.Add(Rect.MinMaxRect(low.x,low.y,high.x,high.y));
        }
        int covered=0;const int width=192,height=108;
        for(int x=0;x<width;x++)for(int y=0;y<height;y++)
        {
            var p=new Vector2(Mathf.Lerp(area.rect.xMin,area.rect.xMax,(x+.5f)/width),Mathf.Lerp(area.rect.yMin,area.rect.yMax,(y+.5f)/height));
            foreach(var r in rects)if(r.Contains(p)){covered++;break;}
        }
        string path="Docs/"+UnityEditor.SessionState.GetString("V096.OutputVersion","0.96.0")+"/hud-coverage.csv";if(!File.Exists(path))File.WriteAllText(path,"width,height,hud_percent,world_unobstructed_percent,method\n");
        float pct=100f*covered/(width*height);File.AppendAllText(path,size.x+","+size.y+","+pct.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+","+(100-pct).ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+",native_rect_union_sampling_192x108\n");
    }
}
