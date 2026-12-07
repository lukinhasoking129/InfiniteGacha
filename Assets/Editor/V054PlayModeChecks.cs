using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V054PlayModeChecks
{
    const string Active = "V054.Play.Active";
    static bool started, finished;
    static int code, checks;
    static double deadline;
    static string folder, unexpectedError;
    static bool Fresh => SessionState.GetBool("V054.Play.Fresh", false);
    static IDisposable freshStore;
    static GameObject coroutineHost;
    static bool autoEnterExisted;
    static int previousAutoEnter;
    static V054PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch()
    { SessionState.SetBool("V054.Play.Fresh", false); SessionState.SetBool("V054.Play.Touch", false); Begin(); }
    public static void RunFreshBatch()
    { SessionState.SetBool("V054.Play.Fresh", true); SessionState.SetBool("V054.Play.Touch", false); Begin(); }
    public static void RunFreshTouchBatch()
    { SessionState.SetBool("V054.Play.Fresh", true); SessionState.SetBool("V054.Play.Touch", true); Begin(); }
    static void Begin()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
        SessionState.SetBool(Active, true); started = finished = false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        if(SessionState.GetBool("V054.Play.Touch",false)) GameInput.ForceTouchForTests=true;
        deadline = EditorApplication.timeSinceStartup + 800;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= ObserveLog; Application.logMessageReceived += ObserveLog;
    }
    static void ObserveLog(string value, string trace, LogType type)
    { if (!finished && unexpectedError == null && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) unexpectedError = value; }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying) { SessionState.EraseBool(Active); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
        if (EditorApplication.timeSinceStartup > deadline) { Finish(false, "timeout"); return; }
        if (unexpectedError != null && !finished) { Finish(false, unexpectedError); return; }
        if (started || !EditorApplication.isPlaying) return;
        GachaUI ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.StartupUI == null || ui.GetComponent<FtueController>() == null) return;
        started = true;
        if (Fresh)
        {
            coroutineHost = new GameObject("FreshTutorialBot"); UnityEngine.Object.DontDestroyOnLoad(coroutineHost);
            coroutineHost.AddComponent<V067CoroutineHost>().StartCoroutine(Safe(Run(ui)));
        }
        else ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while (true)
        {
            bool more; object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception error) { Debug.LogException(error); Finish(false, error.Message); yield break; }
            if (!more) { Finish(true, "FTUE bot complete"); yield break; }
            if (next is IEnumerator nested) yield return Nested(nested); else yield return next;
        }
    }
    static IEnumerator Nested(IEnumerator work)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception error) { Debug.LogException(error); Finish(false, error.Message); yield break; }
            if (!more) yield break;
            if (next is IEnumerator nested) yield return Nested(nested); else yield return next;
        }
    }
    static void Check(bool pass, string message) { checks++; if (!pass) throw new InvalidOperationException(message); }
    static void InvokeAwake(object obj) => obj.GetType().GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obj, null);
    static IEnumerator Run(GachaUI ui)
    {
        folder = "Docs/" + (Fresh ? "0.67.0" : "0.54.0") + "/" + (GameInput.TouchMode ? "TouchSim" : "PC"); Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder,"floors.csv"),"floor,ticks,phase\n");
        GameSaveData save;
        if (Fresh)
        {
            autoEnterExisted = PlayerPrefs.HasKey("InfiniteGacha_AutoEnter"); previousAutoEnter = PlayerPrefs.GetInt("InfiniteGacha_AutoEnter",0);
            freshStore = GameSaveService.OpenFreshAccountValidationStore(810);
            Check(!GameSaveService.HasSaveOnDisk, "Fresh slot already contains a save");
            Click("NewGame", "Startup");
            yield return null; yield return null;
            for (int wait=0; wait<200; wait++)
            {
                ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
                if (ui != null && ui.StartupUI != null && ui.GetComponent<FtueController>() != null && !ui.StartupUI.Visible) break;
                yield return null;
            }
            Check(ui != null && !ui.StartupUI.Visible, "New Game did not enter the normal account flow");
            save = GameSaveService.Current;
            Check(FtueRules.Active(save) && save.ftue.step == FtueStep.Opening && save.heroes.Count==1, "Normal initialization skipped tutorial");
            Check(GameSaveService.HasSaveOnDisk && save.worldIdentity != null, "Fresh bot used legacy fixture instead of production account");
        }
        else
        {
            save = V054DomainChecks.NewFixture(810);
            typeof(GameSaveService).GetField("current", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, save);
            InvokeAwake(ui.inventory); InvokeAwake(ui.gacha); ui.Party.Initialize(ui.inventory);
            ui.currency.RefreshFromSave(); ui.StartupUI.DismissForAutomatedTest(); ui.NavigationUI.Show(NexusPage.Nexus);
        }
        GameAudioPreferences.Ensure(save);
        FtueController guide = ui.GetComponent<FtueController>(); Canvas canvas = ui.gemsText.GetComponentInParent<Canvas>();
        yield return null; yield return null;
        Check(guide.CurrentStep == FtueStep.Opening, "Automatic opening missing"); CaptureSet(canvas, "00-opening");
        if (Fresh)
        {
            Click("TutorialSkip", "FtueOpening"); yield return null;
            Check(!save.ftue.skipped && TutorialNavigationRules.Pending(save), "Skip has no confirmation"); CaptureSet(canvas,"00-skip-confirmation");
            Click("TutorialSkipCancel"); yield return null;
        }
        Click("FtueOpeningMetrics"); Check(save.ftue.metricsOptIn, "Metrics consent button failed"); yield return null;
        Click("FtueOpeningNext"); yield return null; CaptureSet(canvas, "00-master"); yield return null; Click("FtueOpeningNext");
        yield return new WaitForSecondsRealtime(.3f);
        Check(guide.CurrentStep == FtueStep.Summon, "Opening did not lead to first call"); CaptureSet(canvas, "01-call");
        if (Fresh) yield return PlayPrologue(ui, canvas);
        if (Fresh)
        {
            int guardedRng=save.randomState,guardedGold=save.gold;
            yield return NavigateGlobal(NexusPage.Mission);
            Check(ui.NavigationUI.CurrentPage==NexusPage.Nexus && save.activeMission==null,"Quick tower bypassed tutorial");
            CaptureSet(canvas,"01-soft-gate"); Click("TutorialGateBack"); yield return null;
            ui.Expedition.StartOrResume(); yield return null; Check(save.activeMission==null,"Direct expedition bypassed tutorial"); Click("TutorialGateBack"); yield return null;
            ui.OnPullPremium(); yield return null; Check(guardedRng==save.randomState && guardedGold==save.gold,"Blocked summon consumed resources/RNG"); Click("TutorialGateBack"); yield return null;
            yield return NavigateGlobal(NexusPage.Mission); Click("TutorialContinue");
        }
        else
            Click("FtueAction");
        yield return null;
        Check(ui.Ceremony.Busy && save.heroes.Count == 3, "Ceremony/free summons not real");
        int rng = save.randomState, pulls = save.totalPulls;
        Click("SkipAll", "SummonCeremony"); yield return null;
        CaptureSet(canvas, "01-cards"); Click("NextReveal", "SummonCeremony");
        Check(save.randomState == rng && save.totalPulls == pulls, "Ceremony skip rerolled result");
        Check(!FtueRules.ClaimStarter(ui), "Starter can be duplicated");
        yield return new WaitForSecondsRealtime(.3f);
        Check(guide.CurrentStep == FtueStep.Construction, "Construction guidance missing"); CaptureSet(canvas, "02-construction");
        Click("FtueAction"); yield return null;
        NexusWorldView world = UnityEngine.Object.FindObjectOfType<NexusWorldView>();
        Check(world != null, "Construction world missing");
        if (SettlementRules.CustomizerUnlocked(save))
        {
            Check(world.IsEditing, "Real edit mode not opened after customizer unlock");
            Camera worldCamera = (Camera)typeof(NexusWorldView).GetField("worldCamera", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(world);
            RawImage target = (RawImage)typeof(NexusWorldView).GetField("target", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(world);
            GameObject worldRoot = (GameObject)typeof(NexusWorldView).GetField("world", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(world);
            Vector3 point = worldCamera.WorldToViewportPoint(worldRoot.transform.TransformPoint(new Vector3(-6.15f, .1f, 6.15f))); Rect rect = target.rectTransform.rect;
            Vector3 local = new Vector3(Mathf.Lerp(rect.xMin, rect.xMax, point.x), Mathf.Lerp(rect.yMin, rect.yMax, point.y));
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, target.rectTransform.TransformPoint(local));
            world.OnPointerClick(new PointerEventData(EventSystem.current) { pointerId = GameInput.TouchMode ? 0 : -1, position = screen, button = PointerEventData.InputButton.Left });
            Check(world.PreviewPinned && world.PreviewValid, "Touch/mouse cannot pin valid construction");
            Click("Rotate", "EditControls"); Click("Confirm", "EditControls");
        }
        else Check(!world.IsEditing && NexusBaseRules.BuildingCount(save,NexusBuildingType.Temple)==1,
            "Locked customizer must use official automatic placement during first construction");
        yield return new WaitForSecondsRealtime(.3f);
        Check(guide.CurrentStep == FtueStep.Party && NexusBaseRules.BuildingCount(save, NexusBuildingType.Temple) == 1, "Construction did not persist");
        int resumeRng = save.randomState;
        Click("FtueSkip"); yield return null; Check(!save.ftue.skipped,"Skip committed before confirmation");
        if(Fresh) { Click("TutorialSkipCancel"); yield return null; }
        else
        {
            Click("TutorialSkipConfirm"); yield return null; Check(save.ftue.skipped, "Cannot skip guidance");
            yield return OpenFtueCodex(); Click("party", "FtueCodex");
            Click("FtueResume"); yield return null;
        }
        Check(FtueRules.Active(save) && guide.CurrentStep == FtueStep.Party && save.randomState == resumeRng, "Codex resume resets progress/RNG");
        Click("FtueAction"); yield return null;
        for (int candidate = 0; candidate < 2; candidate++)
        {
            Click("ChooseHeroes"); yield return null;
            GameObject.Find("SearchTeamCandidate").GetComponent<InputField>().text = save.heroes[candidate].displayName;
            yield return null; Click("AddTeamCandidate"); yield return null;
        }
        Check(ui.Party.Count == 2, "Cannot add actual second member by pointer");
        Click("FtueAction"); yield return null;
        HeroSquadDuty duty = save.heroes[1].squadDuty;
        Click("PreparationHero_" + save.heroes[1].instanceId); yield return null;
        Click("PreparationDuty"); yield return null;
        Click("TeamChoice" + (((int)duty + 1) % Enum.GetValues(typeof(HeroSquadDuty)).Length)); yield return null;
        Check(save.heroes[1].squadDuty != duty, "Duty cannot be selected by pointer");
        // Verify editing, then restore the bot's original combat strategy through real UI.
        // Keeping an arbitrary next role is not an equivalent regression fixture.
        Click("PreparationDuty"); yield return null; Click("TeamChoice" + (int)duty); yield return null;
        Check(save.heroes[1].squadDuty==duty,"Duty cannot be restored by pointer");
        CaptureSet(canvas, "03-party"); Click("FtueSecondary");
        yield return new WaitForSecondsRealtime(.3f);
        Check(guide.CurrentStep == FtueStep.FirstFloor, "Party confirmation failed");
        Check(TutorialNavigationRules.Allows(save,NexusPage.Mission),"Tower remains locked after team confirmation");
        Click("FtueAction"); yield return null; CaptureSet(canvas, "04-mission");
        yield return PlayFloor(ui, canvas, 1);
        yield return new WaitForSecondsRealtime(.3f);
        Check(guide.CurrentStep == FtueStep.Synthesis, "First real floor not completed");
        Click("FtueAction"); yield return null; CaptureSet(canvas, "05-synthesis");
        Click("Choose", "SynthesisChamber"); yield return null;
        var materialChoice = System.Array.Find(ui.NavigationUI.Synthesis.GetComponentsInChildren<Button>(false), b => b.name == "SelectSynthesisCandidate" && b.interactable);
        Check(materialChoice != null, "No eligible tutorial synthesis material"); materialChoice.onClick.Invoke(); yield return null;
        int count = save.heroes.Count; Click("Commit", "SynthesisChamber");
        Check(save.heroes.Count == count, "Synthesis destroyed hero without confirmation");
        yield return new WaitForSecondsRealtime(.4f);
        Click("ConfirmIrreversibleSynthesis", "SynthesisChamber");
        Check(save.heroes.Count == count - 1, "Confirmed real synthesis did not consume material");
        yield return new WaitForSecondsRealtime(.3f);
        Check(guide.CurrentStep == FtueStep.Skill, "Synthesis observation missing");
        ui.NavigationUI.Synthesis.Skip(); yield return null;
        CaptureSet(canvas, "06-synthesis-result");
        Click("Close", "SynthesisChamber"); yield return null;
        CaptureSet(canvas, "06-skill");
        for (int i = 0; i < 18 && guide.CurrentStep == FtueStep.Skill; i++)
        {
            Click("FtueAction"); yield return new WaitForSecondsRealtime(.27f);
            if (guide.CurrentStep == FtueStep.Skill && FtueRules.DiscoveredSkill(save, out _) != null)
                CaptureSet(canvas, "06-skill");
            if (guide.CurrentStep == FtueStep.Skill && i % 4 == 3) { Click("FtueSecondary"); yield return null; }
        }
        // A skill may be learned on the last paid attempt; still acknowledge its actual notice.
        if (guide.CurrentStep == FtueStep.Skill && FtueRules.DiscoveredSkill(save,out _)!=null)
        { Click("FtueAction"); yield return new WaitForSecondsRealtime(.3f); }
        Check(guide.CurrentStep == FtueStep.Social, "Real training/skill review could not complete within starter resources; step=" + guide.CurrentStep);
        Click("FtueAction"); yield return null; CaptureSet(canvas, "07-social"); Click("FtueSecondary");
        yield return new WaitForSecondsRealtime(.3f);
        for (int floor = 2; floor <= 4; floor++)
        {
            if(Fresh && floor==4)
            {
                yield return NavigateGlobal(NexusPage.Altar);
                for(int recruit=0;recruit<2;recruit++)
                {
                    int prior=save.heroes.Count;
                    Click(ui.SummonHub!=null ? "SummonPullOne" : "PullOnce"); yield return null; Click("SkipAll","SummonCeremony"); yield return null; Click("NextReveal","SummonCeremony"); yield return null;
                    Check(save.heroes.Count==prior+1,"Paid reinforcement unavailable");
                }
                yield return NavigateGlobal(NexusPage.Heroes);
                foreach(var hero in save.heroes)
                    if(!ui.Party.Contains(hero.instanceId)) yield return ToggleHeroMembership(hero.instanceId);
            }
            yield return NavigateGlobal(NexusPage.Preparation);
            yield return null; Click("Rest", "PreparationPanel");
            yield return null; Click("ConfirmTeamRest"); yield return null;
            Click("FtueAction"); yield return null;
            yield return PlayFloor(ui, canvas, floor);
            yield return new WaitForSecondsRealtime(.3f);
        }
        Check(guide.CurrentStep == FtueStep.Hook && save.highestTowerFloor == 4, "Floor 5 hook missing"); CaptureSet(canvas, "08-hook");
        Click("FtueAction"); Check(guide.CurrentStep == FtueStep.Complete, "Guide cannot finish");
        yield return OpenFtueCodex(); CaptureSet(canvas, "09-codex"); Click("FtueCodexClose");
        guide.ShowDemoEnd(); yield return null; CaptureSet(canvas,"10-demo-end");
        Click("DemoWishlist"); Check(save.ftue.wishlistSaved, "Local wishlist CTA failed"); Click("DemoClose");
        string json = JsonUtility.ToJson(save); Check(JsonUtility.ToJson(JsonUtility.FromJson<GameSaveData>(json)) == json, "FTUE save resume changed state");
        File.WriteAllText(Path.Combine(folder,"bot-results.json"), JsonUtility.ToJson(save.ftue,true));
        Check(save.ftue.firstSummonSeconds < 60 && save.ftue.firstCombatSeconds < 240, "Bot exceeded first-use targets");
        if(Fresh)
        {
            // A separate second account proves an explicit skip without shortening the natural bot above.
            ui.GetComponent<WorldDialogueController>()?.Close();
            ui.StartupUI.ShowForAutomatedTest(false); yield return null;
            Click("NewGame","Startup"); Click("NewGame","Startup"); yield return null; yield return null;
            for(int wait=0; wait<200; wait++)
            {
                ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
                if(ui!=null && ui.StartupUI!=null && !ui.StartupUI.Visible && ui.GetComponent<FtueController>()!=null) break;
                yield return null;
            }
            yield return null; yield return null;
            var second=GameSaveService.Current; int secondRng=second.randomState,secondGold=second.gold;
            Click("TutorialSkip","FtueOpening"); yield return null; Click("TutorialSkipConfirm"); yield return null;
            Check(!TutorialNavigationRules.Pending(second) && second.ftue.skipped,"Confirmed skip did not unlock navigation");
            Check(second.randomState==secondRng && second.gold==secondGold,"Skip consumed RNG/currency");
            Check(TutorialNavigationRules.Allows(second,NexusPage.Mission),"Explicit skip still locks Tower");
        }
        File.WriteAllText(Path.Combine(folder,"checks.txt"), "PASS " + checks + "\nVirtual bot; real human pacing is not certified. Mobile aspect tests are not devices.\n");
    }
    static IEnumerator PlayFloor(GachaUI ui, Canvas canvas, int floor)
    {
        Click("EnterMission"); yield return null;
        if (ui.NavigationUI.TowerView?.Popup.Visible == true) { Click("Confirm", "TowerChoicePopup"); yield return null; }
        MissionRun run = ui.Expedition.Run;
        Check(run != null && run.floor == floor, "Mission refused/incorrect floor " + floor + ": " + ui.Expedition.LastMessage);
        if (GameInput.TouchMode) Check(GameSaveService.Current.combatControlMode == CombatControlMode.Automatic, "Mobile FTUE not automatic");
        Click("Enter", "MissionBriefingPopup"); ui.Expedition.enabled = false; yield return null;
        if (floor == 1)
        {
            bool quickFormation=ui.GetComponent<ExpeditionArenaView>().CombatHud!=null;
            Click(quickFormation?"Formations":"Formation");yield return null;
            Click("Formation0",quickFormation?"FormationPalette":"TowerChoicePopup");yield return null;
            Check(run.masterFormationLockUntil > run.elapsed, "Formation not accessible by pointer");
        }
        GameSaveService.Current.combatControlMode = CombatControlMode.Automatic;
        int ticks = 0;
        while (run.phase == MissionPhase.Active && ticks++ < 10000)
        {
            MissionReplayRules.CaptureInput(GameSaveService.Current, run, 0, 0, false, false, true);
            MissionSimulation.Step(run, MissionReplayRules.FixedDelta, 0, 0, false, false, true);
            if (floor == 1 && ticks == 100) { yield return null; ui.GetComponent<ExpeditionArenaView>().RenderState(run,false); CaptureSet(canvas,"04-combat"); }
            if (ticks % 400 == 0) yield return null;
        }
        File.AppendAllText(Path.Combine(folder,"floors.csv"), floor + "," + ticks + "," + run.phase + "\n");
        Check(run.phase == MissionPhase.Victory, "Real starter team failed floor " + floor + ": " + run.phase + "/" + run.lastEvent);
        ui.GetComponent<ExpeditionArenaView>().RenderState(run,false); yield return null;
        Click("Return"); ui.Expedition.enabled = true; yield return null;
        Check(GameSaveService.Current.activeMission == null && !ui.Expedition.ArenaOpen, "Return button did not settle the floor: " + ui.Expedition.LastMessage);
        Check(ui.Expedition.ReturnSummaryView.Visible, "Mission return summary missing before tutorial resumes");
        Click("ContinueMissionReturn"); yield return null;
        // A successful mission can still lose a hero permanently. Acknowledge
        // the existing memorial notice; never restore the hero to pass FTUE.
        if(GameObject.Find("IselDeathNotice")!=null)
        {Click("Close","IselDeathNotice");yield return null;}
    }
    static IEnumerator NavigateGlobal(NexusPage page)
    {
        var navigation=UnityEngine.Object.FindObjectOfType<GachaUI>().NavigationUI.SharedNavigation;
        if(!navigation.Destination(page).gameObject.activeInHierarchy)
        { Click("GlobalMore");yield return null; }
        Click(navigation.Destination(page).name);yield return null;
    }
    static void Click(string id, string parent = null)
    {
        if(id=="ToggleParty" && parent!=null && parent.StartsWith("Hero_"))
        {HeroRosterTestAccess.Action(parent.Substring(5),id);parent=null;}
        foreach (Button button in UnityEngine.Object.FindObjectsOfType<Button>())
        {
            if (button.name != id || !button.interactable || parent != null && !HasParent(button.transform, parent)) continue;
            Canvas.ForceUpdateCanvases();
            var scroll=button.GetComponentInParent<ScrollRect>();
            if(scroll!=null && button.transform.IsChildOf(scroll.content))
            {
                float delta=scroll.viewport.rect.center.y-scroll.viewport.InverseTransformPoint(button.transform.TransformPoint(((RectTransform)button.transform).rect.center)).y;
                scroll.content.anchoredPosition=new Vector2(0,Mathf.Clamp(scroll.content.anchoredPosition.y+delta,0,Mathf.Max(0,scroll.content.rect.height-scroll.viewport.rect.height)));
                Canvas.ForceUpdateCanvases();
            }
            Canvas root = button.GetComponentInParent<Canvas>().rootCanvas;
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(root.worldCamera, button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var pointer = new PointerEventData(EventSystem.current) { pointerId = GameInput.TouchMode ? 0 : -1, position = screen, button = PointerEventData.InputButton.Left };
            var hits = new System.Collections.Generic.List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
            Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject,
                "Button blocked by overlay: " + id + " / " + (hits.Count == 0 ? "no hit" : hits[0].gameObject.name)+
                " position="+screen+" screen="+Screen.width+"x"+Screen.height+" culled="+button.targetGraphic.canvasRenderer.cull+
                (scroll==null ? "" : " scroll="+scroll.content.anchoredPosition+" content="+scroll.content.rect.size+" viewport="+scroll.viewport.rect.size));
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler); checks++; return;
        }
        throw new InvalidOperationException("Missing usable button " + id + " / " + parent);
    }
    static IEnumerator ToggleHeroMembership(string heroId)
    {
        HeroRosterTestAccess.Action(heroId,"ToggleParty");
        // Selection rebuilds the drawer and scrolls its management action. Let
        // layout/clipping settle before raycasting, instead of selecting again
        // in the same click that should activate the already visible action.
        yield return null;
        Click("ToggleParty");
        yield return null;
        if(GameObject.Find("CloseHeroSummary")!=null)
        {Click("CloseHeroSummary");yield return null;}
    }
    static IEnumerator OpenFtueCodex()
    {
        if(GameObject.Find("FtueHelp")!=null)Click("FtueHelp");
        else
        {
            Click("PersistentGuide");yield return null;
            Click("GuideCodex","PersistentGuideHelp");
        }
        yield return null;
    }
    static bool HasParent(Transform value, string name) { for (; value != null; value = value.parent) if (value.name.Contains(name)) return true; return false; }
    static void Finish(bool success, string message)
    {
        if (finished) return;
        finished = true; code = success ? 0 : 1; Debug.Log("V054_PLAYMODE_" + (success ? "PASS " : "FAIL ") + message);
        if (freshStore != null)
        {
            freshStore.Dispose(); freshStore=null;
            if(autoEnterExisted) PlayerPrefs.SetInt("InfiniteGacha_AutoEnter",previousAutoEnter); else PlayerPrefs.DeleteKey("InfiniteGacha_AutoEnter");
            PlayerPrefs.Save();
        }
        EditorApplication.isPlaying = false;
    }
}
