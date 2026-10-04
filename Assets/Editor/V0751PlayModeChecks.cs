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

/// Runs the actual research buttons, save service and navigation, in an isolated save.
[InitializeOnLoad]
public static class V0751PlayModeChecks
{
    const string Flag = "V0751.Play.Active", Graphics = "V0751.Play.Graphics";
    static bool started, finished;
    static int checks, code;
    static double deadline;
    static string failure;
    static readonly List<string> allocations = new List<string>();
    static V0751PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
        started = finished = false; checks = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 200;
        allocations.Clear(); allocations.Add("facility,track,click,gems,level,points,bonusFraction,panelOpen,selectionEvents");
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
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "Five consecutive allocations per facility/track, rollover, failures and explicit navigation"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save = GameSaveService.Current; var fixture = V059DomainChecks.Fixture(1);
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.partyHeroIds = save.partyPresets[0].heroIds; save.activePartyIndex = 0;
        save.nexusBuildings = fixture.nexusBuildings; save.settlement = fixture.settlement;
        save.nexusLayoutVersion = NexusBaseRules.CurrentLayoutVersion; save.tutorialCompleted = true;
        if (save.ftue != null) save.ftue.skipped = true;
        save.story = null; save.activeMission = null; save.testMode = false;
        save.lastHousingEvaluationDay = save.campaignDay;
        var researcher = save.heroes[0]; researcher.role = HeroRole.Arcanist; researcher.intelligence = 18;
        researcher.profession = "Estudioso"; researcher.aptitudes.Clear();
        var building = NexusBaseRules.FindFirst(save, NexusBuildingType.MagicResearchLaboratory);
        building.level = 3; building.chiefWorkerId = researcher.instanceId;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest();
        ui.NavigationUI.Show(NexusPage.Nexus); yield return null; yield return null;
        var world = ui.NavigationUI.AudioWorldView; Check(world != null, "No world view"); world.enabled = false;
        var panel = Resources.FindObjectsOfTypeAll<Transform>().First(t => t.name == "NexusResearch" && t.gameObject.scene.IsValid()).gameObject;
        var probe = panel.AddComponent<V0751PanelLifetimeProbe>();
        int panelId = panel.GetInstanceID(), selectionEvents = 0;
        world.SelectionChanged += _ => selectionEvents++;
        int rng = save.randomState;
        foreach (var facility in new[] { NexusBuildingType.MagicResearchLaboratory, NexusBuildingType.Library, NexusBuildingType.MagicHall })
        {
            building.type = facility;
            world.FocusResourceBuilding(building.instanceId); yield return null;
            if (facility == NexusBuildingType.MagicResearchLaboratory) Capture(ui, "Opening");
            Click(GameObject.Find("OpenFunction").GetComponent<Button>());
            yield return null;
            Check(panel.activeInHierarchy, "Research did not open via building function");
            for (int track = 0; track < 3; track++)
            {
                save.gems = 300; save.researchEfficiencyProgress = 0;
                save.heroReactionResearchLevel = save.facilityPerformanceResearchLevel = save.dungeonDepthResearchLevel = 0;
                save.heroReactionResearchPoints = save.facilityPerformanceResearchPoints = save.dungeonDepthResearchPoints = 0;
                researcher.researchSessionsToday = 0; researcher.researchSessionDay = save.campaignDay;
                Click(panel.transform.Find("Track" + track).GetComponent<Button>());
                int disabled = probe.Disabled, selectedEvents = selectionEvents, points = 0, fraction = 0;
                int efficiency = NexusResearchRules.EfficiencyPercent(save, building);
                var buy = panel.transform.Find("BuyPoint").GetComponent<Button>(); int buyId = buy.GetInstanceID();
                for (int n = 1; n <= 5; n++)
                {
                    fraction += efficiency - 100; points += 1 + fraction / 100; fraction %= 100;
                    Click(buy, n % 2 == 0 ? 0 : -1); yield return null;
                    allocations.Add(facility + "," + track + "," + n + "," + save.gems + "," + NexusResearchRules.Level(save, (NexusResearchTrack)track) +
                        "," + NexusResearchRules.Points(save, (NexusResearchTrack)track) + "," + save.researchEfficiencyProgress + "," + panel.activeInHierarchy + "," + (selectionEvents - selectedEvents));
                    Check(panel.activeInHierarchy && probe.Disabled == disabled, "Research closed/reopened after allocation " + n);
                    Check(panel.GetInstanceID() == panelId && buy.GetInstanceID() == buyId, "Panel/button rebuilt");
                    Check(selectionEvents == selectedEvents, "Allocation rebuilt/reselected the world");
                    Check(save.gems == 300 - n * 10 && ui.currency.gems == save.gems, "Currency display stale/wrong cost");
                    Check(NexusResearchRules.Points(save, (NexusResearchTrack)track) == points && save.researchEfficiencyProgress == fraction, "Wrong point/fraction count");
                    Check(panel.transform.Find("Summary").GetComponent<Text>().text.Contains(points + "/30"), "Progress display stale");
                    Check(save.selectedResearchTrack == track && save.randomState == rng, "Selection/RNG changed");
                    if (facility == NexusBuildingType.MagicResearchLaboratory && track == 0 && n <= 3) Capture(ui, "Allocation-" + n);
                }
                int beforePoints = points; save.gems = 0; Click(buy); yield return null;
                Check(panel.activeInHierarchy && NexusResearchRules.Points(save, (NexusResearchTrack)track) == beforePoints && save.gems == 0, "Failed allocation changed/closed panel");
                Check(panel.transform.Find("Message").GetComponent<Text>().text.Contains("Faltam"), "Missing failure feedback");
            }
            // Crossing a research level must refresh both header and track without rebuilding.
            save.gems = 30; save.heroReactionResearchPoints = 29; save.researchEfficiencyProgress = 0;
            Click(panel.transform.Find("Track0").GetComponent<Button>());
            int closedBefore = probe.Disabled; Click(panel.transform.Find("BuyPoint").GetComponent<Button>()); yield return null;
            Check(panel.activeInHierarchy && probe.Disabled == closedBefore && save.heroReactionResearchLevel == 1 && save.heroReactionResearchPoints == 0, "Level rollover closed panel/wrong values");
            Check(panel.transform.Find("Track0").GetComponentInChildren<Text>().text.Contains("NÍVEL 1") &&
                panel.transform.Find("Summary").GetComponent<Text>().text.Contains("0/60"), "Level rollover UI stale");
            if (facility != NexusBuildingType.MagicResearchLaboratory)
            {
                researcher.abilities.Clear();
                researcher.abilities.Add(new HeroSkillInstance { skillId = "research-panel-test", displayName = "Estudo de controle",
                    level = 1, category = "Domínio mágico", activeCombat = true,
                    resourceType = SkillResourceType.Mana, manaCost = 12, cooldownSeconds = 8 });
                save.nexusMaterials = 10; save.trainingSupplies = 10;
                int material = save.nexusMaterials, supplies = save.trainingSupplies;
                Click(panel.transform.Find("StudyMagic").GetComponent<Button>()); yield return null;
                Check(panel.activeInHierarchy && probe.Disabled == closedBefore && researcher.abilities[0].level == 2,
                    "Successful individual study closed panel or failed to refine");
                Check(save.nexusMaterials == material - 2 && save.trainingSupplies == supplies - 1, "Study costs changed");
            }
            Click(panel.transform.Find("Close").GetComponent<Button>()); yield return null;
            Check(!panel.activeSelf, "Explicit close no longer works");
        }
        world.FocusResourceBuilding(building.instanceId); yield return null;
        Click(GameObject.Find("OpenFunction").GetComponent<Button>());
        ui.NavigationUI.Show(NexusPage.Heroes); yield return null;
        Check(!panel.activeSelf, "Leaving page no longer closes research");
    }
    static void Click(Button button, int pointer = -1)
    {
        Check(button != null && button.interactable && button.gameObject.activeInHierarchy, "Button unavailable");
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left };
        // Actual shared mouse/touch UI callback. Headless does not certify GPU raycasts/layout.
        if (SessionState.GetBool(Graphics, false))
        {
            Canvas.ForceUpdateCanvases(); var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
            data.position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
            Check(hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(button.transform), "Button occluded: " + button.name +
                " at " + data.position + "; hit " + (hits.Count == 0 ? "none" : hits[0].gameObject.name + "/" + hits[0].gameObject.transform.parent.name));
        }
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Capture(GachaUI ui, string name)
    {
        if (!SessionState.GetBool(Graphics, false)) return;
        Directory.CreateDirectory("Docs/0.75.1/Captures");
        Check(GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(), Path.GetFullPath("Docs/0.75.1/Captures/" + name + ".png")), "Blank capture");
    }
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1; Directory.CreateDirectory("Docs/0.75.1");
        File.WriteAllLines("Docs/0.75.1/allocations.csv", allocations);
        File.WriteAllText("Docs/0.75.1/" + (SessionState.GetBool(Graphics, false) ? "ui-result.txt" : "playmode-result.txt"), (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V0751_PLAY_" + (success ? "PASS " : "FAIL ") + checks + " " + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}

public sealed class V0751PanelLifetimeProbe : MonoBehaviour
{
    public int Disabled { get; private set; }
    void OnDisable() { Disabled++; }
}
