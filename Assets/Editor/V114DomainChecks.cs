using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Eight new visuals, exact priorities and pure scene adapters.</summary>
public static class V114DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    static bool Finite(Vector3 p) => !float.IsNaN(p.x + p.y + p.z) && !float.IsInfinity(p.x + p.y + p.z);
    public static void RunBatch()
    {
        string folder = "Docs/0.114.0/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            var set = MeshyWeaponsSwampCityPresentation.Set;
            Check(set != null && set.weapons.Length == 5 && set.swampTree != null && set.lilyPads != null && set.cityLampWall != null, "Native set incomplete");
            Check(GameSaveData.LatestVersion == 46, "Save format changed");
            Check(MeshyWeaponPresentation.Set.models.Length == 6 && MeshyBiomePresentation.Set.models.Length == 8 && MeshyEquipmentRuinsPresentation.Set.weapons.Length == 3, "Previous catalogs replaced");
            for (int i = 0; i < 8; i++)
            {
                string name = MeshyWeaponsSwampCityBuilder.Names[i], path = MeshyWeaponsSwampCityBuilder.Root + "/" + name;
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path + "/" + name + ".prefab");
                Check(prefab != null && prefab.GetComponent<LODGroup>().GetLODs().Length == 3, "Missing prefab/LOD " + name);
                Check(prefab.GetComponentsInChildren<Collider>(true).Length == 0 && prefab.GetComponentsInChildren<Camera>(true).Length == 0 && prefab.GetComponentsInChildren<Light>(true).Length == 0 && prefab.GetComponentsInChildren<Animator>(true).Length == 0, "Unrequested resources " + name);
                int last = int.MaxValue, total = 0;
                for (int lod = 0; lod < 3; lod++)
                {
                    var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path + "/" + name + "_LOD" + lod + ".asset");
                    Check(mesh != null && mesh.vertexCount > 0 && mesh.uv.Length == mesh.vertexCount && mesh.normals.Length == mesh.vertexCount && mesh.tangents.Length == mesh.vertexCount, "Mesh attributes " + name);
                    Check(mesh.vertices.All(Finite) && mesh.normals.All(n => Finite(n) && n.sqrMagnitude > .9f && n.sqrMagnitude < 1.1f), "Nonfinite/invalid normal " + name);
                    int triangles = mesh.triangles.Length / 3; total += triangles;
                    Check(triangles > 0 && triangles < last, "LOD reduction " + name); last = triangles;
                    if (lod == 0)
                    {
                        float size = i < 5 ? mesh.bounds.size.z : i == 6 ? mesh.bounds.size.x : mesh.bounds.size.y;
                        Check(Mathf.Abs(size - MeshyWeaponsSwampCityBuilder.Lengths[i]) < .04f, "Scale " + name);
                    }
                }
                Check(total < 8000, "Triangle budget " + name);
                var material = AssetDatabase.LoadAssetAtPath<Material>(path + "/Surface.mat");
                Check(material != null && material.shader.name == "Universal Render Pipeline/Lit" && material.IsKeywordEnabled("_NORMALMAP"), "Material contract " + name);
                foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path + "/" + map + ".png");
                    Check(importer.sRGBTexture == (map == "BaseColor") && importer.maxTextureSize == 2048 && importer.mipmapEnabled, "Texture color/LOD " + name);
                    foreach (string platform in new[] { "Android", "iPhone" }) Check(importer.GetPlatformTextureSettings(platform).format == TextureImporterFormat.ASTC_6x6, "Mobile texture policy");
                }
            }
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                string saveBefore = JsonUtility.ToJson(GameSaveService.Current);
                foreach (var weapon in MeshyWeaponsSwampCityBuilder.Weapons)
                {
                    var unit = V104DomainChecks.Sample(weapon); string unitBefore = JsonUtility.ToJson(unit);
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try
                    {
                        var exact = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
                        var model = set.Find(weapon);
                        Check(exact.GetComponentsInChildren<MeshFilter>(true).All(f => model.lods.Contains(f.sharedMesh)), "Wrong exact priority " + weapon);
                        Check(exact.GetComponentsInChildren<MeshRenderer>(true).All(r => r.sharedMaterial == model.surface), "Material cloned " + weapon);
                        var socket = exact.GetComponentInParent<MeshyWeaponSocket>();
                        Check(socket != null && Vector3.Distance(socket.transform.position, exact.position) < .002f, "Physical origin not on hand");
                        int count = avatar.GetComponentsInChildren<Transform>(true).Length;
                        for (int n = 0; n < 100; n++) foreach (var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>()) binding.RefreshNow();
                        Check(count == avatar.GetComponentsInChildren<Transform>(true).Length, "Refresh grows objects");
                        Check(unitBefore == JsonUtility.ToJson(unit), "Unit changed");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    foreach (int fallback in new[] { 0, 1, 2 })
                    {
                        var emergency = V104DomainChecks.Sample(weapon); emergency.weaponBroken = fallback == 0; emergency.fightingUnarmed = fallback == 1; emergency.usingRustyWeapon = fallback == 2;
                        var old = ProceduralAvatarFactory.Build(emergency, null, 29);
                        try { Check(!old.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Meshy.")), "Emergency appearance overwritten"); }
                        finally { UnityEngine.Object.DestroyImmediate(old); }
                    }
                }
                foreach (var untouched in new[] { HeroWeapon.ShortSword, HeroWeapon.LongSword, HeroWeapon.Musket })
                    Check(MeshyWeaponsSwampCityPresentation.Weapon(untouched) == null && MeshyEquipmentRuinsPresentation.Weapon(untouched) != null, "V110 priority changed");
                Check(set.Find(HeroWeapon.RepeatingCrossbow) == null && set.Find(HeroWeapon.MorningStar) == null && set.Find(HeroWeapon.Staff) == null, "Exact mesh expanded to other types");
                MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = true;
                try
                {
                    Check(!MeshyWeaponPresentation.Supports(HeroWeapon.Crossbow) && !MeshyWeaponPresentation.Supports(HeroWeapon.Chakram), "Previous fallback lost");
                    Check(MeshyWeaponPresentation.Supports(HeroWeapon.Mace) && MeshyWeaponPresentation.Supports(HeroWeapon.Wand), "Previous family lost");
                }
                finally { MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = false; }
                var root = new GameObject("V114PureDecoration");
                try
                {
                    var obstacle = new TacticalObstacleState { kind = 1, width = 2, height = 3, depth = 2, x = 2, z = 4 };
                    string before = JsonUtility.ToJson(obstacle);
                    Check(MeshyWeaponsSwampCityPresentation.TryTree(BattlefieldType.Swamp, obstacle, root.transform, 29), "Swamp tree replacement missing");
                    Check(!MeshyWeaponsSwampCityPresentation.TryTree(BattlefieldType.Forest, obstacle, root.transform, 29), "Swamp tree leaked to forest");
                    foreach (var field in new[] { BattlefieldType.Swamp, BattlefieldType.BurningVillage })
                    {
                        var run = new MissionRun { battlefield = field, extractionZ = 8 }; string runBefore = JsonUtility.ToJson(run);
                        MeshyWeaponsSwampCityPresentation.BuildAmbient(run, root.transform, 29);
                        Check(runBefore == JsonUtility.ToJson(run), "Scene adapter changes run");
                    }
                    Check(root.GetComponentsInChildren<MeshySwampCityProp>(true).Length == 7, "Expected 1 obstacle + 4 swamp + 2 urban props");
                    Check(root.GetComponentsInChildren<Collider>(true).Length == 0 && root.GetComponentsInChildren<Light>(true).Length == 0, "Decoration adds physics/light");
                    Check(before == JsonUtility.ToJson(obstacle), "Obstacle changed");
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
                Check(saveBefore == JsonUtility.ToJson(GameSaveService.Current), "Campaign/RNG changed");
            }
            File.WriteAllText(folder + "/result.txt", "PASS " + checks + "\nPure visual fixtures, not GPU/device certification."); EditorApplication.Exit(0);
        }
        catch (Exception e) { File.WriteAllText(folder + "/result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
        finally { MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = false; }
    }
}
