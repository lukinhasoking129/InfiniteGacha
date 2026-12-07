using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Per-camera lighting scope. Never alters scene assets, gameplay or RNG.</summary>
[DisallowMultipleComponent]
public sealed partial class GameLightingRig : MonoBehaviour
{
    Camera owner; Light key; Volume volume; ReflectionProbe probe; Cubemap reflection;
    WorldLightPreset preset;
    bool scoped, priorSunEnabled;
    Light priorSun;
    AmbientMode priorAmbientMode; Color priorAmbient;
    SphericalHarmonicsL2 priorProbe;
    UniversalRenderPipelineAsset scopedPipeline;
    float priorShadowDistance;
    Vector4 priorSky, priorGround, priorFog, priorParameters;
    static readonly int Sky = Shader.PropertyToID("_GameAmbientSky"), Ground = Shader.PropertyToID("_GameAmbientGround"),
        Fog = Shader.PropertyToID("_GameFogColor"), Parameters = Shader.PropertyToID("_GameLightingParameters");
    public static GameLightingRig Attach(Camera camera, Transform world, WorldLightPreset light)
    {
        if (camera == null || WorldRenderTarget.BaselineComparison || !GameRenderPipeline.IsUrp) return null;
        var rig = camera.GetComponent<GameLightingRig>();
        if (rig == null) rig = camera.gameObject.AddComponent<GameLightingRig>();
        if (rig.owner != null) return rig;
        rig.owner = camera; rig.preset = light;
        rig.key = new GameObject("WorldKeyLight").AddComponent<Light>(); rig.key.transform.SetParent(camera.transform,false);
        rig.key.type = LightType.Directional; rig.key.cullingMask = camera.cullingMask; rig.key.enabled = false;
        rig.RefreshQuality(); rig.BuildReflection(world);
        return rig;
    }
    void OnEnable()
    { RenderPipelineManager.beginCameraRendering += Begin; RenderPipelineManager.endCameraRendering += End; }
    void OnDisable()
    { RenderPipelineManager.beginCameraRendering -= Begin; RenderPipelineManager.endCameraRendering -= End; Restore(); }
    public void RefreshQuality()
    {
        if (owner == null || key == null) return;
        key.transform.rotation = Quaternion.Euler(preset.rotation); key.color = preset.key; key.intensity = preset.intensity;
        key.shadows = GameQualityProfile.Current == GameQualityTier.Low ? LightShadows.None :
            GameQualityProfile.Current == GameQualityTier.High ? LightShadows.Soft : LightShadows.Hard;
        key.shadowStrength = .78f; key.shadowBias = .04f; key.shadowNormalBias = .25f;
        owner.allowHDR = WorldRenderTarget.Hdr;
        var child = owner.transform.Find("URPWorldVolume"); volume = child == null ? null : child.GetComponent<Volume>();
        if (volume != null) volume.enabled = false;
    }
    void Begin(ScriptableRenderContext context, Camera camera)
    {
        if (camera != owner || WorldRenderTarget.BaselineComparison || scoped) return;
        scoped = true; priorSun = RenderSettings.sun; priorSunEnabled = priorSun != null && priorSun.enabled;
        scopedPipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if(scopedPipeline!=null)
        {
            priorShadowDistance=scopedPipeline.shadowDistance;
            // World cameras are elevated: a 25 m cap excludes the ground at the default Nexus zoom.
            scopedPipeline.shadowDistance=GameQualityProfile.Current==GameQualityTier.Low?0:
                Mathf.Min(owner.farClipPlane,Mathf.Max(priorShadowDistance,owner.farClipPlane*.85f));
        }
        priorAmbientMode = RenderSettings.ambientMode; priorAmbient = RenderSettings.ambientLight; priorProbe = RenderSettings.ambientProbe;
        priorSky = Shader.GetGlobalVector(Sky); priorGround = Shader.GetGlobalVector(Ground);
        priorFog = Shader.GetGlobalVector(Fog); priorParameters = Shader.GetGlobalVector(Parameters);
        if (priorSun != null && priorSun != key) priorSun.enabled = false;
        key.enabled = true; RenderSettings.sun = key;
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = preset.sky;
        var sh = new SphericalHarmonicsL2(); sh.AddAmbientLight(preset.sky); RenderSettings.ambientProbe = sh;
        Shader.SetGlobalVector(Sky,preset.sky);
        Shader.SetGlobalVector(Ground,new Vector4(preset.ground.r,preset.ground.g,preset.ground.b,GameQualityProfile.Current==GameQualityTier.Low?.35f:.16f));
        Shader.SetGlobalVector(Fog,preset.fog);
        Shader.SetGlobalVector(Parameters,new Vector4(1,preset.fogStart,preset.fogEnd,preset.fogStrength));
        if (volume != null) volume.enabled = true;
    }
    void End(ScriptableRenderContext context, Camera camera) { if (camera == owner) Restore(); }
    void Restore()
    {
        if (!scoped) return; scoped = false;
        if(scopedPipeline!=null)scopedPipeline.shadowDistance=priorShadowDistance;
        scopedPipeline=null;
        if (volume != null) volume.enabled = false; if (key != null) key.enabled = false;
        RenderSettings.sun = priorSun; if (priorSun != null) priorSun.enabled = priorSunEnabled;
        RenderSettings.ambientMode = priorAmbientMode; RenderSettings.ambientLight = priorAmbient; RenderSettings.ambientProbe = priorProbe;
        Shader.SetGlobalVector(Sky,priorSky); Shader.SetGlobalVector(Ground,priorGround);
        Shader.SetGlobalVector(Fog,priorFog); Shader.SetGlobalVector(Parameters,priorParameters);
    }
    void OnDestroy()
    { Restore(); if (reflection != null) Destroy(reflection); if (probe != null) Destroy(probe.gameObject); if(key!=null)Destroy(key.gameObject); }
}
