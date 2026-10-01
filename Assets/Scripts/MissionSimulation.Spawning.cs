using System;
using System.Collections.Generic;

public static partial class MissionSimulation
{
    static void SpawnWave(MissionRun run)
    {
        run.enemies.Clear();
        run.selectedEnemyId = null;
        int roomPressure = run.currentRoomType == TowerRoomType.Boss ? 2 : run.currentRoomType == TowerRoomType.Elite ? 1 : 0;
        var random = new DeterministicRandom(unchecked(run.seed + run.currentNodeId * 97 + run.wave * 1237));
        // Tower opposition belongs to the floor seed, not to the currently
        // selected party. Replaying with another team must not rewrite it.
        int count = IsValemuralDefense(run) ? 12 : run.isTutorial ? 2 : run.isTutorialFirstFloor ? 3 : run.floor == 1 ?
            2 + random.Range(0, 2) + roomPressure : run.floor == 2 ? 3 + roomPressure : run.floor <= 3 ?
            3 + random.Range(0, 2) + roomPressure + Math.Max(0, run.enemyCountBonus) : run.floor <= 10 ?
            4 + random.Range(0, 2) + roomPressure + Math.Max(0, run.enemyCountBonus) :
            2 + random.Range(0, 2) + run.wave + roomPressure + Math.Max(0, run.enemyCountBonus);
        bool hasCommander = !run.isTutorial && !run.isTutorialFirstFloor && !DailyDungeonRules.IsGathering(run) && run.floor >= 15 &&
            (run.isSpecialMission || random.Range(0, 100) < Math.Min(82, 22 + run.floor));
        for (int i = 0; i < count; i++)
        {
            int kind = (i + random.Range(0, 3)) % 3;
            bool elite = run.currentRoomType == TowerRoomType.Boss && run.wave == run.totalWaves && i == count - 1;
            int difficulty = Math.Max(0, run.floor - 1) * 4 + Math.Max(0, run.currentDepth - 1) * 3 + roomPressure * 6 +
                (TowerRules.DifficultyTier(run.floor) - 1) * 12;
            bool commander = hasCommander && i == count - 1;
            EnemyVariant variant = IsValemuralDefense(run) && i >= count - 2 ? EnemyVariant.Ogre :
                ChooseEnemyVariant(run, random, i, elite, commander);
            int hp = elite ? 105 + difficulty * 3 : run.isTutorial ? 24 + i * 4 :
                (run.floor <= 5 ? 36 + run.wave * 10 : 39 + run.wave * 11) + difficulty + (kind == 2 ? (run.floor <= 5 ? 14 : 18) : 0);
            if (commander) hp = hp * 135 / 100;
            if (variant == EnemyVariant.Ogre || variant == EnemyVariant.MotherSpider || variant == EnemyVariant.SiegeAutomaton) hp = hp * 145 / 100;
            hp = Math.Max(1, hp * Math.Max(1, run.enemyHealthPercent) / 100);
            if (!run.isTutorial && !run.isTutorialFirstFloor && !DailyDungeonRules.IsGathering(run))
            {
                if (run.floor == 1) hp = Math.Max(12, hp * 84 / 100);
                else if (run.floor == 2) hp = Math.Max(16, hp * 92 / 100);
            }
            float centerX = run.openWorld ? run.stageCenterX : 0f;
            float centerZ = run.openWorld ? run.stageCenterZ : 0f;
            float x = centerX + (i - (count - 1) * 0.5f) * 2.8f;
            float z = centerZ + (run.openWorld ? 3.8f : 5.5f);
            if (IsValemuralDefense(run))
            {
                float postX, postZ;
                if (i % 2 == 0) ValemuralCityAnchor(run, out postX, out postZ);
                else ValemuralBridgeAnchor(run, out postX, out postZ);
                x = postX + (i % 4 - 1.5f) * 2.5f;
                z = postZ + 8f + (i / 4) * 1.4f;
            }
            if (run.wave == 2)
            {
                x = run.openWorld ? centerX + (i % 2 == 0 ? -5f : 5f) : (i % 2 == 0 ? -9 : 9);
                z = centerZ + (i / 2) * 2;
            }
            EquipmentRank enemyRank = RankedMaterialRules.RankForFloor(run.floor);
            int rankBonus = (int)enemyRank * 2 + (elite ? 2 : 0);
            int tactics = Math.Max(0, TowerRules.DifficultyTier(run.floor) - 1 + (elite ? 1 : 0));
            bool humanoidFaction = run.enemyArchetype != WorldEnemyArchetype.Wolves && run.enemyArchetype != WorldEnemyArchetype.Slimes &&
                run.enemyArchetype != WorldEnemyArchetype.GiantInsects && run.enemyArchetype != WorldEnemyArchetype.FungalCreatures &&
                run.enemyArchetype != WorldEnemyArchetype.Harpies && run.enemyArchetype != WorldEnemyArchetype.Automatons;
            bool mounted = IsValemuralDefense(run) ? variant != EnemyVariant.Ogre && i < 9 :
                humanoidFaction && run.floor >= 20 && (elite || random.Range(0, 100) < Math.Min(38, 5 + run.floor / 3));
            int enemyLevel = Math.Max(1, run.floor + run.currentDepth - 1 + (elite ? 4 : 0) + (commander ? 3 : 0));
            string variantName = EnemyVariantName(run.enemyArchetype, variant);
            run.enemies.Add(new CombatUnit { id = "enemy-" + run.currentNodeId + "-" + run.wave + "-" + i,
                name = run.isTutorial ? "Inimigo desconhecido" : IsValemuralDefense(run) ?
                    (variant == EnemyVariant.Ogre ? "Ogro aríete" : mounted ? "Saqueador goblin montado" : "Infante goblin") : !string.IsNullOrEmpty(variantName) ? variantName :
                    commander ? "Líder " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) : mounted && elite ? "Guardião Montado" : elite ? "Guardião do andar" :
                    mounted ? "Cavaleiro " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) :
                    run.isTutorialFirstFloor ? WorldGenerationRules.BasicEnemyName(run.enemyArchetype, i) :
                    kind == 1 ? "Batedor " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) :
                    kind == 2 ? "Brutamontes " + WorldGenerationRules.EnemyFamilyName(run.enemyArchetype) :
                    WorldGenerationRules.BasicEnemyName(run.enemyArchetype, i),
                enemy = true, hp = hp + rankBonus * 3, maxHp = hp + rankBonus * 3,
                attack = EarlyFloorAttack(run, Math.Max(1, (elite ? 15 + run.floor * 2 : run.isTutorial ? 5 : (run.floor <= 5 ? 10 + run.wave : 11 + run.wave * 2) + difficulty / 3) * Math.Max(1, run.enemyAttackPercent) / 100) + rankBonus + (commander ? 2 : 0)),
                defense = (elite ? 4 + run.floor / 2 : (run.floor <= 5 ? 3 : 4) + run.floor / 3) + rankBonus + (commander ? 2 : 0),
                speed = (kind == 2 || elite ? 1.8f : 2.6f) + tactics * 0.06f + (mounted ? 0.72f : 0f),
                range = kind == 1 && !elite ? 6 : 1.6f, attackInterval = 1.5f,
                role = kind == 2 || elite ? HeroRole.Guardian : kind == 1 ? HeroRole.Ranger : HeroRole.Vanguard,
                weapon = kind == 1 ? HeroWeapon.Bow : kind == 2 ? HeroWeapon.Spear : HeroWeapon.Sword,
                armor = kind == 2 || elite ? HeroArmor.Plate : HeroArmor.Leather,
                race = run.isTutorial ? HeroRace.Revenant : WorldGenerationRules.EnemyRace(run.enemyArchetype),
                enemyArchetype = run.enemyArchetype,
                starGrade = run.isTutorial ? 1 : elite ? Math.Min(7, 1 + run.floor / 16) : Math.Min(6, 1 + run.floor / 20),
                equipmentRank = enemyRank, tacticsLevel = tactics,
                level = enemyLevel, enemyVariant = variant, enemyCommander = commander,
                mounted = mounted, trainedRider = mounted,
                mountType = mounted ? (IsValemuralDefense(run) ? "Lobo de Guerra Goblin" :
                    run.enemyArchetype == WorldEnemyArchetype.Orcs ? "Javali de Guerra" : "Corcel Sombrio") : null,
                visualSeed = unchecked(run.seed + run.currentNodeId * 997 + run.wave * 89 + i * 3571),
                x = Clamp(x, -MapHalfWidth(run) + 1f, MapHalfWidth(run) - 1f),
                z = Clamp(z, -MapHalfDepth(run) + 1f, MapHalfDepth(run) - 1f), attackCooldown = 0.6f + i * 0.15f });
        }
        CombatUnit leader = run.enemies.Find(enemy => enemy != null && enemy.enemyCommander);
        ConfigureEncounterOpposition(run);
        run.enemyLeaderId = leader == null ? null : leader.id;
        run.enemyOrder = SquadOrder.Advance;
        run.nextEnemyCommandAt = run.elapsed + 2.5f;
        run.lastEvent = CampaignEventText.Source("encounter", null, null, GameText.Arg("encounter", (run.isTutorial ? "PRIMEIRO COMBATE" : run.isTutorialFirstFloor ? "ANDAR 1 • PROVA GUIADA" : TowerRules.RoomName(run.currentRoomType))), GameText.Arg("terrain", BattlefieldRules.Name(run.battlefield)), GameText.Arg("wave", run.wave), GameText.Arg("totalWaves", run.totalWaves), GameText.Arg("tactic", (run.wave == 2 ? "inimigos nos flancos!" :
            run.currentRoomType == TowerRoomType.Boss && run.wave == run.totalWaves ? "o Guardião entrou em campo!" : "defenda sua formação.")));
    }

    static int EarlyFloorAttack(MissionRun run, int attack)
    {
        if (run == null || run.isTutorial || run.isTutorialFirstFloor || DailyDungeonRules.IsGathering(run)) return attack;
        if (run.floor == 1) return Math.Max(4, attack * 84 / 100);
        if (run.floor == 2) return Math.Max(5, attack * 92 / 100);
        return attack;
    }

    static EnemyVariant ChooseEnemyVariant(MissionRun run, DeterministicRandom random, int index, bool elite, bool commander)
    {
        if (run == null || run.floor < 6) return EnemyVariant.Standard;
        if (run.enemyArchetype == WorldEnemyArchetype.Goblins && (elite || commander || run.floor >= 12 && index == 0 && random.Range(0, 100) < 38))
            return run.floor >= 25 && random.Range(0, 100) < 35 ? EnemyVariant.Shaman : EnemyVariant.Ogre;
        if (run.enemyArchetype == WorldEnemyArchetype.GiantInsects && (elite || commander || run.floor >= 10 && index == 0 && random.Range(0, 100) < 42))
            return EnemyVariant.MotherSpider;
        if (run.enemyArchetype == WorldEnemyArchetype.Wolves && (elite || commander)) return EnemyVariant.PackAlpha;
        if (run.enemyArchetype == WorldEnemyArchetype.Undead && (elite || commander) && run.floor >= 18) return EnemyVariant.GraveKnight;
        if (run.enemyArchetype == WorldEnemyArchetype.Automatons && (elite || commander) && run.floor >= 22) return EnemyVariant.SiegeAutomaton;
        return EnemyVariant.Standard;
    }

    static string EnemyVariantName(WorldEnemyArchetype archetype, EnemyVariant variant)
    {
        switch (variant)
        {
            case EnemyVariant.Ogre: return "Ogro de guerra";
            case EnemyVariant.MotherSpider: return "Aranha-mãe";
            case EnemyVariant.Shaman: return "Xamã goblin";
            case EnemyVariant.PackAlpha: return "Lobo alfa";
            case EnemyVariant.GraveKnight: return "Cavaleiro sepulcral";
            case EnemyVariant.SiegeAutomaton: return "Autômato de cerco";
            default: return null;
        }
    }
}
