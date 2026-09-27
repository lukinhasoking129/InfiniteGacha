using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V055PlayModeChecks
{
    static void Capture(string name,int width,int height)
    {
        var mode=canvas.renderMode; var previousCamera=canvas.worldCamera; float distance=canvas.planeDistance;
        var previous=RenderTexture.active; var go=new GameObject("StoryCaptureCamera"); var camera=go.AddComponent<Camera>();
        var target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32); var image=new Texture2D(width,height,TextureFormat.RGB24,false);
        try {
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=Color.black;
            camera.cullingMask=1<<canvas.gameObject.layer; camera.targetTexture=target; target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=1;
            Canvas.ForceUpdateCanvases(); camera.Render();
            Transform root=canvas.transform.Find("WorldDialogue") ?? canvas.transform.Find("WorldStoryLog") ?? canvas.transform.Find("SummonArchive");
            Check(root != null,"No story panel to capture");
            foreach(var text in root.GetComponentsInChildren<Text>()) {
                if(text.canvasRenderer.cull || string.IsNullOrEmpty(text.text)) continue;
                Check(text.cachedTextGenerator.characterCountVisible+1>=text.text.Length,"Truncated text "+text.name+" / "+width);
            }
            var buttons=root.GetComponentsInChildren<Button>();
            for(int i=0;i<buttons.Length;i++) for(int j=i+1;j<buttons.Length;j++) {
                var a=Corners((RectTransform)buttons[i].transform); var b=Corners((RectTransform)buttons[j].transform);
                Check(Mathf.Min(a[2].x,b[2].x)-Mathf.Max(a[0].x,b[0].x)<=.001f || Mathf.Min(a[2].y,b[2].y)-Mathf.Max(a[0].y,b[0].y)<=.001f,"Overlapping buttons "+buttons[i].name+"/"+buttons[j].name);
            }
            foreach(var button in buttons) {
                var rect=(RectTransform)button.transform;
                Check(rect.rect.width>=48 && rect.rect.height>=48,"Touch target below 48 reference units: "+button.name);
            }
            RenderTexture.active=target; image.ReadPixels(new Rect(0,0,width,height),0,0); image.Apply();
            File.WriteAllBytes(Path.Combine(folder,name+"-"+width+"x"+height+".png"),image.EncodeToPNG());
        } finally {
            canvas.renderMode=mode; canvas.worldCamera=previousCamera; canvas.planeDistance=distance; Canvas.ForceUpdateCanvases();
            RenderTexture.active=previous; target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(image); UnityEngine.Object.Destroy(go);
        }
    }
    static Vector3[] Corners(RectTransform value) { var array=new Vector3[4]; value.GetWorldCorners(array); return array; }
}
