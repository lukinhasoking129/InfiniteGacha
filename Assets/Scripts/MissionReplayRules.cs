using System;
using System.Collections.Generic;
using UnityEngine;

public enum MissionReplayCommandKind
{
    Input,
    Skill,
    Order,
    Formation,
    Target,
    EnterNode,
    ResolveChoice,
    Retreat,
    DeployTeam,
    BlessingNode
}

[Serializable]
public sealed class MissionReplayCommand
{
    public int tick;
    public MissionReplayCommandKind kind;
    public float x, z;
    public int value;
    public string text;
}

[Serializable]
public sealed class MissionReplayRecord
{
    public string replayId;
    public string title;
    public int floor, seed;
    public long recordedUtcTicks;
    public string initialRunJson;
    public List<MissionReplayCommand> commands = new List<MissionReplayCommand>();
    public int totalTicks;
    public float durationSeconds;
    public MissionPhase outcome;
    public bool completed;
    public int finalChecksum;
    // Version zero retains the original checksum verbatim. Never silently rebaseline history.
    public int integrityVersion;
    public string finalStateJson;

    // Compression state is persisted so a mission can continue recording after
    // loading a checkpoint without inserting thousands of identical inputs.
    public bool hasInputState;
    public float lastMoveX, lastMoveZ;
    public bool lastAutomatic, lastAttacking;
}

/// Runtime-only cursor. It never points at the campaign's active MissionRun.
public sealed class MissionReplayPlaybackCursor
{
    public MissionReplayRecord record;
    public int tick, commandIndex;
    public float moveX, moveZ;
    public bool automatic, attacking;
    public bool finished;
    public bool checksumMatches;
    public ReplayIntegrity integrity;
}

/// <summary>
/// Records the deterministic combat input stream beside an immutable copy of
/// the mission's initial state. Playback always operates on another copy, so it
/// cannot spend campaign items, mutate heroes or settle rewards a second time.
/// </summary>
public static class MissionReplayRules
{
    public const int MaximumSavedReplays = 20;
    public const float FixedDelta = 0.05f;

    public static void UpgradeSave(GameSaveData save)
    {
        if (save == null) return;
        if (save.missionReplays == null) save.missionReplays = new List<MissionReplayRecord>();
        save.missionReplays.RemoveAll(record => record == null || string.IsNullOrWhiteSpace(record.initialRunJson));
        foreach (MissionReplayRecord record in save.missionReplays)
            if (record.commands == null) record.commands = new List<MissionReplayCommand>();
        if (save.activeMissionReplay != null && save.activeMissionReplay.commands == null)
            save.activeMissionReplay.commands = new List<MissionReplayCommand>();
        Trim(save);
    }

    public static MissionReplayRecord Begin(GameSaveData save, MissionRun run)
    {
        if (save == null || run == null || run.isTutorialReplay) return null;
        UpgradeSave(save);
        MissionReplayRecord active = save.activeMissionReplay;
        // JsonUtility can materialize a null inline record on checkpoint load.
        // Only the new prologue path is normalized; older recordings keep their semantics.
        if (run.isFtuePrologue && active != null && string.IsNullOrWhiteSpace(active.initialRunJson))
        { save.activeMissionReplay = null; active = null; }
        if (active != null && !active.completed && active.seed == run.seed && active.floor == run.floor)
            return active;

        if (active != null && !active.completed)
        {
            active.title += " • INTERROMPIDO";
            active.durationSeconds = active.totalTicks * FixedDelta;
            save.missionReplays.Add(active);
        }

        save.missionReplaySequence++;
        active = new MissionReplayRecord
        {
            replayId = "replay-" + save.missionReplaySequence + "-" + DateTime.UtcNow.Ticks,
            title = Title(run),
            floor = run.isFtuePrologue ? 0 : Math.Max(1, run.floor),
            seed = run.seed,
            recordedUtcTicks = DateTime.UtcNow.Ticks,
            integrityVersion = 1,
            initialRunJson = JsonUtility.ToJson(run),
            outcome = MissionPhase.Active
        };
        save.activeMissionReplay = active;
        Trim(save);
        return active;
    }

