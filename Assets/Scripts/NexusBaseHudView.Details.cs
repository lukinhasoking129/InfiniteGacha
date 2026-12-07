using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusBaseHudView
{
    bool activityDetailOpen;
    readonly List<Text> activityRows = new List<Text>();
    void BeginDetail(string title)
    {
        CloseDetail(); menu.SetActive(false);
        var root = RosterUiElements.Rect("BaseHudDetail", canvas.transform); RosterUiElements.Stretch(root); root.gameObject.AddComponent<SummonUiScope>();
        root.gameObject.AddComponent<Image>().color = new Color(.006f,.012f,.025f,.72f); detail = root.gameObject; UiPopupLayer.Show(detail);
        var safe = RosterUiElements.Rect("Safe", root); RosterUiElements.Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        var card = ui.Stack("BaseHudDetailCard", safe, false, 22); ui.Plate(card); Place(card, new Vector2(GameInput.TouchMode ? .08f : .23f,.09f), new Vector2(GameInput.TouchMode ? .92f : .77f,.91f), Vector2.zero, Vector2.zero);
        var head = ui.Stack("DetailHeader", card, true); ui.RowSize(head);
        var heading = ui.Text("Title", head, title, ui.FontSize+5, true); RosterUiElements.Size(heading.transform,-1,0,1);
        ui.Button("CloseBaseHudDetail", head, T("close"), CloseDetail, 155);
        ui.Scroll("BaseHudDetailScroll", card, out detailRows);
    }
    void CloseDetail()
    {
        if (detail != null) { detail.SetActive(false); Destroy(detail); detail = null; }
        activityRows.Clear(); activityDetailOpen = false;
    }
    void ResourcesDetail()
    {
        BeginDetail(T("resources")); var s = GameSaveService.Current;
        ui.Text("ExactResourceValues", detailRows, T("gold",GameText.Arg("value",s.gold))+"\n"+T("gems",GameText.Arg("value",s.gems)));
        ui.Text("DistinctProgress",detailRows,NexusHudProjection.Progress(s));
        ui.Text("ResidentCapacity",detailRows,T("capacity",GameText.Arg("living",NexusHousingRules.LivingCount(s)),GameText.Arg("capacity",NexusEconomyRules.HeroCapacity(s))));
        ui.Button("BaseMaterialsShortcut",detailRows,T("materials"),()=> {CloseDetail(); owner.NavigationUI.OpenHudMaterials();});
    }
    void GoalsDetail()
    {
        BeginDetail(T("objectives")); var s = GameSaveService.Current;
        ui.Text("TowerGoal",detailRows,ReturnGoals.Special(s)); ui.Text("ConstructionGoal",detailRows,ReturnGoals.Building(s)); ui.Text("AdvanceGoal",detailRows,ReturnGoals.Advance(s));
        ui.Button("BasePrepareChallenge", detailRows, T("prepareChallenge"), () => { CloseDetail(); owner.NavigationUI.Show(NexusPage.Preparation); });
        ui.Button("BaseReturnAgenda",detailRows,GameText.Get("return.open"),()=> {CloseDetail(); ReturnHubUI.Instance?.Open();});
    }
    void ActivityDetail()
    { BeginDetail(T("activitiesTitle")); activityDetailOpen = true; RefreshActivityRows(); }
    void RefreshActivityRows()
    {
        int needed = Mathf.Max(1, activities.Count);
        while (activityRows.Count < needed)
        {
            int index = activityRows.Count;
            var row = ui.Stack("Activity_"+index,detailRows); ui.Plate(row); var text = ui.Text("ActivityStatus",row,""); activityRows.Add(text);
            ui.Button("InspectActivity_"+index,row,T("inspect"),()=>
            {
                if (index >= activities.Count) return; var id = activities[index].buildingId; CloseDetail();
                if (!string.IsNullOrEmpty(id)) InspectBuilding?.Invoke(NexusBaseRules.Find(GameSaveService.Current,id));
                else owner.NavigationUI.Show(NexusPage.Preparation);
            });
        }
        for (int i=0;i<activityRows.Count;i++)
        {
            var text = activityRows[i]; text.transform.parent.gameObject.SetActive(i<needed);
            if (i>=needed)continue;
            text.text = activities.Count == 0 ? T("noActivities") : activities[i].title+"\n"+activities[i].body;
            text.transform.parent.Find("InspectActivity_"+i).gameObject.SetActive(activities.Count>0);
        }
    }
    void Options()
    {
        if(sharedChrome) owner.NavigationUI.SharedNavigation?.CloseModal();
        BeginDetail(T("personalize"));
        if(!sharedChrome)Preference("HudDensity", "expanded",()=>prefs.expanded,()=>prefs.expanded=!prefs.expanded);
        Preference("HudObjectives", "objectives",()=>prefs.showObjectives,()=>prefs.showObjectives=!prefs.showObjectives);
        Preference("HudActivities", "activitiesTitle",()=>prefs.showActivities,()=>prefs.showActivities=!prefs.showActivities);
        Preference("HudLabels", "allLabels",()=>prefs.labelsAll,()=>prefs.labelsAll=!prefs.labelsAll);
        if(!sharedChrome)Preference("HudDockLeft", "dockLeft",()=>prefs.dockLeft,()=>prefs.dockLeft=!prefs.dockLeft);
        if(sharedChrome)ui.Button("SharedNavigationOptions",detailRows,NexusGlobalNavigationView.T("personalize"),()=>{CloseDetail();owner.NavigationUI.SharedNavigation.OpenOptions();});
        else ui.Text("ReorderShortcutsTitle", detailRows,T("shortcutOrder"),ui.FontSize,true);
        string[] keys = {"build","summon","synthesis","heroes","items","shop","prepare","tower"};
        for(int i=0;!sharedChrome && i<8;i++)
        {
            int position=i; var row=ui.Stack("ShortcutOrder_"+i,detailRows,true);ui.RowSize(row);
            var label=ui.Text("ShortcutName",row,T(keys[prefs.shortcuts[i]]));RosterUiElements.Size(label.transform,-1,0,1);
            ui.Button("ShortcutUp_"+i,row,"↑",()=>Reorder(position,-1),ui.Target).interactable=i>0;
            ui.Button("ShortcutDown_"+i,row,"↓",()=>Reorder(position,1),ui.Target).interactable=i<7;
        }
        ui.Button("RestoreBaseHudDefaults",detailRows,T("defaults"),()=> {prefs=new NexusHudPreferences();Persist();Options();});
    }
    void Preference(string name,string key,System.Func<bool> read,System.Action change)
    {
        Button b=null; b=ui.Button(name,detailRows,T(key)+" · "+T(read()?"on":"off"),()=>
        {change();Persist();b.GetComponentInChildren<Text>().text=T(key)+" · "+T(read()?"on":"off");});
    }
    void Reorder(int index,int step)
    {int other=Mathf.Clamp(index+step,0,7),value=prefs.shortcuts[index];prefs.shortcuts[index]=prefs.shortcuts[other];prefs.shortcuts[other]=value;Persist();Options();}
    void Persist() {GameSaveService.Current.nexusHudPreferences=prefs;GameSaveService.Save();Layout();RefreshState();}
}
