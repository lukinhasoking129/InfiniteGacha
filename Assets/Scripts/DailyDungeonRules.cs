using System;
using System.Collections.Generic;

/// <summary>
/// One deterministic gathering dungeon per campaign day. It can be repeated;
/// its biome, material and rank change only when the day changes.
/// </summary>
public static class DailyDungeonRules
{
    public static bool IsGathering(MissionRun run) => run != null && (run.isDailyDungeon || run.isExplorationDungeon);
    // Only the daily gathering dungeon has an always-open return portal.
    // Exploration dungeons are hostile one-time missions and lock the party in.
    public static bool AllowsVoluntaryExit(MissionRun run) => run != null && run.isDailyDungeon;

    public static void Configure(MissionRun run, GameSaveData save)
    {
        if (run == null || save == null) return;
        var random = new DeterministicRandom(unchecked(save.worldSeed ^ save.campaignDay * 982451653 ^ 0x0DA11E5));
        run.isDailyMission = false;
        run.isDailyDungeon = true;
        run.isExplorationDungeon = false;
        run.towerMode = false;
        run.openWorld = true;
        run.openWorldVersion = TowerRules.CurrentOpenWorldVersion;
        run.objectiveStage = 0;
        run.objectiveStageCount = 1;
        run.currentDepth = 1;
        run.currentRoomType = TowerRoomType.Treasure;
        run.mapHalfWidth = 30f;
        run.mapHalfDepth = 22f;
        run.extractionX = -25f;
        run.extractionZ = -18f;
        // Day-to-day selection deliberately advances through a coprime step.
        // It is still world-specific, but cannot accidentally repeat tomorrow.
        run.dailyDungeonType = TypeForDay(save);
        run.dailyDungeonDifficulty = DifficultyForDay(save);
        run.dailyMaterialKind = MaterialForDay(save);
        run.dailyMaterialRank = RankedMaterialRules.FixedRank(run.dailyMaterialKind);
        int rank = (int)run.dailyMaterialRank;
        int difficulty = (int)run.dailyDungeonDifficulty;
        run.dailyMaterialTarget = Math.Min(20, 6 + difficulty * 2 + random.Range(0, 3));
        run.dailyMaterialDelivered = 0;
        run.objectiveType = MissionObjectiveType.Gathering;
        run.objectiveInitialized = true;
        run.objectiveProgress = 0;
        run.objectiveTarget = run.dailyMaterialTarget;
        run.objectiveElapsed = 0;
        run.phase = MissionPhase.Active;
        run.briefingAcknowledged = false;
        run.missionConditionRevealed = true;
        run.enemyBehaviorRevealed = difficulty <= 1;
        run.battlefield = BattlefieldFor(run.dailyDungeonType, random);
        run.weather = (MissionWeather)random.Range(0, 5);
        run.timeOfDay = (MissionTimeOfDay)random.Range(0, 4);
        run.missionMapName = DungeonName(run.dailyDungeonType, run.dailyDungeonDifficulty);
        run.enemyFactionName = "Fauna territorial";
        run.primaryObjectiveText = "Colete " + run.dailyMaterialTarget + " depósitos de " + MaterialText(run) + " e entregue-os no Portal do Mestre.";
        run.optionalObjectiveText = "Caçar fauna é opcional; animais só guardam parte dos depósitos e podem revidar.";
        run.failureConditionText = "Toda a equipe morrer. A saída voluntária permanece disponível nesta dungeon.";
        run.rewardPreviewText = MaterialText(run) + ", pouco ouro e gemas (4 na primeira conclusão do dia; 1 nas repetições).";
        run.knownInformation = run.missionMapName + " • " + MissionClimateRules.Name(run) + " • MATERIAL DO DIA: " + MaterialText(run) +
            "\nOBJETIVO • " + run.primaryObjectiveText + "\nPORTAL • aberto na entrada; leve cada carga de volta até ele.";
        run.discoveredInformation = "FAUNA • " + (difficulty >= 2 ? "materiais raros atraíram criaturas mais fortes" : "presença baixa; confronto não é obrigatório");
        run.lastEvent = CampaignEventText.Source("dailyOpen");
        run.dailyResources = new List<DailyResourceState>();
        for (int i = 0; i < run.dailyMaterialTarget; i++)
        {
            float x = random.Range(-210, 271) / 10f;
            float z = random.Range(-160, 191) / 10f;
            if (x < -18f && z < -10f) x += 12f;
            run.dailyResources.Add(new DailyResourceState { x = x, z = z });
        }
        int faunaCount = difficulty <= 0 ? random.Range(0, 2) : Math.Min(7, 1 + difficulty);
        if (run.enemies == null) run.enemies = new List<CombatUnit>();
        while (run.enemies.Count > faunaCount) run.enemies.RemoveAt(run.enemies.Count - 1);
        for (int i = 0; i < run.enemies.Count; i++)
        {
            CombatUnit fauna = run.enemies[i];
            fauna.name = difficulty >= 3 ? "Guardião de " + RankedMaterialRules.DisplayName(run.dailyMaterialKind) : "Fauna territorial " + (i + 1);
            fauna.enemyArchetype = run.dailyDungeonType == DailyDungeonType.Forests ? WorldEnemyArchetype.Wolves :
                run.dailyDungeonType == DailyDungeonType.Mines ? WorldEnemyArchetype.GiantInsects : WorldEnemyArchetype.FungalCreatures;
            fauna.hp = fauna.maxHp = Math.Max(20, 24 + difficulty * 34 + rank * 8);
            fauna.attack = Math.Max(4, 5 + difficulty * 6 + rank * 2);
            fauna.defense = difficulty * 3 + rank;
            DailyResourceState guarded = run.dailyResources[(i * 3 + 1) % run.dailyResources.Count];
            fauna.x = guarded.x + 1.5f;
            fauna.z = guarded.z + 1.2f;
        }
        WorldEncounterRules.ApplyDungeon(save, run);
        for (int i = 0; i < run.heroes.Count; i++)
        {
            run.heroes[i].x = run.extractionX + (i % 3) * 1.4f;
            run.heroes[i].z = run.extractionZ + (i / 3) * 1.4f;
            run.heroes[i].dailyMaterialCarry = 0;
        }
    }

