using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    GameObject staffingPanel;
    RectTransform staffingRows;
    ScrollRect staffingScroll;
    Text staffingTitle, staffingStatus;
    Button baseContextStaff;
    string staffingBuildingId;
    WorkshopDepartment staffingDepartment;
    Button staffingDepartmentButton;

    void BuildStaffingUI(Transform parent)
    {
        RectTransform panel = Rect("FacilityStaffing", parent, 0.12f, 0.10f, 0.88f, 0.90f);
        staffingPanel = panel.gameObject;
        panel.gameObject.AddComponent<Image>().color = new Color(0.012f, 0.026f, 0.048f, 0.99f);
        Outline outline = panel.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.24f, 0.78f, 0.92f, 0.9f);
        outline.effectDistance = new Vector2(3f, -3f);
        staffingTitle = Label(panel, "Title", "EQUIPE DE TRABALHO", 0.04f, 0.89f, 0.52f, 0.98f, 20);
        staffingTitle.fontStyle = FontStyle.Bold;
        staffingDepartmentButton = Button(panel, "Department", "EQUIPE GERAL", 0.54f, 0.90f, 0.76f, 0.975f, CycleStaffingDepartment);
        Button(panel, "Close", "FECHAR", 0.78f, 0.90f, 0.96f, 0.975f, CloseStaffing);
        staffingStatus = Label(panel, "Status", "", 0.04f, 0.80f, 0.96f, 0.89f, 13, TextAnchor.MiddleCenter);
        staffingRows = null;
        staffingScroll = RowsScroll(panel, "Workers", 0.035f, 0.05f, 0.965f, 0.79f, out staffingRows);
        staffingPanel.SetActive(false);
    }

    void OpenStaffing()
    {
        if (!RequireTutorialAction("Facilities")) return;
        NexusBuildingState building = nexusWorldView == null ? null : nexusWorldView.SelectedBuilding;
        if (building == null) { OnBaseFeedback("Selecione uma instalação."); return; }
        if (!NexusStaffingRules.UnlockedFor(GameSaveService.Current, building))
        { OnBaseFeedback("Funda Arsenal + Forja + Carpintaria + Reforço para desbloquear equipes de trabalho."); return; }
        staffingBuildingId = building.instanceId;
        staffingDepartment = building.type == NexusBuildingType.EquipmentWorkshop ? WorkshopDepartment.Blacksmithing : WorkshopDepartment.General;
        staffingPanel.SetActive(true);
        staffingPanel.transform.SetAsLastSibling();
        RefreshStaffing();
    }

    void CloseStaffing()
    {
        staffingPanel.SetActive(false);
        NexusBuildingState building = NexusBaseRules.Find(GameSaveService.Current, staffingBuildingId);
        staffingBuildingId = null;
        if (building != null) RefreshBaseContext(building);
    }

    void RefreshStaffing()
    {
        if (staffingRows == null) return;
        GameSaveData save = GameSaveService.Current;
        NexusBuildingState building = NexusBaseRules.Find(save, staffingBuildingId);
        if (building == null) { CloseStaffing(); return; }
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        staffingTitle.text = "EQUIPE • " + (definition == null ? building.type.ToString() : definition.name).ToUpperInvariant();
        bool workshop = building.type == NexusBuildingType.EquipmentWorkshop;
        staffingDepartmentButton.gameObject.SetActive(workshop);
        staffingDepartmentButton.GetComponentInChildren<Text>().text = NexusStaffingRules.DepartmentName(staffingDepartment).ToUpperInvariant();
        NexusStaffDepartmentState department = NexusStaffingRules.Department(building, staffingDepartment, true);
        staffingStatus.text = NexusStaffingRules.Status(save, building, staffingDepartment) +
            "\nTrabalhar não remove o herói de equipes ou missões. Recomendações evitam interromper treino e aproveitam aptidões compatíveis.";
        ClearRows(staffingRows);
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null || !hero.isAlive) continue;
            RectTransform row = Row(staffingRows, "Worker_" + hero.instanceId);
            bool chief = department.chiefWorkerId == hero.instanceId;
            bool assistant = department.assistantWorkerIds != null && department.assistantWorkerIds.Contains(hero.instanceId);
            Label(row, "Name", hero.displayName + (hero.isCombatant ? " • VOCAÇÃO DE COMBATE" : " • OFÍCIO CIVIL"), 0.025f, 0.50f, 0.53f, 0.95f, 14);
            Label(row, "Trade", hero.profession + " • " + HeroIdentityRules.AptitudesText(hero) + "\n" +
                NexusResearchRules.StaffingRecommendation(save, building, hero), 0.025f, 0.05f, 0.53f, 0.50f, 11);
            Button chiefButton = Button(row, "Chief", chief ? "REMOVER CHEFE" : "CHEFE", 0.55f, 0.18f, 0.75f, 0.82f,
                () => ChangeStaff(hero.instanceId, true, chief));
            Button assistantButton = Button(row, "Assistant", assistant ? "REMOVER" : "ASSISTENTE", 0.77f, 0.18f, 0.975f, 0.82f,
                () => ChangeStaff(hero.instanceId, false, assistant));
            if (assistant && !chief) chiefButton.interactable = true;
            if (chief) assistantButton.interactable = false;
        }
        RebuildRows(staffingRows, staffingScroll);
    }

    void ChangeStaff(string heroId, bool chief, bool alreadyAssigned)
    {
        string message;
        bool changed = alreadyAssigned ? NexusStaffingRules.TryUnassign(GameSaveService.Current, staffingBuildingId, heroId, staffingDepartment, out message) :
            chief ? NexusStaffingRules.TryAssignChief(GameSaveService.Current, staffingBuildingId, heroId, staffingDepartment, out message) :
            NexusStaffingRules.TryAssignAssistant(GameSaveService.Current, staffingBuildingId, heroId, staffingDepartment, out message);
        if (changed)
        {
            GameSaveService.Save();
            ui.inventory.NotifyProgressChanged();
        }
        staffingStatus.text = message;
        RefreshStaffing();
    }

    void CycleStaffingDepartment()
    {
        NexusBuildingState building = NexusBaseRules.Find(GameSaveService.Current, staffingBuildingId);
        if (building == null || building.type != NexusBuildingType.EquipmentWorkshop) return;
        int value = (int)staffingDepartment + 1;
        if (value > (int)WorkshopDepartment.Armory) value = (int)WorkshopDepartment.Blacksmithing;
        if (value == (int)WorkshopDepartment.General) value = (int)WorkshopDepartment.Blacksmithing;
        staffingDepartment = (WorkshopDepartment)value;
        RefreshStaffing();
    }
}
