using UnityEditor;
using UnityEngine;

// Explicit RGB/alpha import; partial YAML must not silently create an alpha-only texture.
public sealed class V0921AtlasImporter : AssetPostprocessor
{
    public const string Path="Assets/Resources/UI/ItemIllustrationsV0921.png";
    public const string MaterialPath="Assets/Resources/UI/MaterialIllustrationsV0921.png";
    void OnPreprocessTexture(){if(assetPath==Path||assetPath==MaterialPath)Configure((TextureImporter)assetImporter);}
    static void Configure(TextureImporter importer)
    {
        importer.textureType=TextureImporterType.Default;importer.sRGBTexture=true;
        importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;
        importer.mipmapEnabled=false;importer.isReadable=false;importer.maxTextureSize=2048;
        importer.npotScale=TextureImporterNPOTScale.None;importer.wrapMode=TextureWrapMode.Clamp;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=importer.GetDefaultPlatformTextureSettings();settings.format=TextureImporterFormat.RGBA32;
        settings.textureCompression=TextureImporterCompression.Uncompressed;importer.SetPlatformTextureSettings(settings);
    }
    public static void Ensure()
    {
        foreach(var path in new[]{Path,MaterialPath})Ensure(path);
    }
    static void Ensure(string path)
    {
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if(importer==null)throw new System.InvalidOperationException("Atlas importer missing");
        Configure(importer);importer.SaveAndReimport();
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        Debug.Log("V0921_ATLAS format="+texture.format+" size="+texture.width+"x"+texture.height);
    }
}
