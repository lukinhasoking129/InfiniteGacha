using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V066PlayModeChecks
{
    static IEnumerator Capture(string screen,string rootName)
    {
        foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2340,1080),new Vector2Int(2520,1080)})
        {
            RenderMode mode=canvas.renderMode;Camera prior=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var node=new GameObject("V066CaptureCamera");var camera=node.AddComponent<Camera>();
            var target=new RenderTexture(size.x,size.y,24);var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
            try
            {
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
                camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                Canvas.ForceUpdateCanvases();yield return null;
                foreach(var text in canvas.GetComponentsInChildren<Text>())text.SetAllDirty();Canvas.ForceUpdateCanvases();yield return null;
                foreach(var c in UnityEngine.Object.FindObjectsOfType<Camera>())if(c!=camera&&c.targetTexture!=null&&c.name.StartsWith("PreviewCam"))c.Render();
                Canvas.ForceUpdateCanvases();camera.Render();Audit(screen,rootName,size);
                RenderTexture.active=target;image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();
                File.WriteAllBytes(Path.Combine(folder,screen+"-"+size.x+"x"+size.y+".png"),image.EncodeToPNG());
                int changed=0;foreach(var p in image.GetPixels32())if(p.r>30||p.g>30||p.b>30)changed++;
                Check(changed>size.x*size.y/20,"Empty capture "+screen);
            }
            finally
            {canvas.renderMode=mode;canvas.worldCamera=prior;canvas.planeDistance=distance;RenderTexture.active=previous;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(node);}
            yield return null;
        }
    }
    static void Audit(string screen,string rootName,Vector2Int size)
    {
        var root=GameObject.Find(rootName);Check(root!=null,"Capture root missing");int labels=0,buttons=0;
        foreach(var text in root.GetComponentsInChildren<Text>())
        {
            if(text.name!="DemandProgress"&&text.name!="ProgressAndAction")continue;
            if(!FullyVisible(text.rectTransform))continue;
            var rect=text.rectTransform;float height=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(rect.rect.size))/text.pixelsPerUnit;
            Check(height<=rect.rect.height+2,"Demand text truncated: "+screen+" / "+text.name+" "+height+" > "+rect.rect.height);
            Check(!text.text.Contains("{current}")&&!text.text.Contains("{target}"),"Unresolved demand variables");labels++;
        }
        foreach(var b in root.GetComponentsInChildren<Button>())
        {
            if(!b.name.StartsWith("Demand")&&b.name!="TeamDemands")continue;
            if(!FullyVisible((RectTransform)b.transform))continue;
            var rect=((RectTransform)b.transform).rect;Check(rect.width>=48&&rect.height>=48,"Small touch target "+b.name);buttons++;
            foreach(var text in root.GetComponentsInChildren<Text>())
            {
                if(text.name!="DemandProgress"&&text.name!="ProgressAndAction")continue;
                Vector3[] a=new Vector3[4],c=new Vector3[4];((RectTransform)b.transform).GetWorldCorners(a);text.rectTransform.GetWorldCorners(c);
                Check(Mathf.Min(a[2].x,c[2].x)-Mathf.Max(a[0].x,c[0].x)<=1||Mathf.Min(a[2].y,c[2].y)-Mathf.Max(a[0].y,c[0].y)<=1,"Demand button overlaps advice");
            }
        }
        File.AppendAllText(Path.Combine(folder,"layout.csv"),screen+","+size.x+","+size.y+","+labels+","+buttons+",0\n");
    }
    static bool FullyVisible(RectTransform rect)
    {
        var scroll=rect.GetComponentInParent<ScrollRect>();if(scroll==null)return true;
        Vector3[] corners=new Vector3[4];rect.GetWorldCorners(corners);
        foreach(var corner in corners)if(!scroll.viewport.rect.Contains(scroll.viewport.InverseTransformPoint(corner)))return false;
        return true;
    }
}
