using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V1041DomainChecks
{
    static int checks;
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        string folder = "Docs/0.104.1/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            Check(MeshyWeaponPresentation.Set != null && MeshyWeaponPresentation.Set.models.Length == 6, "Canonical set must remain six");
            var mapping = new StringBuilder("Weapon,Family,Model,ScaleX,ScaleY,ScaleZ\n");
            int supported = 0, fallback = 0;
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                string saveBefore = JsonUtility.ToJson(GameSaveService.Current);
                foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
                {
                    var family = EquipmentTaxonomyRules.Family(weapon);
                    bool familyExpected = family == WeaponFamily.Sword || family == WeaponFamily.Dagger || family == WeaponFamily.Axe ||
                        family == WeaponFamily.Polearm || family == WeaponFamily.Impact || family == WeaponFamily.Staff;
                    var exact = MeshyTenWeaponsPresentation.Weapon(weapon) ?? MeshyWeaponsSwampCityPresentation.Weapon(weapon) ?? MeshyEquipmentRuinsPresentation.Weapon(weapon);
                    bool expected = familyExpected || exact != null;
                    bool resolved = MeshyWeaponFamilyProfile.TryResolve(weapon, out var profile);
                    Vector3 displayScale = exact != null ? Vector3.one : resolved ? profile.scale : Vector3.one;
                    Check(resolved == familyExpected && MeshyWeaponPresentation.Supports(weapon) == expected, "Family/exact model mismatch " + weapon);
                    mapping.Append(weapon).Append(',').Append(family).Append(',').Append(exact != null ? weapon.ToString() : resolved ? profile.model.ToString() : "Legacy").Append(',');
                    mapping.AppendLine(string.Join(",", displayScale.x.ToString(CultureInfo.InvariantCulture), displayScale.y.ToString(CultureInfo.InvariantCulture), displayScale.z.ToString(CultureInfo.InvariantCulture)));
                    if (expected)
                    {
                        supported++;
                        Check(displayScale.x > 0 && displayScale.y > 0 && displayScale.z >= .38f && displayScale.z <= 1.45f, "Unbounded scale " + weapon);
                        Check(exact != null ? exact.weapon == weapon : EquipmentTaxonomyRules.Family(profile.model) == family, "Cross-family substitute " + weapon);
                        var node = new GameObject("Fixture");
                        try
                        {
                            Check(MeshyWeaponPresentation.TryCreate(node.transform, weapon, 29, out var visual), "Visual missing " + weapon);
                            var source = exact ?? MeshyWeaponPresentation.Set.Find(profile.model);
                            Check(visual.name == "Meshy." + weapon && visual.transform.localScale == displayScale, "Identity/scale lost " + weapon);
                            var filters = visual.GetComponentsInChildren<MeshFilter>();
                            Check(filters.Length == 3 && visual.GetComponent<LODGroup>().GetLODs().Length == 3, "LOD count " + weapon);
                            for (int i = 0; i < 3; i++)
                                Check(filters[i].sharedMesh == source.lods[i] && filters[i].GetComponent<MeshRenderer>().sharedMaterial == source.surface, "Cloned/wrong shared resource " + weapon);
                        }
                        finally { UnityEngine.Object.DestroyImmediate(node); }
                    }
                    else fallback++;
                    var unit = V104DomainChecks.Sample(weapon); string before = JsonUtility.ToJson(unit);
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try
                    {
                        var natives = avatar.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("Meshy.")).ToArray();
                        Check(natives.Length == (expected ? 1 : 0), "Avatar coverage " + weapon);
                        foreach (var native in natives)
                        {
                            var socket = native.GetComponentInParent<MeshyWeaponSocket>();
                            Check(Vector3.Distance(native.position, socket.transform.position) < .002f, "Grip moved " + weapon);
                            Check(Vector3.Dot(native.forward, native.parent.forward) > .999f, "Authored axis lost " + weapon);
                            // Preserve the existing character/rig world normalization; only
                            // cancel the replaced Equipped node's scale, not its ancestors.
                            float expectedLength = native.parent.parent.TransformVector(native.parent.localRotation * Vector3.forward).magnitude * displayScale.z;
                            Check(Mathf.Abs(native.TransformVector(Vector3.forward).magnitude - expectedLength) < .005f, "Parent scale erased profile " + weapon);
                        }
                        Check(avatar.GetComponentsInChildren<Camera>(true).Length == 0 && avatar.GetComponentsInChildren<Collider>(true).Length == 0, "Presentation changes physics/cameras");
                        Check(before == JsonUtility.ToJson(unit), "Presentation mutates unit " + weapon);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                }
                bool extraMusket = MeshyEquipmentRuinsPresentation.Weapon(HeroWeapon.Musket) != null;
                int extraExact = new[] { HeroWeapon.Crossbow, HeroWeapon.Chakram }.Count(w => MeshyWeaponsSwampCityPresentation.Weapon(w) != null);
                extraExact += new[] { HeroWeapon.Shield, HeroWeapon.Pistol }.Count(w => MeshyTenWeaponsPresentation.Weapon(w) != null);
                Check(supported == (extraMusket ? 44 : 43) + extraExact && fallback == (extraMusket ? 13 : 14) - extraExact, "Unexpected taxonomy coverage");
                foreach (int condition in new[] { 0, 1, 2, 3 })
                {
                    var unit = V104DomainChecks.Sample(HeroWeapon.Falchion);
                    unit.usingRustyWeapon = condition == 0; unit.weaponBroken = condition == 1;
                    unit.fightingUnarmed = condition == 2; if (condition == 3) unit.weapon = HeroWeapon.None;
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try { Check(!avatar.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Meshy.")), "Emergency fallback replaced"); }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                }
                Check(saveBefore == JsonUtility.ToJson(GameSaveService.Current), "Campaign/RNG mutated");
                Check(GameSaveData.LatestVersion == 46, "Save format changed");
            }
            File.WriteAllText(folder + "/family-map.csv", mapping.ToString());
            PlayerSettings.bundleVersion = GachaUI.UiVersion;
            File.WriteAllText(folder + "/result.txt", "PASS " + checks + "\n43 family visuals plus optional admitted exact musket; shared LOD/PBR, grip/axis/scale; pure presentation. No GPU/device certification.");
            Debug.Log("[V1041 Domain] PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e)
        { File.WriteAllText(folder + "/result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
