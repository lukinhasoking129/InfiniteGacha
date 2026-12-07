using UnityEditor;

/// <summary>Only the approved copy; existing character FBXs stay untouched.</summary>
public sealed class GoblinAnimationImport : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith("Assets/AnimationSources/GoblinV113/", System.StringComparison.Ordinal)) return;
        var model = (ModelImporter)assetImporter;
        model.materialImportMode = ModelImporterMaterialImportMode.None;
        model.animationType = ModelImporterAnimationType.Generic;
        model.importAnimation = true; model.animationCompression = ModelImporterAnimationCompression.Off;
        model.resampleCurves = true; model.optimizeGameObjects = false;
        model.importCameras = false; model.importLights = false; model.addCollider = false;
        model.globalScale = 1; model.useFileScale = true; model.bakeAxisConversion = true;
        model.importNormals = ModelImporterNormals.Import;
    }
}
