using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Opaque, safe-area, touch-first job planner and persisted return report. No unseen mission camera.
public sealed partial class DungeonManagementView : MonoBehaviour
{
    GameSaveData save;Action refresh;Action<bool> enter;int tab,team,milestone,minutes=5,focus,material,reportIndex;
    readonly Dictionary<string,int> wallets=new Dictionary<string,int>();
    public static DungeonManagementView ActiveView {get;private set;}
    public static DungeonManagementView Create(Transform parent,Font font)
    {
        var go=new GameObject("DungeonManagement",typeof(RectTransform));go.transform.SetParent(parent,false);go.layer=parent.gameObject.layer;
        var v=go.AddComponent<DungeonManagementView>();v.font=font;v.Build();go.SetActive(false);return v;
    }
    public void Show(GameSaveData s,Action callback,Action<bool> start)
    {if(save!=s){ResetPages();team=s.activePartyIndex;milestone=Math.Max(10,s.highestTowerFloor/10*10);tab=0;wallets.Clear();}save=s;refresh=callback;enter=start;
        UiPopupLayer.Show(gameObject);ActiveView=this;GameText.Changed-=Refresh;GameText.Changed+=Refresh;PlayerAccessibility.Changed-=Refresh;PlayerAccessibility.Changed+=Refresh;Refresh();}
    public void Hide(){selector?.Close();GameText.Changed-=Refresh;PlayerAccessibility.Changed-=Refresh;gameObject.SetActive(false);if(ActiveView==this)ActiveView=null;}
    public void Resume(){UiPopupLayer.Show(gameObject);ActiveView=this;GameText.Changed-=Refresh;GameText.Changed+=Refresh;PlayerAccessibility.Changed-=Refresh;PlayerAccessibility.Changed+=Refresh;Refresh();}
    void OnDestroy(){GameText.Changed-=Refresh;PlayerAccessibility.Changed-=Refresh;if(ActiveView==this)ActiveView=null;}
    void Commit(bool success,string message){if(success){GameSaveService.Save();refresh?.Invoke();}Refresh();feedback.text=message;}
    public void Refresh()
    {
        if(save==null||!gameObject.activeInHierarchy)return;
        if(lastTab>=0)tabScroll[lastTab]=pageScroll.verticalNormalizedPosition;
        SelectPageRoot();
        title.text=DungeonText.Get("title");feedback.text="";
        title.fontSize=Mathf.RoundToInt(26*PlayerAccessibility.FontPercent/100f);feedback.fontSize=Mathf.RoundToInt(22*PlayerAccessibility.FontPercent/100f);
        RefreshFixedTabs();
        if(PageNeedsBuild())
        {
            foreach(Transform child in rows){child.gameObject.SetActive(false);Destroy(child.gameObject);}
            if(tab==0||tab==4)Gather();else if(tab==1)Explore();else if(tab==2)Farm();else Report();
        }
        Canvas.ForceUpdateCanvases();LayoutRebuilder.ForceRebuildLayoutImmediate(rowHost);
        pageScroll.verticalNormalizedPosition=tabScroll[tab];lastTab=tab;
    }
    void Teams()
    {
        var row=Row("TeamChoice",84);
        Description(row,TeamPreparationProjection.TeamName(save,team)+" • "+save.partyPresets[team].heroIds.Count+" / 5");
        DirectButton(row,"ChooseDungeonTeam",TowerMissionView.T("chooseTeam"),ChooseTeam);
    }
    void Gather()
    {
        PreparationShortcut(save.activePartyIndex);
        TextRow(DungeonText.Get("gatherHint"),80);
        for(int i=0;i<2;i++)
        {
            if(i!=(tab==4?1:0))continue;
            bool weekly=i==1;int key=TowerPresentationProjection.DungeonRotation(save,weekly);
            var rotation=DungeonActivityRules.RotationSave(save,weekly,key);
            string name=DungeonText.Get(weekly?"weeklyName":"dailyName");
            TextRow(name+" • "+DailyDungeonRules.DungeonName(DailyDungeonRules.TypeForDay(rotation))+"\n"+
                RankedMaterialRules.MaterialLabel(DungeonActivityRules.Material(save,weekly,key)),96);
            var row=Row(weekly?"WeeklyEntry":"DailyEntry",84);
            var bucket=save.dungeons.gemBuckets.Find(b=>b.weekly==weekly&&b.key==key);
            Description(row,DungeonText.Format("gemBudget",GameText.Arg("cap",(weekly?DungeonContent.Data.weeklyGemCap:DungeonContent.Data.dailyGemCap)-(bucket?.paid??0))));
            var button=Button(row,weekly?"EnterWeekly":"EnterDaily","enter",()=>ConfirmGathering(weekly));
            ApplyPlannerGate(button,DungeonText.Get("enter"),FeatureAvailabilityRules.For(save,weekly?GatedFeature.Weekly:GatedFeature.Daily),
                save.activeMission==null && !DungeonActivityRules.TeamReserved(save,save.activePartyIndex));
        }
    }
    void Explore()
    {
        TextRow(DungeonText.Get("exploreHint"),96);Teams();
        var region=Row("ExplorationRegion",84);
        Description(region,DungeonText.Format("region",GameText.Arg("floor",milestone),GameText.Arg("from",milestone-9)));
        DirectButton(region,"ChooseRegion",TowerMissionView.T("chooseRegion"),ChooseRegion);
        var time=Row("ExplorationTime",84);int max=ExplorationDelegationRules.MaxMinutes(save,milestone);minutes=Math.Min(minutes,max);
        Button(time,"LessTravelTime","minus",()=>{minutes=Math.Max(5,minutes-5);RefreshDuration();});
        Description(time,DungeonText.Format("duration",GameText.Arg("minutes",minutes),GameText.Arg("max",max),GameText.Arg("facts",ExplorationDelegationRules.KnownFacts(save,milestone))));
        Button(time,"MoreTravelTime","plus",()=>{minutes=Math.Min(max,minutes+5);RefreshDuration();});
        var order=Row("ExplorationOrder",84);Description(order,DungeonText.Get("focus"+focus));
        DirectButton(order,"ChangeExplorationFocus",TowerMissionView.T("chooseFocus"),ChooseFocus);
        var item=Row("RequestedMaterial",84);var kinds=DungeonContent.Data.dailyMaterials;Description(item,RankedMaterialRules.MaterialLabel((RankedMaterialKind)kinds[material]));
        DirectButton(item,"ChangeRequestedMaterial",TowerMissionView.T("chooseMaterial"),ChooseMaterial);
        foreach(string id in save.partyPresets[team].heroIds)
        {
            var h=save.heroes.Find(x=>x!=null&&x.instanceId==id);if(h==null)continue;
            if(!wallets.ContainsKey(id))wallets[id]=0;
            var row=Row("Wallet-"+id,84);Description(row,h.displayName+" • "+wallets[id]+" "+DungeonText.Get("gold"));
            Button(row,"LessBudget-"+id,"minus",()=>{wallets[id]=Math.Max(0,wallets[id]-100);RefreshWallet(row,id);});
            Button(row,"MoreBudget-"+id,"plus",()=>{wallets[id]=Math.Min(DungeonContent.Data.maxBudgetPerHero,wallets[id]+100);RefreshWallet(row,id);});
        }
        var send=Button(Row("SendTravel",84),"StartDelegatedExploration","send",()=>ConfirmPlan(()=>{
            var budgets=new List<HeroTravelBudget>();foreach(string id in save.partyPresets[team].heroIds)budgets.Add(new HeroTravelBudget {heroId=id,gold=wallets[id]});
            Commit(ExplorationDelegationRules.Start(save,milestone,team,minutes,(ExplorationFocus)focus,(RankedMaterialKind)kinds[material],budgets,DungeonActivityRules.Clock,out string m),m);
        }));
        ApplyPlannerGate(send,DungeonText.Get("send"),FeatureAvailabilityRules.For(save,GatedFeature.Exploration),
            ExplorationDungeonRules.IsUnlocked(save,milestone)&&!ExplorationDungeonRules.IsCompleted(save,milestone)&&!DungeonActivityRules.TeamReserved(save,team)&&!save.dungeons.assignments.Exists(j=>j.milestone==milestone));
        foreach(var job in save.dungeons.assignments)TextRow(DungeonText.Format("travelling",GameText.Arg("team",job.teamName),GameText.Arg("minutes",Math.Max(0,(job.endsTicks-TowerPresentationProjection.DungeonNow(save))/TimeSpan.TicksPerMinute))),70);
        BuildBudgetTotal();
    }
    void Farm()
    {
        PreparationShortcut(team);
        TextRow(DungeonText.Get("farmHint"),100);Teams();var farm=save.dungeons.farm;
        farmProgress=Label("FarmProgress",rows,120);RefreshFarmProgress();
        var row=Row("FarmCommands",84);
        var start=Button(row,"StartDailyFarm","startFarm",()=>ConfirmPlan(()=>Commit(DailyFarmRules.Start(save,team,DungeonActivityRules.Clock,out string m),m)));
        ApplyPlannerGate(start,DungeonText.Get("startFarm"),FeatureAvailabilityRules.For(save,GatedFeature.Farm),farm?.active!=true && save.partyPresets[team].heroIds.Count>0 && !DungeonActivityRules.TeamReserved(save,team));
        Button(row,"StopDailyFarm","stopFarm",()=>Commit(DailyFarmRules.Stop(save,DungeonActivityRules.Clock,out string m),m)).interactable=farm?.active==true;
    }
    Text farmProgress;
    float nextFarmDisplay;
    void Update()
    {
        if(UnityEngine.Time.unscaledTime<nextFarmDisplay)return;
        nextFarmDisplay=UnityEngine.Time.unscaledTime+1;RefreshFarmProgress();
    }
    public void RefreshFarmProgress()
    {
        if(tab!=2 || farmProgress==null || save==null || !gameObject.activeInHierarchy)return;
        var farm=save.dungeons.farm;
        if(farm==null){farmProgress.text=DungeonText.Get("farmHint");return;}
        long remaining=Math.Max(0,farm.nextTicks-TowerPresentationProjection.DungeonNow(save));
        farmProgress.text=DungeonText.Format("farmSummary",GameText.Arg("cycles",farm.cycles),GameText.Arg("materials",farm.materialsDelivered),GameText.Arg("gems",farm.gemsEarned))+"\n"+
            GameText.Get(farm.active?"access84.farmProgress":"access84.farmStoppedProgress",GameText.Arg("state",GameText.Get(farm.active?"access84.active":"access84.stopped")),
                GameText.Arg("minutes",(remaining+TimeSpan.TicksPerMinute-1)/TimeSpan.TicksPerMinute),GameText.Arg("xp",DungeonContent.Data.farmExperiencePerHero));
        if(farm.active)farmProgress.text=TeamPreparationProjection.TeamName(save,farm.teamIndex)+"\n"+farmProgress.text;
        var start=rows.Find("FarmCommands/StartDailyFarm")?.GetComponent<UnityEngine.UI.Button>();
        ApplyPlannerGate(start,DungeonText.Get("startFarm"),FeatureAvailabilityRules.For(save,GatedFeature.Farm),!farm.active && save.partyPresets[team].heroIds.Count>0 && !DungeonActivityRules.TeamReserved(save,team));
        var stop=rows.Find("FarmCommands/StopDailyFarm")?.GetComponent<UnityEngine.UI.Button>();
        if(stop!=null)stop.interactable=farm.active;
    }
    void Report()
    {
        var reports=save.dungeons.reports;if(reports.Count==0){TextRow(DungeonText.Get("noReports"));return;}
        reportIndex=Mathf.Clamp(reportIndex,0,reports.Count-1);var r=reports[reports.Count-1-reportIndex];
        var nav=Row("ReportNavigation",84);
        Description(nav,r.teamName+" • "+r.milestone);
        DirectButton(nav,"ChooseReport",TowerMissionView.T("chooseReport"),ChooseReport);
        TextRow(DungeonText.Format("reportSummary",GameText.Arg("minutes",r.minutes),GameText.Arg("focus",DungeonText.Get("focus"+(int)r.focus))),80);
        BuildCompactReport(r);
    }
}
