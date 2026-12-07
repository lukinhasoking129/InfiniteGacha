using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class TowerMissionView
{
    string auxiliarySignature, dossierSignature, dossierText;
    void RefreshDossier()
    {
        selection.text=T("floor",GameText.Arg("floor",selectedFloor))+" · "+T(TowerPresentationProjection.Visibility(Save,selectedFloor).ToString());
        string block=TowerPresentationProjection.EntryBlock(Save,selectedFloor);
        bool special=TowerRules.IsSpecialMissionFloor(Save,selectedFloor);
        warning.text=block;
        var recoverySave=TowerPresentationProjection.Detached(Save);recoverySave.selectedTowerFloor=selectedFloor;
        string recovery=CampaignRecoveryRules.Hint(recoverySave);if(!string.IsNullOrEmpty(recovery))warning.text+="\n"+recovery;
        if(special)warning.text+=(block.Length>0?"\n":"")+T("specialRisk");
        else warning.text+=(block.Length>0?"\n":"")+T("mortalRisk");
        if(TowerChallengeRules.NeedsStone(Save,selectedFloor))warning.text+="\n"+T("stoneCost",GameText.Arg("count",Save.towerChallenges.regenerationStones));
        rewards.text=TowerPresentationProjection.Rewards(Save,selectedFloor);
        Caption(dossierButton,T(preferences.showDossier?"hideDossier":"showDossier"));known.gameObject.SetActive(false);
        dossierBlocks.gameObject.SetActive(preferences.showDossier);
        if(preferences.showDossier)
        {
            string signature=GameText.Locale+"|"+selectedFloor+"|"+Save.highestTowerFloor+"|"+Save.dungeonDepthResearchLevel+"|"+JsonUtility.ToJson(Save.worldIdentity)+"|"+
                (Save.towerFloorRecords==null?"":string.Join(";",Save.towerFloorRecords.ConvertAll(r=>r==null?"":JsonUtility.ToJson(r))));
            if(signature!=dossierSignature){dossierSignature=signature;dossierText=TowerPresentationProjection.Dossier(Save,selectedFloor);}
            known.text=dossierText;
            RefreshDossierBlocks(dossierText);
        }
        RefreshTeamReview();
        detailContent.Find("TeamActions/ChooseSecondary").gameObject.SetActive(TowerRules.RequiresTwoTeams(selectedFloor) || selectedFloor==20&&TowerChallengeRules.Enabled(Save));
        detailContent.Find("ChooseThird").gameObject.SetActive(selectedFloor==20&&TowerChallengeRules.Enabled(Save));
    }
    void RefreshAuxiliary()
    {
        string signature=tab+"|"+GameText.Locale+"|"+Save.highestTowerFloor+"|"+Save.activePartyIndex+"|"+Save.tutorialCompleted+"|"+TutorialRules.Stage(Save)+"|"+
            JsonUtility.ToJson(Save.activeMission)+"|"+JsonUtility.ToJson(Save.dungeons)+"|"+JsonUtility.ToJson(Save.towerChallenges);
        if(auxiliarySignature==signature && auxiliaryContent.childCount>0)return;auxiliarySignature=signature;
        float position=auxiliaryScroll.verticalNormalizedPosition;
        foreach(Transform child in auxiliaryContent){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        if(tab==2) {Section(T("recordings"),T("recordingHelp"));AddAction("OpenArchive",T("openArchive"),archive,Save.activeMission==null);}
        else if(tab==1)BuildActivities();
        else if(!Save.tutorialCompleted && Save.activeMission==null)
        {
            Section(T("guidedStart"),GameText.LocalizeLiteral(TutorialRules.Briefing(Save)));
            Section(T("nextStep"),GameText.LocalizeLiteral(TutorialRules.Guidance(Save)));
            string reason=TowerPresentationProjection.EntryBlock(Save,selectedFloor);if(!string.IsNullOrEmpty(reason))Section(T("requirement"),reason);
            AddAction("FormTutorialParty",T("teams"),teams);AddAction("ContinueFtue",T("tutorialHelp"),()=>FindObjectOfType<GachaUI>()?.NavigationUI.Show(NexusPage.Nexus));
        }
        else if(Save.activeMission!=null)BuildRoute(Save.activeMission);
        Canvas.ForceUpdateCanvases();LayoutRebuilder.ForceRebuildLayoutImmediate(auxiliaryContent);auxiliaryScroll.verticalNormalizedPosition=position;
    }
    void BuildActivities()
    {
        var access=FeatureAvailabilityRules.For(Save,GatedFeature.Daily);
        bool completed=DailyMissionRules.CompletedToday(Save);
        Section(T("dailyContract"),T(completed?"contractDone":"contractHelp"));
        if(!access.available)Section(T("requirement"),access.requirement);
        var contract=AddAction("StartDailyMission",T(completed?"completed":"acceptContract"),daily,access.available&&!completed&&Save.activeMission==null);
        ApplyActivityGate(contract,T(completed?"completed":"acceptContract"),access,!completed&&Save.activeMission==null);
        if(DungeonActivityRules.Enabled(Save))
        {
            ActivityCard("Gathering",T("gathering"),T("gatheringHelp"),GatedFeature.Daily,0);
            ActivityCard("Weekly",T("Weekly"),T("weeklyHelp"),GatedFeature.Weekly,4);
            ActivityCard("Exploration",T("Exploration"),T("travelHelp"),GatedFeature.Exploration,1);
            ActivityCard("Farm",T("Farm"),T("farmHelp"),GatedFeature.Farm,2);
            ActivityCard("Reports",T("reports"),T("reportHelp"),GatedFeature.Exploration,3);
        }
        else
        {
            Section(T("legacyActivities"),T("legacyHelp"));AddAction("LegacyDaily",T("openDungeons"),legacyDaily,access.available&&Save.activeMission==null);
            foreach(int milestone in ExplorationDungeonRules.AvailableMilestones(Save))
            {int captured=milestone;AddAction("LegacyExploration"+milestone,T("explorationFloor",GameText.Arg("floor",milestone)),()=>legacyExplore?.Invoke(captured),Save.activeMission==null);}
        }
        Section(GameText.Get(PrologueFlowRules.StatusKey(Save)),GameText.Get("prologue77.archive.detail"));
        AddAction("PrologueReplay",GameText.Get("prologue77.replay.action"),prologue,!FtueRules.Active(Save)&&Save.activeMission==null);
        if(Save.towerChallenges?.requests!=null)
        for(int i=0;i<Save.towerChallenges.requests.Count;i++)
        {
            var r=Save.towerChallenges.requests[i];var h=TeamPreparationProjection.Find(Save,r.heroId);if(r.fulfilled||h==null)continue;
            int captured=i;Section(T("heroRequest"),GameText.Get("tower58.request",GameText.Arg("name",h.displayName),
                GameText.Arg("action",GameText.Get(r.watch?"tower58.watch":"tower58.participate")),GameText.Arg("floor",r.floor)));
            AddAction("Request"+i,GameText.Get("tower58.accept"),()=>request?.Invoke(captured),Save.activeMission==null);
        }
    }
    void BuildRoute(MissionRun run)
    {
        Section(T("activeFloor",GameText.Arg("floor",run.floor),GameText.Arg("depth",run.currentDepth)),
            run.objectiveInitialized?GameText.LocalizeLiteral(MissionObjectiveRules.Status(run)+"\n"+MissionObjectiveRules.Briefing(run)):GameText.LocalizeLiteral(TowerRules.MapSummary(run)));
        if(run.awaitingRoomChoice)
        {
            Section(GameText.LocalizeLiteral(TowerRules.RoomName(run.currentRoomType)),T("roomChoiceHelp"));
            for(int i=0;i<2;i++){int option=i;string label=GameText.LocalizeLiteral(TowerRules.ChoiceLabel(run.currentRoomType,option));
                AddAction("RoomChoice"+i,label,()=>popup.Confirm(T("reviewChoice"),label,T("applyChoice"),()=>Save.activeMission!=run||!run.awaitingRoomChoice?T("stateChanged"):"",()=>choice?.Invoke(option),SetStatus));}
        }
        else if(run.choosingRoute)
        {
            var available=TowerRules.AvailableNodes(run);
            BuildKnownRoute(run);
            BuildRouteChoices(run,available);
            if(available.Count==0){Section(T("noRoute"),T("noRouteHelp"));AddAction("RouteDiagnostics",T("diagnostics"),()=>FindObjectOfType<GachaUI>()?.CopyUiDiagnostics());}
        }
        else Section(T(run.phase==MissionPhase.Victory?"victory":run.phase==MissionPhase.Defeat?"defeat":"missionState"),CampaignEventText.Present(Save,run,run.lastEvent));
        Section(T("collected"),T("collectedValues",GameText.Arg("gold",run.goldCollected),GameText.Arg("gems",run.gemsCollected),GameText.Arg("materials",run.materialsCollected)));
        if(DailyDungeonRules.AllowsVoluntaryExit(run))
            AddAction("LeaveGathering",T("leaveAllowed"),()=>popup.Confirm(T("leaveAllowed"),T("leaveDetail"),T("leaveConfirm"),
                ()=>Save.activeMission!=run||!DailyDungeonRules.AllowsVoluntaryExit(run)?T("stateChanged"):"",()=>abandon?.Invoke(),SetStatus));
        else if(run.phase==MissionPhase.Active)Section(T("noWithdrawal"),T("noWithdrawalHelp"));
    }
    void Section(string title,string text)
    {
        var block=ui.Stack("Information",auxiliaryContent,false,10);block.gameObject.AddComponent<Image>().color=new Color(.025f,.042f,.068f,1);
        ui.Text("Heading",block,title,ui.FontSize,true).color=ui.Accent;
        ui.Text("Detail",block,text,ui.FontSize-2).verticalOverflow=VerticalWrapMode.Overflow;
    }
    Button AddAction(string id,string caption,System.Action callback,bool enabled=true)
    {var result=ui.Button(id,auxiliaryContent,caption,()=>callback?.Invoke());result.interactable=enabled;return result;}
    void ApplyActivityGate(Button button,string caption,FeatureAvailability access,bool usable)
    {FeatureAvailabilityUI.Apply(button,caption,access,usable);button.GetComponentInChildren<Text>().resizeTextForBestFit=false;
        if(!access.available)RosterUiElements.Size(button.transform,ui.Target+45);}
    void ShowDecades()
    {popup.Open(T("range"));for(int i=0;i<10;i++){int d=i;popup.Choice("Decade"+i,T("decade",GameText.Arg("from",i*10+1),GameText.Arg("to",i*10+10)),()=>{decade=d;detailMode=false;RefreshData();floorsScroll.verticalNormalizedPosition=1;});}}
    void ShowFloorSearch()
    {
        popup.Open(T("findFloor"));var number=popup.Input("FloorNumber",T("floorNumber"));number.contentType=InputField.ContentType.IntegerNumber;
        popup.Choice("GoToFloor",T("consult"),()=>
        {if(!int.TryParse(number.text,out int floor)||floor<1||floor>TowerRules.MaxFloor){SetStatus(T("invalidFloor"));return;}
            decade=(floor-1)/10;filter=0;SelectFloor(floor);});
    }
    void ShowFilters()
    {popup.Open(T("filter"));string[] keys={"all","cleared","next","special"};for(int i=0;i<keys.Length;i++){int f=i;popup.Choice("Filter"+i,T(keys[i]),()=>{filter=f;RefreshData();});}}
    void ShowFloorTools()
    {popup.Open(T("browse"));popup.Choice("FindFloor",T("findFloor"),ShowFloorSearch);popup.Choice("Filter",T("filter"),ShowFilters);popup.Choice("Range",T("range"),ShowDecades);}
    void ShowTeamChoices(bool third)
    {
        popup.Open(T(third?"third":"secondary"));popup.Message(T("teamChoiceHelp"));
        for(int i=0;i<PartyManager.TeamCount;i++)
        {int index=i;popup.Choice("Team"+i,TeamPreparationProjection.TeamName(Save,i)+" · "+TowerPresentationProjection.Members(Save,i).Count+"/5",
            ()=>{(third?thirdTeam:secondTeam)?.Invoke(index);RefreshData();},Save.activeMission==null&&i!=Save.activePartyIndex&&
                (third?i!=Save.specialMissionSecondaryPartyIndex:selectedFloor!=20||i!=Save.specialMissionThirdPartyIndex));}
    }
    void ShowPreferences()
    {
        popup.Open(T("presentation"));
        popup.Choice("CompactFloors",T(preferences.cards?"list":"cards"),()=>{preferences.cards=!preferences.cards;PersistPreferences();RefreshData();});
        popup.Choice("FloorOrder",T(preferences.descending?"ascending":"descending"),()=>{preferences.descending=!preferences.descending;PersistPreferences();RefreshData();});
        popup.Choice("Conditions",T(preferences.showConditions?"hideConditions":"showConditions"),()=>{preferences.showConditions=!preferences.showConditions;PersistPreferences();RefreshData();});
        popup.Choice("Reset",T("reset"),()=>{preferences=new TowerPresentationPreferences();PersistPreferences();RefreshData();});
    }
}