    public static void CaptureInput(GameSaveData save, MissionRun run, float x, float z,
        bool attacking, bool skill, bool automatic)
    {
        MissionReplayRecord record = EnsureActive(save, run);
        if (record == null) return;
        x = QuantizeAxis(x);
        z = QuantizeAxis(z);
        if (!record.hasInputState || Math.Abs(record.lastMoveX - x) > 0.001f ||
            Math.Abs(record.lastMoveZ - z) > 0.001f || record.lastAutomatic != automatic ||
            record.lastAttacking != attacking)
        {
            record.commands.Add(new MissionReplayCommand
            {
                tick = record.totalTicks,
                kind = MissionReplayCommandKind.Input,
                x = x,
                z = z,
                value = (automatic ? 1 : 0) | (attacking ? 2 : 0)
            });
            record.hasInputState = true;
            record.lastMoveX = x;
            record.lastMoveZ = z;
            record.lastAutomatic = automatic;
            record.lastAttacking = attacking;
        }
        if (skill)
            record.commands.Add(new MissionReplayCommand { tick = record.totalTicks, kind = MissionReplayCommandKind.Skill });
        record.totalTicks++;
        record.durationSeconds = record.totalTicks * FixedDelta;
    }

    public static void RecordOrder(GameSaveData save, MissionRun run, SquadOrder order) =>
        Add(save, run, MissionReplayCommandKind.Order, (int)order);

    public static void RecordFormation(GameSaveData save, MissionRun run, SquadFormation formation) =>
        Add(save, run, MissionReplayCommandKind.Formation, (int)formation);

    public static void RecordTarget(GameSaveData save, MissionRun run, string targetId) =>
        Add(save, run, MissionReplayCommandKind.Target, 0, targetId);

    public static void RecordNode(GameSaveData save, MissionRun run, int nodeId) =>
        Add(save, run, MissionReplayCommandKind.EnterNode, nodeId);

    public static void RecordChoice(GameSaveData save, MissionRun run, int option) =>
        Add(save, run, MissionReplayCommandKind.ResolveChoice, option);

    public static void RecordRetreat(GameSaveData save, MissionRun run, bool forced) =>
        Add(save, run, MissionReplayCommandKind.Retreat, forced ? 1 : 0);

    public static void RecordDeploy(GameSaveData save, MissionRun run, int team) =>
        Add(save, run, MissionReplayCommandKind.DeployTeam, team);

    public static void RecordBlessingNode(GameSaveData save, MissionRun run, int node) =>
        Add(save, run, MissionReplayCommandKind.BlessingNode, node);

    public static MissionReplayRecord Complete(GameSaveData save, MissionRun run)
    {
        if (save == null || run == null) return null;
        MissionReplayRecord record = save.activeMissionReplay;
        if (record == null || record.seed != run.seed || record.floor != run.floor) return null;
        record.completed = run.phase != MissionPhase.Active;
        record.outcome = run.phase;
        record.durationSeconds = record.totalTicks * FixedDelta;
        record.finalChecksum = Checksum(run);
        if (record.integrityVersion == 1) record.finalStateJson = JsonUtility.ToJson(run);
        if (!save.missionReplays.Contains(record)) save.missionReplays.Add(record);
        save.activeMissionReplay = null;
        Trim(save);
        return record;
    }

