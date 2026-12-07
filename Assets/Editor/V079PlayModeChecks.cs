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

/// Explicit, isolated stored-weapon UI check. Never runs graphics on import.
[InitializeOnLoad]
public static class V079PlayModeChecks
{
    const string Flag = "V079.Active", Graphics = "V079.Graphics";
    static bool started, finished; static int checks, code; static double deadline; static string failure;
    static V079PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
            if (!more) { Finish(true, "Chakram equipped through real Preparation buttons; filters, confirmation and saved assignment."); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save = GameSaveService.Current; var fixture = V079DomainChecks.Fixture();
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.activePartyIndex = 0; save.partyHeroIds = save.partyPresets[0].heroIds;
        // A two-item arsenal keeps the requested capture focused. Neither is
        // spawned by the gacha, and neither fixture enters the user's save.
        save.equipmentInventory = fixture.equipmentInventory.FindAll(i => i.weapon == HeroWeapon.Chakram || i.weapon == HeroWeapon.Longbow);
        save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null; save.testMode = false;
        var hero = save.heroes.Find(h => h.instanceId == save.partyHeroIds[0]);
        hero.displayName = "Lina • teste de porte";
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged();
        ui.NavigationUI.Show(NexusPage.Preparation); yield return null; yield return null;
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        Check(hero.storedSecondaryWeaponId == null, "Fixture already equipped");
        Click("StoredWeapon", 0); yield return null;
        Check(GameObject.Find("SelectEquipment_stored79_Chakram") != null, "Chakram missing from available backups");
        Check(GameObject.Find("SelectEquipment_stored79_Longbow") == null, "Longbow leaked into backup list");
        var row = GameObject.Find("SelectEquipment_stored79_Chakram");
        Click(row.GetComponentsInChildren<Button>().Single(b => b.name == "Choose"), 0); yield return null;
        Check(hero.storedSecondaryWeaponId == null, "Equipped before confirmation");
        Click("ConfirmEquipmentChange", 0); yield return null; yield return null;
        Check(hero.storedSecondaryWeaponId == "stored79_Chakram", "Real UI did not equip Chakram");
        Check(GameObject.Find("Slot_StoredSecondary").GetComponentsInChildren<Text>().Any(t => t.text.IndexOf("Chakram",StringComparison.OrdinalIgnoreCase)>=0), "Preparation label missing stored item");
        Capture(ui, "Chakram-arma-guardada");
        Click("StoredWeapon", -1); yield return null;
        var current = GameObject.Find("EquipmentSelection").GetComponentsInChildren<Text>().Single(t => t.name == "Current");
        Check(current.text.IndexOf("Chakram",StringComparison.OrdinalIgnoreCase)>=0, "Current slot summary incorrect");
        Check(GameObject.Find("SelectEquipment_stored79_Chakram").GetComponentsInChildren<Button>().Single(b => b.name == "Choose").interactable == false, "Equipped action still enabled");
        Capture(ui, "Chakram-arsenal-atual");
        Check(GameSaveService.Current.heroes.Find(h => h.instanceId == hero.instanceId).storedSecondaryWeaponId == "stored79_Chakram", "Assignment lost on refresh");
    }
    static Button ButtonNamed(string name)
    { var b = GameObject.Find(name)?.GetComponent<Button>(); Check(b != null, "Missing " + name); return b; }
    static void Click(string name, int pointer) => Click(ButtonNamed(name), pointer);
    static void Click(Button button, int pointer)
    {
        Check(button != null && button.interactable, "Button disabled"); Canvas.ForceUpdateCanvases();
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
    static void Capture(GachaUI ui, string name)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        Directory.CreateDirectory("Docs/0.79.0/Captures");
        Check(GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(), "Docs/0.79.0/Captures/" + name + ".png"), "Blank capture");
    }
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1; Directory.CreateDirectory("Docs/0.79.0");
        File.WriteAllText("Docs/0.79.0/" + (SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V079_PLAY_" + (success ? "PASS " : "FAIL ") + checks + " " + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
