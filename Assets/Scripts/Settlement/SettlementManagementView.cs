using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Paginated household management. No per-frame hierarchy scan.</summary>
public sealed partial class SettlementManagementView : MonoBehaviour
{
    public static SettlementManagementView OpenView { get; private set; }
    GameSaveData save;
    string buildingId, dormitoryId;
    int floorIndex, tab, page, section;
    bool choosingCook;
    Action<int> focusSection;
    Action watchReplays, changed;
    public string SelectedDormitory => dormitoryId;
    public int SelectedFloor => floorIndex;
    public static SettlementManagementView Create(Transform parent, Font font)
    {
        var root = new GameObject("SettlementManagement", typeof(RectTransform)); root.transform.SetParent(parent, false);
        root.layer = parent.gameObject.layer; var view = root.AddComponent<SettlementManagementView>();
        view.font = font; view.Build(); root.SetActive(false); return view;
    }
    public void Show(GameSaveData data, NexusBuildingState building, Action<int> camera, Action replays, Action updated)
    {
        save = data; SettlementRules.Normalize(save); buildingId = building?.instanceId;
        dormitoryId = DormitoryRules.IsDormitory(building) ? building.instanceId : NexusBaseRules.FindFirst(save, NexusBuildingType.Inn)?.instanceId;
        focusSection = camera; watchReplays = replays; changed = updated; floorIndex = page = 0; choosingCook = false;
        tab = DormitoryRules.IsDormitory(building) ? 1 : building?.type == NexusBuildingType.Lounge ? 5 : 0;
        gameObject.SetActive(true); transform.SetAsLastSibling(); OpenView = this;
        GameText.Changed -= Refresh; GameText.Changed += Refresh; Refresh();
    }
    public void Hide() { GameText.Changed -= Refresh; gameObject.SetActive(false); if (OpenView == this) OpenView = null; }
    void OnDestroy() { GameText.Changed -= Refresh; if (OpenView == this) OpenView = null; }
    public void SelectTab(int value) { tab = value; page = 0; choosingCook = false; Refresh(); }
    public void SelectFloor(int value) { floorIndex = value; page = 0; Refresh(); }
    public void SelectDormitory(string id) { dormitoryId = id; floorIndex = 0; page = 0; Refresh(); }
    void Commit(bool success, string message)
    {
        if (success) { GameSaveService.Save(); changed?.Invoke(); }
        Refresh(); status.text = message;
    }
    void Refresh()
    {
        if (save == null || !gameObject.activeInHierarchy) return;
        SettlementRules.Normalize(save);
        foreach (Transform child in rows) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        var dormitory = NexusBaseRules.Find(save, dormitoryId);
        floorIndex = Mathf.Clamp(floorIndex, 0, Math.Max(0, DormitoryRules.FloorCount(dormitory) - 1));
        var room = DormitoryRules.Floor(save, dormitoryId, floorIndex);
        heading.text = SettlementText.Get("settlement.title");
        subtitle.text = GameText.Get("settlement.account", GameText.Arg("plaza", NexusBaseRules.CoreLevel(save)),
            GameText.Arg("account", save.settlement.accountLevel), GameText.Arg("xp", save.settlement.accountExperience));
        location.text = dormitory == null ? SettlementText.Get("settlement.noDormitory") : GameText.Get("settlement.location",
            GameText.Arg("level", dormitory.level), GameText.Arg("floor", floorIndex + 1),
            GameText.Arg("total", DormitoryRules.FloorCount(dormitory)), GameText.Arg("occupied", DormitoryRules.Occupancy(save, dormitoryId)),
            GameText.Arg("capacity", DormitoryRules.Capacity(dormitory)));
        foreach (var pair in staticCaptions) if (pair.Key != null) pair.Key.text = SettlementText.Get(pair.Value);
        status.text = "";
        if (tab == 0) Overview();
        else if (tab == 1) Residents();
        else if (tab == 2 && room != null) Comfort(room);
        else if (tab == 3 && room != null) Food(room);
        else if (tab == 4) Access(room);
        else if (tab == 5) Replays();
        Canvas.ForceUpdateCanvases(); LayoutRebuilder.ForceRebuildLayoutImmediate(rows);
    }
    void Overview()
    {
        int target = NexusBaseRules.CoreLevel(save) + 1;
        TextRow(GameText.Get("settlement.plazaProgress", GameText.Arg("ready", SettlementRules.UpgradedInstallations(save, target)),
            GameText.Arg("needed", SettlementRules.RequiredInstallations(save, target)), GameText.Arg("level", Math.Min(10, target))));
        TextRow(SettlementText.Get(SettlementRules.CustomizerUnlocked(save) ? "settlement.customizerOpen" : "settlement.customizerRequired"));
        for (int i = 0; i < SettlementRules.SectionCount(save); i++)
        {
            int captured = i;
            var row = ListRow("Section-" + i); Description(row, SettlementText.Format("settlement.section", "number", i + 1));
            ActionButton(row, "FocusSection-" + i, SettlementText.Get("settlement.visit"), () => { focusSection?.Invoke(captured); Hide(); });
        }
        if (SettlementRules.SectionCount(save) > 1) TextRow(SettlementText.Get("settlement.dimensionalClosed"));
    }
    List<HeroInstance> Living()
    {
        var result = new List<HeroInstance>();
        foreach (var hero in save.heroes) if (hero != null && hero.isAlive && (!choosingCook || DormitoryRules.CookingTalent(hero) > 0)) result.Add(hero);
        return result;
    }
    void Residents()
    {
        var list = Living(); page = Mathf.Clamp(page, 0, Math.Max(0, (list.Count - 1) / 4));
        for (int i = page * 4; i < Math.Min(list.Count, (page + 1) * 4); i++)
        {
            var hero = list[i]; var resident = DormitoryRules.Resident(save, hero.instanceId); string id = hero.instanceId;
            var row = ListRow("Resident-" + id);
            string room = resident?.buildingId == null ? SettlementText.Get("settlement.unhoused") : SettlementText.Format("settlement.floor", "number", resident.floor + 1);
            Description(row, hero.displayName + " " + hero.Stars + "\n" + room + " · " + SettlementText.Get(resident?.noble == true ? "settlement.noble" : "settlement.commoner"));
            ActionButton(row, "Assign-" + id, SettlementText.Get(choosingCook ? "settlement.assignCook" : "settlement.assign"), () =>
            {
                bool success = choosingCook ? DormitoryRules.TryAssignCook(save, dormitoryId, floorIndex, id, out string msg) :
                    DormitoryRules.TryAssign(save, id, dormitoryId, floorIndex, out msg);
                Commit(success, msg);
            });
        }
        if (list.Count == 0) TextRow(SettlementText.Get(choosingCook ? "settlement.cookRequired" : "settlement.noResidents"));
        var pages = ListRow("Pages");
        ActionButton(pages, "PreviousResidents", SettlementText.Get("settlement.previous"), () => { page = Math.Max(0, page - 1); Refresh(); });
        ActionButton(pages, "NextResidents", SettlementText.Get("settlement.next"), () => { page++; Refresh(); });
    }
    void Comfort(DormitoryFloorState room)
    {
        TextRow(GameText.Get("settlement.comfortStatus", GameText.Arg("beds", room.bedQuality), GameText.Arg("sofas", room.sofaQuality),
            GameText.Arg("occupied", DormitoryRules.Occupancy(save, dormitoryId, floorIndex))));
        var beds = ListRow("Beds"); Description(beds, SettlementText.Get("settlement.beds"));
        ActionButton(beds, "RemoveBeds", "−", () => Commit(DormitoryRules.TrySetFurniture(save, dormitoryId, floorIndex, true, Math.Max(0, room.bedQuality - 1), out string msg), msg));
        ActionButton(beds, "ImproveBeds", "+", () => Commit(DormitoryRules.TrySetFurniture(save, dormitoryId, floorIndex, true, Math.Min(3, room.bedQuality + 1), out string msg), msg));
        var sofa = ListRow("Sofas"); Description(sofa, SettlementText.Get("settlement.sofas"));
        ActionButton(sofa, "RemoveSofas", "−", () => Commit(DormitoryRules.TrySetFurniture(save, dormitoryId, floorIndex, false, Math.Max(0, room.sofaQuality - 1), out string msg), msg));
        ActionButton(sofa, "ImproveSofas", "+", () => Commit(DormitoryRules.TrySetFurniture(save, dormitoryId, floorIndex, false, Math.Min(3, room.sofaQuality + 1), out string msg), msg));
        TextRow(SettlementText.Format("settlement.furnitureCost", "cost", SettlementContent.Data.furnitureMaterials));
        TextRow(SettlementText.Get("settlement.crowdingHint"));
    }
    void Food(DormitoryFloorState room)
    {
        TextRow(SettlementText.Get("settlement.foodBasics"));
        var meat = ListRow("Meat"); Description(meat, SettlementText.Get("settlement.meat"));
        ActionButton(meat, "ToggleMeat", OnOff((room.food & SettlementFood.Meat) != 0), () => Commit(DormitoryRules.TrySetFood(save, dormitoryId, floorIndex, room.food ^ SettlementFood.Meat, out string msg), msg));
        ActionButton(meat, "ServeMeat", SettlementText.Get("settlement.serve"), () => Commit(DormitoryRules.TryCook(save, dormitoryId, floorIndex, true, out string msg), msg));
        var wheat = ListRow("Wheat"); Description(wheat, SettlementText.Format("settlement.wheat", "stock", save.settlement.wheatStock));
        ActionButton(wheat, "ToggleWheat", OnOff((room.food & SettlementFood.Wheat) != 0), () => Commit(DormitoryRules.TrySetFood(save, dormitoryId, floorIndex, room.food ^ SettlementFood.Wheat, out string msg), msg));
        ActionButton(wheat, "ServeWheat", SettlementText.Get("settlement.serve"), () => Commit(DormitoryRules.TryCook(save, dormitoryId, floorIndex, false, out string msg), msg));
        var cook = ListRow("Cook"); var person = save.heroes.Find(x => x?.instanceId == room.cookHeroId);
        Description(cook, SettlementText.Get("settlement.cook") + " · " + (person?.displayName ?? "—"));
        ActionButton(cook, "ChooseCook", SettlementText.Get("settlement.choose"), () => { choosingCook = true; tab = 1; page = 0; Refresh(); });
        ActionButton(cook, "RemoveCook", SettlementText.Get("settlement.remove"), () => Commit(DormitoryRules.TryAssignCook(save, dormitoryId, floorIndex, null, out string msg), msg));
    }
    static string OnOff(bool value) => SettlementText.Get(value ? "settlement.allowed" : "settlement.forbidden");
    void Access(DormitoryFloorState room)
    {
        var b = NexusBaseRules.Find(save, buildingId);
        if (b != null)
        {
            var policy = save.settlement.policies.Find(x => x?.buildingId == buildingId);
            var row = ListRow("FacilityAccess"); Description(row, NexusBaseRules.DisplayName(b));
            ActionButton(row, "NextFacilityAccess", SettlementText.Get("settlement.choose"), () =>
            { int index = save.nexusBuildings.FindIndex(x => x?.instanceId == buildingId); buildingId = save.nexusBuildings[(index + 1) % save.nexusBuildings.Count].instanceId; Refresh(); });
            ActionButton(row, "CycleFacilityAccess", AccessName(policy?.access ?? SettlementAccess.Everyone), () => Commit(
                DormitoryRules.TrySetAccess(save, buildingId, -1, Next(policy?.access ?? SettlementAccess.Everyone), out string msg), msg));
        }
        if (room != null)
        {
            var row = ListRow("FloorAccess"); Description(row, SettlementText.Format("settlement.floor", "number", floorIndex + 1));
            ActionButton(row, "CycleFloorAccess", AccessName(room.access), () => Commit(DormitoryRules.TrySetFloorAccess(save, dormitoryId, floorIndex, Next(room.access), out string msg), msg));
        }
        section = Mathf.Clamp(section, 0, SettlementRules.SectionCount(save) - 1);
        var restriction = save.settlement.sections.Find(x => x?.section == section);
        var sections = ListRow("SectionAccess"); Description(sections, SettlementText.Format("settlement.section", "number", section + 1));
        ActionButton(sections, "SelectSectionAccess", SettlementText.Get("settlement.next"), () => { section = (section + 1) % SettlementRules.SectionCount(save); Refresh(); });
        ActionButton(sections, "CycleSectionAccess", AccessName(restriction?.access ?? SettlementAccess.Everyone), () => Commit(
            DormitoryRules.TrySetAccess(save, null, section, Next(restriction?.access ?? SettlementAccess.Everyone), out string msg), msg));
        TextRow(SettlementText.Get("settlement.accessHint"));
    }
    static SettlementAccess Next(SettlementAccess value) => (SettlementAccess)(((int)value + 1) % 3);
    static string AccessName(SettlementAccess value) => SettlementText.Get("settlement.access." + value);
    void Replays()
    {
        TextRow(SettlementText.Get("settlement.loungeHint"));
        var row = ListRow("Replays"); Description(row, SettlementText.Format("settlement.replayCount", "count", save.missionReplays?.Count ?? 0));
        var button = ActionButton(row, "OpenLoungeReplays", SettlementText.Get("settlement.watch"), () => { Hide(); watchReplays?.Invoke(); });
        FeatureAvailabilityUI.Apply(button,SettlementText.Get("settlement.watch"),FeatureAvailabilityRules.For(save,GatedFeature.Lounge));
    }
    void CycleDormitory()
    {
        var choices = save.nexusBuildings.FindAll(DormitoryRules.IsDormitory); if (choices.Count == 0) return;
        int current = choices.FindIndex(x => x.instanceId == dormitoryId); SelectDormitory(choices[(current + 1) % choices.Count].instanceId);
    }
    void CycleFloor() { var b = NexusBaseRules.Find(save, dormitoryId); int count = DormitoryRules.FloorCount(b); if (count > 0) SelectFloor((floorIndex + 1) % count); }
}
