using System;
using System.Collections.Generic;

[Serializable]
public sealed class TrainingEffectDocument
{
    public int schemaVersion = 1;
    public TrainingEffectPolicy[] focuses;
    public SkillTagTerms[] extraNameTags;
    public TrainingWeaponTag[] weaponTags;
    public TrainingWeaponTag[] standaloneTags;
}
[Serializable]
public sealed class TrainingEffectPolicy
{
    public string id;
    public int focus;
    public string[] primaryTags, allowedTags;
}
[Serializable]
public sealed class TrainingWeaponTag
{
    public string tag;
    public int[] families;
}

/// <summary>
/// Curriculum gate, not a new learning/roll system. Descriptions and profession
/// lineage are never evidence of the discipline exercised in a training session.
/// </summary>
public static class TrainingEffectRules
{
    public static readonly TrainingEffectDocument Data = ContentCatalogLoader.Load<TrainingEffectDocument>(
        "Content/v1/training-effects", 1);
    static readonly SkillTagTerms[] nameTags = ContentCatalogLoader.Load<SkillTagDocument>(
        "Content/v1/skill-tags", 1).entries;

    public static bool HasEquipment(HeroInstance hero) => hero != null &&
        (EquipmentTaxonomyRules.Family(hero.weapon) != WeaponFamily.None ||
         EquipmentTaxonomyRules.Family(hero.offHandWeapon) != WeaponFamily.None);

    public static HashSet<string> DisciplineTags(HeroSkillInstance skill)
    {
        var tags = new HashSet<string>(StringComparer.Ordinal);
        if (skill == null) return tags;
        if (skill.composition != null && skill.composition.version > 0)
        {
            if (skill.composition.tags != null) tags.UnionWith(skill.composition.tags);
            return tags;
        }
        AddName(tags, skill.displayName);
        if (skill.assimilatedAbilityNames != null)
            foreach (string name in skill.assimilatedAbilityNames) AddName(tags, name);
        return tags;
    }

    static void AddName(HashSet<string> tags, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        var local = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in nameTags) AddTerms(local, name, entry);
        foreach (var entry in Data.extraNameTags) AddTerms(local, name, entry);
        // "Armas de fogo" names a weapon, not an elemental fire spell.
        if (local.Contains("firearm")) local.Remove("fire");
        tags.UnionWith(local);
    }
    static void AddTerms(HashSet<string> tags, string name, SkillTagTerms entry)
    {
        foreach (string term in entry.terms)
            if (name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) { tags.Add(entry.tag); break; }
    }

    public static bool CanRefine(HeroInstance hero, TrainingFocus focus, HeroSkillInstance skill)
    {
        if (hero == null || skill == null || skill.resourceType == SkillResourceType.Mana) return false;
        var policy = Array.Find(Data.focuses, p => p.focus == (int)focus);
        if (policy == null) return false;
        var tags = DisciplineTags(skill);
        bool primary = false;
        foreach (string tag in tags)
        {
            if (Array.IndexOf(policy.allowedTags, tag) < 0) return false;
            if (Array.IndexOf(policy.primaryTags, tag) >= 0) primary = true;
            var requirement = Array.Find(Data.weaponTags, r => r.tag == tag);
            if (requirement != null && !Matches(hero, requirement.families)) return false;
        }
        if (!primary) return false;
        // Generic accuracy is practiced by a ranged weapon, not by jogging or
        // swinging an unrelated melee weapon. Generic dueling needs melee gear.
        if (focus == TrainingFocus.WeaponUse && !HasEquipment(hero)) return false;
        if (focus == TrainingFocus.WeaponUse && !HasWeaponTag(tags))
        {
            foreach (var standalone in Data.standaloneTags)
                if (tags.Contains(standalone.tag) && Matches(hero, standalone.families)) return true;
            return false;
        }
        return true;
    }

    static bool HasWeaponTag(HashSet<string> tags)
    {
        foreach (var entry in Data.weaponTags) if (tags.Contains(entry.tag)) return true;
        return false;
    }
    static bool Matches(HeroInstance hero, int[] families) =>
        Array.IndexOf(families, (int)EquipmentTaxonomyRules.Family(hero.weapon)) >= 0 ||
        Array.IndexOf(families, (int)EquipmentTaxonomyRules.Family(hero.offHandWeapon)) >= 0;

    public static bool TryCombine(HeroInstance hero, TrainingFocus focus, out string message)
    {
        HeroSkillRules.Ensure(hero);
        return SkillCombinationRules.TryCombineAll(hero, out message, skill => CanRefine(hero, focus, skill), DisciplineTags);
    }
}
