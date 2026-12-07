using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static class V101PlayModeChecks
{
    const string Flag = "V101.CharacterSheet";
    static bool started, done; static int checks; static double deadline;
    static IDisposable validationClock;
    static string Root => SessionState.GetBool("V101.Polish", false) ? "Docs/0.101.1" : "Docs/0.101.0";
    static V101PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBatch() => Begin(true);
    public static void RunHeadlessBatch() => Begin(false);
    static void Begin(bool graphics)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Flag, true); SessionState.SetBool(Flag + ".Done", false); SessionState.SetBool(Flag + ".Graphics", graphics);
        SessionState.SetString(Flag + ".Stamp", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = false; done = SessionState.GetBool(Flag + ".Done", false); deadline = EditorApplication.timeSinceStartup + 480;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string text, string trace, LogType type) { if (!done && (type == LogType.Error || type == LogType.Exception)) Finish(false, text + "\n" + trace); }
    static void Tick()
    {
        if (done && !EditorApplication.isPlaying) { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(SessionState.GetInt(Flag + ".Exit", 0)); return; }
        if (done) return; if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui?.NavigationUI == null || ui.StartupUI == null || HeroPreviewPanel.Instance == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!done)
        {
            bool more; object next = null; try { more = run.MoveNext(); if (more) next = run.Current; } catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "Shared sheet: sections, read-only, query purity, search, return, portrait, 3D lifetime, components and captures."); yield break; } yield return next;
        }
    }
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    static void Click(Button button, int pointer = -1)
    {
        Check(button != null && button.gameObject.activeInHierarchy && button.interactable, "Missing/disabled control");
        ExecuteEvents.Execute(button.gameObject, new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left }, ExecuteEvents.pointerClickHandler);
    }
    static Button Named(HeroDetailsView view, string name) => view.GetComponentsInChildren<Button>().FirstOrDefault(b => b.name == name);
    static IEnumerator Run(GachaUI owner)
    {
        validationClock = DungeonActivityRules.UseValidationClock(new V061DomainChecks.Clock());
        HeroDetailsPreferences.Restore(); var s = V101DomainChecks.Fixture();
        if (SessionState.GetBool("V101.Polish", false)) V1011PlayModeChecks.EquipFixture(s);
        V058ManualScene.Inject(owner, s); owner.StartupUI.DismissForAutomatedTest();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.gameObject.SetActive(false);
        owner.NavigationUI.Show(NexusPage.Heroes); yield return null; yield return null;
        var sheet = HeroPreviewPanel.Instance; var h = s.heroes[0];
        bool graphics = SessionState.GetBool(Flag + ".Graphics", false);
        if (graphics)
        {
            var target = new GameObject("FixturePortraitTarget", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            foreach (var participant in s.heroes) { HeroCardPortraitService.GetOrCapture(participant, target, 256, 1); yield return null; }
            UnityEngine.Object.Destroy(target.gameObject); yield return null; yield return null;
        }
        // The underlying collection can persist its own preferences/capture
        // missing portraits on LateUpdate. Flush its OnDisable before taking
        // the baseline; the fixture measures sheet queries, not background work.
        foreach (var roster in UnityEngine.Object.FindObjectsOfType<HeroRosterView>()) roster.enabled = false;
        yield return null;
        // Accrue/focus can initialize this marker even with no active jobs.
        // Prime the official fixed clock before comparing the full campaign.
        DungeonActivityRules.Now(s, DungeonActivityRules.Clock);
        V1002Capture.Folder = Root + "/Captures/" + SessionState.GetString(Flag + ".Stamp", "");
        string before = JsonUtility.ToJson(s); string portraitFile = h.cardPortraitFileName; int cameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        long bytes = GC.GetTotalMemory(false); var timer = System.Diagnostics.Stopwatch.StartNew(); sheet.Show(h); timer.Stop(); yield return null; yield return null;
        var view = sheet.DetailsView; Check(view != null && sheet.Visible, "Shared sheet absent");
        Check(!view.ModelVisible && UnityEngine.Object.FindObjectsOfType<Camera>().Length == cameras, "Preview automatically allocated");
        foreach (HeroDetailsSection section in Enum.GetValues(typeof(HeroDetailsSection)))
        {
            Click(Named(view, "Section" + section), 0); yield return null; yield return null;
            Check(view.Section == section && sheet.Visible, "Touch section failed");
            Check(before == JsonUtility.ToJson(s), "Section changed campaign: " + section);
            if (graphics) Capture(owner, view, section.ToString(), 1366, 768);
        }
        Check(!view.GetComponentsInChildren<Text>(true).Any(t => t.text.Contains("SECRET_")), "Hidden trait/aptitude exposed");
        if (before != JsonUtility.ToJson(s))
        { File.WriteAllText(Root + "/purity-before.json", before); File.WriteAllText(Root + "/purity-after.json", JsonUtility.ToJson(s)); }
        Check(before == JsonUtility.ToJson(s) && h.cardPortraitFileName == portraitFile, "Opening/sections mutated save or portrait");
        view.SelectSection(HeroDetailsSection.Skills); yield return null;
        var search = view.GetComponentInChildren<InputField>(); search.text = "NATACAO"; yield return null;
        Check(view.GetComponentsInChildren<Button>().Count(b => b.name.StartsWith("InspectSkill")) == 1, "Search not accent insensitive");
        view.CurrentScroll.content.anchoredPosition = new Vector2(0, 30); float scroll = view.CurrentScroll.content.anchoredPosition.y;
        Click(Named(view, "InspectSkill0")); yield return null; Check(sheet.Visible, "Skill left sheet");
        if (graphics) Capture(owner, view, "Skill-detail", 1920, 1080);
        Check(view.Back() && sheet.Visible && view.Section == HeroDetailsSection.Skills, "Skill back loses sheet context");
        Check(Mathf.Abs(view.CurrentScroll.content.anchoredPosition.y - scroll) < 35, "Skill back resets scroll");
        sheet.ShowReadOnly(h); view.SelectSection(HeroDetailsSection.Equipment);
        Check(before == JsonUtility.ToJson(s), "Read-only open changed campaign synchronously");
        yield return null;
        Check(!Named(view, "SheetWeapon").interactable && !Named(view, "SheetArmor").interactable, "Read-only equipment actions enabled");
        if (SessionState.GetBool("V101.Polish", false)) Check(!Named(view, "IdentityFavorite").interactable, "Read-only identity favorite enabled");
        if (graphics) Capture(owner, view, "Read-only", 1920, 1080);
        if (before != JsonUtility.ToJson(s))
        { File.WriteAllText(Root + "/read-only-before.json", before); File.WriteAllText(Root + "/read-only-after.json", JsonUtility.ToJson(s)); }
        Check(before == JsonUtility.ToJson(s), "Read-only query mutated save");
        sheet.Hide(); sheet.ShowFromSummon(h); yield return null; Check(!sheet.DetailsNavigationAllowed, "Summon details can abandon result");
        sheet.HideSummonDetails(); Check(!sheet.Visible, "Summon details leak");
        sheet.Show(h); view.SelectSection(HeroDetailsSection.Equipment); yield return null;
        Check(Named(view, "SheetWeapon").interactable, "Official team equipment permission lost");
        view.CurrentScroll.content.anchoredPosition = new Vector2(0, 60); sheet.RefreshEquipmentDetails(h.instanceId); yield return null;
        Check(view.Section == HeroDetailsSection.Equipment, "Equipment update resets section");
        Click(Named(view, "DetailsEquipmentMainHand")); yield return null;
        var itemRecord = view.GetComponent<EquipmentDetailsUI>();
        Check(itemRecord != null && itemRecord.Visible && !sheet.HandleDetailsBack(), "Background sheet received top popup back");
        itemRecord.Hide();
        Check(!sheet.HandleDetailsBack() && sheet.Visible, "Same Escape closed popup and origin");
        yield return null;
        Check(sheet.Visible && view.Section == HeroDetailsSection.Equipment, "Equipment popup lost sheet context");
        if (graphics)
        {
            view.SelectSection(HeroDetailsSection.Overview); view.ToggleModel(); yield return null; yield return null;
            Check(view.ModelVisible && UnityEngine.Object.FindObjectsOfType<Camera>().Length == cameras + 1, "Explicit 3D lifetime");
            Capture(owner, view, "Current-model", 1920, 1080); view.RotateModel(45); view.ResetModel(); view.ToggleModel(); yield return null; yield return null;
            Check(!view.ModelVisible && UnityEngine.Object.FindObjectsOfType<Camera>().Length == cameras && before == JsonUtility.ToJson(s), "Preview leaks/mutates campaign");
            if (SessionState.GetBool("V101.Polish", false))
            {
                // A second isolated fixture state, not a change to the personal hero.
                bool demand = h.deploymentRefusalActive; h.deploymentRefusalActive = false; view.RefreshData();
                Capture(owner, view, "Overview-clean", 1366, 768);
                Capture(owner, view, "Overview-clean", 1920, 1080);
                h.deploymentRefusalActive = demand; view.RefreshData();
                Check(before == JsonUtility.ToJson(s), "Clean capture fixture was not restored");
            }
            foreach (var size in new[] { new Vector2Int(1280,720), new Vector2Int(1920,1080), new Vector2Int(2560,1440), new Vector2Int(3840,2160), new Vector2Int(2560,1080), new Vector2Int(2340,1080), new Vector2Int(2360,1640) })
            {
                GameInput.ForceTouchForTests = size.x == 2340 || size.x == 2360; Capture(owner, view, "Overview", size.x, size.y);
                if (GameInput.ForceTouchForTests)
                {
                    Click(Named(view, "DetailsTouchSections"), 0); yield return null;
                    Click(Named(view, "TouchSectionSkills"), 0); yield return null;
                    Check(view.Section == HeroDetailsSection.Skills, "Touch selector failed");
                    Capture(owner, view, "Touch-skills", size.x, size.y); view.SelectSection(HeroDetailsSection.Overview);
                }
            }
            foreach (string locale in new[] { "en", GameText.PseudoLocale })
            { GameInput.ForceTouchForTests = false; GameText.SetLocale(locale, false); PlayerAccessibility.SetFontPercent(150); yield return null; Capture(owner, view, "Overview-" + locale + "-150", 1366,768); }
            if (SessionState.GetBool("V101.Polish", false))
            {
                GameText.SetLocale("pt-BR", false); PlayerAccessibility.SetFontPercent(80); yield return null;
                Capture(owner, view, "Overview-pt-BR-80", 1280,720);
            }
            GameText.SetLocale("pt-BR", false); PlayerAccessibility.SetFontPercent(100); GameInput.ForceTouchForTests = false;
            Click(Named(view, "DetailsPresentation")); yield return null; Capture(owner, view, "Presentation",1920,1080); view.Back();
        }
        foreach (var graphic in view.GetComponentsInChildren<Graphic>(true)) Check(graphic.GetComponent<CanvasRenderer>() != null, "Missing CanvasRenderer");
        if (SessionState.GetBool("V101.Polish", false)) { view.SelectSection(HeroDetailsSection.Overview); view.Layout(); Canvas.ForceUpdateCanvases(); V1011PlayModeChecks.Verify(view, Check); }
        sheet.Hide(); yield return null;
        foreach (var page in new[] { NexusPage.Party, NexusPage.Preparation, NexusPage.Equipment, NexusPage.Mission, NexusPage.Nexus })
        {
            owner.NavigationUI.Show(page); yield return null; sheet.ShowReadOnly(h); yield return null; sheet.Hide();
            Check(owner.NavigationUI.CurrentPage == page, "Closing sheet navigates away from origin");
        }
        owner.NavigationUI.Show(NexusPage.Heroes); yield return null;
        sheet.Show(h); yield return null; int objects = view.GetComponentsInChildren<Transform>(true).Length;
        for (int i = 0; i < 10; i++) { sheet.Hide(); sheet.Show(h); yield return null; }
        Check(view.GetComponentsInChildren<Transform>(true).Length == objects && !view.ModelVisible, "Repeated openings leak hierarchy"); sheet.Hide();
        if (SessionState.GetBool("V101.Polish", false))
        {
            sheet.Show(h); view.SelectSection(HeroDetailsSection.Overview); yield return null;
            bool favorite = h.isFavorite; int rng = s.randomState;
            Click(Named(view, "IdentityFavorite"), 0); yield return null;
            Check(h.isFavorite != favorite && s.randomState == rng, "Explicit favorite does not use official command/RNG changed");
            if (graphics) Capture(owner, view, "Favorite-state", 1920, 1080);
            Click(Named(view, "IdentityFavorite"), -1); yield return null;
            Check(h.isFavorite == favorite && s.randomState == rng, "Favorite mouse/touch state not restored");
            sheet.Hide();
        }
        int beforeDestroyCameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        sheet.Show(h); if (graphics) view.ToggleModel(); yield return null; yield return null;
        var modal = sheet.panelRoot; UnityEngine.Object.Destroy(sheet); yield return null; yield return null;
        Check(modal == null && HeroPreviewPanel.Instance == null, "Controller destruction leaves sibling modal/listeners");
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length == beforeDestroyCameras, "Controller destruction leaks preview camera");
        Directory.CreateDirectory(Root); File.WriteAllText(Root + "/metrics-" + (graphics ? "graphic" : "headless") + ".txt", "Scope: fixture sheet open, not whole-game performance.\nOpen ms=" + timer.Elapsed.TotalMilliseconds + "\nManaged memory delta bytes (no forced GC; not retained allocation)=" + (GC.GetTotalMemory(false)-bytes) + "\nRetained sheet transforms=" + objects + "\nGraphic capture/model scope=" + graphics);
    }
    static void Capture(GachaUI owner, HeroDetailsView view, string label, int width, int height)
    {
        V1002Capture.Save(owner, label, width, height, () =>
        {
            view.Layout(); Canvas.ForceUpdateCanvases(); view.Layout(); Canvas.ForceUpdateCanvases();
            if (label == "Overview")
                foreach (var b in view.GetComponentsInChildren<Button>())
                    File.AppendAllText(Root + "/layout-diagnostic.txt", width + " " + b.name + " rect=" + ((RectTransform)b.transform).rect + " min=" + LayoutUtility.GetMinHeight((RectTransform)b.transform) + " pref=" + LayoutUtility.GetPreferredHeight((RectTransform)b.transform) + " scale=" + b.transform.lossyScale + "\n");
            foreach (var text in view.GetComponentsInChildren<Text>())
            {
                float needed = text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text, text.GetGenerationSettings(new Vector2(Mathf.Max(1,text.rectTransform.rect.width),10000))) / text.pixelsPerUnit;
                Check(needed <= text.rectTransform.rect.height + 3, "Text clipped: " + text.name + " [" + text.text + "] needs=" + needed + " actual=" + text.rectTransform.rect.height);
            }
            if (SessionState.GetBool("V101.Polish", false) && view.Section == HeroDetailsSection.Overview) V1011PlayModeChecks.Verify(view, Check);
        });
    }
    static void Finish(bool pass, string detail)
    {
        if (done) return; done = true; SessionState.SetBool(Flag + ".Done", true); SessionState.SetInt(Flag + ".Exit", pass ? 0 : 1);
        validationClock?.Dispose(); validationClock = null;
        Directory.CreateDirectory(Root); File.WriteAllText(Root + "/playmode-" + (SessionState.GetBool(Flag+".Graphics",false)?"graphic":"headless") + "-result.txt", (pass?"PASS ":"FAIL ") + checks + "\n" + detail);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
