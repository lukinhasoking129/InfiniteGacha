using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class V1151PlayModeChecks
{
    static Bounds VisibleBounds(GameObject avatar)
    {
        var visible=avatar.GetComponentsInChildren<Renderer>().Where(r=>r.enabled&&r.gameObject.activeInHierarchy).ToArray();
        var bounds=visible[0].bounds;foreach(var r in visible)bounds.Encapsulate(r.bounds);return bounds;
    }
    static IEnumerator CaptureWeapon(GameObject avatar,HeroWeapon weapon,bool female,string suffix="")
    {
        var root=new GameObject("V1151GalleryCamera");var camera=root.AddComponent<Camera>();
        camera.enabled=false;camera.cullingMask=1<<29;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.063f,.095f);
        camera.nearClipPlane=.01f;camera.farClipPlane=40;camera.orthographic=true;
        GameRenderPipeline.ConfigureWorldCamera(camera,true);GameLightingRig.Attach(camera,root.transform,WorldLightPreset.Preview);
        var view=avatar.GetComponent<ModularCharacterView>();
        var exact=avatar.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Meshy."+weapon);
        var filters=exact.GetComponentsInChildren<MeshFilter>(true);var rotations=filters.Select(f=>f.transform.localRotation).ToArray();
        string name=weapon+(female?"-Female":"-Male")+suffix;
        try
        {
            view.Sample("Idle",.2f);var bounds=VisibleBounds(avatar);
            camera.transform.position=bounds.center+new Vector3(4.5f,.6f,-6);camera.transform.LookAt(bounds.center);camera.orthographicSize=Mathf.Max(1.2f,bounds.size.magnitude*.56f);
            yield return CaptureFrame(camera,name+"-Idle");
            if(weapon==HeroWeapon.Shield||MeshyEquippedOrientation.Rotation(weapon)!=Quaternion.identity)
            {
                if(weapon==HeroWeapon.Shield)Check(Vector3.Dot(filters[0].transform.up,view.Model.forward)>.9f,"Shield front points inward");
                else Check(Vector3.Dot(-filters[0].transform.right,Vector3.down)>.8f,"Edge points up "+name);
            }
            // Compare only the old geometry roll on the SAME model, pose, light and camera.
            foreach(var filter in filters)filter.transform.localRotation=weapon==HeroWeapon.Pistol?Quaternion.Euler(90,0,0):Quaternion.identity;
            yield return CaptureFrame(camera,name+"-Before");
            for(int i=0;i<filters.Length;i++)filters[i].transform.localRotation=rotations[i];
            var weaponBounds=filters[0].GetComponent<MeshRenderer>().bounds;
            camera.transform.position=weaponBounds.center+(suffix.Length>0?new Vector3(-4,.4f,-.7f):new Vector3(4,.4f,-.7f));
            camera.transform.LookAt(weaponBounds.center);camera.orthographicSize=Mathf.Max(.45f,weaponBounds.size.magnitude*.6f);
            yield return CaptureFrame(camera,name+"-Grip");
            if(!female)
            {
                var group=exact.GetComponent<LODGroup>();
                foreach(int lod in new[]{1,2}){group.ForceLOD(lod);yield return CaptureFrame(camera,name+"-LOD"+lod);}group.ForceLOD(0);
            }
            string action=weapon==HeroWeapon.Shield?"Guard":ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));
            view.Sample(action,.3f);bounds=VisibleBounds(avatar);
            camera.transform.position=bounds.center+new Vector3(4.5f,.6f,-6);camera.transform.LookAt(bounds.center);camera.orthographicSize=Mathf.Max(1.2f,bounds.size.magnitude*.56f);
            yield return CaptureFrame(camera,name+"-Action");
            if(weapon==HeroWeapon.Shield)
            {
                view.Sample("Idle",.2f);weaponBounds=filters[0].GetComponent<MeshRenderer>().bounds;
                foreach(bool front in new[]{true,false})
                {
                    camera.transform.position=weaponBounds.center+new Vector3(front?1:-1,.1f,front?-4:4);camera.transform.LookAt(weaponBounds.center);camera.orthographicSize=.65f;
                    yield return CaptureFrame(camera,name+(front?"-Front":"-Back"));
                }
            }
        }
        finally{for(int i=0;i<filters.Length;i++)filters[i].transform.localRotation=rotations[i];UnityEngine.Object.DestroyImmediate(root);}
    }
    static IEnumerator CaptureFrame(Camera camera,string label)
    {
        var target=WorldRenderTarget.Create(1280,720,"V1151Capture");var previous=camera.targetTexture;
        var image=new Texture2D(1280,720,TextureFormat.RGBA32,false);
        try
        {
            camera.targetTexture=target;camera.aspect=1280f/720;camera.Render();WorldTextureReadback.Into(target,image);
            var pixels=image.GetPixels32();Check(pixels.Max(p=>p.r)-pixels.Min(p=>p.r)>40,"Empty capture "+label);
            Check(pixels.Count(p=>p.r>235&&p.b>235&&p.g<30)<pixels.Length/1000,"Missing shader "+label);
            File.WriteAllBytes(Folder+"/"+label+".png",image.EncodeToPNG());
        }
        finally{camera.targetTexture=previous;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);}
        yield return Frame();GC.Collect();
    }
}
