using UnityEditor;

public sealed class ModularCharacterImporter : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (!assetPath.Contains("/Generated/") && !assetPath.EndsWith("ManhwaMotion.fbx")) return;
        if (!assetPath.StartsWith("Assets/Art/")) return;
        var importer=(ModelImporter)assetImporter;
        importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.importCameras=false; importer.importLights=false; importer.addCollider=false;
        importer.animationType=ModelImporterAnimationType.Legacy;
        importer.importAnimation=assetPath.EndsWith("ManhwaMotion.fbx");
        importer.isReadable=true; importer.meshCompression=ModelImporterMeshCompression.Off;
        importer.importBlendShapes=assetPath.Contains("Characters/Generated/");
    }
    void OnPreprocessTexture()
    {
        if(!assetPath.EndsWith("CharacterSurfaceAtlas.png"))return;
        var t=(TextureImporter)assetImporter;t.textureType=TextureImporterType.Default;
        t.mipmapEnabled=true;t.wrapMode=UnityEngine.TextureWrapMode.Repeat;t.maxTextureSize=1024;t.sRGBTexture=true;
    }
}
