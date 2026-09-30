using System;
using System.Collections.Generic;

[Serializable] public sealed class FeatProgress
{
    public string id;
    public int count;
    public bool unlocked;
}

[Serializable] public sealed class CombatFeatCounter
{
    public string key;
    public int count;
}

[Serializable] public sealed class CombatFeatModifier
{
    public string effect;
    public string category;
    public int value;
}

[Serializable] public sealed class CombatFeatSnapshot
{
    public List<CombatFeatCounter> kills = new List<CombatFeatCounter>();
    public List<CombatFeatModifier> modifiers = new List<CombatFeatModifier>();
    public int criticalHits;
    public bool trainedHunter, trainedGatherer;
    public bool enteredNearDeath, bled;
}

[Serializable] public sealed class FeatCatalogDocument
{
    public int schemaVersion = 1;
    public FeatDefinition[] feats;
    public AwakeningDefinition[] awakenings;
}

[Serializable] public sealed class FeatDefinition
{
    public string id, name, scope, eventKey, effect, category, condition;
    public int target, value;
    // Optional intensity for permanent passives. Historical snapshots keep value.
    public int permanentValue;
}

[Serializable] public sealed class AwakeningDefinition
{
    public string id, name, trigger, rarity, effect, category, weaponFamily, description;
    public int chance, value, minStrength, minIntelligence, minWillpower;
}
