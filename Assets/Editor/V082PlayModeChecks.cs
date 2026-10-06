using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Real player-facing removal/collection callbacks with an isolated campaign.
[InitializeOnLoad]
public static class V082PlayModeChecks
{
    const string Flag = "V082.Active", Graphics = "V082.Graphics";
    static bool started, finished; static int checks, code; static double deadline; static string failure;
    static V082PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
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
            if (!more) { Finish(true, "REMOVER, living-only roster, unbuilt Hall gate, retained death and Collect button, repeat blocked."); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s = GameSaveService.Current; var fixture = V082DomainChecks.Fixture();
        s.heroes.Clear(); s.heroes.AddRange(fixture.heroes); s.equipmentInventory = fixture.equipmentInventory;
        s.partyPresets = fixture.partyPresets; s.activePartyIndex = 0; s.partyHeroIds = s.partyPresets[0].heroIds;
        s.nexusBuildings = fixture.nexusBuildings; s.heroMemorials.Clear(); s.tutorialCompleted = true;
        s.ftue = null; s.story = null; s.activeMission = null; s.testMode = false; s.mortalityRulesVersion = 1;
        s.nexusMaterials = 1000; s.gems = 100;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        ui.NavigationUI.Show(NexusPage.Heroes); yield return null; yield return null;
        var removed = s.heroes[0]; var ids = V082DomainChecks.Gear(removed); int count = s.equipmentInventory.Count;
        var row = GameObject.Find("Hero_" + removed.instanceId);
        Check(row != null, "Living hero card missing"); Click(HeroRosterTestAccess.Action(removed.instanceId,"ToggleParty")); yield return null;
        Check(!ui.Party.Contains(removed.instanceId) && V082DomainChecks.Gear(removed).All(string.IsNullOrEmpty), "REMOVER leaves equipped locks");
        Check(s.equipmentInventory.Count == count && ids.All(id => EquipmentGachaRules.Find(s, id) != null), "REMOVER lost/duplicated inventory");
        ui.NavigationUI.HeroCollection.RevealHero(removed.instanceId);
        Check(GameObject.Find("Hero_" + removed.instanceId) != null, "Living removed hero disappeared"); Capture(ui, "Herois-apos-remover");
        ui.NavigationUI.OpenMemorialHall();
        Check(ui.NavigationUI.MemorialHall == null && MemorialHallView.OpenView == null, "Unbuilt Hall created/opened a panel");
        var dead = s.heroes[1]; var deadIds = V082DomainChecks.Gear(dead);
        var run = V057DomainChecks.Run(s); MortalityRules.MarkDead(run, run.heroes.Find(u => u.id == dead.instanceId), HeroDeathCause.Hemorrhage);
        run.phase = MissionPhase.Victory; Check(CampaignRules.SettleMission(s, out _), "Test death did not settle");
        ui.Expedition.ShowMissionReturn();
        Check(ui.Expedition.ReturnSummaryView.Visible && MissionReturnSummaryRules.Pending(s).heroes.Any(h => h.died), "Death receipt absent");
        Click(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<Button>().Single(b => b.name == "ContinueMissionReturn"));
        ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Heroes); yield return null; yield return null;
        Check(GameObject.Find("Hero_" + dead.instanceId) == null && s.heroes.Contains(dead), "Dead hero exposed/deleted");
        var record = MemorialRules.Find(s, dead.instanceId);
        Check(record != null && record.equipment.Count == 4 && deadIds.All(id => EquipmentGachaRules.Find(s, id) == null), "Pending death items missing");
        ui.NavigationUI.OpenMemorialHall(); Check(ui.NavigationUI.MemorialHall == null, "Death bypassed building gate");
        ui.NavigationUI.ShowNexusMessage("Teste isolado"); yield return null;
        Check(GameObject.Find("OpenMemorial") == null, "Death shortcut visible without building"); Capture(ui, "Memorias-retidas-sem-construcao");
        Check(V082DomainChecks.BuildHall(s, out string why), why);
        ui.NavigationUI.ShowNexusMessage("Teste isolado"); yield return null;
        var open = GameObject.Find("OpenMemorial")?.GetComponent<Button>(); Check(open != null, "Constructing Hall did not reveal shortcut");
        Click(open); yield return null; var hall = ui.NavigationUI.MemorialHall;
        Check(hall != null && hall.Visible && hall.Selected?.heroId == dead.instanceId, "Retained hero not in built Hall");
        Capture(ui, "Salao-antes-de-recolher");
        var collect = hall.GetComponentsInChildren<Button>().Single(b => b.name == "Collect"); Click(collect); yield return null;
        Check(record.equipmentState == MemorialEquipmentState.Collected && deadIds.All(id => EquipmentGachaRules.Find(s, id) != null), "Collect button did not restore four items");
        Check(!collect.interactable && !dead.isAlive, "Repeated collection / resurrection possible"); Capture(ui, "Salao-itens-recolhidos");
        hall.Hide(); s.nexusBuildings.RemoveAll(b => b.type == NexusBuildingType.MemoryHall);
        hall.Show(s); Check(!hall.Visible && MemorialHallView.OpenView == null, "Direct view API bypassed Hall requirement");
        ui.NavigationUI.Show(NexusPage.Heroes); yield return null;
        Check(GameObject.Find("Hero_" + dead.instanceId) == null, "Collected dead hero returned to normal roster");
    }
    static void Click(Button b)
    {
        Check(b != null && b.interactable && b.gameObject.activeInHierarchy, "Missing/disabled player action");
        var pointer = new PointerEventData(EventSystem.current) {pointerId = 0, button = PointerEventData.InputButton.Left};
        b.OnPointerClick(pointer); // Same Button callback for mouse and touch; physical-device input is not certified here.
    }
    static void Capture(GachaUI ui, string name)
    { if (SessionState.GetBool(Graphics, false)) V082UiCapture.Capture(ui, name); }
    static void Finish(bool ok, string reason)
    {
        if (finished) return; finished = true; code = ok ? 0 : 1; Directory.CreateDirectory("Docs/0.82.0");
        File.WriteAllText("Docs/0.82.0/" + (SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt", (ok ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V082_PLAY_" + (ok ? "PASS " : "FAIL ") + checks + " " + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
