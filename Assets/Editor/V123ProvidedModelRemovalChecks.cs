using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>Checks retirement of supplied geometry without removing gameplay types or legacy art.</summary>
public static class V123ProvidedModelRemovalChecks
{
    static int checks;
    static void Check(bool condition, string reason)
    {
        checks++;
        if (!condition) throw new InvalidOperationException(reason);
    }

    public static void RunBatch()
    {
        const string output = "Docs/0.123.0/Domain";
        Directory.CreateDirectory(output);
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required.");
            int core = (int)typeof(GachaDomainChecks).GetMethod("RunAll", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            using (GameSaveService.OpenIsolatedValidationStore())
            {
                string before = JsonUtility.ToJson(GameSaveService.Current);
                int rng = GameSaveService.Current.randomState;
                Check(Resources.Load<MeshyWeaponSet>(MeshyWeaponSet.Resource) == null, "Supplied weapon set still present.");
                Check(Resources.Load<MeshyCreatureSet>(MeshyCreatureSet.Resource) == null, "Supplied creature set still present.");
                Check(Resources.Load<MeshyBiomeSet>(MeshyBiomeSet.Resource) == null, "Supplied biome set still present.");
                Check(Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource) == null, "Supplied environment still present.");
                Check(Resources.Load<MeshyEquipmentRuinsSet>(MeshyEquipmentRuinsSet.Resource) == null, "Supplied equipment/ruins still present.");
                Check(Resources.Load<MeshyWeaponsSwampCitySet>(MeshyWeaponsSwampCitySet.Resource) == null, "Supplied swamp/city set still present.");
                foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
                {
                    Check(!MeshyWeaponPresentation.IsExact(weapon), "Retired exact model: " + weapon);
                    Check(!MeshyWeaponPresentation.Supports(weapon), "Empty equipment preview offered: " + weapon);
                }
                var kit = Resources.Load<ModularCharacterDefinition>("VisualDefinitions/ManhwaSlice");
                Check(kit != null, "Legacy kit missing.");
                Check(string.IsNullOrEmpty(kit.defaultMaleBodyVariantId) && string.IsNullOrEmpty(kit.defaultFemaleBodyVariantId), "Retired body defaults remain.");
                Check(kit.bodyVariants == null || kit.bodyVariants.Length == 0, "Retired body contracts remain.");
                Check(kit.pieceMaterials == null || kit.pieceMaterials.Length == 0, "Retired material bindings remain.");
                foreach (bool female in new[] { false, true })
                {
                    var prefab = female ? kit.female : kit.male;
                    Check(prefab != null, "Legacy anatomy missing.");
                    Check(prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true).Any(r => r.sharedMesh != null), "Legacy anatomy has no skinned mesh.");
                    foreach (int shape in new[] { 0, 1, 2 })
                    {
                        var profile = CharacterVisualProfile.Create(90210, female ? HeroGender.Feminino : HeroGender.Masculino, HeroRole.Vanguard, 3);
                        profile.bodyShape = shape;
                        string identity = profile.Signature;
                        Check(!ModularHeroContractRules.TryBody(kit, prefab, profile, HeroRace.Human, false, out _, out _), "Retired body selected instead of legacy.");
                        Check(profile.Signature == identity, "Fallback changed generated identity.");
                    }
                }
                Check(before == JsonUtility.ToJson(GameSaveService.Current) && rng == GameSaveService.Current.randomState, "Removal checks changed campaign/RNG.");
            }
            File.WriteAllText(output + "/result.txt", "PASS removal checks=" + checks + "; core=" + core + ". Resource/fallback contract only; not screenshots, full historical suite, player build or device validation.");
            EditorApplication.Exit(0);
        }
        catch (Exception error)
        {
            File.WriteAllText(output + "/result.txt", "FAIL checks=" + checks + "\n" + error);
            Debug.LogException(error);
            EditorApplication.Exit(1);
        }
    }
}
