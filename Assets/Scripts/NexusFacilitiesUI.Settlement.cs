using UnityEngine;

public sealed partial class NexusNavigationUI
{
    SettlementManagementView settlementView;
    public SettlementManagementView SettlementView => settlementView;
    static bool IsSettlementBuilding(GameSaveData save, NexusBuildingState b) => SettlementRules.Enabled(save) && b != null &&
        (DormitoryRules.IsDormitory(b) || b.type == NexusBuildingType.NexusCore || NexusBaseRules.IsHousingAnnex(b.type));
    void RefreshSettlementContext(NexusBuildingState building)
    {
        var save = GameSaveService.Current;
        string line = NexusBaseRules.DisplayName(building) + " · " + building.level + "/10";
        if (DormitoryRules.IsDormitory(building)) line += "\n" + GameText.Get("settlement.location", GameText.Arg("level", building.level),
            GameText.Arg("floor", 1), GameText.Arg("total", DormitoryRules.FloorCount(building)),
            GameText.Arg("occupied", DormitoryRules.Occupancy(save, building.instanceId)), GameText.Arg("capacity", DormitoryRules.Capacity(building)));
        else if (building.type == NexusBuildingType.NexusCore) line += "\n" + GameText.Get("settlement.plazaProgress",
            GameText.Arg("ready", SettlementRules.UpgradedInstallations(save, building.level + 1)),
            GameText.Arg("needed", SettlementRules.RequiredInstallations(save, building.level + 1)), GameText.Arg("level", Mathf.Min(10, building.level + 1)));
        else { var definition = NexusBuildingCatalog.Get(building); line += "\n" + GameText.LocalizeLiteral(definition.description); }
        if (NexusBaseRules.IsAnnex(building.type)) line += "\n" + SettlementText.Get(NexusBaseRules.AnnexConnected(save, building) ? "settlement.validPosition" : "settlement.complexDisconnected");
        baseContextDetails.text = line;
        if (IsSettlementBuilding(save, building)) baseContextOpen.GetComponentInChildren<UnityEngine.UI.Text>().text = SettlementText.Get("settlement.title");
    }
    public void OpenSettlementManagement()
    {
        if (!RequireTutorialAction("Facilities")) return;
        var save = GameSaveService.Current;
        if (!SettlementRules.Enabled(save)) { OnBaseFeedback(SettlementText.Get("settlement.legacyFixture")); return; }
        CloseBasePopups();
        if (settlementView == null) settlementView = SettlementManagementView.Create(title.transform.parent, font);
        settlementView.Show(save, nexusWorldView?.SelectedBuilding, value => nexusWorldView?.FocusSettlementSection(value), () =>
        { Show(NexusPage.Mission); OpenReplayLibrary(); }, () => { ui.inventory.NotifyProgressChanged(); nexusWorldView?.RefreshBase(save, ui.inventory.GetLivingHeroes()); });
    }
}
