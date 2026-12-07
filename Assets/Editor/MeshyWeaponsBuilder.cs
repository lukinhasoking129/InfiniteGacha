using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Explicit native import of admitted GLB derivatives. No hand-written asset YAML.</summary>
public static class MeshyWeaponsBuilder
{
    public const string Root = "Assets/Resources/EquipmentMeshyV104";
    public static readonly string[] Names = { "Sword", "Dagger", "Axe", "Spear", "Hammer", "Staff" };
    public static readonly HeroWeapon[] Weapons = { HeroWeapon.Sword, HeroWeapon.Dagger, HeroWeapon.Axe,
        HeroWeapon.Spear, HeroWeapon.Warhammer, HeroWeapon.Staff };
    public static readonly float[] Lengths = { 1.08f, .46f, .96f, 1.88f, .98f, 1.72f };
    public static void RunBatch()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void VersionBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        PlayerSettings.bundleVersion = GachaUI.UiVersion;
        AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
    }
    public static void Build()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        string setPath = Root + "/MeshyWeaponSet.asset";
        if (File.Exists(setPath)) throw new InvalidOperationException("Never overwrite an existing native set");
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new InvalidOperationException("Actual project pipeline requires URP/Lit");
        var set = ScriptableObject.CreateInstance<MeshyWeaponSet>();
        set.models = new MeshyWeaponSet.Model[Names.Length];
        var report = new StringBuilder("Native import: metres, grip origin, weapon tip along +Z\n");
        for (int n = 0; n < Names.Length; n++)
        {
            string name = Names[n], folder = Root + "/" + name;
            AssetDatabase.ImportAsset(folder + "/" + name + ".fbx", ImportAssetOptions.ForceUpdate);
            foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                AssetDatabase.ImportAsset(folder + "/" + map + ".png", ImportAssetOptions.ForceUpdate);
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + name + ".fbx");
            if (source == null) throw new InvalidOperationException("Missing verified derivative " + name);
            var model = new MeshyWeaponSet.Model { weapon = Weapons[n], lods = new Mesh[3] };
            for (int lod = 0; lod < 3; lod++)
            {
                int index = lod;
                var filter = source.GetComponentsInChildren<MeshFilter>(true)
                    .Single(f => f.name.EndsWith("_LOD" + index, StringComparison.Ordinal));
                var mesh = new Mesh { name = name + "_LOD" + lod, indexFormat = IndexFormat.UInt16 };
                // Derivative FBX is Y-up. Modular hand tools are authored along local +Z.
                var correction = Matrix4x4.Rotate(Quaternion.Euler(90, 0, 0));
                mesh.CombineMeshes(new[] { new CombineInstance {
                    mesh = filter.sharedMesh, transform = correction * filter.transform.localToWorldMatrix } }, true, true);
                mesh.RecalculateBounds(); mesh.RecalculateTangents();
                if (Mathf.Abs(mesh.bounds.size.z - Lengths[n]) > .035f || mesh.bounds.min.z >= 0 || mesh.bounds.max.z <= 0)
                    throw new InvalidOperationException("Unexpected units, axis or grip: " + name + " " + mesh.bounds);
                string path = folder + "/" + mesh.name + ".asset";
                if (File.Exists(path)) throw new InvalidOperationException("Native output already exists " + path);
                AssetDatabase.CreateAsset(mesh, path); model.lods[lod] = mesh;
                report.AppendLine(name + " LOD" + lod + ": " + mesh.vertexCount + " vertices, " + mesh.triangles.Length / 3 + " triangles; " + mesh.bounds);
            }
            model.bounds = model.lods[0].bounds;
            var material = new Material(shader) { name = "Meshy_" + name };
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/BaseColor.png"));
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/Normal.png"));
            material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/MetallicSmoothness.png"));
            material.SetFloat("_Smoothness", 1); material.SetFloat("_Metallic", 1); material.SetFloat("_BumpScale", 1);
            material.EnableKeyword("_NORMALMAP"); material.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(material, folder + "/" + name + ".mat"); model.surface = material;
            CreatePrefab(folder, name, model); set.models[n] = model;
        }
        AssetDatabase.CreateAsset(set, setPath); AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.104.0/NativeImport");
        File.WriteAllText("Docs/0.104.0/NativeImport/import.txt", report.ToString());
        Debug.Log("V104 native assets: six shared PBR materials, eighteen LOD meshes");
    }
    static void CreatePrefab(string folder, string name, MeshyWeaponSet.Model model)
    {
        var root = new GameObject(name);
        try
        {
            var levels = new LOD[3];
            for (int i = 0; i < 3; i++)
            {
                var node = new GameObject("LOD" + i, typeof(MeshFilter), typeof(MeshRenderer));
                node.transform.SetParent(root.transform, false); node.GetComponent<MeshFilter>().sharedMesh = model.lods[i];
                var renderer = node.GetComponent<MeshRenderer>(); renderer.sharedMaterial = model.surface;
                levels[i] = new LOD(i == 0 ? .25f : i == 1 ? .075f : .004f, new[] { renderer });
            }
            var group = root.AddComponent<LODGroup>(); group.SetLODs(levels); group.RecalculateBounds();
            PrefabUtility.SaveAsPrefabAsset(root, folder + "/" + name + ".prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
}
