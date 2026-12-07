using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Archive projection, not a new replay history. Records stay in their official capped store.
public sealed partial class TowerReplayArchiveView : MonoBehaviour
{
    RosterUiElements ui;TowerChoicePopup popup;Action close;Action<string> watch,delete;
    ScrollRect scroll;RectTransform rows;Text status,headerText,explanation;InputField search;Button back;
    readonly List<MissionReplayRecord> visible=new List<MissionReplayRecord>();
    readonly List<Button> cells=new List<Button>();string selectedId;
    Canvas ownerCanvas;int accessibilityPercent;
    public int ActiveRows=>visible.Count;
    public void Initialize(Canvas canvas,Font font,Action onClose,Action<string> onWatch,Action<string> onDelete)
    {
        close=onClose;watch=onWatch;delete=onDelete;gameObject.AddComponent<SummonUiScope>();
        ownerCanvas=canvas;accessibilityPercent=PlayerAccessibility.FontPercent;
        ui=new RosterUiElements(font,canvas);popup=gameObject.AddComponent<TowerChoicePopup>();popup.Initialize(canvas,font);
        var safe=ui.Stack("ReplaySafeArea",transform,false,18);RosterUiElements.Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        safe.gameObject.AddComponent<Image>().color=new Color(.012f,.023f,.04f,1);
        var header=ui.Stack("Header",safe,true);RosterUiElements.Size(header,ui.Target);
        headerText=ui.Text("ArchiveTitle",header,TowerMissionView.T("archiveTitle"),ui.FontSize+5,true);
        back=ui.Button("CloseReplayLibrary",header,TowerMissionView.T("backTower"),()=>close?.Invoke(),200);
        explanation=ui.Text("ReplayExplanation",safe,TowerMissionView.T("recordingHelp"),ui.FontSize-2);explanation.verticalOverflow=VerticalWrapMode.Overflow;
        search=ui.Input("SearchRecordings",safe,TowerMissionView.T("searchRecordings"),_=>RefreshData());
        archiveBody=ui.Stack("ArchiveBody",safe,true);RosterUiElements.Size(archiveBody,-1,-1,1);archiveBody.GetComponent<LayoutElement>().flexibleHeight=1;
        scroll=ui.Scroll("ReplayRows",archiveBody,out rows);
        BuildArchiveDetails();
        status=ui.Text("ReplayStatus",safe,"",ui.FontSize-3);status.color=ui.Accent;
        GameText.Changed+=RefreshData;
        PlayerAccessibility.Changed+=ApplyArchiveAccessibility;
    }
    public void RefreshData()
    {
        if(rows==null)return;
        headerText.text=TowerMissionView.T("archiveTitle");back.GetComponentInChildren<Text>().text=TowerMissionView.T("backTower");
        explanation.text=TowerMissionView.T("recordingHelp");((Text)search.placeholder).text=TowerMissionView.T("searchRecordings");
        float position=scroll.verticalNormalizedPosition;visible.Clear();
        var source=GameSaveService.Current?.missionReplays;
        string query=HeroRosterQuery.Fold(search?.text??"");
        if(source!=null)foreach(var record in source)
            if(record!=null&&HeroRosterQuery.Fold((record.title??"")+" "+record.floor).Contains(query))visible.Add(record);
        visible.Sort((a,b)=>{int order=b.recordedUtcTicks.CompareTo(a.recordedUtcTicks);return order!=0?order:string.CompareOrdinal(a.replayId,b.replayId);});
        int capped=Math.Min(visible.Count,MissionReplayRules.MaximumSavedReplays);
        for(int i=0;i<capped;i++)
        {
            int index=i;if(i>=cells.Count)cells.Add(ui.Button("ReplayRow"+i,rows,"",()=>{if(index<visible.Count)Select(visible[index].replayId);}));
            var record=visible[i];var b=cells[i];b.gameObject.SetActive(true);
            RosterUiElements.Size(b.transform,ui.Target*2.1f);b.GetComponentInChildren<Text>().text=(record.title??TowerMissionView.T("floor",GameText.Arg("floor",record.floor)))+"\n"+
                TowerMissionView.T("replayMeta",GameText.Arg("date",Date(record.recordedUtcTicks)),GameText.Arg("duration",MissionReplayRules.Duration(record.durationSeconds)),
                    GameText.Arg("result",record.completed?GameText.LocalizeLiteral(NexusOutcome(record.outcome)):TowerMissionView.T("replayPartial")),GameText.Arg("ticks",record.totalTicks));
            b.GetComponent<Image>().color=record.replayId==selectedId?new Color(.08f,.24f,.30f,1):new Color(.03f,.047f,.073f,1);
        }
        for(int i=capped;i<cells.Count;i++)cells[i].gameObject.SetActive(false);
        status.text=capped==0?TowerMissionView.T(string.IsNullOrEmpty(query)?"archiveEmpty":"noResults"):TowerMissionView.T("archiveCount",GameText.Arg("count",capped),GameText.Arg("max",MissionReplayRules.MaximumSavedReplays));
        RefreshArchiveDetails();
        Canvas.ForceUpdateCanvases();LayoutRebuilder.ForceRebuildLayoutImmediate(rows);scroll.verticalNormalizedPosition=position;
    }
    public void Select(string id)
    {
        var record=GameSaveService.Current?.missionReplays?.Find(r=>r!=null&&r.replayId==id);if(record==null)return;
        selectedId=id;RefreshData();
    }
    static string Date(long ticks)
    {if(ticks<=0)return TowerMissionView.T("dateUnknown");try{return new DateTime(ticks,DateTimeKind.Utc).ToLocalTime().ToString("g");}catch{return TowerMissionView.T("dateUnknown");}}
    static string NexusOutcome(MissionPhase phase)=>TowerMissionView.T(phase==MissionPhase.Victory?"victory":phase==MissionPhase.Defeat?"defeat":"missionState");
    void OnDisable()=>popup?.Close();
    void OnDestroy(){GameText.Changed-=RefreshData;PlayerAccessibility.Changed-=ApplyArchiveAccessibility;popup?.Close();}
}
