using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Editor API only; no YAML patching, package installation or protected assets.</summary>
public static partial class V105RenderSetup
{
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated setup required");
            Install(); Debug.Log("[V105 Setup] PASS persisted URP resources/profiles"); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void Install()
    {
        for(int i=0;i<3;i++)
        {
            string name = new[]{"Low","Medium","High"}[i];
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Rendering/GameURP-"+name+".asset");
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/Rendering/GameRenderer-"+name+".asset");
            if(pipeline==null || renderer==null) throw new InvalidOperationException("Missing URP tier "+name);
            ResourceReloader.TryReloadAllNullIn(renderer,"Packages/com.unity.render-pipelines.universal");
            renderer.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
            if(renderer.postProcessData==null) throw new InvalidOperationException("Post-process resources missing");
            renderer.copyDepthMode = CopyDepthMode.AfterOpaques;
            pipeline.supportsHDR = i>0; pipeline.msaaSampleCount = i==2?4:i==1?2:1;
            // Resolution is already bounded by the world RT policy: no second scale-down.
            pipeline.renderScale = 1; pipeline.shadowDistance = i==2?42:i==1?25:0;
            pipeline.maxAdditionalLightsCount = i==2?2:i==1?1:0;
            var serialized = new SerializedObject(pipeline);
            Set(serialized,"m_MainLightShadowmapResolution",i==2?2048:1024);
            Set(serialized,"m_ShadowCascadeCount",i==2?2:1);
            Set(serialized,"m_SoftShadowsSupported",i==2);
            Set(serialized,"m_ShadowDepthBias",.7f); Set(serialized,"m_ShadowNormalBias",.55f);
            Set(serialized,"m_ColorGradingMode",i>0?1:0); Set(serialized,"m_AdditionalLightsRenderingMode",2);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            if(i==2) EnsureOcclusion(renderer);
            EditorUtility.SetDirty(pipeline); EditorUtility.SetDirty(renderer);
        }
        EnsureProfile("HighVolume",true); EnsureProfile("MediumVolume",false);
        EnsureRuntimeShaders();
        PlayerSettings.bundleVersion=GachaUI.UiVersion;
        AssetDatabase.SaveAssets();
        foreach(string name in new[]{"HighVolume","MediumVolume"})
        {
            string path="Assets/Resources/Rendering/"+name+".asset";
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate|ImportAssetOptions.ForceSynchronousImport);
            var saved=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(saved==null || saved.components.Any(c=>c==null || AssetDatabase.GetAssetPath(c)!=path))
                throw new InvalidOperationException("Volume did not persist: "+name+" / "+(saved==null?"null":string.Join(",",saved.components.Select(c=>c==null?"null":c.name+":"+AssetDatabase.GetAssetPath(c)))));
        }
    }
    public static void EnsureRuntimeShaders()
    {
        EnsureShaderAnchor("GameContactShadow","Assets/Shaders/GameContactShadow.shader");
        EnsureShaderAnchor("GameSelectionRing","Assets/Shaders/GameSelectionRing.shader");
        AssetDatabase.SaveAssets();
    }
    static void EnsureShaderAnchor(string name,string shaderPath)
    {
        string path="Assets/Resources/Rendering/"+name+".mat";
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(shaderPath);
        if(shader==null)throw new InvalidOperationException("Missing runtime shader "+shaderPath);
        var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(existing!=null)
        {if(existing.shader!=shader)throw new InvalidOperationException("Unexpected existing shader anchor "+path);return;}
        AssetDatabase.CreateAsset(new Material(shader){name=name},path);
    }
    static T Effect<T>(VolumeProfile profile) where T:VolumeComponent
    {
        if(!profile.TryGet<T>(out var component)) component=profile.Add<T>(true);
        if(!AssetDatabase.Contains(component)) AssetDatabase.AddObjectToAsset(component,profile);
        component.SetAllOverridesTo(true); component.active=true; EditorUtility.SetDirty(component); return component;
    }
    static void EnsureProfile(string name,bool high)
    {
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Resources/Rendering/"+name+".asset");
        if(profile==null) throw new InvalidOperationException("Missing profile "+name);
        profile.components.RemoveAll(c=>c==null);
        var tone=Effect<Tonemapping>(profile); tone.mode.value=TonemappingMode.Neutral;
        var color=Effect<ColorAdjustments>(profile); color.contrast.value=high?5:3; color.saturation.value=2;
        var vignette=Effect<Vignette>(profile); vignette.intensity.value=.055f; vignette.smoothness.value=.3f;
        if(high)
        { var bloom=Effect<Bloom>(profile); bloom.intensity.value=.085f; bloom.threshold.value=1.05f; bloom.scatter.value=.48f;
          bloom.highQualityFiltering.value=false; bloom.maxIterations.value=4; }
        EditorUtility.SetDirty(profile);
    }
    static void Set(SerializedObject obj,string name,int value)
    { var p=obj.FindProperty(name); if(p==null) throw new InvalidOperationException("Missing property "+name); p.intValue=value; }
    static void Set(SerializedObject obj,string name,bool value)
    { var p=obj.FindProperty(name); if(p==null) throw new InvalidOperationException("Missing property "+name); p.boolValue=value; }
    static void Set(SerializedObject obj,string name,float value)
    { var p=obj.FindProperty(name); if(p==null) throw new InvalidOperationException("Missing property "+name); p.floatValue=value; }
}
