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

/// <summary>Explicit graphical acceptance runner. Never runs as an import hook.</summary>
[InitializeOnLoad]
public static class V068PlayModeChecks
{
    const string Flag = "V068.Play.Active";
    static bool started, finished;
    static int code, checks;
    static double deadline;
    static string failure, folder;
    static V068PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag, true);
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
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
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
            if (!more) { Finish(true, "Grouped roster, seven duty filters, eight races, current modular photographs and fixed-loadout contract"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder = Path.GetFullPath("Docs/0.68.0/Captures-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(folder);
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        var save = GameSaveService.Current; var fixture = V068DomainChecks.RosterFixture();
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.activePartyIndex = 0; save.partyHeroIds = save.partyPresets[0].heroIds;
        save.tutorialCompleted = true; save.ftue = null; save.story = null;
        foreach (var hero in save.heroes)
        {
            HeroSquadDuty assigned = hero.squadDuty;
            HeroIdentityRules.UpgradeHero(hero); hero.squadDuty = assigned; hero.weapon = hero.offHandWeapon = HeroWeapon.None;
            // Unique IDs prevent a previous run's PNG from masking the migration.
            string old = hero.instanceId; hero.instanceId += "-" + Guid.NewGuid().ToString("N");
            foreach (var preset in save.partyPresets)
                for (int i = 0; i < preset.heroIds.Count; i++) if (preset.heroIds[i] == old) preset.heroIds[i] = hero.instanceId;
            hero.cardPortraitStar = hero.starGrade; hero.cardPortraitFileName = "pre-P23.png";
            Check(HeroCardPortraitService.LoadCurrent(hero) == null, "Old portrait admitted before recapture");
        }
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest();
        ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Heroes);
        yield return null; yield return null;
        var content = GameObject.Find("HeroRows").GetComponent<ScrollRect>().content;
        var sections = content.Cast<Transform>().Where(t => t.gameObject.activeSelf && (t.name.StartsWith("TeamSection_") || t.name == "FreeSection")).ToArray();
        Check(sections.Length == 3 && sections[0].name == "TeamSection_1" && sections[1].name == "TeamSection_2" && sections[2].name == "FreeSection", "Mixed/missing sections");
        Check(sections[0].GetComponentInChildren<Text>().text.Contains("Aurora") && sections[1].GetComponentInChildren<Text>().text.Contains("Horizonte"), "Team names absent");
        var cards = UnityEngine.Object.FindObjectsOfType<HeroRosterCardFlip>();
        Check(cards.Length == 8 && cards.All(c => c.FixedPortrait != null), "Missing current photographs");
        foreach (var hero in save.heroes)
        {
            Check(HeroPortraitRevision.IsCurrent(hero, true), "Non-P23 portrait " + hero.race);
            var card = GameObject.Find("Hero_" + hero.instanceId).GetComponentInChildren<HeroRosterCardFlip>();
            card.Toggle(); Check(card.LivePreview?.instance.GetComponentInChildren<ModularCharacterView>() != null, "Legacy preview " + hero.race);
            card.Toggle();
        }
        var canvas = ui.gemsText.GetComponentInParent<Canvas>();
        GachaUiSmokeChecks.CaptureFullCanvas(canvas, Path.Combine(folder, "Teams-top.png"));
        var scroll = GameObject.Find("HeroRows").GetComponent<ScrollRect>(); scroll.verticalNormalizedPosition = .55f;
        yield return null; GachaUiSmokeChecks.CaptureFullCanvas(canvas, Path.Combine(folder, "Teams-middle.png"));
        scroll.verticalNormalizedPosition = 0; yield return null;
        GachaUiSmokeChecks.CaptureFullCanvas(canvas, Path.Combine(folder, "Free-bottom.png"));
        for (int i = 0; i < HeroRosterProjection.Duties.Length; i++)
        {
            Click("FilterRole", i % 2 == 0 ? -1 : 0); yield return null;
            var rows = UnityEngine.Object.FindObjectsOfType<HeroRosterCardFlip>();
            int expected = save.heroes.Count(h => h.squadDuty == HeroRosterProjection.Duties[i]);
            Check(rows.Length == expected, "Duty button " + HeroRosterProjection.Duties[i]);
            GachaUiSmokeChecks.CaptureFullCanvas(canvas, Path.Combine(folder, "Duty-" + HeroRosterProjection.Duties[i] + ".png"));
        }
        Click("FilterRole"); yield return null;
        for (int i = 0; i < HeroRosterProjection.Races.Length; i++)
        {
            Click("FilterRace", 0); yield return null;
            Check(UnityEngine.Object.FindObjectsOfType<HeroRosterCardFlip>().Length == 1, "Race filter " + HeroRosterProjection.Races[i]);
        }
        Click("FilterRace"); yield return null;
        var photo = HeroCardPortraitService.LoadCurrent(save.heroes[0]); save.heroes[0].weapon = HeroWeapon.Bow;
        Check(HeroCardPortraitService.LoadCurrent(save.heroes[0]) == photo, "Equipment change invalidated photograph");
        GameSaveService.Save(); // Suppressed in default validation session.
        foreach (var hero in save.heroes) Check(HeroCardPortraitService.LoadCurrent(hero) != null, "Photograph not reloadable");
    }
    static void Click(string name, int pointer = -1)
    {
        var button = UnityEngine.Object.FindObjectsOfType<Button>().FirstOrDefault(b => b.name == name && b.gameObject.activeInHierarchy);
        Check(button != null && button.interactable, "Missing button " + name); Canvas.ForceUpdateCanvases();
        var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left,
            position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center)) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
        Check(hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(button.transform), "Occluded " + name);
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1;
        Directory.CreateDirectory("Docs/0.68.0");
        File.WriteAllText("Docs/0.68.0/ui-checks.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason + "\nCaptures: " + folder);
        Debug.Log("V068_UI_" + (success ? "PASS " : "FAIL ") + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
