using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// Real Unity raster evidence, with no campaign/portrait writes.
public static class ModularRefinementChecks
{
    const string Output="Docs/Visual-v044/Refinement";
    public static void Batch()
    {
        try { Run();EditorApplication.Exit(0); }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void Run()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        Directory.CreateDirectory(Output);Directory.CreateDirectory("ReviewWork/v044-motion");
        var cam=new GameObject("DetailCamera").AddComponent<Camera>();
        cam.backgroundColor=new Color(.037f,.048f,.075f);cam.clearFlags=CameraClearFlags.SolidColor;
        cam.orthographic=true;cam.nearClipPlane=.01f;cam.farClipPlane=40;
        foreach(bool female in new[]{false,true})
        {
            var hero=CharacterSliceStage.Sample(female);
            var go=ProceduralAvatarFactory.Build(hero,null,0);var view=go.GetComponent<ModularCharacterView>();view.enabled=false;
            go.GetComponentInChildren<LODGroup>().ForceLOD(0);view.Sample("Idle",.4f);
            var head=go.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Head");
            cam.orthographicSize=.31f;cam.transform.position=head.position+new Vector3(.08f,.08f,-3);
            cam.transform.LookAt(head.position+Vector3.up*.13f);
            Save(cam,Output+"/"+(female?"Female":"Male")+"-face.png",800,800);
            var hand=go.GetComponentsInChildren<Transform>(true).First(t=>t.name=="RightHand");
            cam.orthographicSize=.23f;cam.transform.position=hand.position+new Vector3(-.6f,.20f,-2);
            cam.transform.LookAt(hand.position+Vector3.down*.07f);
            Save(cam,Output+"/"+(female?"Female":"Male")+"-hand.png",800,800);
            if(female)CheckTransitions(view);
            UnityEngine.Object.DestroyImmediate(go);
        }
        var civil=CharacterSliceStage.Sample(false);var fighter=CharacterSliceStage.Sample(true);
        var a=ProceduralAvatarFactory.Build(civil,null,0);var b=ProceduralAvatarFactory.Build(fighter,null,0);
        var av=a.GetComponent<ModularCharacterView>();var bv=b.GetComponent<ModularCharacterView>();av.enabled=bv.enabled=false;
        a.GetComponentInChildren<LODGroup>().ForceLOD(0);b.GetComponentInChildren<LODGroup>().ForceLOD(0);
        cam.orthographicSize=1.52f;
        var au=new CombatUnit{hp=80,weapon=HeroWeapon.None};var bu=new CombatUnit{hp=80,weapon=HeroWeapon.LongSword};
        // 10s at 30fps: idle, locomotion, attack/recovery, hit and death.
        for(int frame=0;frame<300;frame++)
        {
            float t=frame/30f;bool walking=t>=1.5f&&t<4;
            float offset=walking?(t-1.5f)*.9f:t>=4?2.25f:0;
            a.transform.position=new Vector3(-.8f,0,-offset);b.transform.position=new Vector3(.8f,0,-offset);
            au.attackEffect=bu.attackEffect=frame==129||frame==163?1:0;
            au.flash=bu.flash=frame==202?1:0;
            if(frame>=228)au.hp=bu.hp=0;
            av.Apply(au,t+.01f);bv.Apply(bu,t+.01f);
            cam.transform.position=new Vector3(2.8f,1.55f,-7-offset);cam.transform.LookAt(new Vector3(0,1.08f,-offset));
            Save(cam,"ReviewWork/v044-motion/frame-"+frame.ToString("D4")+".png",960,720);
            if(frame==20||frame==69||frame==84||frame==141||frame==148||frame==213||frame==268)
                Save(cam,Output+"/Motion-"+frame.ToString("D4")+".png",960,720);
        }
        UnityEngine.Object.DestroyImmediate(a);UnityEngine.Object.DestroyImmediate(b);UnityEngine.Object.DestroyImmediate(cam.gameObject);
        File.WriteAllText(Output+"/checks.txt","PASS: crossfade at state entry, latched attack, hand socket resets after two-handed pose, physical handle centered on palm, death priority.\n300 real Unity Camera.Render frames, Apply() state machine, 30fps offline sequence (not a performance benchmark).\n");
        Debug.Log("V044_REFINEMENT_PASS");
    }
    static void CheckTransitions(ModularCharacterView view)
    {
        var chest=view.GetComponentsInChildren<Transform>(true).First(t=>t.name=="Chest");
        view.Sample("Idle",0);var rest=chest.localRotation;var u=new CombatUnit{hp=80,attackEffect=1};
        view.Apply(u,10);Require(Quaternion.Angle(rest,chest.localRotation)<.01f,"Entry crossfade must preserve previous pose");
        u.attackEffect=0;view.Apply(u,10.2f);Require(view.CurrentMotion=="Slash","A brief event must finish its attack animation");
        Require(Quaternion.Angle(rest,chest.localRotation)>1,"Attack must deform chest after blend");
        view.Sample("Idle",0);var grip=view.MainGrip.localRotation;view.Sample("Crossbow",.2f);view.Sample("Idle",0);
        Require(Quaternion.Angle(grip,view.MainGrip.localRotation)<.01f,"Two-handed IK rotation must not leak into idle");
        var blade=view.MainGrip.GetComponentInChildren<MeshFilter>().transform;
        Require(Vector3.Distance(blade.TransformPoint(0,0,-.070f),view.MainGrip.position)<.0001f,"Physical blade handle centered on palm socket");
        u.hp=0;view.Apply(u,10.3f);Require(view.CurrentMotion=="Death","Death has priority over attack");
    }
    static void Require(bool b,string m){if(!b)throw new InvalidOperationException(m);}
    static void Save(Camera cam,string path,int w,int h)
    {
        var old=RenderTexture.active;var rt=new RenderTexture(w,h,24){antiAliasing=4};rt.Create();cam.targetTexture=rt;
        cam.Render();RenderTexture.active=rt;var tex=new Texture2D(w,h,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
        File.WriteAllBytes(path,tex.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=old;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(tex);
    }
}
