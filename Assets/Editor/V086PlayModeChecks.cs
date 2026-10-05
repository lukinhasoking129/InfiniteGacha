using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static partial class V086PlayModeChecks
{
    const string Flag = "V086.Active", Graphics = "V086.Graphics";
    static bool started, finished; static int checks, exitCode; static double deadline;
    static string failure, captureFolder;
    static V086PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunHeadlessBatch() => Begin(false);
    public static void RunBatch() => Begin(true);
    static void Begin(bool graphics)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Graphics, graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 240;
        captureFolder = "Docs/0.86.0/Captures-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception)) failure = message; }
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Flag); SessionState.EraseBool(Graphics); EditorApplication.update -= Tick;
            Application.logMessageReceived -= Observe; EditorApplication.Exit(exitCode); return;
        }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui?.NavigationUI == null || ui.StartupUI == null || ui.Expedition == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "Three new worlds, actual briefing/enemies, paused gameplay views."); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        GameText.SetLocale("pt-BR", false);
        foreach (var kind in new[] { WorldEnemyArchetype.Goblins, WorldEnemyArchetype.GiantInsects, WorldEnemyArchetype.Undead })
        {
            int seed = 1;
            while (seed < 2000 && WorldEncounterRules.Primary(WorldIdentityRules.Generate(seed, true, true)) != kind) seed++;
            Check(seed < 2000, "Missing world theme " + kind);
            var save = GameSaveService.Current; var fixture = V086DomainChecks.Fixture(seed); var heroes = save.heroes;
            foreach (var field in typeof(GameSaveData).GetFields(BindingFlags.Public | BindingFlags.Instance)) field.SetValue(save, field.GetValue(fixture));
            heroes.Clear(); heroes.AddRange(fixture.heroes); save.heroes = heroes;
            save.ftue = null; save.story = null; save.returnLoop = null; save.tutorialCompleted = true;
            ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.currency.RefreshFromSave();
            ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Mission);
            yield return null;
            Check(WorldGenerationRules.ProfileLine(save).Contains(save.worldThreat), "Threat absent from visible world profile");
            Capture(ui, kind + "-mundo");
            var record = TowerRules.Record(save, 1, true);
            save.activeMission = MissionSimulation.Create(V086DomainChecks.Party(save), record.seed, 1, save);
            save.missionInProgress = true; save.activeMission.briefingAcknowledged = true;
            ui.Expedition.StartOrResume();
            if (!ui.Expedition.SimulationPaused) ui.Expedition.TogglePause();
            yield return null; yield return null;
            Check(ui.Expedition.ArenaOpen && ui.Expedition.Run.enemies.All(e => e.enemyArchetype == kind), "View shows wrong enemies");
            Check(ui.Expedition.Run.enemyFactionName == WorldEncounterRules.MissionThreat(ui.Expedition.Run), "View briefing mismatch: seed=" + seed + ", version=" + ui.Expedition.Run.worldEncounterVersion + ", actual=" + ui.Expedition.Run.enemyFactionName + ", expected=" + WorldEncounterRules.MissionThreat(ui.Expedition.Run));
            Capture(ui, kind + "-combate");
            ui.GetComponent<ExpeditionArenaView>().Close(); save.activeMission = null; save.activeMissionReplay = null;
        }
    }
    static void Finish(bool ok, string why)
    {
        if (finished) return; finished = true; exitCode = ok ? 0 : 1;
        Directory.CreateDirectory("Docs/0.86.0");
        File.WriteAllText("Docs/0.86.0/" + (SessionState.GetBool(Graphics, false) ? "playmode-graphics" : "playmode-headless") + ".txt",
            (ok ? "PASS " : "FAIL ") + checks + "\n" + why + "\nCaptures: " + (SessionState.GetBool(Graphics, false) ? captureFolder : "not requested"));
        Debug.Log("V086_PLAY_" + (ok ? "PASS " : "FAIL ") + why);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
