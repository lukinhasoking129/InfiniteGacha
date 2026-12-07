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

/// <summary>Opt-in graphical runner. Does not execute on import or touch a real save.</summary>
[InitializeOnLoad]
public static class V069PlayModeChecks
{
    const string Flag = "V069.Play.Active";
    static bool started, finished;
    static int checks, code;
    static double deadline;
    static string failure, folder;
    static V069PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag, true); EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 180;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception)) failure = message; }
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return; }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui?.StartupUI == null || ui.NavigationUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Preparation team switching, duty labels, empty guard and mission routing"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder = Path.GetFullPath("Docs/0.69.0/Captures-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(folder);
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        var save = GameSaveService.Current; var fixture = V069DomainChecks.Fixture();
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.activePartyIndex = 0; save.partyHeroIds = save.partyPresets[0].heroIds;
        save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest();
        ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Preparation);
        yield return null; yield return null;
        VerifyRows(save, 0); Capture(ui, "Team1");
        Click("PreparationTeam2", 0); yield return null;
        VerifyRows(save, 1); Capture(ui, "Team2");
        Check(save.activePartyIndex == 1 && ReferenceEquals(save.partyHeroIds, save.partyPresets[1].heroIds), "UI selection not mission selection");
        Click("PreparationHero_" + save.partyHeroIds[1]); yield return null;
        var selected = GameObject.Find("PreparedName").GetComponent<Text>().text;
        Check(selected.Contains(save.heroes.Find(h => h.instanceId == save.partyHeroIds[1]).displayName), "Carousel not scoped to team");
        Click("PreparationTeam3", 0); yield return null;
        VerifyRows(save, 2); Check(GameObject.Find("PreparationEmptyTeam") != null, "Missing empty warning");
        Check(GameObject.Find("TeamName").GetComponent<Text>().text.Contains("3"), "Warning uses wrong team");
        foreach (string name in new[] { "MainHand", "OffHand", "StoredWeapon", "Armor", "Cargo", "Consumable", "Grip", "Rest", "PreviousHero", "NextHero" })
            Check(GameObject.Find(name) == null || !GameObject.Find(name).GetComponent<Button>().interactable, "Empty team enabled " + name);
        int day = save.campaignDay; GameObject.Find("Rest").GetComponent<Button>().onClick.Invoke();
        Check(save.campaignDay == day, "Stale empty-team callback rested inventory"); Capture(ui, "EmptyTeam");
        Click("PartySubtab", 0); yield return null;
        Check(ui.NavigationUI.CurrentPage == NexusPage.Party && save.activePartyIndex == 2, "Formation shortcut lost selected team");
        ui.NavigationUI.Show(NexusPage.Preparation); yield return null; yield return null;
        Click("PreparationTeam1"); yield return null;
        string removedId = save.partyHeroIds[0]; save.partyHeroIds.RemoveAt(0); ui.inventory.NotifyProgressChanged(); yield return null;
        VerifyRows(save, 0); Check(!GameObject.Find("PreparedName").GetComponent<Text>().text.Contains(save.heroes.Find(h => h.instanceId == removedId).displayName), "Removed hero stayed selected");
        // Snapshotting a mission must not allow switching to an unrelated team.
        save.activeMission = new MissionRun(); ui.inventory.NotifyProgressChanged(); yield return null;
        Check(!GameObject.Find("PreparationTeam2").GetComponent<Button>().interactable, "Team can switch during mission");
        GameObject.Find("PreparationTeam2").GetComponent<Button>().onClick.Invoke();
        Check(save.activePartyIndex == 0, "Mission team was mutated"); save.activeMission = null;
    }
    static void VerifyRows(GameSaveData save, int team)
    {
        var content = GameObject.Find("PreparationTeamRows")?.GetComponent<ScrollRect>().content;
        // Scroll object is intentionally inactive on an empty team.
        if (content == null) content = Resources.FindObjectsOfTypeAll<ScrollRect>().First(s => s.name == "PreparationTeamRows").content;
        var rows = content.Cast<Transform>().Where(t => t.gameObject.activeSelf).ToArray();
        Check(rows.Select(r => r.name.Substring("PreparationHero_".Length)).SequenceEqual(save.partyPresets[team].heroIds), "Mixed team/free roster");
        foreach (var row in rows)
        {
            string id = row.name.Substring("PreparationHero_".Length); var hero = save.heroes.Find(h => h.instanceId == id);
            var duty = row.GetComponentsInChildren<Text>().First(t => t.name == "Duty").text;
            Check(duty.Contains(GameText.Get("roster68.duty." + hero.squadDuty)), "Assigned duty missing");
        }
    }
    static void Click(string name, int pointer = -1)
    {
        var button = GameObject.Find(name)?.GetComponent<Button>(); Check(button != null && button.interactable, "Missing button " + name);
        Canvas.ForceUpdateCanvases(); var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left,
            position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center)) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
        Check(hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(button.transform), "Occluded " + name+" · first hit: "+(hits.Count==0?"none":hits[0].gameObject.name));
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Capture(GachaUI ui, string name) => GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(), Path.Combine(folder, name + ".png"));
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1;
        Directory.CreateDirectory("Docs/0.69.0"); File.WriteAllText("Docs/0.69.0/ui-checks.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V069_UI_" + (success ? "PASS " : "FAIL ") + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