    public static DailyDungeonType TypeForDay(GameSaveData save)
    {
        int count = Enum.GetValues(typeof(DailyDungeonType)).Length;
        int seed = save == null ? 0 : save.worldSeed;
        int day = save == null ? 1 : Math.Max(1, save.campaignDay);
        return (DailyDungeonType)PositiveMod(seed + day * 3, count);
    }

    public static RankedMaterialKind MaterialForDay(GameSaveData save)
    {
        DailyDungeonDifficulty difficulty = DifficultyForDay(save);
        int maximum = difficulty == DailyDungeonDifficulty.Easy ? (int)EquipmentRank.E :
            difficulty == DailyDungeonDifficulty.Normal ? (int)EquipmentRank.C :
            difficulty == DailyDungeonDifficulty.Hard ? (int)EquipmentRank.B :
            difficulty == DailyDungeonDifficulty.Extreme ? (int)EquipmentRank.S : (int)EquipmentRank.Z;
        int minimum = difficulty == DailyDungeonDifficulty.Easy ? 0 : Math.Max(0, maximum - 1);
        var candidates = new List<RankedMaterialKind>();
        foreach (RankedMaterialKind kind in Enum.GetValues(typeof(RankedMaterialKind)))
        {
            if ((int)kind >= 21) continue; // New treasures must never alter historical daily tables.
            if (kind == RankedMaterialKind.RawMeat) continue;
            int rank = (int)RankedMaterialRules.FixedRank(kind);
            if (rank >= minimum && rank <= maximum) candidates.Add(kind);
        }
        if (candidates.Count == 0) candidates.Add(RankedMaterialKind.Wood);
        int seed = save == null ? 0 : save.worldSeed / 7;
        int day = save == null ? 1 : Math.Max(1, save.campaignDay);
        return candidates[PositiveMod(seed + day * 2, candidates.Count)];
    }

    public static DailyDungeonDifficulty DifficultyForDay(GameSaveData save)
    {
        int floor = save == null ? 5 : Math.Max(5, save.highestTowerFloor);
        int maximum = floor >= 80 ? 4 : floor >= 50 ? 3 : floor >= 25 ? 2 : 1;
        int seed = save == null ? 0 : save.worldSeed / 13;
        int day = save == null ? 1 : Math.Max(1, save.campaignDay);
        return (DailyDungeonDifficulty)PositiveMod(seed + day * 7, maximum + 1);
    }

    /// Preserve an in-progress collection when an older checkpoint is loaded.
    public static void UpgradeActive(MissionRun run)
    {
        if (run == null) return;
        if (!run.isExplorationDungeon) run.isDailyDungeon = true;
        if (run.heroes == null) run.heroes = new List<CombatUnit>();
        if (run.enemies == null) run.enemies = new List<CombatUnit>();
        if (run.nodes == null) run.nodes = new List<TowerNode>();
        if (run.journeyLog == null) run.journeyLog = new List<string>();
        if (run.tacticalObstacles == null) run.tacticalObstacles = new List<TacticalObstacleState>();
        if (run.dailyResources == null) run.dailyResources = new List<DailyResourceState>();
        run.towerMode = false;
        run.openWorld = true;
        run.objectiveType = MissionObjectiveType.Gathering;
        run.dailyMaterialTarget = Math.Max(1, run.dailyMaterialTarget);
        run.objectiveTarget = run.dailyMaterialTarget;
        run.objectiveProgress = Math.Max(run.objectiveProgress, run.dailyMaterialDelivered);
    }

