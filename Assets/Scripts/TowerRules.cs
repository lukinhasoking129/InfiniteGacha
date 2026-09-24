using System;
using System.Collections.Generic;
using System.Text;

public enum TowerRoomType { Battle, Elite, Treasure, Event, Sanctuary, Rescue, Boss }

[Serializable]
public sealed class TowerNode
{
    public int id;
    public int depth;
    public int lane;
    public TowerRoomType roomType;
    public int parentA = -1;
    public int parentB = -1;
    public bool completed;
}

[Serializable]
public sealed class TowerFloorRecord
{
    public int floor;
    public int seed;
    public int knownConditionMask;
    public int knownEnemyMask;
    public int clears;
    public bool hasLinkedObjective;
    public int linkedFromFloor;
    public MissionObjectiveType linkedObjectiveType;
    public string linkedClue;
    // v0.32: the floor definition is rolled once and then becomes immutable.
    // Replays read these values instead of rebuilding opposition from the
    // player's current world modifiers or party.
    public int definitionVersion;
    public MissionObjectiveType objectiveType;
    public int objectivePhaseCount;
    public BattlefieldType battlefield;
    public MissionWeather weather;
    public MissionTimeOfDay timeOfDay;
    public WorldEnemyArchetype enemyArchetype;
    public int enemyHealthPercent;
    public int enemyAttackPercent;
    public int enemyCountBonus;
    // Rolled once with the floor. A replay keeps the same physical scale.
    public MissionMapScale mapScale;
    public float mapHalfWidth;
    public float mapHalfDepth;
    // Story floors are still immutable floor definitions.  The arc metadata
    // connects observations made several floors earlier to a milestone rather
    // than presenting every special mission as an isolated arena.
    public string narrativeArcId;
    public string narrativeTitle;
    public string narrativeSummary;
    public string storyClue;
    public int narrativeChapter;
}

/// Continuous procedural territory, objective sequence and expedition rewards.
public static class TowerRules
{
    public const int MaxFloor = 100;
    public const int LastDepth = 4;
    public const int CurrentOpenWorldVersion = 2;
    public const int CurrentDefinitionVersion = 6;

    public static int DifficultyTier(int floor) => floor >= 76 ? 5 : floor >= 51 ? 4 : floor >= 26 ? 3 : floor >= 11 ? 2 : 1;
    public static int RequiredCoreLevel(int floor) => DifficultyTier(floor);
    public static bool IsMilestoneFloor(int floor) => floor > 0 && floor % 10 == 0;
    public static bool IsSpecialMissionFloor(GameSaveData save, int floor)
    {
        // Regular worlds also have irregular narrative operations between the
        // ten-floor bosses. Dangerous worlds compress that cadence to every
        // five floors.
        if (IsMilestoneFloor(floor) || floor > 0 && floor % 15 == 0) return true;
        WorldDifficulty difficulty = save == null ? WorldDifficulty.Standard : save.worldDifficulty;
        return floor > 0 && floor % 5 == 0 &&
            (difficulty == WorldDifficulty.Hostile || difficulty == WorldDifficulty.Calamity);
    }
    public static bool RequiresTwoTeams(int floor) => floor == 10;

    public static int SelectedFloor(GameSaveData save)
    {
        if (save == null) return 1;
        int maximum = Math.Max(1, Math.Min(MaxFloor, save.highestTowerFloor + 1));
        int fallback = save.highestTowerFloor >= MaxFloor ? MaxFloor : Math.Max(1, save.highestTowerFloor + 1);
        return Math.Max(1, Math.Min(maximum, save.selectedTowerFloor <= 0 ? fallback : save.selectedTowerFloor));
    }

    public static int StableFloorSeed(GameSaveData save, int floor)
    {
        floor = Math.Max(1, Math.Min(MaxFloor, floor));
        return unchecked((save == null ? 0x13579BDF : save.worldSeed) ^ 0x314159 ^ floor * 104729);
    }

    public static TowerFloorRecord Record(GameSaveData save, int floor, bool create)
    {
        if (save == null) return null;
        if (save.towerFloorRecords == null) save.towerFloorRecords = new List<TowerFloorRecord>();
        TowerFloorRecord record = save.towerFloorRecords.Find(value => value != null && value.floor == floor);
        if (record == null && create)
        {
            record = new TowerFloorRecord { floor = floor, seed = StableFloorSeed(save, floor) };
            save.towerFloorRecords.Add(record);
        }
        if (record != null && record.seed == 0) record.seed = StableFloorSeed(save, floor);
        if (record != null) EnsureDefinition(save, record);
        return record;
    }

    public static void EnsureDefinition(GameSaveData save, TowerFloorRecord record)
    {
        if (record == null || record.definitionVersion >= CurrentDefinitionVersion) return;
        bool freshDefinition = record.definitionVersion <= 0;
        bool migrateHighDifficultySpecial = record.definitionVersion < 6 && record.clears <= 0 &&
            !IsMilestoneFloor(record.floor) && IsSpecialMissionFloor(save, record.floor);
        var random = new DeterministicRandom(unchecked(record.seed ^ 0x32F100D));
        if (freshDefinition)
        {
            if (record.hasLinkedObjective) record.objectiveType = record.linkedObjectiveType;
            else if (record.floor % 10 == 0) record.objectiveType = MissionObjectiveType.Boss;
            else if (IsSpecialMissionFloor(save, record.floor)) record.objectiveType = MissionObjectiveType.Narrative;
            else if (record.floor % 15 == 0) record.objectiveType = MissionObjectiveType.Narrative;
            else record.objectiveType = (MissionObjectiveType)random.Range(0, 12);
            record.battlefield = (BattlefieldType)random.Range(0, 7);
            record.weather = (MissionWeather)random.Range(0, 5);
            record.timeOfDay = (MissionTimeOfDay)random.Range(0, 4);
            record.enemyArchetype = save == null ? WorldEnemyArchetype.Goblins : save.worldEnemyArchetype;
            record.enemyHealthPercent = WorldGenerationRules.EnemyHealthPercent(save);
            record.enemyAttackPercent = WorldGenerationRules.EnemyAttackPercent(save);
            record.enemyCountBonus = WorldGenerationRules.EnemyCountBonus(save);
        }
        if (migrateHighDifficultySpecial) record.objectiveType = MissionObjectiveType.Narrative;
        record.objectivePhaseCount = PhaseCountForFloor(record.floor, record.objectiveType, record.seed);
        if (record.mapHalfWidth <= 0 || record.mapHalfDepth <= 0)
        {
            record.mapScale = ChooseMapScale(record.floor, record.objectiveType, record.seed);
            MapDimensions(record.mapScale, out record.mapHalfWidth, out record.mapHalfDepth);
        }
        ApplyNarrativeDefinition(record);
        record.definitionVersion = CurrentDefinitionVersion;
    }

