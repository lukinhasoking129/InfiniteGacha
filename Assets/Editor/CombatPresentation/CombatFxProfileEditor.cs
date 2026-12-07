using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class CombatFxProfileEditor : IPreprocessBuildWithReport
{
    public int callbackOrder => 35;
    public void OnPreprocessBuild(BuildReport report) { Validate(); }
    [MenuItem("Infinite Gacha/Combat presentation/Prepare original profile")]
    public static void Prepare()
    {
        Directory.CreateDirectory("Assets/Resources/CombatPresentation");
        const string profilePath="Assets/Resources/CombatPresentation/Profile.asset",materialPath="Assets/Resources/CombatPresentation/Particles.mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if(material==null){material=new Material(Shader.Find("InfiniteGacha/CombatParticles"));AssetDatabase.CreateAsset(material,materialPath);}
        var profile=AssetDatabase.LoadAssetAtPath<CombatFxProfile>(profilePath);
        if(profile==null){profile=ScriptableObject.CreateInstance<CombatFxProfile>();AssetDatabase.CreateAsset(profile,profilePath);}
        profile.particleMaterial=material;
        profile.numberFont=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if(profile.numberFont==null)profile.numberFont=TMP_Settings.defaultFontAsset;
        EditorUtility.SetDirty(profile);AssetDatabase.SaveAssets();Validate();
    }
    public static void PrepareBatch()
    {try{Prepare();Debug.Log("[P13 profile] PASS");EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void Validate()
    {
        var p=Resources.Load<CombatFxProfile>("CombatPresentation/Profile");
        if(p==null || !Finite(p) || p.schema!=1 || p.particleMaterial==null || p.particleMaterial.shader==null || p.numberFont==null ||
            p.pcParticles<1 || p.pcParticles>4096 || p.mobileParticles<1 || p.mobileParticles>p.pcParticles ||
            p.pcSpawnPerFrame<1 || p.pcSpawnPerFrame>p.pcParticles || p.mobileSpawnPerFrame<1 || p.mobileSpawnPerFrame>p.mobileParticles ||
            p.pcNumbers<1 || p.pcNumbers>128 || p.mobileNumbers<1 || p.mobileNumbers>p.pcNumbers ||
            p.queueCapacity<16 || p.queueCapacity>1024 || p.numberSeconds<=0 || p.numberSeconds>3 || p.dramaCooldown<2 || p.hitStopCooldown<.075f ||
            p.pcImpactBursts<1 || p.pcImpactBursts>24 || p.mobileImpactBursts<1 || p.mobileImpactBursts>p.pcImpactBursts || p.impactStopCooldown<.5f ||
            p.normalShake<0 || p.normalShake>.2f || p.criticalShake<0 || p.criticalShake>.3f ||
            p.bladeStop<0 || p.bladeStop>.075f || p.heavyStop<0 || p.heavyStop>.075f || p.rangedStop<0 || p.rangedStop>.075f ||
            p.nearDistance<=0 || p.farDistance<=p.nearDistance)
            throw new BuildFailedException("Invalid P13 presentation profile: missing resources or invalid budgets/timing");
    }
    static bool Finite(CombatFxProfile p)
    {
        foreach(float value in new[]{p.impactStopCooldown,p.numberSeconds,p.dramaCooldown,p.hitStopCooldown,p.bladeStop,p.heavyStop,p.rangedStop,p.normalShake,p.criticalShake,p.nearDistance,p.farDistance})
            if(float.IsNaN(value) || float.IsInfinity(value))return false;
        return true;
    }
}
