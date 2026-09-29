using UnityEngine;

public sealed partial class NexusNavigationUI
{
    ProgressionManagementView progressionManagement;
    void BuildProgressionUI(Transform parent) => progressionManagement=ProgressionManagementView.Create(parent,baseContextTitle.font);
    bool OpenProgressionBuilding(NexusBuildingState building)
    {
        if(!HeroProgressionRules.Enabled(GameSaveService.Current) || building==null)return false;
        ProgressionViewMode mode;
        if(building.type==NexusBuildingType.AdvancementHall)mode=ProgressionViewMode.Advance;
        else if(building.type==NexusBuildingType.ConversionChamber)mode=ProgressionViewMode.Conversion;
        else if(building.type==NexusBuildingType.TrainingGround)mode=ProgressionViewMode.Training;
        else return false;
        CloseBasePopups();
        progressionManagement.Show(GameSaveService.Current,mode,selectedBaseHero??NexusHero(),()=>
        {ui.inventory.NotifyProgressChanged();nexusWorldView?.RefreshResidents(ui.inventory.GetLivingHeroes());});return true;
    }
}