    static void ApplyNarrativeDefinition(TowerFloorRecord record)
    {
        if (record == null) return;
        ApplyDecadeTheme(record);
        switch (record.floor)
        {
            case 5:
                Story(record, "ashes_valemural", 1, "As Ruínas que Ainda Respiram",
                    "Sobreviva entre as ruínas de Valemural e descubra por que a cidade caiu.",
                    "Valemural foi encontrada destruída. A Estátua das Deusas Gêmeas permaneceu intacta no centro, cercada por marcas de uma horda enorme.",
                    MissionObjectiveType.Survival, BattlefieldType.BurningVillage, MissionWeather.Fog, MissionTimeOfDay.Dusk,
                    MissionMapScale.District, 1, WorldEnemyArchetype.Goblins);
                break;
            case 6:
                Story(record, "ashes_valemural", 2, "Fumaça Além da Mata",
                    "Reconheça o acampamento que abasteceu o ataque a Valemural sem alertar toda a força.",
                    "Batedores localizaram uma vila goblin, currais de lobos e carroças suficientes para sustentar milhares de invasores.",
                    MissionObjectiveType.Reconnaissance, BattlefieldType.Forest, MissionWeather.Clear, MissionTimeOfDay.Night,
                    MissionMapScale.Standard, 1, WorldEnemyArchetype.Goblins);
                break;
            case 8:
                Story(record, "ashes_valemural", 3, "A Ponte Silenciosa",
                    "Investigue a travessia ao norte e determine por que o inimigo ainda não a destruiu.",
                    "A ponte do norte parecia destruída, mas cascos e sinais de cavalaria ecoaram do outro lado. Uma passagem estrutural ainda pode ser defendida.",
                    MissionObjectiveType.Reconnaissance, BattlefieldType.Ruins, MissionWeather.Rain, MissionTimeOfDay.Dawn,
                    MissionMapScale.District, 1, WorldEnemyArchetype.Goblins);
                break;
            case 9:
                Story(record, "ashes_valemural", 4, "A Marcha dos Três Mil",
                    "Atravesse as planícies, conte as formações inimigas e sobreviva ao avanço da vanguarda.",
                    "Pegadas revelam mais de três mil goblins, a maioria montada em lobos, acompanhados por ogros usados como aríetes vivos.",
                    MissionObjectiveType.Survival, BattlefieldType.OpenPlains, MissionWeather.Storm, MissionTimeOfDay.Dusk,
                    MissionMapScale.City, 1, WorldEnemyArchetype.Goblins);
                break;
            case 10:
                Story(record, "ashes_valemural", 5, "O Último Sino de Valemural",
                    "Duas equipes defendem simultaneamente a cidade e a ponte do norte até a chegada da cavalaria aliada.",
                    "Quinhentos guardas protegem Valemural contra uma horda superior a três mil. Os habitantes não percebem os heróis, mas suas ações ainda alteram a batalha.",
                    MissionObjectiveType.Defense, BattlefieldType.BurningVillage, MissionWeather.Rain, MissionTimeOfDay.Dawn,
                    MissionMapScale.City, 1, WorldEnemyArchetype.Goblins);
                break;
            case 14:
                Story(record, "grave_dawn", 1, "Sinos Sob a Terra",
                    "Reconheça as galerias onde os primeiros mortos começaram a despertar.",
                    "Os sinos funerários não são avisos: cada toque ordena que uma nova ala do ossuário se levante.",
                    MissionObjectiveType.Reconnaissance, BattlefieldType.Ruins, MissionWeather.Fog, MissionTimeOfDay.Dusk,
                    MissionMapScale.District, 1, WorldEnemyArchetype.Undead);
                break;
            case 17:
                Story(record, "grave_dawn", 2, "Vozes no Ossuário",
                    "Localize sobreviventes antes que a procissão dos mortos alcance as criptas internas.",
                    "Três galerias guardam vivos e mortos; destruir os selos errados acordará os cavaleiros sepultados.",
                    MissionObjectiveType.Rescue, BattlefieldType.Cavern, MissionWeather.Clear, MissionTimeOfDay.Night,
                    MissionMapScale.Standard, 2, WorldEnemyArchetype.Undead);
                break;
            case 19:
                Story(record, "grave_dawn", 3, "A Liturgia dos Sem-Pulso",
                    "Interrompa o ensaio da ressurreição e registre a ordem dos focos necromânticos.",
                    "Três focos menores sustentam o coração funerário; destruí-los na ordem correta enfraquece a legião do próximo andar.",
                    MissionObjectiveType.DestroyTarget, BattlefieldType.Swamp, MissionWeather.Fog, MissionTimeOfDay.Night,
                    MissionMapScale.District, 2, WorldEnemyArchetype.Undead);
                break;
            case 20:
                Story(record, "grave_dawn", 4, "A Segunda Aurora dos Mortos",
                    "Separe as frentes: destrua o coração funerário e proteja os vivos durante o despertar da legião.",
                    "A Estátua das Deusas Gêmeas é o último selo ainda intacto; se tombar, todos os sepultados da cidadela se levantarão.",
                    MissionObjectiveType.Simultaneous, BattlefieldType.Ruins, MissionWeather.Storm, MissionTimeOfDay.Night,
                    MissionMapScale.City, 2, WorldEnemyArchetype.Undead);
                break;
        }
    }

    static void ApplyDecadeTheme(TowerFloorRecord record)
    {
        int band = Math.Max(0, Math.Min(9, (record.floor - 1) / 10));
        record.narrativeChapter = (record.floor - 1) % 10 + 1;
        switch (band)
        {
            case 0:
                record.narrativeArcId = "ashes_valemural";
                record.narrativeTitle = "A Invasão Goblin • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Os dez primeiros andares acompanham pistas, sobreviventes e frentes da invasão goblin que converge sobre Valemural.";
                record.enemyArchetype = WorldEnemyArchetype.Goblins;
                break;
            case 1:
                record.narrativeArcId = "grave_dawn";
                record.narrativeTitle = "A Ressurreição dos Mortos • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Criptas despertam em sequência e cada andar revela uma parte do ritual que ergue a legião funerária.";
                record.enemyArchetype = WorldEnemyArchetype.Undead;
                break;
            case 2:
                record.narrativeArcId = "war_of_tides";
                record.narrativeTitle = "A Guerra das Marés • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Portos, navios encalhados e ilhas fortificadas formam uma batalha naval contínua contra corsários e suas criaturas de cerco.";
                record.enemyArchetype = WorldEnemyArchetype.Bandits;
                break;
            case 3:
                record.narrativeArcId = "iron_procession";
                record.narrativeTitle = "A Procissão de Ferro • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Autômatos recuperam fábricas antigas e coordenam uma marcha mecânica cada vez mais inteligente.";
                record.enemyArchetype = WorldEnemyArchetype.Automatons;
                break;
            case 4:
                record.narrativeArcId = "brood_below";
                record.narrativeTitle = "A Ninhada Subterrânea • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Colônias de insetos gigantes conectam cavernas, florestas e cidades por uma rede viva em expansão.";
                record.enemyArchetype = WorldEnemyArchetype.GiantInsects;
                break;
            case 5:
                record.narrativeArcId = "broken_banners";
                record.narrativeTitle = "A Guerra dos Estandartes • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Clãs orcs rivais são reunidos por um comandante que aprende com cada derrota dos andares anteriores.";
                record.enemyArchetype = WorldEnemyArchetype.Orcs;
                break;
            case 6:
                record.narrativeArcId = "storm_nests";
                record.narrativeTitle = "Os Ninhos da Tempestade • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Rotas verticais e fortalezas de penhasco expõem a guerra territorial das hárpias.";
                record.enemyArchetype = WorldEnemyArchetype.Harpies;
                break;
            case 7:
                record.narrativeArcId = "hollow_crown";
                record.narrativeTitle = "A Coroa Oca • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Cultistas manipulam facções anteriores e transformam pistas antigas em rituais simultâneos.";
                record.enemyArchetype = WorldEnemyArchetype.Cultists;
                break;
            case 8:
                record.narrativeArcId = "deep_kingdom";
                record.narrativeTitle = "O Reino Sob a Pedra • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Kobolds defendem uma civilização subterrânea com armadilhas, montarias e máquinas roubadas.";
                record.enemyArchetype = WorldEnemyArchetype.Kobolds;
                break;
            default:
                record.narrativeArcId = "last_convergence";
                record.narrativeTitle = "A Convergência Final • capítulo " + record.narrativeChapter;
                record.narrativeSummary = "Os remanescentes dos arcos anteriores convergem sob uma legião reanimada para decidir o destino da Torre.";
                record.enemyArchetype = WorldEnemyArchetype.Undead;
                break;
        }
    }

