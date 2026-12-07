using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class V105DomainChecks
{
    static int checks;
    static void Check(bool ok,string reason) { checks++; if(!ok) throw new InvalidOperationException(reason); }
    public static void Quality(GameQualityTier tier) => typeof(GameQualityProfile).GetMethod("Apply",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{tier});
    public static void RunBatch()
    {
        string folder="Docs/0.105.0/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"); Directory.CreateDirectory(folder);
        var previous=GameQualityProfile.Current;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");
            // Editor Shader.Find alone does not prove the player keeps a runtime-only shader.
            foreach(string anchor in new[]{"GameContactShadow","GameSelectionRing"})
            {
                var mat=Resources.Load<Material>("Rendering/"+anchor);
                Check(mat!=null && mat.shader!=null,"Player shader anchor missing: "+anchor);
            }
            foreach(string name in new[]{"HighVolume","MediumVolume"})
            {
                string path="Assets/Resources/Rendering/"+name+".asset";
                var p=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
                Check(p!=null && p.components.Count==(name=="HighVolume"?4:3),"Persisted profile components "+name);
                foreach(var c in p.components)
                { Check(c!=null && AssetDatabase.GetAssetPath(c)==path,"Transient/missing override "+name);
                  Check(c.active && c.parameters.Any(v=>v.overrideState),"Inactive override "+name); }
                Check(p.TryGet<Tonemapping>(out var tone) && tone.mode.value==TonemappingMode.Neutral,"Tone mapper missing");
            }
            foreach(string name in new[]{"Low","Medium","High"})
            {
                var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/Rendering/GameRenderer-"+name+".asset");
                var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Rendering/GameURP-"+name+".asset");
                Check(renderer.postProcessData!=null,"Player postprocess resource not serialized");
                Check(pipeline.renderScale==1 && pipeline.useSRPBatcher,"Double resolution scaling / batcher lost");
                Check(pipeline.supportsHDR==(name!="Low"),"HDR policy mismatch");
                Check(pipeline.msaaSampleCount==(name=="High"?4:name=="Medium"?2:1),"MSAA policy mismatch");
                Check(renderer.rendererFeatures.Count==(name=="High"?1:0),"Unexpected renderer feature count");
            }
            Check(GameQualityProfile.DetectCapabilities(16000,128,false,"Intel UHD")==GameQualityTier.Medium,"Shared VRAM misclassified");
            Check(GameQualityProfile.DetectCapabilities(6000,128,false,"Intel UHD")==GameQualityTier.Low,"Low RAM reserve lost");
            Check(GameQualityProfile.DetectCapabilities(16000,8192,false,"NVIDIA")==GameQualityTier.High,"Discrete tier misclassified");
            Check(GameQualityProfile.DetectCapabilities(16000,8192,false,"Intel Arc A770")==GameQualityTier.High,"Dedicated Intel misclassified");
            Check(GameQualityProfile.DetectCapabilities(16000,8192,false,"AMD Radeon RX Vega 64")==GameQualityTier.High,"Dedicated Vega misclassified");
            Check(GameQualityProfile.DetectCapabilities(16000,8192,false,"AMD Radeon(TM) Graphics")==GameQualityTier.Medium,"Integrated AMD misclassified");
            Check(GameQualityProfile.DetectCapabilities(16000,8192,false,"Microsoft Basic Render Driver")==GameQualityTier.Low,"Software renderer over-budget");
            Check(GameQualityProfile.DetectCapabilities(2000,512,true,"Mobile")==GameQualityTier.Low,"Mobile budget lost");
            int registered=GameRenderPipeline.RegisteredCameraCount;
            foreach(GameQualityTier tier in Enum.GetValues(typeof(GameQualityTier)))
            {
                Quality(tier);
                foreach(var resolution in new[]{new Vector2(1280,720),new Vector2(1920,1080),new Vector2(3840,2160),new Vector2(3440,1440),new Vector2(2556,1179)})
                {
                    var size=NexusViewportBudget.Size(resolution,tier,false);
                    Check(size.x<=2560 && size.y<=2560 && (long)size.x*size.y<=3689000,"RT exceeds pixel budget");
                    Check(Mathf.Abs((float)size.x/size.y-resolution.x/resolution.y)<.01f,"Viewport aspect distorted");
                }
                for(int i=0;i<15;i++)
                {
                    var camera=new GameObject("CameraFixture").AddComponent<Camera>();
                    try
                    {
                        GameRenderPipeline.ConfigureWorldCamera(camera,i%2==0);
                        var data=camera.GetComponent<UniversalAdditionalCameraData>();
                        Check(data.renderPostProcessing==(tier!=GameQualityTier.Low && i%2==0),"Preview alpha/postprocess policy");
                        GameRenderPipeline.RefreshWorldCameras();
                        Check(data.renderPostProcessing==(tier!=GameQualityTier.Low && i%2==0),"Quality change re-enables forbidden postprocess");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(camera.gameObject); }
                }
                Check(GameRenderPipeline.RegisteredCameraCount==registered,"Camera registration leak");
            }
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                string before=JsonUtility.ToJson(GameSaveService.Current);
                foreach(MissionTimeOfDay time in Enum.GetValues(typeof(MissionTimeOfDay)))
                    foreach(BattlefieldType biome in Enum.GetValues(typeof(BattlefieldType)))
                    {
                        var run=new MissionRun { timeOfDay=time,battlefield=biome,weather=MissionWeather.Rain };
                        string unchanged=JsonUtility.ToJson(run); var p=WorldLightPreset.Mission(run);
                        Check(p.intensity>0 && p.intensity<=1.5f && p.fogEnd>p.fogStart,"Invalid lighting projection");
                        Check(unchanged==JsonUtility.ToJson(run),"Lighting mutates mission");
                    }
                Check(before==JsonUtility.ToJson(GameSaveService.Current),"Lighting mutates campaign/RNG");
                Check(GameSaveData.LatestVersion==46,"Unnecessary save format change");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nPersistent overrides/resources, quality budgets, camera cleanup, read-only presets. No GPU/device claim.");
            Debug.Log("[V105 Domain] PASS "+checks); Quality(previous); EditorApplication.Exit(0);
        }
        catch(Exception e) { File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e); Debug.LogException(e); Quality(previous); EditorApplication.Exit(1); }
    }
}
