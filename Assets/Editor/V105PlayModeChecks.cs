using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>GPU fixtures isolated from the personal campaign. Not device certification.</summary>
[InitializeOnLoad]
public static partial class V105PlayModeChecks
{
    const string Active="V105.Active", Report="V105.Report";
    static IEnumerator work; static IDisposable store; static bool ended;
    static string error; static int checks,exit; static double deadline;
    static string Folder => SessionState.GetString(Report,"Docs/0.105.0/Captures");
    static V105PlayModeChecks() { if(SessionState.GetBool(Active,false)) Subscribe(); }
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Active,true);
        SessionState.SetString(Report,"Docs/0.105.0/Captures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        ended=false; checks=exit=0; error=null; work=null; deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick; EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe; Application.logMessageReceived+=Observe;
    }
    static void Observe(string m,string trace,LogType type)
    { if(!ended && (type==LogType.Error || type==LogType.Exception)) error=m; }
    static void Tick()
    {
        if(ended && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Active); EditorApplication.update-=Tick; Application.logMessageReceived-=Observe; EditorApplication.Exit(exit); return; }
        if(ended) return;
        if(error!=null || EditorApplication.timeSinceStartup>deadline) { Finish(false,error??"Fixture timeout"); return; }
        if(!EditorApplication.isPlaying) return;
        try
        {
            if(work==null) { store=GameSaveService.OpenIsolatedValidationStore(); work=Run(); }
            if(!work.MoveNext()) Finish(true,"GPU shader/lighting, alpha, render-scope restoration, quality and resource lifecycle fixtures.");
        }
        catch(Exception e) { Finish(false,e.ToString()); }
    }
    static void Check(bool ok,string reason) { checks++; if(!ok) throw new InvalidOperationException(reason); }
    static IEnumerator Frame()
    { int start=Time.frameCount; while(start==Time.frameCount) yield return null; }
    static void Finish(bool success,string reason)
    {
        if(ended) return; ended=true; exit=success?0:1; (work as IDisposable)?.Dispose(); store?.Dispose();
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder+"/result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
    static Texture2D Read(RenderTexture rt)
    {
        var previous=RenderTexture.active; RenderTexture.active=rt;
        var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);
        WorldTextureReadback.Into(rt,image); RenderTexture.active=previous;
        return image;
    }
    static double Capture(Camera camera,string label,StringBuilder metrics)
    {
        camera.Render(); var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<5;i++) camera.Render(); timer.Stop();
        var image=Read(camera.targetTexture);
        try
        {
            var pixels=image.GetPixels32(); int magenta=pixels.Count(p=>p.r>240 && p.b>240 && p.g<20);
            Check(magenta<8,"Missing/pink shader: "+label);
            Check(pixels.Max(p=>p.r)-pixels.Min(p=>p.r)>45,"Empty or flat capture: "+label);
            File.WriteAllBytes(Folder+"/"+label+".png",image.EncodeToPNG());
            metrics.AppendLine(label+" Camera.Render mean5 ms="+(timer.Elapsed.TotalMilliseconds/5).ToString("F3"));
            return pixels.Average(p=>(p.r+p.g+p.b)/3.0);
        }
        finally { UnityEngine.Object.DestroyImmediate(image); }
    }
    static IEnumerator Run()
    {
        Directory.CreateDirectory(Folder);
        string unchanged=JsonUtility.ToJson(GameSaveService.Current); var oldTier=GameQualityProfile.Current;
        int registered=GameRenderPipeline.RegisteredCameraCount;
        int reflections=Resources.FindObjectsOfTypeAll<Cubemap>().Count(c=>c.name=="WorldLightingEnvironment");
        var metrics=new StringBuilder("Controlled 1024x576 empty-scene Unity Editor, fixed idle avatars and props. CPU Camera.Render submission+render call mean5; not player FPS, GPU timings or input latency.\n");
        metrics.AppendLine(SystemInfo.graphicsDeviceName+" / "+SystemInfo.processorType);
        var root=new GameObject("V105 Isolated lighting fixture");
        var materials=new System.Collections.Generic.List<Material>();
        var baselineSun=new GameObject("BaselineSun").AddComponent<Light>();
        baselineSun.transform.SetParent(root.transform); baselineSun.type=LightType.Directional;
        baselineSun.transform.rotation=Quaternion.Euler(50,-30,0); RenderSettings.sun=baselineSun;
        var camera=new GameObject("FixtureCamera").AddComponent<Camera>(); camera.transform.SetParent(root.transform);
        camera.enabled=false; camera.fieldOfView=35; camera.backgroundColor=new Color(.025f,.055f,.09f);
        camera.clearFlags=CameraClearFlags.SolidColor; camera.transform.position=new Vector3(9,8,-13);
        camera.transform.LookAt(new Vector3(0,1,0)); camera.nearClipPlane=.05f; camera.farClipPlane=80;
        var renderers=new System.Collections.Generic.List<Renderer>();
        try
        {
            V105DomainChecks.Quality(GameQualityTier.Medium);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube); ground.name="Ground";
            ground.transform.SetParent(root.transform); ground.transform.localScale=new Vector3(20,.12f,18);
            var groundMat=new Material(GameRenderPipeline.Ground); materials.Add(groundMat); ground.GetComponent<Renderer>().sharedMaterial=groundMat;
            ground.GetComponent<Renderer>().receiveShadows=true;
            for(int i=0;i<3;i++)
            {
                var unit=V104DomainChecks.Sample(i==0?HeroWeapon.Falchion:i==1?HeroWeapon.Spear:HeroWeapon.Staff);
                var avatar=ProceduralAvatarFactory.Build(unit,root.transform,0);
                avatar.transform.position=Vector3.right*(i-1)*2;
                var view=avatar.GetComponent<ModularCharacterView>(); view.enabled=false; view.Sample("Idle",.2f);
                avatar.GetComponent<ProceduralAvatarMotion>().enabled=false;
                foreach(var lod in avatar.GetComponentsInChildren<LODGroup>()) lod.ForceLOD(0);
            }
            for(int i=0;i<3;i++)
            {
                var prop=GameObject.CreatePrimitive(i==0?PrimitiveType.Cylinder:PrimitiveType.Cube);
                prop.transform.SetParent(root.transform); prop.transform.position=new Vector3(i*3-3,1,3);
                prop.transform.localScale=new Vector3(1.5f,2,1.5f);
                var mat=new Material(GameRenderPipeline.Toon); mat.SetColor("_Color",i==0?new Color(.16f,.4f,.27f):new Color(.44f,.36f,.23f));
                materials.Add(mat); prop.GetComponent<Renderer>().sharedMaterial=mat; renderers.Add(prop.GetComponent<Renderer>());
            }
            var frame=Frame(); while(frame.MoveNext()) yield return null;
            WorldRenderTarget.BaselineComparison=true; GameRenderPipeline.SetCharacterComparison(true);
            groundMat.shader=GameRenderPipeline.Ground; foreach(var r in renderers) r.sharedMaterial.shader=GameRenderPipeline.Toon;
            camera.targetTexture=WorldRenderTarget.Create(1024,576,"V105 Fixture RT");
            GameRenderPipeline.ConfigureWorldCamera(camera,true); Capture(camera,"Before-Medium",metrics);
            camera.targetTexture.Release(); UnityEngine.Object.DestroyImmediate(camera.targetTexture);
            WorldRenderTarget.BaselineComparison=false; GameRenderPipeline.SetCharacterComparison(false);
            groundMat.shader=GameRenderPipeline.Ground; foreach(var r in renderers) r.sharedMaterial.shader=GameRenderPipeline.Toon;
            var rig=GameLightingRig.Attach(camera,root.transform,WorldLightPreset.Base);
            foreach(GameQualityTier tier in Enum.GetValues(typeof(GameQualityTier)))
            {
                V105DomainChecks.Quality(tier); GameRenderPipeline.ConfigureWorldCamera(camera,true);
                camera.targetTexture=WorldRenderTarget.Create(1024,576,"V105 Fixture RT");
                var sun=RenderSettings.sun; var ambient=RenderSettings.ambientLight;
                Capture(camera,"After-"+tier,metrics);
                Check(RenderSettings.sun==sun && RenderSettings.ambientLight==ambient && baselineSun.enabled,"Camera leaks render settings");
                Check(!camera.transform.Find("WorldKeyLight").GetComponent<Light>().enabled,"Key light leaks across worlds");
                camera.targetTexture.Release(); UnityEngine.Object.DestroyImmediate(camera.targetTexture); camera.targetTexture=null;
            }
            UnityEngine.Object.Destroy(rig); frame=Frame(); while(frame.MoveNext()) yield return null;
            Check(camera.GetComponentsInChildren<Light>().Length==0,"Replacing rig leaks key light");
            // Additional light is a disposable visual fixture, not a campaign torch or rule.
            V105DomainChecks.Quality(GameQualityTier.Medium);
            GameLightingRig.Attach(camera,root.transform,WorldLightPreset.Base); GameRenderPipeline.ConfigureWorldCamera(camera,true);
            camera.targetTexture=WorldRenderTarget.Create(1024,576,"V105 Fixture RT");
            double withoutPoint=Capture(camera,"Point-Light-Off",metrics);
            var point=new GameObject("FixturePointLight").AddComponent<Light>(); point.transform.SetParent(root.transform);
            point.type=LightType.Point; point.range=12; point.intensity=4; point.color=new Color(.2f,.45f,1); point.transform.position=new Vector3(0,3,-2);
            frame=Frame(); while(frame.MoveNext()) yield return null;
            double withPoint=Capture(camera,"Point-Light-On",metrics);
            Check(withPoint>withoutPoint+.02,"Opaque shaders ignore additional point light");
            camera.targetTexture.Release(); UnityEngine.Object.DestroyImmediate(camera.targetTexture); camera.targetTexture=null;
            UnityEngine.Object.Destroy(point.gameObject); UnityEngine.Object.Destroy(camera.GetComponent<GameLightingRig>());
            frame=Frame(); while(frame.MoveNext()) yield return null;
            GameLightingRig.Attach(camera,root.transform,WorldLightPreset.Mission(new MissionRun { timeOfDay=MissionTimeOfDay.Night }));
            V105DomainChecks.Quality(GameQualityTier.Medium); GameRenderPipeline.ConfigureWorldCamera(camera,true);
            camera.targetTexture=WorldRenderTarget.Create(1024,576,"V105 Fixture RT"); Capture(camera,"After-Night",metrics);
            var previewWork=CheckPreviews(root,metrics); while(previewWork.MoveNext()) yield return null;
            foreach(var shader in new[]{GameRenderPipeline.Toon,GameRenderPipeline.Ground,Shader.Find("InfiniteGacha/ManhwaCharacterURP")})
            {
                Check(shader!=null && !ShaderUtil.ShaderHasError(shader),"GPU shader compilation error");
                var api=typeof(ShaderUtil).GetMethod("GetSRPBatcherCompatibilityCode",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic,
                    null,new[]{typeof(Shader),typeof(int)},null);
                if(api!=null)
                {
                    int result=(int)api.Invoke(null,new object[]{shader,0});
                    metrics.AppendLine(shader.name+" SRP batcher compatibility code="+result);
                    Check(result==0,"Shader material buffer incompatible with SRP batcher: "+shader.name);
                }
                else metrics.AppendLine(shader.name+" SRP compatibility API unavailable; not measured");
            }
            Check(unchanged==JsonUtility.ToJson(GameSaveService.Current),"Rendering changes campaign/RNG");
        }
        finally
        {
            if(camera!=null && camera.targetTexture!=null) { camera.targetTexture.Release(); UnityEngine.Object.DestroyImmediate(camera.targetTexture); }
            WorldRenderTarget.BaselineComparison=false; GameRenderPipeline.SetCharacterComparison(false);
            UnityEngine.Object.DestroyImmediate(root); foreach(var mat in materials) UnityEngine.Object.DestroyImmediate(mat);
            V105DomainChecks.Quality(oldTier); File.WriteAllText(Folder+"/metrics.txt",metrics.ToString());
        }
        var cleanup=Frame(); while(cleanup.MoveNext()) yield return null;
        Check(GameRenderPipeline.RegisteredCameraCount==registered,"Camera registry grows after cleanup");
        Check(!Resources.FindObjectsOfTypeAll<RenderTexture>().Any(r=>r.name=="V105 Fixture RT"),"RT leak");
        Check(!UnityEngine.Object.FindObjectsOfType<GameLightingRig>().Any(),"Lighting rig leak");
        Check(reflections==Resources.FindObjectsOfTypeAll<Cubemap>().Count(c=>c.name=="WorldLightingEnvironment"),"Reflection cube leak");
    }
}
