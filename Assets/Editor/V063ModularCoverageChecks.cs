using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Replays real P17 worlds and gacha rolls in an isolated validation session.
/// Presentation is instantiated only to test the actual modular gate; no
/// campaign save or gameplay RNG is touched outside the disposable fixture.
/// </summary>
public static class V063ModularCoverageChecks
{
    const int WorldCount = 50;
    const int PullsPerTier = 20;
    const int ExpectedIdentityChecksum = 1738411824;

    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession)
            throw new InvalidOperationException("Use -infiniteGachaValidation; o save pessoal não pode ser amostrado.");
        try { Run(); EditorApplication.Exit(0); }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    static void Run()
    {
        int races = Enum.GetValues(typeof(HeroRace)).Length;
        var total = new int[3, races];
        var modular = new int[3, races];
        var mountedTotal = new int[3, races];
        var mountedModular = new int[3, races];
        bool previous = ModularCharacterFactory.UseLegacyForComparison;
        int checksum = 17;
        try
        {
            ModularCharacterFactory.UseLegacyForComparison = false;
            if (ModularCharacterFactory.Definition == null)
                throw new InvalidOperationException("Definição modular ausente; frações não são comparáveis.");
            using (var context = new SimulationContext())
            for (int world = 0; world < WorldCount; world++)
            {
                int seed = unchecked(630001 + world * 7919);
                GameSaveData save = V055DomainChecks.Fixture(seed);
                context.Use(save);
                for (int tier = 0; tier < 3; tier++)
                {
                    var heroes = context.Gacha.Pull(PullsPerTier, (SummonTier)tier);
                    if (heroes.Count != PullsPerTier)
                        throw new InvalidOperationException("Invocação de amostra incompleta: " + tier);
                    for (int i = 0; i < heroes.Count; i++)
                    {
                        HeroInstance hero = heroes[i];
                        int race = (int)hero.race;
                        if (race < 0 || race >= races)
                            throw new InvalidOperationException("Raça gerada fora do enum: " + race);
                        total[tier, race]++;
                        checksum = unchecked(checksum * 31 + hero.visualSeed + race * 7 + (int)hero.weapon);
                        GameObject avatar = null;
                        try
                        {
                            if (ModularCharacterFactory.TryBuild(hero, null, 0, out avatar))
                            {
                                VerifyModularAvatar(avatar, hero.race, false, hero.race + "/" + hero.weapon);
                                modular[tier, race]++;
                            }
                        }
                        finally { if (avatar != null) UnityEngine.Object.DestroyImmediate(avatar); }

                        // A fixed, synthetic mounted cohort tests the actual
                        // CombatUnit overload without pretending to measure
                        // the frequency of mounts in real missions.
                        if (i % 5 != 0) continue;
                        mountedTotal[tier, race]++;
                        var rider = new CombatUnit {
                            id = hero.instanceId, name = hero.displayName,
                            visualSeed = hero.visualSeed, gender = hero.gender,
                            race = hero.race, role = hero.role, starGrade = hero.starGrade,
                            weapon = hero.weapon, offHandWeapon = hero.offHandWeapon,
                            armor = hero.armor, mounted = true, mountType = "Cavalo de teste",
                            hp = 100, maxHp = 100
                        };
                        try
                        {
                            if (ModularCharacterFactory.TryBuild(rider, null, 0, out avatar))
                            {
                                VerifyModularAvatar(avatar, hero.race, true, "mounted/" + hero.race + "/" + hero.weapon);
                                mountedModular[tier, race]++;
                            }
                        }
                        finally { if (avatar != null) UnityEngine.Object.DestroyImmediate(avatar); }
                    }
                }
            }
        }
        finally { ModularCharacterFactory.UseLegacyForComparison = previous; }

        if (checksum != ExpectedIdentityChecksum)
            throw new InvalidOperationException("As invocações/identidades do golden master mudaram: " + checksum);

        var csv = new StringBuilder("tier,race,total,modular,primitives,modular_percent,mounted_synthetic,mounted_modular,mounted_primitives,mounted_modular_percent\n");
        for (int tier = 0; tier < 3; tier++)
        for (int race = 0; race < races; race++)
        {
            int count = total[tier, race], riders = mountedTotal[tier, race];
            csv.Append((SummonTier)tier).Append(',').Append((HeroRace)race).Append(',')
                .Append(count).Append(',').Append(modular[tier, race]).Append(',')
                .Append(count - modular[tier, race]).Append(',')
                .Append(count == 0 ? "0" : (100.0 * modular[tier, race] / count).ToString("F2", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
                .Append(riders).Append(',').Append(mountedModular[tier, race]).Append(',')
                .Append(riders - mountedModular[tier, race]).Append(',')
                .Append(riders == 0 ? "0" : (100.0 * mountedModular[tier, race] / riders).ToString("F2", System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
        }
        Directory.CreateDirectory("Docs/0.63.0");
        File.WriteAllText("Docs/0.63.0/modular-coverage-probe.csv", csv.ToString(), Encoding.UTF8);
        File.WriteAllText("Docs/0.63.0/modular-coverage-probe.txt",
            "P17 worlds=" + WorldCount + "; real pulls per tier/world=" + PullsPerTier +
            "; synthetic mounted sample=every fifth pull; identity checksum=" + checksum + "\n", Encoding.UTF8);
        WriteWeaponCoverage();
        int sampled = 0, ridersSampled = 0;
        for (int tier = 0; tier < 3; tier++)
        for (int race = 0; race < races; race++)
        {
            sampled += total[tier, race]; ridersSampled += mountedTotal[tier, race];
            if (modular[tier, race] != total[tier, race] || mountedModular[tier, race] != mountedTotal[tier, race])
                throw new InvalidOperationException("Cobertura modular incompleta: " + (SummonTier)tier + "/" + (HeroRace)race +
                    " a pe " + modular[tier, race] + "/" + total[tier, race] +
                    ", montado " + mountedModular[tier, race] + "/" + mountedTotal[tier, race]);
        }
        if (sampled != WorldCount * PullsPerTier * 3 || ridersSampled != WorldCount * PullsPerTier * 3 / 5)
            throw new InvalidOperationException("Amostra modular incompleta: " + sampled + "/" + ridersSampled);
        foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
            if (weapon != HeroWeapon.None && !ModularCharacterFactory.Supports(HeroRace.Human, weapon, HeroWeapon.None))
                throw new InvalidOperationException("Familia de arma sem modulo: " + weapon);
        Debug.Log("V063_MODULAR_COVERAGE_PASS worlds=" + WorldCount + " checksum=" + checksum);
    }

    static void WriteWeaponCoverage()
    {
        var csv = new StringBuilder("family,weapon,modular_human\n");
        foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
        {
            if (weapon == HeroWeapon.None) continue;
            csv.Append(EquipmentTaxonomyRules.Family(weapon)).Append(',')
                .Append(weapon).Append(',')
                .Append(ModularCharacterFactory.Supports(HeroRace.Human, weapon, HeroWeapon.None) ? "yes" : "no")
                .Append('\n');
        }
        File.WriteAllText("Docs/0.63.0/weapon-coverage-probe.csv", csv.ToString(), Encoding.UTF8);
    }

    static void VerifyModularAvatar(GameObject avatar, HeroRace race, bool mounted, string caseName)
    {
        var view = avatar == null ? null : avatar.GetComponent<ModularCharacterView>();
        if (view == null || view.IsMounted != mounted)
            throw new InvalidOperationException("TryBuild retornou avatar modular inválido: " + caseName);
        var renderers = avatar.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        int meshes = 0;
        bool raceDetail = race == HeroRace.Human;
        // Human riders use a dedicated guard mesh. Other races retain their
        // own rig/traits and receive the seated pose at runtime; requiring a
        // Human-only guard here would misclassify real mounted racial kits.
        bool riderDetail = !mounted || race != HeroRace.Human;
        string racePrefix = race + "";
        if (race == HeroRace.Dwarf) racePrefix = "DwarfHeadDetail_";
        else if (race == HeroRace.Fae) racePrefix = "FaeWings_";
        else if (race == HeroRace.Sylvan) racePrefix = "SylvanEars_";
        else if (race == HeroRace.Beastkin) racePrefix = "BeastkinTraits_";
        else if (race == HeroRace.Draconid) racePrefix = "DraconidTraits_";
        else if (race == HeroRace.Revenant) racePrefix = "RevenantTraits_";
        else if (race == HeroRace.Demonkin) racePrefix = "DemonkinTraits_";
        foreach (var renderer in renderers)
        {
            if (renderer.sharedMesh == null || renderer.sharedMesh.vertexCount <= 0 || !renderer.gameObject.activeInHierarchy) continue;
            meshes++;
            if (renderer.name.StartsWith(racePrefix, StringComparison.Ordinal)) raceDetail = true;
            if (renderer.name.StartsWith("RiderGuards_", StringComparison.Ordinal)) riderDetail = true;
        }
        if (meshes == 0)
            throw new InvalidOperationException("Kit sem malha deformável para " + caseName);
        if (!raceDetail || !riderDetail)
            throw new InvalidOperationException("Kit sem peça racial/montada ativa para " + caseName);
        if (mounted)
        {
            var mount = avatar.GetComponentInChildren<ModularMountVisual>(true);
            if (mount == null || mount.GetComponentInChildren<MeshFilter>(true) == null)
                throw new InvalidOperationException("Montaria sem FBX visível para " + caseName);
        }
    }
}
