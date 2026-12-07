using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static partial class V103PlayModeChecks
{
    static void CaptureOverview(GachaUI ui,NexusWorldView world)
    {
        var field=typeof(NexusWorldView).GetField("cameraZoom",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        var pose=typeof(NexusWorldView).GetMethod("ApplyCameraPose",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        float old=(float)field.GetValue(world);
        try {field.SetValue(world,21f);pose.Invoke(world,null);Capture(ui,world,new Vector2Int(1920,1080),"nexus-overview");}
        finally {field.SetValue(world,old);pose.Invoke(world,null);}
    }
    static void CaptureGallery()
    {
        var set=Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource);
        var root=new GameObject("V103IsolatedAssetGallery");root.layer=29;
        var obj=new GameObject("Selected",typeof(MeshFilter),typeof(MeshRenderer));obj.layer=29;obj.transform.SetParent(root.transform,false);
        var lightNode=new GameObject("GalleryLight",typeof(Light));lightNode.transform.SetParent(root.transform,false);
        var light=lightNode.GetComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.cullingMask=1<<29;lightNode.transform.rotation=Quaternion.Euler(45,-35,0);
        var cameraNode=new GameObject("GalleryCamera",typeof(Camera));cameraNode.transform.SetParent(root.transform,false);
        var camera=cameraNode.GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.12f,.16f,.21f);
        camera.cullingMask=1<<29;camera.orthographic=true;
        var rt=new RenderTexture(1024,1024,24);var image=new Texture2D(1024,1024,TextureFormat.RGB24,false);var active=RenderTexture.active;
        try
        {
            rt.Create();camera.targetTexture=rt;
            foreach(var model in new[]{set.wall,set.broadleaf,set.evergreen,set.rocks,set.well})
            {
                obj.GetComponent<MeshFilter>().sharedMesh=model.lods[0];obj.GetComponent<MeshRenderer>().sharedMaterial=model.surface;
                Vector3 target=model.bounds.center;float span=Mathf.Max(model.bounds.size.x,model.bounds.size.y,model.bounds.size.z);
                camera.orthographicSize=span*.72f;camera.transform.position=target+new Vector3(1.7f,1.1f,-2.5f)*span;camera.transform.LookAt(target);
                camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1024,1024),0,0,false);image.Apply();
                File.WriteAllBytes(Folder+"/asset-"+model.id+".png",image.EncodeToPNG());
                if(model.id=="TreeEvergreen"&&Folder.StartsWith("Docs/0.103.1/",System.StringComparison.Ordinal))
                {
                    // Same camera, mesh, lighting and scalar values; only old/new maps differ.
                    var oldSurface=new Material(model.surface);
                    try
                    {
                        const string oldRoot="Assets/Resources/EnvironmentMeshyV103/TreeEvergreen/";
                        var oldColor=UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(oldRoot+"BaseColor.png");
                        oldSurface.SetTexture("_BaseMap",oldColor);oldSurface.SetTexture("_MainTex",oldColor);oldSurface.SetTexture("_EmissionMap",oldColor);
                        oldSurface.SetTexture("_BumpMap",UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(oldRoot+"Normal.png"));
                        oldSurface.SetTexture("_MetallicGlossMap",UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(oldRoot+"MetallicSmoothness.png"));
                        obj.GetComponent<MeshRenderer>().sharedMaterial=oldSurface;
                        camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,1024,1024),0,0,false);image.Apply();
                        File.WriteAllBytes(Folder+"/asset-TreeEvergreen-before.png",image.EncodeToPNG());
                    }
                    finally {UnityEngine.Object.Destroy(oldSurface);}
                }
            }
        }
        finally {RenderTexture.active=active;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(root);}
    }
    static void Capture(GachaUI ui,NexusWorldView world,Vector2Int size,string prefix="nexus")
    {
        var canvas=ui.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;var previous=canvas.worldCamera;float distance=canvas.planeDistance;
        var scaler=canvas.GetComponent<CanvasScaler>();bool enabled=scaler.enabled;float scale=canvas.scaleFactor;
        var node=new GameObject("MeshyAcceptanceCamera");var camera=node.AddComponent<Camera>();var rt=new RenderTexture(size.x,size.y,24);
        var image=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);var active=RenderTexture.active;bool touch=GameInput.ForceTouchForTests;
        try
        {
            GameInput.ForceTouchForTests=size.x==2556||size.x==2360;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;
            rt.Create();camera.targetTexture=rt;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
            scaler.enabled=false;canvas.scaleFactor=Mathf.Pow(size.x/scaler.referenceResolution.x,1-scaler.matchWidthOrHeight)*Mathf.Pow(size.y/scaler.referenceResolution.y,scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases();ui.NavigationUI.SharedNavigation.Layout();ui.NavigationUI.BaseHud.Layout();Canvas.ForceUpdateCanvases();world.RenderHudValidationFrame();
            camera.Render();RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,size.x,size.y),0,0,false);image.Apply();
            File.WriteAllBytes(Folder+"/"+prefix+"-"+size.x+"x"+size.y+".png",image.EncodeToPNG());
        }
        finally
        {
            GameInput.ForceTouchForTests=touch;canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;scaler.enabled=enabled;canvas.scaleFactor=scale;
            RenderTexture.active=active;rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(node);Canvas.ForceUpdateCanvases();
        }
    }
}
