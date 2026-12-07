using UnityEditor;

/// <summary>Only the admitted V103 derivatives; never touches protected art imports.</summary>
public sealed class MeshyEnvironmentImport : AssetPostprocessor
{
    const string Root = "Assets/Resources/EnvironmentMeshyV103/";
    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(Root, System.StringComparison.Ordinal)) return;
        var model = (ModelImporter)assetImporter;
        model.materialImportMode = ModelImporterMaterialImportMode.None;
        model.importAnimation = false; model.importCameras = false; model.importLights = false;
        model.globalScale = 1; model.useFileScale = true; model.bakeAxisConversion = true;
        model.importNormals = ModelImporterNormals.Import; model.importTangents = ModelImporterTangents.CalculateMikk;
        model.meshCompression = ModelImporterMeshCompression.Off; model.isReadable = true;
        model.addCollider = false; model.generateSecondaryUV = false;
    }
    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(Root, System.StringComparison.Ordinal)) return;
        var texture = (TextureImporter)assetImporter;
        bool normal = assetPath.EndsWith("/Normal.png", System.StringComparison.Ordinal);
        texture.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        texture.sRGBTexture = assetPath.EndsWith("/BaseColor.png", System.StringComparison.Ordinal);
        texture.maxTextureSize = 2048; texture.mipmapEnabled = true; texture.isReadable = false;
        texture.alphaIsTransparency = false; texture.wrapMode = UnityEngine.TextureWrapMode.Repeat;
        texture.filterMode = UnityEngine.FilterMode.Trilinear; texture.anisoLevel = 2;
        texture.textureCompression = TextureImporterCompression.Compressed;
        texture.compressionQuality = 75;
        foreach (string platform in new[] { "Android", "iPhone" })
            texture.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = platform,
                overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_6x6, compressionQuality = 75 });
    }
}