    static void Story(TowerFloorRecord record, string arcId, int chapter, string title, string summary, string clue,
        MissionObjectiveType objective, BattlefieldType battlefield, MissionWeather weather, MissionTimeOfDay time,
        MissionMapScale scale, int phases, WorldEnemyArchetype enemies)
    {
        record.narrativeArcId = arcId;
        record.narrativeChapter = chapter;
        record.narrativeTitle = title;
        record.narrativeSummary = summary;
        record.storyClue = clue;
        record.objectiveType = objective;
        record.objectivePhaseCount = Math.Max(1, phases);
        record.battlefield = battlefield;
        record.weather = weather;
        record.timeOfDay = time;
        record.enemyArchetype = enemies;
        record.mapScale = scale;
        MapDimensions(scale, out record.mapHalfWidth, out record.mapHalfDepth);
    }

    public static MissionMapScale ChooseMapScale(int floor, MissionObjectiveType objective, int seed)
    {
        var random = new DeterministicRandom(unchecked(seed ^ floor * 32491 ^ (int)objective * 8191 ^ 0x4D4150));
        int roll = random.Range(0, 100);
        // Interiors remain possible at every height; districts and whole
        // cities appear progressively instead of replacing smaller maps.
        if (floor <= 3) return roll < 22 ? MissionMapScale.Interior : roll < 72 ? MissionMapScale.Compact : MissionMapScale.Standard;
        if (floor <= 15) return roll < 14 ? MissionMapScale.Interior : roll < 45 ? MissionMapScale.Compact :
            roll < 92 ? MissionMapScale.Standard : MissionMapScale.District;
        if (floor <= 40) return roll < 10 ? MissionMapScale.Interior : roll < 28 ? MissionMapScale.Compact :
            roll < 68 ? MissionMapScale.Standard : roll < 94 ? MissionMapScale.District : MissionMapScale.City;
        return roll < 8 ? MissionMapScale.Interior : roll < 20 ? MissionMapScale.Compact :
            roll < 50 ? MissionMapScale.Standard : roll < 82 ? MissionMapScale.District : MissionMapScale.City;
    }

    public static void MapDimensions(MissionMapScale scale, out float halfWidth, out float halfDepth)
    {
        switch (scale)
        {
            case MissionMapScale.Interior: halfWidth = 11f; halfDepth = 8f; break;
            case MissionMapScale.Compact: halfWidth = 18f; halfDepth = 12f; break;
            case MissionMapScale.District: halfWidth = 36f; halfDepth = 25f; break;
            case MissionMapScale.City: halfWidth = 50f; halfDepth = 35f; break;
            default: halfWidth = 25f; halfDepth = 18f; break;
        }
    }

    public static string MapScaleName(MissionMapScale scale)
    {
        switch (scale)
        {
            case MissionMapScale.Interior: return "INTERIOR / PRÉDIO";
            case MissionMapScale.Compact: return "ÁREA COMPACTA";
            case MissionMapScale.District: return "DISTRITO";
            case MissionMapScale.City: return "CIDADE INTEIRA";
            default: return "TERRITÓRIO";
        }
    }

    public static int PhaseCountForFloor(int floor, MissionObjectiveType objective, int seed)
    {
        floor = Math.Max(1, Math.Min(MaxFloor, floor));
        int maximum = floor <= 3 ? 1 : floor <= 7 ? 2 : floor <= 20 ? 3 : 4;
        var random = new DeterministicRandom(unchecked(seed ^ floor * 65537 ^ (int)objective * 7919 ^ 0x51A6E));
        int phases = 1 + random.Range(0, maximum);
        // Milestones may be longer, but still obey the progression band.
        if (floor % 10 == 0 && maximum > 1) phases = Math.Max(2, phases);
        return Math.Max(1, Math.Min(maximum, phases));
    }

    public static void RecordDiscovery(GameSaveData save, MissionRun run, bool cleared)
    {
        if (save == null || run == null || run.isTutorial || run.isTutorialFirstFloor || run.isDailyMission ||
            DailyDungeonRules.IsGathering(run) || run.floor <= 0) return;
        TowerFloorRecord record = Record(save, run.floor, true);
        record.knownConditionMask |= run.discoveredConditionMask;
        record.knownEnemyMask |= run.discoveredEnemyMask;
        if (cleared) record.clears++;
        if (cleared && !string.IsNullOrWhiteSpace(record.storyClue))
            run.nextFloorClue = record.storyClue;
        if (cleared && run.floor < MaxFloor)
        {
            TowerFloorRecord next = Record(save, run.floor + 1, true);
            next.hasLinkedObjective = true;
            next.linkedFromFloor = run.floor;
            // A pre-existing floor is never rewritten by a later replay.
            if (next.clears <= 0 && next.definitionVersion <= 0)
                next.linkedObjectiveType = FollowUpObjective(run.objectiveType, run.seed);
            EnsureDefinition(save, next);
            next.linkedObjectiveType = next.objectiveType;
            next.linkedClue = FlowClue(run.objectiveType, next.linkedObjectiveType, run.enemyFactionName);
            run.nextFloorClue = string.IsNullOrWhiteSpace(run.nextFloorClue) ? next.linkedClue :
                run.nextFloorClue + " Próximo relatório: " + next.linkedClue;
        }
    }

