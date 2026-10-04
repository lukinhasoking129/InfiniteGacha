using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V076PlayModeChecks
{
    static readonly int[,] sizes={{1280,720},{1920,1080},{2520,1080},{2556,1179},{2360,1640}};
    static void CaptureSizes(Canvas canvas,string name)
    {
        for(int i=0;i<sizes.GetLength(0);i++)CaptureSize(canvas,name,sizes[i,0],sizes[i,1]);
    }
    static void CaptureSize(Canvas canvas,string name,int width,int height)
    {
        var mode=canvas.renderMode;var previousCamera=canvas.worldCamera;float distance=canvas.planeDistance;var previous=RenderTexture.active;
        var obj=new GameObject("ReturnCaptureCamera");var camera=obj.AddComponent<Camera>();var target=new RenderTexture(width,height,24);var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();camera.Render();
            Transform root=GameObject.Find("ReturnHub")?.transform ?? GameObject.Find("ReturnGoalsLayer")?.transform;
            if(root!=null)
            {
                foreach(var t in root.GetComponentsInChildren<Text>())
                    if(!t.canvasRenderer.cull && !string.IsNullOrEmpty(t.text))Check(t.cachedTextGenerator.characterCountVisible+1>=t.text.Length,"Truncated "+name+"/"+t.transform.parent.name+"/"+t.name+" "+width);
                var buttons=root.GetComponentsInChildren<Button>();
                foreach(var b in buttons)
                {
                    if(b.targetGraphic.canvasRenderer.cull)continue;
                    var corners=new Vector3[4];((RectTransform)b.transform).GetWorldCorners(corners);
                    var a=camera.WorldToScreenPoint(corners[0]);var z=camera.WorldToScreenPoint(corners[2]);
                    Check(z.x-a.x>=47.9f && z.y-a.y>=47.9f,"Target below 48 pixels at "+width+": "+b.name);
                }
                for(int i=0;i<buttons.Length;i++)for(int j=i+1;j<buttons.Length;j++)
                {
                    if(buttons[i].targetGraphic.canvasRenderer.cull||buttons[j].targetGraphic.canvasRenderer.cull)continue;
                    var a=new Vector3[4];var b=new Vector3[4];((RectTransform)buttons[i].transform).GetWorldCorners(a);((RectTransform)buttons[j].transform).GetWorldCorners(b);
                    Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=.001f || Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=.001f,"Overlapping targets "+buttons[i].name+"/"+buttons[j].name);
                }
            }
            RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,width,height),0,0);frame.Apply();
            File.WriteAllBytes("Docs/0.76.0/Captures/"+name+"-"+width+"x"+height+".png",frame.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode=mode;canvas.worldCamera=previousCamera;canvas.planeDistance=distance;Canvas.ForceUpdateCanvases();RenderTexture.active=previous;
            target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(frame);UnityEngine.Object.Destroy(obj);
        }
    }
}
