using UnityEngine;

public sealed partial class NexusNavigationUI
{
    DungeonManagementView dungeonManagement;
    void AddDungeonActivityRow()
    {
        var row=Row(routeRows,"DungeonActivities");
        Label(row,"Name",DungeonText.Get("title"),.025f,.52f,.65f,.95f,14);
        Label(row,"Hint",DungeonText.Get("openHint"),.025f,.05f,.65f,.48f,10);
        var entry=Button(row,"OpenDungeons",DungeonText.Get("open"),.7f,.12f,.975f,.9f,OpenDungeonActivities);
        FeatureAvailabilityUI.Apply(entry,DungeonText.Get("open"),FeatureAvailabilityRules.For(GameSaveService.Current,GatedFeature.Daily));
    }
    public void OpenDungeonActivities()
    {OpenDungeonActivityPage(-1);}
    public void OpenDungeonActivityPage(int page)
    {
        if (!RequireTutorialPage(NexusPage.Mission)) return;
        var access=FeatureAvailabilityRules.For(GameSaveService.Current,GatedFeature.Daily);
        if(!access.available){if(towerView!=null)towerView.SetStatus(access.Caption(DungeonText.Get("open")));else missionStatus.text=access.Caption(DungeonText.Get("open"));return;}
        if(dungeonManagement==null)dungeonManagement=DungeonManagementView.Create(ui.gemsText.GetComponentInParent<Canvas>().transform,ui.gemsText.font);
        dungeonManagement.Show(GameSaveService.Current,()=>{ui.currency?.RefreshFromSave();RefreshMission();},weekly=>{
            if(weekly)
            {
                bool started=DungeonActivityRules.Start(GameSaveService.Current,true,DungeonActivityRules.Clock,out string message);
                ui.Expedition.SetMessage(message);
                if(started)
                {GameSaveService.Save();ui.Expedition.StartOrResume();}
            }
            else ui.Expedition.StartDailyDungeon();
            RefreshMission();
        });
        if(page>=0)dungeonManagement.SelectPage(page);
    }
    public void RefreshDungeonProgress()
    {
        // Credits are not a roster edit: do not rebuild the Nexus or close overlays.
        if(CurrentPage==NexusPage.Nexus)RefreshNexusResourceLine();
        if(CurrentPage==NexusPage.Heroes)RefreshHeroes();
        if(CurrentPage==NexusPage.Preparation)RefreshPreparation();
        if(CurrentPage==NexusPage.Equipment)RefreshEquipmentInventory();
        if(CurrentPage==NexusPage.Mission && towerView!=null)towerView.RefreshData();
    }
}