    static MissionObjectiveType FollowUpObjective(MissionObjectiveType previous, int seed)
    {
        switch (previous)
        {
            case MissionObjectiveType.Reconnaissance: return seed % 2 == 0 ? MissionObjectiveType.Survival : MissionObjectiveType.DestroyTarget;
            case MissionObjectiveType.Survival: return MissionObjectiveType.Elimination;
            case MissionObjectiveType.Escort: return MissionObjectiveType.Defense;
            case MissionObjectiveType.Rescue: return MissionObjectiveType.Escape;
            case MissionObjectiveType.CapturePosition: return MissionObjectiveType.ProtectStructure;
            case MissionObjectiveType.DestroyTarget: return MissionObjectiveType.Survival;
            case MissionObjectiveType.Defense:
            case MissionObjectiveType.ProtectStructure: return MissionObjectiveType.Reconnaissance;
            default: return seed % 3 == 0 ? MissionObjectiveType.Reconnaissance : MissionObjectiveType.Survival;
        }
    }

    static string FlowClue(MissionObjectiveType previous, MissionObjectiveType next, string faction)
    {
        string enemy = string.IsNullOrWhiteSpace(faction) ? "a facção inimiga" : faction;
        return "A conclusão de " + MissionObjectiveRules.Name(previous).ToLowerInvariant() + " revelou que " + enemy +
            " prepara uma operação de " + MissionObjectiveRules.Name(next).ToLowerInvariant() + " no próximo andar.";
    }

    public static string ProgressionGateText(int floor)
    {
        int required = RequiredCoreLevel(floor);
        return required <= 1 ? "Sem bloqueio do Centro" : "Requer Centro da Cidade nível " + required;
    }

    /// <summary>
    /// Persistent pre-entry dossier. It reads the immutable floor definition,
    /// but only exposes facts supplied by scouting, a linked-floor clue or a
    /// previous attempt. Unknown traps and doctrine remain deliberately hidden.
    /// </summary>
    public static string PreEntryIntel(GameSaveData save, int floor)
    {
        TowerFloorRecord record = Record(save, floor, true);
        if (record == null) return "Nenhum relatório disponível para este andar.";
        bool replay = record.clears > 0 || save != null && floor <= save.highestTowerFloor;
        bool special = IsSpecialMissionFloor(save, floor);
        bool objectiveKnown = replay || record.hasLinkedObjective || special || NexusResearchRules.DungeonIntelFacts(save) >= 1;
        int knownConditions = CountBits(record.knownConditionMask);
        int knownEnemies = CountBits(record.knownEnemyMask);
        var result = new StringBuilder();
        result.Append("MAPA CONHECIDO • ").Append(BattlefieldRules.Name(record.battlefield));
        result.Append(" • ").Append(MapScaleName(record.mapScale)).Append(" ")
            .Append((int)(record.mapHalfWidth * 2)).Append('×').Append((int)(record.mapHalfDepth * 2)).Append("m");
        result.Append(" • ").Append(MissionClimateRules.WeatherName(record.weather));
        result.Append(" • ").Append(MissionClimateRules.TimeName(record.timeOfDay));
        result.Append("\nOBJETIVO • ").Append(objectiveKnown ? MissionObjectiveRules.Name(record.objectiveType) : "NÃO CONFIRMADO");
        result.Append(" • ").Append(record.objectivePhaseCount).Append(record.objectivePhaseCount == 1 ? " fase" : " fases");
        if (!string.IsNullOrWhiteSpace(record.narrativeTitle))
        {
            result.Append("\nREGISTRO NARRATIVO • ").Append(record.narrativeTitle);
            if (!string.IsNullOrWhiteSpace(record.narrativeSummary)) result.Append("\n").Append(record.narrativeSummary);
        }
        if (record.hasLinkedObjective && !string.IsNullOrWhiteSpace(record.linkedClue))
            result.Append("\nPISTA DO FLUXO • ").Append(record.linkedClue);
        if (replay && !string.IsNullOrWhiteSpace(record.storyClue))
            result.Append("\nDESCOBERTA REGISTRADA • ").Append(record.storyClue);
        AppendKnownArcClues(save, record, result);
        int researchIntel = NexusResearchRules.DungeonIntelFacts(save);
        if (knownEnemies > 0 || replay || researchIntel >= 2)
            result.Append("\nFACÇÃO IDENTIFICADA • ").Append(WorldGenerationRules.EnemyFamilyName(record.enemyArchetype));
        else result.Append("\nFACÇÃO • ainda não identificada");
        result.Append("\nINTEL DESCOBERTA • condições ").Append(knownConditions).Append('/')
            .Append(Math.Max(1, record.objectivePhaseCount)).Append(" • doutrina inimiga ").Append(knownEnemies).Append('/')
            .Append(Math.Max(1, record.objectivePhaseCount));
        if (!replay && researchIntel >= 3)
            result.Append("\nPESQUISA DE DUNGEON • pressão estimada ").Append(record.enemyHealthPercent).Append("% PV / ")
                .Append(record.enemyAttackPercent).Append("% ataque • reforços adicionais ").Append(record.enemyCountBonus).Append('.');
        if (!replay && researchIntel >= 4)
            result.Append("\nPESQUISA DE DUNGEON • clima, terreno e número de fases confirmados antes da entrada.");
        if (!replay && researchIntel >= 5)
            result.Append("\nPESQUISA DE DUNGEON • padrões de armadilha e doutrina parcialmente previstos; surpresas narrativas continuam ocultas.");
        if (!replay && researchIntel < 5) result.Append("\nArmadilhas, reforços e comportamento permanecem incompletos até o reconhecimento em campo.");
        else result.Append("\nREPLAY • composição, atributos inimigos, clima e objetivo permanecem idênticos ao registro original.");
        if (special)
        {
            result.Append("\nMISSÃO ESPECIAL • a Estátua das Deusas Gêmeas está vinculada ao objetivo como proteção, alvo ou referência ritual.");
            result.Append("\nFRACASSO IRREVERSÍVEL • todos os heróis mobilizados serão mortos.");
            if (RequiresTwoTeams(floor))
                result.Append("\nOPERAÇÃO DE DUAS EQUIPES • exige 10 heróis; os grupos surgem separados e sem contato inicial.");
        }
        return result.ToString();
    }

