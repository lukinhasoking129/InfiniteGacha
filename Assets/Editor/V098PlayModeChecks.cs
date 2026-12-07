using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V098PlayModeChecks
{
    const string Flag = "V098.Teams", Before = "V098.Before", Graphics = "V098.Graphics";
    static string Output => "Docs/" + GachaUI.UiVersion;
    static bool started, finished; static int code, checks; static double deadline;
    static V098PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBaselineBatch() => Begin(true, true);
    public static void RunBatch() => Begin(false, true);
    public static void RunPreviewBatch() { SessionState.SetBool("V098.Preview", true); Begin(false, true); }
    public static void RunHeadlessBatch() => Begin(false, false);
    public static void RunRobustnessBatch() { SessionState.SetBool("V098.Robust", true); Begin(false, false); }
    static void Begin(bool before, bool graphics)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated save required");
        if (before) throw new InvalidOperationException("Before runner expired: baseline was captured before implementation; do not relabel the new screen as before.");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Before, before); SessionState.SetBool(Graphics, graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    { started = finished = false; checks = code = 0; deadline = EditorApplication.timeSinceStartup + 480; EditorApplication.update -= Tick; EditorApplication.update += Tick; Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe; }
    static void Observe(string text, string trace, LogType type) { if (!finished && (type == LogType.Error || type == LogType.Exception)) Finish(false, text); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying) { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return; }
        if (finished) return;
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var owner = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (owner?.NavigationUI == null || owner.StartupUI == null) return;
        started = true; owner.StartCoroutine(Safe(Run(owner)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Teams flow completed"); yield break; } yield return next;
        }
    }
    static IEnumerator Run(GachaUI owner)
    {
        var save = GameSaveService.Current; save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        owner.StartupUI.DismissForAutomatedTest();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.gameObject.SetActive(false);
        if (SessionState.GetBool(Before, false))
        {
            owner.NavigationUI.Show(NexusPage.Preparation); yield return null; yield return null;
            Capture(owner, "Before-Preparation", 1920, 1080);
            owner.NavigationUI.Show(NexusPage.Party); yield return null; yield return null;
            Capture(owner, "Before-Teams", 1920, 1080); Check(true, "Baseline recorded"); yield break;
        }
        yield return Exercise(owner);
        if (SessionState.GetBool("V0981.Headless",false)) yield return V0981PlayModeChecks.ExerciseHeadless(owner);
        if (SessionState.GetBool("V098.Robust",false)) yield return Robustness(owner);
    }
    static void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException(why); }
    static void Capture(GachaUI owner, string name, int width, int height)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        var canvas = owner.gemsText.GetComponentInParent<Canvas>(); var mode = canvas.renderMode; var prior = canvas.worldCamera; float distance = canvas.planeDistance;
        bool touch = GameInput.ForceTouchForTests; GameInput.ForceTouchForTests = width == 2340 || width == 2360;
        var scaler = canvas.GetComponent<CanvasScaler>(); bool enabled = scaler.enabled; float scale = canvas.scaleFactor;
        var active = RenderTexture.active; var node = new GameObject("TeamsQACamera"); var camera = node.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24); var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black; camera.cullingMask = 1 << canvas.gameObject.layer;
            camera.targetTexture = target; target.Create(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            scaler.enabled = false; canvas.scaleFactor = Mathf.Pow(width / scaler.referenceResolution.x, 1 - scaler.matchWidthOrHeight) * Mathf.Pow(height / scaler.referenceResolution.y, scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases();
            if (!SessionState.GetBool(Before, false)) { var view = owner.NavigationUI.CurrentPage == NexusPage.Party ? owner.NavigationUI.TeamsView : owner.NavigationUI.PreparationView; view.ReflowForCapture(); Canvas.ForceUpdateCanvases(); }
            if (!SessionState.GetBool(Before,false)) ValidateLayout(owner.NavigationUI.CurrentPage==NexusPage.Party?owner.NavigationUI.TeamsView:owner.NavigationUI.PreparationView);
            camera.Render();
            if (!SessionState.GetBool(Before,false)) ValidateRenderedTeamCards(owner.NavigationUI.CurrentPage==NexusPage.Party?owner.NavigationUI.TeamsView:owner.NavigationUI.PreparationView);
            RenderTexture.active = target; picture.ReadPixels(new Rect(0, 0, width, height), 0, 0); picture.Apply();
            Directory.CreateDirectory(Output + "/Captures"); File.WriteAllBytes(Output + "/Captures/" + name + "-" + width + "x" + height + ".png", picture.EncodeToPNG());
        }
        finally
        {
            canvas.renderMode = mode; canvas.worldCamera = prior; canvas.planeDistance = distance; canvas.scaleFactor = scale; scaler.enabled = enabled; RenderTexture.active = active; camera.targetTexture = null; target.Release(); UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(picture); UnityEngine.Object.DestroyImmediate(node);
            GameInput.ForceTouchForTests = touch;
            if (!SessionState.GetBool(Before, false)) { Canvas.ForceUpdateCanvases(); (owner.NavigationUI.CurrentPage == NexusPage.Party ? owner.NavigationUI.TeamsView : owner.NavigationUI.PreparationView).ReflowForCapture(); }
        }
    }
    static void Finish(bool ok, string message)
    {
        if (finished) return; finished = true; code = ok ? 0 : 1; Directory.CreateDirectory(Output);
        File.WriteAllText(Output + "/" + (SessionState.GetBool(Before, false) ? "baseline" : SessionState.GetBool("V098.Robust",false) ? "robustness" : SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt", (ok ? "PASS " : "FAIL ") + checks + "\n" + message);
        SessionState.EraseBool("V098.Robust");
        SessionState.EraseBool("V0981.Headless");
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
