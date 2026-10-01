using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static partial class V065PlayModeChecks
{
    static IEnumerator Capture(string screen)
    {
        foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(2520,1080),new Vector2Int(2340,1080)})
        {
            RenderMode mode=canvas.renderMode;Camera prior=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
            var node=new GameObject("V065CaptureCamera");var camera=node.AddComponent<Camera>();
            var target=new RenderTexture(size.x,size.y,24);var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
            try
            {
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
                camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                Canvas.ForceUpdateCanvases();yield return null;
                foreach(var text in canvas.GetComponentsInChildren<Text>())text.SetAllDirty();Canvas.ForceUpdateCanvases();yield return null;
                // Cameras owned by PreviewRenderer render independently from the UI capture.
                foreach(var c in UnityEngine.Object.FindObjectsOfType<Camera>())if(c!=camera&&c.targetTexture!=null&&c.name.StartsWith("PreviewCam"))c.Render();
                Canvas.ForceUpdateCanvases();camera.Render();Audit(screen,size);
                RenderTexture.active=target;image.ReadPixels(new Rect(0,0,size.x,size.y),0,0);image.Apply();
                string path=Path.Combine(folder,screen+"-"+size.x+"x"+size.y+".png");File.WriteAllBytes(path,image.EncodeToPNG());
                int pink=0;foreach(var pixel in image.GetPixels32())if(pixel.r>230&&pixel.b>230&&pixel.g<35)pink++;
                Check(pink==0,"Error-shader magenta in "+screen);
                File.WriteAllText(path+".txt","Magenta pixels="+pink+"\nSimulated landscape layout on Windows; not device certified.");
            }
            finally
            {canvas.renderMode=mode;canvas.worldCamera=prior;canvas.planeDistance=distance;RenderTexture.active=previous;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(node);}
            yield return null;
        }
    }
    static void Audit(string screen,Vector2Int size)
    {
        Transform root=null;int sorting=-1;
        foreach(Transform child in canvas.transform)
        {
            if(!child.gameObject.activeInHierarchy)continue;
            if(child.name!="SummonCeremony"&&child.name!="EquipmentSummonCeremony"&&child.name!="SummonSpendConfirmation"&&child.name!="HeroDetailsModal"&&child.name!="EquipmentDetails")continue;
            var overlay=child.GetComponent<Canvas>();if(overlay!=null&&overlay.overrideSorting&&overlay.sortingOrder>sorting){root=child;sorting=overlay.sortingOrder;}
        }
        if(root==null)return;
        int labels=0,buttons=0;
        foreach(var text in root.GetComponentsInChildren<Text>())
        {
            if(string.IsNullOrWhiteSpace(text.text))continue;
            if(text.GetComponentInParent<ScrollRect>()!=null)continue; // Scrollable records and offscreen x10 entries are intentional.
            var rect=text.rectTransform;Check(rect.rect.width>0&&rect.rect.height>0,"Empty text "+text.name);
            // Best-fit uses actual generated metrics; character counts include markup/newline differences.
            float preferred=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(rect.rect.size))/text.pixelsPerUnit;
            if(!text.resizeTextForBestFit)Check(preferred<=rect.rect.height+3,"Truncated label "+text.name+" at "+screen);
            labels++;
        }
        var actions=root.GetComponentsInChildren<Button>();
        foreach(var b in actions)
        {
            if(!InViewport(b.transform))continue;
            Rect r=((RectTransform)b.transform).rect;
            Check(r.height>=48&&r.width>=48,"Touch target under 48 logical units: "+b.name);
            buttons++;
        }
        for(int i=0;i<actions.Length;i++)for(int j=i+1;j<actions.Length;j++)
        {
            if(!InViewport(actions[i].transform)||!InViewport(actions[j].transform))continue;
            if(actions[i].transform.IsChildOf(actions[j].transform)||actions[j].transform.IsChildOf(actions[i].transform))continue;
            Vector3[] a=new Vector3[4],b=new Vector3[4];((RectTransform)actions[i].transform).GetWorldCorners(a);((RectTransform)actions[j].transform).GetWorldCorners(b);
            Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=1||Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=1,"Overlapping buttons "+actions[i].name+" / "+actions[j].name);
        }
        File.AppendAllText(Path.Combine(folder,"layout.csv"),screen+","+size.x+","+size.y+","+labels+","+buttons+",0\n");
    }
    static bool InViewport(Transform target)
    {
        var scroll=target.GetComponentInParent<ScrollRect>();if(scroll==null)return true;
        Vector3[] c=new Vector3[4];((RectTransform)target).GetWorldCorners(c);
        return scroll.viewport.rect.Contains(scroll.viewport.InverseTransformPoint((c[0]+c[2])*.5f));
    }
    static IEnumerator CaptureBackground()
    {
        var camera=Camera.main;Check(camera!=null,"No main background camera");
        var prior=camera.targetTexture;var active=RenderTexture.active;var target=new RenderTexture(1366,768,24);
        var image=new Texture2D(1366,768,TextureFormat.RGB24,false);
        try
        {
            camera.targetTexture=target;target.Create();camera.Render();RenderTexture.active=target;
            image.ReadPixels(new Rect(0,0,1366,768),0,0);image.Apply();File.WriteAllBytes(Path.Combine(folder,"SceneBackground-Corrected.png"),image.EncodeToPNG());
            int pink=0;foreach(var p in image.GetPixels32())if(p.r>230&&p.b>230&&p.g<35)pink++;
            Check(pink==0,"Legacy ground still magenta");
            var ground=GameObject.Find("Ground").GetComponent<Renderer>().sharedMaterial;
            File.WriteAllText(Path.Combine(folder,"SceneBackground-Corrected.txt"),"Magenta pixels="+pink+"\nMaterial="+ground.name+"\nShader="+ground.shader.name+"\nPipeline="+ground.GetTag("RenderPipeline",false));
            Check(ground.shader.name=="InfiniteGacha/AnimeToonURP","Wrong ground shader");
        }
        finally{camera.targetTexture=prior;RenderTexture.active=active;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(image);}
        yield return null;
    }
}
