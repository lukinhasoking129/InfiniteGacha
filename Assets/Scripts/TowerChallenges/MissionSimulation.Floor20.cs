using System;
using System.Collections.Generic;

public static partial class MissionSimulation
{
    public static void InitializeFloor20(MissionRun run)
    {
        var state = run.encounter;
        var boss = state.boss;
        run.towerMode = run.openWorld = run.isSpecialMission = true;
        run.openWorldVersion = TowerRules.CurrentOpenWorldVersion;
        run.objectiveStageCount = 3; run.currentDepth = 1; run.currentNodeId = 10;
        run.currentRoomType = TowerRoomType.Boss; run.totalWaves = 1;
        run.mapHalfWidth = 25; run.mapHalfDepth = 18; run.mapScale = MissionMapScale.Standard;
        run.stageCenterX = run.stageCenterZ = 0;
        run.extractionX = 0; run.extractionZ = -16;
        run.battlefield = BattlefieldType.Ruins;
        run.objectiveType = run.fixedFloorObjective = MissionObjectiveType.Boss;
        run.objectiveInitialized = true; run.objectiveTarget = boss.health;
        run.visibilityPercent = 100; run.missionConditionRevealed = true;
        run.specialMissionId = "unique_guardian_20";
        run.specialMissionTitle = GameText.GetSource("tower58.title");
        run.specialMissionContext = GameText.GetSource("tower58.context");
        run.primaryObjectiveText = GameText.GetSource("tower58.goal");
        run.optionalObjectiveText = GameText.GetSource("tower58.optional");
        run.failureConditionText = GameText.GetSource("tower58.failure");
        run.knownInformation = GameText.GetSource("tower58.briefing");
        run.discoveredInformation = GameText.GetSource("tower58.immune");
        run.missionMapName = GameText.GetSource("tower58.map");
        run.enemyFactionName = boss.name;
        run.twinGoddessStatueMode = 3;
        run.tacticalObstacles = new List<TacticalObstacleState>();
        run.nodes = new List<TowerNode> { new TowerNode { id = 10, depth = 1, roomType = TowerRoomType.Boss } };
        state.bossId = "unique-boss-20";
        state.points.Add(new EncounterCapturePoint { id = "immunity", x = -10, z = 4 });
        state.points.Add(new EncounterCapturePoint { id = "ward", x = 10, z = 4 });
        state.points.Add(new EncounterCapturePoint { id = "divine", x = 10, z = -8 });
        state.immunities.Add(new ObjectiveImmunityState { targetId = state.bossId, causeKey = "tower58.immune",
            requiredPointIds = new List<string> { "immunity" } });
        var random = new DeterministicRandom(boss.seed ^ 0x58D1);
        int[] patterns = { 0, 4, 8, 5, 2, 1, 3, 6, 7 };
        int offset = random.Range(0, 4);
        for (int i = 0; i < 5; i++) state.blessingPattern.Add(patterns[(i + offset) % patterns.Length]);
        for (int index = 0; index < 3; index++)
        {
            int first = index * PartySelection.Capacity;
            int count = Math.Min(PartySelection.Capacity, Math.Max(0, run.heroes.Count - first));
            state.teams.Add(new EncounterTeamState { firstHero = first, count = count, deployed = index == 0, assignment = index });
            for (int n = 0; n < count; n++)
            {
                CombatUnit hero = run.heroes[first + n];
                hero.x = index == 0 ? (n - 2) * 1.7f : (index == 1 ? -30 : 30);
                hero.z = index == 0 ? -3 - n % 2 * 1.7f : -22;
            }
        }
        run.enemies.Clear();
        run.enemies.Add(new CombatUnit
        {
            id = state.bossId, name = boss.name, enemy = true, enemyCommander = true,
            hp = boss.health, maxHp = boss.health, attack = boss.attack, defense = boss.defense,
            level = boss.level, visualSeed = boss.visualSeed, role = HeroRole.Guardian,
            enemyVariant = EnemyVariant.SiegeAutomaton, enemyArchetype = boss.formId == "carapace" ? WorldEnemyArchetype.GiantInsects :
                boss.formId == "winged" ? WorldEnemyArchetype.Harpies : boss.formId == "horned" ? WorldEnemyArchetype.Orcs : WorldEnemyArchetype.FungalCreatures,
            weapon = HeroWeapon.Mace, armor = HeroArmor.Plate, x = 0, z = 5,
            range = boss.skillId == "storm_brood" ? 5f : 2.6f, speed = 1.8f, attackInterval = 2.3f,
            specialEffectId = boss.skillId == "venom_brood" ? "poison" : boss.skillId == "storm_brood" ? "lightning" :
                boss.skillId == "flame_brood" ? "flame" : null, specialEffectPower = boss.skillId == "stone_brood" ? 0 : 5,
            morale = 90, energy = 100, maxEnergy = 100, sanity = 100, maxSanity = 100,
            discipline = 95, leadership = 95, tacticsLevel = 5, equipmentRank = EquipmentRank.A
        });
        run.enemyLeaderId = state.bossId;
        run.lastEvent = run.knownInformation;
    }

