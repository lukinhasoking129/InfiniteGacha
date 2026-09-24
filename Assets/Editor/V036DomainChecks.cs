using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Regression checks for contextual floor arcs, the Valemural operation and
/// recoverable mounts. All assertions use deterministic domain state.
public static class V036DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.36.0")]
    public static void RunMenu() { Debug.Log("[v0.36] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.36] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        var save = new GameSaveData
        {
            worldSeed = 360010, tutorialCompleted = true, tutorialStage = (int)TutorialStage.Completed,
            highestTowerFloor = 9, selectedTowerFloor = 10
        };
        WorldGenerationRules.UpgradeSave(save);
        foreach (int floor in new[] { 5, 6, 8, 9 }) TowerRules.Record(save, floor, true).clears = 1;
        TowerFloorRecord tenth = TowerRules.Record(save, 10, true);
        string intel = TowerRules.PreEntryIntel(save, 10);
        Check(tenth.narrativeArcId == "ashes_valemural" && tenth.objectiveType == MissionObjectiveType.Defense &&
            tenth.objectivePhaseCount == 1, "O décimo andar não preservou a definição contextual fixa.", ref checks);
        Check(intel.Contains("Valemural") && intel.Contains("Andar 5") && intel.Contains("Andar 6") &&
            intel.Contains("Andar 8") && intel.Contains("Andar 9") && intel.Contains("ponte"),
            "O dossiê prévio não agregou as pistas descobertas nos andares anteriores.", ref checks);
        foreach (int floor in new[] { 14, 17, 19 }) TowerRules.Record(save, floor, true).clears = 1;
        TowerFloorRecord twentieth = TowerRules.Record(save, 20, true);
        string secondArcIntel = TowerRules.PreEntryIntel(save, 20);
        Check(twentieth.narrativeArcId == "grave_dawn" && twentieth.objectiveType == MissionObjectiveType.Simultaneous &&
            secondArcIntel.Contains("Andar 14") && secondArcIntel.Contains("Andar 17") && secondArcIntel.Contains("Andar 19") &&
            secondArcIntel.Contains("funerário"), "O segundo arco não conectou suas pistas à missão especial final.", ref checks);

        var party = new List<HeroInstance>();
        for (int i = 0; i < 10; i++)
        {
            var hero = new HeroInstance
            {
                instanceId = "valemural-" + i, displayName = "Defensor " + (i + 1), profession = "Guarda",
                role = i % 3 == 0 ? HeroRole.Ranger : HeroRole.Vanguard, starGrade = 3, level = 15,
                maxHealth = 180, currentHealth = 180, strength = 34, intelligence = 18, resistance = 31,
                agility = 28, focus = 22, willpower = 30, morale = 82, courage = 78, teamwork = 75, isAlive = true
            };
            HeroIdentityRules.UpgradeHero(hero);
            party.Add(hero);
            save.heroes.Add(hero);
        }
        MissionRun run = MissionSimulation.Create(party, tenth.seed, 10, save);
        Check(MissionSimulation.IsValemuralDefense(run) && run.heroesUnseenByNpcs && run.splitDeployment &&
            run.secondTeamStartIndex == 5 && run.alliedNpcInitial == 500 && run.enemyArmyInitial == 3240,
            "A operação não criou as duas frentes e os exércitos contextuais.", ref checks);
        Check(run.enemies.Count == 12 && run.enemies.Exists(enemy => enemy.mounted) &&
            run.enemies.Exists(enemy => enemy.enemyVariant == EnemyVariant.Ogre),
            "A representação tática não inclui goblins montados e ogros.", ref checks);
        Check(run.mountOpportunities != null && run.mountOpportunities.Count >= 2,
            "Valemural não ofereceu montarias recuperáveis no cenário.", ref checks);

        MountOpportunityState horse = run.mountOpportunities[0];
        CombatUnit rider = run.heroes[0];
        rider.x = horse.x; rider.z = horse.z; rider.trainedRider = false;
        MissionSimulation.Step(run, 0.01f, 0, 0, false, false, false);
        Check(horse.claimed && rider.mounted && rider.capturedMountType == horse.mountType && rider.mountControlPenaltyPercent > 0,
            "Um herói sem Hipismo não conseguiu tomar a montaria com penalidade.", ref checks);

        float cityX, cityZ, bridgeX, bridgeZ;
        MissionSimulation.ValemuralCityAnchor(run, out cityX, out cityZ);
        MissionSimulation.ValemuralBridgeAnchor(run, out bridgeX, out bridgeZ);
        for (int i = 0; i < run.heroes.Count; i++)
        {
            run.heroes[i].x = (i < 5 ? cityX : bridgeX) + (i % 5 - 2) * 0.7f;
            run.heroes[i].z = i < 5 ? cityZ : bridgeZ;
        }
        MissionObjectiveOutcome outcome = MissionObjectiveOutcome.Ongoing;
        for (int second = 0; second < 60 && outcome == MissionObjectiveOutcome.Ongoing; second++)
            outcome = MissionObjectiveRules.Step(run, 1f);
        Check(outcome == MissionObjectiveOutcome.Completed && run.strongReinforcementsArrived &&
            run.bridgeIntegrity > 0 && run.objectiveIntegrity > 0,
            "A ponte e a cidade não liberaram os reforços após sustentarem as duas frentes.", ref checks);
        Check(MissionObjectiveRules.Status(run).Contains("GUARDAS") && MissionObjectiveRules.Status(run).Contains("HORDA") &&
            MissionObjectiveRules.Dossier(run).Contains("invisíveis"),
            "O HUD/dossiê especial não comunica exércitos e condição espectral.", ref checks);

        TowerRules.CompleteBattle(run);
        save.activeMission = run; save.missionInProgress = true;
        Check(run.phase == MissionPhase.Victory && CampaignRules.SettleMission(save, out string message) &&
            party[0].ownedMountType == horse.mountType && message.Contains(horse.mountType),
            "A montaria capturada não foi preservada no retorno ao Nexus.", ref checks);

        MissionRun replay = MissionSimulation.Create(party, tenth.seed, 10, save);
        Check(replay.enemyArmyInitial == 3240 && replay.alliedNpcInitial == 500 && replay.enemies.Count == 12 &&
            replay.specialMissionTitle == run.specialMissionTitle,
            "O replay reescreveu forças, oposição ou contexto do andar especial.", ref checks);
        return checks;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
