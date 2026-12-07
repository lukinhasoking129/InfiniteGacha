using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

/// <summary>Texture-only revision: no mesh, prefab, other material or campaign writes.</summary>
public static class V1031DomainChecks
{
    const string Root = "Assets/Resources/EnvironmentMeshyV103/TreeEvergreen";
    const string Maps = Root + "/RetextureV1031";
    const string Report = "Docs/0.103.1";
    [Serializable] sealed class Roster { public Entry[] files; }
    [Serializable] sealed class Entry { public string path, sha256; }
    static int checks;
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    static Texture2D Map(string name) => AssetDatabase.LoadAssetAtPath<Texture2D>(Maps + "/" + name + ".png");
    public static void ApplyBatch() => Execute(true);
    public static void RunBatch() => Execute(false);
    // Preserve the original release pin; later releases recheck the same
    // texture/hash assertions without claiming to be the 0.103.1 application.
    public static void RunCurrentVersionBatch() => Execute(false, false);
    static void Execute(bool apply, bool originalRelease = true)
    {
        try
        {
            checks = 0;
            Check(GameSaveService.IsValidationSession, "Validation session required");
            if (apply) Apply();
            Validate(originalRelease);
            Directory.CreateDirectory(Report);
            File.WriteAllText(Report + "/" + (apply ? "integration" : "domain") + "-result.txt",
                "PASS " + checks + "\nTexture references/imports, preserved native hashes, isolated presentation purity; not device certification");
            Debug.Log("[V1031] PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Directory.CreateDirectory(Report);
            File.WriteAllText(Report + "/" + (apply ? "integration" : "domain") + "-result.txt", "FAIL " + checks + "\n" + e);
            Debug.LogException(e); EditorApplication.Exit(1);
        }
    }
    static void Apply()
    {
        foreach (string name in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
        {
            AssetDatabase.ImportAsset(Maps + "/" + name + ".png", ImportAssetOptions.ForceUpdate);
            Check(Map(name) != null, "Missing imported map " + name);
        }
        var surface = AssetDatabase.LoadAssetAtPath<Material>(Root + "/TreeEvergreen.mat");
        Check(surface != null && surface.shader.name == "Universal Render Pipeline/Lit", "Unexpected pine shader");
        Check(File.Exists(Report + "/Before/TreeEvergreen.mat"), "Preserved material backup required");
        // Preserve shader, scalar values, tint, fill intensity, keywords, GUID and all geometry.
        surface.SetTexture("_BaseMap", Map("BaseColor"));
        surface.SetTexture("_MainTex", Map("BaseColor"));
        surface.SetTexture("_EmissionMap", Map("BaseColor"));
        surface.SetTexture("_BumpMap", Map("Normal"));
        surface.SetTexture("_MetallicGlossMap", Map("MetallicSmoothness"));
        EditorUtility.SetDirty(surface); AssetDatabase.SaveAssetIfDirty(surface);
        PlayerSettings.bundleVersion = "0.103.1";
    }
    static void Validate(bool originalRelease)
    {
        var set = Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource);
        Check(set != null && set.Ready, "Native environment absent");
        var surface = set.evergreen.surface;
        Check(surface.GetTexture("_BaseMap") == Map("BaseColor") && surface.GetTexture("_MainTex") == Map("BaseColor") &&
            surface.GetTexture("_EmissionMap") == Map("BaseColor"), "Pine still references old color map");
        Check(surface.GetTexture("_BumpMap") == Map("Normal") && surface.GetTexture("_MetallicGlossMap") == Map("MetallicSmoothness"), "Missing new PBR maps");
        Check(surface.GetColor("_BaseColor") == Color.white && Mathf.Approximately(surface.GetFloat("_BumpScale"), .65f), "Unexpected tint/normal change");
        Check(surface.IsKeywordEnabled("_NORMALMAP") && surface.IsKeywordEnabled("_METALLICSPECGLOSSMAP") && surface.IsKeywordEnabled("_EMISSION"), "Missing material keywords");
        foreach (string name in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(Maps + "/" + name + ".png");
            var map = Map(name);
            Check(map.width == 2048 && map.height == 2048 && !importer.isReadable && importer.mipmapEnabled, "Texture budget mismatch");
            Check(importer.sRGBTexture == (name == "BaseColor"), "Wrong color space");
            Check((name == "Normal") == (importer.textureType == TextureImporterType.NormalMap), "Wrong normal import");
            foreach (string platform in new[] { "Android", "iPhone" })
                Check(importer.GetPlatformTextureSettings(platform).format == TextureImporterFormat.ASTC_6x6, "Mobile import override missing");
        }
        var roster = JsonUtility.FromJson<Roster>(File.ReadAllText(Report + "/Before/native-hashes.json"));
        Check(roster.files.Length > 100, "Incomplete preservation baseline");
        foreach (var entry in roster.files)
        {
            if (entry.path == Root + "/TreeEvergreen.mat") continue;
            Check(Hash(entry.path) == entry.sha256.ToUpperInvariant(), "Unrelated native bytes changed: " + entry.path);
        }
        Check(Hash(Maps + "/BaseColor.png") == "81B911EA62729C22BB485B83B73E96DDF2B2A4073B6EC97ECE00595C468872C7", "Albedo bytes differ from supplied PNG");
        Check(Hash(Maps + "/Normal.png") == "B466D18E7E55D1193DE274F7DAAD32F6C5A369E264400914C0CC09112930BC57", "Normal bytes differ from supplied PNG");
        Check(Hash(Maps + "/MetallicSmoothness.png") == "B901193A06D6DEDE9BE284881B9514DDBE986A00DCC8821D845E44CC4057A708", "Packed map receipt mismatch");
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            var save = GameSaveService.Current; string before = JsonUtility.ToJson(save);
            NexusEnvironmentLayout.Props(save, 0, false);
            Check(before == JsonUtility.ToJson(save), "Presentation changes campaign");
        }
        Check(PlayerSettings.bundleVersion == GachaUI.UiVersion && (!originalRelease || GachaUI.UiVersion == "0.103.1"), "Version mismatch");
    }
    static string Hash(string path)
    { using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", ""); }
}
