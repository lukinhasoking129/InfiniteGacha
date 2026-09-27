using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Profiling;

public static class ModularCharacterChecks
{
    public static HeroInstance ReviewHero(bool female)
    {
        return CharacterSliceStage.Sample(female);
    }
    [MenuItem("Infinite Gacha/Visual v044/Validate and capture slice")]
    public static void Run()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Use -infiniteGachaValidation for isolated test data.");
        var kit=ModularCharacterFactory.Definition;
        Require(kit!=null&&kit.male!=null&&kit.female!=null,"Catalog and two imported prefabs");
        Require(kit.maleAvatar!=null&&kit.maleAvatar.isHuman&&kit.maleAvatar.isValid&&kit.femaleAvatar!=null&&kit.femaleAvatar.isHuman&&kit.femaleAvatar.isValid,"Two valid Humanoid Avatars");
        foreach(var weapon in new[]{kit.blade,kit.bow,kit.crossbow,kit.staff,kit.shield})
            foreach(var renderer in weapon.GetComponentsInChildren<Renderer>(true))
            {
                var mesh=renderer.GetComponent<MeshFilter>().sharedMesh;
                Require(renderer.sharedMaterial==kit.surface&&mesh.colors.Length==mesh.vertexCount,"Serialized weapon material retains palette channels in player build");
            }
        var signatures=new HashSet<string>();var watch=System.Diagnostics.Stopwatch.StartNew();
        int maxTriangles=0,maxRenderers=0,maxObjects=0;long memoryBefore=Profiler.GetTotalAllocatedMemoryLong();
        for(int i=0;i<50;i++)
        {
            var hero=ReviewHero(i%2!=0);hero.visualSeed=11713+i*541;
            var p=CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade);
            var roundtrip=JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero));
            Require(p.Signature==CharacterVisualProfile.Create(roundtrip.visualSeed,roundtrip.gender,roundtrip.role,roundtrip.starGrade).Signature,"Seed roundtrip");
            signatures.Add(p.Signature);
            var go=ProceduralAvatarFactory.Build(hero,null,0);var view=go.GetComponent<ModularCharacterView>();
            Require(view!=null,"Factory uses FBX pipeline for slice");
            var active=go.GetComponentsInChildren<Renderer>().Where(r=>!r.name.Contains("LOD1")&&!r.name.Contains("LOD2")).ToArray();
            maxRenderers=Math.Max(maxRenderers,active.Length);int tris=0;
            foreach(var r in active)
            {
                Mesh m=r is SkinnedMeshRenderer sk?sk.sharedMesh:r.GetComponent<MeshFilter>()?.sharedMesh;
                if(m==null)continue;tris+=m.triangles.Length/3;
                Require(m.uv.Length==m.vertexCount,"UV coverage");
                if(r is SkinnedMeshRenderer skin)Require(skin.bones.Length>0&&m.bindposes.Length==skin.bones.Length,"Rig weights");
            }
            maxTriangles=Math.Max(maxTriangles,tris);maxObjects=Math.Max(maxObjects,go.GetComponentsInChildren<Transform>(true).Length);
            var head=Find(go,"Head");var chest=Find(go,"Chest");
            Quaternion a=chest.localRotation;view.Sample("Hit",.22f);Require(Quaternion.Angle(a,chest.localRotation)>1,"Imported damage animation deforms rig");
            Quaternion rootRest=Find(go,"Root").localRotation;
            view.Sample("Death",1.3f);Require(Quaternion.Angle(rootRest,Find(go,"Root").localRotation)>60,"Death animation");
            view.Sample("Idle",0);Require(head.position.y>1.8,"Model is upright and adult scale");
            if(i==0){hero.weapon=HeroWeapon.Crossbow;view.RefreshEquipment();Require(view.VisibleWeapon==HeroWeapon.Crossbow&&view.MainGrip!=null,"Live equipment switch");}
            UnityEngine.Object.DestroyImmediate(go);
        }
        watch.Stop();Require(signatures.Count==50,"Fifty reproducible identities");Require(maxTriangles<=kit.maxLod0Triangles,"LOD0 triangle budget");Require(maxRenderers<=kit.maxActiveRenderers,"Renderer budget");
        Directory.CreateDirectory("Docs/Visual-v044/Captures");
        EditorEvidenceWriter.WriteText("Docs/Visual-v044/validation.txt","50 deterministic generation/JSON roundtrip checks passed.\nMax active LOD0 triangles: "+maxTriangles+"\nMax LOD0 renderers: "+maxRenderers+"\nMax GameObjects including inactive modules: "+maxObjects+"\n50 generate+inspect+destroy ms: "+watch.Elapsed.TotalMilliseconds.ToString("F1")+"\nMemory delta (editor, not peak GPU): "+(Profiler.GetTotalAllocatedMemoryLong()-memoryBefore)+"\nGPU: "+SystemInfo.graphicsDeviceName+"\nCPU: "+SystemInfo.processorType+"\n");
        Capture();CaptureGrid();Debug.Log("V044_VISUAL_CHECKS_PASS");
    }
    public static void Batch(){try{Run();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void Capture()
    {
        var root=new GameObject("V044Capture");
        var cam=root.AddComponent<Camera>();cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.037f,.048f,.075f);cam.orthographic=true;cam.orthographicSize=1.37f;cam.nearClipPlane=.01f;cam.farClipPlane=30;
        foreach(bool female in new[]{false,true})
        {
            var hero=ReviewHero(female);var go=ProceduralAvatarFactory.Build(hero,null,0);var view=go.GetComponent<ModularCharacterView>();
            go.GetComponentInChildren<LODGroup>().ForceLOD(0);view.Sample("Idle",.45f);
            foreach(string angle in new[]{"front","side","back"})
            {
                cam.transform.position=angle=="front"?new Vector3(0,1.25f,-5):angle=="side"?new Vector3(5,1.25f,0):new Vector3(0,1.25f,5);
                cam.transform.LookAt(new Vector3(0,1.18f,0));CaptureCamera(cam,(female?"Female":"Male")+"-"+angle+"-Unity",800,1000);
            }
            cam.transform.position=new Vector3(.28f,1.48f,-5);cam.transform.LookAt(new Vector3(0,1.35f,0));cam.orthographicSize=1.18f;
            CaptureCamera(cam,(female?"Female":"Male")+"-portrait-model",600,800);cam.orthographicSize=1.37f;
            if(female)
                foreach(var weapon in new[]{HeroWeapon.LongSword,HeroWeapon.Bow,HeroWeapon.Crossbow,HeroWeapon.Staff,HeroWeapon.Shield})
                {
                    hero.weapon=weapon;hero.offHandWeapon=HeroWeapon.None;view.RefreshEquipment(true);view.Sample(weapon==HeroWeapon.Bow?"Bow":weapon==HeroWeapon.Crossbow?"Crossbow":weapon==HeroWeapon.Staff?"Cast":"Guard",.35f);
                    cam.transform.position=new Vector3(2,1.45f,-5);cam.transform.LookAt(new Vector3(0,1.15f,0));CaptureCamera(cam,"Weapon-"+weapon,800,1000);
                }
            UnityEngine.Object.DestroyImmediate(go);
            ModularCharacterFactory.UseLegacyForComparison=true;go=ProceduralAvatarFactory.Build(hero,null,0);ModularCharacterFactory.UseLegacyForComparison=false;
            cam.transform.position=new Vector3(0,1.25f,-5);cam.transform.LookAt(new Vector3(0,1.18f,0));CaptureCamera(cam,(female?"Female":"Male")+"-before",800,1000);UnityEngine.Object.DestroyImmediate(go);
        }
        UnityEngine.Object.DestroyImmediate(root);
    }
    public static void CaptureCamera(Camera camera,string name,int w=1920,int h=1080)
    {
        var old=RenderTexture.active;var target=camera.targetTexture;var rt=new RenderTexture(w,h,24){antiAliasing=4};rt.Create();camera.targetTexture=rt;
        camera.Render();RenderTexture.active=rt;var tex=new Texture2D(w,h,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
        File.WriteAllBytes("Docs/Visual-v044/Captures/"+name+".png",tex.EncodeToPNG());RenderTexture.active=old;camera.targetTexture=target;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);
    }
    static void CaptureGrid()
    {
        var root=new GameObject("FiftySeedReview");
        for(int i=0;i<50;i++)
        {
            var h=ReviewHero(i%2!=0);h.visualSeed=11713+i*541;h.starGrade=1+i%5;h.armor=i%3==0?HeroArmor.Plate:HeroArmor.None;h.weapon=HeroWeapon.None;h.offHandWeapon=HeroWeapon.None;
            var go=ProceduralAvatarFactory.Build(h,root.transform,0);go.transform.localPosition=new Vector3((i%10-4.5f)*1.35f,(4-i/10)*2.7f,0);go.GetComponentInChildren<LODGroup>().ForceLOD(0);
        }
        var cam=new GameObject("GridCamera").AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=7.0f;cam.backgroundColor=new Color(.045f,.053f,.08f);cam.clearFlags=CameraClearFlags.SolidColor;
        cam.transform.position=new Vector3(0,6.5f,-30);cam.transform.LookAt(new Vector3(0,6.5f,0));CaptureCamera(cam,"SeedGrid-50",2100,2100);
        UnityEngine.Object.DestroyImmediate(cam.gameObject);UnityEngine.Object.DestroyImmediate(root);
    }
    static Transform Find(GameObject go,string n)=>go.GetComponentsInChildren<Transform>(true).First(t=>t.name==n);
    static void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);}
}
