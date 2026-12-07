using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V116ImpactReview
{
    sealed class Recorder:IDisposable
    {
        readonly RenderTexture target=WorldRenderTarget.Create(1280,720,"V116Review");
        readonly Texture2D pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
        readonly GameObject node=new GameObject("V116ReviewOverlay");readonly Camera camera;
        public Recorder(){camera=node.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<5;camera.targetTexture=target;}
        public void Save(Camera arena,string path)
        {
            var canvases=UnityEngine.Object.FindObjectsOfType<Canvas>();var modes=new RenderMode[canvases.Length];var cameras=new Camera[canvases.Length];var distances=new float[canvases.Length];var enabled=new bool[canvases.Length];
            var previous=RenderTexture.active;var priorTarget=arena.targetTexture;var priorRect=arena.rect;
            try
            {
                arena.Render();
                for(int i=0;i<canvases.Length;i++){var c=canvases[i];modes[i]=c.renderMode;cameras[i]=c.worldCamera;distances[i]=c.planeDistance;enabled[i]=c.enabled;
                    if(c.isRootCanvas){c.renderMode=RenderMode.ScreenSpaceCamera;c.worldCamera=camera;c.planeDistance=1;}}
                Canvas.ForceUpdateCanvases();camera.Render();WorldTextureReadback.Into(target,pixels);
                File.WriteAllBytes(path,path.EndsWith(".png",StringComparison.Ordinal)?pixels.EncodeToPNG():pixels.EncodeToJPG(85));
            }
            finally{arena.targetTexture=priorTarget;arena.rect=priorRect;RenderTexture.active=previous;for(int i=0;i<canvases.Length;i++)if(canvases[i]!=null){canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=distances[i];canvases[i].enabled=enabled[i];}}
        }
        public void Dispose(){target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(pixels);UnityEngine.Object.DestroyImmediate(node);}
    }
}
