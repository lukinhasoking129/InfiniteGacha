using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V1211HeroPlayModeChecks
{
    const string Active="V1211.Hero.Active",Output="V1211.Hero.Output";
    static bool started,ended;static int checks,code;static string error;static double deadline;
    static V1211HeroPlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        string folder="Docs/0.121.1/Captures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        SessionState.SetString(Output,folder);SessionState.SetBool(Active,true);Subscribe();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=ended=false;checks=code=0;error=null;deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string stack,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))error=message;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Timeout");return;}
        if(!EditorApplication.isPlaying||started)return;started=true;
        new GameObject("HeroContractReviewRunner").AddComponent<ModularAttachmentsReviewRunner>().StartCoroutine(Run());
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Finish(bool passed,string reason)
    {
        if(ended)return;ended=true;code=passed?0:1;
        File.WriteAllText(SessionState.GetString(Output,"")+"/result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(!passed)Debug.LogError(reason);EditorApplication.ExitPlaymode();
    }
    static ModularCharacterView Actor(ModularCharacterDefinition kit,CharacterVisualProfile profile)
    {
        var root=new GameObject("FemalePants.IsolatedReview");var view=root.AddComponent<ModularCharacterView>();
        view.Initialize(kit,profile,0);view.enabled=false;view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword});
        view.Model.GetComponent<LODGroup>().ForceLOD(0);return view;
    }
    static IEnumerator Run()
    {
        var kit=V1211HeroCandidateBuilder.CreateIsolatedReviewKit();ModularCharacterView beforeView=null,afterView=null;
        var camera=new GameObject("HeroReviewCamera").AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=1.43f;
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.045f,.065f,.09f);
        camera.transform.position=new Vector3(0,1.2f,-5);camera.transform.LookAt(new Vector3(0,1.2f,0));
        var light=new GameObject("HeroReviewLight").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.transform.rotation=Quaternion.Euler(35,-35,0);
        RenderSettings.ambientLight=new Color(.55f,.6f,.7f);
        var target=WorldRenderTarget.Create(1280,720,"HeroContractReview");camera.targetTexture=target;camera.aspect=1280f/720;
        var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);string folder=SessionState.GetString(Output,"");
        using(GameSaveService.OpenIsolatedValidationStore())
        {
            string save=JsonUtility.ToJson(GameSaveService.Current);int random=GameSaveService.Current.randomState;float time=Time.timeScale;
            try
            {
                var p=CharacterVisualProfile.Create(121101,HeroGender.Feminino,HeroRole.Vanguard,2);p.bodyShape=0;p.bottom=V1211HeroCandidateBuilder.ReviewIndex;p.top=0;p.boots=0;
                kit.pieceMaterials[0].mode=ModularMaterialMode.KitPalette;
                beforeView=Actor(kit,p);beforeView.Sample("Idle",.2f);Capture(camera,target,pixels,folder+"/01-ForcedKitPalette.png");
                UnityEngine.Object.DestroyImmediate(beforeView.gameObject);beforeView=null;
                kit.pieceMaterials[0].mode=ModularMaterialMode.PreserveAuthored;
                afterView=Actor(kit,p);afterView.Sample("Idle",.2f);Capture(camera,target,pixels,folder+"/02-PreservedPBR.png");
                var piece=afterView.GetSkinnedAttachment(ModularAttachmentSlot.Bottom);Check(piece!=null,"Candidate not attached");
                var skins=piece.GetComponentsInChildren<SkinnedMeshRenderer>(true);Check(skins.Length==3,"Three native LODs absent");
                var expected=AssetDatabase.LoadAssetAtPath<Material>(V1211HeroCandidateBuilder.Root+"/Surface.mat");
                Check(skins.All(s=>s.sharedMaterial==expected),"Native material replaced or cloned");
                var group=afterView.Model.GetComponent<LODGroup>();var baked=new Mesh();
                try
                {
                    foreach(var clip in kit.motions)for(int lod=0;lod<3;lod++)for(int sample=0;sample<5;sample++)
                    {
                        group.ForceLOD(lod);afterView.Sample(clip.name,clip.length*sample/5f);skins[lod].BakeMesh(baked);
                        Check(baked.vertexCount>0&&baked.vertices.All(v=>Finite(v.x)&&Finite(v.y)&&Finite(v.z)),"Non-finite candidate skin: "+clip.name);
                        Check(skins[lod].bones.All(b=>b.IsChildOf(afterView.Model)&&!b.IsChildOf(piece.transform)),"Second skeleton during clip");
                        Check(group.GetLODs()[lod].renderers.Contains(skins[lod]),"Candidate lost from shared LOD");
                    }
                }
                finally{UnityEngine.Object.DestroyImmediate(baked);}
                group.ForceLOD(0);afterView.Sample("Walk",.35f);afterView.transform.localRotation=Quaternion.Euler(0,90,0);Capture(camera,target,pixels,folder+"/03-Walk-Side.png");
                afterView.Sample("Idle",.2f);afterView.transform.localRotation=Quaternion.Euler(0,180,0);Capture(camera,target,pixels,folder+"/04-Idle-Back.png");
                afterView.transform.localRotation=Quaternion.identity;afterView.Sample("Run",.3f);Capture(camera,target,pixels,folder+"/05-Run.png");
                afterView.Sample("Slash",.3f);Capture(camera,target,pixels,folder+"/06-Slash.png");
                afterView.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,armor=HeroArmor.Leather});afterView.Sample("Idle",.2f);
                Check(piece.activeSelf,"Light armor hid compatible lower");Capture(camera,target,pixels,folder+"/07-LightArmor.png");
                afterView.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword});afterView.Sample("Idle",.2f);
                for(int l=1;l<3;l++){group.ForceLOD(l);Capture(camera,target,pixels,folder+"/0"+(7+l)+"-LOD"+l+".png");}
                group.ForceLOD(0);camera.orthographicSize=6;Capture(camera,target,pixels,folder+"/10-Distant.png");
                for(int i=0;i<40;i++)afterView.RefreshEquipment(true);
                Check(piece==afterView.GetSkinnedAttachment(ModularAttachmentSlot.Bottom)&&skins.All(s=>s.sharedMaterial==expected),"Equipment refresh changed candidate/materials");
                Check(afterView.Model.GetComponentsInChildren<LODGroup>(true).Count(g=>g.enabled)==1,"Competing LODGroup");
                Check(save==JsonUtility.ToJson(GameSaveService.Current)&&random==GameSaveService.Current.randomState&&time==Time.timeScale,"Review changed campaign/RNG/time");
                MeasureSlice(afterView,folder);
                File.WriteAllText(folder+"/scope.txt","Current native isolated comparison, same candidate/profile/camera/pose: forced kit palette versus preserved provided PBR. Not historical baseline. Existing game42 body/clips, new pants only; not the new Meshy body, not production admission or devices. Technical finite-skin checks do not certify fit. Inspect these images before admission.");
            }
            catch(Exception e){error=e.ToString();}
        }
        camera.targetTexture=null;target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(pixels);
        if(beforeView!=null)UnityEngine.Object.Destroy(beforeView.gameObject);if(afterView!=null)UnityEngine.Object.Destroy(afterView.gameObject);
        UnityEngine.Object.Destroy(kit);UnityEngine.Object.Destroy(camera.gameObject);UnityEngine.Object.Destroy(light.gameObject);
        yield return null;Finish(error==null,error??"Native contract/PBR candidate review completed. Ten current Unity captures. New Meshy body and production admission NOT certified.");
    }
    static bool Finite(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value);
    static void MeasureSlice(ModularCharacterView view,string folder)
    {
        var lods=view.Model.GetComponent<LODGroup>().GetLODs();
        var listed=lods.SelectMany(l=>l.renderers).Distinct().ToArray();
        var rigid=view.GetComponentsInChildren<Renderer>(true).Where(r=>r.gameObject.activeInHierarchy&&r.enabled&&!listed.Contains(r)).ToArray();
        var rows=new System.Collections.Generic.List<string>{"LOD,Renderers,Triangles,MaterialSlots"};
        bool within=true;
        for(int level=0;level<3;level++)
        {
            var renderers=lods[level].renderers.Concat(rigid).Where(r=>r.gameObject.activeInHierarchy).Distinct().ToArray();
            long triangles=0;int slots=0;
            foreach(var renderer in renderers)
            {
                Mesh mesh=renderer is SkinnedMeshRenderer skin?skin.sharedMesh:renderer.GetComponent<MeshFilter>()?.sharedMesh;
                Check(mesh!=null,"Slice renderer without measurable mesh");
                for(int s=0;s<mesh.subMeshCount;s++)triangles+=mesh.GetIndexCount(s)/3;
                slots+=renderer.sharedMaterials.Length;
            }
            rows.Add(level+","+renderers.Length+","+triangles+","+slots);
            if(level==0)within=triangles<15000&&renderers.Length<=14;
        }
        File.WriteAllLines(folder+"/slice-budget.csv",rows);
        File.WriteAllText(folder+"/slice-budget-scope.txt","One balanced female, no armor, current sword/hair/face/boots and new pants. Active LOD lists plus unlisted active rigid renderers; triangle/material-slot counts, NOT measured GPU draw calls/FPS, collective stress or mobile certification. ART_DIRECTION slice LOD0 <15000 triangles / <=14 renderers: "+(within?"PASS":"FAIL"));
        Check(within,"Candidate exceeds existing character slice budget; not admitted");
    }
    static void Capture(Camera camera,RenderTexture target,Texture2D pixels,string path)
    {
        camera.Render();var previous=RenderTexture.active;
        try{WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(path,pixels.EncodeToPNG());}
        finally{RenderTexture.active=previous;}
    }
}