    static void AppendKnownArcClues(GameSaveData save, TowerFloorRecord destination, StringBuilder result)
    {
        if (save == null || destination == null || string.IsNullOrWhiteSpace(destination.narrativeArcId) ||
            !IsSpecialMissionFloor(save, destination.floor)) return;
        int known = 0;
        foreach (TowerFloorRecord candidate in save.towerFloorRecords)
        {
            if (candidate == null || candidate.floor >= destination.floor || candidate.clears <= 0) continue;
            EnsureDefinition(save, candidate);
            if (!string.Equals(candidate.narrativeArcId, destination.narrativeArcId, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(candidate.storyClue)) continue;
            result.Append(known == 0 ? "\nPISTAS CONECTADAS" : "");
            result.Append("\n• Andar ").Append(candidate.floor).Append(" — ").Append(candidate.storyClue);
            known++;
        }
        if (known == 0)
            result.Append("\nPISTAS CONECTADAS • nenhum relatório anterior foi preservado; a operação começará com informação incompleta.");
    }

    static int CountBits(int value)
    {
        int count = 0;
        uint bits = unchecked((uint)value);
        while (bits != 0) { count += (int)(bits & 1u); bits >>= 1; }
        return count;
    }

    public static void Build(MissionRun run)
    {
        if (run == null) throw new ArgumentNullException(nameof(run));
        run.floor = Math.Max(1, Math.Min(MaxFloor, run.floor));
        run.towerMode = true;
        run.openWorld = true;
        run.openWorldVersion = CurrentOpenWorldVersion;
        run.objectiveStage = 0;
        run.objectiveStageCount = Math.Max(1, run.objectiveStageCount);
        if (run.mapHalfWidth <= 0 || run.mapHalfDepth <= 0)
            MapDimensions(run.mapScale, out run.mapHalfWidth, out run.mapHalfDepth);
        run.extractionX = -run.mapHalfWidth * 0.88f;
        run.extractionZ = -run.mapHalfDepth * 0.80f;
        run.currentDepth = 1;
        run.currentNodeId = 10;
        run.choosingRoute = false;
        run.awaitingRoomChoice = false;
        run.totalWaves = 1;
        run.nodes = new List<TowerNode>();

        var random = new DeterministicRandom(unchecked(run.seed ^ run.floor * 48611));
        Add(run, 10, 1, 0, TowerRoomType.Battle, -1, -1);
        Add(run, 20, 2, 0, random.Range(0, 100) < 55 ? TowerRoomType.Elite : TowerRoomType.Battle, 10, -1);
        Add(run, 30, 3, 0, random.Range(0, 100) < 42 ? TowerRoomType.Elite : TowerRoomType.Battle, 20, -1);
        Add(run, 40, 4, 0, TowerRoomType.Boss, 30, -1);
        if (run.fixedFloorObjective == MissionObjectiveType.Boss || run.isSpecialMission)
        {
            TowerNode finale = run.nodes.Find(node => node != null && node.depth == run.objectiveStageCount);
            if (finale != null) finale.roomType = TowerRoomType.Boss;
        }
        run.currentRoomType = run.nodes[0].roomType;
        SetStagePosition(run, 0);
        ConfigureSpecialMission(run);
        GenerateTacticalObstacles(run, random);
        MissionSimulation.BeginBattle(run);
        AddLog(run, "Entrada contínua no andar " + run.floor + ": " + run.objectiveStageCount +
            " fase(s) do mesmo objetivo no mapa.");
    }

    static void ConfigureSpecialMission(MissionRun run)
    {
        if (run == null || run.specialMissionId != "valemural_bridge_defense") return;
        run.isSpecialMission = true;
        run.splitDeployment = run.heroes != null && run.heroes.Count > PartySelection.Capacity;
        run.secondTeamStartIndex = run.splitDeployment ? PartySelection.Capacity : run.heroes == null ? 0 : run.heroes.Count;
        run.heroesUnseenByNpcs = true;
        if (run.alliedNpcInitial <= 0) run.alliedNpcInitial = 500;
        if (run.alliedNpcRemaining <= 0) run.alliedNpcRemaining = run.alliedNpcInitial;
        if (run.enemyArmyInitial <= 0) run.enemyArmyInitial = 3240;
        if (run.enemyArmyRemaining <= 0) run.enemyArmyRemaining = run.enemyArmyInitial;
        if (run.mountedEnemyReserve <= 0) run.mountedEnemyReserve = 2380;
        if (run.ogreReserve <= 0) run.ogreReserve = 28;
        run.bridgeMaxIntegrity = Math.Max(100f, run.bridgeMaxIntegrity);
        if (run.bridgeIntegrity <= 0) run.bridgeIntegrity = run.bridgeMaxIntegrity;
        run.twinGoddessStatueMode = 1;
    }

    public static void UpgradeLegacyRun(MissionRun run)
    {
        if (run == null) return;
        if (run.heroes == null) run.heroes = new List<CombatUnit>();
        if (run.enemies == null) run.enemies = new List<CombatUnit>();
        if (run.journeyLog == null) run.journeyLog = new List<string>();
        if (run.enemyHealthPercent <= 0) run.enemyHealthPercent = 100;
        if (run.enemyAttackPercent <= 0) run.enemyAttackPercent = 100;
        if (run.tacticalObstacles == null) run.tacticalObstacles = new List<TacticalObstacleState>();
        if (run.openWorld)
        {
            int previousOpenWorldVersion = run.openWorldVersion;
            if (previousOpenWorldVersion < 2)
                run.objectiveStageCount = Math.Max(run.objectiveStage + 1,
                    PhaseCountForFloor(run.floor, run.objectiveType, run.seed));
            run.openWorldVersion = CurrentOpenWorldVersion;
            run.objectiveStageCount = run.objectiveStageCount <= 0 ?
                PhaseCountForFloor(run.floor, run.objectiveType, run.seed) : Math.Max(1, Math.Min(LastDepth, run.objectiveStageCount));
            if (run.mapHalfWidth <= 0 || run.mapHalfDepth <= 0)
                MapDimensions(run.mapScale, out run.mapHalfWidth, out run.mapHalfDepth);
            run.extractionX = run.extractionX == 0 && run.extractionZ == 0 ? -run.mapHalfWidth * 0.88f : run.extractionX;
            run.extractionZ = run.extractionZ == 0 ? -run.mapHalfDepth * 0.80f : run.extractionZ;
            if (run.stageCenterX == 0 && run.stageCenterZ == 0) SetStagePosition(run, run.objectiveStage);
            if (run.tacticalObstacles.Count == 0)
                GenerateTacticalObstacles(run, new DeterministicRandom(unchecked(run.seed ^ run.floor * 48611)));
        }
        if (run.towerMode)
        {
            if (run.nodes == null) run.nodes = new List<TowerNode>();
            if (run.totalWaves <= 0) run.totalWaves = 1;
            UpgradeEnemyVisuals(run);
            MissionObjectiveRules.UpgradeLegacy(run);
            if (run.mountOpportunities == null) run.mountOpportunities = new List<MountOpportunityState>();
            ConfigureSpecialMission(run);
            return;
        }

        // A v0.6 may have been closed during its three-wave introductory battle.
        // Keep that exact combat resumable and make its victory finish a one-room run.
        run.towerMode = true;
        run.legacyExpedition = true;
        run.floor = Math.Max(1, run.floor);
        run.totalWaves = 3;
        run.currentDepth = LastDepth;
        run.currentNodeId = 40;
        run.nodes = new List<TowerNode>
        {
            new TowerNode { id = 40, depth = LastDepth, roomType = TowerRoomType.Boss, completed = run.phase == MissionPhase.Victory }
        };
        run.choosingRoute = false;
        run.awaitingRoomChoice = false;
        run.expeditionComplete = run.phase == MissionPhase.Victory;
        UpgradeEnemyVisuals(run);
        MissionObjectiveRules.UpgradeLegacy(run);
        AddLog(run, "Expedição das Ruínas recuperada da v0.6.");
    }

    static void UpgradeEnemyVisuals(MissionRun run)
    {
        if (run.enemies == null) return;
        for (int i = 0; i < run.enemies.Count; i++)
        {
            CombatUnit enemy = run.enemies[i];
            if (enemy == null) continue;
            if (enemy.visualSeed == 0) enemy.visualSeed = unchecked(run.seed + run.currentNodeId * 997 + run.wave * 89 + i * 3571);
            if (enemy.starGrade <= 0) enemy.starGrade = Math.Min(4, 1 + run.floor / 3);
            if (enemy.weapon == HeroWeapon.None)
                enemy.weapon = enemy.role == HeroRole.Ranger ? HeroWeapon.Bow : enemy.role == HeroRole.Guardian ? HeroWeapon.Spear : HeroWeapon.Sword;
            if (enemy.armor == HeroArmor.None) enemy.armor = enemy.role == HeroRole.Guardian ? HeroArmor.Plate : HeroArmor.Leather;
        }
    }

    static TowerRoomType[] Rotate(TowerRoomType[] source, int offset)
    {
        var result = new TowerRoomType[source.Length];
        for (int i = 0; i < source.Length; i++) result[i] = source[(i + offset) % source.Length];
        return result;
    }

    static void Add(MissionRun run, int id, int depth, int lane, TowerRoomType type, int parentA, int parentB)
    {
        run.nodes.Add(new TowerNode { id = id, depth = depth, lane = lane, roomType = type, parentA = parentA, parentB = parentB });
    }

    public static void SetStagePosition(MissionRun run, int stage)
    {
        if (run == null) return;
        float sx = Math.Max(0.42f, run.mapHalfWidth / 25f);
        float sz = Math.Max(0.44f, run.mapHalfDepth / 18f);
        float[] x = { -17f * sx, -12f * sx, 8f * sx, 18f * sx };
        float[] z = { -9f * sz, 10f * sz, 11f * sz, -5f * sz };
        int index = Math.Max(0, Math.Min(x.Length - 1, stage));
        bool mirrorX = (run.seed & 1) != 0;
        bool mirrorZ = (run.seed & 2) != 0;
        run.stageCenterX = mirrorX ? -x[index] : x[index];
        run.stageCenterZ = mirrorZ ? -z[index] : z[index];
        if (stage == 0)
        {
            run.extractionX = (mirrorX ? 1f : -1f) * run.mapHalfWidth * 0.88f;
            run.extractionZ = (mirrorZ ? 1f : -1f) * run.mapHalfDepth * 0.80f;
        }
    }

    static void GenerateTacticalObstacles(MissionRun run, DeterministicRandom random)
    {
        run.tacticalObstacles = new List<TacticalObstacleState>();
        int attempts = 0;
        int targetCount = Math.Max(8, Math.Min(48, (int)(run.mapHalfWidth * run.mapHalfDepth / 25f)));
        while (run.tacticalObstacles.Count < targetCount && attempts++ < targetCount * 12)
        {
            float x = random.Range((int)(-run.mapHalfWidth * 9), (int)(run.mapHalfWidth * 9) + 1) / 10f;
            float z = random.Range((int)(-run.mapHalfDepth * 9), (int)(run.mapHalfDepth * 9) + 1) / 10f;
            float width = random.Range(15, 34) / 10f;
            float depth = random.Range(12, 30) / 10f;
            if (NearProtectedPoint(run, x, z, 4.8f) || NearRoute(run, x, z, 2.5f + Math.Max(width, depth) * 0.35f)) continue;
            run.tacticalObstacles.Add(new TacticalObstacleState
            {
                kind = random.Range(0, 5), x = x, z = z, width = width, depth = depth,
                height = random.Range(12, 34) / 10f, rotation = random.Range(0, 180)
            });
        }
    }

    static bool NearProtectedPoint(MissionRun run, float x, float z, float radius)
    {
        if (SquaredDistance(x, z, run.extractionX, run.extractionZ) < radius * radius) return true;
        for (int stage = 0; stage < LastDepth; stage++)
        {
            float oldX = run.stageCenterX, oldZ = run.stageCenterZ;
            SetStagePosition(run, stage);
            bool near = SquaredDistance(x, z, run.stageCenterX, run.stageCenterZ) < radius * radius;
            run.stageCenterX = oldX; run.stageCenterZ = oldZ;
            if (near) return true;
        }
        return false;
    }

    static bool NearRoute(MissionRun run, float x, float z, float radius)
    {
        float previousX = run.extractionX, previousZ = run.extractionZ;
        float savedX = run.stageCenterX, savedZ = run.stageCenterZ;
        for (int stage = 0; stage < LastDepth; stage++)
        {
            SetStagePosition(run, stage);
            if (DistanceToSegmentSquared(x, z, previousX, previousZ, run.stageCenterX, run.stageCenterZ) < radius * radius)
            { run.stageCenterX = savedX; run.stageCenterZ = savedZ; return true; }
            previousX = run.stageCenterX; previousZ = run.stageCenterZ;
        }
        run.stageCenterX = savedX; run.stageCenterZ = savedZ;
        return false;
    }

    static float DistanceToSegmentSquared(float px, float pz, float ax, float az, float bx, float bz)
    {
        float dx = bx - ax, dz = bz - az;
        float length = dx * dx + dz * dz;
        float t = length <= 0.0001f ? 0f : Math.Max(0f, Math.Min(1f, ((px - ax) * dx + (pz - az) * dz) / length));
        return SquaredDistance(px, pz, ax + dx * t, az + dz * t);
    }

    static float SquaredDistance(float ax, float az, float bx, float bz)
    {
        float dx = ax - bx, dz = az - bz;
        return dx * dx + dz * dz;
    }

    public static List<TowerNode> AvailableNodes(MissionRun run)
    {
        var result = new List<TowerNode>();
        if (run == null || run.nodes == null || !run.choosingRoute || run.phase != MissionPhase.Active) return result;
        foreach (TowerNode node in run.nodes) if (CanEnter(run, node)) result.Add(node);
        return result;
    }

    public static bool CanEnter(MissionRun run, TowerNode node)
    {
        if (run == null || node == null || node.completed || node.depth != run.currentDepth + 1) return false;
        if (run.currentNodeId < 0) return node.parentA < 0 && node.parentB < 0;
        return node.parentA == run.currentNodeId || node.parentB == run.currentNodeId;
    }

    public static bool EnterNode(MissionRun run, int nodeId, out string message)
    {
        TowerNode node = run == null || run.nodes == null ? null : run.nodes.Find(item => item != null && item.id == nodeId);
        if (run == null || run.phase != MissionPhase.Active || !run.choosingRoute || !CanEnter(run, node))
        { message = "Essa sala não está disponível na rota atual."; return false; }

        run.currentNodeId = node.id;
        run.currentDepth = node.depth;
        run.currentRoomType = node.roomType;
        run.choosingRoute = false;
        run.awaitingRoomChoice = IsChoiceRoom(node.roomType);
        run.lastEvent = RoomName(node.roomType) + ": " + RoomDescription(node.roomType);
        AddLog(run, "Entrou em " + RoomName(node.roomType) + ".");
        if (!run.awaitingRoomChoice) MissionSimulation.BeginBattle(run);
        message = run.lastEvent;
        return true;
    }

    public static bool ResolveChoice(MissionRun run, int option, out string message)
    {
        if (run == null || run.phase != MissionPhase.Active || !run.awaitingRoomChoice || option < 0 || option > 1)
        { message = "Não há uma decisão pendente nessa sala."; return false; }

        switch (run.currentRoomType)
        {
            case TowerRoomType.Treasure:
                if (option == 0)
                {
                    run.attackBlessing += 2;
                    foreach (CombatUnit hero in run.heroes) hero.attack += 2;
                    run.gemsCollected += 3 + run.floor / 20;
                    run.materialsCollected += 2;
                    message = "Relíquia ofensiva escolhida: +2 FORÇA DE COMBATE nesta expedição e gemas encontradas.";
                }
                else
                {
                    run.defenseBlessing += 2;
                    foreach (CombatUnit hero in run.heroes) hero.defense += 2;
                    run.suppliesCollected++;
                    run.materialsCollected += 2;
                    message = "Relíquia defensiva escolhida: +2 RESISTÊNCIA DE COMBATE nesta expedição e 1 suprimento.";
                }
                break;
            case TowerRoomType.Event:
                if (option == 0)
                {
                    int courage = AverageCourage(run);
                    var random = new DeterministicRandom(unchecked(run.seed + run.currentNodeId * 3571));
                    bool success = random.Range(0, 100) < Math.Min(85, 35 + courage / 2);
                    if (success)
                    {
                        run.gemsCollected += 7 + run.floor / 10;
                        run.materialsCollected += 2;
                        message = "A equipe decifrou o altar instável e recuperou um grande depósito de gemas.";
                    }
                    else
                    {
                        DamageLiving(run, 12);
                        message = "O altar reagiu. A equipe escapou, mas todos os ativos perderam 12% da vida máxima.";
                    }
                }
                else
                {
                    run.suppliesCollected++;
                    run.materialsCollected++;
                    HealLiving(run, 8);
                    message = "A equipe contornou o perigo, recuperou 1 suprimento e 8% de vida.";
                }
                break;
            case TowerRoomType.Sanctuary:
                if (option == 0)
                {
                    HealLiving(run, 35);
                    message = "O santuário restaurou 35% da vida máxima de todos os heróis ativos.";
                }
                else
                {
                    run.focusBlessing += 2;
                    foreach (CombatUnit hero in run.heroes) hero.focus += 2;
                    HealLiving(run, 10);
                    message = "A equipe meditou: +2 INTELECTO DE COMBATE nesta expedição e 10% de vida recuperada.";
                }
                break;
            case TowerRoomType.Rescue:
                if (option == 0)
                {
                    run.suppliesCollected += 2;
                    run.essenceCollected++;
                    run.solidarityBonus += 2;
                    HealLiving(run, 10);
                    message = "Os sobreviventes foram resgatados: +2 suprimentos, +1 essência, recuperação e afinidade adicional.";
                }
                else
                {
                    run.gemsCollected += 5 + run.floor / 12;
                    run.materialsCollected += 2;
                    message = "A equipe priorizou o depósito abandonado e recolheu gemas.";
                }
                break;
            default:
                message = "Esta sala não possui escolhas.";
                return false;
        }
        CompleteNode(run, message);
        return true;
    }

    public static void CompleteBattle(MissionRun run)
    {
        if (run == null) return;
        int gems = 0, supplies = 0, materials = MaterialReward(run), essence = 0;
        switch (run.currentRoomType)
        {
            case TowerRoomType.Elite:
                gems = 6 + run.floor / 12; supplies = 1; run.focusBlessing++;
                foreach (CombatUnit hero in run.heroes) hero.focus++;
                break;
            case TowerRoomType.Boss:
                gems = 18 + run.floor / 4; supplies = 2; essence = 1;
                break;
            default:
                gems = run.floor % 2 == 0 ? 2 : 1;
                break;
        }
        if (run.optionalObjectiveCompleted) gems += 2 + run.floor / 25;
        run.gemsCollected += gems;
        run.suppliesCollected += supplies;
        run.materialsCollected += materials;
        run.essenceCollected += essence;
        string reward = "+" + gems + " gemas, +" + materials + " materiais" +
            (supplies > 0 ? " e +" + supplies + " suprimento(s)" : "") + (essence > 0 ? " e +" + essence + " essência" : "");
        if (run.openWorld)
        {
            CompleteOpenWorldStage(run, reward);
            return;
        }
        if (run.currentRoomType == TowerRoomType.Boss || run.legacyExpedition)
        {
            MarkCurrentNode(run);
            run.roomsCleared++;
            run.expeditionComplete = true;
            run.phase = MissionPhase.Victory;
            run.choosingRoute = false;
            MissionSimulation.DetermineMvp(run);
            run.lastEvent = (run.isSpecialMission ? "Missão especial superada. " : "Guardião derrotado. ") +
                "Andar concluído; " + reward + ". " + MissionObjectiveRules.OptionalOutcome(run) + " " + MissionSimulation.MvpText(run);
            AddLog(run, run.lastEvent);
            return;
        }
        CompleteNode(run, RoomName(run.currentRoomType) + " vencida: " + reward + ". Escolha a próxima rota.");
    }

    public static int MaterialReward(MissionRun run)
    {
        if (run == null) return 0;
        int floorBonus = Math.Max(0, run.floor / 20);
        int materials = run.currentRoomType == TowerRoomType.Boss ? 8 + floorBonus * 2 :
            run.currentRoomType == TowerRoomType.Elite ? 5 + floorBonus : 3 + floorBonus;
        if (run.optionalObjectiveCompleted) materials += 2;
        if (run.isSpecialMission) materials += 4;
        return materials;
    }

    static void CompleteOpenWorldStage(MissionRun run, string reward)
    {
        MarkCurrentNode(run);
        run.roomsCleared++;
        AddLog(run, "Setor " + (run.objectiveStage + 1) + " concluído: " + reward + ".");
        if (run.objectiveStage + 1 >= Math.Max(1, run.objectiveStageCount))
        {
            run.expeditionComplete = true;
            run.phase = MissionPhase.Victory;
            run.choosingRoute = false;
            run.awaitingRoomChoice = false;
            MissionSimulation.DetermineMvp(run);
            string conclusion = MissionSimulation.IsValemuralDefense(run) ?
                "O Último Sino de Valemural: a ponte resistiu, a cavalaria chegou e a Estátua das Deusas Gêmeas permaneceu de pé. " :
                !string.IsNullOrWhiteSpace(run.specialMissionTitle) ? run.specialMissionTitle + " concluída. " :
                run.isSpecialMission ? "Missão especial superada. " : "Guardião do território derrotado. ";
            run.lastEvent = conclusion + "Andar contínuo concluído; " + reward + ". " +
                MissionObjectiveRules.OptionalOutcome(run) + " " + MissionSimulation.MvpText(run);
            AddLog(run, run.lastEvent);
            return;
        }

        run.objectiveStage++;
        run.currentDepth = run.objectiveStage + 1;
        TowerNode next = run.nodes == null ? null : run.nodes.Find(node => node != null && node.depth == run.currentDepth);
        run.currentNodeId = next == null ? (run.objectiveStage + 1) * 10 : next.id;
        run.currentRoomType = next == null ? TowerRoomType.Battle : next.roomType;
        SetStagePosition(run, run.objectiveStage);
        MissionSimulation.BeginOpenWorldStage(run);
        run.lastEvent = "SETOR " + (run.objectiveStage + 1) + "/" + run.objectiveStageCount + " LIBERADO • siga pelo mapa. " +
            MissionObjectiveRules.Briefing(run);
        AddLog(run, run.lastEvent);
    }

    static void CompleteNode(MissionRun run, string message)
    {
        MarkCurrentNode(run);
        run.roomsCleared++;
        run.awaitingRoomChoice = false;
        run.choosingRoute = true;
        run.phase = MissionPhase.Active;
        run.selectedEnemyId = null;
        run.enemies.Clear();
        run.lastEvent = message;
        AddLog(run, message);
    }

    static void MarkCurrentNode(MissionRun run)
    {
        TowerNode node = run.nodes == null ? null : run.nodes.Find(item => item != null && item.id == run.currentNodeId);
        if (node != null) node.completed = true;
    }

    static void HealLiving(MissionRun run, int percent)
    {
        foreach (CombatUnit hero in run.heroes)
            if (hero.hp > 0) hero.hp = Math.Min(hero.maxHp, hero.hp + Math.Max(1, hero.maxHp * percent / 100));
    }

    static void DamageLiving(MissionRun run, int percent)
    {
        foreach (CombatUnit hero in run.heroes)
            if (hero.hp > 0) hero.hp = Math.Max(1, hero.hp - Math.Max(1, hero.maxHp * percent / 100));
    }

    static int AverageCourage(MissionRun run)
    {
        int total = 0, count = 0;
        foreach (CombatUnit hero in run.heroes) if (hero.hp > 0) { total += hero.courage + hero.focus; count++; }
        return count == 0 ? 0 : total / count;
    }

    static bool IsChoiceRoom(TowerRoomType type)
    {
        return type == TowerRoomType.Treasure || type == TowerRoomType.Event ||
            type == TowerRoomType.Sanctuary || type == TowerRoomType.Rescue;
    }

    public static string RoomName(TowerRoomType type)
    {
        switch (type)
        {
            case TowerRoomType.Elite: return "CAÇADA DE ELITE";
            case TowerRoomType.Treasure: return "CÂMARA DO TESOURO";
            case TowerRoomType.Event: return "ALTAR INSTÁVEL";
            case TowerRoomType.Sanctuary: return "SANTUÁRIO";
            case TowerRoomType.Rescue: return "PEDIDO DE SOCORRO";
            case TowerRoomType.Boss: return "GUARDIÃO DO ANDAR";
            default: return "CONFRONTO";
        }
    }

    public static string RoomDescription(TowerRoomType type)
    {
        switch (type)
        {
            case TowerRoomType.Elite: return "missão sob pressão elevada; o objetivo exato é identificado ao entrar.";
            case TowerRoomType.Treasure: return "escolha uma relíquia ofensiva ou defensiva para esta expedição.";
            case TowerRoomType.Event: return "investigue usando foco e coragem ou siga pelo caminho seguro.";
            case TowerRoomType.Sanctuary: return "recupere vida ou receba uma bênção de foco.";
            case TowerRoomType.Rescue: return "ajude sobreviventes para fortalecer vínculos ou procure o depósito.";
            case TowerRoomType.Boss: return "três ondas e o inimigo que bloqueia o próximo andar.";
            default: return "missão curta com objetivo e condições parcialmente desconhecidos até a entrada.";
        }
    }

    public static string ChoiceLabel(TowerRoomType type, int option)
    {
        switch (type)
        {
            case TowerRoomType.Treasure: return option == 0 ? "LÂMINA • +2 FORÇA E GEMAS" : "BROQUEL • +2 RESISTÊNCIA E SUPRIMENTO";
            case TowerRoomType.Event: return option == 0 ? "INVESTIGAR • RISCO/RECOMPENSA" : "CONTORNAR • CURA E SUPRIMENTO";
            case TowerRoomType.Sanctuary: return option == 0 ? "RESTAURAR • 35% HP" : "MEDITAR • +2 INTELECTO E 10% HP";
            case TowerRoomType.Rescue: return option == 0 ? "RESGATAR • SUPRIMENTOS E VÍNCULOS" : "BUSCAR DEPÓSITO • GEMAS";
            default: return "CONTINUAR";
        }
    }

    public static string MapSummary(MissionRun run)
    {
        if (run == null || run.nodes == null) return "";
        if (run.openWorld)
        {
            var continuous = new StringBuilder();
            continuous.AppendLine("MAPA CONTÍNUO • " + (int)(run.mapHalfWidth * 2) + "×" + (int)(run.mapHalfDepth * 2) + "m • NavMesh tático");
            foreach (TowerNode node in run.nodes)
                continuous.Append(node.completed ? "✓ " : node.depth == run.currentDepth ? "▶ " : "○ ")
                    .Append("SETOR ").Append(node.depth).Append(" • ").Append(RoomName(node.roomType)).AppendLine();
            return continuous.ToString();
        }
        var text = new StringBuilder();
        for (int depth = 1; depth <= LastDepth; depth++)
        {
            text.Append(depth == LastDepth ? "CHEFE  " : "ETAPA " + depth + "  ");
            bool first = true;
            foreach (TowerNode node in run.nodes)
            {
                if (node.depth != depth) continue;
                if (!first) text.Append("  /  ");
                text.Append(node.completed ? "✓ " : "").Append(RoomName(node.roomType));
                first = false;
            }
            text.AppendLine();
        }
        return text.ToString();
    }

    static void AddLog(MissionRun run, string entry)
    {
        if (run.journeyLog == null) run.journeyLog = new List<string>();
        run.journeyLog.Add(entry);
        while (run.journeyLog.Count > 8) run.journeyLog.RemoveAt(0);
    }
}
