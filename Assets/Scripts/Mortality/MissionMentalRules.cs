using System;

/// Target-specific ethics and consequences of witnessed violence; seed-addressed, never campaign RNG.
public static class MissionMentalRules
{
    public static void ConfigureHero(HeroInstance hero, CombatUnit unit)
    {
        if (hero.killingAversionVersion == 0)
        {
            var random = new DeterministicRandom(unchecked(hero.visualSeed ^ 0x570E7));
            hero.killingAversion = hero.temperament == HeroTemperament.Compassionate && random.Range(0, 100) < 35 ?
                KillingAversion.Humans | KillingAversion.Animals : KillingAversion.None;
            hero.killingAversionVersion = 1;
        }
        unit.killingAversion = hero.killingAversion;
        unit.crisisTolerance = Math.Max(0, Math.Min(100, hero.crisisTolerance));
        unit.composureLevel = Level(hero, "Compostura");
        unit.painResistanceLevel = Level(hero, "Resistência à Dor");
        unit.hasComposure |= unit.composureLevel > 0;
        unit.hasPainResistance |= unit.painResistanceLevel > 0;
    }

    static int Level(HeroInstance hero, string name)
    {
        int level = 0;
        if (hero.abilities != null) foreach (HeroSkillInstance skill in hero.abilities)
            if (skill != null && ((skill.displayName ?? "").IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0 ||
                skill.assimilatedAbilityNames != null && skill.assimilatedAbilityNames.Exists(n => (n ?? "").IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0))) level = Math.Max(level, skill.level);
        return level;
    }

    public static bool CanStrike(MissionRun run, CombatUnit hero, CombatUnit target)
    {
        if (!MortalityRules.Enabled(run) || hero == null || hero.enemy || target == null || hero.mentalState == MentalState.Fury) return true;
        if ((hero.killingAversion & KillingAversion.All) != 0) return false;
        bool animal = target.enemy && (target.enemyArchetype == WorldEnemyArchetype.Wolves ||
            target.enemyArchetype == WorldEnemyArchetype.GiantInsects);
        bool human = !target.enemy || target.enemyArchetype == WorldEnemyArchetype.Bandits || target.enemyArchetype == WorldEnemyArchetype.Cultists;
        return !(animal && (hero.killingAversion & KillingAversion.Animals) != 0 || human && (hero.killingAversion & KillingAversion.Humans) != 0);
    }

    public static bool BeforeStrike(MissionRun run, CombatUnit hero, CombatUnit target)
    {
        if (CanStrike(run, hero, target)) { if (hero != null) hero.refusesTarget = false; return true; }
        hero.refusesTarget = true;
        if (hero.refusedTargetId != target.id || run.elapsed >= hero.nextKillingRefusalNotice)
        {
            hero.refusedTargetId = target.id; hero.killingRefusals++;
            hero.nextKillingRefusalNotice = run.elapsed + 8;
            run.lastEvent = GameText.GetSource("mental.refusesKill", GameText.Arg("name", hero.name), GameText.Arg("target", target.name));
        }
        return false;
    }

    public static CombatUnit AllowedTarget(MissionRun run, CombatUnit hero)
    {
        CombatUnit nearest = null;
        float distance = float.MaxValue;
        foreach (CombatUnit enemy in run.enemies)
        {
            if (enemy == null || enemy.hp <= 0 || !CanStrike(run, hero, enemy)) continue;
            float candidate = MissionSimulation.Distance(hero, enemy);
            if (candidate < distance) { nearest = enemy; distance = candidate; }
        }
        return nearest;
    }

    public static void WitnessDeath(MissionRun run, CombatUnit dead)
    {
        foreach (CombatUnit witness in run.heroes)
        {
            if (witness == null || witness == dead || witness.dead || witness.hp <= 0) continue;
            witness.witnessedDeaths++; witness.crisisMoments++;
            float loss = Math.Max(5, 18 - witness.crisisTolerance / 10);
            if (witness.hasComposure) loss *= Math.Max(0.35f, 0.65f - witness.composureLevel * 0.03f);
            witness.sanity = Math.Max(0, witness.sanity - loss);
            UpdateState(run, witness);
        }
    }

