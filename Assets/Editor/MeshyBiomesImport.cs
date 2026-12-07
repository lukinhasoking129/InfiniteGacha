using UnityEditor;

/// <summary>Only approved V107 derivatives. Prior/protected assets are untouched.</summary>
public sealed class MeshyBiomesImport : AssetPostprocessor
{
    const string Root="Assets/Resources/BiomesMeshyV107/";
    void OnPreprocessModel()
    {
        if(!assetPath.StartsWith(Root,System.StringComparison.Ordinal))return;
        var model=(ModelImporter)assetImporter;
        model.materialImportMode=ModelImporterMaterialImportMode.None;
        model.importAnimation=false;
        model.animationType=assetPath.Contains("/WolfMount/")?ModelImporterAnimationType.Generic:ModelImporterAnimationType.None;
        model.importCameras=false;model.importLights=false;model.addCollider=false;
        model.globalScale=1;model.useFileScale=true;model.bakeAxisConversion=true;
        model.importNormals=ModelImporterNormals.Import;model.importTangents=ModelImporterTangents.CalculateMikk;
        model.meshCompression=ModelImporterMeshCompression.Off;model.isReadable=true;
        model.optimizeGameObjects=false;model.generateSecondaryUV=false;model.skinWeights=ModelImporterSkinWeights.Standard;
    }
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith(Root,System.StringComparison.Ordinal))return;
        var texture=(TextureImporter)assetImporter;
        texture.textureType=assetPath.EndsWith("/Normal.png",System.StringComparison.Ordinal)?TextureImporterType.NormalMap:TextureImporterType.Default;
        texture.sRGBTexture=assetPath.EndsWith("/BaseColor.png",System.StringComparison.Ordinal);
        texture.maxTextureSize=2048;texture.mipmapEnabled=true;texture.isReadable=false;
        texture.filterMode=UnityEngine.FilterMode.Trilinear;texture.anisoLevel=2;
        texture.textureCompression=TextureImporterCompression.Compressed;texture.compressionQuality=75;
        foreach(string platform in new[]{"Android","iPhone"})texture.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {name=platform,overridden=true,maxTextureSize=2048,format=TextureImporterFormat.ASTC_6x6,compressionQuality=75});
    }
}
