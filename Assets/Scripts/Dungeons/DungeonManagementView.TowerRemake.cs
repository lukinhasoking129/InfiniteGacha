using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class DungeonManagementView
{
    TowerChoicePopup selector;readonly float[] tabScroll={1,1,1,1,1};int lastTab=-1;
    TowerChoicePopup Selector
    {
        get {if(selector==null){selector=gameObject.AddComponent<TowerChoicePopup>();selector.Initialize(GetComponentInParent<Canvas>().rootCanvas,font);}return selector;}
    }
    Button DirectButton(Transform parent,string id,string caption,Action action)
    {var result=Button(parent,id,"change",action);result.GetComponentInChildren<Text>().text=caption;return result;}
    void ChooseTeam()
    {
        Selector.Open(TowerMissionView.T("chooseTeam"));
        for(int i=0;i<PartyManager.TeamCount;i++){int index=i;Selector.Choice("Team"+i,TeamPreparationProjection.TeamName(save,i)+" · "+
            TowerPresentationProjection.Members(save,i).Count+"/5",()=>{team=index;Refresh();},!DungeonActivityRules.TeamReserved(save,i));}
    }
    void ChooseRegion()
    {
        Selector.Open(TowerMissionView.T("chooseRegion"));
        for(int floor=10;floor<=save.highestTowerFloor;floor+=10){int selected=floor;Selector.Choice("Region"+floor,
            DungeonText.Format("region",GameText.Arg("floor",floor),GameText.Arg("from",floor-9)),()=>{milestone=selected;Refresh();});}
    }
    void ChooseFocus()
    {Selector.Open(TowerMissionView.T("chooseFocus"));for(int i=0;i<5;i++){int selected=i;Selector.Choice("Focus"+i,DungeonText.Get("focus"+i),()=>{focus=selected;RefreshPlanLabel("ExplorationOrder",DungeonText.Get("focus"+focus));});}}
    void ChooseMaterial()
    {Selector.Open(TowerMissionView.T("chooseMaterial"));var kinds=DungeonContent.Data.dailyMaterials;for(int i=0;i<kinds.Length;i++){int selected=i;Selector.Choice("Material"+i,RankedMaterialRules.MaterialLabel((RankedMaterialKind)kinds[i]),()=>{material=selected;RefreshPlanLabel("RequestedMaterial",RankedMaterialRules.MaterialLabel((RankedMaterialKind)kinds[material]));});}}
    void ChooseReport()
    {
        Selector.Open(TowerMissionView.T("chooseReport"));var reports=save.dungeons.reports;
        for(int i=0;i<reports.Count;i++){int selected=i;var r=reports[reports.Count-1-i];Selector.Choice("Report"+i,r.teamName+" · "+r.milestone+" · "+r.minutes+" min",()=>{reportIndex=selected;tabScroll[3]=1;lastTab=-1;Refresh();});}
    }
    void RefreshWallet(Transform row,string id)
    {var hero=TeamPreparationProjection.Find(save,id);var label=row.Find("Description")?.GetComponent<Text>();if(label!=null)label.text=(hero?.displayName??id)+" · "+wallets[id]+" "+DungeonText.Get("gold");RefreshBudgetTotal();}
    string PlanStamp()=>team+"|"+milestone+"|"+minutes+"|"+focus+"|"+material+"|"+save.gold+"|"+save.highestTowerFloor+"|"+JsonUtility.ToJson(save.dungeons)+"|"+
        (team<save.partyPresets.Count?JsonUtility.ToJson(save.partyPresets[team]):"")+"|"+JsonUtility.ToJson(save.activeMission)+"|"+
        JsonUtility.ToJson(save.ftue)+"|"+string.Join(";",System.Linq.Enumerable.Select(save.heroes,h=>JsonUtility.ToJson(h)))+"|"+string.Join(";",System.Linq.Enumerable.Select(wallets,p=>p.Key+":"+p.Value));
    void ConfirmPlan(Action command)
    {
        string stamp=PlanStamp();string text=TeamPreparationProjection.TeamName(save,team)+"\n"+
            (tab==2?DungeonText.Get("farmHint"):DungeonText.Format("duration",GameText.Arg("minutes",minutes),
                GameText.Arg("max",ExplorationDelegationRules.MaxMinutes(save,milestone)),GameText.Arg("facts",ExplorationDelegationRules.KnownFacts(save,milestone)))+"\n"+DungeonText.Get("focus"+focus));
        if(tab==1)
        {
            long total=0;
            foreach(var id in save.partyPresets[team].heroIds){int budget=wallets.ContainsKey(id)?wallets[id]:0;total+=budget;text+="\n"+(TeamPreparationProjection.Find(save,id)?.displayName??id)+": "+budget+" "+DungeonText.Get("gold");}
            text+="\n"+TowerMissionView.T("travelTotal",GameText.Arg("total",total));
        }
        Selector.Confirm(TowerMissionView.T("reviewEntry"),text,TowerMissionView.T("confirmEntry"),()=>
            GameSaveService.WriteProtected||save!=GameSaveService.Current||stamp!=PlanStamp()?TowerMissionView.T("stateChanged"):"",command,message=>feedback.text=message);
    }
    void ConfirmGathering(bool weekly)
    {
        int index=save.activePartyIndex;int rotation=TowerPresentationProjection.DungeonRotation(save,weekly);string stamp=TowerPresentationProjection.EntryStamp(save,TowerRules.SelectedFloor(save));
        Selector.Confirm(DungeonText.Get(weekly?"weeklyName":"dailyName"),TeamPreparationProjection.TeamName(save,index)+"\n"+DungeonText.Get("gatherHint"),
            DungeonText.Get("enter"),()=>GameSaveService.WriteProtected||save!=GameSaveService.Current||save.activeMission!=null||index!=save.activePartyIndex||rotation!=TowerPresentationProjection.DungeonRotation(save,weekly)||
                stamp!=TowerPresentationProjection.EntryStamp(save,TowerRules.SelectedFloor(save))||!FeatureAvailabilityRules.For(save,weekly?GatedFeature.Weekly:GatedFeature.Daily).available?
                TowerMissionView.T("stateChanged"):"",()=>{Hide();enter?.Invoke(weekly);},message=>feedback.text=message);
    }
    void OnDisable()=>selector?.Close();
}