    public static DailyResourceState NearestAvailable(MissionRun run, CombatUnit unit)
    {
        if (run == null || unit == null || run.dailyResources == null) return null;
        DailyResourceState best = null;
        float bestDistance = float.MaxValue;
        foreach (DailyResourceState resource in run.dailyResources)
        {
            if (resource == null || resource.collected) continue;
            float dx = resource.x - unit.x, dz = resource.z - unit.z;
            float distance = dx * dx + dz * dz;
            if (distance < bestDistance) { bestDistance = distance; best = resource; }
        }
        return best;
    }

    public static bool ProcessCollection(MissionRun run)
    {
        if (!IsGathering(run) || run.phase != MissionPhase.Active) return false;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            if (hero.dailyMaterialCarry <= 0)
            {
                DailyResourceState resource = NearestAvailable(run, hero);
                if (resource != null && Distance(hero.x, hero.z, resource.x, resource.z) <= 1.05f)
                {
                    resource.collected = true;
                    hero.dailyMaterialCarry = 1;
                    hero.gatheringActions++;
                    if (hero.feat != null && hero.feat.trainedGatherer && hero.gatheringActions % 3 == 0)
                        hero.dailyMaterialCarry++;
                    run.lastEvent = CampaignEventText.Source("gather", null, null, GameText.Arg("hero", hero.name), GameText.Arg("material", MaterialText(run)));
                }
            }
            else if (Distance(hero.x, hero.z, run.extractionX, run.extractionZ) <= 1.8f)
            {
                run.dailyMaterialDelivered += hero.dailyMaterialCarry;
                hero.dailyMaterialCarry = 0;
                run.objectiveProgress = run.dailyMaterialDelivered;
                run.materialsCollected = run.dailyMaterialDelivered;
                run.lastEvent = CampaignEventText.Source("deliver", null, null, GameText.Arg("hero", hero.name), GameText.Arg("current", run.dailyMaterialDelivered), GameText.Arg("target", run.dailyMaterialTarget));
            }
        }
        if (run.dailyMaterialDelivered < run.dailyMaterialTarget) return false;
        if (run.isExplorationDungeon && run.enemies != null && run.enemies.Exists(enemy => enemy != null && enemy.hp > 0))
        {
            run.lastEvent = CampaignEventText.Source("guardians");
            return false;
        }
        run.phase = MissionPhase.Victory;
        run.lastEvent = CampaignEventText.Source("gatherWin", null, null, GameText.Arg("count", run.dailyMaterialDelivered), GameText.Arg("material", MaterialText(run)));
        return true;
    }

    public static string DungeonName(DailyDungeonType type)
    {
        switch (type)
        {
            case DailyDungeonType.Mines: return "MINAS DIÁRIAS";
            case DailyDungeonType.Forests: return "FLORESTAS DIÁRIAS";
            case DailyDungeonType.Highlands: return "PLANALTOS DIÁRIOS";
            case DailyDungeonType.Mixed: return "DUNGEON MISTA";
            default: return "DUNGEON ALEATÓRIA";
        }
    }

    public static string DungeonName(DailyDungeonType type, DailyDungeonDifficulty difficulty)
    {
        return DungeonName(type) + " (" + DifficultyName(difficulty) + ")";
    }

    public static string DifficultyName(DailyDungeonDifficulty difficulty)
    {
        switch (difficulty)
        {
            case DailyDungeonDifficulty.Easy: return "FÁCIL";
            case DailyDungeonDifficulty.Normal: return "NORMAL";
            case DailyDungeonDifficulty.Hard: return "DIFÍCIL";
            case DailyDungeonDifficulty.Extreme: return "EXTREMA";
            default: return "INFERNAL";
        }
    }

    public static string MaterialText(MissionRun run) => run == null ? "material desconhecido" :
        RankedMaterialRules.MaterialLabel(run.dailyMaterialKind);

    static BattlefieldType BattlefieldFor(DailyDungeonType type, DeterministicRandom random)
    {
        switch (type)
        {
            case DailyDungeonType.Mines: return BattlefieldType.Cavern;
            case DailyDungeonType.Forests: return BattlefieldType.Forest;
            case DailyDungeonType.Highlands: return BattlefieldType.OpenPlains;
            case DailyDungeonType.Mixed: return random.Range(0, 2) == 0 ? BattlefieldType.Ruins : BattlefieldType.Swamp;
            default: return (BattlefieldType)random.Range(0, Enum.GetValues(typeof(BattlefieldType)).Length);
        }
    }

    static float Distance(float ax, float az, float bx, float bz)
    {
        float dx = ax - bx, dz = az - bz;
        return (float)Math.Sqrt(dx * dx + dz * dz);
    }

    static int PositiveMod(int value, int modulus)
    {
        if (modulus <= 0) return 0;
        int result = value % modulus;
        return result < 0 ? result + modulus : result;
    }
}
