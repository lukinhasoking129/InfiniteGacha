using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static partial class V085PlayModeChecks
{
    static IEnumerator Run(GachaUI ui)
    {
        V0861PlayModeChecks.CheckReopenings(Check);
        var save = GameSaveService.Current; var fixture = V070DomainChecks.Fixture(); var heroes = save.heroes;
        foreach (var field in typeof(GameSaveData).GetFields(BindingFlags.Public | BindingFlags.Instance)) field.SetValue(save, field.GetValue(fixture));
        heroes.Clear(); heroes.AddRange(fixture.heroes); save.heroes = heroes;
        save.ftue = null; save.story = null; save.returnLoop = null; save.activeMission = null;
        save.tutorialCompleted = true;
        ui.Party.Initialize(ui.inventory); ui.StartupUI.DismissForAutomatedTest(); ui.currency.RefreshFromSave();
        ui.inventory.NotifyProgressChanged();
        foreach (var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>()) world.enabled = false;
        int rng = save.randomState, equipmentCount = save.equipmentInventory.Count;
        ui.NavigationUI.Show(NexusPage.Equipment); yield return null; yield return null;
        if(ui.NavigationUI.ItemCollection!=null)
        {
            var collection=ui.NavigationUI.ItemCollection;collection.Preferences.equipment.RestoreDefault();
            collection.SetMaterials(false);collection.RefreshData();collection.RebuildLayoutNow();yield return null;
        }
        var details = ui.NavigationUI.GetComponents<EquipmentDetailsUI>().Single(d =>
            d.GetType().GetField("root", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(d) is GameObject r && r.name == "EquipmentInventoryDetails");
        var source = Active("EquipmentInventory"); Capture(ui, "01-inventario");
        // This is the real inventory row button, not a direct Show substitute.
        yield return InventoryDetails(ui,"sword",-1); yield return null;
        var weapon = Active("EquipmentInventoryDetails"); Front(weapon, source);
        Blocker(weapon); Capture(ui, "02-detalhe-arma-frente"); Click(Inside(weapon, "Close"), -1); yield return null;
        Check(!details.Visible && source.activeInHierarchy, "Close destroyed/closed source inventory");
        yield return InventoryDetails(ui,"armor",0); yield return null;
        var armor = Active("EquipmentInventoryDetails"); Front(armor, source); Blocker(armor);
        Capture(ui, "03-detalhe-armadura-frente"); Click(Inside(armor, "Close"), 0); yield return null;

        ui.NavigationUI.Show(NexusPage.Heroes); yield return null;
        var hero = save.heroes[0];
        typeof(NexusNavigationUI).GetMethod("OpenDetails", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(ui.NavigationUI, new object[] { hero });
        yield return null; var sheet = HeroPreviewPanel.Instance.panelRoot; Front(sheet, source.transform.parent.gameObject); Blocker(sheet);
        Capture(ui, "04-detalhe-heroi-frente");
        HeroPreviewPanel.Instance.DetailsView.SelectSection(HeroDetailsSection.Equipment); yield return null;
        Click(Inside(sheet, "SheetWeapon"), 0); yield return null;
        var selection = Active("EquipmentSelection"); Front(selection, sheet);
        Click(RowButton("SelectEquipment_sword", "Choose"), 0); yield return null;
        var confirmation = Active("EquipmentChangeConfirm"); Front(confirmation, selection);
        Capture(ui, "05-confirmacao-equipamento-frente"); Click(Inside(confirmation, "CancelEquipmentChange"), 0); yield return null;
        Check(selection.activeInHierarchy && sheet.activeInHierarchy, "Cancel closed parent details");
        Click(Inside(selection, "Keep"), 0); yield return null;
        Front(sheet, source.transform.parent.gameObject); Click(HeroPreviewPanel.Instance.closeButton, 0); yield return null;

        ui.NavigationUI.Show(NexusPage.Equipment); yield return null;
        ui.NavigationUI.ShowResourceCapacity(); yield return null;
        var capacity = Active("ResourceCapacityModal"); Front(capacity, source); Blocker(capacity);
        Capture(ui, "06-capacidade-frente");
        ui.StartupUI.OpenInGameSettings(); yield return null;
        var settings = Active("StartupScreen"); Front(settings, capacity); Blocker(settings);
        Capture(ui, "07-configuracoes-frente"); ui.StartupUI.CloseInGameSettings(); yield return null;
        Check(capacity.activeInHierarchy && !settings.activeInHierarchy, "Settings did not return to source popup");
        Click(Inside(capacity, "CloseCapacity"), 0); yield return null;

        // P24 hero and item ceremony paths use awarded fixtures, not new rolls.
        ui.NavigationUI.Show(NexusPage.Altar); yield return null;
        var ceremony = ui.GetComponent<SummonCeremony>(); ceremony.ManualClock = true;
        ceremony.Begin(new[] { hero }); ceremony.SkipAll(); yield return null;
        Click(Active("SummonCeremony").GetComponentsInChildren<Button>().First(b => b.name == "ShowDetails" || b.name == "HeroDetails"), 0);
        yield return null; Front(sheet, Active("SummonCeremony")); Capture(ui, "08-heroi-sobre-cerimonia");
        ceremony.Close(); yield return null; Check(!HeroPreviewPanel.Instance.Visible, "Closing ceremony leaked its details");
        ui.SetAltarMode(true);
        var itemCeremony = ui.GetComponent<EquipmentSummonCeremony>(); itemCeremony.ManualClock = true;
        itemCeremony.Begin(new[] { save.equipmentInventory.First(i => i.instanceId == "sword") }); itemCeremony.SkipAll(); yield return null;
        Click(Inside(Active("EquipmentSummonCeremony"), "ItemDetails"), -1); yield return null;
        var itemRoot = ui.GetComponents<EquipmentDetailsUI>().Select(d => (GameObject)d.GetType().GetField("root", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(d))
            .Single(r => r.activeInHierarchy);
        Front(itemRoot, Active("EquipmentSummonCeremony")); Capture(ui, "09-item-sobre-cerimonia");
        Click(Inside(itemRoot, "Close"), -1); itemCeremony.Close(); yield return null;
        Check(save.randomState == rng && save.equipmentInventory.Count == equipmentCount, "Presentation changed RNG/items");
    }
    static GameObject Active(string name) => GameObject.Find(name) ?? throw new System.InvalidOperationException("Missing active root " + name);
    static Button Inside(GameObject root, string name) => root.GetComponentsInChildren<Button>().Single(b => b.name == name);
    static Button RowButton(string row, string name) => Inside(Active(row), name);
    static IEnumerator InventoryDetails(GachaUI ui,string id,int pointer)
    {
        if(ui.NavigationUI.ItemCollection==null){Click(RowButton("InventoryEquipment_"+id,"Details"),pointer);yield break;}
        ui.NavigationUI.ItemCollection.RebuildLayoutNow();Canvas.ForceUpdateCanvases();
        Click(Active("ItemCell_equipment:"+id).GetComponent<Button>(),pointer);
        yield return null;
        ui.NavigationUI.ItemCollection.RebuildLayoutNow();
        Canvas.ForceUpdateCanvases();Click(Active("ItemFullDetails").GetComponent<Button>(),pointer);
    }
    static void Front(GameObject popup, GameObject source)
    {
        var layer = popup.GetComponent<UiPopupLayer>(); var sourceCanvas = source.GetComponentInParent<Canvas>();
        Check(layer != null && layer.Overlay.overrideSorting && layer.Overlay.sortingOrder > sourceCanvas.sortingOrder,
            "Popup hidden by source: " + popup.name);
        Check(layer.Overlay.sortingLayerID == sourceCanvas.sortingLayerID, "Wrong sorting layer");
    }
    static void Blocker(GameObject popup)
    {
        Canvas.ForceUpdateCanvases(); var layer = popup.GetComponent<UiPopupLayer>();
        var blocker = layer.Backdrop ?? popup.GetComponentsInChildren<Image>().First(i => i.raycastTarget && i.transform.parent == popup.transform);
        Check(blocker.canvas == layer.Overlay && blocker.raycastTarget && blocker.isActiveAndEnabled, "Backdrop behind popup " + popup.name);
        var canvas = layer.Overlay.rootCanvas;
        var data = new PointerEventData(EventSystem.current) { position = RectTransformUtility.WorldToScreenPoint(
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            blocker.transform.TransformPoint(blocker.rectTransform.rect.center)) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
        Check(hits.Count > 0 && hits[0].gameObject.transform.IsChildOf(popup.transform), "Click passes through popup " + popup.name);
    }
    static void Click(Button button, int pointer)
    {
        Check(button != null && button.interactable, "Missing/disabled popup button"); Canvas.ForceUpdateCanvases();
        var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        var data = new PointerEventData(EventSystem.current) { pointerId = pointer, button = PointerEventData.InputButton.Left,
            position = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center)) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(data, hits);
        Check(hits.Count > 0 && (hits[0].gameObject == button.gameObject || hits[0].gameObject.transform.IsChildOf(button.transform)),
            "Popup action occluded: " + button.name + " by " + (hits.Count == 0 ? "nothing" : hits[0].gameObject.name));
        ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
    }
}
