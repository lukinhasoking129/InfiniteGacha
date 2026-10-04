using System;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class V075ContentValidation : IPreprocessBuildWithReport
{
    public int callbackOrder => 96;
    public void OnPreprocessBuild(BuildReport report) => Validate();
    public static void Validate()
    {
        var d = SummonCoherenceRules.Data;
        if (d.schemaVersion != 1 || d.generatorVersion != 1 || d.archetypes == null ||
            d.archetypes.Length != Enum.GetValues(typeof(HeroRole)).Length)
            throw new InvalidOperationException("Summon coherence schema/coverage");
        if (d.archetypes.Select(x => x.id).Distinct().Count() != d.archetypes.Length ||
            d.archetypes.Select(x => x.role).Distinct().Count() != d.archetypes.Length)
            throw new InvalidOperationException("Duplicate summon archetypes");
        foreach (var p in d.archetypes)
        {
            if (string.IsNullOrWhiteSpace(p.id) || !Enum.IsDefined(typeof(HeroRole), p.role) ||
                p.weapons == null || p.weapons.Length == 0 || p.weapons.Distinct().Count() != p.weapons.Length ||
                p.families == null || p.families.Length == 0 || p.families.Distinct().Count() != p.families.Length ||
                !Enum.IsDefined(typeof(HeroArmor), p.armor) || p.armor == HeroArmor.None ||
                p.attributeOrder == null || !p.attributeOrder.OrderBy(x => x).SequenceEqual(new[] {0,1,2,3}))
                throw new InvalidOperationException("Invalid summon archetype " + p.id);
            foreach (var w in p.weapons)
                if (!Enum.IsDefined(typeof(HeroWeapon), w) || w == HeroWeapon.None ||
                    !p.families.Contains(EquipmentTaxonomyRules.Family(w)))
                    throw new InvalidOperationException("Orphan/incompatible weapon " + p.id + "/" + w);
            foreach (var f in p.families)
                if (f == WeaponFamily.None || !Enum.IsDefined(typeof(WeaponFamily), f) ||
                    !p.weapons.Any(w => EquipmentTaxonomyRules.Family(w) == f))
                    throw new InvalidOperationException("Unrepresented family " + p.id + "/" + f);
        }
        var mage = d.archetypes.Single(x => x.role == (int)HeroRole.Arcanist);
        if (!mage.families.SequenceEqual(new[] {WeaponFamily.Staff}) ||
            d.archetypes.Where(x => x.role != (int)HeroRole.Arcanist).Any(x => x.families.Contains(WeaponFamily.Staff)))
            throw new InvalidOperationException("Magic/mundane families mixed");
        if (d.namedRoles == null || d.namedRoles.Select(x => x.roleId).Distinct().Count() != d.namedRoles.Length ||
            !d.namedRoles.Select(x => x.roleId).OrderBy(x => x).SequenceEqual(WorldContent.Named.roles.Select(x => x.id).OrderBy(x => x)))
            throw new InvalidOperationException("Named summon signature coverage");
        foreach (var n in d.namedRoles)
        {
            var role = WorldContent.Named.roles.Single(x => x.id == n.roleId);
            var p = d.archetypes.Single(x => x.role == (int)role.role);
            if (n.weapons == null || n.weapons.Length == 0 || n.weapons.Distinct().Count() != n.weapons.Length ||
                n.weapons.Any(w => !Enum.IsDefined(typeof(HeroWeapon),w) || !p.families.Contains(EquipmentTaxonomyRules.Family(w))))
                throw new InvalidOperationException("Invalid named summon weapon " + n.roleId);
        }
    }
}
