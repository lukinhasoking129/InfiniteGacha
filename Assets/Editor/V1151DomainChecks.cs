using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V1151DomainChecks
{
    static int checks;
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        string folder = "Docs/0.115.1/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        Directory.CreateDirectory(folder); var axes = new StringBuilder(); checks = 0;
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                string campaign = JsonUtility.ToJson(GameSaveService.Current);
                foreach (var weapon in MeshyTenWeaponsBuilder.Weapons)
                    foreach (bool female in new[] { false, true })
                    {
                        var unit = V115DomainChecks.Sample(weapon);
                        unit.gender = female ? HeroGender.Feminino : HeroGender.Masculino;
                        string before = JsonUtility.ToJson(unit);
                        var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                        try
                        {
                            var view = avatar.GetComponent<ModularCharacterView>();
                            var visual = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
                            var filters = visual.GetComponentsInChildren<MeshFilter>(true);
                            Check(filters.Length == 3, "Missing LOD " + weapon);
                            MeshyWeaponPresentation.TryCreate(null, weapon, 29, out var freeBounds);
                            try
                            {
                                var reference = freeBounds.GetComponent<LODGroup>();
                                var held = visual.GetComponent<LODGroup>();
                                Check(Vector3.Distance(held.localReferencePoint, MeshyEquippedOrientation.Rotation(weapon) * reference.localReferencePoint) < .001f, "LOD envelope kept old center " + weapon);
                                Check(Mathf.Abs(held.size - reference.size) < .001f, "LOD envelope size changed " + weapon);
                            }
                            finally { UnityEngine.Object.DestroyImmediate(freeBounds); }
                            foreach (string motion in new[] { "Idle", "Walk", "Run", "Slash", "Guard", "Hit", "Death" })
                                for (int phase = 0; phase < 12; phase++)
                                {
                                    view.Sample(motion, phase * .06f);
                                    Check(Vector3.Distance(visual.position, visual.GetComponentInParent<MeshyWeaponSocket>().transform.position) < .002f, "Grip drift");
                                    foreach (var filter in filters)
                                    {
                                        Check(Vector3.Dot(filter.transform.forward, visual.forward) > .999f || weapon == HeroWeapon.Pistol, "Tip reversed " + weapon);
                                        Check(ReferenceEquals(filter.sharedMesh, MeshyTenWeaponsPresentation.Weapon(weapon).lods[Array.IndexOf(filters, filter)]), "LOD mesh replaced");
                                    }
                                }
                            view.Sample("Idle", .2f);
                            axes.AppendLine(weapon + "/" + female + " X=" + filters[0].transform.right.ToString("F4") + " Y=" + filters[0].transform.up.ToString("F4") + " Z=" + filters[0].transform.forward.ToString("F4") + " modelForward=" + view.Model.forward);
                            // Landmarks classified on the actual V115 source, not generic +Z/bounds:
                            // single-edged sources cut towards -X; shield decorated face is +Y.
                            if (weapon == HeroWeapon.Shield) Check(Vector3.Dot(filters[0].transform.up, view.Model.forward) > .9f, "Shield face points at bearer");
                            else if (MeshyEquippedOrientation.Rotation(weapon) != Quaternion.identity)
                                Check(Vector3.Dot(-filters[0].transform.right, Vector3.down) > .85f, "Cutting edge points up " + weapon);
                            // Explicitly protect the firearm's pre-existing geometry aim correction.
                            if (weapon == HeroWeapon.Pistol) Check(Vector3.Dot(filters[0].transform.up, visual.forward) > .999f, "Pistol aim correction lost");
                            foreach (var filter in filters)
                            {
                                var rotation = filter.transform.localRotation;
                                MeshyEquippedOrientation.Apply(visual.gameObject, weapon);
                                Check(Quaternion.Angle(rotation, filter.transform.localRotation) < .001f, "Repeated apply accumulates roll");
                            }
                            int nodes = avatar.GetComponentsInChildren<Transform>(true).Length;
                            for (int i = 0; i < 100; i++) foreach (var socket in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true)) socket.RefreshNow();
                            Check(nodes == avatar.GetComponentsInChildren<Transform>(true).Length, "Refresh duplicates visual");
                            Check(before == JsonUtility.ToJson(unit), "Presentation changes unit/RNG");
                        }
                        finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    }
                // Inspection is not a held pose: free item views and disabled exact-model fallbacks must not roll.
                foreach (bool female in new[] { false, true })
                {
                    var unit = V115DomainChecks.Sample(HeroWeapon.Sword); unit.offHandWeapon = HeroWeapon.Wakizashi;
                    unit.gender = female ? HeroGender.Feminino : HeroGender.Masculino;
                    var avatar = ProceduralAvatarFactory.Build(unit, null, 29);
                    try
                    {
                        avatar.GetComponent<ModularCharacterView>().Sample("Idle", .2f);
                        var visual = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy.Wakizashi");
                        Check(visual.GetComponentInParent<MeshyWeaponSocket>().name == "Socket.Hand.L", "Offhand fixture wrong socket");
                        foreach (var mesh in visual.GetComponentsInChildren<MeshFilter>(true))
                            Check(Vector3.Dot(-mesh.transform.right, Vector3.down) > .8f, "Offhand edge inverted by main-hand roll");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                }
                foreach (var weapon in new[] { HeroWeapon.Katana, HeroWeapon.Shield, HeroWeapon.Pistol })
                {
                    MeshyWeaponPresentation.TryCreate(null, weapon, 29, out var free);
                    try { Check(Quaternion.Angle(free.GetComponentInChildren<MeshFilter>().transform.localRotation, weapon == HeroWeapon.Pistol ? Quaternion.Euler(90, 0, 0) : Quaternion.identity) < .001f, "Free model changed"); }
                    finally { UnityEngine.Object.DestroyImmediate(free); }
                }
                MeshyTenWeaponsPresentation.UsePreviousForComparison = true;
                MeshyWeaponPresentation.TryCreate(null, HeroWeapon.Katana, 29, out var fallback);
                try
                {
                    MeshyEquippedOrientation.Apply(fallback, HeroWeapon.Katana);
                    Check(fallback.GetComponentsInChildren<MeshFilter>().All(f => f.transform.localRotation == Quaternion.identity), "Family fallback rolled");
                }
                finally { UnityEngine.Object.DestroyImmediate(fallback); MeshyTenWeaponsPresentation.UsePreviousForComparison = false; }
                Check(campaign == JsonUtility.ToJson(GameSaveService.Current) && GameSaveData.LatestVersion == 46, "Campaign/RNG/save format changed");
            }
            File.WriteAllText(folder + "/axes.txt", axes.ToString());
            File.WriteAllText(folder + "/result.txt", "PASS " + checks + "\nActual held models, 3 LODs, 2 anatomies, 7 movements/12 phases; grip/tip preservation, idempotence, pure state, firearm and fallback protection. Artistic orientation verified separately in real captures.");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { File.WriteAllText(folder + "/axes.txt", axes.ToString()); File.WriteAllText(folder + "/result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
