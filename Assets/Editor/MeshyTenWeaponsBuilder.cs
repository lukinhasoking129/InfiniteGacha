using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Native Editor API import of ten admitted static assets; refuses collisions.</summary>
public static class MeshyTenWeaponsBuilder
{
    public const string Root = "Assets/Resources/TenWeaponsMeshyV115";
    public static readonly string[] Names = { "Shield", "Katana", "Wakizashi", "Pistol", "Jian", "Dao", "Nodachi", "Rapier", "Scimitar", "Falcata" };
    public static readonly HeroWeapon[] Weapons = { HeroWeapon.Shield, HeroWeapon.Katana, HeroWeapon.Wakizashi, HeroWeapon.Pistol, HeroWeapon.Jian, HeroWeapon.Dao, HeroWeapon.Nodachi, HeroWeapon.Rapier, HeroWeapon.Scimitar, HeroWeapon.Falchion };
    public static readonly float[] Lengths = { .90f, 1.05f, .60f, .38f, 1.0f, .85f, 1.55f, 1.15f, .90f, .70f };
    public static void RunBatch()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    static void Build()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        foreach (string name in Names)
            if (File.Exists(Root + "/" + name + "/Model.asset") || File.Exists(Root + "/" + name + "/Surface.mat") || File.Exists(Root + "/" + name + "/" + name + ".prefab"))
                throw new InvalidOperationException("Partial native import requires explicit repair: " + name);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new InvalidOperationException("Missing actual URP/Lit shader");
        var report = new StringBuilder("Ten exact static PBR weapon assets, physical hand origins, independent lazy records. No gameplay writes.\n");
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
                Matrix4x4 axis = Matrix4x4.Rotate(Quaternion.Euler(90, 0, 0));
                mesh.CombineMeshes(new[] { new CombineInstance { mesh = filter.sharedMesh,
                    transform = axis * filter.transform.localToWorldMatrix } }, true, true);
                mesh.RecalculateBounds(); mesh.RecalculateTangents();
                float size = mesh.bounds.size.z;
                if (Mathf.Abs(size - Lengths[index]) > .04f || mesh.vertexCount == 0 || mesh.uv.Length != mesh.vertexCount)
                    throw new InvalidOperationException("Unexpected scale/UV " + name + ": " + mesh.bounds);
                if (mesh.bounds.min.z >= 0 || mesh.bounds.max.z <= 0)
                    throw new InvalidOperationException("Physical grip is outside the weapon " + name);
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
            material.SetFloat("_Metallic", 1); material.SetFloat("_Smoothness", 1);
            material.EnableKeyword("_NORMALMAP"); material.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(material, folder + "/Surface.mat");
            Prefab(folder, name, meshes, material);
            var record = ScriptableObject.CreateInstance<MeshyTenWeaponModel>();
            record.model = new MeshyWeaponSet.Model { weapon = Weapons[index], lods = meshes, surface = material, bounds = meshes[0].bounds };
            AssetDatabase.CreateAsset(record, folder + "/Model.asset");
        }
        PlayerSettings.bundleVersion = GachaUI.UiVersion;
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.115.0/NativeImport");
        File.WriteAllText("Docs/0.115.0/NativeImport/import.txt", report.ToString());
        Debug.Log("V115_NATIVE_IMPORT_PASS ten models/30 shared meshes/ten shared materials; zero colliders");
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
