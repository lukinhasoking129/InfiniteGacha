using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Opt-in, save-isolated actual UI paths. Graphics requires a separate flag.
[InitializeOnLoad]
public static partial class V085PlayModeChecks
{
    const string Flag = "V085.Active", Graphics = "V085.Graphics";
    static bool started, finished;
    static int checks, code;
    static double deadline;
    static string failure, captureFolder;
    static V085PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
        started = finished = false; checks = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 180;
        captureFolder = "Docs/0.85.0/Captures-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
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
            Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return;
        }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui?.NavigationUI == null || ui.StartupUI == null || HeroPreviewPanel.Instance == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "Weapon/armor/hero, P24 ceremonies, nested equipment confirmation, capacity and settings; actual raycasts."); yield break; }
            yield return next;
        }
    }
    static void Finish(bool ok, string why)
    {
        if (finished) return; finished = true; code = ok ? 0 : 1;
        Directory.CreateDirectory("Docs/0.85.0");
        File.WriteAllText("Docs/0.85.0/" + (SessionState.GetBool(Graphics, false) ? "playmode-graphics" : "playmode-headless") + ".txt",
            (ok ? "PASS " : "FAIL ") + checks + "\n" + why + "\nCaptures: " + (SessionState.GetBool(Graphics, false) ? captureFolder : "not requested"));
        Debug.Log("V085_PLAY_" + (ok ? "PASS " : "FAIL ") + why);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