    public static MissionRun CreatePlayback(MissionReplayRecord record, out MissionReplayPlaybackCursor cursor,
        out string message)
    {
        cursor = null;
        message = "Gravação inválida.";
        if (record == null || string.IsNullOrWhiteSpace(record.initialRunJson)) return null;
        try
        {
            MissionRun run = JsonUtility.FromJson<MissionRun>(record.initialRunJson);
            if (run == null || run.heroes == null || run.heroes.Count == 0) return null;
            if (run.enemies == null) run.enemies = new List<CombatUnit>();
            // JsonUtility turns an absent enemy feat snapshot into an empty
            // object. Restore absence so replay bleeding/kill tracking cannot
            // mutate counters that did not exist in the recorded simulation.
            foreach (CombatUnit enemy in run.enemies)
                if (enemy != null && enemy.enemy && enemy.feat != null &&
                    (enemy.feat.kills == null || enemy.feat.kills.Count == 0) &&
                    (enemy.feat.modifiers == null || enemy.feat.modifiers.Count == 0) && enemy.feat.criticalHits == 0 &&
                    !enemy.feat.trainedHunter && !enemy.feat.trainedGatherer &&
                    !enemy.feat.enteredNearDeath && !enemy.feat.bled)
                    enemy.feat = null;
            if (run.nodes == null) run.nodes = new List<TowerNode>();
            if (run.journeyLog == null) run.journeyLog = new List<string>();
            run.briefingAcknowledged = true;
            cursor = new MissionReplayPlaybackCursor { record = record };
            message = record.title + " • " + Duration(record.durationSeconds) + ". Reprodução isolada: sem recompensas ou alterações na campanha.";
            return run;
        }
        catch (Exception exception)
        {
            message = "A gravação não pôde ser lida: " + exception.Message;
            return null;
        }
    }

    /// Returns true while another recorded tick is available.
    public static bool StepPlayback(MissionRun run, MissionReplayPlaybackCursor cursor)
    {
        if (run == null || cursor == null || cursor.record == null || cursor.finished) return false;
        bool skill = false;
        List<MissionReplayCommand> commands = cursor.record.commands ?? new List<MissionReplayCommand>();
        while (cursor.commandIndex < commands.Count && commands[cursor.commandIndex].tick <= cursor.tick)
        {
            MissionReplayCommand command = commands[cursor.commandIndex++];
            Apply(run, cursor, command, ref skill);
        }

        if (run.phase == MissionPhase.Active && !run.choosingRoute && !run.awaitingRoomChoice &&
            cursor.tick < cursor.record.totalTicks)
            MissionSimulation.Step(run, FixedDelta, cursor.moveX, cursor.moveZ, cursor.attacking, skill, cursor.automatic);
        cursor.tick++;

        bool ticksRemain = cursor.tick < cursor.record.totalTicks;
        bool commandsRemain = cursor.commandIndex < commands.Count;
        if (!ticksRemain && !commandsRemain || run.phase != MissionPhase.Active)
        {
            // Apply commands scheduled exactly after the last simulated tick
            // (notably a recorded voluntary retreat).
            while (cursor.commandIndex < commands.Count && commands[cursor.commandIndex].tick <= cursor.tick)
            {
                MissionReplayCommand command = commands[cursor.commandIndex++];
                Apply(run, cursor, command, ref skill);
            }
            cursor.finished = true;
            cursor.integrity = ReplayIntegrityRules.Verify(run, cursor.record);
            cursor.checksumMatches = cursor.integrity == ReplayIntegrity.Verified;
            return false;
        }
        return true;
    }

    public static bool Delete(GameSaveData save, string replayId)
    {
        if (save == null || save.missionReplays == null || string.IsNullOrWhiteSpace(replayId)) return false;
        return save.missionReplays.RemoveAll(record => record != null && record.replayId == replayId) > 0;
    }

