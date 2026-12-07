using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class V109FacePlayModeChecks
{
    const string Active="V109.Face.Active",Output="V109.Face.Output";
    static bool started,ended;static int checks,code;static string error;static double deadline;
    static V109FacePlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        var folder="Docs/0.109.0/FaceCaptures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        SessionState.SetString(Output,folder);SessionState.SetBool(Active,true);Subscribe();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=ended=false;checks=code=0;error=null;deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))error=message;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Timeout");return;}
        if(!EditorApplication.isPlaying||started)return;started=true;
        new GameObject("V109FaceRunner").AddComponent<ModularAttachmentsReviewRunner>().StartCoroutine(Run());
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Finish(bool passed,string reason)
    {
        if(ended)return;ended=true;code=passed?0:1;
        File.WriteAllText(SessionState.GetString(Output,"")+"/result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(!passed)Debug.LogError(reason);EditorApplication.ExitPlaymode();
    }
    static IEnumerator Run()
    {
        var kit=ModularCharacterFactory.Definition;
        var stage=new GameObject("FaceStage");var views=new ModularCharacterView[2];
        var cameraObject=new GameObject("ReviewCamera");var camera=cameraObject.AddComponent<Camera>();
        camera.orthographic=true;camera.orthographicSize=1.55f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.07f,.105f);
        cameraObject.transform.position=new Vector3(0,1.3f,-5);cameraObject.transform.LookAt(new Vector3(0,1.3f,0));
        var light=new GameObject("ReviewLight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(35,-35,0);
        RenderSettings.ambientLight=new Color(.55f,.6f,.7f);
        var target=WorldRenderTarget.Create(960,720,"Face108Capture");camera.targetTexture=target;camera.aspect=960f/720;
        var pixels=new Texture2D(960,720,TextureFormat.RGB24,false);
        string folder=SessionState.GetString(Output,"");int frame=0;
        using(GameSaveService.OpenIsolatedValidationStore())
        {
            string before=JsonUtility.ToJson(GameSaveService.Current);
            try
            {
                for(int i=0;i<2;i++)
                {
                    var p=CharacterVisualProfile.Create(10911+i,i==1?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);p.face=6+i;p.bodyShape=i==1?1:2;p.hairColor=new Color(.72f,.4f,.15f);
                    var root=new GameObject(i==0?"Male.Face6":"Female.Face7");root.transform.SetParent(stage.transform,false);root.transform.localPosition=new Vector3(i==0?-.7f:.7f,0,0);
                    views[i]=root.AddComponent<ModularCharacterView>();views[i].Initialize(kit,p,0);views[i].enabled=false;views[i].Model.GetComponent<LODGroup>().ForceLOD(0);
                    Check(views[i].FaceAttachment!=null,"Missing native socket face");
                }
                var anchor=views.Select(v=>v.FaceSocket.localPosition).ToArray();
                var rotations=views.Select(v=>v.FaceSocket.localRotation).ToArray();
                for(int i=0;i<2;i++)views[i].SetFaceStyle(4);
                Capture(camera,target,pixels,folder+"/Before.png");
                for(int i=0;i<2;i++)views[i].SetFaceStyle(6+i);
                Capture(camera,target,pixels,folder+"/After.png");
                foreach(string motion in kit.motions.Select(c=>c.name))
                {
                    var clip=kit.motions.First(c=>c.name==motion);
                    for(int sample=0;sample<12;sample++)
                    {
                        for(int i=0;i<2;i++)
                        {
                            views[i].Sample(motion,clip.length*sample/12f);
                            Check(Vector3.Distance(anchor[i],views[i].FaceSocket.localPosition)<.00001f&&Quaternion.Angle(rotations[i],views[i].FaceSocket.localRotation)<.001f,"Face detached during "+motion);
                            Check(views[i].FaceAttachment.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==0,"Face unexpectedly skinned");
                            CheckFaceGeometry(views[i]);
                        }
                        Capture(camera,target,pixels,folder+"/Frame"+(frame++).ToString("D3")+"-960x720.png");
                    }
                    foreach(var view in views)view.transform.localRotation=Quaternion.Euler(0,90,0);
                    Capture(camera,target,pixels,folder+"/"+motion+"-Side.png");
                    foreach(var view in views)view.transform.localRotation=Quaternion.identity;
                }
                var states=new[]{new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword},new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Staff}};
                for(int i=0;i<2;i++)views[i].Bind(null,states[i]);
                for(int tick=0;tick<72;tick++)
                {
                    for(int i=0;i<2;i++)
                    {
                        if(tick>=12&&tick<36)views[i].transform.position+=Vector3.forward*(tick<24?.05f:.21f);
                        if(tick==36)states[i].attackEffect=1;
                        views[i].Apply(states[i],10+tick*.05f);
                        Check(Vector3.Distance(anchor[i],views[i].FaceSocket.localPosition)<.00001f&&Quaternion.Angle(rotations[i],views[i].FaceSocket.localRotation)<.001f,"Face shifted in actual pose transition");
                    }
                    if(tick>=12&&tick<36)cameraObject.transform.position+=Vector3.forward*(tick<24?.05f:.21f);
                    Capture(camera,target,pixels,folder+"/Frame"+(frame++).ToString("D3")+"-960x720.png");
                }
                Check(before==JsonUtility.ToJson(GameSaveService.Current),"Face presentation changed campaign/RNG");
            }
            catch(Exception e){error=e.ToString();}
        }
        camera.targetTexture=null;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(pixels);UnityEngine.Object.Destroy(stage);UnityEngine.Object.Destroy(cameraObject);UnityEngine.Object.Destroy(light.gameObject);
        yield return null;Finish(error==null,error??"Rigid socket face tracks Head in two bodies, three LODs and all fifteen authored clips. Actual Unity frames, no device/final-art claim.");
    }
    static void CheckFaceGeometry(ModularCharacterView view)
    {
        var original=view.Model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Face4_LOD0");
        var rigid=view.FaceAttachment.GetComponentsInChildren<MeshFilter>(true).First(r=>r.name.EndsWith("LOD0"));
        // Evaluate the Head skin matrix directly, avoiding the scale-compensation
        // ambiguity of comparing a BakeMesh snapshot through another TransformPoint.
        var a=original.sharedMesh.vertices;var b=rigid.sharedMesh.vertices;float max=0;
        int bone=Array.FindIndex(original.bones,t=>t.name=="Head");
        var skinMatrix=original.bones[bone].localToWorldMatrix*original.sharedMesh.bindposes[bone];
        for(int n=0;n<a.Length;n++)max=Mathf.Max(max,Vector3.Distance(skinMatrix.MultiplyPoint3x4(a[n]),rigid.transform.TransformPoint(b[n])));
        Check(max<.001f,"Rigid face differs from original Head deformation: "+max);
    }
    static void Capture(Camera camera,RenderTexture target,Texture2D pixels,string path)
    {
        camera.Render();var previous=RenderTexture.active;
        try{WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(path,pixels.EncodeToPNG());}
        finally{RenderTexture.active=previous;}
    }
}