    public static void UpdateState(MissionRun run, CombatUnit unit)
    {
        if (!MortalityRules.Enabled(run) || unit == null || unit.enemy || unit.dead || unit.mentalState == MentalState.Fury) return;
        MentalState next = unit.sanity <= 18 ? MentalState.Despair : unit.sanity <= 32 ? MentalState.Panic :
            unit.sanity <= 48 ? MentalState.Shaken : unit.sanity <= 65 ? MentalState.Anxious : MentalState.Stable;
        // A calm moment in one fight never removes pre-existing emotional injuries.
        if (MentalStateRules.PenaltyPercent(next) < unit.mentalPenaltyPercent) return;
        if (next == unit.mentalState) return;
        unit.mentalState = next;
        run.lastEvent = GameText.GetSource("mental.stateChanged", GameText.Arg("name", unit.name),
            GameText.Arg("state", MentalStateRules.StateName(next)));
    }

    public static int Penalty(CombatUnit unit)
    {
        if (unit == null || unit.enemy) return 0;
        int penalty = unit.mentalState == MentalState.Despair ? Math.Min(80, 50 + Math.Max(0, 18 - (int)unit.sanity) * 2) :
            MentalStateRules.PenaltyPercent(unit.mentalState);
        return Math.Max(unit.mentalPenaltyPercent, penalty);
    }

    // Derived attack already contains the entry penalty. Only apply the worsening ratio, never double it.
    public static float WorseningFactor(MissionRun run, CombatUnit unit) => !MortalityRules.Enabled(run) || unit.enemy ? 1 :
        Math.Min(1f, (100 - Penalty(unit)) / (float)Math.Max(20, 100 - unit.mentalPenaltyPercent));

    public static void SettleBereavement(GameSaveData save, MissionRun run)
    {
        foreach (CombatUnit unit in run.heroes)
        {
            HeroInstance hero = save.heroes.Find(h => h != null && h.instanceId == unit.id);
            if (hero == null || !hero.isAlive) continue;
            int moments = unit.crisisMoments + (unit.damageTaken >= unit.maxHp / 2 ? 1 : 0) + (unit.nearDeath ? 2 : 0);
            hero.crisisTolerance = Math.Min(100, hero.crisisTolerance + Math.Min(5, moments));
            int deaths = 0, grief = 0;
            foreach (CombatUnit casualty in run.heroes)
            {
                if (casualty == null || !casualty.dead || casualty == unit) continue;
                deaths++;
                HeroBond bond = hero.bonds?.Find(b => b != null && b.targetHeroId == casualty.id);
                int affinity = bond == null ? 0 : Math.Max(0, bond.affinity);
                grief += 4 + affinity / 10;
                if (bond != null) bond.rivalry = Math.Max(0, bond.rivalry - 2); // Hostility does not erase the bereavement record.
            }
            if (deaths == 0) continue;
            int resistance = Math.Max(0, hero.crisisTolerance / 8 + (unit.hasComposure ? 3 + unit.composureLevel : 0));
            int trauma = Math.Max(deaths, grief - resistance);
            hero.witnessedCompanionDeaths += deaths;
            hero.trauma = Math.Min(100, hero.trauma + trauma);
            hero.stress = Math.Min(100, hero.stress + trauma);
            hero.masterApproval = Math.Max(0, hero.masterApproval - Math.Min(15, trauma));
            hero.mourningMessage = GameText.GetSource("mental.mourning", GameText.Arg("count", deaths), GameText.Arg("floor", run.floor));
            HeroIdentityRules.AddMentalScar(hero, hero.mourningMessage);
            if (grief >= 10 && (hero.masterApproval < 35 || hero.trauma >= 65))
            {
                hero.wantsToLeaveParty = true;
                hero.leaveRequestReason = GameText.GetSource("mental.leaveAfterDeath");
            }
            MentalStateRules.Refresh(hero);
        }
        // Friends who stayed in the city also learn of the loss, without witnessing combat.
        foreach(var hero in save.heroes)
        {
            if(hero==null || !hero.isAlive || run.heroes.Exists(u=>u!=null && u.id==hero.instanceId))continue;
            int grief=0, deaths=0;
            foreach(var casualty in run.heroes)
            {
                if(casualty==null || !casualty.dead)continue;
                var bond=hero.bonds?.Find(b=>b!=null && b.targetHeroId==casualty.id && b.affinity>=30);
                if(bond!=null){grief+=Math.Max(1,bond.affinity/20);deaths++;}
            }
            if(grief==0)continue;
            hero.trauma=Math.Min(100,hero.trauma+grief);hero.stress=Math.Min(100,hero.stress+grief);
            hero.masterApproval=Math.Max(0,hero.masterApproval-grief);
            hero.mourningMessage=GameText.GetSource("mental.mourning",GameText.Arg("count",deaths),GameText.Arg("floor",run.floor));
            HeroIdentityRules.AddMentalScar(hero,hero.mourningMessage);MentalStateRules.Refresh(hero);
        }
    }
}
