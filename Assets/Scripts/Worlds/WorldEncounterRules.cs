using System;

[Serializable] public sealed class WorldEncounterDocument
{
    public int schemaVersion;
    public WorldCreatureTheme[] creatures;
    public WorldBiomeEncounter[] biomes;
}
[Serializable] public sealed class WorldCreatureTheme
{
    public string id, labelKey;
    public WorldEnemyArchetype archetype;
    public int weight;
    public string[] worldThemes;
}
[Serializable] public sealed class WorldBiomeEncounter
{
    public BattlefieldType biome;
    public WorldEnemyArchetype[] visitors;
}

/// Versioned seed-only encounter identity. Never installed during load/migration.
/// Historical floor/run snapshots are authoritative, not regenerated from current data.
public static class WorldEncounterRules
{
    static WorldEncounterDocument data;
    public static WorldEncounterDocument Data => data ?? (data = ContentCatalogLoader.Load<WorldEncounterDocument>("Worlds/world-encounters-v1", 1));
    public static void Reload() => data = null;
    public static bool Enabled(GameSaveData save) => WorldIdentityRules.IsGenerated(save) && save.worldIdentity.encounterVersion == 1;
    public static WorldCreatureTheme Creature(string id) => Array.Find(Data.creatures, c => c.id == id);
    public static WorldCreatureTheme Creature(WorldEnemyArchetype archetype) => Array.Find(Data.creatures, c => c.archetype == archetype);

    public static void Initialize(WorldIdentity world)
    {
        var random = new DeterministicRandom(unchecked(world.seed ^ 0x086FAC7));
        foreach (WorldFaction faction in world.factions)
        {
            int total = 0;
            foreach (var creature in Data.creatures)
                if (Array.IndexOf(creature.worldThemes, world.themeId) >= 0) total += creature.weight;
            if (total <= 0) throw new InvalidOperationException("World theme has no encounter bank: " + world.themeId);
            int roll = random.Range(0, total);
            foreach (var creature in Data.creatures)
            {
                if (Array.IndexOf(creature.worldThemes, world.themeId) < 0) continue;
                roll -= creature.weight;
                if (roll < 0) { faction.creatureThemeId = creature.id; break; }
            }
        }
        world.encounterVersion = 1;
    }
    public static WorldEnemyArchetype Primary(WorldIdentity world) => Creature(world.factions[0].creatureThemeId).archetype;
    public static string Threat(WorldIdentity world) => world.encounterVersion == 1 ?
        Describe(world.factions[0].name, Primary(world)) : world.factions[0].name;
    static string Describe(string faction, WorldEnemyArchetype archetype, bool source = true) => source ? GameText.GetSource("world86.threat",
        GameText.Arg("faction", faction), GameText.Arg("creature", GameText.GetSource(Creature(archetype).labelKey))) : GameText.Get("world86.threat",
        GameText.Arg("faction", faction), GameText.Arg("creature", GameText.Get(Creature(archetype).labelKey)));
    public static string Profile(GameSaveData save) => Enabled(save) ?
        GameText.Get("world86.profile", GameText.Arg("threat", Describe(save.worldIdentity.factions[0].name, Primary(save.worldIdentity), false))) :
        GameText.Get("world86.legacy");
    public static string MissionThreat(MissionRun run) => Describe(run.encounterFactionName, run.enemyArchetype);

    // Two minor floors per decade, never barriers/milestones. The other eight
    // keep the world's primary threat, including later arcs.
    public static WorldEnemyArchetype ForFloor(WorldIdentity world, int floor, int seed, BattlefieldType biome)
    {
        var primary = Primary(world);
        int chapter = (Math.Max(1, floor) - 1) % 10 + 1;
        return chapter == 4 || chapter == 8 ? Visitor(primary, biome, seed) : primary;
    }
    static WorldEnemyArchetype Visitor(WorldEnemyArchetype primary, BattlefieldType biome, int seed)
    {
        var bank = Array.Find(Data.biomes, b => b.biome == biome);
        if (bank == null || bank.visitors == null || bank.visitors.Length == 0) return primary;
        var random = new DeterministicRandom(unchecked(seed ^ (int)biome * 104729 ^ 0x086B10));
        int start = random.Range(0, bank.visitors.Length);
        for (int i = 0; i < bank.visitors.Length; i++)
        {
            var candidate = bank.visitors[(start + i) % bank.visitors.Length];
            if (candidate != primary) return candidate;
        }
        return primary;
    }
    public static void ApplyFloor(GameSaveData save, TowerFloorRecord record)
    {
        if (!Enabled(save) || record.definitionVersion > 0) return;
        var world = save.worldIdentity;
        record.enemyArchetype = ForFloor(world, record.floor, record.seed, record.battlefield);
        record.encounterFactionName = record.enemyArchetype == Primary(world) ? world.factions[0].name : GameText.GetSource("world86.visitors");
        record.worldEncounterVersion = 1;
        // P17 already resolves the first arc. Later legacy flavor must not keep
        // claiming a fixed species after this fresh encounter was themed.
        if (record.floor > 10)
        {
            var args = new[] { GameText.Arg("world", world.worldName), GameText.Arg("faction", record.encounterFactionName),
                GameText.Arg("creature", GameText.GetSource(Creature(record.enemyArchetype).labelKey)), GameText.Arg("chapter", record.narrativeChapter) };
            record.narrativeTitle = GameText.GetSource("world86.arcTitle", args);
            record.narrativeSummary = GameText.GetSource("world86.arcSummary", args);
            record.storyClue = GameText.GetSource("world86.arcClue", args);
        }
    }
    public static void Bind(MissionRun run, TowerFloorRecord floor, GameSaveData save, bool towerMission)
    {
        if (towerMission)
        {
            if (floor == null || floor.worldEncounterVersion != 1) return;
            run.worldEncounterVersion = floor.worldEncounterVersion;
            run.encounterFactionName = floor.encounterFactionName;
        }
        else if (Enabled(save))
        {
            run.worldEncounterVersion = 1;
            run.encounterFactionName = save.worldIdentity.factions[0].name;
            run.enemyArchetype = Primary(save.worldIdentity);
        }
    }
    // Daily/weekly fauna remain optional/passive and rewards/date/AI do not change.
    // Four of each five guardians carry the world's creature theme, one the biome.
    public static void ApplyDungeon(GameSaveData save, MissionRun run)
    {
        if (!Enabled(save)) return;
        Bind(run, null, save, false);
        run.enemyFactionName = MissionThreat(run);
        run.enemyLeaderId = run.enemyFocusTargetId = null;
        if (run.enemies != null) for (int i = 0; i < run.enemies.Count; i++)
        {
            var enemy = run.enemies[i];
            var archetype = i % 5 == 4 ? Visitor(run.enemyArchetype, run.battlefield, unchecked(run.seed ^ i * 7919)) : run.enemyArchetype;
            enemy.enemyArchetype = archetype;
            enemy.race = WorldGenerationRules.EnemyRace(archetype);
            enemy.enemyVariant = EnemyVariant.Standard;
            enemy.name = WorldGenerationRules.BasicEnemyName(archetype, i);
            // A prior Tower spawn can leave a goblin mount/commander on fauna.
            enemy.mounted = enemy.trainedRider = enemy.enemyCommander = false;
            enemy.mountType = null;
        }
        run.knownInformation += "\n" + GameText.GetSource("world86.encounter", GameText.Arg("threat", run.enemyFactionName));
    }
}
