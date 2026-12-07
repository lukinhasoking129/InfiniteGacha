using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static partial class V107PlayModeChecks
{
    static IEnumerator CheckGallery(StringBuilder metrics)
    {
        string saveBefore=JsonUtility.ToJson(GameSaveService.Current);
        int registered=GameRenderPipeline.RegisteredCameraCount,cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        var root=new GameObject("V107DisposableGallery");Material floor=null;
        try
        {
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.transform.SetParent(root.transform,false);ground.layer=29;
            ground.transform.localScale=new Vector3(16,.1f,16);ground.transform.localPosition=Vector3.down*.06f;
            floor=new Material(GameRenderPipeline.Ground);ground.GetComponent<Renderer>().sharedMaterial=floor;
            UnityEngine.Object.Destroy(ground.GetComponent<Collider>());
            var cameraObject=new GameObject("Biome107Camera");cameraObject.transform.SetParent(root.transform,false);
            var camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<29;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.035f,.05f,.075f);
            camera.nearClipPlane=.05f;camera.farClipPlane=60;camera.fieldOfView=38;
            GameRenderPipeline.ConfigureWorldCamera(camera,true);GameLightingRig.Attach(camera,root.transform,WorldLightPreset.Preview);
            foreach(MeshyBiomeKind kind in Enum.GetValues(typeof(MeshyBiomeKind)))
            {
                if(kind==MeshyBiomeKind.WolfMount)continue;
                var prop=MeshyBiomePresentation.Spawn(kind,root.transform,29,Vector3.zero);
                Check(prop!=null,"Missing gallery prop "+kind);foreach(var lod in prop.GetComponentsInChildren<LODGroup>(true))lod.ForceLOD(0);
                Vector3 size=MeshyBiomePresentation.Set.Find(kind).geometryBounds.size;
                float distance=Mathf.Max(size.x,size.y,size.z)*2.5f;
                camera.transform.position=new Vector3(distance*.7f,size.y*.65f+distance*.45f,-distance);
                camera.transform.LookAt(Vector3.up*size.y*.45f);
                yield return null;Capture(camera,kind+"-Reference",1280,720);
                UnityEngine.Object.Destroy(prop);GC.Collect();yield return null;yield return null;
            }
            foreach(bool goblin in new[]{true,false})
            {
                var unit=V106DomainChecks.Sample(MeshyCreatureKind.Goblin,true);unit.mountType="Lobo de Guerra Goblin";unit.enemy=goblin;
                string before=JsonUtility.ToJson(unit);var avatar=ProceduralAvatarFactory.Build(unit,root.transform,29);
                var motion=avatar.GetComponent<ProceduralAvatarMotion>();motion.enabled=false;motion.CaptureRestTransform();
                foreach(var lod in avatar.GetComponentsInChildren<LODGroup>(true))lod.ForceLOD(0);
                var mount=avatar.GetComponentsInChildren<MeshyCreatureView>(true).Single(v=>v.Kind==MeshyCreatureKind.WolfMount);
                Check(avatar.GetComponentsInChildren<Collider>(true).Length==0,"Wolf visual has collider");
                camera.transform.position=new Vector3(4,2.8f,-5);camera.transform.LookAt(Vector3.up*1.15f);
                yield return null;Capture(camera,goblin?"Wolf-Goblin-Reference":"Wolf-Hero-Reference",1920,1080);
                camera.transform.position=new Vector3(6,2.4f,0);camera.transform.LookAt(Vector3.up*1.2f);
                Capture(camera,goblin?"Wolf-Goblin-Side":"Wolf-Hero-Side",1280,720);yield return null;
                int nodes=avatar.GetComponentsInChildren<Transform>(true).Length;
                for(int i=0;i<24;i++)
                {
                    root.transform.position=Vector3.right*i*.01f;motion.Apply(unit,i*.05f);
                    if(i==6||i==12){Capture(camera,(goblin?"Wolf-Goblin":"Wolf-Hero")+"-ProvisionalGait"+i,1280,720);yield return null;}
                }
                Check(mount.PoseUpdates>=24&&mount.IsWalking,"Existing presentation clock did not animate wolf legs");
                Check(before==JsonUtility.ToJson(unit)&&nodes==avatar.GetComponentsInChildren<Transform>(true).Length,"Wolf pose mutates unit/grows objects");
                metrics.AppendLine((goblin?"Goblin":"Hero")+" wolf nodes="+nodes+" poseUpdates="+mount.PoseUpdates+"; provisional gait, no authored clips");
                UnityEngine.Object.Destroy(avatar);root.transform.position=Vector3.zero;GC.Collect();yield return null;yield return null;
            }
            Check(MeshyCreaturePresentation.TryCreateMountPickup("Lobo de Guerra Goblin","WolfPickup",root.transform,Vector3.zero,29,out var pickup),"Wolf opportunity model missing");
            camera.transform.position=new Vector3(3,2.5f,-4);camera.transform.LookAt(Vector3.up*.85f);
            yield return null;Capture(camera,"Wolf-Opportunity",1280,720);
            Check(saveBefore==JsonUtility.ToJson(GameSaveService.Current),"Gallery mutates isolated campaign");
        }
        finally{UnityEngine.Object.DestroyImmediate(root);if(floor!=null)UnityEngine.Object.DestroyImmediate(floor);}
        yield return null;yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras,"Gallery camera leak");
        Check(GameRenderPipeline.RegisteredCameraCount==registered,"Gallery camera registry leak");
    }
    static void Capture(Camera camera,string label,int width,int height)
    {
        var target=WorldRenderTarget.Create(width,height,"Biome107Capture");var previous=camera.targetTexture;
        var image=new Texture2D(width,height,TextureFormat.RGBA32,false);
        try
        {
            camera.targetTexture=target;camera.aspect=(float)width/height;camera.Render();WorldTextureReadback.Into(target,image);
            var pixels=image.GetPixels32();Check(pixels.Max(p=>p.r)-pixels.Min(p=>p.r)>40,"Empty capture "+label);
            Check(pixels.Count(p=>p.r>235&&p.b>235&&p.g<30)<pixels.Length/100,"Magenta shader "+label);
            File.WriteAllBytes(Folder+"/"+label+"-"+width+"x"+height+".png",image.EncodeToPNG());
        }
        finally{camera.targetTexture=previous;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);}
    }
}
