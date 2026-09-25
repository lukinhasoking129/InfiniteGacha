using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Reversible URP 14 install. Keeps the original Built-in shader assets untouched.</summary>
public static class V049UrpSetup
{
    const string Settings = "Assets/Settings/Rendering/";
    const string ResourcesPath = "Assets/Resources/Rendering/";

    [MenuItem("Infinite Gacha/Rendering/Install URP 14 profiles")]
    public static void Install()
    {
        Directory.CreateDirectory(Settings);
        Directory.CreateDirectory(ResourcesPath);
        UniversalRenderPipelineAsset[] profiles = new UniversalRenderPipelineAsset[3];
        string[] names = { "Low", "Medium", "High" };
        for (int i = 0; i < 3; i++)
        {
            string rendererPath = Settings + "GameRenderer-" + names[i] + ".asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }
            string pipelinePath = Settings + "GameURP-" + names[i] + ".asset";
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (pipeline == null)
            {
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }
            pipeline.useSRPBatcher = true;
            pipeline.renderScale = i == 0 ? .70f : i == 1 ? .85f : 1f;
            pipeline.msaaSampleCount = i == 0 ? 1 : i == 1 ? 2 : 4;
            pipeline.supportsHDR = i == 2;
            pipeline.shadowDistance = i == 0 ? 0f : i == 1 ? 18f : 45f;
            pipeline.maxAdditionalLightsCount = i == 0 ? 0 : i == 1 ? 1 : 4;
            profiles[i] = pipeline;
            EditorUtility.SetDirty(pipeline);
        }
        EnsureMaterial("AnimeToonURP", "InfiniteGacha/AnimeToonURP");
        EnsureMaterial("AnimeToonURPLite", "InfiniteGacha/AnimeToonURPLite");
        EnsureMaterial("BattlefieldGroundURP", "InfiniteGacha/BattlefieldGroundURP");
        EnsureMaterial("ManhwaCharacterURP", "InfiniteGacha/ManhwaCharacterURP");
        EnsureMaterial("PreviewURP", "InfiniteGacha/PreviewURP");
        EnsurePostProfile();
        EnsureMediumProfile();
        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.renderPipeline = profiles[i <= 1 ? 0 : i == 2 ? 1 : 2];
            QualitySettings.lodBias = i <= 1 ? .55f : i == 2 ? .8f : 1.15f;
            QualitySettings.shadowDistance = i <= 1 ? 0f : i == 2 ? 18f : 45f;
        }
        GraphicsSettings.renderPipelineAsset = profiles[2];
        QualitySettings.SetQualityLevel(3, false);
        AssetDatabase.SaveAssets();
        Debug.Log("P21_URP_PROFILES_INSTALLED " + names.Length);
    }

    [MenuItem("Infinite Gacha/Rendering/Restore Built-in pipeline")]
    public static void RestoreBuiltIn()
    {
        GraphicsSettings.renderPipelineAsset = null;
        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.renderPipeline = null;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("P21_BUILTIN_RESTORED");
    }

    public static void InstallBatch()
    {
        try { Install(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    public static void RestoreBuiltInBatch()
    {
        try { RestoreBuiltIn(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static void EnsureMaterial(string filename, string shaderName)
    {
        Shader shader = Shader.Find(shaderName);
        if (shader == null) throw new InvalidOperationException("URP shader missing: " + shaderName);
        string path = ResourcesPath + filename + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null) AssetDatabase.CreateAsset(new Material(shader), path);
        else { material.shader = shader; EditorUtility.SetDirty(material); }
    }

    static void EnsurePostProfile()
    {
        string path = ResourcesPath + "HighVolume.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        var bloom = profile.Has<Bloom>() ? profile.components.Find(x => x is Bloom) as Bloom : profile.Add<Bloom>(true);
        bloom.intensity.value = .16f;
        bloom.threshold.value = 1.25f;
        var grading = profile.Has<ColorAdjustments>() ? profile.components.Find(x => x is ColorAdjustments) as ColorAdjustments :
            profile.Add<ColorAdjustments>(true);
        grading.contrast.value = 6f;
        grading.saturation.value = 4f;
        var vignette = profile.Has<Vignette>() ? profile.components.Find(x => x is Vignette) as Vignette : profile.Add<Vignette>(true);
        vignette.intensity.value = .12f;
        EditorUtility.SetDirty(profile);
    }

    static void EnsureMediumProfile()
    {
        string path = ResourcesPath + "MediumVolume.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
        }
        var grading = profile.Has<ColorAdjustments>() ? profile.components.Find(x => x is ColorAdjustments) as ColorAdjustments :
            profile.Add<ColorAdjustments>(true);
        grading.contrast.value = 11f;
        grading.saturation.value = 16f;
        var vignette = profile.Has<Vignette>() ? profile.components.Find(x => x is Vignette) as Vignette : profile.Add<Vignette>(true);
        vignette.intensity.value = .16f;
        EditorUtility.SetDirty(profile);
    }
}
