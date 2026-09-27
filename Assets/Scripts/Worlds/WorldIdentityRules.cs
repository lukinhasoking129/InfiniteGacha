using System;
using System.Collections.Generic;

/// Seed-only channel. No campaign RNG, Unity random, clock or presentation inputs.
public static class WorldIdentityRules
{
    public static bool IsGenerated(GameSaveData save) => save != null && save.worldIdentityVersion == 1 &&
        save.worldIdentity != null && save.worldIdentity.schemaVersion == 1 && !save.worldIdentity.legacy;
    public static int Hash(string text)
    { unchecked { int hash = 17; if (text != null) foreach (char c in text) hash = hash * 31 + c; return hash; } }

    public static WorldIdentity Generate(int seed)
    {
        WorldGenerationDocument data = WorldContent.Generation;
        var rng = new DeterministicRandom(unchecked(seed ^ 0x5717A11));
        WorldThemeDefinition theme = Weighted(data.themes, t => t.weight, rng);
        WorldDifficultyDefinition difficulty = Weighted(data.difficulties, d => d.weight, rng);
        var used = new HashSet<string>(StringComparer.Ordinal);
        Func<string> place = () => Unique(data.placePrefixes, data.placeSuffixes, rng, used);
        var world = new WorldIdentity {
            schemaVersion = 1, generatorVersion = data.generatorVersion, seed = seed,
            worldName = rng.Pick(data.worldPrefixes) + " " + rng.Pick(data.worldSuffixes),
            city = place(), bridge = place(), kingdom = place(), plaza = place(),
            pantheon = rng.Pick(data.pantheons), nobleTitle = rng.Pick(data.nobleTitles),
            themeId = theme.id, accentHex = theme.accentHex, difficulty = difficulty.tier,
            specialCadence = difficulty.specialCadence, healthPercent = difficulty.healthPercent,
            attackPercent = difficulty.attackPercent, countBonus = difficulty.countBonus,
            deathModifier = difficulty.deathModifier, races = (HeroRace[])theme.races.Clone(),
            biomeKeys = (string[])theme.biomeKeys.Clone(), factions = new WorldFaction[3] };
        used.Clear();
        for (int i = 0; i < world.factions.Length; i++) world.factions[i] = new WorldFaction {
            id = "faction-" + i, themeId = theme.id,
            name = Unique(data.factionPrefixes, data.factionSuffixes, rng, used) };
        world.cityArchetype = rng.Pick(data.cityArchetypes);
        world.kingdomArchetype = rng.Pick(data.kingdomArchetypes);
        return world;
    }
    static T Weighted<T>(T[] values, Func<T, int> weight, DeterministicRandom rng)
    {
        int total = 0; foreach (T value in values) total += weight(value);
        int roll = rng.Range(0, total);
        foreach (T value in values) { roll -= weight(value); if (roll < 0) return value; }
        throw new InvalidOperationException("Invalid world weights");
    }
    static string Unique(string[] prefixes, string[] suffixes, DeterministicRandom rng, HashSet<string> used)
    {
        int count = prefixes.Length * suffixes.Length, start = rng.Range(0, count);
        for (int i = 0; i < count; i++) {
            int index = (start + i) % count;
            string name = prefixes[index / suffixes.Length] + " " + suffixes[index % suffixes.Length];
            if (used.Add(name)) return name;
        }
        throw new InvalidOperationException("Insufficient unique world names");
    }
    public static void InitializeNew(GameSaveData save)
    {
        save.worldIdentityVersion = 1; save.worldIdentity = Generate(save.worldSeed);
        save.worldName = save.worldIdentity.worldName; save.worldDifficulty = save.worldIdentity.difficulty;
        save.worldThreat = save.worldIdentity.factions[0].name;
        save.waitingRoomName = save.worldIdentity.worldName;
        save.story = new StoryProgress { schemaVersion = 1 };
    }
    public static void Upgrade(GameSaveData save)
    {
        if (save.worldIdentityVersion != 0) return; // Never silently reroll a future schema.
        WorldIdentity identity = Generate(save.worldSeed);
        identity.legacy = true; identity.worldName = save.worldName; identity.difficulty = save.worldDifficulty;
        identity.healthPercent = WorldGenerationRules.EnemyHealthPercent(save);
        identity.attackPercent = WorldGenerationRules.EnemyAttackPercent(save);
        identity.countBonus = WorldGenerationRules.EnemyCountBonus(save);
        identity.deathModifier = WorldGenerationRules.DeathRiskModifier(save);
        identity.specialCadence = save.worldDifficulty >= WorldDifficulty.Hostile ? 5 : 10;
        identity.races = (HeroRace[])Enum.GetValues(typeof(HeroRace));
        save.worldIdentity = identity; save.worldIdentityVersion = 1;
        save.story = null; // JsonUtility creates absent inline objects; explicit version owns them.
    }
    public static void ResolveProcedural(GameSaveData save, HeroInstance hero)
    {
        if (!IsGenerated(save) || hero == null || !string.IsNullOrEmpty(hero.worldCultureId)) return;
        var rng = new DeterministicRandom(unchecked(save.worldSeed * 104729 ^ hero.visualSeed ^ Hash(hero.instanceId)));
        HeroRace race = HeroRace.Human;
        if (!hero.isTutorialHero) {
            var allowed = Array.FindAll(WorldContent.Generation.cultures, c => Array.IndexOf(save.worldIdentity.races,c.race) >= 0);
            race = Weighted(allowed,c => c.weight,rng).race;
        }
        var culture = WorldContent.Culture(race);
        hero.race = race; hero.raceVersion = WorldGenerationRules.CurrentProfileVersion;
        hero.worldCultureId = culture.id;
        hero.displayName = rng.Pick(culture.givenNames) + " " + rng.Pick(culture.familyNames);
        hero.origin = save.worldIdentity.kingdom + " • " + save.worldIdentity.worldName;
        hero.background = SourceText(save, "world.person.background", hero);
        hero.appearance = HeroIdentityRules.AppearanceFor(hero);
    }
    public static string RaceLabel(HeroInstance hero)
    {
        var culture = hero == null ? null : Array.Find(WorldContent.Generation.cultures, c => c.id == hero.worldCultureId);
        return culture == null ? WorldGenerationRules.RaceName(hero == null ? HeroRace.Human : hero.race) : GameText.GetSource(culture.raceNameKey);
    }
    public static void AvoidRepeatedName(HeroInstance hero, IList<HeroInstance> roster)
    {
        var culture = Array.Find(WorldContent.Generation.cultures,c => c.id == hero.worldCultureId);
        if (culture == null || !ContainsName(roster,hero.displayName)) return;
        int count = culture.givenNames.Length * culture.familyNames.Length;
        int start = (int)(unchecked((uint)hero.visualSeed) % (uint)count);
        for (int i=0;i<count;i++) {
            int n = (start+i)%count;
            string name = culture.givenNames[n/culture.familyNames.Length]+" "+culture.familyNames[n%culture.familyNames.Length];
            if (!ContainsName(roster,name)) { hero.displayName=name; return; }
        }
        // Bank exhaustion still keeps culture coherent; ids remain unique independently.
        hero.displayName += " " + roster.Count;
    }
    static bool ContainsName(IList<HeroInstance> roster,string name)
    { foreach(var other in roster) if(other != null && other.displayName == name) return true; return false; }
    public static string Text(GameSaveData save, string key, HeroInstance hero = null)
        => ResolveText(save,key,hero,false);
    public static string SourceText(GameSaveData save,string key,HeroInstance hero=null)
        => ResolveText(save,key,hero,true);
    static string ResolveText(GameSaveData save,string key,HeroInstance hero,bool source)
    {
        WorldIdentity world = save.worldIdentity;
        var arguments = new[] { GameText.Arg("world", world.worldName), GameText.Arg("city", world.city),
            GameText.Arg("bridge", world.bridge), GameText.Arg("kingdom", world.kingdom),
            GameText.Arg("pantheon", world.pantheon), GameText.Arg("faction", world.factions[0].name),
            GameText.Arg("hero", hero == null ? "" : hero.displayName),
            GameText.Arg("floor",hero == null ? save.highestTowerFloor : hero.deathFloor),
            GameText.Arg("plaza",world.plaza), GameText.Arg("title",world.nobleTitle),
            GameText.Arg("profession", hero == null ? "" : hero.profession) };
        return source ? GameText.GetSource(key,arguments) : GameText.Get(key,arguments);
    }
}
