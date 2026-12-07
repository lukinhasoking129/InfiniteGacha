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

/// Opt-in UI/capture validation. Importing this file does not run graphics.
[InitializeOnLoad]
public static class V070PlayModeChecks
{
    const string Flag = "V070.Play.Active";
    static bool started, finished;
    static int checks, code;
    static double deadline;
    static string failure, folder;
    static V070PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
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
        if (ui?.StartupUI == null || ui.NavigationUI == null || HeroPreviewPanel.Instance == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next = null;
            try { more = run.MoveNext(); if (more) next = run.Current; }
            catch (Exception e) { Debug.LogException(e); Finish(false, e.Message); yield break; }
            if (!more) { Finish(true, "Equipment confirmation, subtype, stock and capacity links"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder = Path.GetFullPath("Docs/0.70.0/Captures-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")); Directory.CreateDirectory(folder);
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        var save = GameSaveService.Current; var fixture = V070DomainChecks.Fixture();
        save.heroes.Clear(); save.heroes.AddRange(fixture.heroes); save.partyPresets = fixture.partyPresets;
        save.equipmentInventory = fixture.equipmentInventory; save.rankedMaterials = fixture.rankedMaterials;
        save.nexusMaterials = fixture.nexusMaterials; save.towerChallenges = fixture.towerChallenges;
        save.activePartyIndex = 0; save.partyHeroIds = save.partyPresets[0].heroIds;
        save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged();
        ui.NavigationUI.Show(NexusPage.Heroes); yield return null;
        var hero = save.heroes[2]; HeroPreviewPanel.Instance.Show(hero); yield return null;
        HeroPreviewPanel.Instance.DetailsView.SelectSection(HeroDetailsSection.Equipment); yield return null;
        Check(ButtonNamed("SheetWeapon").interactable && ButtonNamed("SheetArmor").interactable, "Other team equipment disabled");
        Click(ButtonNamed("SheetWeapon"), 0); yield return null;
        var swordRow = GameObject.Find("SelectEquipment_sword"); Check(swordRow != null, "Sword missing from shared arsenal");
        Click(swordRow.GetComponentsInChildren<Button>().First(b => b.name == "Choose"), 0); yield return null;
        Check(hero.equippedMainHandId == null, "Equipped before confirming");
        Check(GameObject.Find("AttributeComparison").GetComponent<Text>().text.Contains("20 → 24"), "Before/after missing");
        Capture(ui, "Sheet-equipment-delta"); Click(ButtonNamed("CancelEquipmentChange"), 0); yield return null;
        Check(hero.equippedMainHandId == null, "Cancel changed equipment");
        Click(swordRow.GetComponentsInChildren<Button>().First(b => b.name == "Choose")); yield return null; Click(ButtonNamed("ConfirmEquipmentChange")); yield return null;
        Check(hero.equippedMainHandId == "sword" && HeroPreviewPanel.Instance.Visible, "Equip didn't return to profile");
        Check(save.activePartyIndex == 0 && !save.partyHeroIds.Contains(hero.instanceId), "Sheet changed mission team");
        Click(ButtonNamed("SheetArmor"), 0); yield return null;
        Click(GameObject.Find("SelectEquipment_armor").GetComponentsInChildren<Button>().First(b => b.name == "Choose"), 0);
        yield return null; Click(ButtonNamed("ConfirmEquipmentChange"), 0); yield return null;
        Check(hero.equippedArmorId == "armor", "Armor not equipped");
        HeroPreviewPanel.Instance.Show(save.heroes[5]); yield return null;
        HeroPreviewPanel.Instance.DetailsView.SelectSection(HeroDetailsSection.Equipment); yield return null;
        Check(!ButtonNamed("SheetWeapon").interactable, "Free hero can equip from sheet");
        HeroPreviewPanel.Instance.Hide(); ui.NavigationUI.Show(NexusPage.Equipment); yield return null;
        if(ui.NavigationUI.ItemCollection!=null)
        {
            var modern=V092InventoryRegression.Families(ui.NavigationUI.ItemCollection,save,Check);
            while(modern.MoveNext())yield return modern.Current;
            yield break;
        }
        Check(!ButtonNamed("TypeFilter").interactable, "Subtype enabled without category");
        Click(ButtonNamed("CategoryFilter"), 0); yield return null;
        Check(ButtonNamed("TypeFilter").interactable && ButtonNamed("TypeFilter").GetComponentInChildren<Text>().text.Contains("SUBTIPO"), "Subtype hidden/unclear");
        Click(ButtonNamed("TypeFilter"), 0); yield return null;
        var filtered = GameObject.Find("EquipmentRows").GetComponent<ScrollRect>().content;
        Check(filtered.Cast<Transform>().Where(t => t.gameObject.activeSelf).All(t => !t.name.StartsWith("InventoryEquipment_") ||
            EquipmentTaxonomyRules.Family(save.equipmentInventory.Find(i => t.name == "InventoryEquipment_" + i.instanceId).weapon) == WeaponFamily.Sword), "Existing subtype filter regressed");
        Capture(ui, "Visible-subtype");
        Click(ButtonNamed("ItemsMaterialsTab"), 0); yield return null;
        int expected = MaterialInventoryProjection.All(save).Count;
        Check(StockCount() == expected, "Materials stock incomplete"); Capture(ui, "Complete-materials");
        Click(ButtonNamed("MaterialTypeFilter"), 0); yield return null;
        Check(StockCount() < expected && StockCount() > 0, "Type filter ineffective");
        Click(ButtonNamed("ResetMaterialFilters"), 0); Click(ButtonNamed("MaterialRankFilter")); yield return null;
        Check(StockCount() > 0 && StockCount() < expected, "Rank filter ineffective");
        Click(ButtonNamed("ResetMaterialFilters")); Click(ButtonNamed("MaterialUseFilter"), 0); yield return null;
        Check(StockCount() > 0 && StockCount() < expected, "Use filter ineffective"); Capture(ui, "Material-filter");
        ui.NavigationUI.ShowResourceCapacity(); yield return null;
        Check(GameObject.Find("CapacityExplanation").GetComponent<Text>().text.Contains("Materiais") &&
            !GameObject.Find("CapacityExplanation").GetComponent<Text>().text.Contains("Ouro"), "Material storage panel still implies gold cap");
        Capture(ui, "Gold-capacity-explained"); Click(ButtonNamed("CloseCapacity"), 0);
    }
    static int StockCount() => GameObject.Find("MaterialStockRows").GetComponent<ScrollRect>().content.Cast<Transform>()
        .Count(t => t.gameObject.activeSelf && t.name.StartsWith("Stock_"));
    static Button ButtonNamed(string name)
    { var button = GameObject.Find(name)?.GetComponent<Button>(); Check(button != null, "Missing button " + name); return button; }
    static void Click(Button button, int pointer = -1)
    {
        Check(button != null && button.interactable, "Missing/disabled button"); Canvas.ForceUpdateCanvases();
        // Slots now live in the shared equipment scroll, rather than pinned
        // legacy footer buttons. Bring the requested control into view first;
        // the existing raycast/occlusion assertion below remains mandatory.
        if (button.GetComponentInParent<HeroDetailsView>() != null)
        {
            var scroll = button.GetComponentInParent<ScrollRect>();
            if (scroll != null && scroll.viewport != null)
            {
                var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport, button.transform);
                if (bounds.min.y < scroll.viewport.rect.yMin || bounds.max.y > scroll.viewport.rect.yMax)
                {
                    scroll.StopMovement();
                    scroll.content.anchoredPosition += new Vector2(0, scroll.viewport.rect.center.y - bounds.center.y);
                    Canvas.ForceUpdateCanvases();
                }
            }
        }
        var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left,
            position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center)) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
        Check(hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(button.transform), "Occluded " + button.name);
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
    static void Capture(GachaUI ui, string name) => GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(), Path.Combine(folder, name + ".png"));
    static void Finish(bool success, string reason)
    {
        if (finished) return; finished = true; code = success ? 0 : 1;
        Directory.CreateDirectory("Docs/0.70.0"); File.WriteAllText("Docs/0.70.0/ui-checks.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        Debug.Log("V070_UI_" + (success ? "PASS " : "FAIL ") + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
