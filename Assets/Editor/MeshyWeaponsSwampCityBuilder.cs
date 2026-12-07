using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Native Editor API import of eight admitted static assets; refuses collisions.</summary>
public static class MeshyWeaponsSwampCityBuilder
{
    public const string Root = "Assets/Resources/WeaponsSwampCityMeshyV114";
    public static readonly string[] Names = { "Crossbow", "Mace", "Wand", "Chakram", "Grimoire", "SwampTree", "LilyPads", "CityLampWall" };
    public static readonly HeroWeapon[] Weapons = { HeroWeapon.Crossbow, HeroWeapon.Mace, HeroWeapon.Wand, HeroWeapon.Chakram, HeroWeapon.Grimoire };
    public static readonly float[] Lengths = { .85f, .70f, .38f, .56f, .30f, 4.8f, 2.4f, 3.2f };
    public static void RunBatch()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    static void Build()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        string setPath = Root + "/MeshyWeaponsSwampCitySet.asset";
        if (File.Exists(setPath)) throw new InvalidOperationException("Never overwrite a native set");
        foreach (string name in Names)
            if (File.Exists(Root + "/" + name + "/Surface.mat") || File.Exists(Root + "/" + name + "/" + name + ".prefab"))
                throw new InvalidOperationException("Partial native import requires explicit repair: " + name);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new InvalidOperationException("Missing actual URP/Lit shader");
        var set = ScriptableObject.CreateInstance<MeshyWeaponsSwampCitySet>();
        set.weapons = new MeshyWeaponSet.Model[5];
        var report = new StringBuilder("Eight static PBR assets; weapon physical origins and grounded props. No gameplay writes.\n");
        for (int index = 0; index < Names.Length; index++)
        {
            string name = Names[index], folder = Root + "/" + name;
            ConfigureImports(folder, name);
            AssetDatabase.ImportAsset(folder + "/" + name + ".fbx", ImportAssetOptions.ForceUpdate);
            foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                AssetDatabase.ImportAsset(folder + "/" + map + ".png", ImportAssetOptions.ForceUpdate);
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + name + ".fbx");
            if (source == null) throw new InvalidOperationException("Missing native derivative " + name);
            var meshes = new Mesh[3];
            for (int lod = 0; lod < 3; lod++)
            {
                int level = lod;
                var filter = source.GetComponentsInChildren<MeshFilter>(true)
                    .Single(f => f.name.EndsWith("_LOD" + level, StringComparison.Ordinal));
                var mesh = new Mesh { name = name + "_LOD" + lod, indexFormat = IndexFormat.UInt16 };
                Matrix4x4 axis = index < 5 ? Matrix4x4.Rotate(Quaternion.Euler(90, 0, 0)) : Matrix4x4.identity;
                mesh.CombineMeshes(new[] { new CombineInstance { mesh = filter.sharedMesh,
                    transform = axis * filter.transform.localToWorldMatrix } }, true, true);
                mesh.RecalculateBounds(); mesh.RecalculateTangents();
                float size = index < 5 ? mesh.bounds.size.z : index == 6 ? mesh.bounds.size.x : mesh.bounds.size.y;
                if (Mathf.Abs(size - Lengths[index]) > .04f || mesh.vertexCount == 0 || mesh.uv.Length != mesh.vertexCount)
                    throw new InvalidOperationException("Unexpected scale/UV " + name + ": " + mesh.bounds);
                if (index < 5 && (mesh.bounds.min.z >= 0 || mesh.bounds.max.z <= 0))
                    throw new InvalidOperationException("Physical grip is outside the weapon " + name);
                if (index >= 5 && Mathf.Abs(mesh.bounds.min.y) > .005f)
                    throw new InvalidOperationException("Pillar base not grounded " + mesh.bounds);
                string meshPath = folder + "/" + mesh.name + ".asset";
                if (File.Exists(meshPath)) throw new InvalidOperationException("Native mesh collision " + meshPath);
                AssetDatabase.CreateAsset(mesh, meshPath); meshes[lod] = mesh;
                report.AppendLine(name + " LOD" + lod + ": vertices=" + mesh.vertexCount + "; triangles=" + mesh.triangles.Length / 3 + "; " + mesh.bounds);
            }
            var material = new Material(shader) { name = name + "_PBR" };
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/BaseColor.png"));
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/Normal.png"));
            material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/MetallicSmoothness.png"));
            material.SetColor("_BaseColor", Color.white); material.SetFloat("_BumpScale", 1);
            material.SetFloat("_Metallic", 1); material.SetFloat("_Smoothness", index >= 5 ? .65f : 1);
            material.EnableKeyword("_NORMALMAP"); material.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(material, folder + "/Surface.mat");
            GameObject prefab = Prefab(folder, name, meshes, material);
            if (index < 5) set.weapons[index] = new MeshyWeaponSet.Model { weapon = Weapons[index], lods = meshes, surface = material, bounds = meshes[0].bounds };
            else if (index == 5) { set.swampTree = prefab; set.treeBounds = meshes[0].bounds; }
            else if (index == 6) { set.lilyPads = prefab; set.lilyBounds = meshes[0].bounds; }
            else { set.cityLampWall = prefab; set.lampBounds = meshes[0].bounds; }
        }
        AssetDatabase.CreateAsset(set, setPath);
        PlayerSettings.bundleVersion = GachaUI.UiVersion;
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.114.0/NativeImport");
        File.WriteAllText("Docs/0.114.0/NativeImport/import.txt", report.ToString());
        Debug.Log("V114_NATIVE_IMPORT_PASS eight models/24 shared meshes/eight shared materials; zero colliders");
    }
    static void ConfigureImports(string folder, string name)
    {
        var model = (ModelImporter)AssetImporter.GetAtPath(folder + "/" + name + ".fbx");
        if (model == null) throw new InvalidOperationException("FBX importer missing");
        model.materialImportMode = ModelImporterMaterialImportMode.None;
        model.importAnimation = false; model.importCameras = false; model.importLights = false;
        model.globalScale = 1; model.useFileScale = true; model.bakeAxisConversion = true;
        model.importNormals = ModelImporterNormals.Import; model.importTangents = ModelImporterTangents.CalculateMikk;
        model.meshCompression = ModelImporterMeshCompression.Off; model.isReadable = true; model.addCollider = false;
        model.SaveAndReimport();
        foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
        {
            var t = (TextureImporter)AssetImporter.GetAtPath(folder + "/" + map + ".png");
            if (t == null) throw new InvalidOperationException("Texture importer missing");
            t.textureType = map == "Normal" ? TextureImporterType.NormalMap : TextureImporterType.Default;
            t.sRGBTexture = map == "BaseColor"; t.maxTextureSize = 2048; t.mipmapEnabled = true;
            t.isReadable = false; t.alphaIsTransparency = false; t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Trilinear; t.anisoLevel = 2; t.textureCompression = TextureImporterCompression.Compressed;
            foreach (string platform in new[] { "Android", "iPhone" })
                t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = platform, overridden = true,
                    maxTextureSize = 2048, format = TextureImporterFormat.ASTC_6x6, compressionQuality = 75 });
            t.SaveAndReimport();
        }
    }
    static GameObject Prefab(string folder, string name, Mesh[] meshes, Material material)
    {
        var root = new GameObject(name);
        try
        {
            var levels = new LOD[3];
            for (int lod = 0; lod < 3; lod++)
            {
                var node = new GameObject(name + "_LOD" + lod, typeof(MeshFilter), typeof(MeshRenderer));
                node.transform.SetParent(root.transform, false);
                node.GetComponent<MeshFilter>().sharedMesh = meshes[lod];
                var renderer = node.GetComponent<MeshRenderer>(); renderer.sharedMaterial = material;
                levels[lod] = new LOD(lod == 0 ? .25f : lod == 1 ? .075f : .004f, new[] { renderer });
            }
            var group = root.AddComponent<LODGroup>(); group.SetLODs(levels); group.RecalculateBounds();
            return PrefabUtility.SaveAsPrefabAsset(root, folder + "/" + name + ".prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
}

