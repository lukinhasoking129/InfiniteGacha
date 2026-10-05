using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class V078TrainingContentGate : IPreprocessBuildWithReport
{
    public int callbackOrder => 97;
    public void OnPreprocessBuild(BuildReport report) => Validate(TrainingEffectRules.Data);
    public static void Validate(TrainingEffectDocument data)
    {
        if (data == null || data.schemaVersion != 1 || data.focuses == null ||
            data.weaponTags == null || data.extraNameTags == null || data.standaloneTags == null) Fail("Schema/required banks");
        var known = new HashSet<string>(ContentCatalogLoader.Load<SkillTagDocument>("Content/v1/skill-tags", 1).entries.Select(e => e.tag));
        var aliases = new HashSet<string>();
        foreach (var entry in data.extraNameTags)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.tag) || !aliases.Add(entry.tag) ||
                entry.terms == null || entry.terms.Length == 0 || entry.terms.Any(string.IsNullOrWhiteSpace) ||
                entry.terms.Distinct(StringComparer.OrdinalIgnoreCase).Count() != entry.terms.Length) Fail("Invalid name alias");
            known.Add(entry.tag);
        }
        var focuses = new HashSet<int>(); var ids = new HashSet<string>();
        foreach (var policy in data.focuses)
        {
            if (policy == null || !Enum.IsDefined(typeof(TrainingFocus), policy.focus) ||
                !focuses.Add(policy.focus) || string.IsNullOrWhiteSpace(policy.id) || !ids.Add(policy.id) ||
                policy.allowedTags == null || policy.primaryTags == null) Fail("Duplicate/orphan focus");
            if (policy.allowedTags.Distinct().Count() != policy.allowedTags.Length ||
                policy.primaryTags.Distinct().Count() != policy.primaryTags.Length ||
                policy.allowedTags.Any(t => !known.Contains(t)) ||
                policy.primaryTags.Any(t => !policy.allowedTags.Contains(t))) Fail("Invalid curriculum tags");
        }
        if (focuses.Count != Enum.GetValues(typeof(TrainingFocus)).Length) Fail("Missing training focus");
        var weaponTags = new HashSet<string>();
        foreach (var requirement in data.weaponTags.Concat(data.standaloneTags))
            if (requirement == null || !weaponTags.Add(requirement.tag) || !known.Contains(requirement.tag) ||
                requirement.families == null || requirement.families.Length == 0 ||
                requirement.families.Distinct().Count() != requirement.families.Length ||
                requirement.families.Any(f => f == 0 || !Enum.IsDefined(typeof(WeaponFamily), f))) Fail("Invalid weapon taxonomy reference");
        foreach (WeaponFamily family in Enum.GetValues(typeof(WeaponFamily)))
            if (family != WeaponFamily.None && !data.weaponTags.Any(t => t.families.Contains((int)family))) Fail("Uncovered weapon family " + family);
    }
    static void Fail(string reason) => throw new InvalidOperationException("Training content: " + reason);
}
