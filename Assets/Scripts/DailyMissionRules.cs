using System;

/// <summary>A compact combat contract, separate from the repeatable gathering dungeon.</summary>
public static class DailyMissionRules
{
    public static bool Available(GameSaveData save) => save != null && save.tutorialCompleted && save.highestTowerFloor >= 5;
    public static bool CompletedToday(GameSaveData save) => CompletedToday(save, DungeonActivityRules.Clock);
    public static bool CompletedToday(GameSaveData save, IDungeonClock clock) => ReturnRules.Enabled(save) ?
        save.returnLoop.lastContractDay >= DungeonActivityRules.Day(ReturnRules.Now(save, clock)) : save != null && save.dailyMissionCompletedDay >= save.campaignDay;
    public static int DateKey(GameSaveData save, IDungeonClock clock) => ReturnRules.Enabled(save) ?
        DungeonActivityRules.Day(ReturnRules.Now(save, clock)) : save.campaignDay;

    public static void Configure(MissionRun run, GameSaveData save)
    {
        if (run == null || save == null) return;
        run.isDailyMission = true;
        run.isDailyDungeon = false;
        run.isExplorationDungeon = false;
        run.isSpecialMission = false;
        run.specialMissionId = null;
        run.specialMissionTitle = "CONTRATO DIÁRIO";
        run.specialMissionContext = "Uma tarefa curta emitida para este dia; não é uma dungeon de coleta.";
        run.objectiveStage = 0;
        run.objectiveStageCount = 1;
        run.currentRoomType = TowerRoomType.Battle;
        run.totalWaves = 1;
        run.replayingFloor = false;
        run.rewardPreviewText = "Contrato diário: ouro, materiais de construção e uma pequena quantia de gemas.";
        run.knownInformation = "MISSÃO DIÁRIA • contrato de combate único do dia.\nOBJETIVO • " + run.primaryObjectiveText +
            "\nRETIRADA • indisponível após a entrada, como nos andares da Torre.";
        run.lastEvent = CampaignEventText.Source("contractOpen");
        run.briefingAcknowledged = false;
        if (run.enemies != null)
        {
            for (int i = 0; i < run.enemies.Count; i++)
            {
                CombatUnit enemy = run.enemies[i];
                if (enemy == null) continue;
                enemy.name = "Alvo do contrato " + (i + 1);
                enemy.hp = enemy.maxHp = Math.Max(18, enemy.maxHp * 9 / 10);
            }
        }
    }
}
