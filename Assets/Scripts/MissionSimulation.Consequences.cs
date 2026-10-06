using System;
using System.Collections.Generic;

public static partial class MissionSimulation
{
    public static void ApplyPriorKnowledge(MissionRun run)
    {
        if (run == null || !run.replayingFloor) return;
        int bit = 1 << Math.Max(0, Math.Min(30, run.objectiveStage));
        if ((run.priorKnownConditionMask & bit) != 0) run.missionConditionRevealed = true;
        if ((run.priorKnownEnemyMask & bit) != 0) run.enemyBehaviorRevealed = true;
        if (run.missionConditionRevealed) run.discoveredConditionMask |= bit;
        if (run.enemyBehaviorRevealed) run.discoveredEnemyMask |= bit;
        run.briefingAcknowledged = false;
    }

    static void TryApplyBleeding(MissionRun run, CombatUnit victim, int damage)
    {
        if (victim == null || victim.bleeding || damage < Math.Max(5, victim.maxHp / 10)) return;
        int seed = unchecked(run.seed ^ victim.visualSeed ^ victim.injuryHitCount * 31337 ^ damage * 97);
        var random = new DeterministicRandom(seed);
        int chance = 8 + Math.Min(28, damage * 100 / Math.Max(1, victim.maxHp));
        if (victim.combatInjury == CombatInjury.InternalBleeding) chance += 25;
        if (random.Range(0, 100) >= chance) return;
        victim.bleeding = true;
        if (run.featRulesVersion > 0 && victim.feat != null) victim.feat.bled = true;
        victim.bleedPulse = 0;
        run.lastEvent = CampaignEventText.Source("bleeding", null, null, GameText.Arg("hero", victim.name));
    }

    static void EnterNearDeath(MissionRun run, CombatUnit victim, int overkill)
    {
        if (victim == null || victim.enemy || victim.dead || victim.nearDeath) return;
        int seed = unchecked(run.seed ^ victim.visualSeed ^ victim.injuryHitCount * 65537 ^ overkill * 8191);
        var random = new DeterministicRandom(seed);
        int fatalChance = 8 + Math.Min(37, overkill * 100 / Math.Max(1, victim.maxHp));
        if (victim.combatInjury == CombatInjury.InternalBleeding) fatalChance += 15;
        if (random.Range(0, 100) < Math.Min(65, fatalChance))
        {
            if (MortalityRules.Enabled(run))
            {
                MortalityRules.MarkDead(run, victim, victim.fatalCause == HeroDeathCause.Unknown ? HeroDeathCause.FatalWound : victim.fatalCause);
                run.lastEvent = GameText.GetSource("mortality.died", GameText.Arg("name", victim.name));
                return;
            }
            victim.dead = true;
            victim.bleeding = false;
            run.lastEvent = CampaignEventText.Source("fatalWound", null, null, GameText.Arg("hero", victim.name));
            GameEventBus.Publish(new HeroDied(run.floor, victim.id));
            return;
        }
        victim.nearDeath = true;
        if (run.featRulesVersion > 0 && victim.feat != null)
        { victim.feat.enteredNearDeath = true; victim.feat.bled = true; }
        if (MortalityRules.Enabled(run)) victim.crisisMoments++;
        victim.bleeding = true;
        victim.bleedOutTime = Math.Max(16f, 38f - run.floor * 0.16f - overkill * 0.15f);
        run.lastEvent = CampaignEventText.Source("criticalCondition", null, null, GameText.Arg("hero", victim.name), GameText.Arg("seconds", (int)victim.bleedOutTime));
        GameEventBus.Publish(new HeroNearDeath(run.floor, victim.id));
    }

