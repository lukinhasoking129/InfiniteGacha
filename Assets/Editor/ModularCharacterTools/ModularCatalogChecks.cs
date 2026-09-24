using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEditor.SceneManagement;

public static class ModularCatalogChecks
{
    const string Output="Docs/Visual-v044/Catalog";
    public static void Batch()
    {try{Run();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void Run()
    {
        Require(GameSaveService.IsValidationSession,"Use -infiniteGachaValidation");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);Directory.CreateDirectory(Output);
        var allHair=new HashSet<int>();var allFaces=new HashSet<int>();var allBodies=new HashSet<int>();
        for(int i=1;i<=500;i++){
            var p=CharacterVisualProfile.Create(i,HeroGender.Masculino,HeroRole.Support,1);
            allHair.Add(p.hair);allFaces.Add(p.face);allBodies.Add(p.bodyShape);
            Require(p.Describe()==CharacterVisualProfile.Create(i,HeroGender.Masculino,HeroRole.Support,1).Describe(),"Description deterministic");
        }
        Require(allHair.Count==10&&allFaces.Count==6&&allBodies.Count==3,"Seed covers entire catalog");
        int count=0,maxTriangles=0;
        foreach(bool female in new[]{false,true})
        for(int face=0;face<6;face++)for(int hair=0;hair<10;hair++)for(int body=0;body<3;body++)
        {
            var h=CharacterSliceStage.Sample(female);h.armor=HeroArmor.Plate;h.weapon=HeroWeapon.LongSword;h.offHandWeapon=HeroWeapon.Shield;
            var p=CharacterVisualProfile.Create(h.visualSeed,h.gender,h.role,h.starGrade);p.face=face;p.hair=hair;p.bodyShape=body;
            var go=ModularCharacterFactory.Create(p,null,0);var view=go.GetComponent<ModularCharacterView>();view.enabled=false;view.Bind(h,null);
            var renderers=go.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r=>r.name.EndsWith("LOD0")).ToArray();
            Require(renderers.Count(r=>r.name.StartsWith("Face"))==1&&renderers.Count(r=>r.name.StartsWith("Hair"))==1,"Exactly one face and hairstyle enabled");
            var skin=renderers.First(r=>r.name.StartsWith("Body"));Require(skin.sharedMesh.blendShapeCount==2,"Imported body deformation channels");
            int activeShapes=0;for(int n=0;n<skin.sharedMesh.blendShapeCount;n++)if(skin.GetBlendShapeWeight(n)>99)activeShapes++;
            Require(activeShapes==(body==0?0:1),"Correct anatomical body profile applied");
            int triangles=renderers.Sum(r=>r.sharedMesh.triangles.Length/3)+392;
            maxTriangles=Math.Max(triangles,maxTriangles);Require(triangles<=ModularCharacterFactory.Definition.maxLod0Triangles,"Catalog triangle budget");
            if(face==0&&hair==0&&body==0)CheckJoints(view);
            UnityEngine.Object.DestroyImmediate(go);count++;
        }
        CaptureCatalog();CaptureWalking();
        File.WriteAllText(Output+"/validation.txt",count+" combinations checked (2 anatomies x 6 faces x 10 hair x 3 body profiles).\nMax active LOD0 triangles including sword/shield: "+maxTriangles+"\nSeed coverage: 500 profiles. Walk/Run knees: 240 joint samples. Grip: palm-facing flexion.\nNot a certification of zero clipping across every pose.\n");
        Debug.Log("V0442_CATALOG_PASS "+count+" combinations");
    }
    static void CheckJoints(ModularCharacterView view)
    {
        var joints=view.GetComponentsInChildren<Transform>(true);Transform Find(string n)=>joints.First(t=>t.name==n);
        foreach(string motion in new[]{"Walk","Run"})for(int sample=0;sample<30;sample++){
            view.Sample(motion,sample/30f);
            foreach(string side in new[]{"Left","Right"}){
                var hip=view.Model.InverseTransformPoint(Find(side+"UpperLeg").position);
                var knee=view.Model.InverseTransformPoint(Find(side+"LowerLeg").position);
                var ankle=view.Model.InverseTransformPoint(Find(side+"Foot").position);
                var line=hip+Vector3.Project(knee-hip,ankle-hip);
                Require(knee.z-line.z>-.008f,"Knee bends forwards incorrectly: "+motion+" "+side+" "+sample+" "+(knee.z-line.z));
            }
        }
        view.Sample("Idle",0);
        var finger=Find("RightMiddleProximal");var knuckle=Find("RightMiddleDistal");
        Require(Vector3.Dot((knuckle.position-finger.position).normalized,(view.MainGrip.position-finger.position).normalized)>.25f,"Fingers must close toward handle, not away");
    }
    static Camera Camera()
    {
        var c=new GameObject("CatalogCamera").AddComponent<Camera>();c.orthographic=true;c.nearClipPlane=.01f;c.farClipPlane=40;
        c.backgroundColor=new Color(.037f,.048f,.075f);c.clearFlags=CameraClearFlags.SolidColor;return c;
    }
    static void CaptureCatalog()
    {
        var camera=Camera();var root=new GameObject("Catalog");
        foreach(string sheet in new[]{"Hair","Faces","Body"}){
            int count=sheet=="Hair"?10:6;int cols=sheet=="Hair"?5:3;
            for(int i=0;i<count;i++){
                bool female=sheet=="Body"?i>=3:i%2==1;var h=CharacterSliceStage.Sample(female);h.weapon=h.offHandWeapon=HeroWeapon.None;h.armor=HeroArmor.None;
                var p=CharacterVisualProfile.Create(h.visualSeed,h.gender,h.role,h.starGrade);p.hair=sheet=="Hair"?i:0;p.face=sheet=="Faces"?i:0;p.bodyShape=sheet=="Body"?i%3:0;
                var go=ModularCharacterFactory.Create(p,root.transform,0);var v=go.GetComponent<ModularCharacterView>();v.enabled=false;v.Bind(h,null);v.Sample("Idle",0);go.GetComponentInChildren<LODGroup>().ForceLOD(0);
                go.transform.localPosition=new Vector3((i%cols-(cols-1)*.5f)*(sheet=="Body"?1.0f:.68f),(1-i/cols)*(sheet=="Body"?2.8f:.92f),0);
                if(sheet!="Body")foreach(var r in v.Model.GetComponentsInChildren<Renderer>())if(!r.name.StartsWith("Face")&&!r.name.StartsWith("Hair"))r.enabled=false;
            }
            camera.orthographicSize=sheet=="Body"?2.95f:sheet=="Hair"?1.27f:1.12f;
            var target=new Vector3(0,sheet=="Body"?2.55f:2.53f,0);camera.transform.position=target+new Vector3(0,0,-8);camera.transform.LookAt(target);
            Save(camera,Output+"/"+sheet+"-catalog.png",sheet=="Body"?1400:1600,1200);
            foreach(Transform child in root.transform.Cast<Transform>().ToArray())UnityEngine.Object.DestroyImmediate(child.gameObject);
        }
        UnityEngine.Object.DestroyImmediate(root);UnityEngine.Object.DestroyImmediate(camera.gameObject);
    }
    static void CaptureWalking()
    {
        var h=CharacterSliceStage.Sample(false);h.weapon=HeroWeapon.None;h.offHandWeapon=HeroWeapon.None;var go=ProceduralAvatarFactory.Build(h,null,0);
        var view=go.GetComponent<ModularCharacterView>();view.enabled=false;go.GetComponentInChildren<LODGroup>().ForceLOD(0);var cam=Camera();
        cam.orthographicSize=1.32f;cam.transform.position=new Vector3(5,1.2f,0);cam.transform.LookAt(new Vector3(0,1.12f,0));
        Directory.CreateDirectory("ReviewWork/v044-walk");
        for(int i=0;i<60;i++){view.Sample("Walk",i/30f);Save(cam,"ReviewWork/v044-walk/frame-"+i.ToString("D4")+".png",720,960);if(i%8==0)Save(cam,Output+"/Walk-side-"+i.ToString("D2")+".png",720,960);}
        UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(cam.gameObject);
    }
    static void Save(Camera c,string path,int w,int h){
        var old=RenderTexture.active;var rt=new RenderTexture(w,h,24){antiAliasing=4};rt.Create();c.targetTexture=rt;c.Render();RenderTexture.active=rt;
        var t=new Texture2D(w,h,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,w,h),0,0);t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());
        RenderTexture.active=old;c.targetTexture=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(t);
    }
    static void Require(bool b,string m){if(!b)throw new InvalidOperationException(m);}
}
