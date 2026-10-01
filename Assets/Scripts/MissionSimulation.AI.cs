using System;
using System.Collections.Generic;

public static partial class MissionSimulation
{
    static void ResolveInternalConflict(MissionRun run, float dt)
    {
        if (run == null || run.heroes == null || run.elapsed < run.nextInternalConflictAt) return;
        run.nextInternalConflictAt = run.elapsed + 3.5f;
        int pulse = (int)(run.elapsed / 3.5f);
        foreach (CombatUnit aggressor in run.heroes)
        {
            if (aggressor == null || aggressor.hp <= 0 || aggressor.nearDeath || aggressor.dead ||
                aggressor.internalHostility < 45 || string.IsNullOrWhiteSpace(aggressor.rivalHeroId)) continue;
            CombatUnit rival = run.heroes.Find(value => value != null && value.id == aggressor.rivalHeroId &&
                value.hp > 0 && !value.nearDeath && !value.dead);
            if (rival == null) continue;
            int pressure = aggressor.internalHostility + Math.Max(0, 65 - (int)aggressor.sanity) +
                (aggressor.mentalState == MentalState.Despair ? 28 : aggressor.mentalState == MentalState.Panic ? 16 : 0);
            int chance = Math.Max(0, Math.Min(38, (pressure - 72) / 3));
            var random = new DeterministicRandom(unchecked(run.seed ^ aggressor.visualSeed * 7919 ^ rival.visualSeed * 3571 ^ pulse * 104729));
            if (random.Range(0, 100) >= chance) continue;

            if (Distance(aggressor, rival) > Math.Max(1.4f, EffectiveRange(run, aggressor)))
            {
                Move(run, aggressor, rival.x, rival.z, dt);
                run.lastEvent = CampaignEventText.Source("lossControl", null, null, GameText.Arg("hero", aggressor.name), GameText.Arg("target", rival.name));
                continue;
            }

            if (aggressor.mentalState != MentalState.Fury) aggressor.preFuryMentalState = aggressor.mentalState;
            aggressor.mentalState = MentalState.Fury;
            aggressor.furyRemaining = Math.Max(5f, aggressor.furyRemaining);
            aggressor.friendlyFireAttacks++;
            aggressor.energy = Math.Max(0, aggressor.energy - 7f);
            int before = rival.hp;
            rival.lastFriendlyAttackerName = aggressor.name;
            Hit(run, aggressor, rival, Math.Max(2, aggressor.attack * 115 / 100));
            aggressor.attackCooldown = Math.Max(0.5f, aggressor.attackInterval);
            run.internalConflictOccurred = true;
            run.lastEvent = CampaignEventText.Source("friendlyFury", null, null, GameText.Arg("hero", aggressor.name), GameText.Arg("target", rival.name), GameText.Arg("damage", Math.Max(0, before - rival.hp)));
            break;
        }
    }

    static CombatUnit ChooseAiTarget(MissionRun run, CombatUnit hero, CombatUnit selected, CombatUnit leader)
    {
        if (MortalityRules.Enabled(run) && hero.killingAversion != KillingAversion.None)
        {
            CombatUnit target = MissionMentalRules.AllowedTarget(run, hero);
            if (target == null && run.enemies.Exists(e => e != null && e.hp > 0))
                MissionMentalRules.BeforeStrike(run, hero, run.enemies.Find(e => e != null && e.hp > 0));
            return target;
        }
        if (run.objectiveType == MissionObjectiveType.DestroyTarget && !string.IsNullOrEmpty(run.objectiveTargetId))
        {
            CombatUnit objective = run.enemies.Find(enemy => enemy != null && enemy.id == run.objectiveTargetId && enemy.hp > 0);
            if (objective != null && (hero == leader || ObeysOrder(hero, leader))) return objective;
        }
        if (run.order == SquadOrder.Focus && selected != null && (hero == leader || hero.discipline >= 35)) return selected;
        if (hero.tactic == HeroTactic.Opportunist)
        {
            CombatUnit weakest = null;
            foreach (CombatUnit enemy in run.enemies)
                if (enemy.hp > 0 && (weakest == null || (float)enemy.hp / enemy.maxHp < (float)weakest.hp / weakest.maxHp)) weakest = enemy;
            if (weakest != null) return weakest;
        }
        if (hero.tactic == HeroTactic.Supportive)
        {
            CombatUnit hurt = null;
            foreach (CombatUnit ally in run.heroes)
                if (ally.hp > 0 && ally.hp < ally.maxHp && (hurt == null || (float)ally.hp / ally.maxHp < (float)hurt.hp / hurt.maxHp)) hurt = ally;
            if (hurt != null)
            {
                CombatUnit threat = Nearest(hurt, run.enemies);
                if (threat != null) return threat;
            }
        }
        if (hero.tactic == HeroTactic.Defensive && run.order != SquadOrder.Advance)
        {
            CombatUnit threat = Nearest(leader, run.enemies);
            if (threat != null) return threat;
        }
        return Nearest(hero, run.enemies);
    }

