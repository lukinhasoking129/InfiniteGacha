using System;

public enum FtuePrologueState { NotRequired, Pending, Running, Completed, Failed, Skipped }

/// Explicit new-account commands. Presentation never decides a battle outcome.
public static class PrologueFlowRules
{
    public const int Version = 1;
    public static bool Installed(GameSaveData save) => save?.ftueCreated == true && save.ftue != null && save.ftue.prologueVersion == Version;
    public static bool Pending(GameSaveData save) => Installed(save) &&
        (save.ftue.prologueState == FtuePrologueState.Pending || save.ftue.prologueState == FtuePrologueState.Running);
    public static bool Entry(GameSaveData save) => FtueRules.Active(save) && save.ftue.step == FtueStep.Summon && Pending(save);
    public static string StatusKey(GameSaveData save) => !Installed(save) ? "prologue77.archive.legacy" :
        save.ftue.prologueState == FtuePrologueState.Completed ? "prologue77.archive.completed" :
        save.ftue.prologueState == FtuePrologueState.Failed ? "prologue77.archive.failed" :
        save.ftue.prologueState == FtuePrologueState.Skipped ? "prologue77.archive.skipped" : "prologue77.archive.pending";

    public static bool Start(GameSaveData save, out string message)
    {
        message = GameText.GetSource("prologue77.entry.body");
        if (!Entry(save)) return false;
        if (save.activeMission != null) return save.activeMission.isFtuePrologue;
        HeroInstance survivor = TutorialRules.Hero(save);
        if (survivor == null || !survivor.isAlive || survivor.currentHealth <= 0)
        { message = GameText.GetSource("prologue77.unavailable"); return false; }
        // Reuse the original encounter without clearing the selected party or reactivating legacy lessons.
        MissionRun run = TutorialRules.CreateMission(save, true);
        if (run == null) return false;
        run.isTutorialReplay = false;
        run.isFtuePrologue = true;
        // The introductory street is a compact encounter, not the inherited floor-1 territory.
        // Snapshot coordinates are authoritative in headless play, gameplay and replays alike.
        run.openWorld = false;
        run.tacticalObstacles.Clear();
        run.heroes[0].x = 0; run.heroes[0].z = -4;
        for (int i = 0; i < run.enemies.Count; i++)
        { run.enemies[i].x = i % 2 == 0 ? -1.5f : 1.5f; run.enemies[i].z = 2; }
        run.knownInformation = GameText.GetSource("prologue77.briefing", GameText.Arg("hero", survivor.displayName));
        run.primaryObjectiveText = GameText.GetSource("prologue77.objective");
        run.optionalObjectiveText = GameText.GetSource("mission.briefing.optional.none");
        run.failureConditionText = GameText.GetSource("prologue77.failure");
        save.activeMission = run;
        save.missionInProgress = true;
        save.missionsStarted++;
        save.ftue.prologueState = FtuePrologueState.Running;
        if (save.ftue.metricsOptIn && save.ftue.firstCombatSeconds < 0)
        { save.ftue.firstCombatSeconds = save.ftue.activeSeconds; FtueRules.Metric(save.ftue, "first_combat"); }
        return true;
    }

    public static void Settled(GameSaveData save, MissionRun run, bool won)
    {
        if (!Installed(save) || run == null || !run.isFtuePrologue) return;
        if (save.ftue.prologueState != FtuePrologueState.Skipped)
            save.ftue.prologueState = won ? FtuePrologueState.Completed : FtuePrologueState.Failed;
        save.tutorialCompleted = true;
        save.tutorialStage = (int)TutorialStage.Completed;
        save.nexusEventText = GameText.GetSource(won ? "prologue77.aftermath.win" : "prologue77.aftermath.loss");
    }
    public static void Skip(GameSaveData save)
    {
        if (Pending(save)) save.ftue.prologueState = FtuePrologueState.Skipped;
    }
    public static void NormalizeSnapshot(MissionRun run)
    {
        if (run == null || !run.isFtuePrologue || run.enemies == null) return;
        foreach (CombatUnit enemy in run.enemies)
            if (enemy != null && enemy.feat != null &&
                (enemy.feat.kills == null || enemy.feat.kills.Count == 0) &&
                (enemy.feat.modifiers == null || enemy.feat.modifiers.Count == 0) && enemy.feat.criticalHits == 0 &&
                !enemy.feat.trainedHunter && !enemy.feat.trainedGatherer && !enemy.feat.enteredNearDeath && !enemy.feat.bled)
                enemy.feat = null; // Restore absent optional inline state, matching replay deserialization.
    }
}
