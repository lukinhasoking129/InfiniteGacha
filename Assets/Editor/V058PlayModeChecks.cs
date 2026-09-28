using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V058PlayModeChecks
{
    const string Active = "V058.Play.Active";
    static bool started, finished; static int code, checks; static double deadline; static string error, folder; static Canvas canvas;
    static V058PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch()
    {
        V058ManualScene.CreateScene(); SessionState.SetBool(Active, true); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = 0; error = null; deadline = EditorApplication.timeSinceStartup + 600;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string text, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) error = text; }
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Active); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
        if (!finished && (error != null || EditorApplication.timeSinceStartup > deadline)) { Finish(false, error ?? "timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Three squads, pointer deploy, dragged divine pattern, victory, replay and isolated review scene"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder = "Docs/0.58.0/" + (GameInput.TouchMode ? "TouchSim" : "PC"); Directory.CreateDirectory(folder);
        canvas = ui.gemsText.GetComponentInParent<Canvas>();
        var save = V058DomainChecks.Fixture(); V058ManualScene.Inject(ui, save); save.combatControlMode = CombatControlMode.Automatic;
        ui.NavigationUI.Show(NexusPage.Mission); yield return new WaitForSecondsRealtime(.6f);
        Check(UnityEngine.Object.FindObjectOfType<Button>() != null, "No UI");
        Capture("Dossie-andar20", 1920, 1080, null, false);
        ui.Expedition.StartOrResume(); var run = save.activeMission;
        Check(run != null && run.heroes.Count == 15 && !run.briefingAcknowledged, "Entry not three squads/briefing");
        yield return new WaitForSecondsRealtime(.5f);
        Capture("Entrada-andar20", 1920, 1080, null, false);
        Click("Enter"); if (!ui.Expedition.SimulationPaused) ui.Expedition.TogglePause();
        Check(run.briefingAcknowledged && ui.Expedition.SimulationPaused, "Briefing pointer blocked");
        int ticks = 0; bool capturedDeploy = false, capturedBlessing = false;
        while (run.phase == MissionPhase.Active && ticks < 6200)
        {
            for (int team = 1; team <= 2; team++)
                if (TowerChallengeRules.CanDeploy(run, team))
                {
                    yield return new WaitForSecondsRealtime(.2f); Click(team == 1 ? "DeploySecondTeam" : "DeployThirdTeam");
                    Check(run.encounter.teams[team].deployed, "Pointer deploy failed");
                }
            if (!capturedDeploy && run.elapsed >= 2)
            {
                yield return new WaitForSecondsRealtime(.2f);
                foreach (var size in Sizes()) Capture("Combate-imunidade", size.x, size.y, canvas.transform.Find("Tower20SafeArea/Tower20Commands"), true);
                Check(ui.Expedition.CaptureArenaFrame(folder + "/Mundo-andar20.png"), "Arena render blank"); capturedDeploy = true;
            }
            if (TowerChallengeRules.BlessingAvailable(run))
            {
                yield return new WaitForSecondsRealtime(.2f); Click("DivinePattern"); yield return null;
                var modal = canvas.transform.Find("Tower20SafeArea/DivinePatternModal");
                if (!capturedBlessing) foreach (var size in Sizes()) Capture("Padrao-divino", size.x, size.y, modal, true);
                int before = run.encounter.blessingsUsed; DragPattern(run);
                Check(run.encounter.blessingsUsed == before + 1 && run.encounter.blessingRemaining > 0, "Drag did not grant real timed buff");
                yield return new WaitForSecondsRealtime(.2f);
                if (!capturedBlessing) Capture("Bencao-ativa", 1920, 1080, canvas.transform.Find("Tower20SafeArea/Tower20Commands"), true);
                capturedBlessing = true;
            }
            MissionReplayRules.CaptureInput(save, run, 0, 0, false, false, true);
            MissionSimulation.Step(run, .05f, 0, 0, false, false, true); ticks++;
            if (ticks % 20 == 0) yield return null;
        }
        Check(run.phase == MissionPhase.Victory && capturedDeploy && capturedBlessing, "Real PlayMode combat failed");
        yield return new WaitForSecondsRealtime(.4f); Capture("Vitoria-andar20", 1920, 1080, null, false);
        var replay = MissionReplayRules.Complete(save, run);
        ui.Expedition.ReturnToNexus(); yield return new WaitForSecondsRealtime(.3f);
        Check(save.activeMission == null && save.highestTowerFloor == 20 && save.towerChallenges.regenerationStones == 2, "Return/reward failed");
        int rng = save.randomState, gems = save.gems, stones = save.towerChallenges.regenerationStones;
        ui.Expedition.StartReplay(replay.replayId);
        var playback = MissionReplayRules.CreatePlayback(replay, out var cursor, out _); int guard = 0;
        while (MissionReplayRules.StepPlayback(playback, cursor) && guard++ < 6500) { }
        Check(cursor.finished && cursor.checksumMatches, "Rendered combat replay mismatch");
        Check(save.randomState == rng && save.gems == gems && save.towerChallenges.regenerationStones == stones, "Observer replay mutated campaign");
        ui.Expedition.ReturnToNexus();
        File.WriteAllText(folder + "/checks.txt", "PASS " + checks + "\nTicks=" + ticks + "\nReal Unity render/pointer flow. Mobile = TouchSim only, not a device.\n");
    }
    static Vector2Int[] Sizes() => new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080), new Vector2Int(2520, 1080), new Vector2Int(2556, 1179), new Vector2Int(2360, 1640) };
    static void Click(string name)
    {
        Canvas.ForceUpdateCanvases();
        foreach (var button in UnityEngine.Object.FindObjectsOfType<Button>())
        {
            if (button.name != name || !button.interactable) continue;
            var root = button.GetComponentInParent<Canvas>().rootCanvas;
            var pos = RectTransformUtility.WorldToScreenPoint(root.worldCamera, button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var pointer = new PointerEventData(EventSystem.current) { position = pos, pointerId = GameInput.TouchMode ? 0 : -1, button = PointerEventData.InputButton.Left };
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
            Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == button.gameObject, "Pointer blocked: " + name);
            ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler); return;
        }
        throw new InvalidOperationException("Missing button " + name);
    }
    static void DragPattern(MissionRun run)
    {
        var grid = canvas.transform.Find("Tower20SafeArea/DivinePatternModal/BlessingGestureGrid").GetComponent<RectTransform>();
        int index = 0;
        foreach (int node in run.encounter.blessingPattern)
        {
            Vector3 local = new Vector3(grid.rect.xMin + grid.rect.width * ((node % 3 + .5f) / 3), grid.rect.yMin + grid.rect.height * ((2 - node / 3 + .5f) / 3));
            Vector2 pos = RectTransformUtility.WorldToScreenPoint(canvas.worldCamera, grid.TransformPoint(local));
            var pointer = new PointerEventData(EventSystem.current) { position = pos, pointerId = GameInput.TouchMode ? 0 : -1, button = PointerEventData.InputButton.Left };
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer, hits);
            Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject) == grid.gameObject, "Blessing gesture occluded");
            if (index++ == 0) ExecuteEvents.Execute(grid.gameObject, pointer, ExecuteEvents.pointerDownHandler);
            else ExecuteEvents.Execute(grid.gameObject, pointer, ExecuteEvents.dragHandler);
        }
    }
    static void Finish(bool pass, string reason)
    { if (finished) return; finished = true; code = pass ? 0 : 1; Debug.Log("V058_PLAYMODE_" + (pass ? "PASS " : "FAIL ") + reason); EditorApplication.isPlaying = false; }
}
