public static partial class MissionSimulation
{
    // Observational wrapper: StepCore remains byte-for-byte the former rule path.
    // Events never enter the saved state or replay checksum.
    public static void Step(MissionRun run, float dt, float moveX, float moveZ, bool attacking, bool skill, bool automaticLeader = false)
    {
        bool active = run != null && run.phase == MissionPhase.Active && !run.choosingRoute &&
            !run.awaitingRoomChoice && dt > 0 && !float.IsNaN(dt) && !float.IsInfinity(dt);
        if (!active) { StepCore(run, dt, moveX, moveZ, attacking, skill, automaticLeader); return; }
        MissionPhase priorPhase = run.phase;
        float priorProgress = run.objectiveProgress;
        int priorStage = run.objectiveStage;
        if (run.elapsed == 0f) GameEventBus.Publish(new FloorEntered(run.floor));
        StepCore(run, dt, moveX, moveZ, attacking, skill, automaticLeader);
        if (run.objectiveProgress != priorProgress || run.objectiveStage != priorStage)
            GameEventBus.Publish(new ObjectiveProgress(run.floor, run.objectiveStage, run.objectiveProgress));
        if (priorPhase != run.phase)
        {
            if (run.phase == MissionPhase.Victory) GameEventBus.Publish(new FloorCleared(run.floor));
            else if (run.phase == MissionPhase.Defeat) GameEventBus.Publish(new FloorFailed(run.floor));
        }
    }
}
