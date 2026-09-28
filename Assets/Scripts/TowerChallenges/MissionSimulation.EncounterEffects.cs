using System;

public static partial class MissionSimulation
{
    public static void InitializeEncounterEffects(MissionRun run)
    {
        if (!TowerChallengeRules.HasEncounter(run) || TowerChallengeRules.IsFloor20(run)) return;
        run.encounter.originalObjective = run.objectiveType;
        run.encounter.originalStage = run.objectiveStage;
        bool hidden = run.floor >= 6 && (run.objectiveType == MissionObjectiveType.Rescue || run.objectiveType == MissionObjectiveType.Escort);
        if (!hidden) return;
        run.encounter.hiddenTarget = true;
        run.encounter.protectedNpc = new CombatUnit { id = "protected-npc", name = GameText.GetSource("tower58.npc"),
            hp = 150 + run.floor * 3, maxHp = 150 + run.floor * 3, energy = 100, maxEnergy = 100, mana = 20, maxMana = 20,
            x = run.stageCenterX, z = run.stageCenterZ, speed = 2.6f, range = 1.1f, attackInterval = 3,
            level = Math.Max(1, run.floor / 2), visualSeed = run.seed ^ 0x581C, morale = 60, sanity = 80, maxSanity = 100 };
        run.objectiveType = MissionObjectiveType.Reconnaissance;
        run.primaryObjectiveText = GameText.GetSource("tower58.hidden");
        run.encounter.originalStage = -1;
    }
    static void ConfigureEncounterOpposition(MissionRun run)
    {
        if (!TowerChallengeRules.HasEncounter(run) || TowerChallengeRules.IsFloor20(run)) return;
        foreach (var enemy in run.enemies)
        {
            if (run.floor == 5)
            {
                enemy.maxHp = enemy.hp = enemy.maxHp * TowerChallengeContent.Data.barrierHealthPercent / 100;
                enemy.attack = enemy.attack * TowerChallengeContent.Data.barrierAttackPercent / 100;
            }
            if (run.floor >= 15 && (enemy.enemyArchetype == WorldEnemyArchetype.Bandits || enemy.enemyArchetype == WorldEnemyArchetype.Kobolds))
            { enemy.specialEffectId = "poison"; enemy.specialEffectPower = Math.Max(1, run.floor / 10); }
        }
    }
    static void ApplyEncounterPoison(MissionRun run, CombatUnit attacker, CombatUnit victim, int dealt)
    {
        if (run?.encounter == null || run.encounter.version <= 0 || victim.hp <= 0 || dealt <= 0) return;
        var coating = run.encounter.poisons.Find(p => p.weaponCoating && p.unitId == attacker.id && p.remaining > 0);
        if (attacker.specialEffectId != "poison" && coating == null) return;
        MissionPoisonState poison = run.encounter.poisons.Find(p => !p.weaponCoating && p.unitId == victim.id);
        if (poison == null)
        { poison = new MissionPoisonState { unitId = victim.id }; run.encounter.poisons.Add(poison); }
        poison.sourceId = attacker.id; poison.remaining = 8; poison.damage = Math.Max(1, coating == null ? attacker.specialEffectPower : coating.damage);
    }
    static void ApplyPoisonCoating(MissionRun run, CombatUnit unit, int potency, float duration)
    {
        if (run?.encounter == null || run.encounter.version <= 0) return;
        var coating = run.encounter.poisons.Find(p => p.weaponCoating && p.unitId == unit.id);
        if (coating == null)
        { coating = new MissionPoisonState { unitId = unit.id, sourceId = unit.id, weaponCoating = true }; run.encounter.poisons.Add(coating); }
        coating.remaining = Math.Max(12, duration); coating.damage = Math.Max(1, potency / 10);
    }
    static void StepEncounterPoison(MissionRun run, float dt)
    {
        if (!TowerChallengeRules.HasEncounter(run)) return;
        foreach (var poison in run.encounter.poisons)
        {
            if (poison.remaining <= 0) continue;
            if (poison.weaponCoating) { poison.remaining = Math.Max(0, poison.remaining - dt); continue; }
            var victim = run.heroes.Find(h => h.id == poison.unitId) ?? run.enemies.Find(e => e.id == poison.unitId);
            if (victim == null || victim.dead || victim.hp <= 0) continue;
            poison.remaining = Math.Max(0, poison.remaining - dt); poison.pulse += dt;
            if (poison.pulse < 1) continue;
            poison.pulse -= 1;
            if (TowerChallengeRules.IsImmune(run, victim.id, 2)) continue;
            victim.hp = Math.Max(0, victim.hp - poison.damage); victim.damageTaken += poison.damage;
            if (!victim.enemy) GameEventBus.Publish(new HeroDamaged(run.floor, victim.id, poison.damage, victim.hp));
            if (victim.hp <= 0)
            {
                if (victim.enemy) victim.dead = true;
                else EnterNearDeath(run, victim, 0);
            }
        }
    }
    static void StepHiddenTarget(MissionRun run, float dt)
    {
        var state = run?.encounter;
        if (!TowerChallengeRules.HasEncounter(run) || !state.hiddenTarget) return;
        CombatUnit npc = state.targetJoined ? run.heroes.Find(h => h.id == "protected-npc") : state.protectedNpc;
        if (npc == null) return;
        if (!state.targetFound)
        {
            foreach (var hero in run.heroes)
                if (hero.hp > 0 && Distance(hero, npc) <= 4)
                {
                    state.targetFound = state.targetJoined = true;
                    run.heroes.Add(npc); // NPC joins the HUD/group, not the campaign inventory.
                    state.protectedNpc = null; // No aliased object graph across JsonUtility checkpoints.
                    run.objectiveType = MissionObjectiveType.ProtectStructure; run.objectiveElapsed = run.objectiveProgress = 0;
                    run.objectiveTarget = 15; run.objectiveTargetId = npc.id;
                    run.primaryObjectiveText = GameText.GetSource("tower58.protectNpc");
                    run.lastEvent = GameText.GetSource("tower58.npcJoined");
                    break;
                }
            return;
        }
        if (npc.hp <= 0) { run.phase = MissionPhase.Defeat; return; }
        if (run.objectiveType == MissionObjectiveType.Escape)
        {
            Move(run, npc, run.extractionX, run.extractionZ, dt);
            if (TowerChallengeDistance(npc.x, npc.z, run.extractionX, run.extractionZ) < 2)
            { state.hiddenTarget = false; TowerRules.CompleteBattle(run); }
        }
    }
}