    static void StepFloor20(MissionRun run, float dt, float moveX, float moveZ, bool attacking, bool skill, bool automatic)
    {
        var state = run.encounter;
        run.elapsed += dt; run.objectiveElapsed += dt;
        state.blessingRemaining = Math.Max(0, state.blessingRemaining - dt);
        foreach (var hero in run.heroes) if (TowerChallengeRules.IsDeployed(run, hero)) Timers(run, hero, dt);
        foreach (var enemy in run.enemies) Timers(run, enemy, dt);
        StepEncounterPoison(run, dt);
        CombatUnit leader = Controlled(run);
        if (leader == null || !TowerChallengeRules.IsDeployed(run, leader))
        {
            leader = run.heroes.Find(h => h.hp > 0 && TowerChallengeRules.IsDeployed(run, h));
            if (leader != null) run.controlledId = leader.id;
        }
        if (leader == null || run.elapsed >= TowerChallengeContent.Data.missionSeconds)
        { FailFloor20(run); return; }
        CombatUnit boss = run.enemies.Find(e => e.id == state.bossId);
        if (boss.hp <= 0)
        { CompleteFloor20(run); return; }
        foreach (EncounterTeamState team in state.teams)
        {
            if (!team.deployed) continue;
            CombatUnit teamLeader = null;
            for (int n = 0; n < team.count; n++)
            { var candidate = run.heroes[team.firstHero + n]; if (candidate.hp > 0) { teamLeader = candidate; break; } }
            for (int n = 0; n < team.count; n++)
            {
                CombatUnit hero = run.heroes[team.firstHero + n];
                if (hero.hp <= 0 || hero.dead || hero.nearDeath) continue;
                if (hero != teamLeader) UpdateDisobedience(run, hero, teamLeader);
                if (hero.refusalTime > 0) continue;
                CombatUnit target = team.assignment == 0 ? boss : Nearest(hero, run.enemies);
                if (hero == leader && !automatic)
                {
                    float length = (float)Math.Sqrt(moveX * moveX + moveZ * moveZ);
                    if (length > .01f) Move(run, hero, hero.x + moveX / length, hero.z + moveZ / length, dt);
                    if (attacking) BasicAttack(run, hero, target);
                    if (skill) UseSkill(run, hero, target);
                    continue;
                }
                if (run.order == SquadOrder.DefendPosition && run.masterFormationLockUntil > run.elapsed)
                { BasicAttack(run, hero, target); UseSkill(run, hero, target); continue; }
                if (team.assignment == 0)
                    MoveToCombatRange(run, hero, boss, EffectiveRange(run, hero) * AiRangeFactor(hero, teamLeader), dt);
                else
                {
                    string pointId = team.assignment == 1 ? "immunity" : n < 3 ? "ward" : "divine";
                    EncounterCapturePoint point = TowerChallengeRules.Point(run, pointId);
                    Move(run, hero, point.x + (n % 3 - 1) * 1.25f, point.z + (n % 2 == 0 ? .65f : -.65f), dt);
                }
                BasicAttack(run, hero, target); UseSkill(run, hero, target);
            }
        }
        foreach (var enemy in run.enemies)
        {
            if (enemy.hp <= 0) continue;
            CombatUnit target = NearestDeployedHero(run, enemy);
            if (target == null) continue;
            if (!string.IsNullOrEmpty(enemy.pendingTargetId))
            {
                enemy.windup -= dt;
                if (enemy.windup <= 0)
                {
                    var pending = run.heroes.Find(h => h.id == enemy.pendingTargetId && h.hp > 0);
                    if (pending != null && Distance(enemy, pending) <= EffectiveRange(run, enemy) + .5f) Hit(run, enemy, pending, enemy.attack);
                    enemy.pendingTargetId = null; enemy.attackCooldown = enemy.attackInterval;
                }
            }
            else if (Distance(enemy, target) > EffectiveRange(run, enemy))
                MoveToCombatRange(run, enemy, target, EffectiveRange(run, enemy), dt);
            else if (enemy.attackCooldown <= 0)
            { enemy.pendingTargetId = target.id; enemy.windup = enemy == boss ? 1.1f : .45f; }
        }
        ResolveUnitOverlaps(run);
        UpdateCapturePoints(run, dt);
        if (state.phase == 1 && boss.hp * 100 / boss.maxHp <= 60)
        {
            state.phase = 2; run.objectiveStage = 1; run.currentDepth = 2;
            run.enemyBehaviorRevealed = true;
            state.immunities[0].requiredPointIds.Add("ward");
            run.lastEvent = GameText.GetSource("tower58.phase2");
        }
        if (state.phase == 2 && boss.hp * 100 / boss.maxHp <= 25)
        { state.phase = 3; run.objectiveStage = 2; run.currentDepth = 3; boss.attackInterval = 1.75f; run.lastEvent = GameText.GetSource("tower58.phase3"); }
        if (run.elapsed >= state.nextSpawnAt)
        {
            state.nextSpawnAt += TowerChallengeContent.Data.spawnInterval;
            SpawnFloor20Minions(run);
        }
        run.objectiveProgress = boss.maxHp - boss.hp;
        run.discoveredConditionMask |= 1 << (state.phase - 1);
        if (run.enemyBehaviorRevealed) run.discoveredEnemyMask |= 1 << (state.phase - 1);
        if (boss.hp <= 0) CompleteFloor20(run);
    }
    static CombatUnit NearestDeployedHero(MissionRun run, CombatUnit enemy)
    {
        CombatUnit result = null; float closest = float.MaxValue;
        foreach (var hero in run.heroes)
        {
            if (hero.hp <= 0 || !TowerChallengeRules.IsDeployed(run, hero)) continue;
            float distance = Distance(hero, enemy);
            if (distance < closest) { closest = distance; result = hero; }
        }
        return result;
    }
    static void UpdateCapturePoints(MissionRun run, float dt)
    {
        foreach (var point in run.encounter.points)
        {
            int heroes = 0, enemies = 0;
            foreach (var hero in run.heroes)
                if (hero.hp > 0 && !hero.nearDeath && hero.refusalTime <= 0 && TowerChallengeRules.IsDeployed(run, hero) &&
                    TowerChallengeDistance(hero.x, hero.z, point.x, point.z) < 3.8f) heroes++;
            foreach (var enemy in run.enemies)
                if (enemy.hp > 0 && TowerChallengeDistance(enemy.x, enemy.z, point.x, point.z) < 3.8f) enemies++;
            point.contested = enemies > 0 && heroes > 0;
            float change = heroes > enemies ? dt * 100 / TowerChallengeContent.Data.captureSeconds :
                enemies > heroes ? -dt * 9 : 0;
            point.progress = Math.Max(0, Math.Min(100, point.progress + change));
            if (!point.captured && point.progress >= 100) point.captured = true;
            if (point.captured && point.progress <= 0) point.captured = false;
        }
    }
    static float TowerChallengeDistance(float x, float z, float bx, float bz)
    { float dx = x - bx, dz = z - bz; return (float)Math.Sqrt(dx * dx + dz * dz); }
    static void SpawnFloor20Minions(MissionRun run)
    {
        int alive = run.enemies.FindAll(e => e.hp > 0 && e.id != run.encounter.bossId).Count;
        int count = Math.Min(run.encounter.phase + 1, TowerChallengeContent.Data.maximumLivingMinions - alive);
        for (int n = 0; n < count; n++)
        {
            int sequence = ++run.encounter.spawnSequence;
            var random = new DeterministicRandom(unchecked(run.encounter.boss.seed ^ sequence * 104729));
            var point = run.encounter.points[sequence % 2];
            run.enemies.Add(new CombatUnit { id = "brood-20-" + sequence, name = GameText.GetSource("tower58.minion"), enemy = true,
                maxHp = 135, hp = 135, attack = 19 + run.encounter.phase * 2, defense = 12, level = 18,
                x = point.x + random.Range(-20, 21) / 10f, z = point.z + 6,
                speed = 2.4f, range = 1.8f, attackInterval = 1.8f, weapon = HeroWeapon.Sword,
                visualSeed = random.Range(1, 1000000), role = HeroRole.Vanguard, enemyArchetype = WorldEnemyArchetype.Automatons,
                specialEffectId = run.encounter.boss.skillId == "venom_brood" ? "poison" : null, specialEffectPower = 2,
                energy = 100, maxEnergy = 100, morale = 90, sanity = 100, maxSanity = 100 });
            if (run.encounter.boss.skillId == "stone_brood")
            { var hatchling = run.enemies[run.enemies.Count - 1]; hatchling.defense += 18; hatchling.speed *= .8f; }
        }
    }
    static void FailFloor20(MissionRun run)
    {
        run.phase = MissionPhase.Defeat;
        foreach (var hero in run.heroes) MortalityRules.MarkDead(run, hero, HeroDeathCause.SpecialMissionFailure);
        run.lastEvent = GameText.GetSource("tower58.failed");
    }
    static void CompleteFloor20(MissionRun run)
    {
        run.phase = MissionPhase.Victory; run.expeditionComplete = true; run.roomsCleared = 3;
        run.optionalObjectiveCompleted = run.heroes.TrueForAll(h => h.hp > 0 && !h.dead);
        run.gemsCollected = 110; run.goldCollected = 30000; run.materialsCollected = 65;
        run.essenceCollected = 3; run.suppliesCollected = 4;
        foreach (var node in run.nodes) node.completed = true;
        DetermineMvp(run); run.lastEvent = GameText.GetSource("tower58.won");
    }
}
