using System.IO;
using UnityEngine;

public static partial class V053PlayModeChecks
{
    static void Capture(string path,int width,int height)
    {
        Canvas[] all=Object.FindObjectsOfType<Canvas>();var modes=new RenderMode[all.Length];var cameras=new Camera[all.Length];var distances=new float[all.Length];
        var go=new GameObject("P13 capture");var camera=go.AddComponent<Camera>();var target=new RenderTexture(width,height,24);
        var frame=new Texture2D(width,height,TextureFormat.RGB24,false);RenderTexture previous=RenderTexture.active;
        try
        {
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<5;camera.targetTexture=target;target.Create();
            for(int i=0;i<all.Length;i++)
            {
                modes[i]=all[i].renderMode;cameras[i]=all[i].worldCamera;distances[i]=all[i].planeDistance;
                if(all[i].isRootCanvas){all[i].renderMode=RenderMode.ScreenSpaceCamera;all[i].worldCamera=camera;all[i].planeDistance=1;}
            }
            var arena=CombatPresentationController.Instance==null?null:Object.FindObjectOfType<ExpeditionArenaView>();
            if(arena!=null && arena.AudioCamera!=null)arena.AudioCamera.Render();
            Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,width,height),0,0);frame.Apply();
            File.WriteAllBytes(path,frame.EncodeToPNG());
        }
        finally
        {
            for(int i=0;i<all.Length;i++)if(all[i]!=null){all[i].renderMode=modes[i];all[i].worldCamera=cameras[i];all[i].planeDistance=distances[i];}
            RenderTexture.active=previous;target.Release();Object.Destroy(target);Object.Destroy(frame);Object.Destroy(go);
        }
    }
}
