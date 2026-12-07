using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Compatibility boundary for the existing runtime worlds and imported character kit.</summary>
public static class GameRenderPipeline
{
    static Material originalCharacterMaterial, runtimeCharacterMaterial;
    static ModularCharacterDefinition characterDefinition;
    readonly struct CameraOptions
    { public readonly bool allowed, medium; public CameraOptions(bool allowed,bool medium) { this.allowed=allowed; this.medium=medium; } }
    static readonly Dictionary<Camera, CameraOptions> worldCameras = new Dictionary<Camera, CameraOptions>();
    public static int RegisteredCameraCount => worldCameras.Count;

    public static bool IsUrp => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset;
    public static Shader Toon => WorldRenderTarget.BaselineComparison ? Shader.Find("InfiniteGacha/ReviewV105/AnimeToonBaseline") : IsUrp ? Load("AnimeToonURP", "InfiniteGacha/AnimeToonURP") :
        Resources.Load<Shader>("AnimeToon") ?? Resources.Load<Shader>("ArenaFlat");
    public static Shader ToonLite => IsUrp ? Load("AnimeToonURPLite", "InfiniteGacha/AnimeToonURPLite") : Toon;
    public static Shader Ground => WorldRenderTarget.BaselineComparison ? Shader.Find("InfiniteGacha/ReviewV105/GroundBaseline") : IsUrp ? Load("BattlefieldGroundURP", "InfiniteGacha/BattlefieldGroundURP") :
        Resources.Load<Shader>("BattlefieldGround");
    public static Shader Flat => IsUrp ? Ground : Shader.Find("Unlit/Color");
    public static Shader PreviewTransparent => IsUrp ? Load("PreviewURP", "InfiniteGacha/PreviewURP") :
        Shader.Find("Unlit/Transparent");
    public static Shader ContactShadow => Load("GameContactShadow","InfiniteGacha/ContactShadow");
    public static Shader SelectionRing => Load("GameSelectionRing","InfiniteGacha/GameSelectionRing");

    static Shader Load(string resource, string shaderName)
    {
        Material material = Resources.Load<Material>("Rendering/" + resource);
        return material != null ? material.shader : Shader.Find(shaderName);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PrepareCharacterMaterial()
    {
        if (!IsUrp || runtimeCharacterMaterial != null) return;
        characterDefinition = ModularCharacterFactory.Definition;
        if (characterDefinition == null || characterDefinition.surface == null) return;
        Shader shader = Load("ManhwaCharacterURP", "InfiniteGacha/ManhwaCharacterURP");
        if (shader == null || !shader.isSupported) return;
        originalCharacterMaterial = characterDefinition.surface;
        runtimeCharacterMaterial = new Material(originalCharacterMaterial) { shader = shader,
            name = "ManhwaCharacterURP_Runtime", hideFlags = HideFlags.DontSave };
        characterDefinition.surface = runtimeCharacterMaterial;
        Application.quitting -= RestoreCharacterMaterial;
        Application.quitting += RestoreCharacterMaterial;
    }

    static void RestoreCharacterMaterial()
    {
        if (characterDefinition != null && originalCharacterMaterial != null)
            characterDefinition.surface = originalCharacterMaterial;
        if (runtimeCharacterMaterial != null) Object.Destroy(runtimeCharacterMaterial);
        runtimeCharacterMaterial = null;
        originalCharacterMaterial = null;
        characterDefinition = null;
    }

    public static void ConfigureWorldCamera(Camera camera, bool heavyPost, bool mediumPost = true)
    {
        if (!IsUrp || camera == null) return;
        worldCameras[camera] = new CameraOptions(heavyPost,mediumPost);
        if (camera.GetComponent<WorldCameraRegistration>() == null) camera.gameObject.AddComponent<WorldCameraRegistration>();
        var data = camera.GetComponent<UniversalAdditionalCameraData>();
        if (data == null) data = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
        data.renderPostProcessing = !WorldRenderTarget.BaselineComparison && heavyPost && GameQualityProfile.Current != GameQualityTier.Low;
        data.requiresColorOption = CameraOverrideOption.Off;
        data.requiresDepthOption = CameraOverrideOption.Off;
        Transform existing = camera.transform.Find("URPWorldVolume");
        if (!data.renderPostProcessing)
        {
            if (existing != null) existing.gameObject.SetActive(false);
            return;
        }
        VolumeProfile profile = Resources.Load<VolumeProfile>("Rendering/" +
            (GameQualityProfile.Current == GameQualityTier.High ? "HighVolume" : "MediumVolume"));
        if (profile == null) return;
        var volumeRoot = existing != null ? existing.gameObject : new GameObject("URPWorldVolume");
        volumeRoot.SetActive(true);
        volumeRoot.layer = camera.gameObject.layer;
        volumeRoot.transform.SetParent(camera.transform, false);
        var volume = volumeRoot.GetComponent<Volume>();
        if (volume == null) volume = volumeRoot.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.sharedProfile = profile;
        data.volumeLayerMask = 1 << volumeRoot.layer;
        camera.GetComponent<GameLightingRig>()?.RefreshQuality();
    }

    public static void Unregister(Camera camera) { if (!ReferenceEquals(camera,null)) worldCameras.Remove(camera); }
#if UNITY_EDITOR
    public static void SetCharacterComparison(bool baseline)
    {
        if (runtimeCharacterMaterial != null) runtimeCharacterMaterial.shader = baseline ?
            Shader.Find("InfiniteGacha/ReviewV105/CharacterBaseline") : Load("ManhwaCharacterURP","InfiniteGacha/ManhwaCharacterURP");
    }
#endif

    public static void RefreshWorldCameras()
    {
        if (!IsUrp) return;
        var expired = new List<Camera>();
        var registered = new List<KeyValuePair<Camera, CameraOptions>>(worldCameras);
        foreach (var entry in registered)
            if (entry.Key == null) expired.Add(entry.Key);
            else { ConfigureWorldCamera(entry.Key, entry.Value.allowed, entry.Value.medium); entry.Key.GetComponent<GameLightingRig>()?.RefreshQuality(); }
        foreach (Camera camera in expired) worldCameras.Remove(camera);
    }
}
