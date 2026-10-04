using System;
using UnityEngine;

// Frozen generator versions are part of content identity, not campaign RNG.
[Serializable] public sealed class CompositionDocument
{
    public int schemaVersion, generatorVersion;
    public PhoneticDialect[] dialects;
    public string[] vowels, familyParticles, worldTitles, worldQualifiers, factionOrders;
    public string[] personalGoals, personalMethods, personalReasons;
    public string[] personalContexts;
    public string[] relicMarks, relicMemories, relicPromises;
    public string[] eventSubjects, eventVerbs, eventManners, eventOutcomes;
    public string[] skillForms, skillCadences;
    public SkillEffectTag[] effectTags;
    public int[] intensities;
}
[Serializable] public sealed class PhoneticDialect
{
    public int race;
    public string[] onsets, endings;
}
[Serializable] public sealed class SkillEffectTag
{
    public string id, nameKey, group;
    public int attack, defense, focus;
    public float range, speed;
}
[Serializable] public sealed class ComposedSkillEffect
{
    public int version, intensity, form, cadence, attack, defense, focus;
    public float range, speed, intervalMultiplier = 1;
    public string[] tags;
}
[Serializable] public sealed class ComposedPersonality
{
    public int version;
    public string goal, method, reason, goalMethod, goalReason, habit, fear, habitContext, habitMethod, fearContext, fearMethod;
}
public static class CompositionContent
{
    static CompositionDocument data;
    public static CompositionDocument Data => data ?? (data = ContentCatalogLoader.Load<CompositionDocument>("Content/v1/composition", 1));
    public static string Text(string key, bool source = true, params TextArgument[] args)
        => source ? GameText.GetSource("compose74." + key, args) : GameText.Get("compose74." + key, args);
}
