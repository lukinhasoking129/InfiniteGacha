using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V077PlayModeChecks
{
    static readonly int[,] sizes={{1280,720},{1920,1080},{2520,1080},{2556,1179},{2360,1640}};
    static void Capture(GachaUI ui,string name)
    {
        if(!SessionState.GetBool(Graphics,false))return;Directory.CreateDirectory("Docs/0.77.0/Captures");
        for(int i=0;i<sizes.GetLength(0);i++)CaptureSize(ui.gemsText.GetComponentInParent<Canvas>(),name,sizes[i,0],sizes[i,1]);
    }
    static void CaptureSize(Canvas canvas,string name,int width,int height)
    {
        var mode=canvas.renderMode;var oldCamera=canvas.worldCamera;float distance=canvas.planeDistance;var oldTarget=RenderTexture.active;
        var obj=new GameObject("PrologueCaptureCamera");var camera=obj.AddComponent<Camera>();var target=new RenderTexture(width,height,24);var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();camera.Render();
            Transform root=Find("FtuePrologueTransition")?.transform??Find("TutorialSkipConfirmation")?.transform??Find("PrologueReplayConfirmation")?.transform;
            if(root!=null)
            {
                foreach(var t in root.GetComponentsInChildren<Text>())if(!t.canvasRenderer.cull&&!string.IsNullOrEmpty(t.text))
                    Check(t.cachedTextGenerator.characterCountVisible+1>=t.text.Length,"Truncated "+name+"/"+t.name+" at "+width);
                var buttons=root.GetComponentsInChildren<Button>();
                for(int i=0;i<buttons.Length;i++)
                {
                    var a=new Vector3[4];((RectTransform)buttons[i].transform).GetWorldCorners(a);
                    var min=camera.WorldToScreenPoint(a[0]);var max=camera.WorldToScreenPoint(a[2]);
                    Check(max.x-min.x>=47.9f&&max.y-min.y>=47.9f,"Target below 48 pixels: "+buttons[i].name+" at "+width);
                    for(int j=i+1;j<buttons.Length;j++)
                    {
                        var b=new Vector3[4];((RectTransform)buttons[j].transform).GetWorldCorners(b);
                        Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=.001f||Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=.001f,"Overlapping "+buttons[i].name+"/"+buttons[j].name);
                    }
                }
            }
            RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,width,height),0,0);frame.Apply();File.WriteAllBytes("Docs/0.77.0/Captures/"+name+"-"+width+"x"+height+".png",frame.EncodeToPNG());
        }
        finally{canvas.renderMode=mode;canvas.worldCamera=oldCamera;canvas.planeDistance=distance;Canvas.ForceUpdateCanvases();RenderTexture.active=oldTarget;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(frame);UnityEngine.Object.Destroy(obj);}
    }
}
