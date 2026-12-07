using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class V109WardrobePlayModeChecks
{
    const string Active="V109.Wardrobe.Active",Output="V109.Wardrobe.Output";
    static bool started,ended;static int checks,code;static string error;static double deadline;
    static V109WardrobePlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        var folder="Docs/0.109.0/WardrobeCaptures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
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
        new GameObject("V109WardrobeRunner").AddComponent<ModularAttachmentsReviewRunner>().StartCoroutine(Run());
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
        var stage=new GameObject("WardrobeStage");var views=new ModularCharacterView[2];
        var cameraObject=new GameObject("ReviewCamera");var camera=cameraObject.AddComponent<Camera>();
        camera.orthographic=true;camera.orthographicSize=1.55f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.07f,.105f);
        cameraObject.transform.position=new Vector3(0,1.3f,-5);cameraObject.transform.LookAt(new Vector3(0,1.3f,0));
        var light=new GameObject("ReviewLight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(35,-35,0);
        RenderSettings.ambientLight=new Color(.55f,.6f,.7f);
        var target=WorldRenderTarget.Create(960,720,"Wardrobe109Capture");camera.targetTexture=target;camera.aspect=960f/720;
        var pixels=new Texture2D(960,720,TextureFormat.RGB24,false);
        string folder=SessionState.GetString(Output,"");int frame=0;
        using(GameSaveService.OpenIsolatedValidationStore())
        {
            string before=JsonUtility.ToJson(GameSaveService.Current);
            try
            {
                for(int i=0;i<2;i++)
                {
                    var p=CharacterVisualProfile.Create(10911,HeroGender.Masculino,HeroRole.Vanguard,2);p.face=6;p.bodyShape=0;p.hair=10;p.top=i==0?0:12;p.bottom=i==0?0:6;p.boots=i==0?0:3;p.width=1;p.height=1;p.hairColor=new Color(.72f,.4f,.15f);
                    var root=new GameObject(i==0?"Original.Shirt":"Transferred.Shirt");root.transform.SetParent(stage.transform,false);root.transform.localPosition=new Vector3(i==0?-.7f:.7f,0,0);
                    views[i]=root.AddComponent<ModularCharacterView>();views[i].Initialize(kit,p,0);views[i].enabled=false;views[i].Model.GetComponent<LODGroup>().ForceLOD(0);
                    Check(views[i].FaceAttachment!=null,"Missing native socket face");
                }
                var anchor=views.Select(v=>v.FaceSocket.localPosition).ToArray();
                var rotations=views.Select(v=>v.FaceSocket.localRotation).ToArray();
                views[1].SetWardrobeStyle(ModularAttachmentSlot.Top,0);
                Capture(camera,target,pixels,folder+"/Before.png");
                views[1].SetWardrobeStyle(ModularAttachmentSlot.Top,12);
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
                            if(i==1&&sample==6)CheckGarmentGeometry(views[i],motion);
                        }
                        Capture(camera,target,pixels,folder+"/Frame"+(frame++).ToString("D3")+"-960x720.png");
                    }
                    foreach(var view in views)view.transform.localRotation=Quaternion.Euler(0,90,0);
                    Capture(camera,target,pixels,folder+"/"+motion+"-Side.png");
                    foreach(var view in views)view.transform.localRotation=Quaternion.Euler(0,180,0);
                    Capture(camera,target,pixels,folder+"/"+motion+"-Back.png");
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
            if(error==null)
            {
                // Real deferred-destruction cycles, not repeated calls in one frozen frame.
                for(int cycle=-1;cycle<20;cycle++)
                {
                    try
                    {
                        var view=views[1];
                        view.SetWardrobeStyle(ModularAttachmentSlot.Top,0);view.SetWardrobeStyle(ModularAttachmentSlot.Bottom,0);view.SetWardrobeStyle(ModularAttachmentSlot.Boots,0);
                    }
                    catch(Exception e){error=e.ToString();}
                    yield return null;
                    if(error!=null)break;
                    try
                    {
                        var view=views[1];
                        view.SetWardrobeStyle(ModularAttachmentSlot.Top,12);view.SetWardrobeStyle(ModularAttachmentSlot.Bottom,6);view.SetWardrobeStyle(ModularAttachmentSlot.Boots,3);
                    }
                    catch(Exception e){error=e.ToString();}
                    yield return null;
                    if(error!=null)break;
                    int objects=stage.GetComponentsInChildren<Transform>(true).Length;
                    if(cycle==-1)SessionState.SetInt("V109.Wardrobe.Objects",objects);
                    else try{Check(objects==SessionState.GetInt("V109.Wardrobe.Objects",0),"Catalog cycles grew objects/listeners");}catch(Exception e){error=e.ToString();}
                }
                try{Check(before==JsonUtility.ToJson(GameSaveService.Current),"Catalog cycles mutated campaign/RNG");}catch(Exception e){error=e.ToString();}
            }
        }
        camera.targetTexture=null;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(pixels);UnityEngine.Object.Destroy(stage);UnityEngine.Object.Destroy(cameraObject);UnityEngine.Object.Destroy(light.gameObject);
        yield return null;Finish(error==null,error??"Original male shirt vs actually transferred unweighted shirt, balanced body, fifteen clips/transitions and shared reference bones. Lower clothes are P50-style preweighted catalog fixtures, not another transfer.");
    }
    static Vector3[] SkinPoints(SkinnedMeshRenderer skin)
    {
        var vertices=skin.sharedMesh.vertices;var weights=skin.sharedMesh.boneWeights;var bind=skin.sharedMesh.bindposes;
        var matrices=skin.bones.Select((bone,n)=>bone.localToWorldMatrix*bind[n]).ToArray();
        for(int n=0;n<vertices.Length;n++)
        {
            var v=vertices[n];var w=weights[n];
            vertices[n]=matrices[w.boneIndex0].MultiplyPoint3x4(v)*w.weight0+
                matrices[w.boneIndex1].MultiplyPoint3x4(v)*w.weight1+
                matrices[w.boneIndex2].MultiplyPoint3x4(v)*w.weight2+
                matrices[w.boneIndex3].MultiplyPoint3x4(v)*w.weight3;
        }
        return vertices;
    }
    static void CheckGarmentGeometry(ModularCharacterView view,string motion)
    {
        var original=view.Model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Top0_LOD0");
        var piece=view.GetSkinnedAttachment(ModularAttachmentSlot.Top);
        Check(piece!=null,"Transferred shirt missing");
        var skin=piece.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
        Check(skin.bones.All(b=>b.IsChildOf(view.Model)&&!b.IsChildOf(piece.transform)),"Clothes use their own rig");
        var a=SkinPoints(original);var b=SkinPoints(skin);float max=0;
        foreach(var v in b)
        {
            float min=float.MaxValue;foreach(var expected in a)min=Mathf.Min(min,(v-expected).sqrMagnitude);
            max=Mathf.Max(max,Mathf.Sqrt(min));
        }
        File.AppendAllText(SessionState.GetString(Output,"")+"/deformation.csv",motion+","+max.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+"\n");
        Check(max<.03f,"Transferred geometry separates from reference shirt: "+motion+" "+max);
    }
    static void Capture(Camera camera,RenderTexture target,Texture2D pixels,string path)
    {
        camera.Render();var previous=RenderTexture.active;
        try{WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(path,pixels.EncodeToPNG());}
        finally{RenderTexture.active=previous;}
    }
}