    static float AiRangeFactor(CombatUnit hero, CombatUnit leader)
    {
        int command = leader == null ? 0 : leader.leadership / 8;
        int confidence = hero.courage + hero.discipline / 2 + Math.Min(20, hero.missionExperience * 2) + command;
        if (hero.temperament == HeroTemperament.Cautious || hero.tactic == HeroTactic.Defensive)
            return confidence < 80 ? 1.08f : 0.98f;
        if (hero.temperament == HeroTemperament.Brave || hero.temperament == HeroTemperament.Ruthless || hero.tactic == HeroTactic.Aggressive)
            return confidence > 80 ? 0.68f : 0.78f;
        if (hero.role == HeroRole.Support) return 1.12f;
        return confidence > 105 ? 0.80f : 0.90f;
    }

    static bool ShouldWithdraw(CombatUnit hero, CombatUnit leader)
    {
        if (hero == null || leader == null || hero == leader || hero.role == HeroRole.Guardian || hero.maxHp <= 0) return false;
        int hpPercent = hero.hp * 100 / hero.maxHp;
        int threshold = hero.temperament == HeroTemperament.Cautious ? 48 : hero.courage < 40 ? 38 : 22;
        if (hero.morale < 35) threshold += 14;
        if (hero.fatigue >= 70) threshold += 10;
        if (leader.leadership >= 70) threshold -= 8;
        if (hero.temperament == HeroTemperament.Brave || hero.temperament == HeroTemperament.Ruthless) threshold -= 12;
        return hpPercent <= threshold;
    }

    static bool ObeysOrder(CombatUnit hero, CombatUnit leader)
    {
        if (hero == null || leader == null || hero == leader) return true;
        int command = hero.discipline + leader.leadership / 2 + hero.missionExperience * 2 +
            (hero.followingLeaderOverMaster ? leader.leadership / 3 : hero.masterApproval / 4) +
            hero.summoningAcceptance / 4 + hero.starGrade * 3;
        if (hero.temperament == HeroTemperament.Rebellious) command -= 18;
        return command >= 58;
    }

    static void UpdateDisobedience(MissionRun run, CombatUnit hero, CombatUnit leader)
    {
        if (run == null || hero == null || leader == null || hero == leader || hero.refusalTime > 0 ||
            run.elapsed < hero.nextObedienceCheck) return;
        hero.nextObedienceCheck = run.elapsed + 6f;
        int obedience = hero.discipline + (hero.followingLeaderOverMaster ? leader.leadership : hero.masterApproval / 2) + hero.summoningAcceptance / 2 +
            leader.leadership / 2 + hero.missionExperience * 3 + hero.starGrade * 8;
        if (hero.temperament == HeroTemperament.Rebellious) obedience -= 24;
        int refusalChance = Math.Max(0, Math.Min(45, 34 - obedience / 5 + (hero.starGrade <= 1 ? 14 : 0)));
        int window = (int)(run.elapsed / 6f);
        var random = new DeterministicRandom(unchecked(run.seed ^ hero.visualSeed ^ window * 104729 ^ (int)run.order * 7919));
        if (random.Range(0, 100) >= refusalChance) return;
        hero.refusalTime = 2.5f + random.Range(0, 21) / 10f;
        hero.disobedienceCount++;
        run.lastEvent = CampaignEventText.Source("orderRefused", null, null, GameText.Arg("hero", hero.name), GameText.Arg("order", OrderName(run.order)));
    }

