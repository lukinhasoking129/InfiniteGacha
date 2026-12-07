using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V106PlayModeChecks
{
    const string Active="V106.Active",Report="V106.Report";
    static IEnumerator work;static IDisposable store;static bool ended;static int checks,code;static string failure;static double deadline;
    static string Folder=>SessionState.GetString(Report,"Docs/0.106.0/Captures");
    static V106PlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Active,true);SessionState.SetString(Report,"Docs/0.106.0/Captures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        ended=false;checks=code=0;failure=null;work=null;deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(ended)return;
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Fixture timeout");return;}
        if(!EditorApplication.isPlaying)return;
        try{if(work==null){store=GameSaveService.OpenIsolatedValidationStore();work=Run();}if(!work.MoveNext())Finish(true,"GPU import/poses/skin/LOD/mount and presentation purity. Provisional motion, not final animation or device certification.");}
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Finish(bool passed,string reason)
    {
        if(ended)return;ended=true;code=passed?0:1;(work as IDisposable)?.Dispose();store?.Dispose();
        Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static void Capture(Camera camera,string name,int width,int height)
    {
        var target=WorldRenderTarget.Create(width,height,"Creature106Capture");var previous=camera.targetTexture;
        var image=new Texture2D(width,height,TextureFormat.RGBA32,false);
        try
        {
            camera.targetTexture=target;camera.aspect=(float)width/height;camera.Render();WorldTextureReadback.Into(target,image);
            var pixels=image.GetPixels32();Check(pixels.Max(p=>p.r)-pixels.Min(p=>p.r)>40,"Empty capture "+name);
            Check(pixels.Count(p=>p.r>235&&p.b>235&&p.g<30)<pixels.Length/100,"Magenta shader "+name);
            File.WriteAllBytes(Folder+"/"+name+"-"+width+"x"+height+".png",image.EncodeToPNG());
        }
        finally{camera.targetTexture=previous;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);}
    }
    static IEnumerator Frame()
    {int frame=Time.frameCount;while(frame==Time.frameCount)yield return null;}
    static IEnumerator Run()
    {
        Directory.CreateDirectory(Folder);string untouched=JsonUtility.ToJson(GameSaveService.Current);var tier=GameQualityProfile.Current;
        int cameraCount=UnityEngine.Object.FindObjectsOfType<Camera>().Length,registered=GameRenderPipeline.RegisteredCameraCount;
        var root=new GameObject("V106DisposableGallery");var actors=new GameObject[6];var units=new CombatUnit[6];Material floor=null;
        var metrics=new StringBuilder("Empty-scene Windows Unity GPU fixture, six supplied visuals; not arena FPS, input certification or all poses.\n");
        try
        {
            V105DomainChecks.Quality(GameQualityTier.Medium);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.transform.SetParent(root.transform,false);
            ground.layer=29;ground.transform.localScale=new Vector3(25,.1f,20);ground.transform.localPosition=Vector3.down*.07f;
            floor=new Material(GameRenderPipeline.Ground);ground.GetComponent<Renderer>().sharedMaterial=floor;ground.GetComponent<Renderer>().receiveShadows=true;
            UnityEngine.Object.Destroy(ground.GetComponent<Collider>());
            var cameraObject=new GameObject("Creature106Camera");cameraObject.transform.SetParent(root.transform,false);
            var camera=cameraObject.AddComponent<Camera>();camera.enabled=false;camera.cullingMask=1<<29;camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.035f,.05f,.075f);camera.nearClipPlane=.05f;camera.farClipPlane=60;
            GameRenderPipeline.ConfigureWorldCamera(camera,true);GameLightingRig.Attach(camera,root.transform,WorldLightPreset.Preview);
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<6;i++)
            {
                units[i]=V106DomainChecks.Sample((MeshyCreatureKind)i);actors[i]=ProceduralAvatarFactory.Build(units[i],root.transform,29);
                actors[i].GetComponent<ProceduralAvatarMotion>().enabled=false;
                foreach(var lod in actors[i].GetComponentsInChildren<LODGroup>(true))lod.ForceLOD(0);
                var views=actors[i].GetComponentsInChildren<MeshyCreatureView>(true);Check(views.Any(v=>v.Kind==(MeshyCreatureKind)i),"Factory mapping differs "+i);
                Check(actors[i].GetComponentsInChildren<Collider>(true).Length==0,"Collider added");actors[i].SetActive(false);
            }
            watch.Stop();metrics.AppendLine("Build six visual actors ms="+watch.Elapsed.TotalMilliseconds);
            yield return null;
            for(int i=0;i<6;i++)
            {
                actors[i].SetActive(true);actors[i].transform.localPosition=Vector3.zero;
                camera.transform.position=new Vector3(0,2.2f,-5.5f);camera.transform.LookAt(new Vector3(0,1.05f,0));camera.orthographic=false;camera.fieldOfView=42;
                if(i==4){camera.transform.position=new Vector3(0,2.7f,-7);camera.transform.LookAt(new Vector3(0,1.4f,0));}
                Capture(camera,((MeshyCreatureKind)i)+"-Reference",1920,1080);
                var next=Frame();while(next.MoveNext())yield return null;
                string unitBefore=JsonUtility.ToJson(units[i]);int nodes=actors[i].GetComponentsInChildren<Transform>(true).Length;
                var motion=actors[i].GetComponent<ProceduralAvatarMotion>();motion.CaptureRestTransform();
                for(int frame=0;frame<24;frame++)
                {
                    root.transform.position=Vector3.right*frame*.01f;motion.Apply(units[i],frame*.05f);
                    if(frame%6==0){Capture(camera,((MeshyCreatureKind)i)+"-Walk"+frame,1280,720);next=Frame();while(next.MoveNext())yield return null;}
                }
                Check(JsonUtility.ToJson(units[i])==unitBefore,"Pose mutates unit");
                Check(nodes==actors[i].GetComponentsInChildren<Transform>(true).Length,"Motion grows objects");
                units[i].attackEffect=1;motion.Apply(units[i],2);Capture(camera,((MeshyCreatureKind)i)+"-AttackFixture",1280,720);units[i].attackEffect=0;
                actors[i].SetActive(false);root.transform.position=Vector3.zero;
                // Cold capture fixture only. Do not retain dozens of large PNG
                // readbacks/GPU releases within one frame or treat this as FPS.
                GC.Collect();next=Frame();while(next.MoveNext())yield return null;
            }
            for(int i=0;i<6;i++){actors[i].SetActive(true);actors[i].transform.localPosition=new Vector3((i%3-1)*3.6f,0,i/3*3.5f);}
            camera.transform.position=new Vector3(0,6,-12);camera.transform.LookAt(new Vector3(0,1,1.7f));camera.fieldOfView=50;
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
            {Capture(camera,"Gallery",size.x,size.y);GC.Collect();var next=Frame();while(next.MoveNext())yield return null;}
            Check(untouched==JsonUtility.ToJson(GameSaveService.Current),"Fixture presentation changes save");
            metrics.AppendLine("Shaders/skin rendered on "+SystemInfo.graphicsDeviceName+"; cameras="+UnityEngine.Object.FindObjectsOfType<Camera>().Length);
            File.WriteAllText(Folder+"/metrics.txt",metrics.ToString());
        }
        finally{UnityEngine.Object.DestroyImmediate(root);if(floor!=null)UnityEngine.Object.DestroyImmediate(floor);V105DomainChecks.Quality(tier);}
        yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameraCount,"Camera leak");
        Check(GameRenderPipeline.RegisteredCameraCount==registered,"Registration leak");
    }
}
