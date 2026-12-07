using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

public static class V103DomainChecks
{
    [Serializable] sealed class Manifest { public string packageId, license; public Entry[] files; }
    [Serializable] sealed class Entry { public string path, sha256; }
    static int checks;
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    public static void RunBatch() => RunAt("Docs/0.103.0");
    public static void RunTextureRevisionBatch() => RunAt("Docs/0.103.1/LegacyDomain");
    static void RunAt(string report)
    {
        try
        {
            checks = 0;
            Check(GameSaveService.IsValidationSession, "Must not touch personal save");
            var set = Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource);
            Check(set != null && set.Ready, "Incomplete engine-native set");
            var models = new[] { set.wall, set.broadleaf, set.evergreen, set.rocks, set.well };
            foreach (var model in models)
            {
                string folder = MeshyEnvironmentBuilder.Root + "/" + model.id;
                Check(model.surface.shader.name == "Universal Render Pipeline/Lit", "Pipeline mismatch");
                Check(model.surface.IsKeywordEnabled("_EMISSION"), "Imported surface loses textured ambient fill");
                Check(model.surface.GetTexture("_BaseMap") != null && model.surface.GetTexture("_BumpMap") != null &&
                    model.surface.GetTexture("_MetallicGlossMap") != null, "Missing PBR map");
                int triangles = int.MaxValue;
                foreach (var mesh in model.lods)
                {
                    Check(mesh.isReadable && mesh.vertexCount > 0 && mesh.subMeshCount == 1, "Mesh unusable for batching");
                    Check(mesh.uv.Length == mesh.vertexCount && mesh.normals.Length == mesh.vertexCount &&
                        mesh.tangents.Length == mesh.vertexCount, "Missing UV/normals/tangents");
                    Check(mesh.vertices.All(v => !float.IsNaN(v.x) && !float.IsInfinity(v.y)), "Non-finite geometry");
                    Check(mesh.bounds.size.y < 4 && mesh.bounds.min.y >= -.02f, "Units/pivot invalid");
                    int next = mesh.triangles.Length / 3; Check(next < triangles, "LODs not decreasing"); triangles = next;
                }
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + model.id + ".prefab");
                Check(prefab != null && prefab.GetComponent<LODGroup>().GetLODs().Length == 3 &&
                    prefab.GetComponentsInChildren<Collider>(true).Length == 0, "Prefab added gameplay collider or lacks LODs");
                foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(folder + "/" + map + ".png");
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/" + map + ".png");
                    Check(texture.width == 2048 && texture.height == 2048 && !importer.isReadable && importer.mipmapEnabled, "Texture budget/import mismatch");
                    Check(importer.sRGBTexture == (map == "BaseColor"), "Color-space mismatch");
                    Check(map != "Normal" || importer.textureType == TextureImporterType.NormalMap, "Normal imported as color");
                    foreach (string platform in new[] { "Android", "iPhone" })
                        Check(importer.GetPlatformTextureSettings(platform).format == TextureImporterFormat.ASTC_6x6, "Missing mobile texture override");
                }
                string canonical = "Vendor/MeshyEnvironmentV103/" + model.id;
                var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(canonical + "/manifest.json"));
                Check(manifest.license == "LicenseRef-Meshy-Pro" && !string.IsNullOrEmpty(manifest.packageId), "Missing provenance/license");
                foreach (var entry in manifest.files)
                {
                    string path = Path.GetFullPath(Path.Combine(canonical, entry.path));
                    Check(path.StartsWith(Path.GetFullPath(canonical) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "Package escape");
                    using (var sha = SHA256.Create())
                        Check(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant() == entry.sha256, "Vendored bytes changed");
                }
            }
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                var save = GameSaveService.Current; save.worldSeed = 103731; string before = JsonUtility.ToJson(save);
                var first = NexusEnvironmentLayout.Props(save, 0, false); var second = NexusEnvironmentLayout.Props(save, 0, false);
                Check(first.Count == second.Count, "Scenery not stable");
                for (int i = 0; i < first.Count; i++) Check(first[i].point == second[i].point && first[i].kind == second[i].kind, "Plan changes on repeat");
                Check(before == JsonUtility.ToJson(save), "Presentation consumes RNG or mutates save");
            }
            Directory.CreateDirectory(report);
            File.WriteAllText(report+"/domain-result.txt", "PASS " + checks + "\nPackage hashes, five materials/15 LODs, native imports, read-only scenery; not a GPU/device test");
            Debug.Log("[V103 Domain] PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e)
        { Directory.CreateDirectory(report); File.WriteAllText(report+"/domain-result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
