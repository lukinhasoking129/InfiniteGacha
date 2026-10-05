using System;
using System.Collections.Generic;

[Serializable] public sealed class WorldIdentity
{
    public int schemaVersion, generatorVersion, seed;
    public bool legacy;
    public string worldName, city, bridge, kingdom, plaza, pantheon, nobleTitle, themeId, accentHex, cityArchetype, kingdomArchetype;
    public WorldDifficulty difficulty;
    public int specialCadence, healthPercent, attackPercent, countBonus, deathModifier;
    // Absent in existing saves: those keep historical encounter tables.
    public int encounterVersion;
    public HeroRace[] races;
    public string[] biomeKeys;
    public WorldFaction[] factions;
}
[Serializable] public sealed class WorldFaction { public string id, name, themeId, creatureThemeId; }
[Serializable] public sealed class WorldGenerationDocument
{
    public int schemaVersion, generatorVersion;
    public string activeTrack;
    public string[] worldPrefixes, worldSuffixes, placePrefixes, placeSuffixes, factionPrefixes, factionSuffixes, pantheons, nobleTitles, cityArchetypes, kingdomArchetypes;
    public WorldThemeDefinition[] themes;
    public WorldDifficultyDefinition[] difficulties;
    public WorldCultureDefinition[] cultures;
}
[Serializable] public sealed class WorldThemeDefinition
{
    public string id, accentHex;
    public int weight;
    public HeroRace[] races;
    public string[] biomeKeys;
}
[Serializable] public sealed class WorldDifficultyDefinition
{
    public string id, nameKey;
    public WorldDifficulty tier;
    public int weight, specialCadence, healthPercent, attackPercent, countBonus, deathModifier;
}
[Serializable] public sealed class WorldCultureDefinition
{
    public string id, raceNameKey;
    public HeroRace race;
    public int weight;
    public string[] givenNames, familyNames;
}
[Serializable] public sealed class NamedHeroDefinition
{
    public string id, storyKey, classKey, visualSlot, voiceSlot, arcId;
    public int stars, strength, intelligence, resistance, agility;
    public HeroRole role;
    public HeroGender gender;
    public HeroTemperament personality;
}
[Serializable] public sealed class NamedHeroDocument
{
    public int schemaVersion, percentWithinRarity;
    public NamedHeroDefinition[] roles;
}
[Serializable] public sealed class StoryDocument
{
    public int schemaVersion;
    public StorySceneDefinition[] scenes;
    public WorldFloorStory[] floors;
}
[Serializable] public sealed class WorldFloorStory { public int floor; public string titleKey, summaryKey, clueKey; }
[Serializable] public sealed class StorySceneDefinition
{
    public string id, trigger, roleId, requiresScene;
    public int floor, minFloor, maxFloor;
    public string[] lineKeys;
    public StoryChoiceDefinition[] choices;
}
[Serializable] public sealed class StoryChoiceDefinition { public string id, textKey; public int trustDelta, approvalDelta; }
[Serializable] public sealed class StoryProgress
{
    public int schemaVersion;
    public string pendingScene, pendingHero, activeScene, activeHero;
    public int line;
    public float charactersPerSecond = 40;
    public List<string> completed = new List<string>();
    public List<StoryLogEntry> log = new List<StoryLogEntry>();
    public List<WorldMemorial> memorials = new List<WorldMemorial>();
}
[Serializable] public sealed class StoryLogEntry { public string sceneId, textKey, heroId, choiceId; public int floor; }
[Serializable] public sealed class WorldMemorial
{
    public string heroId, roleId, name, appearance, causeKey;
    public int floor, campaignDay, visualSeed;
}

public static class WorldContent
{
    static WorldGenerationDocument generation;
    static NamedHeroDocument named;
    static StoryDocument story;
    public static WorldGenerationDocument Generation => generation ?? (generation = ContentCatalogLoader.Load<WorldGenerationDocument>("Worlds/world-generation-v1", 1));
    public static NamedHeroDocument Named => named ?? (named = ContentCatalogLoader.Load<NamedHeroDocument>("Worlds/named-roles-v1", 1));
    public static StoryDocument Story => story ?? (story = ContentCatalogLoader.Load<StoryDocument>("Worlds/story-v1", 1));
    public static void Reload() { generation = null; named = null; story = null; }
    public static NamedHeroDefinition Role(string id) => Array.Find(Named.roles, r => r.id == id);
    public static StorySceneDefinition Scene(string id) => Array.Find(Story.scenes, s => s.id == id);
    public static WorldCultureDefinition Culture(HeroRace race) => Array.Find(Generation.cultures, c => c.race == race);
}
