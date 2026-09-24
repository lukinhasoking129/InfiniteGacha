using UnityEditor;
using UnityEngine;

/// <summary>
/// Normalizes legacy battlefield PNG import settings. Their abbreviated old
/// meta files could be interpreted as a single-channel/legacy format, leaving
/// RGB black in runtime materials even though the source PNG was valid.
/// </summary>
public sealed class BattlefieldTextureImporter : AssetPostprocessor
{
    const string BattlefieldPrefix = "Assets/Resources/Textures/Battlefields/";

    public override uint GetVersion() => 5;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(BattlefieldPrefix, System.StringComparison.OrdinalIgnoreCase)) return;
        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Default;
        importer.textureShape = TextureImporterShape.Texture2D;
        importer.sRGBTexture = true;
        importer.alphaSource = TextureImporterAlphaSource.None;
        importer.alphaIsTransparency = false;
        importer.mipmapEnabled = true;
        importer.streamingMipmaps = false;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 8;
        importer.maxTextureSize = 2048;
        // Ground images are small. Use a known RGB-capable format rather than
        // inheriting legacy/platform single-channel or compressed overrides.
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.crunchedCompression = false;
        TextureImporterPlatformSettings standalone = importer.GetPlatformTextureSettings("Standalone");
        standalone.overridden = true;
        standalone.maxTextureSize = 2048;
        standalone.format = TextureImporterFormat.RGBA32;
        standalone.textureCompression = TextureImporterCompression.Uncompressed;
        standalone.crunchedCompression = false;
        importer.SetPlatformTextureSettings(standalone);
    }
}
