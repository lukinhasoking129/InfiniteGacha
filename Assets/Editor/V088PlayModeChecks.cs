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
public static partial class V088PlayModeChecks
{
    const string Flag = "V088.Active", Graphics = "V088.Graphics";
    static bool started, finished; static int checks, code; static double deadline; static string failure;
    static V088PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
        started = finished = false; checks = code = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 240;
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
            SessionState.EraseBool(Flag); SessionState.EraseBool(Graphics); EditorApplication.update -= Tick;
            Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return;
        }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, failure ?? "Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>(); if (ui?.NavigationUI == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Finish(false, e.ToString()); yield break; }
            if (!more) { Finish(true, "Actual inventory buttons: all weapon/armor families, category reset, details, mouse/touch; no save/RNG mutation."); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save = GameSaveService.Current; var fixture = V088DomainChecks.Fixture();
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.partyHeroIds = fixture.partyHeroIds; save.activePartyIndex = 0; save.equipmentInventory = fixture.equipmentInventory;
        save.cargoItems.Clear(); save.tutorialCompleted = true; save.ftue = null; save.story = null; save.returnLoop = null;
        save.activeMission = null; save.missionReturnSummaries = null;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        GameText.SetLocale("pt-BR", false); ui.NavigationUI.Show(NexusPage.Equipment); yield return null; yield return null;
        if(ui.NavigationUI.ItemCollection!=null)
        {
            var modern=V092InventoryRegression.Families(ui.NavigationUI.ItemCollection,save,Check);
            while(modern.MoveNext())yield return modern.Current;
            yield break;
        }
        string before = JsonUtility.ToJson(save);
        Check(!Named("TypeFilter").interactable, "Subtype enabled without category");
        CheckRows(save, 0, 0);
        foreach (int category in new[] { 1, 2 })
        {
            Click(Named("CategoryFilter"), 0); yield return null; yield return null;
            Check(Named("TypeFilter").interactable, "Hidden family control"); CheckRows(save, category, 0);
            int subtype = 0;
            for (int n = 0; n < 11; n++)
            {
                Click(Named("TypeFilter"), n % 2 == 0 ? -1 : 0); yield return null; yield return null;
                subtype = EquipmentInventoryFilter.NextSubtype(category, subtype); CheckRows(save, category, subtype);
                Check(Named("TypeFilter").GetComponentInChildren<Text>().text.Contains(EquipmentInventoryFilter.Caption(category, subtype)), "Wrong family caption");
                if (category == 1) Capture(ui, ((WeaponFamily)subtype).ToString(), 1920, 1080);
                if (category == 1 && subtype == (int)WeaponFamily.Sword)
                {
                    foreach (var weapon in new[] { HeroWeapon.Katana, HeroWeapon.ShortSword, HeroWeapon.Wakizashi })
                        Check(GameObject.Find("InventoryEquipment_family88_" + weapon) != null, "Sword variant absent from real list");
                    Capture(ui, "Sword", 1280, 720); Capture(ui, "Sword", 2556, 1179);
                    var swordScroll = GameObject.Find("EquipmentRows").GetComponent<ScrollRect>();
                    Canvas.ForceUpdateCanvases(); swordScroll.verticalNormalizedPosition = .4f;
                    Capture(ui, "SwordVariants", 1920, 1080);
                    swordScroll.verticalNormalizedPosition = 1;
                }
                if (category == 2 && subtype == (int)ArmorFamily.Leather) Capture(ui, "ArmorLeather", 1920, 1080);
            }
            Click(Named("TypeFilter"), 0); yield return null; yield return null;
            CheckRows(save, category, 0);
            if (category == 1)
            {
                // Category change must clear a non-zero family selection too.
                Click(Named("TypeFilter"), 0); yield return null; yield return null;
                CheckRows(save, 1, (int)WeaponFamily.Sword);
            }
        }
        Click(Named("CategoryFilter"), -1); yield return null; yield return null;
        CheckRows(save, 0, 0); Check(!Named("TypeFilter").interactable, "All category failed to disable subtype");
        Click(Named("CategoryFilter"), 0); Click(Named("TypeFilter"), 0); yield return null; yield return null;
        var shortSword = GameObject.Find("InventoryEquipment_family88_ShortSword");
        Check(shortSword.GetComponentsInChildren<Text>().Any(t => t.text.Contains(EquipmentTaxonomyRules.WeaponName(HeroWeapon.ShortSword))), "Specific name disappeared");
        Click(shortSword.GetComponentsInChildren<Button>().Single(b => b.name == "Details"), 0); yield return null;
        Check(GameObject.Find("EquipmentInventoryDetails") != null, "Specific item details not opened");
        Capture(ui, "ShortSwordDetails", 1920, 1080);
        Check(JsonUtility.ToJson(save) == before, "Inventory filter mutated campaign/save/RNG");
    }
    static void CheckRows(GameSaveData save, int category, int subtype)
    {
        var actual = GameObject.Find("EquipmentRows").GetComponent<ScrollRect>().content.Cast<Transform>()
            .Where(t => t.gameObject.activeSelf && t.name.StartsWith("InventoryEquipment_")).Select(t => t.name).OrderBy(n => n).ToArray();
        var expected = save.equipmentInventory.Where(i => EquipmentInventoryFilter.Matches(i, category, subtype))
            .Select(i => "InventoryEquipment_" + i.instanceId).OrderBy(n => n).ToArray();
        Check(actual.SequenceEqual(expected), "Real inventory mismatch for " + category + "/" + subtype);
    }
    static Button Named(string name) { var b = GameObject.Find(name)?.GetComponent<Button>(); Check(b != null, "Missing " + name); return b; }
    static void Click(Button b, int pointer)
    {
        Check(b != null && b.interactable, "Disabled button"); Canvas.ForceUpdateCanvases();
        var canvas = b.GetComponentInParent<Canvas>().rootCanvas;
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left,
            position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                b.transform.TransformPoint(((RectTransform)b.transform).rect.center)) };
        if (SessionState.GetBool(Graphics, false))
        {
            var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
            Check(hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) == b.gameObject, "Occluded " + b.name);
        }
        ExecuteEvents.Execute(b.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool ok, string reason)
    {
        if (finished) return; finished = true; code = ok ? 0 : 1; Directory.CreateDirectory("Docs/0.88.0");
        File.WriteAllText("Docs/0.88.0/" + (SessionState.GetBool(Graphics, false) ? "ui" : "playmode") + "-result.txt", (ok ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V088_PLAY_" + (ok ? "PASS " : "FAIL ") + checks + " " + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