    static void ReviewLeaderFormation(MissionRun run, CombatUnit leader)
    {
        if (run == null || leader == null || run.elapsed < run.masterFormationLockUntil || run.elapsed < run.nextLeaderFormationReview || leader.leadership < 45) return;
        run.nextLeaderFormationReview = run.elapsed + 8f;
        SquadFormation desired = run.formation;
        int wounded = run.heroes.FindAll(hero => hero != null && hero.hp > 0 && hero.hp * 100 / Math.Max(1, hero.maxHp) < 45).Count;
        if (run.order == SquadOrder.SplitTeams || run.objectiveType == MissionObjectiveType.SplitOperation) desired = SquadFormation.Split;
        else if (run.order == SquadOrder.Protect || run.order == SquadOrder.DefendPosition || run.order == SquadOrder.PrioritizeSurvival || wounded >= 2) desired = SquadFormation.Defensive;
        else if (run.order == SquadOrder.Advance || run.order == SquadOrder.Focus) desired = SquadFormation.Wedge;
        else desired = SquadFormation.Line;
        if (desired == run.formation) return;
        run.formation = desired;
        run.leaderFormationChanges++;
        run.lastEvent = CampaignEventText.Source("leaderFormation", null, null, GameText.Arg("hero", leader.name), GameText.Arg("formation", FormationName(desired)));
    }

    public static void TryApplyCombatInjury(MissionRun run, CombatUnit victim, int damage)
    {
        if (run == null || victim == null || victim.combatInjury != CombatInjury.None ||
            victim.hp > victim.maxHp * 60 / 100 || damage < Math.Max(4, victim.maxHp / 20)) return;
        int seed = unchecked(run.seed ^ victim.visualSeed ^ victim.injuryHitCount * 48611 ^ victim.hp * 7919);
        var random = new DeterministicRandom(seed);
        int chance = 10 + Math.Max(0, 50 - victim.hp * 100 / Math.Max(1, victim.maxHp)) / 2;
        if (random.Range(0, 100) >= chance) return;
        if (victim.lastVitalPoint == VitalPoint.Head) victim.combatInjury = CombatInjury.LostEye;
        else if (victim.lastVitalPoint == VitalPoint.LeftArm || victim.lastVitalPoint == VitalPoint.RightArm)
            victim.combatInjury = random.Range(0, 100) < 48 ? CombatInjury.SeveredArm : CombatInjury.CrushedHand;
        else if (victim.lastVitalPoint == VitalPoint.LeftLeg || victim.lastVitalPoint == VitalPoint.RightLeg)
            victim.combatInjury = CombatInjury.SeveredLeg;
        else if (victim.lastVitalPoint == VitalPoint.Torso) victim.combatInjury = CombatInjury.InternalBleeding;
        else victim.combatInjury = (CombatInjury)(1 + random.Range(0, 5));
        if (MortalityRules.Enabled(run))
        {
            victim.injuredRegion = victim.lastVitalPoint;
            if (victim.combatInjury == CombatInjury.SeveredArm || victim.combatInjury == CombatInjury.SeveredLeg || victim.combatInjury == CombatInjury.InternalBleeding)
                victim.bleeding = true;
            victim.crisisMoments++;
            MortalityRules.EnforceInjury(run, victim);
        }
        run.lastEvent = CampaignEventText.Source("combatInjury", null, null, GameText.Arg("hero", victim.name), GameText.Arg("injury", CombatInjuryName(victim.combatInjury).ToLowerInvariant()), GameText.Arg("effect", CombatInjuryEffect(victim.combatInjury)));
    }

    public static string CombatInjuryName(CombatInjury injury)
    {
        switch (injury)
        {
            case CombatInjury.SeveredArm: return "Braço perdido";
            case CombatInjury.SeveredLeg: return "Perna perdida";
            case CombatInjury.LostEye: return "Olho perdido";
            case CombatInjury.CrushedHand: return "Mão esmagada";
            case CombatInjury.InternalBleeding: return "Hemorragia interna";
            default: return "Sem lesão grave";
        }
    }

    public static string CombatInjuryEffect(CombatInjury injury)
    {
        switch (injury)
        {
            case CombatInjury.SeveredArm: return "Dano reduzido em 45% até o retorno.";
            case CombatInjury.SeveredLeg: return "Movimento reduzido em 55% até o retorno.";
            case CombatInjury.LostEye: return "Alcance reduzido em 28% até o retorno.";
            case CombatInjury.CrushedHand: return "Dano reduzido em 30% até o retorno.";
            case CombatInjury.InternalBleeding: return "Dano e movimento reduzidos em 20% até o retorno.";
            default: return "Nenhum efeito.";
        }
    }

