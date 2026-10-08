using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// Isolated native baseline; captures the actual legacy HUD, never the owner's save.
[InitializeOnLoad]
public static class V096BaselineChecks
{
    const string Active = "V096Baseline.Active";
    static bool started, ended;
    static double deadline;
    static V096BaselineChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation store required");
        if(File.Exists("Docs/0.96.0/Before/normal.png"))throw new InvalidOperationException("Baseline is immutable; use the checkpoint in a separate checkout for a new comparison.");
        SessionState.SetBool(Active, true); Subscribe(); EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); EditorApplication.EnterPlaymode();
    }
    static void Subscribe() { started = ended = false; deadline = EditorApplication.timeSinceStartup + 180; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
    static void Tick()
    {
        if (ended && !EditorApplication.isPlaying) { SessionState.EraseBool(Active); EditorApplication.update -= Tick; EditorApplication.Exit(0); return; }
        if (EditorApplication.timeSinceStartup > deadline) { EditorApplication.Exit(1); return; }
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (started || !EditorApplication.isPlaying || ui?.NavigationUI == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Run(ui));
    }
    static IEnumerator Run(GachaUI ui)
    {
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            var s = GameSaveService.Current; s.tutorialCompleted = true; s.ftue = null; s.story = null; s.activeMission = null; s.heroes.Clear();
            s.partyHeroIds.Clear(); foreach (var p in s.partyPresets) p.heroIds.Clear();
            for (int i = 0; i < 10; i++) { var h = CharacterSliceStage.Sample(i % 2 != 0); h.instanceId = "hud-fixture-" + i; h.displayName = "Residente " + (i + 1); h.visualSeed += i * 103; s.heroes.Add(h); }
            ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Nexus);
            yield return null; yield return null; Capture(ui, "normal");
            Invoke(ui.NavigationUI, "OnBaseSelection", s.nexusBuildings[0]); yield return null; Capture(ui, "building");
            Invoke(ui.NavigationUI, "OnBaseHeroSelected", s.heroes[0]); yield return null; Capture(ui, "resident");
            Invoke(ui.NavigationUI, "ToggleConstructionCatalog"); yield return null; Capture(ui, "catalog");
            Invoke(ui.NavigationUI, "CloseBasePopups"); NexusCompanionUI.Instance.ShowHelp(); yield return null; Capture(ui, "help");
            NexusCompanionUI.Instance.CloseHelp(); ui.StartupUI.OpenInGameSettings(); yield return null; Capture(ui, "settings");
        }
        ended = true; EditorApplication.ExitPlaymode();
    }
    static void Invoke(object target, string method, params object[] args) => target.GetType().GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, args);
    static void Capture(GachaUI ui, string state)
    {
        var canvas = ui.gemsText.GetComponentInParent<Canvas>(); var previousMode = canvas.renderMode; var previousCamera = canvas.worldCamera; var previousDistance = canvas.planeDistance;
        var go = new GameObject("HudBaselineCamera"); var camera = go.AddComponent<Camera>(); var rt = new RenderTexture(1920, 1080, 24); var image = new Texture2D(1920, 1080, TextureFormat.RGB24, false); var active = RenderTexture.active;
        try {
            rt.Create(); camera.targetTexture = rt; camera.cullingMask = 1 << canvas.gameObject.layer; camera.backgroundColor = Color.black; camera.clearFlags = CameraClearFlags.SolidColor;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1; Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = rt;
            image.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); image.Apply(); Directory.CreateDirectory("Docs/0.96.0/Before"); File.WriteAllBytes("Docs/0.96.0/Before/" + state + ".png", image.EncodeToPNG());
        } finally { canvas.renderMode = previousMode; canvas.worldCamera = previousCamera; canvas.planeDistance = previousDistance; RenderTexture.active = active; camera.targetTexture = null; rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(image); UnityEngine.Object.DestroyImmediate(go); }
    }
}
