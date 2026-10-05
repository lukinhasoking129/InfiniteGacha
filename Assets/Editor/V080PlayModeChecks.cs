using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Limited acceptance flow; never uses the personal save or runs a global graphic benchmark.
[InitializeOnLoad]
public static partial class V080PlayModeChecks
{
    const string Flag = "V080.Active", Graphics = "V080.Graphics";
    static bool started, finished; static int checks, code; static double deadline; static string failure;
    static V080PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception)) failure = message; }
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Flag); SessionState.EraseBool(Graphics);
            EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return;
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
            if (!more) { Finish(true, "Team controls, seven duties, leader suggestions and gold/gem repeat flows through real mouse/touch buttons."); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save = GameSaveService.Current; var fixture = V069DomainChecks.Fixture();
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.activePartyIndex = 0; save.partyHeroIds = save.partyPresets[0].heroIds;
        save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null; save.testMode = false;
        save.gold = 500000; save.gems = 50000; NexusBaseRules.FindFirst(save, NexusBuildingType.Inn).level = 10;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.currency.RefreshFromSave();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        ui.Ceremony.ManualClock = true;
        var equipment = UnityEngine.Object.FindObjectOfType<EquipmentSummonUI>(); equipment.Ceremony.ManualClock = true;
        GameText.SetLocale("pt-BR", false);
        yield return Preparation(ui);
        yield return Repeats(ui, equipment);
    }
    static Button Named(string name)
    { var button = GameObject.Find(name)?.GetComponent<Button>(); Check(button != null, "Missing " + name); return button; }
    static void Click(string name, int pointer = 0) => Click(Named(name), pointer);
    static void Click(Button button, int pointer = 0)
    {
        Check(button != null && button.interactable && button.gameObject.activeInHierarchy, "Inactive/disabled button"); Canvas.ForceUpdateCanvases();
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left };
        if (SessionState.GetBool(Graphics, false))
        {
            var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
            data.position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
            Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject, "Occluded " + button.name);
        }
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static string Digest(GameSaveData s) => s.randomState + "/" + s.equipmentRandomState + "/" + s.gold + "/" + s.gems + "/" + s.totalPulls + "/" + s.totalEquipmentPulls + "/" + s.advancedPullsSinceLegendary;
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1; Directory.CreateDirectory("Docs/0.80.0");
        File.WriteAllText("Docs/0.80.0/" + (SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V080_PLAY_" + (success ? "PASS " : "FAIL ") + checks + " " + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