    public static void DetermineMvp(MissionRun run)
    {
        if (run == null || run.heroes == null) return;
        CombatUnit best = null;
        int bestScore = int.MinValue;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null) continue;
            int score = hero.damageDealt + hero.healingDone * 2 + hero.kills * 30 - hero.damageTaken / 3 + (hero.hp > 0 ? 20 : 0);
            if (best == null || score > bestScore || score == bestScore && string.CompareOrdinal(hero.id, best.id) < 0)
            { best = hero; bestScore = score; }
        }
        run.mvpHeroId = best == null ? null : best.id;
        run.mvpHeroName = best == null ? null : best.name;
        run.mvpScore = Math.Max(0, bestScore);
    }

    public static string MvpText(MissionRun run) => run == null || string.IsNullOrEmpty(run.mvpHeroName)
        ? "MVP não definido." : "MVP: " + run.mvpHeroName + " • desempenho " + run.mvpScore + ".";

    public static void ResolveUnitOverlaps(MissionRun run)
    {
        if (run == null) return;
        Separate(run, run.heroes);
        Separate(run, run.enemies);
        SeparateOpposing(run);
    }

    static void SeparateOpposing(MissionRun run)
    {
        float halfWidth = MapHalfWidth(run), halfDepth = MapHalfDepth(run);
        foreach (CombatUnit hero in run.heroes) foreach (CombatUnit enemy in run.enemies)
        {
            if (hero.hp <= 0 || enemy.hp <= 0 || !TowerChallengeRules.IsDeployed(run, hero)) continue;
            float distance = Distance(hero, enemy);
            if (distance >= 1.05f) continue;
            float dx = distance < 0.01f ? 1f : (hero.x - enemy.x) / distance;
            float dz = distance < 0.01f ? 0f : (hero.z - enemy.z) / distance;
            float push = (1.05f - distance) * 0.5f;
            float hx = hero.x, hz = hero.z, ex = enemy.x, ez = enemy.z;
            hero.x = Clamp(hero.x + dx * push, -halfWidth, halfWidth);
            hero.z = Clamp(hero.z + dz * push, -halfDepth, halfDepth);
            enemy.x = Clamp(enemy.x - dx * push, -halfWidth, halfWidth);
            enemy.z = Clamp(enemy.z - dz * push, -halfDepth, halfDepth);
            if (!DeterministicNavigation.CanStep(run, hx, hz, hero.x, hero.z)) { hero.x = hx; hero.z = hz; }
            if (!DeterministicNavigation.CanStep(run, ex, ez, enemy.x, enemy.z)) { enemy.x = ex; enemy.z = ez; }
        }
    }

    static void Separate(MissionRun run, List<CombatUnit> units)
    {
        float halfWidth = MapHalfWidth(run);
        float halfDepth = MapHalfDepth(run);
        for (int i = 0; i < units.Count; i++) for (int j = i + 1; j < units.Count; j++)
        {
            CombatUnit a = units[i], b = units[j];
            if (a.hp <= 0 || b.hp <= 0 || !TowerChallengeRules.IsDeployed(run, a) || !TowerChallengeRules.IsDeployed(run, b)) continue;
            float distance = Distance(a, b);
            if (distance >= 0.8f) continue;
            float dx = distance < 0.01f ? 1 : (a.x - b.x) / distance;
            float dz = distance < 0.01f ? 0 : (a.z - b.z) / distance;
            float push = (0.8f - distance) * 0.5f;
            float ax = a.x, az = a.z, bx = b.x, bz = b.z;
            // The old arena used fixed 10x7 bounds. Keeping those clamps on
            // the 50x36 territory caused both units to jump back toward the
            // origin whenever separation happened outside the legacy arena.
            // Separation is now local and respects the authoritative map.
            a.x = Clamp(a.x + dx * push, -halfWidth, halfWidth);
            a.z = Clamp(a.z + dz * push, -halfDepth, halfDepth);
            b.x = Clamp(b.x - dx * push, -halfWidth, halfWidth);
            b.z = Clamp(b.z - dz * push, -halfDepth, halfDepth);
            if (!DeterministicNavigation.CanStep(run, ax, az, a.x, a.z)) { a.x = ax; a.z = az; }
            if (!DeterministicNavigation.CanStep(run, bx, bz, b.x, b.z)) { b.x = bx; b.z = bz; }
        }
    }

}
