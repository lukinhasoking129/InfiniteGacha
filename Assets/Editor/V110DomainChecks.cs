using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Exact visuals, official sockets, fallback and pure decoration; not GPU/device evidence.</summary>
public static class V110DomainChecks
{
    static int checks;
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        string folder = "Docs/0.110.0/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            var set = MeshyEquipmentRuinsPresentation.Set;
            Check(set != null && set.weapons.Length == 3 && set.ruinsPillar != null, "Complete native import required");
            Check(MeshyWeaponPresentation.Set.models.Length == 6 && MeshyBiomePresentation.Set.models.Length == 8, "Previous set replaced/expanded");
            Check(GameSaveData.LatestVersion == 46, "Save format changed");
            for (int index = 0; index < 4; index++)
            {
                string name = MeshyEquipmentRuinsBuilder.Names[index];
                string root = MeshyEquipmentRuinsBuilder.Root + "/" + name;
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(root + "/" + name + ".prefab");
                Check(prefab != null && prefab.GetComponent<LODGroup>().GetLODs().Length == 3, "Missing native prefab/LODs " + name);
                Check(prefab.GetComponentsInChildren<Collider>(true).Length == 0 && prefab.GetComponentsInChildren<Camera>(true).Length == 0 && prefab.GetComponentsInChildren<Animator>(true).Length == 0, "Static asset adds simulation resources");
                int[] triangles = new int[3];
                for (int lod = 0; lod < 3; lod++)
                {
                    var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(root + "/" + name + "_LOD" + lod + ".asset");
                    Check(mesh != null && mesh.vertexCount > 0 && mesh.uv.Length == mesh.vertexCount && mesh.normals.Length == mesh.vertexCount && mesh.tangents.Length == mesh.vertexCount, "Incomplete geometry attributes");
                    Check(mesh.vertices.All(v => Finite(v.x) && Finite(v.y) && Finite(v.z)), "Invalid vertex");
                    Check(mesh.normals.All(n => Finite(n.x) && Finite(n.y) && Finite(n.z) && n.sqrMagnitude > .9f && n.sqrMagnitude < 1.1f), "Invalid normal");
                    triangles[lod] = mesh.triangles.Length / 3;
                    float length = index == 3 ? mesh.bounds.size.y : mesh.bounds.size.z;
                    Check(Mathf.Abs(length - MeshyEquipmentRuinsBuilder.Lengths[index]) < .04f, "Wrong native scale " + name);
                }
                Check(triangles[0] > triangles[1] && triangles[1] > triangles[2] && triangles.Sum() < 8000, "LOD budget/order");
                var material = AssetDatabase.LoadAssetAtPath<Material>(root + "/Surface.mat");
                Check(material != null && material.shader.name == "Universal Render Pipeline/Lit" && material.IsKeywordEnabled("_NORMALMAP"), "Wrong pipeline/normal material");
                foreach (string map in new[] { "BaseColor", "Normal", "MetallicSmoothness" })
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(root + "/" + map + ".png");
                    Check(importer != null && importer.maxTextureSize == 2048 && importer.mipmapEnabled && importer.sRGBTexture == (map == "BaseColor"), "Texture sampling/color contract " + map);
                    foreach (string platform in new[] { "Android", "iPhone" })
                        Check(importer.GetPlatformTextureSettings(platform).format == TextureImporterFormat.ASTC_6x6, "Mobile texture contract");
                }
            }
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                string saveBefore = JsonUtility.ToJson(GameSaveService.Current);
                foreach (var weapon in MeshyEquipmentRuinsBuilder.Weapons)
                {
                    var unit = V104DomainChecks.Sample(weapon); string unchanged = JsonUtility.ToJson(unit);
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try
                    {
                        var view = avatar.GetComponent<ModularCharacterView>();
                        var model = set.Find(weapon);
                        Check(view != null && model != null, "Official character path bypassed");
                        var visual = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
                        var socket = visual.GetComponentInParent<MeshyWeaponSocket>();
                        Check(socket != null && Vector3.Distance(socket.transform.position, visual.position) < .002f, "Physical grip drift");
                        Check(visual.GetComponentsInChildren<MeshFilter>().All(f => model.lods.Contains(f.sharedMesh)), "Exact source not used");
                        Check(visual.GetComponentsInChildren<MeshRenderer>().All(r => r.sharedMaterial == model.surface), "Wrong material/instance clone");
                        int count = avatar.GetComponentsInChildren<Transform>(true).Length;
                        for (int cycle = 0; cycle < 100; cycle++) foreach (var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>()) binding.RefreshNow();
                        Check(count == avatar.GetComponentsInChildren<Transform>(true).Length, "No-op refresh grows objects");
                        Check(unchanged == JsonUtility.ToJson(unit), "Presentation changed unit");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    var plain = new GameObject("PlainExactFixture");
                    try
                    {
                        Check(MeshyWeaponPresentation.TryCreate(plain.transform, weapon, 29, out var visual) && visual.transform.localScale == Vector3.one, "Family scale applied twice");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(plain); }
                }
                Check(MeshyEquipmentRuinsPresentation.Weapon(HeroWeapon.Sword) == null && MeshyEquipmentRuinsPresentation.Weapon(HeroWeapon.Katana) == null && MeshyEquipmentRuinsPresentation.Weapon(HeroWeapon.Rifle) == null && MeshyEquipmentRuinsPresentation.Weapon(HeroWeapon.Pistol) == null, "Exact model substituted for unrelated type");
                foreach (var weapon in MeshyEquipmentRuinsBuilder.Weapons)
                    foreach (int state in new[] { 0, 1, 2, 3 })
                    {
                        var unit = V104DomainChecks.Sample(weapon);
                        unit.usingRustyWeapon = state == 0; unit.weaponBroken = state == 1; unit.fightingUnarmed = state == 2; if (state == 3) unit.weapon = HeroWeapon.None;
                        var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                        try { Check(!avatar.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Meshy.")), "Emergency fallback overwritten"); }
                        finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    }
                MeshyEquipmentRuinsPresentation.UsePreviousForComparison = true;
                try
                {
                    Check(!MeshyWeaponPresentation.Supports(HeroWeapon.Musket), "Comparison fallback lost");
                    var plain = new GameObject("PreviousFixture");
                    try
                    {
                        Check(MeshyWeaponPresentation.TryCreate(plain.transform, HeroWeapon.ShortSword, 29, out var visual) && visual.GetComponentInChildren<MeshFilter>().sharedMesh == MeshyWeaponPresentation.Set.Find(HeroWeapon.Sword).lods[0], "Previous family unavailable");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(plain); }
                }
                finally { MeshyEquipmentRuinsPresentation.UsePreviousForComparison = false; }
                var props = new GameObject("RuinsPureFixture");
                try
                {
                    Check(MeshyEquipmentRuinsPresentation.TryPillar(props.transform, 29, Vector3.zero, Quaternion.Euler(0, 23, 0), new Vector3(1, 2, 1)), "Pillar missing");
                    Check(props.GetComponentsInChildren<Collider>(true).Length == 0 && props.GetComponentsInChildren<Camera>(true).Length == 0 && props.GetComponentsInChildren<MeshyRuinsPillar>().Length == 1, "Decoration adds physics/camera");
                    var other = new MissionRun { battlefield = BattlefieldType.Forest, extractionZ = 8 };
                    MeshyEquipmentRuinsPresentation.BuildOutskirts(other, props.transform, 29);
                    Check(props.GetComponentsInChildren<MeshyRuinsPillar>().Length == 1, "Pillar leaked into another biome");
                    Check(!MeshyEquipmentRuinsPresentation.TryPillar(props.transform, 29, Vector3.zero, Quaternion.identity, Vector3.zero), "Invalid footprint accepted");
                }
                finally { UnityEngine.Object.DestroyImmediate(props); }
                Check(saveBefore == JsonUtility.ToJson(GameSaveService.Current), "Campaign/RNG changed");
            }
            File.WriteAllText(folder + "/result.txt", "PASS " + checks + "\nExact type priority, previous/emergency fallback, scale/grip, PBR/LOD/imports, pure decoration. Not GPU/device certification.");
            Debug.Log("V110_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception error) { MeshyEquipmentRuinsPresentation.UsePreviousForComparison = false; File.WriteAllText(folder + "/result.txt", "FAIL " + checks + "\n" + error); Debug.LogException(error); EditorApplication.Exit(1); }
    }
    static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
}
