using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>Focused checks for v0.38 activity separation, replay economy and room reveal.</summary>
public static class V038DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.38.0")]
    public static void RunMenu() { Debug.Log("[v0.38] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.38] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        Check(typeof(RecoveryExperimentRules).GetMethod("TryTrain", BindingFlags.Public | BindingFlags.Static) == null,
            "O Mestre ainda possui uma ação pública para ordenar condicionamento por dor.", ref checks);

        var autonomy = SaveWithHero(6);
        HeroInstance willing = autonomy.heroes[0];
        willing.courage = willing.willpower = willing.summoningAcceptance = willing.masterApproval = 100;
        autonomy.trainingSupplies = 4;
        autonomy.campaignDay = 3;
        NexusBaseRules.EnsureLayout(autonomy);
        string autonomousMessage = RecoveryExperimentRules.ResolveAutonomousChoices(autonomy);
        Check(willing.lastSelfConditioningDay == 3 && autonomy.trainingSupplies == 2 && !string.IsNullOrWhiteSpace(autonomousMessage),
            "A escolha autônoma do herói não foi resolvida durante o descanso.", ref checks);

        var activities = SaveWithHero(10);
        string message;
        Check(CampaignRules.StartDailyMission(activities, out message) && activities.activeMission.isDailyMission &&
            !activities.activeMission.isDailyDungeon && !activities.activeMission.isExplorationDungeon,
            "Missão diária não é uma atividade própria.", ref checks);
        MissionSimulation.Retreat(activities.activeMission);
        Check(activities.activeMission.phase == MissionPhase.Active,
            "Missão diária permitiu a saída reservada às dungeons.", ref checks);
        activities.activeMission = null; activities.missionInProgress = false;
        Check(CampaignRules.StartDailyDungeon(activities, out message) && activities.activeMission.isDailyDungeon &&
            !activities.activeMission.isDailyMission && DailyDungeonRules.AllowsVoluntaryExit(activities.activeMission),
            "Dungeon diária não foi separada do contrato diário.", ref checks);
        activities.activeMission = null; activities.missionInProgress = false;

        Check(ExplorationDungeonRules.AvailableMilestones(activities).Count == 1 &&
            CampaignRules.StartExplorationDungeon(activities, 10, out message) && activities.activeMission.isExplorationDungeon &&
            activities.activeMission.enemies.Count > 0 && activities.activeMission.dailyResources.Count > 0,
            "Dungeon de exploração do décimo andar não foi criada com coleta e inimigos.", ref checks);
        MissionSimulation.Retreat(activities.activeMission);
        Check(activities.activeMission.phase == MissionPhase.Active,
            "Dungeon de exploração permitiu a retirada livre reservada à dungeon diária.", ref checks);
        Check(ExplorationDungeonRules.GemReward(10) > 4 &&
            RankedMaterialRules.DisplayName(ExplorationDungeonRules.AdvancementStoneFor(10)).Contains("Avanço"),
            "Exploração não possui recompensa superior e pedra de avanço.", ref checks);

        MissionRun original = new MissionRun { floor = 20, currentRoomType = TowerRoomType.Elite };
        MissionRun replay = new MissionRun { floor = 20, currentRoomType = TowerRoomType.Elite, replayingFloor = true };
        Check(TowerRules.MaterialReward(original) == TowerRules.MaterialReward(replay),
            "Replay continua reduzindo materiais do mesmo andar.", ref checks);
        Check(TowerRules.MaterialReward(new MissionRun { floor = 20, currentRoomType = TowerRoomType.Elite, isSpecialMission = true }) >
            TowerRules.MaterialReward(original), "Missão especial não paga mais materiais que um andar comum.", ref checks);

        var naming = SaveWithHero(9);
        NexusNamingRules.EnsureName(naming);
        Check(NexusNamingRules.DisplayName(naming) == "SALA DE ESPERA", "Nome verdadeiro apareceu antes do andar 10.", ref checks);
        naming.highestTowerFloor = 10;
        Check(NexusNamingRules.DisplayName(naming).StartsWith("NEXUS ") && NexusNamingRules.IsRevealed(naming),
            "Nome verdadeiro não foi revelado depois do andar 10.", ref checks);

        var floorSave = SaveWithHero(2);
        MissionRun floorOne = MissionSimulation.Create(new List<HeroInstance> { floorSave.heroes[0] }, TowerRules.StableFloorSeed(floorSave, 1), 1, floorSave);
        MissionRun floorTwo = MissionSimulation.Create(new List<HeroInstance> { floorSave.heroes[0] }, TowerRules.StableFloorSeed(floorSave, 2), 2, floorSave);
        Check(floorOne.enemies.Count <= 3 && floorTwo.enemies.Count <= 4,
            "Os dois primeiros andares ainda geram grupos excessivos.", ref checks);
        return checks;
    }

    static GameSaveData SaveWithHero(int highestFloor)
    {
        var hero = new HeroInstance
        {
            instanceId = "v038-hero-" + highestFloor, displayName = "Aren Vhal", isAlive = true,
            level = 6, starGrade = 2, maxHealth = 120, currentHealth = 120,
            strength = 22, intelligence = 14, resistance = 20, agility = 18,
            attack = 22, defense = 20, focus = 14, willpower = 40, courage = 40,
            teamwork = 55, morale = 70, summoningAcceptance = 65, masterApproval = 40,
            skills = new List<string>(), abilities = new List<HeroSkillInstance>(), traits = new List<HeroTraitInstance>(),
            bonds = new List<HeroBond>(), aptitudes = new List<HeroAptitudeInstance>(),
            weaponAffinities = new List<HeroWeaponAffinity>(), weaponPractice = new List<HeroWeaponPractice>(),
            missionHistory = new List<HeroMissionRecord>()
        };
        var save = new GameSaveData
        {
            tutorialCompleted = true, tutorialStage = (int)TutorialStage.Completed,
            introductionCleared = true, highestTowerFloor = highestFloor, selectedTowerFloor = Math.Max(1, highestFloor),
            worldSeed = 380038, campaignDay = 2,
            heroes = new List<HeroInstance> { hero }, partyHeroIds = new List<string> { hero.instanceId },
            nexusBuildings = new List<NexusBuildingState>
            {
                new NexusBuildingState { instanceId = "core", type = NexusBuildingType.NexusCore, level = 10 },
                new NexusBuildingState { instanceId = "inn", type = NexusBuildingType.Inn, level = 3 }
            }
        };
        return save;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
