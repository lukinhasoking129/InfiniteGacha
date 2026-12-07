using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Native Editor API import of the four admitted static assets; refuses collisions.</summary>
public static class MeshyEquipmentRuinsBuilder
{
    public const string Root = "Assets/Resources/EquipmentRuinsMeshyV110";
    public static readonly string[] Names = { "ShortSword", "LongSword", "Musket", "RuinsPillar" };
    public static readonly HeroWeapon[] Weapons = { HeroWeapon.ShortSword, HeroWeapon.LongSword, HeroWeapon.Musket };
    public static readonly float[] Lengths = { .8f, 1.24f, 1.35f, 3.2f };
    public static void RunBatch()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    static void Build()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        string setPath = Root + "/MeshyEquipmentRuinsSet.asset";
        if (File.Exists(setPath)) throw new InvalidOperationException("Never overwrite a native set");
        foreach (string name in Names)
            if (File.Exists(Root + "/" + name + "/Surface.mat") || File.Exists(Root + "/" + name + "/" + name + ".prefab"))
                throw new InvalidOperationException("Partial native import requires explicit repair: " + name);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new InvalidOperationException("Missing actual URP/Lit shader");
        var set = ScriptableObject.CreateInstance<MeshyEquipmentRuinsSet>();
        set.weapons = new MeshyWeaponSet.Model[3];
        var report = new StringBuilder("Four native static PBR assets. Weapon tip +Z/grip origin; pillar Y-up/base origin. No gameplay writes.\n");
        for (int index = 0; index < Names.Length; index++)
        {
            string name = Names[index], folder = Root + "/" + name;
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
                Matrix4x4 axis = index < 3 ? Matrix4x4.Rotate(Quaternion.Euler(90, 0, 0)) : Matrix4x4.identity;
                mesh.CombineMeshes(new[] { new CombineInstance { mesh = filter.sharedMesh,
                    transform = axis * filter.transform.localToWorldMatrix } }, true, true);
                mesh.RecalculateBounds(); mesh.RecalculateTangents();
                float size = index < 3 ? mesh.bounds.size.z : mesh.bounds.size.y;
                if (Mathf.Abs(size - Lengths[index]) > .04f || mesh.vertexCount == 0 || mesh.uv.Length != mesh.vertexCount)
                    throw new InvalidOperationException("Unexpected scale/UV " + name + ": " + mesh.bounds);
                if (index < 3 && (mesh.bounds.min.z >= 0 || mesh.bounds.max.z <= 0))
                    throw new InvalidOperationException("Physical grip is outside the weapon " + name);
                if (index == 3 && Mathf.Abs(mesh.bounds.min.y) > .005f)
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
            material.SetFloat("_Metallic", 1); material.SetFloat("_Smoothness", index == 3 ? .65f : 1);
            material.EnableKeyword("_NORMALMAP"); material.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(material, folder + "/Surface.mat");
            GameObject prefab = Prefab(folder, name, meshes, material);
            if (index < 3) set.weapons[index] = new MeshyWeaponSet.Model { weapon = Weapons[index], lods = meshes, surface = material, bounds = meshes[0].bounds };
            else { set.ruinsPillar = prefab; set.pillarBounds = meshes[0].bounds; }
        }
        AssetDatabase.CreateAsset(set, setPath);
        PlayerSettings.bundleVersion = GachaUI.UiVersion;
        AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.110.0/NativeImport");
        File.WriteAllText("Docs/0.110.0/NativeImport/import.txt", report.ToString());
        Debug.Log("V110_NATIVE_IMPORT_PASS four models/twelve shared meshes/four shared materials; zero colliders");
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
