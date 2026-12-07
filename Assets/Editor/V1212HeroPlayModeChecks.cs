using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

[InitializeOnLoad]
public static partial class V1212HeroPlayModeChecks
{
    const string Active="V1212.Review.Active",Output="V1212.Review.Output";
    static bool started,ended;static int checks,exitCode;static string error;static double deadline;
    static V1212HeroPlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
        string path="Docs/0.121.2/UnityReview/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(path);
        SessionState.SetString(Output,path);SessionState.SetBool(Active,true);Subscribe();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){started=ended=false;checks=exitCode=0;error=null;deadline=EditorApplication.timeSinceStartup+240;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string text,string stack,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))error=text;}
    static void Tick(){
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exitCode);return;}
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Timeout");return;}
        if(!EditorApplication.isPlaying||started)return;started=true;
        new GameObject("WholeHeroSetReview").AddComponent<ModularAttachmentsReviewRunner>().StartCoroutine(Run());
    }
    static void Finish(bool pass,string reason){if(ended)return;ended=true;exitCode=pass?0:1;File.WriteAllText(SessionState.GetString(Output,"")+"/result.txt",(pass?"PASS ":"FAIL ")+checks+"\n"+reason);if(!pass)Debug.LogError(reason);EditorApplication.ExitPlaymode();}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static ModularCharacterView Actor(ModularCharacterDefinition kit,bool female,int shape,int face,Vector3 position)
    {
        var p=CharacterVisualProfile.Create(female?121212:121213,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);
        p.bodyShape=shape;p.face=face;p.skin=new Color(.82f,.63f,.51f);p.hairColor=new Color(.05f,.04f,.055f);p.eyes=new Color(.16f,.38f,.6f);p.height=p.width=1;
        var root=new GameObject(female?"Provided.Female":"Provided.Male");root.transform.position=position;
        var view=root.AddComponent<ModularCharacterView>();view.enabled=false;view.Initialize(kit,p,0);
        view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,offHandWeapon=HeroWeapon.Shield});
        view.Model.GetComponent<LODGroup>().ForceLOD(0);view.Sample("Idle",.2f);return view;
    }
    static IEnumerator Run()
    {
        string folder=SessionState.GetString(Output,"");var owned=new List<GameObject>();
        var camera=new GameObject("WholeSetReviewCamera").AddComponent<Camera>();owned.Add(camera.gameObject);
        camera.orthographic=true;camera.orthographicSize=1.4f;camera.transform.position=new Vector3(0,1.18f,-5);camera.transform.LookAt(new Vector3(0,1.18f,0));
        camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.04f,.055f,.075f);camera.allowHDR=false;
        var light=new GameObject("WholeSetReviewKey").AddComponent<Light>();owned.Add(light.gameObject);light.type=LightType.Directional;light.intensity=1.05f;light.transform.rotation=Quaternion.Euler(35,-35,0);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.6f,.63f,.7f);
        var target=WorldRenderTarget.Create(1280,720,"ProvidedHeroReview");camera.targetTexture=target;camera.aspect=1280f/720;
        var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);var mesh=new Mesh();var metrics=new List<string>{"Sex,Shape,Armor,LOD,Renderers,Triangles,SharedMaterials"};
        using(var trial=new V1212HeroAssetBuilder.KitScope())using(GameSaveService.OpenIsolatedValidationStore()){
            string before=JsonUtility.ToJson(GameSaveService.Current);int rng=GameSaveService.Current.randomState;float scale=Time.timeScale;
            try{
                var shader=Shader.Find("InfiniteGacha/HeroAuthoredSurface");Check(shader!=null,"Shader missing");
                Check(!ShaderUtil.GetShaderMessages(shader).Any(m=>m.severity==UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error),"Shader errors");
                var legacy=Object.Instantiate(ModularCharacterFactory.Definition);legacy.defaultMaleBodyVariantId=legacy.defaultFemaleBodyVariantId=null;
                var oldMale=Actor(legacy,false,0,0,new Vector3(-.7f,0,0));var oldFemale=Actor(legacy,true,0,1,new Vector3(.7f,0,0));
                Capture(camera,target,pixels,folder+"/01-Before-current-reference.png");Object.DestroyImmediate(oldMale.gameObject);Object.DestroyImmediate(oldFemale.gameObject);Object.DestroyImmediate(legacy);
                foreach(bool female in new[]{false,true})foreach(int shape in new[]{0,1,2})foreach(int face in new[]{0,1}){
                    var view=Actor(trial.kit,female,shape,face,Vector3.zero);owned.Add(view.gameObject);
                    Check(view.SelectedBodyVariantId=="hero1212."+(female?"female":"male"),"New body fell back: "+view.BodyVariantFallbackReason);
                    Check(view.Profile.face==200+face&&view.Profile.hair==200,"Authored preset did not resolve");
                    Check(view.HairAttachment!=null&&view.GetSkinnedAttachment(ModularAttachmentSlot.Face)!=null,"Hair/face absent");
                    Check(view.Model.GetComponentsInChildren<Animator>(true).Length==0,"Second controller");
                    var group=view.Model.GetComponent<LODGroup>();
                    foreach(var armor in new[]{HeroArmor.None,HeroArmor.Leather,HeroArmor.Plate}){
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,offHandWeapon=HeroWeapon.Shield,armor=armor});
                        var armorPiece=view.GetSkinnedAttachment(ModularAttachmentSlot.Armor);Check(armor==HeroArmor.Leather?armorPiece!=null&&armorPiece.activeSelf:armorPiece==null||!armorPiece.activeSelf,"Wrong official armor family");
                        long previous=long.MaxValue;
                        for(int lod=0;lod<3;lod++){
                            group.ForceLOD(lod);var listed=new HashSet<Renderer>(group.GetLODs().SelectMany(l=>l.renderers));
                            var rigid=view.GetComponentsInChildren<Renderer>(true).Where(r=>r.gameObject.activeInHierarchy&&r.enabled&&!listed.Contains(r));
                            var renderers=group.GetLODs()[lod].renderers.Concat(rigid).Distinct().ToArray();long triangles=renderers.Sum(r=>Triangles(MeshOf(r)));
                            Check(triangles<previous&&triangles<=trial.kit.maxLod0Triangles,"LOD/budget exceeds: "+triangles);previous=triangles;
                            Check(renderers.Length<=trial.kit.maxActiveRenderers,"Renderer budget");
                            metrics.Add((female?"Female":"Male")+","+shape+","+armor+","+lod+","+renderers.Length+","+triangles+","+renderers.SelectMany(r=>r.sharedMaterials).Distinct().Count());
                            foreach(var clip in trial.kit.motions)for(int sample=0;sample<3;sample++){
                                view.Sample(clip.name,clip.length*(sample+.2f)/3f);
                                foreach(var skin in renderers.OfType<SkinnedMeshRenderer>()){
                                    skin.BakeMesh(mesh);Check(mesh.vertexCount>0&&mesh.vertices.All(v=>Finite(v.x)&&Finite(v.y)&&Finite(v.z)),"Invalid animated mesh: "+skin.name);
                                    Check(mesh.bounds.size.magnitude<5,"Exploded skin: "+skin.name+" "+clip.name);
                                    Check(skin.bones.All(b=>b.IsChildOf(view.Model)&&!b.IsChildOf(view.GetSkinnedAttachment(ModularAttachmentSlot.Top)?.transform)),"Foreign garment skeleton");
                                }
                            }
                        }
                    }
                    if(shape==0&&face==0){
                        group.ForceLOD(0);view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,offHandWeapon=HeroWeapon.Shield});view.Sample("Idle",.2f);
                        Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-Civil-Front.png");
                        view.transform.rotation=Quaternion.Euler(0,90,0);Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-Civil-Side.png");
                        view.transform.rotation=Quaternion.Euler(0,180,0);Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-Civil-Back.png");view.transform.rotation=Quaternion.identity;
                        foreach(string motion in new[]{"Run","Slash","Thrust","Death"}){view.Sample(motion,.35f);Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-"+motion+".png");}
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,armor=HeroArmor.Leather});view.Sample("Idle",.2f);Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-LightArmor.png");
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.None});view.Sample("Idle",.2f);
                        camera.orthographicSize=.40f;camera.transform.position=new Vector3(0,2.05f,-5);camera.transform.LookAt(new Vector3(0,2.05f,0));
                        Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-FaceOval-Hair.png");view.SetFaceStyle(201);Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-FaceNarrow-Hair.png");
                        camera.orthographicSize=.25f;camera.transform.position=view.MainGrip!=null?view.MainGrip.position+Vector3.back*5:new Vector3(-.4f,1.1f,-5);camera.transform.LookAt(camera.transform.position+Vector3.forward);
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword});view.Sample("Idle",.2f);
                        var hand=view.MainGrip.position;camera.transform.position=hand+Vector3.back*5;camera.transform.LookAt(hand);Capture(camera,target,pixels,folder+"/"+(female?"Female":"Male")+"-SwordGrip.png");
                        camera.orthographicSize=1.4f;camera.transform.position=new Vector3(0,1.18f,-5);camera.transform.LookAt(new Vector3(0,1.18f,0));
                    }
                    owned.Remove(view.gameObject);Object.DestroyImmediate(view.gameObject);
                }
                var male=Actor(trial.kit,false,0,0,new Vector3(-.7f,0,0));owned.Add(male.gameObject);var woman=Actor(trial.kit,true,0,1,new Vector3(.7f,0,0));owned.Add(woman.gameObject);
                Capture(camera,target,pixels,folder+"/02-After-current-reference.png");
                for(int l=1;l<3;l++){male.Model.GetComponent<LODGroup>().ForceLOD(l);woman.Model.GetComponent<LODGroup>().ForceLOD(l);Capture(camera,target,pixels,folder+"/Pair-LOD"+l+".png");}
                File.WriteAllLines(folder+"/metrics.csv",metrics);
                male.gameObject.SetActive(false);woman.gameObject.SetActive(false);
                ActualFactoryReview(trial.kit,camera,target,pixels,folder);
                Check(before==JsonUtility.ToJson(GameSaveService.Current)&&rng==GameSaveService.Current.randomState&&scale==Time.timeScale,"Presentation mutated campaign/time/RNG");
                File.WriteAllText(folder+"/scope.txt","Native PlayMode review using all supplied-derived pieces on the existing game42 rig and approved existing clips. Current before reference, not restored historical golden. Finite skin/budget assertions are not proof of absence of clipping; manually inspect captures before activating. Not device certification or full historical suite/build.");
            }catch(Exception e){error=e.ToString();}
        }
        if(error==null)try{ArenaReviewIsolated(folder);}catch(Exception e){error=e.ToString();}
        camera.targetTexture=null;target.Release();Object.Destroy(target);Object.Destroy(pixels);Object.Destroy(mesh);foreach(var go in owned)if(go!=null)Object.Destroy(go);
        yield return null;Finish(error==null,error??"Native whole-set PlayMode checks passed. Visual review still required before production activation.");
    }
    static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
    static Mesh MeshOf(Renderer r)=>r is SkinnedMeshRenderer s?s.sharedMesh:r.GetComponent<MeshFilter>().sharedMesh;
    static long Triangles(Mesh m){long n=0;for(int s=0;s<m.subMeshCount;s++)n+=m.GetIndexCount(s)/3;return n;}
    static void Capture(Camera camera,RenderTexture target,Texture2D pixels,string path){camera.Render();var old=RenderTexture.active;try{WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(path,pixels.EncodeToPNG());}finally{RenderTexture.active=old;}}
}