    static bool AllLivingHeroesNear(MissionRun run, float x, float z, float radius)
    {
        bool found = false;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            found = true;
            float dx = hero.x - x, dz = hero.z - z;
            if (dx * dx + dz * dz > radius * radius) return false;
        }
        return found;
    }

    static CombatUnit ChooseEnemyTarget(MissionRun run, CombatUnit enemy)
    {
        if (run?.encounter != null && run.encounter.targetJoined && enemy.tacticsLevel >= 2)
        {
            CombatUnit npc = run.heroes.Find(h => h.id == "protected-npc" && h.hp > 0);
            if (npc != null) return npc;
        }
        if (run != null && (run.enemyOrder == SquadOrder.Focus || enemy != null && enemy.enemyCommander))
        {
            CombatUnit ordered = run.heroes.Find(hero => hero != null && hero.hp > 0 && hero.id == run.enemyFocusTargetId);
            if (ordered != null) return ordered;
        }
        CombatUnit target = null;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            if (target == null) { target = hero; continue; }
            if (enemy.tacticsLevel >= 3)
            {
                bool heroPriority = hero.role == HeroRole.Support || hero.role == HeroRole.Arcanist;
                bool targetPriority = target.role == HeroRole.Support || target.role == HeroRole.Arcanist;
                if (heroPriority && !targetPriority) { target = hero; continue; }
                if (heroPriority == targetPriority && (float)hero.hp / Math.Max(1, hero.maxHp) < (float)target.hp / Math.Max(1, target.maxHp))
                { target = hero; continue; }
            }
            switch (run.enemyArchetype)
            {
                case WorldEnemyArchetype.Wolves:
                case WorldEnemyArchetype.Bandits:
                case WorldEnemyArchetype.Kobolds:
                    if ((float)hero.hp / Math.Max(1, hero.maxHp) < (float)target.hp / Math.Max(1, target.maxHp)) target = hero;
                    break;
                case WorldEnemyArchetype.Orcs:
                    if (hero.maxHp > target.maxHp) target = hero;
                    break;
                case WorldEnemyArchetype.Cultists:
                    if (hero.focus > target.focus) target = hero;
                    break;
                case WorldEnemyArchetype.Harpies:
                    if (hero.defense < target.defense) target = hero;
                    break;
                default:
                    if (Distance(enemy, hero) < Distance(enemy, target)) target = hero;
                    break;
            }
        }
        return target;
    }

    static void ReviewEnemyCommand(MissionRun run)
    {
        if (run == null || run.floor < 15 || run.elapsed < run.nextEnemyCommandAt) return;
        CombatUnit commander = run.enemies.Find(enemy => enemy != null && enemy.hp > 0 && enemy.enemyCommander);
        if (commander == null)
        {
            run.enemyLeaderId = null;
            run.enemyFocusTargetId = null;
            run.enemyOrder = SquadOrder.Advance;
            return;
        }
        run.enemyLeaderId = commander.id;
        run.nextEnemyCommandAt = run.elapsed + Math.Max(4.5f, 9f - commander.tacticsLevel * 0.45f);
        var random = new DeterministicRandom(unchecked(run.seed ^ commander.visualSeed ^ (int)(run.elapsed / 4f) * 104729));
        int choice = random.Range(0, commander.tacticsLevel >= 4 ? 4 : 3);
        run.enemyOrder = choice == 0 ? SquadOrder.Focus : choice == 1 ? SquadOrder.DefendPosition :
            choice == 2 ? SquadOrder.SplitTeams : SquadOrder.Advance;
        CombatUnit focus = null;
        foreach (CombatUnit hero in run.heroes)
        {
            if (hero == null || hero.hp <= 0) continue;
            int priority = (hero.role == HeroRole.Support || hero.role == HeroRole.Arcanist ? 10000 : 0) - hero.hp;
            int currentPriority = focus == null ? int.MinValue :
                (focus.role == HeroRole.Support || focus.role == HeroRole.Arcanist ? 10000 : 0) - focus.hp;
            if (focus == null || priority > currentPriority) focus = hero;
        }
        run.enemyFocusTargetId = focus == null ? null : focus.id;
        run.lastEvent = CampaignEventText.Source("enemyOrder", null, null, GameText.Arg("commander", commander.name), GameText.Arg("order", OrderName(run.enemyOrder)), GameText.Arg("targetSuffix", (run.enemyOrder == SquadOrder.Focus && focus != null ? " contra " + focus.name : "")));
    }

}
