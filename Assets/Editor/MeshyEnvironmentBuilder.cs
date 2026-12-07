using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Explicit, bounded import of verified derivatives into native shared assets.</summary>
public static class MeshyEnvironmentBuilder
{
    public const string Root = "Assets/Resources/EnvironmentMeshyV103";
    public static readonly string[] Names = { "Wall", "TreeBroadleaf", "TreeEvergreen", "Rocks", "Well" };
    public static void RunBatch()
    {
        try { Build(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void Build()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        string setPath = Root + "/MeshyEnvironmentSet.asset";
        if (File.Exists(setPath)) throw new InvalidOperationException("Do not overwrite an existing native asset set");
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) throw new InvalidOperationException("Actual project pipeline requires URP/Lit");
        var set = ScriptableObject.CreateInstance<MeshyEnvironmentSet>();
        var report = new System.Text.StringBuilder("Native import, metres, bottom pivot; not device certification\n");
        foreach (string name in Names)
        {
            string folder = Root + "/" + name;
            AssetDatabase.ImportAsset(folder + "/" + name + ".fbx", ImportAssetOptions.ForceUpdate);
            foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                AssetDatabase.ImportAsset(folder + "/" + map + ".png", ImportAssetOptions.ForceUpdate);
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + name + ".fbx");
            if (source == null) throw new InvalidOperationException("Missing source " + name);
            var model = new MeshyEnvironmentSet.Model { id = name, lods = new Mesh[3] };
            for (int lod = 0; lod < 3; lod++)
            {
                int index = lod;
                var filter = source.GetComponentsInChildren<MeshFilter>(true).Single(f => f.name.EndsWith("_LOD" + index, StringComparison.Ordinal));
                var mesh = new Mesh { name = name + "_LOD" + lod, indexFormat = IndexFormat.UInt16 };
                mesh.CombineMeshes(new[] { new CombineInstance { mesh = filter.sharedMesh,
                    transform = filter.transform.localToWorldMatrix } }, true, true);
                mesh.RecalculateBounds();
                if (mesh.bounds.size.y < .2f || mesh.bounds.size.y > 4 || mesh.bounds.min.y < -.02f)
                    throw new InvalidOperationException("Unexpected units/axis/pivot " + name + ": " + mesh.bounds);
                AssetDatabase.CreateAsset(mesh, folder + "/" + mesh.name + ".asset"); model.lods[lod] = mesh;
                report.AppendLine(name + " LOD" + lod + ": " + mesh.vertexCount + " vertices; " + mesh.triangles.Length / 3 + " triangles; " + mesh.bounds);
            }
            model.bounds = model.lods[0].bounds;
            var material = new Material(shader) { name = "Meshy_" + name };
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/BaseColor.png"));
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/Normal.png"));
            material.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/MetallicSmoothness.png"));
            material.SetFloat("_Smoothness", 1); material.SetFloat("_Metallic", 1); material.SetFloat("_BumpScale", .65f);
            material.EnableKeyword("_NORMALMAP"); material.EnableKeyword("_METALLICSPECGLOSSMAP");
            AssetDatabase.CreateAsset(material, folder + "/" + name + ".mat"); model.surface = material;
            CreatePrefab(folder, model);
            if (name == "Wall") set.wall = model;
            else if (name == "TreeBroadleaf") set.broadleaf = model;
            else if (name == "TreeEvergreen") set.evergreen = model;
            else if (name == "Rocks") set.rocks = model;
            else set.well = model;
        }
        AssetDatabase.CreateAsset(set, setPath); AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.103.0/NativeImport");
        File.WriteAllText("Docs/0.103.0/NativeImport/import.txt", report.ToString());
        if (!set.Ready) throw new InvalidOperationException("Imported asset set incomplete");
        Debug.Log("V103 native assets: five shared PBR materials and fifteen LOD meshes");
    }
    public static void FinalizeTangentsBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
            var set = Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource);
            if (set == null) throw new InvalidOperationException("No native set");
            foreach (var model in new[] { set.wall, set.broadleaf, set.evergreen, set.rocks, set.well })
            {
                foreach (var mesh in model.lods) { mesh.RecalculateTangents(); EditorUtility.SetDirty(mesh); }
                // Existing Nexus world has no baked ambient probes. A small textured fill avoids
                // pitch-black PBR faces without extra lights or changing the original renderer.
                model.surface.SetTexture("_EmissionMap",model.surface.GetTexture("_BaseMap"));
                model.surface.SetColor("_EmissionColor",new Color(.14f,.14f,.14f));
                model.surface.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
                model.surface.EnableKeyword("_EMISSION"); EditorUtility.SetDirty(model.surface);
            }
            AssetDatabase.SaveAssets(); V103DomainChecks.RunBatch();
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void CreatePrefab(string folder, MeshyEnvironmentSet.Model model)
    {
        var root = new GameObject(model.id);
        try
        {
            var lods = new LOD[3];
            for (int i = 0; i < 3; i++)
            {
                var node = new GameObject("LOD" + i, typeof(MeshFilter), typeof(MeshRenderer));
                node.transform.SetParent(root.transform, false); node.GetComponent<MeshFilter>().sharedMesh = model.lods[i];
                var renderer = node.GetComponent<MeshRenderer>(); renderer.sharedMaterial = model.surface;
                lods[i] = new LOD(i == 0 ? .35f : i == 1 ? .12f : .01f, new[] { renderer });
            }
            var group = root.AddComponent<LODGroup>(); group.SetLODs(lods); group.RecalculateBounds();
            PrefabUtility.SaveAsPrefabAsset(root, folder + "/" + model.id + ".prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
    }
}
