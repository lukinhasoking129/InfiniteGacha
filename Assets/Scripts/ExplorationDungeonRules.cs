using System;
using System.Collections.Generic;

/// <summary>
/// One-time hostile gathering expeditions unlocked at every tenth cleared
/// floor. Unlike daily dungeons, their guardians actively hunt the party.
/// </summary>
public static class ExplorationDungeonRules
{
    static readonly RankedMaterialKind[] RareMaterials =
    {
        RankedMaterialKind.TemperedSteel, RankedMaterialKind.EtherCrystal,
        RankedMaterialKind.MoonSilver, RankedMaterialKind.LifeTreeWood,
        RankedMaterialKind.DragonScale, RankedMaterialKind.StarMetal
    };

    public static bool IsUnlocked(GameSaveData save, int milestone) => save != null && milestone >= 10 && milestone <= 100 &&
        milestone % 10 == 0 && save.highestTowerFloor >= milestone;

    public static bool IsCompleted(GameSaveData save, int milestone) => save != null &&
        save.completedExplorationDungeons != null && save.completedExplorationDungeons.Contains(milestone);

    public static List<int> AvailableMilestones(GameSaveData save)
    {
        var result = new List<int>();
        if (save == null) return result;
        for (int floor = 10; floor <= Math.Min(100, save.highestTowerFloor); floor += 10)
            if (!IsCompleted(save, floor)) result.Add(floor);
        return result;
    }

    public static int GemReward(int milestone) => 35 + Math.Max(10, milestone) * 2;

    public static RankedMaterialKind RareMaterialFor(GameSaveData save, int milestone)
    {
        int seed = unchecked((save == null ? 0 : save.worldSeed) ^ milestone * 104729);
        int tier = Math.Max(0, Math.Min(RareMaterials.Length - 1, milestone / 20));
        int range = Math.Max(1, Math.Min(RareMaterials.Length, tier + 2));
        int index = seed == int.MinValue ? 0 : Math.Abs(seed) % range;
        return RareMaterials[index];
    }

    public static RankedMaterialKind AdvancementStoneFor(int milestone) => milestone >= 70 ?
        RankedMaterialKind.AdvancementStoneHigh : milestone >= 30 ?
        RankedMaterialKind.AdvancementStoneMid : RankedMaterialKind.AdvancementStoneLow;

