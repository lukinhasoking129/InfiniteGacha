using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V097PlayModeChecks
{
    const string Flag = "V097.Shop", Baseline = "V097.Baseline", Graphics = "V097.Graphics";
    static bool started, finished; static int code, checks; static double deadline;
    static string OutputRoot => "Docs/" + GachaUI.UiVersion;
    static V097PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBaselineBatch() => Begin(true, true);
    public static void RunBatch() => Begin(false, true);
    public static void RunHeadlessBatch() => Begin(false, false);
    static void Begin(bool baseline, bool graphics)
    {
        if (baseline) throw new InvalidOperationException("Pre-change baseline runner expired; do not label the new UI as Before.");
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation save required");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Baseline, baseline); SessionState.SetBool(Graphics, graphics);
        if (graphics) EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Subscribe(); EditorApplication.EnterPlaymode();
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
        if (!SessionState.GetBool(Graphics, false))
        {
            started = true; GameText.Initialize(null);
            var node = new GameObject("ShopIsolatedCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = node.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = node.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080);
            var events = new GameObject("Events", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
            var root = RosterUiElements.Rect("CombatShop", node.transform); RosterUiElements.Stretch(root);
            var view = root.gameObject.AddComponent<CombatShopView>();
            view.Initialize(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"), canvas, () => GameSaveService.Save(), () => {});
            view.StartCoroutine(Safe(ExerciseShop(view, null))); return;
        }
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui?.NavigationUI == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Shop flow completed"); yield break; } yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save = GameSaveService.Current; save.tutorialCompleted = true; save.ftue = null; save.story = null;
        save.activeMission = null; save.gold = 1000000; save.gems = 100000; ui.StartupUI.DismissForAutomatedTest();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.gameObject.SetActive(false);
        ui.NavigationUI.Show(NexusPage.CombatShop); yield return null; yield return null;
        if (SessionState.GetBool(Baseline, false)) { Capture(ui, "Before", 1920, 1080); yield break; }
        yield return Exercise(ui);
    }
    static void Check(bool value, string why) { checks++; if (!value) throw new InvalidOperationException(why); }
    static void Capture(GachaUI ui, string name, int width, int height)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        var canvas = ui.gemsText.GetComponentInParent<Canvas>(); var mode = canvas.renderMode; var prior = canvas.worldCamera; float distance = canvas.planeDistance;
        var scaler = canvas.GetComponent<CanvasScaler>(); bool scalerEnabled = scaler.enabled; float scale = canvas.scaleFactor;
        bool touch = GameInput.ForceTouchForTests; GameInput.ForceTouchForTests = width == 2340 || width == 2556 || width == 2360;
        var active = RenderTexture.active; var node = new GameObject("ShopQACamera"); var camera = node.AddComponent<Camera>();
        var target = new RenderTexture(width, height, 24); var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        try
        {
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black; camera.cullingMask = 1 << canvas.gameObject.layer;
            camera.targetTexture = target; target.Create(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            // CanvasScaler.Update does not run during a synchronous offscreen camera render.
            scaler.enabled = false;
            canvas.scaleFactor = Mathf.Pow(width / scaler.referenceResolution.x, 1 - scaler.matchWidthOrHeight) * Mathf.Pow(height / scaler.referenceResolution.y, scaler.matchWidthOrHeight);
            Canvas.ForceUpdateCanvases(); if (!SessionState.GetBool(Baseline, false)) { ui.NavigationUI.ShopView.ReflowForCapture(); Canvas.ForceUpdateCanvases(); ValidateShopLayout(ui.NavigationUI.ShopView); }
            camera.Render(); RenderTexture.active = target; image.ReadPixels(new Rect(0, 0, width, height), 0, 0); image.Apply();
            Directory.CreateDirectory(OutputRoot + "/Captures"); File.WriteAllBytes(OutputRoot + "/Captures/" + name + "-" + width + "x" + height + ".png", image.EncodeToPNG());
        }
        finally { GameInput.ForceTouchForTests = touch; canvas.renderMode = mode; canvas.worldCamera = prior; canvas.planeDistance = distance; canvas.scaleFactor = scale; scaler.enabled = scalerEnabled; RenderTexture.active = active; camera.targetTexture = null; target.Release(); UnityEngine.Object.DestroyImmediate(target); UnityEngine.Object.DestroyImmediate(image); UnityEngine.Object.DestroyImmediate(node); if (!SessionState.GetBool(Baseline, false)) ui.NavigationUI.ShopView.ReflowForCapture(); }
    }
    static void Finish(bool ok, string message)
    {
        if (finished) return; finished = true; code = ok ? 0 : 1; Directory.CreateDirectory(OutputRoot);
        File.WriteAllText(OutputRoot + "/" + (SessionState.GetBool(Baseline, false) ? "baseline" : SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt", (ok ? "PASS " : "FAIL ") + checks + "\n" + message);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
    static IEnumerator Exercise(GachaUI ui) => ExerciseShop(ui.NavigationUI.ShopView, ui);
}
