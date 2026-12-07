using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static partial class V105RenderSetup
{
    static void EnsureOcclusion(UniversalRendererData renderer)
    {
        const string typeName="UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion";
        var feature=renderer.rendererFeatures.FirstOrDefault(f=>f!=null && f.GetType().FullName==typeName);
        if(feature==null)
        {
            var type=typeof(UniversalRendererData).Assembly.GetType(typeName,true);
            feature=(ScriptableRendererFeature)ScriptableObject.CreateInstance(type); feature.name="V105 Contact Occlusion";
            AssetDatabase.AddObjectToAsset(feature,renderer); renderer.rendererFeatures.Add(feature);
        }
        var config=new SerializedObject(feature);
        Set(config,"m_Settings.Source",0); Set(config,"m_Settings.AOMethod",1);
        Set(config,"m_Settings.Downsample",true); Set(config,"m_Settings.AfterOpaque",true);
        Set(config,"m_Settings.NormalSamples",1); Set(config,"m_Settings.Samples",2); Set(config,"m_Settings.BlurQuality",1);
        Set(config,"m_Settings.Intensity",.3f); Set(config,"m_Settings.Radius",.22f); Set(config,"m_Settings.Falloff",36f);
        config.ApplyModifiedPropertiesWithoutUndo();
        ResourceReloader.TryReloadAllNullIn(feature,"Packages/com.unity.render-pipelines.universal");
        feature.SetActive(true); feature.Create(); EditorUtility.SetDirty(feature);
    }
}