    public static void Configure(MissionRun run, GameSaveData save, int milestone)
    {
        if (run == null || save == null) return;
        var random = new DeterministicRandom(unchecked(save.worldSeed ^ milestone * 982451653 ^ 0x45A10E));
        run.isDailyMission = false;
        run.isDailyDungeon = false;
        run.isExplorationDungeon = true;
        run.explorationMilestoneFloor = milestone;
        run.isSpecialMission = false;
        run.specialMissionId = null;
        run.towerMode = false;
        run.openWorld = true;
        run.openWorldVersion = TowerRules.CurrentOpenWorldVersion;
        run.objectiveStage = 0;
        run.objectiveStageCount = 1;
        run.currentDepth = 1;
        run.currentRoomType = TowerRoomType.Elite;
        run.mapHalfWidth = 34f;
        run.mapHalfDepth = 25f;
        run.extractionX = -29f;
        run.extractionZ = -21f;
        run.dailyDungeonType = (DailyDungeonType)(milestone / 10 % Enum.GetValues(typeof(DailyDungeonType)).Length);
        run.dailyDungeonDifficulty = milestone >= 80 ? DailyDungeonDifficulty.Infernal : milestone >= 50 ?
            DailyDungeonDifficulty.Extreme : milestone >= 30 ? DailyDungeonDifficulty.Hard : DailyDungeonDifficulty.Normal;
        run.dailyMaterialKind = RareMaterialFor(save, milestone);
        run.dailyMaterialRank = RankedMaterialRules.FixedRank(run.dailyMaterialKind);
        run.dailyMaterialTarget = Math.Min(18, 7 + milestone / 10);
        run.dailyMaterialDelivered = 0;
        run.objectiveType = MissionObjectiveType.Gathering;
        run.objectiveInitialized = true;
        run.objectiveProgress = 0;
        run.objectiveTarget = run.dailyMaterialTarget;
        run.phase = MissionPhase.Active;
        run.briefingAcknowledged = false;
        run.missionConditionRevealed = true;
        run.enemyBehaviorRevealed = true;
        run.battlefield = milestone % 30 == 0 ? BattlefieldType.Cavern : milestone % 20 == 0 ? BattlefieldType.Forest : BattlefieldType.Ruins;
        run.missionMapName = "DUNGEON DE EXPLORAÇÃO • MARCO " + milestone;
        run.enemyFactionName = "Guardiões do veio raro";
        run.primaryObjectiveText = "Colete e entregue " + run.dailyMaterialTarget + " depósitos raros e derrote os guardiões.";
        run.optionalObjectiveText = "Mapeie o território sem perder integrantes.";
        run.failureConditionText = "Toda a equipe morrer. Após a entrada, o portal só reabre com coleta e guardiões concluídos.";
        run.rewardPreviewText = RankedMaterialRules.MaterialLabel(run.dailyMaterialKind) + ", " +
            RankedMaterialRules.MaterialLabel(AdvancementStoneFor(milestone)) + " e " + GemReward(milestone) + " gemas.";
        run.knownInformation = run.missionMapName + " • EXPEDIÇÃO ÚNICA\nOBJETIVO • " + run.primaryObjectiveText +
            "\nAMEAÇA • inimigos ativos protegem materiais raros.\nRETIRADA • indisponível após a entrada.\nRECOMPENSA • " + run.rewardPreviewText;
        run.lastEvent = CampaignEventText.Source("explorationOpen");
        run.dailyResources = new List<DailyResourceState>();
        for (int i = 0; i < run.dailyMaterialTarget; i++)
        {
            float x = random.Range(-250, 301) / 10f;
            float z = random.Range(-185, 221) / 10f;
            if (x < -20f && z < -14f) x += 14f;
            run.dailyResources.Add(new DailyResourceState { x = x, z = z });
        }
        int guardianCount = Math.Min(9, 3 + milestone / 20);
        if (run.enemies == null) run.enemies = new List<CombatUnit>();
        while (run.enemies.Count > guardianCount) run.enemies.RemoveAt(run.enemies.Count - 1);
        while (run.enemies.Count < guardianCount)
            run.enemies.Add(new CombatUnit { enemy = true, id = "exploration-guardian-" + run.enemies.Count });
        for (int i = 0; i < run.enemies.Count; i++)
        {
            CombatUnit enemy = run.enemies[i];
            DailyResourceState deposit = run.dailyResources[(i * 2 + 1) % run.dailyResources.Count];
            enemy.id = "exploration-" + milestone + "-" + i;
            enemy.name = i == run.enemies.Count - 1 ? "Guardião maior da exploração" : "Guardião da exploração " + (i + 1);
            enemy.enemy = true;
            enemy.enemyArchetype = save.worldEnemyArchetype;
            enemy.role = i % 3 == 1 ? HeroRole.Ranger : i % 3 == 2 ? HeroRole.Guardian : HeroRole.Vanguard;
            enemy.weapon = enemy.role == HeroRole.Ranger ? HeroWeapon.Bow : enemy.role == HeroRole.Guardian ? HeroWeapon.Spear : HeroWeapon.Sword;
            enemy.armor = enemy.role == HeroRole.Guardian ? HeroArmor.Plate : HeroArmor.Leather;
            enemy.level = Math.Max(5, milestone);
            enemy.starGrade = Math.Min(7, 1 + milestone / 20);
            enemy.maxHp = enemy.hp = 45 + milestone * 3 + (i == run.enemies.Count - 1 ? 60 : 0);
            enemy.attack = 10 + milestone / 3;
            enemy.defense = 3 + milestone / 10;
            enemy.speed = enemy.role == HeroRole.Guardian ? 2f : 2.6f;
            enemy.range = enemy.role == HeroRole.Ranger ? 6f : 1.7f;
            enemy.attackInterval = 1.35f;
            enemy.visualSeed = unchecked(run.seed + i * 3571);
            enemy.x = deposit.x + 1.5f;
            enemy.z = deposit.z + 1.2f;
        }
        WorldEncounterRules.ApplyDungeon(save, run);
        for (int i = 0; i < run.heroes.Count; i++)
        {
            run.heroes[i].x = run.extractionX + (i % 3) * 1.4f;
            run.heroes[i].z = run.extractionZ + (i / 3) * 1.4f;
            run.heroes[i].dailyMaterialCarry = 0;
        }
    }
}
