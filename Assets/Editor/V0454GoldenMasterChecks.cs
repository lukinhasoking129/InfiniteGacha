using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Deterministic combat fixtures captured before the architecture refactor.</summary>
public static class V0454GoldenMasterChecks
{
    static int enteredEvents;
    static int hitEvents;
    static void OnEntered(FloorEntered value) { enteredEvents++; }
    static void OnHit(HeroHit value) { hitEvents++; }
    [Serializable]
    public sealed class Case
    {
        public int floor;
        public int seed;
        public int ticks;
        public int commands;
        public int traceHash;
        public int finalHash;
        public int replayHash;
        public MissionPhase phase;
    }

    [Serializable]
    public sealed class Fixture
    {
        public int schema = 1;
        public List<Case> cases = new List<Case>();
    }

    public static void RunBatch()
    {
        try
        {
            enteredEvents = hitEvents = 0;
            GameEventBus.Subscribe<FloorEntered>(OnEntered);
            GameEventBus.Subscribe<HeroHit>(OnHit);
            Fixture actual = Capture();
            GameEventBus.Unsubscribe<FloorEntered>(OnEntered);
            GameEventBus.Unsubscribe<HeroHit>(OnHit);
            if (enteredEvents < 5 || hitEvents == 0)
                throw new InvalidOperationException("A simulação não publicou entrada/golpes durante os fixtures.");
            if (HasArgument("-goldenRecord"))
                Debug.Log("V0454_GOLDEN_BASELINE=" + JsonUtility.ToJson(actual, true));
            else
                Compare(actual);
            Debug.Log("[V0454 Golden Master] PASSOU: " + actual.cases.Count + " andares e replays; " +
                enteredEvents + " entradas, " + hitEvents + " golpes observados.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    static Fixture Capture()
    {
        var fixture = new Fixture();
        int[] floors = { 1, 2, 5, 10, 20 };
        foreach (int floor in floors)
            fixture.cases.Add(CaptureFloor(floor, 454000 + floor * 37));
        return fixture;
    }

    static Case CaptureFloor(int floor, int seed)
    {
        var save = new GameSaveData
        {
            tutorialCompleted = true,
            worldSeed = 454000,
            worldName = "Fixture determinística",
            worldDifficulty = WorldDifficulty.Standard,
            worldEnemyArchetype = WorldEnemyArchetype.Goblins
        };
        NexusBaseRules.InitializeNewLayout(save);
        int partySize = floor == 10 ? 10 : 5;
        var party = new List<HeroInstance>(partySize);
        for (int index = 0; index < partySize; index++)
        {
            var hero = new HeroInstance
            {
                instanceId = "golden-" + floor + "-" + index,
                displayName = "Pessoa " + index,
                origin = "Fixture",
                appearance = "Fixture",
                profession = "Guarda",
                role = HeroRole.Vanguard,
                temperament = HeroTemperament.Cautious,
                starGrade = 2,
                level = 8,
                potential = 48,
                maxHealth = 90,
                currentHealth = 90,
                attack = 12,
                defense = 8,
                focus = 6,
                agility = 9,
                strength = 12,
                resistance = 8,
                intelligence = 6,
                willpower = 7,
                courage = 55,
                teamwork = 55,
                trust = 40,
                visualSeed = 4000 + index,
                isAlive = true
            };
            save.heroes.Add(hero);
            party.Add(hero);
        }
        MissionRun run = MissionSimulation.Create(party, seed, floor, save);
        run.briefingAcknowledged = true;
        MissionSimulation.BeginBattle(run);
        MissionReplayRules.Begin(save, run);
        unchecked
        {
            uint trace = 2166136261;
            int ticks = 0;
            for (int tick = 0; tick < 96 && run.phase == MissionPhase.Active; tick++)
            {
                if (tick == 24)
                {
                    run.order = SquadOrder.DefendPosition;
                    MissionReplayRules.RecordOrder(save, run, run.order);
                }
                if (tick == 48)
                {
                    run.formation = SquadFormation.Wedge;
                    MissionReplayRules.RecordFormation(save, run, run.formation);
                }
                if (tick == 72)
                {
                    run.order = SquadOrder.Advance;
                    MissionReplayRules.RecordOrder(save, run, run.order);
                }
                bool skill = tick % 29 == 0;
                MissionReplayRules.CaptureInput(save, run, 0f, 0f, false, skill, true);
                MissionSimulation.Step(run, MissionReplayRules.FixedDelta, 0f, 0f, false, skill, true);
                trace ^= (uint)MissionReplayRules.Checksum(run);
                trace *= 16777619;
                ticks++;
            }
            if (run.phase == MissionPhase.Active)
            {
                MissionReplayRules.RecordRetreat(save, run, true);
                MissionSimulation.Retreat(run, true);
            }
            MissionReplayRecord record = MissionReplayRules.Complete(save, run);
            if (record == null) throw new InvalidOperationException("Replay não foi gravado no andar " + floor);
            MissionRun playback = MissionReplayRules.CreatePlayback(record,
                out MissionReplayPlaybackCursor cursor, out string message);
            if (playback == null) throw new InvalidOperationException(message);
            int guard = 0;
            while (MissionReplayRules.StepPlayback(playback, cursor) && guard++ < 200) { }
            int replayHash = MissionReplayRules.Checksum(playback);
            int finalHash = MissionReplayRules.Checksum(run);
            if (!cursor.finished || !cursor.checksumMatches || replayHash != finalHash)
                throw new InvalidOperationException("Replay divergente no andar " + floor + ": " + message);
            return new Case
            {
                floor = floor,
                seed = seed,
                ticks = ticks,
                commands = record.commands.Count,
                traceHash = (int)trace,
                finalHash = finalHash,
                replayHash = replayHash,
                phase = run.phase
            };
        }
    }

    static void Compare(Fixture actual)
    {
        string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string path = Path.Combine(root, "Docs/0.45.4/golden-baseline.json");
        // A read-only preserved baseline may be supplied after the owner deletes
        // old Docs. The comparison and recording opt-in are otherwise unchanged.
        string[] arguments = Environment.GetCommandLineArgs();
        int baselineArgument = Array.IndexOf(arguments, "-goldenBaseline");
        if (baselineArgument >= 0)
        {
            if (baselineArgument + 1 >= arguments.Length) throw new ArgumentException("Golden baseline path missing");
            path = Path.GetFullPath(arguments[baselineArgument + 1]);
            Debug.Log("V0454_GOLDEN_READ_ONLY_BASELINE=" + path);
        }
        if (!File.Exists(path)) throw new FileNotFoundException("Golden baseline ausente", path);
        Fixture expected = JsonUtility.FromJson<Fixture>(File.ReadAllText(path));
        if (expected == null || expected.schema != 1 || expected.cases == null ||
            expected.cases.Count != actual.cases.Count)
            throw new InvalidOperationException("Formato ou quantidade de golden masters mudou.");
        for (int index = 0; index < actual.cases.Count; index++)
        {
            Case a = actual.cases[index], e = expected.cases[index];
            if (a.floor != e.floor || a.seed != e.seed || a.ticks != e.ticks ||
                a.commands != e.commands || a.traceHash != e.traceHash ||
                a.finalHash != e.finalHash || a.replayHash != e.replayHash || a.phase != e.phase)
                throw new InvalidOperationException("Andar " + a.floor + " mudou: esperado " +
                    JsonUtility.ToJson(e) + ", atual " + JsonUtility.ToJson(a));
        }
    }

    static bool HasArgument(string argument)
    {
        foreach (string value in Environment.GetCommandLineArgs())
            if (string.Equals(value, argument, StringComparison.Ordinal)) return true;
        return false;
    }
}
