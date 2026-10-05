using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Isolated real Nexus check: 48 residents, short recording, bounded resources.
/// Headless mode never claims to validate visible contacts or GPU performance.
[InitializeOnLoad]
public static class V083PlayModeChecks
{
    const string Flag = "V083.Active", Graphics = "V083.Graphics";
    static bool started, finished; static int checks, code; static double deadline; static string failure;
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static V083PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunHeadlessBatch() => Begin(false);
    public static void RunBatch() => Begin(true);
    static void Begin(bool graphics)
    {
        if (!GameSaveService.IsValidationSession || PresentationPerformance.ResidentDisplayLimit < 20)
            throw new InvalidOperationException("Use isolated validation with -residentTrafficStress");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Graphics, graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 180;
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
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui?.StartupUI == null || ui.NavigationUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "48 real residents, continuous movement, doors, no body overlap, RNG unchanged"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s = GameSaveService.Current;
        s.tutorialCompleted = true; s.ftue = null; s.story = null; s.activeMission = null; s.missionInProgress = false;
        s.heroes.Clear(); s.partyHeroIds.Clear(); foreach (var party in s.partyPresets) party.heroIds.Clear();
        for (int i = 0; i < 50; i++)
        {
            var hero = CharacterSliceStage.Sample(i % 2 != 0);
            hero.instanceId = "resident-traffic-" + i; hero.displayName = "Residente " + (i + 1); hero.visualSeed += i * 103;
            s.heroes.Add(hero);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null; yield return null;
        var world = UnityEngine.Object.FindObjectOfType<NexusWorldView>(); Check(world != null && world.ResidentCount == 48, "Population setup");
        var residents = (IList)typeof(NexusWorldView).GetField("residents", Private).GetValue(world);
        var roots = new Transform[residents.Count]; var previous = new Vector3[residents.Count];
        for (int i = 0; i < roots.Length; i++)
        {
            roots[i] = ((GameObject)residents[i].GetType().GetField("root").GetValue(residents[i])).transform;
            previous[i] = roots[i].localPosition;
        }
        int rng = s.randomState, moved = 0, captures = 0; float start = Time.unscaledTime, captureAt = start;
        var folder = "Docs/0.83.0/Captures-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
        if (SessionState.GetBool(Graphics, false)) Directory.CreateDirectory(folder);
        while (Time.unscaledTime - start < 12)
        {
            yield return null;
            for (int i = 0; i < roots.Length; i++)
            {
                var p = roots[i].localPosition;
                Check((p - previous[i]).magnitude < .08f, "Resident relocated during traffic " + i);
                if ((p - previous[i]).sqrMagnitude > .000001f) moved++;
                previous[i] = p;
                bool inside = (bool)residents[i].GetType().GetField("insideBuilding").GetValue(residents[i]);
                if (inside) continue;
                for (int j = i + 1; j < roots.Length; j++)
                    if (!(bool)residents[j].GetType().GetField("insideBuilding").GetValue(residents[j]))
                        Check(Vector3.Distance(p, roots[j].localPosition) >= ResidentLocalAvoidance.Clearance - .001f,
                            "Visible body overlap " + i + "/" + j);
            }
            if (Time.unscaledTime >= captureAt && world.VisibleResidentCount >= 20 && captures < 8)
            {
                captureAt = Time.unscaledTime + 1; captures++;
                if (SessionState.GetBool(Graphics, false)) Check(world.CaptureFrame(Path.Combine(folder, "Nexus-" + captures.ToString("D2") + ".png")), "Empty world capture");
            }
        }
        Check(moved > 100 && captures >= 5, "Not enough visible residents/movement samples");
        Check(s.randomState == rng, "Resident presentation consumed campaign RNG");
        // Door ownership must exclude an opposing stream, then release normally.
        var acquire = typeof(NexusWorldView).GetMethod("TryAcquireResidentDoor", Private);
        for (int i = 0; i < residents.Count; i++) residents[i].GetType().GetField("doorLeaseBuildingId").SetValue(residents[i], null);
        Check((bool)acquire.Invoke(world, new object[] { residents[0], "test-door" }), "First door reservation");
        Check(!(bool)acquire.Invoke(world, new object[] { residents[1], "test-door" }), "Two opposing door leases");
        residents[0].GetType().GetField("doorLeaseBuildingId").SetValue(residents[0], null);
        Check((bool)acquire.Invoke(world, new object[] { residents[1], "test-door" }), "Door lease not released");
    }
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1; Directory.CreateDirectory("Docs/0.83.0");
        File.WriteAllText("Docs/0.83.0/" + (SessionState.GetBool(Graphics, false) ? "playmode-graphics.txt" : "playmode-headless.txt"),
            (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V083_PLAYMODE_" + (success ? "PASS " : "FAIL ") + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
