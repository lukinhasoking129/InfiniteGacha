using UnityEngine;
using UnityEngine.UI;

public sealed partial class TowerReplayArchiveView
{
    RectTransform archiveBody,archiveDetails;ScrollRect detailScroll;
    Text selectedTitle,evidence,metadata,disclaimer;Button watchButton,deleteButton,backRows;
    bool narrowArchive;float archiveWidth;
    public string SelectedRecording=>selectedId;
    void BuildArchiveDetails()
    {
        detailScroll=ui.Scroll("RecordingConsultation",archiveBody,out archiveDetails);
        backRows=ui.Button("BackRecordings",archiveDetails,TowerMissionView.T("backRecordings"),()=>{selectedId=null;RefreshData();});
        selectedTitle=ui.Text("RecordingTitle",archiveDetails,"",ui.FontSize+5,true);selectedTitle.color=ui.Accent;
        metadata=ui.Text("RecordingMetadata",archiveDetails,"",ui.FontSize-2);
        evidence=ui.Text("RecordingEvidence",archiveDetails,"",ui.FontSize-2);evidence.color=new Color(1,.78f,.48f);
        disclaimer=ui.Text("NoRewardRecording",archiveDetails,TowerMissionView.T("recordingHelp"),ui.FontSize-3);
        watchButton=ui.Button("Watch",archiveDetails,TowerMissionView.T("watch"),WatchSelected);
        deleteButton=ui.Button("Delete",archiveDetails,TowerMissionView.T("delete"),DeleteSelected);
    }
    MissionReplayRecord Selected()=>GameSaveService.Current?.missionReplays?.Find(r=>r!=null&&r.replayId==selectedId);
    void RefreshArchiveDetails()
    {
        var record=Selected();if(record==null)selectedId=null;
        narrowArchive=((RectTransform)transform).rect.width<1150||PlayerAccessibility.FontPercent>125;
        detailScroll.gameObject.SetActive(record!=null);scroll.gameObject.SetActive(!narrowArchive||record==null);
        backRows.gameObject.SetActive(narrowArchive);
        if(record==null)return;
        selectedTitle.text=record.title??TowerMissionView.T("floor",GameText.Arg("floor",record.floor));
        metadata.text=TowerMissionView.T("replayMeta",GameText.Arg("date",Date(record.recordedUtcTicks)),
            GameText.Arg("duration",MissionReplayRules.Duration(record.durationSeconds)),
            GameText.Arg("result",record.completed?NexusOutcome(record.outcome):TowerMissionView.T("replayPartial")),GameText.Arg("ticks",record.totalTicks));
        evidence.text=TowerPresentationProjection.ReplayEvidence(record);
        disclaimer.text=TowerMissionView.T("recordingHelp");
        watchButton.interactable=TowerPresentationProjection.ReadableReplay(record)&&GameSaveService.Current.activeMission==null;
        watchButton.GetComponentInChildren<Text>().text=TowerMissionView.T("watch");deleteButton.GetComponentInChildren<Text>().text=TowerMissionView.T("delete");
        backRows.GetComponentInChildren<Text>().text=TowerMissionView.T("backRecordings");
    }
    void WatchSelected()
    {var record=Selected();if(record!=null&&GameSaveService.Current.activeMission==null&&TowerPresentationProjection.ReadableReplay(record))watch?.Invoke(record.replayId);}
    void DeleteSelected()
    {
        string id=selectedId;if(Selected()==null)return;
        popup.Confirm(TowerMissionView.T("delete"),TowerMissionView.T("deleteConfirm"),TowerMissionView.T("deleteAction"),
            ()=>GameSaveService.WriteProtected||GameSaveService.Current?.missionReplays?.Exists(r=>r!=null&&r.replayId==id)!=true?TowerMissionView.T("stateChanged"):"",
            ()=>{delete?.Invoke(id);selectedId=null;RefreshData();},message=>status.text=message);
    }
    void Update()
    {float width=((RectTransform)transform).rect.width;if(Mathf.Abs(archiveWidth-width)>2){archiveWidth=width;RefreshArchiveDetails();}}
    void ApplyArchiveAccessibility()
    {
        int percent=PlayerAccessibility.FontPercent;float ratio=percent/(float)Mathf.Max(1,accessibilityPercent);accessibilityPercent=percent;
        foreach(var text in GetComponentsInChildren<Text>(true)){text.fontSize=Mathf.RoundToInt(text.fontSize*ratio);text.resizeTextForBestFit=false;}
        ui=new RosterUiElements(ui.Font,ownerCanvas);
        foreach(var button in GetComponentsInChildren<Button>(true))
        {var size=button.GetComponent<LayoutElement>();if(size!=null)size.minHeight=Mathf.Max(size.minHeight,ui.Target);}
        RefreshData();
    }
}
