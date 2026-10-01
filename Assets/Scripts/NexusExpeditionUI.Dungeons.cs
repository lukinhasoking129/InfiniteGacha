using UnityEngine;

public sealed partial class NexusNavigationUI
{
    DungeonManagementView dungeonManagement;
    void AddDungeonActivityRow()
    {
        var row=Row(routeRows,"DungeonActivities");
        Label(row,"Name",DungeonText.Get("title"),.025f,.52f,.65f,.95f,14);
        Label(row,"Hint",DungeonText.Get("openHint"),.025f,.05f,.65f,.48f,10);
        Button(row,"OpenDungeons",DungeonText.Get("open"),.7f,.12f,.975f,.9f,OpenDungeonActivities);
    }
    public void OpenDungeonActivities()
    {
        if (!RequireTutorialPage(NexusPage.Mission)) return;
        if(dungeonManagement==null)dungeonManagement=DungeonManagementView.Create(ui.gemsText.GetComponentInParent<Canvas>().transform,ui.gemsText.font);
        dungeonManagement.Show(GameSaveService.Current,RefreshMission,weekly=>{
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
    }
}
