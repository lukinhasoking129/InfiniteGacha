using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    TowerMissionView towerView;
    public TowerMissionView TowerView => towerView;
    bool BuildModernTower(Transform canvas)
    {
        var root=RosterUiElements.Rect("MissionPanel",canvas);RosterUiElements.Stretch(root);
        root.anchorMin=new Vector2(.018f,.025f);root.anchorMax=new Vector2(.982f,.805f);
        NexusPageRegion.Bind(root);
        missionPanel=root.gameObject;towerView=root.gameObject.AddComponent<TowerMissionView>();
        towerView.Initialize(canvas.GetComponent<Canvas>(),font,RequestTowerEntry,
            ()=>OpenTowerTeamPage(true),()=>OpenTowerTeamPage(false),
            OpenDungeonActivities,RequestDailyContract,OpenReplayLibrary,
            ()=>ui.GetComponent<FtueController>()?.ConfirmPrologueReplay(),()=>{ui.Expedition.AbandonFromMap();RefreshMission();},
            id=>{ui.Expedition.ChooseRoom(id);RefreshMission();},option=>{ui.Expedition.ResolveRoomChoice(option);RefreshMission();},
            index=>SetTowerGroup(index,false),index=>SetTowerGroup(index,true),
            ()=>{ui.Expedition.StartDailyDungeon();RefreshMission();},floor=>{ui.Expedition.StartExplorationDungeon(floor);RefreshMission();},AcceptTowerRequest);
        towerView.OpenActivity=OpenDungeonActivityPage;
        missionStatus=towerView.Status;BuildReplayLibrary(canvas);return true;
    }
    void OpenTowerTeamPage(bool preparation)
    {
        int floor=towerView.SelectedFloor;var s=GameSaveService.Current;
        bool known=TowerPresentationProjection.Visibility(s,floor)!=TowerFloorVisibility.Locked;
        if(known&&s.activeMission==null&&!GameSaveService.WriteProtected){s.selectedTowerFloor=floor;GameSaveService.Save();}
        Show(preparation?NexusPage.Preparation:NexusPage.Party);
        (preparation?preparationView:teamsView)?.SetActivityContext(known?TowerMissionView.T("floor",GameText.Arg("floor",floor)):null);
    }
    void SetTowerGroup(int index,bool third)
    {
        var s=GameSaveService.Current;
        if(s.activeMission!=null||GameSaveService.WriteProtected||index<0||index>=PartyManager.TeamCount||index==s.activePartyIndex)return;
        if(third){if(index==s.specialMissionSecondaryPartyIndex)return;s.specialMissionThirdPartyIndex=index;}
        else {if(towerView.SelectedFloor==20&&index==s.specialMissionThirdPartyIndex)return;s.specialMissionSecondaryPartyIndex=index;}
        GameSaveService.Save();RefreshMission();
    }
    void RequestTowerEntry()
    {
        var s=GameSaveService.Current;
        if(!RequireTutorialPage(NexusPage.Mission)||GameSaveService.WriteProtected)return;
        if(s.activeMission!=null){ui.Expedition.StartOrResume();RefreshMission();return;}
        int floor=towerView.SelectedFloor;string block=TowerPresentationProjection.EntryBlock(s,floor);
        if(!string.IsNullOrEmpty(block)){towerView.SetStatus(block);return;}
        string stamp=TowerPresentationProjection.EntryStamp(s,floor);
        string detail=!s.tutorialCompleted?GameText.LocalizeLiteral(TutorialRules.Briefing(TowerPresentationProjection.Detached(s))):
            TowerMissionView.T("entryReview",GameText.Arg("floor",floor),GameText.Arg("team",TeamPreparationProjection.TeamName(s,s.activePartyIndex)))+"\n"+
            TowerPresentationProjection.Rewards(s,floor)+"\n"+TowerMissionView.T(TowerRules.IsSpecialMissionFloor(s,floor)?"specialRisk":"mortalRisk")+
            (TowerChallengeRules.NeedsStone(s,floor)?"\n"+TowerMissionView.T("stoneCost",GameText.Arg("count",s.towerChallenges.regenerationStones)):"");
        towerView.Popup.Confirm(TowerMissionView.T("reviewEntry"),detail,TowerMissionView.T("confirmEntry"),()=>
        {
            var current=GameSaveService.Current;
            if(GameSaveService.WriteProtected || current!=s || towerView.SelectedFloor!=floor || TowerPresentationProjection.EntryStamp(current,floor)!=stamp)
                return TowerMissionView.T("stateChanged");
            return TowerPresentationProjection.EntryBlock(current,floor);
        },()=>{s.selectedTowerFloor=floor;ui.Expedition.StartOrResume();RefreshMission();},towerView.SetStatus);
    }
    void RequestDailyContract()
    {
        var s=GameSaveService.Current;int team=s.activePartyIndex;int floor=TowerRules.SelectedFloor(s);
        string stamp=TowerPresentationProjection.EntryStamp(s,floor);
        towerView.Popup.Confirm(TowerMissionView.T("dailyReview"),TowerMissionView.T("dailyRisk",GameText.Arg("team",TeamPreparationProjection.TeamName(s,team))),
            TowerMissionView.T("confirmEntry"),()=>GameSaveService.WriteProtected||s!=GameSaveService.Current||s.activeMission!=null||
                stamp!=TowerPresentationProjection.EntryStamp(s,floor)||!DailyMissionRules.Available(s)||DailyMissionRules.CompletedToday(s)?
                TowerMissionView.T("stateChanged"):"",()=>{ui.Expedition.StartDailyMission();RefreshMission();},towerView.SetStatus);
    }
    void AcceptTowerRequest(int index)
    {
        var s=GameSaveService.Current;if(s.activeMission!=null || GameSaveService.WriteProtected)return;
        if(!TowerChallengeCampaign.FulfillRequest(s,index,out string replayId))return;
        GameSaveService.Save();if(replayId!=null)ui.Expedition.StartReplay(replayId);else RefreshMission();
    }
}
