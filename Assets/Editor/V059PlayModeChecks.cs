using System;
using System.IO;
using System.Collections;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V059PlayModeChecks
{
    const string Flag = "V059.Play.Active";
    static bool started, finished; static int checks, code; static double deadline; static string error, folder; static Canvas canvas;
    static V059PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunBatch()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/BaseSettlementReview.unity");
        SessionState.SetBool(Flag, true); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = 0; error = null; deadline = EditorApplication.timeSinceStartup + 500;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string text, string trace, LogType type) { if (!finished && (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)) error = text; }
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying) { SessionState.EraseBool(Flag); EditorApplication.update -= Tick; EditorApplication.Exit(code); return; }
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
            if (!more) { Finish(true, "Base levels, pointer-only dormitory tabs and annex preview"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder = "Docs/0.59.0/" + (GameInput.TouchMode ? "TouchSim" : "PC"); Directory.CreateDirectory(folder);
        var save = V059DomainChecks.Fixture(12); V058ManualScene.Inject(ui, save);
        canvas = ui.gemsText.GetComponentInParent<Canvas>(); ui.NavigationUI.Show(NexusPage.Nexus); yield return new WaitForSecondsRealtime(.5f);
        var world = ui.NavigationUI.AudioWorldView; var core = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        for (int level = 1; level <= 10; level++)
        {
            foreach (var building in save.nexusBuildings) if (SettlementRules.CountsForPlaza(building)) building.level = level;
            core.level = level; save.settlement.accountExperience = SettlementContent.Data.accountXpThresholds[level - 1];
            SettlementRules.Normalize(save); world.RefreshBase(save, ui.inventory.GetLivingHeroes()); yield return new WaitForSecondsRealtime(.1f);
            Check(world.CaptureFrame(folder + "/Nexus-nv" + level + ".png"), "Blank Nexus level " + level);
        }
        var dorm = NexusBaseRules.FindFirst(save, NexusBuildingType.Inn); dorm.level = 3;
        V059DomainChecks.Add(save, NexusBuildingType.Refectory, -2, 0, 2);
        V059DomainChecks.Add(save, NexusBuildingType.BathHouse, -2, -1, 2);
        V059DomainChecks.Add(save, NexusBuildingType.Lounge, -2, -2, 2);
        world.RefreshBase(save, ui.inventory.GetLivingHeroes());
        typeof(NexusWorldView).GetField("selectedBuildingId", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(world, dorm.instanceId);
        ui.NavigationUI.OpenSettlementManagement(); yield return null;
        var view = ui.NavigationUI.SettlementView; Check(view != null && view.gameObject.activeInHierarchy, "Management not open from real base");
        Click("NextFloor"); yield return null; Click("Assign-" + save.heroes[0].instanceId); yield return null;
        Check(DormitoryRules.Resident(save, save.heroes[0].instanceId).floor == 1, "Pointer room assignment failed");
        foreach (string locale in new[] { "pt-BR", "en", "qps-ploc" })
        {
            GameText.SetLocale(locale, false);
            for (int tab = 0; tab < 6; tab++)
            {
                Click("SettlementTab-" + tab); yield return null;
                foreach (var size in Sizes()) Capture(locale + "-aba" + tab, size.x, size.y, view.transform);
            }
        }
        GameText.SetLocale("pt-BR", false); Click("SettlementTab-2"); yield return null;
        int before = DormitoryRules.Floor(save, dorm.instanceId, 1).sofaQuality;
        Click("ImproveSofas"); yield return null;
        Check(DormitoryRules.Floor(save, dorm.instanceId, 1).sofaQuality == before + 1, "Furniture button inert");
        Click("SettlementTab-3"); yield return null; bool allowed = (DormitoryRules.Floor(save, dorm.instanceId, 1).food & SettlementFood.Meat) != 0;
        Click("ToggleMeat"); yield return null; Check(((DormitoryRules.Floor(save, dorm.instanceId, 1).food & SettlementFood.Meat) != 0) != allowed, "Food toggle inert");
        Click("SettlementTab-4"); yield return null; Click("CycleFloorAccess"); yield return null;
        Check(DormitoryRules.Floor(save, dorm.instanceId, 1).access == SettlementAccess.Commoners, "Access toggle inert");
        Click("CloseSettlement"); world.BeginMoveSelected(); yield return null;
        var ghost = GameObject.Find("AnnexComplexPreview"); Check(ghost != null && ghost.transform.childCount == 3, "Annexes absent from move ghost");
        world.RotateEditing(); yield return null; Capture("Mover-conjunto", 1920, 1080, null);
        world.CancelEditing(); yield return null; Check(dorm.gridX == -3 && dorm.gridZ == 0, "Cancel moved live group");
        world.FocusSettlementSection(1); yield return new WaitForSecondsRealtime(.2f);
        Check(world.CaptureFrame(folder + "/Segunda-secao-portao-selado.png"), "Second section blank");
        CheckSectionPointer(world, save, dorm);
        yield return new WaitForSecondsRealtime(.2f);
        Check(world.CaptureFrame(folder + "/Segunda-secao-conjunto-movido.png"), "Moved section blank");
        CheckEarlySectionPath(world, save);
        File.WriteAllText(folder + "/checks.txt", "PASS " + checks + "\nActual Unity captures and raycasts. TouchSim is not a physical mobile validation.\n");
    }
    static Vector2Int[] Sizes() => new[] { new Vector2Int(1280, 720), new Vector2Int(1366, 768), new Vector2Int(1920, 1080), new Vector2Int(1920, 1200),
        new Vector2Int(2340, 1080), new Vector2Int(2360, 1640), new Vector2Int(2520, 1080), new Vector2Int(2556, 1179),
        new Vector2Int(2560, 1440), new Vector2Int(3840, 2160) };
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
    static void Finish(bool pass, string reason) { if (finished) return; finished = true; code = pass ? 0 : 1; Debug.Log("V059_PLAYMODE_" + (pass ? "PASS " : "FAIL ") + reason); EditorApplication.isPlaying = false; }
}