    public static string Duration(float seconds)
    {
        int total = Math.Max(0, (int)Math.Round(seconds));
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    public static int Checksum(MissionRun run)
    {
        if (run == null) return 0;
        string json = JsonUtility.ToJson(run);
        if (run.navigationRulesVersion <= 0) json = json.Replace("\"navigationRulesVersion\":0,", "");
        if (run.worldEncounterVersion <= 0) json = json.Replace(",\"worldEncounterVersion\":0", "")
            .Replace(",\"encounterFactionName\":\"\"", "").Replace(",\"encounterFactionName\":null", "");
        if (!run.isFtuePrologue) json = json.Replace(",\"isFtuePrologue\":false", ""); // Preserve checksums of pre-v077 snapshots.
        json = MissionSimulation.LegacyCompositionJson(json);
        if (run.dungeon == null || run.dungeon.version <= 0)
            json = json.Replace(",\"dungeon\":null", "")
                .Replace(",\"dungeon\":{\"version\":0,\"rotationKey\":0,\"weekly\":false}", "");
        if (run.encounter == null || run.encounter.version <= 0) json = TowerChallengeRules.LegacyReplayJson(json);
        if (!MortalityRules.Enabled(run)) json = MortalityRules.LegacyChecksumJson(json);
        if (run.featRulesVersion <= 0) json = FeatRules.LegacyChecksumJson(json);
        unchecked
        {
            uint hash = 2166136261;
            for (int i = 0; i < json.Length; i++) { hash ^= json[i]; hash *= 16777619; }
            return (int)hash;
        }
    }

    static MissionReplayRecord EnsureActive(GameSaveData save, MissionRun run)
    {
        if (save == null || run == null || run.isTutorialReplay) return null;
        return save.activeMissionReplay != null && save.activeMissionReplay.seed == run.seed &&
            save.activeMissionReplay.floor == run.floor ? save.activeMissionReplay : Begin(save, run);
    }

    static void Add(GameSaveData save, MissionRun run, MissionReplayCommandKind kind, int value = 0, string text = null)
    {
        MissionReplayRecord record = EnsureActive(save, run);
        if (record == null) return;
        record.commands.Add(new MissionReplayCommand { tick = record.totalTicks, kind = kind, value = value, text = text });
    }

    static void Apply(MissionRun run, MissionReplayPlaybackCursor cursor, MissionReplayCommand command, ref bool skill)
    {
        switch (command.kind)
        {
            case MissionReplayCommandKind.Input:
                cursor.moveX = command.x;
                cursor.moveZ = command.z;
                cursor.automatic = (command.value & 1) != 0;
                cursor.attacking = (command.value & 2) != 0;
                break;
            case MissionReplayCommandKind.Skill: skill = true; break;
            case MissionReplayCommandKind.Order: run.order = (SquadOrder)command.value; break;
            case MissionReplayCommandKind.Formation: run.formation = (SquadFormation)command.value; break;
            case MissionReplayCommandKind.Target: run.selectedEnemyId = command.text; break;
            case MissionReplayCommandKind.EnterNode:
                TowerRules.EnterNode(run, command.value, out _);
                break;
            case MissionReplayCommandKind.ResolveChoice:
                TowerRules.ResolveChoice(run, command.value, out _);
                break;
            case MissionReplayCommandKind.Retreat:
                MissionSimulation.Retreat(run, command.value != 0);
                break;
            case MissionReplayCommandKind.DeployTeam: TowerChallengeRules.Deploy(run, command.value); break;
            case MissionReplayCommandKind.BlessingNode: TowerChallengeRules.TraceNode(run, command.value); break;
        }
    }

    static float QuantizeAxis(float value) => value > 0.25f ? 1f : value < -0.25f ? -1f : 0f;

    static string Title(MissionRun run)
    {
        if (run.isExplorationDungeon) return "Exploração • marco " + run.explorationMilestoneFloor;
        if (run.isDailyDungeon) return "Dungeon diária • " + DailyDungeonRules.DungeonName(run.dailyDungeonType, run.dailyDungeonDifficulty);
        if (run.isDailyMission) return "Missão diária • " + MissionObjectiveRules.Name(run.objectiveType);
        if (run.isTutorial || run.isTutorialFirstFloor) return "Tutorial • andar " + Math.Max(1, run.floor);
        return "Andar " + Math.Max(1, run.floor) + " • " + MissionObjectiveRules.Name(run.objectiveType);
    }

    static void Trim(GameSaveData save)
    {
        if (save?.missionReplays == null) return;
        // List.Sort is unstable: equal wall-clock timestamps can reorder a full archive
        // on every load. Preserve recorded insertion order for ties and replay contents.
        for (int i = 1; i < save.missionReplays.Count; i++)
        {
            MissionReplayRecord record = save.missionReplays[i];
            long ticks = record?.recordedUtcTicks ?? 0;
            int j = i - 1;
            while (j >= 0 && (save.missionReplays[j]?.recordedUtcTicks ?? 0) > ticks)
            {
                save.missionReplays[j + 1] = save.missionReplays[j];
                j--;
            }
            save.missionReplays[j + 1] = record;
        }
        while (save.missionReplays.Count > MaximumSavedReplays) save.missionReplays.RemoveAt(0);
    }
}
