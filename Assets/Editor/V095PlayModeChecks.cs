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

[InitializeOnLoad]
public static partial class V095PlayModeChecks
{
    const string Active = "V095.Active", Graphics = "V095.Graphics", Report = "V095.Report";
    static string ReportRoot => SessionState.GetString(Report, "Docs/0.95.0");
    static bool Polish => ReportRoot == "Docs/0.95.1";
    static bool started, ended;
    static int checks, code;
    static string failure;
    static double deadline;
    static readonly List<string> metrics = new List<string>();
    static V095PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch() => Begin(true);
    public static void RunHeadlessBatch() => Begin(false);
    public static void RunPolishBatch() => Begin(true, "Docs/0.95.1");
    public static void RunPolishHeadlessBatch() => Begin(false, "Docs/0.95.1");
    static void Begin(bool graphics, string reportRoot = "Docs/0.95.0")
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetString(Report, reportRoot);
        SessionState.SetBool(Active, true); SessionState.SetBool(Graphics, graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = ended = false; failure = null; checks = code = 0; deadline = EditorApplication.timeSinceStartup + 480;
        metrics.Clear(); metrics.Add("operation,heroes,elapsed_ms,managed_bytes,active_candidates,objects,cameras,render_textures,scope");
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string text, string trace, LogType type) { if (!ended && (type == LogType.Error || type == LogType.Exception)) failure = text; }
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    static void Tick()
    {
        if (ended && !EditorApplication.isPlaying) { SessionState.EraseBool(Active); EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return; }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var target = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (target?.NavigationUI?.Synthesis == null || target.StartupUI == null) return;
        started = true; target.StartCoroutine(Safe(Run(target)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        using (GameSaveService.OpenIsolatedValidationStore())
        {
        while (!ended)
        {
            bool more; object value = null;
            try { more = run.MoveNext(); if (more) value = run.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Selection/review/cancel/duplicate/result/retention/pooling/locales"); yield break; }
            yield return value;
        }
        }
    }
    static IEnumerator Run(GachaUI target)
    {
        // Compare the complete save across frames without unrelated wall-clock
        // accrual/rotation. UI callbacks remain enabled; production is covered by
        // its own tests. Restore both components even if this fixture fails.
        bool navigationEnabled = target.NavigationUI.enabled;
        var returnHub = UnityEngine.Object.FindObjectOfType<ReturnHubUI>();
        bool returnHubEnabled = returnHub != null && returnHub.enabled;
        target.NavigationUI.enabled = false;
        if (returnHub != null) returnHub.enabled = false;
        try
        {
        var save = GameSaveService.Current; save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        save.pendingSynthesisReceipt = null; save.synthesisPresentation = null; save.partyHeroIds.Clear();
        foreach (var p in save.partyPresets) p.heroIds.Clear();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) { world.enabled = false; world.SetRendering(false); }
        target.StartupUI.DismissForAutomatedTest();
        if (NexusBaseRules.FindFirst(save, NexusBuildingType.Temple) == null) save.nexusBuildings.Add(new NexusBuildingState { instanceId = "v095_chamber", type = NexusBuildingType.Temple, level = 1 });
        var view = target.NavigationUI.Synthesis; view.ManualClock = true;
        var fixture = V095DomainChecks.Fixture(); save.heroes.Clear(); save.heroes.AddRange(fixture.heroes);
        PrepareFixturePortraits(view, save.heroes);
        foreach (bool touch in new[] { false, true })
        {
            GameInput.ForceTouchForTests = touch; view.Open(); yield return null; yield return null;
            Check(view.Session.DonorId == null, "Auto-selected sacrifice on entry"); Capture(target, "Empty");
            string before = JsonUtility.ToJson(save); view.Choose(false); yield return null; yield return null;
            Check(view.Candidates.Count == 2, "Receiver selector not integrated");
            Find("SearchSynthesisHero").GetComponent<InputField>().text = "ARIA"; yield return null;
            Check(view.Candidates.Count == 1 && view.Candidates[0].displayName == "Ária", "Accent-insensitive search");
            Capture(target, "Search"); view.Select("receiver", false); view.Choose(true); yield return null;
            // Shared search preferences are presentation-only; clear before choosing material.
            Click("ClearSynthesisFilters", touch); yield return null;
            var choices = view.GetComponentsInChildren<Button>(false).Where(b => b.name == "SelectSynthesisCandidate").ToArray();
            Check(choices.Count(b => b.interactable) == 1, "Receiver selectable as own material");
            Capture(target, "MaterialCandidates"); choices.First(b => b.interactable).onClick.Invoke(); yield return null;
            Check(view.Session.DonorId == "material", "Direct material selection");
            var originalPreferences = save.synthesisPresentation; save.synthesisPresentation = null;
            Check(before == JsonUtility.ToJson(save), "Selection/filters changed campaign fields"); save.synthesisPresentation = originalPreferences;
            if (Polish) V0951PlayModeChecks.Preview(view);
            Capture(target, "Preview"); int count = save.heroes.Count; view.Review(); yield return null;
            Check(view.Session.Confirming && save.heroes.Count == count, "Review consumed material");
            Check(EventSystem.current.currentSelectedGameObject.name == "CancelIrreversibleSynthesis", "Destructive default focus");
            if (Polish) V0951PlayModeChecks.Confirmation(view);
            Capture(target, "Confirmation"); Click("CancelIrreversibleSynthesis", touch); yield return null;
            Check(save.heroes.Count == count && view.Session.DonorId == "material", "Cancel loses participant/context");
            view.Review(); yield return new WaitForSecondsRealtime(.4f); save.heroes[1].isFavorite = true;
            string protectedState = JsonUtility.ToJson(save); Click("ConfirmIrreversibleSynthesis", touch); yield return null;
            Check(protectedState == JsonUtility.ToJson(save), "Stale favorite confirmation executes"); Capture(target, "StaleBlocked"); save.heroes[1].isFavorite = false;
            view.Review(); yield return new WaitForSecondsRealtime(.4f); var button = Find("ConfirmIrreversibleSynthesis").GetComponent<Button>();
            Click("ConfirmIrreversibleSynthesis", touch); button.onClick.Invoke(); yield return null;
            Check(save.heroes.Count == count - 1 && view.Receipt != null && save.pendingSynthesisReceipt != null, "Double gesture or missing receipt");
            string committed = JsonUtility.ToJson(save); Capture(target, "Transfer"); view.Skip(); yield return null;
            Check(committed == JsonUtility.ToJson(save), "Skip changes committed result");
            if (Polish) V0951PlayModeChecks.Result(view);
            Capture(target, "Result");
            view.Hide(); view.Open(); yield return null; Check(view.Receipt != null, "Unacknowledged result lost on re-open");
            GameSaveService.Save(); GameSaveService.Reload(); Check(GameSaveService.Current.pendingSynthesisReceipt != null, "Result lost on save/restart");
            save = GameSaveService.Current; view.Open(); yield return null; view.NewSynthesis(); yield return null;
            Check(view.Session.DonorId == null && view.Session.ReceiverId == "receiver", "New operation selected another sacrifice");
            // Reset only the isolated fixture, never the owner save.
            save.heroes.Clear(); save.heroes.AddRange(V095DomainChecks.Fixture().heroes); save.pendingSynthesisReceipt = null;
            PrepareFixturePortraits(view, save.heroes);
        }
        GameInput.ForceTouchForTests = false;
        foreach (int count in new[] { 10, 50, 200, 500 })
        {
            save.heroes.Clear();
            for (int i = 0; i < count; i++) { var h = SynthesisProjection.Copy(fixture.heroes[0]); h.instanceId = "v095_sample_" + i; h.displayName = "Hero " + i; save.heroes.Add(h); }
            view.Open(); yield return null; Measure(view, "open_selector", count, () => view.Choose(false)); yield return null; yield return null;
            Check(view.ActiveCandidateCount < 60, "Unbounded pooled cards");
            var scroll = Find("SynthesisCandidates").GetComponent<ScrollRect>();
            Measure(view, "scroll_bottom", count, () => scroll.verticalNormalizedPosition = 0); yield return null;
            Measure(view, "filter", count, () => Find("SearchSynthesisHero").GetComponent<InputField>().text = "Hero 1"); yield return null;
            Check(view.Candidates.All(h => h.displayName.Contains("1")), "Large filter wrong");
            Check(view.GetComponentsInChildren<Camera>(true).Length == 0 && view.GetComponentsInChildren<PreviewRotator>(true).Length == 0, "Candidate creates model/camera");
            Check(view.GetComponentsInChildren<Graphic>(true).All(g => g.GetComponent<CanvasRenderer>() != null), "Missing CanvasRenderer during recycle");
            view.Hide(); yield return null; save.synthesisPresentation = null;
        }
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.pendingSynthesisReceipt = null; view.Open("receiver"); view.Select("material", true);
        foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
        { GameText.SetLocale(locale, false); yield return null; Capture(target, "LocalizedReview"); }
        GameText.SetLocale("pt-BR", false);
        // Deliberate search, only in fixtures, to capture all real outcome types.
        bool skill = false, noSkill = false, level = false;
        for (int seed = 1; seed < 200 && (!skill || !noSkill || !level); seed++)
        {
            var pair = V095DomainChecks.Fixture(seed); pair.heroes[0].experience = CampaignRules.ExperienceRequired(pair.heroes[0]) - 1;
            save.heroes.Clear(); save.heroes.AddRange(pair.heroes); save.pendingSynthesisReceipt = null;
            PrepareFixturePortraits(view, save.heroes);
            view.Open("receiver"); view.Select("material", true); view.Review(); view.Confirm(); view.Skip(); yield return null;
            if (!skill && view.Receipt.skills.Count > 0) { Capture(target, "SkillOutcome"); skill = true; }
            if (!noSkill && view.Receipt.skills.Count == 0) { Capture(target, "NoSkillOutcome"); noSkill = true; }
            if (!level && view.Receipt.changes.Exists(c => c.key == "level")) { Capture(target, "LevelOutcome"); level = true; }
            view.NewSynthesis();
        }
        Check(skill && noSkill && level, "Outcome fixtures do not cover skill/no skill/level"); view.Close();
        }
        finally
        {
            if (target.NavigationUI != null) target.NavigationUI.enabled = navigationEnabled;
            if (returnHub != null) returnHub.enabled = returnHubEnabled;
        }
    }
    static GameObject Find(string name) => GameObject.Find(name) ?? throw new InvalidOperationException("Missing " + name);
    static void PrepareFixturePortraits(SynthesisView view, List<HeroInstance> heroes)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        // Offline fixture setup, BEFORE opening the selector. Never a per-cell
        // capture, never the owner's campaign or portrait directory.
        var root = new GameObject("FixturePortraitTarget", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        root.transform.SetParent(view.transform, false);
        try { foreach (var hero in heroes) HeroCardPortraitService.GetOrCapture(hero, root.GetComponent<RawImage>(), 512, 1f); }
        finally { UnityEngine.Object.Destroy(root); }
    }
    static void Click(string name, bool touch)
    {
        var button = Find(name).GetComponent<Button>(); Check(button != null && button.interactable, "Disabled " + name);
        var data = new PointerEventData(EventSystem.current) { pointerId = touch ? 1 : -1, button = PointerEventData.InputButton.Left };
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Measure(SynthesisView view, string operation, int heroes, Action action)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew(); action(); timer.Stop();
        metrics.Add(operation + "," + heroes + "," + timer.Elapsed.TotalMilliseconds.ToString("F4", System.Globalization.CultureInfo.InvariantCulture) + "," + GC.GetTotalMemory(false) + "," + view.ActiveCandidateCount + "," + Resources.FindObjectsOfTypeAll<GameObject>().Length + "," + UnityEngine.Object.FindObjectsOfType<Camera>().Length + "," + Resources.FindObjectsOfTypeAll<RenderTexture>().Length + ",Editor_call_not_player_frame_GC_unavailable");
    }
    static void Finish(bool success, string message)
    {
        if (ended) return; ended = true; code = success ? 0 : 1; Directory.CreateDirectory(ReportRoot);
        File.WriteAllText(Path.Combine(ReportRoot, (SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt"), (success ? "PASS " : "FAIL ") + checks + "\n" + message + (Polish ? "\nAdditional composition assertions: V0951PlayModeChecks (not included in preceding counter)." : ""));
        File.WriteAllLines(Path.Combine(ReportRoot, "ui-metrics.csv"), metrics); GameInput.ForceTouchForTests = false;
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
