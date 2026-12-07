using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

public static class V104DomainChecks
{
    [Serializable] sealed class Manifest { public string packageId, license; public Entry[] files; }
    [Serializable] sealed class Entry { public string path, sha256; }
    static int checks;
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        string report = "Docs/0.104.0/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            var set = MeshyWeaponPresentation.Set;
            Check(set != null && set.models.Length == 6, "Six native models required");
            for (int i = 0; i < MeshyWeaponsBuilder.Names.Length; i++)
            {
                string name = MeshyWeaponsBuilder.Names[i], folder = MeshyWeaponsBuilder.Root + "/" + name;
                var model = set.Find(MeshyWeaponsBuilder.Weapons[i]);
                Check(model != null && model.Ready, "Native model missing " + name);
                Check(model.surface.shader.name == "Universal Render Pipeline/Lit", "Wrong pipeline " + name);
                Check(model.surface.IsKeywordEnabled("_NORMALMAP") && model.surface.IsKeywordEnabled("_METALLICSPECGLOSSMAP"), "Missing PBR keyword");
                int last = int.MaxValue;
                foreach (var mesh in model.lods)
                {
                    Check(mesh.vertexCount > 0 && mesh.subMeshCount == 1, "Empty/multiple surfaces");
                    Check(mesh.uv.Length == mesh.vertexCount && mesh.normals.Length == mesh.vertexCount && mesh.tangents.Length == mesh.vertexCount, "UV/normal/tangent lost");
                    Check(mesh.vertices.All(v => Finite(v.x) && Finite(v.y) && Finite(v.z)), "Non-finite geometry");
                    int triangles = mesh.triangles.Length / 3;
                    Check(triangles < last && triangles < 5000, "Wrong LOD budget"); last = triangles;
                    Check(Mathf.Abs(mesh.bounds.size.z - MeshyWeaponsBuilder.Lengths[i]) < .035f && mesh.bounds.min.z < 0 && mesh.bounds.max.z > 0, "Units/shaft/grip invalid");
                }
                foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                {
                    string path = folder + "/" + map + ".png";
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                    var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                    Check(texture != null && texture.width == 2048 && texture.height == 2048, "Missing 2K map");
                    Check(!importer.isReadable && importer.mipmapEnabled && importer.sRGBTexture == (map == "BaseColor"), "Texture budget/color space");
                    Check(map != "Normal" || importer.textureType == TextureImporterType.NormalMap, "Wrong normal-map import");
                    foreach (string platform in new[] { "Android", "iPhone" })
                        Check(importer.GetPlatformTextureSettings(platform).format == TextureImporterFormat.ASTC_6x6, "Mobile override missing");
                }
                Check(model.surface.GetTexture("_BaseMap") != null && model.surface.GetTexture("_BumpMap") != null && model.surface.GetTexture("_MetallicGlossMap") != null, "PBR map disconnected");
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(folder + "/" + name + ".prefab");
                Check(prefab != null && prefab.GetComponent<LODGroup>().GetLODs().Length == 3, "Missing native prefab");
                Check(prefab.GetComponentsInChildren<Collider>(true).Length == 0 && prefab.GetComponentsInChildren<Camera>(true).Length == 0, "Weapon adds gameplay collider/camera");
                VerifyPackage(name);
            }
            foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
            {
                var family = EquipmentTaxonomyRules.Family(weapon);
                bool authorized = family == WeaponFamily.Sword || family == WeaponFamily.Dagger || family == WeaponFamily.Axe ||
                    family == WeaponFamily.Polearm || family == WeaponFamily.Impact || family == WeaponFamily.Staff;
                bool exact = MeshyTenWeaponsPresentation.Weapon(weapon) != null || MeshyWeaponsSwampCityPresentation.Weapon(weapon) != null || MeshyEquipmentRuinsPresentation.Weapon(weapon) != null;
                Check(MeshyWeaponPresentation.Supports(weapon) == (authorized || exact), "Authorized family/exact coverage mismatch " + weapon);
            }
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                var save = GameSaveService.Current;
                string before = JsonUtility.ToJson(save);
                foreach (var weapon in MeshyWeaponsBuilder.Weapons)
                {
                    var unit = Sample(weapon); string untouched = JsonUtility.ToJson(unit);
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try
                    {
                        Check(avatar.GetComponent<ModularCharacterView>() != null, "Existing modular pipeline bypassed");
                        Check(avatar.GetComponentsInChildren<MeshyWeaponSocket>(true).Length == 2, "Socket binding duplicated/missing");
                        Check(avatar.GetComponentsInChildren<MeshRenderer>(true).Count(r => r.name.StartsWith("MeshyLOD")) == 3, "Native main-hand missing");
                        foreach (var node in avatar.GetComponentsInChildren<Transform>(true))
                            if (node.name.StartsWith("Meshy.")) Check(Vector3.Dot(node.forward, node.parent.forward) > .999f, "FBX/tool-hand correction discarded");
                        int count = avatar.GetComponentsInChildren<Transform>(true).Length;
                        for (int n = 0; n < 100; n++) foreach (var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
                        Check(count == avatar.GetComponentsInChildren<Transform>(true).Length, "Repeated refresh grows hierarchy");
                        Check(avatar.GetComponentsInChildren<Collider>(true).Length == 0 && avatar.GetComponentsInChildren<Camera>(true).Length == 0, "Presentation added physics/camera");
                        Check(untouched == JsonUtility.ToJson(unit), "Presentation changes combat unit");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                }
                foreach (int condition in new[] { 0, 1, 2, 3 })
                {
                    var unit = Sample(HeroWeapon.Sword);
                    unit.usingRustyWeapon = condition == 0; unit.weaponBroken = condition == 1;
                    unit.fightingUnarmed = condition == 2; if (condition == 3) unit.weapon = HeroWeapon.None;
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try { Check(avatar.GetComponentsInChildren<MeshRenderer>(true).All(r => !r.name.StartsWith("MeshyLOD")), "Emergency visual replaced"); }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                }
                Check(before == JsonUtility.ToJson(save), "New presentation mutates campaign/RNG");
                Check(GameSaveData.LatestVersion == 46, "Unnecessary format migration");
            }
            Directory.CreateDirectory(report); File.WriteAllText(report + "/result.txt", "PASS " + checks + "\nSix native packages, PBR/imports/LODs, pure presentation, emergency fallback, bounded refresh. Not device/GPU certification.");
            Debug.Log("[V104 Domain] PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e)
        { Directory.CreateDirectory(report); File.WriteAllText(report + "/result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static CombatUnit Sample(HeroWeapon weapon, HeroRace race = HeroRace.Human, bool mounted = false) => new CombatUnit {
        id = "v104-" + weapon, name = "Fixture " + weapon, visualSeed = 43821, gender = HeroGender.Masculino,
        race = race, role = HeroRole.Vanguard, weapon = weapon, armor = HeroArmor.Leather,
        offHandWeapon = HeroWeapon.None, hp = 80, maxHp = 80, starGrade = 3, mounted = mounted };
    static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    static void VerifyPackage(string name)
    {
        string root = "Vendor/MeshyWeaponsV104/" + name;
        var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(root + "/manifest.json"));
        Check(manifest.license == "LicenseRef-Meshy-Pro" && !string.IsNullOrEmpty(manifest.packageId), "License/provenance missing");
        foreach (var entry in manifest.files)
        {
            string path = Path.GetFullPath(Path.Combine(root, entry.path));
            Check(path.StartsWith(Path.GetFullPath(root) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "Package escape");
            using (var sha = SHA256.Create())
                Check(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant() == entry.sha256, "Canonical bytes changed");
        }
    }
}
