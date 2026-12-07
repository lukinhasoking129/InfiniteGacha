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
public static partial class V122CreatureLodPlayModeChecks
{
    const string Active="V122.Review.Active",Output="V122.Review.Output",Headless="V122.Review.Headless";
    static IEnumerator work;static IDisposable store;static bool ended;static int checks,code;static string error;static double deadline;
    static string Folder=>SessionState.GetString(Output,"");
    static V122CreatureLodPlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()=>Start(false);
    public static void RunHeadlessBatch()=>Start(true);
    static void Start(bool headless)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetString(Output,V122CreatureLodBuilder.Evidence+"/"+(headless?"Motion":"UnityReview")+"/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Active,true);SessionState.SetBool(Headless,headless);EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){work=null;ended=false;checks=code=0;error=null;deadline=EditorApplication.timeSinceStartup+240;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string text,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))error=text;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(ended)return;if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Timeout");return;}if(!EditorApplication.isPlaying)return;
        try{if(work==null){store=GameSaveService.OpenIsolatedValidationStore();work=Run();}if(!work.MoveNext())Finish(true,"Existing Unity presentation sampled on unchanged rigs. No new animation, gameplay or device certification.");}
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void Finish(bool ok,string reason)
    {
        if(ended)return;ended=true;code=ok?0:1;(work as IDisposable)?.Dispose();store?.Dispose();Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/result.txt",(ok?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static MeshyCreatureSet.Model Model(string name,bool old)
    {
        var kind=(MeshyCreatureKind)Enum.Parse(typeof(MeshyCreatureKind),name);
        var original=kind==MeshyCreatureKind.WolfMount?MeshyBiomePresentation.WolfMount:MeshyCreaturePresentation.Set.Find(kind);
        return new MeshyCreatureSet.Model{kind=kind,prefab=AssetDatabase.LoadAssetAtPath<GameObject>(old?V122CreatureLodBuilder.Original(name):V122CreatureLodBuilder.Root+"/"+name+"/"+name+".prefab"),surface=original.surface,sourceBoneCount=original.sourceBoneCount,gaitBones=original.gaitBones,rightGripBone=original.rightGripBone,rightGripOffset=original.rightGripOffset};
    }
    static MeshyCreatureView Actor(string name,bool old,float x,List<GameObject> owned)
    {
        var root=new GameObject((old?"Before.":"After.")+name);root.transform.position=new Vector3(x,0,0);owned.Add(root);
        var spec=Model(name,old);var visual=Object.Instantiate(spec.prefab,root.transform,false);var view=visual.AddComponent<MeshyCreatureView>();view.Initialize(spec,root.transform);return view;
    }
    static IEnumerator Run()
    {
        bool headless=SessionState.GetBool(Headless);Directory.CreateDirectory(Folder);if(!headless)Directory.CreateDirectory(Folder+"/Frames");
        string untouched=JsonUtility.ToJson(GameSaveService.Current);float timeScale=Time.timeScale;int originalCameras=Object.FindObjectsOfType<Camera>().Length;
        var owned=new List<GameObject>();Camera camera=null;RenderTexture target=null;Texture2D pixels=null;var baked=new Mesh();var metrics=new List<string>{"Name,LOD,Samples,MaxSeamOpeningWorldMeters"};int frame=0;
        try{
            if(!headless){
                camera=new GameObject("V122DisposableReviewCamera").AddComponent<Camera>();owned.Add(camera.gameObject);camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.08f,.10f,.14f);camera.allowHDR=false;camera.aspect=1.5f;
                var light=new GameObject("V122ReviewKey").AddComponent<Light>();owned.Add(light.gameObject);light.type=LightType.Directional;light.intensity=1.1f;light.transform.rotation=Quaternion.Euler(35,-35,0);
                RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.55f,.58f,.64f);
                target=WorldRenderTarget.Create(768,512,"V122CreatureReview");pixels=new Texture2D(768,512,TextureFormat.RGB24,false);camera.targetTexture=target;
            }
            foreach(string name in V122CreatureLodBuilder.Names){
                var old=Actor(name,true,-1.6f,owned);var current=Actor(name,false,1.6f,owned);var pair=new[]{old,current};
                var kind=current.Kind;var unit=kind==MeshyCreatureKind.WolfMount?V106DomainChecks.Sample(MeshyCreatureKind.Horse):V106DomainChecks.Sample(kind);
                var groups=current.GetComponentsInChildren<LODGroup>(true);var skins=current.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                int nodes=current.GetComponentsInChildren<Transform>(true).Length;string unitBefore=JsonUtility.ToJson(unit);int baseHp=unit.hp;
                var seams=skins.ToDictionary(s=>s,SeamPairs);float[] maximum={0,0,0};
                foreach(var view in pair)view.Apply(unit,0);
                if(!headless)FrameCamera(camera,pair);
                for(int level=0;level<3;level++){
                    foreach(var view in pair)foreach(var group in view.GetComponentsInChildren<LODGroup>(true))group.ForceLOD(level);
                    foreach(var view in pair)view.Apply(unit,0);
                    if(!headless)Capture(camera,target,pixels,name+"-LOD"+level+"-Rest",false);
                    // Explicit clocks exercise 0x pause, .5x/1x/2x/3x sampling,
                    // rewind, movement, strike, hit and death; official state is read-only.
                    foreach(float speed in new[]{0f,.5f,1f,2f,3f})for(int sample=0;sample<12;sample++){
                        float clock=sample/12f*speed;unit.hp=sample>=10?0:baseHp;unit.attackEffect=sample==5?.5f:0;unit.flash=sample==8?.25f:0;
                        foreach(var view in pair){view.transform.parent.position=new Vector3(view==old?-1.6f:1.6f,0,Mathf.Sin(clock)*.1f);view.Apply(unit,clock);}
                        var skin=V122CreatureLodBuilder.Skin(current.gameObject,level);skin.BakeMesh(baked);var vertices=baked.vertices;
                        Check(vertices.Length==skin.sharedMesh.vertexCount&&vertices.All(v=>Finite(v.x)&&Finite(v.y)&&Finite(v.z)),"Invalid deformed skin");
                        foreach(var seam in seams[skin]){
                            float opening=skin.transform.TransformVector(vertices[seam.x]-vertices[seam.y]).magnitude;
                            maximum[level]=Mathf.Max(maximum[level],opening);if(level>0)Check(opening<.0001f,"Animated UV seam opened: "+name+" "+level+" "+opening);
                        }
                        Check(JsonUtility.ToJson(unit).Length>0,"Unit lost");
                    }
                    unit.hp=baseHp;unit.attackEffect=.5f;unit.flash=0;
                    foreach(var view in pair){view.transform.parent.position=new Vector3(view==old?-1.6f:1.6f,0,0);view.Apply(unit,.35f);}
                    if(!headless)Capture(camera,target,pixels,name+"-LOD"+level+"-Motion",false);
                    metrics.Add(name+","+level+",60,"+maximum[level].ToString("R",System.Globalization.CultureInfo.InvariantCulture));
                }
                if(!headless){
                    // Four seconds at normal presentation speed, old/new side by
                    // side, identical state/clock/light and a stable camera.
                    foreach(var view in pair)foreach(var group in view.GetComponentsInChildren<LODGroup>(true))group.ForceLOD(2);
                    for(int f=0;f<48;f++){
                        float clock=f/12f;unit.hp=f>=42?0:baseHp;unit.attackEffect=f==24?.5f:0;unit.flash=f==34?.25f:0;
                        foreach(var view in pair){view.transform.parent.position=new Vector3(view==old?-1.6f:1.6f,0,Mathf.Sin(clock*2)*.12f);view.Apply(unit,clock);}
                        Capture(camera,target,pixels,"Frames/"+(frame++).ToString("D5"),true);yield return null;
                    }
                }
                unit.hp=baseHp;unit.attackEffect=unit.flash=0;Check(JsonUtility.ToJson(unit)==unitBefore,"Presentation changed official unit fields");
                Check(current.GetComponentsInChildren<Transform>(true).Length==nodes,"Sampling grows hierarchy");
                foreach(var view in pair){var root=view.transform.parent.gameObject;owned.Remove(root);Object.DestroyImmediate(root);}yield return null;
            }
            if(!headless)ActualFactoryReview(camera,target,pixels,owned);
            Check(untouched==JsonUtility.ToJson(GameSaveService.Current)&&timeScale==Time.timeScale,"Presentation changed save/RNG/global time");
            File.WriteAllLines(Folder+"/motion-seams.csv",metrics);File.WriteAllText(Folder+"/scope.txt","Left original lower LODs; right connected candidates. Actual Unity existing presentation, 12 fps intended playback, four seconds per species, LOD2 comparison deliberately enlarged for defect inspection. Rest/motion PNGs for LOD0/1/2. Not full arena/gameplay or device/FPS proof; non-goblin animations remain provisional. No new clips or generated frames.");
        }finally{
            if(camera!=null)camera.targetTexture=null;if(target!=null){target.Release();Object.DestroyImmediate(target);}if(pixels!=null)Object.DestroyImmediate(pixels);Object.DestroyImmediate(baked);foreach(var root in owned)if(root!=null)Object.DestroyImmediate(root);
        }
        yield return null;Check(Object.FindObjectsOfType<Camera>().Length==originalCameras,"Review camera leak");
    }
    static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
    static List<Vector2Int> SeamPairs(SkinnedMeshRenderer skin)
    {
        float eps=skin.sharedMesh.bounds.size.magnitude*1e-6f;var seen=new Dictionary<Vector3Int,int>();var pairs=new List<Vector2Int>();var vertices=skin.sharedMesh.vertices;
        for(int i=0;i<vertices.Length;i++){var v=vertices[i];var key=new Vector3Int(Mathf.RoundToInt(v.x/eps),Mathf.RoundToInt(v.y/eps),Mathf.RoundToInt(v.z/eps));if(seen.TryGetValue(key,out int other))pairs.Add(new Vector2Int(other,i));else seen.Add(key,i);}return pairs;
    }
    static void FrameCamera(Camera camera,MeshyCreatureView[] views)
    {
        var bounds=new Bounds(Vector3.zero,Vector3.zero);bool first=true;var mesh=new Mesh();
        try{foreach(var view in views){var skin=V122CreatureLodBuilder.Skin(view.gameObject,0);skin.BakeMesh(mesh);foreach(var vertex in mesh.vertices){var p=skin.transform.TransformPoint(vertex);if(first){bounds=new Bounds(p,Vector3.zero);first=false;}else bounds.Encapsulate(p);}}}finally{Object.DestroyImmediate(mesh);}
        camera.orthographicSize=Mathf.Max(bounds.size.y*.65f,bounds.size.x/(camera.aspect*2)*1.15f);camera.transform.position=bounds.center+new Vector3(0,bounds.size.y*.08f,-10);camera.transform.LookAt(bounds.center);
    }
    static void Capture(Camera camera,RenderTexture target,Texture2D pixels,string name,bool jpeg)
    {
        var previous=RenderTexture.active;try{camera.Render();WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(Folder+"/"+name+(jpeg?".jpg":".png"),jpeg?pixels.EncodeToJPG(85):pixels.EncodeToPNG());}finally{RenderTexture.active=previous;}
    }
    static void ActualFactoryReview(Camera camera,RenderTexture target,Texture2D pixels,List<GameObject> owned)
    {
        var parent=new GameObject("V122OfficialFactoryFixture");owned.Add(parent);
        for(int i=0;i<V122CreatureLodBuilder.Names.Length;i++){
            string name=V122CreatureLodBuilder.Names[i];var kind=(MeshyCreatureKind)Enum.Parse(typeof(MeshyCreatureKind),name);var unit=kind==MeshyCreatureKind.WolfMount?V106DomainChecks.Sample(MeshyCreatureKind.Goblin,true):V106DomainChecks.Sample(kind);
            if(kind==MeshyCreatureKind.WolfMount)unit.mountType="Lobo de Guerra Goblin";
            string before=JsonUtility.ToJson(unit);var actor=ProceduralAvatarFactory.Build(unit,parent.transform,29);
            Check(actor.GetComponentsInChildren<MeshyCreatureView>(true).Any(v=>v.Kind==kind),"Official factory misses "+kind);
            foreach(var view in actor.GetComponentsInChildren<MeshyCreatureView>(true)){
                string species=view.Kind.ToString();var candidate=AssetDatabase.LoadAssetAtPath<GameObject>(V122CreatureLodBuilder.Root+"/"+species+"/"+species+".prefab");
                if(candidate==null)continue;for(int level=1;level<3;level++)V122CreatureLodBuilder.Skin(view.gameObject,level).sharedMesh=V122CreatureLodBuilder.Skin(candidate,level).sharedMesh;
            }
            foreach(var group in actor.GetComponentsInChildren<LODGroup>(true))group.ForceLOD(2);
            var motion=actor.GetComponent<ProceduralAvatarMotion>();motion.CaptureRestTransform();motion.Apply(unit,.2f);
            Check(before==JsonUtility.ToJson(unit),"Factory presentation changes participant");
            var views=actor.GetComponentsInChildren<MeshyCreatureView>(true);FrameCamera(camera,views);Capture(camera,target,pixels,"Factory-"+name,false);Object.DestroyImmediate(actor);
        }
        owned.Remove(parent);Object.DestroyImmediate(parent);
    }
}
