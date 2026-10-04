using System;
using System.Collections.Generic;

/// New-account onboarding only. It never retrofits or resets existing campaigns.
public static class FtueRules
{
    public static void Upgrade(GameSaveData save)
    {
        if (!save.ftueCreated) { save.ftue = null; return; }
        if (save.ftue == null) return;
        FtueState state = save.ftue;
        if (state.initialSkills == null) state.initialSkills = new List<string>();
        if (state.metrics == null) state.metrics = new List<FtueMetric>();
        if ((int)state.step < 0 || (int)state.step > (int)FtueStep.Complete || state.schemaVersion != 1)
            state.skipped = true; // Preserve unsupported data; offer the read-only Codex.
        if (float.IsNaN(state.activeSeconds) || float.IsInfinity(state.activeSeconds)) state.activeSeconds = 0;
    }
    public static void InitializeNew(GameSaveData save, bool includePrologue = true)
    {
        save.ftueCreated = true;
        save.ftue = new FtueState();
        if (includePrologue)
        { save.ftue.prologueVersion = PrologueFlowRules.Version; save.ftue.prologueState = FtuePrologueState.Pending; }
        save.tutorialCompleted = true;
        save.tutorialStage = (int)TutorialStage.Completed;
        if (!WorldIdentityRules.IsGenerated(save)) save.worldDifficulty = WorldDifficulty.Standard;
        save.combatControlMode = CombatControlMode.Automatic;
        // Curated introduction; immutable records still retain seed, enemies and climate.
        foreach (FtueFloor lesson in FtueContent.Definition.starterFloors)
        {
            TowerFloorRecord floor = TowerRules.Record(save, lesson.floor, true);
            floor.objectiveType = lesson.objective;
            floor.objectivePhaseCount = lesson.phases;
        }
        // The first construction fills an explicitly vacant room, not a duplicate.
        save.nexusBuildings.RemoveAll(b => b != null && b.type == NexusBuildingType.Temple);
        HeroInstance first = TutorialRules.Hero(save);
        if (first != null)
        {
            first.race = HeroRace.Human;
            first.gender = (save.worldSeed & 1) == 0 ? HeroGender.Masculino : HeroGender.Feminino;
        }
        RememberSkills(save);
    }

    public static bool Active(GameSaveData save) => save != null && save.ftueCreated && save.ftue != null &&
        save.ftue.schemaVersion == 1 && (int)save.ftue.step >= 0 && save.ftue.step < FtueStep.Complete && !save.ftue.skipped;

    public static void RememberSkills(GameSaveData save)
    {
        if (save.ftue == null) return;
        save.ftue.initialSkills.Clear();
        foreach (HeroInstance hero in save.heroes)
            if (hero != null && hero.abilities != null)
                foreach (HeroSkillInstance skill in hero.abilities)
                    if (skill != null) save.ftue.initialSkills.Add(hero.instanceId + "/" + skill.skillId);
    }

    public static void Tick(GameSaveData save, float seconds)
    {
        if (!Active(save)) return;
        FtueState state = save.ftue;
        if (state.metricsOptIn && !float.IsNaN(seconds) && !float.IsInfinity(seconds)) state.activeSeconds += Math.Max(0, Math.Min(seconds, 1));
        switch (state.step)
        {
            case FtueStep.Construction:
                if (NexusBaseRules.FindFirst(save, NexusBuildingType.Temple) != null) Advance(save);
                break;
            case FtueStep.FirstFloor:
                if (save.highestTowerFloor >= 1 && save.activeMission == null) Advance(save);
                break;
            case FtueStep.Synthesis:
                int total = 0;
                foreach (HeroInstance hero in save.heroes) if (hero != null) total += hero.synthesizedCount;
                if (total > state.baselineSyntheses || state.synthesisDeclined) Advance(save);
                break;
            case FtueStep.Skill:
                if (state.skillReviewed && DiscoveredSkill(save, out _) != null) Advance(save);
                break;
            case FtueStep.Social:
                if (state.socialReviewed) Advance(save);
                break;
            case FtueStep.Climb:
                if (save.highestTowerFloor >= 4 && save.activeMission == null) Advance(save);
                break;
        }
        if (state.metricsOptIn && state.firstCombatSeconds < 0 && save.activeMission != null && save.activeMission.floor == 1)
        { state.firstCombatSeconds = state.activeSeconds; Metric(state, "first_combat"); }
    }

    public static void Advance(GameSaveData save)
    {
        if (!Active(save)) return;
        FtueState state = save.ftue;
        Metric(state, "completed");
        state.step = (FtueStep)Math.Min((int)FtueStep.Complete, (int)state.step + 1);
        if (state.step == FtueStep.Synthesis)
        {
            state.baselineSyntheses = 0;
            foreach (HeroInstance hero in save.heroes) if (hero != null) state.baselineSyntheses += hero.synthesizedCount;
        }
    }

    public static HeroSkillInstance DiscoveredSkill(GameSaveData save, out HeroInstance learner)
    {
        learner = null;
        if (save.ftue == null) return null;
        foreach (HeroInstance hero in save.heroes)
            if (hero != null && hero.abilities != null)
                foreach (HeroSkillInstance skill in hero.abilities)
                    if (skill != null && !save.ftue.initialSkills.Contains(hero.instanceId + "/" + skill.skillId))
                    { learner = hero; return skill; }
        return null;
    }

    public static void Metric(FtueState state, string outcome)
    {
        if (state == null || !state.metricsOptIn) return;
        if (state.metrics.Count >= 100) state.metrics.RemoveAt(0);
        state.metrics.Add(new FtueMetric { step = FtueContent.Lesson(state.step).id, outcome = outcome, seconds = state.activeSeconds });
        GameEventBus.Publish(new FtueMetricRecorded(FtueContent.Lesson(state.step).id, outcome, state.activeSeconds));
    }

    public static void SetMetrics(GameSaveData save, bool value)
    {
        if (ReturnRules.Enabled(save)) { save.returnLoop.telemetryOptIn = value; if (!value) save.returnLoop.telemetry.Clear(); }
        if (save.ftue == null) return;
        save.ftue.metricsOptIn = value;
        if (!value) { save.ftue.metrics.Clear(); save.ftue.activeSeconds = 0; save.ftue.firstCombatSeconds = save.ftue.firstSummonSeconds = -1; }
    }

    public static void Skip(GameSaveData save)
    {
        if (save.ftue == null) return;
        Metric(save.ftue, "skipped");
        save.ftue.skipped = true;
        PrologueFlowRules.Skip(save);
    }

    public static bool ConfirmParty(GameSaveData save)
    {
        if (!Active(save) || save.ftue.step != FtueStep.Party || save.partyHeroIds.Count < 2) return false;
        Advance(save); return true;
    }

    public static bool ClaimStarter(GachaUI ui)
    {
        bool claimed = ClaimStarter(GameSaveService.Current, ui.gacha, ui.inventory);
        if (claimed) ui.currency.RefreshFromSave();
        return claimed;
    }

    public static bool ClaimStarter(GameSaveData save, GachaSystem gacha, InventoryManager inventory)
    {
        if (!ReferenceEquals(save, GameSaveService.Current) || save.ftue == null || save.ftue.starterClaimed || PrologueFlowRules.Pending(save)) return false;
        FtueDefinition data = FtueContent.Definition;
        // Explicit one-time reward. Standard table, pity and campaign RNG stay authoritative.
        if (!gacha.CanPull(data.starterCompanions) || !NexusEconomyRules.CanReceiveHeroes(save, data.starterCompanions, out _)) return false;
        List<HeroInstance> companions = gacha.Pull(data.starterCompanions, SummonTier.Standard);
        if (companions.Count != data.starterCompanions) return false;
        inventory.AddRange(companions);
        save.gems += data.starterGems;
        save.nexusMaterials += data.starterMaterials;
        save.trainingSupplies += data.starterSupplies;
        save.ftue.starterClaimed = true;
        if (save.ftue.metricsOptIn) save.ftue.firstSummonSeconds = save.ftue.activeSeconds;
        Metric(save.ftue, "first_summon");
        RememberSkills(save);
        return true;
    }
}
