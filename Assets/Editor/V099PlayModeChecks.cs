using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V099PlayModeChecks
{
    const string Flag="V099.Tower",Graphics="V099.Graphics";static bool started,finished;static int checks,exit;static double deadline;
    static V099PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    public static void RunPolishHeadlessBatch(){SessionState.SetString("V099.OutputVersion","0.99.1");Begin(false);}
    public static void RunPolishBatch(){SessionState.SetString("V099.OutputVersion","0.99.1");Begin(true);}
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);SessionState.SetString("V099.CaptureStamp",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){started=finished=false;checks=exit=0;deadline=EditorApplication.timeSinceStartup+400;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string message,string trace,LogType kind){if(!finished&&(kind==LogType.Exception||kind==LogType.Error))Finish(false,message);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;}
        if(finished)return;if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;var owner=UnityEngine.Object.FindObjectOfType<GachaUI>();if(owner?.NavigationUI==null||owner.StartupUI==null)return;
        started=true;owner.StartCoroutine(Safe(IsolatedClock(Exercise(owner))));
    }
    static IEnumerator IsolatedClock(IEnumerator run)
    {using(DungeonActivityRules.UseValidationClock(new V061DomainChecks.Clock())){while(run.MoveNext())yield return run.Current;}}
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished){bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Debug.LogException(e);Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Tower UI flow completed");yield break;}yield return next;}
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static Button Named(string id)=>GameObject.Find(id)?.GetComponent<Button>();
    static void Click(string id,int pointer=-1)
    {
        var button=Named(id);Check(button!=null&&button.interactable&&button.gameObject.activeInHierarchy,"Unavailable control "+id);
        ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
    }
    static IEnumerator Exercise(GachaUI owner)
    {
        var s=GameSaveService.Current;var fixture=V069DomainChecks.Fixture();s.tutorialCompleted=true;s.ftue=null;s.story=null;s.activeMission=null;s.highestTowerFloor=9;
        s.partyPresets=fixture.partyPresets;s.heroes=fixture.heroes;s.activePartyIndex=0;s.partyHeroIds=s.partyPresets[0].heroIds;s.dungeons=fixture.dungeons;s.towerChallenges=fixture.towerChallenges;s.selectedTowerFloor=2;
        s.dungeons.clockHighWaterTicks=DungeonActivityRules.Clock.UtcNow.Ticks;
        owner.StartupUI.DismissForAutomatedTest();owner.Party.Initialize(owner.inventory);owner.inventory.NotifyProgressChanged();
        var nav=owner.NavigationUI;nav.Show(NexusPage.Mission);yield return null;yield return null;var view=nav.TowerView;
        Check(view!=null&&view.ActiveFloorCells<=10,"Tower view/pool missing");string before=JsonUtility.ToJson(s);view.SelectFloor(100);yield return null;
        Check(before==JsonUtility.ToJson(s)&&!Named("EnterMission").interactable,"Locked floor reveals/changes save");
        Click("BrowseFloors",1);yield return null;Click("FindFloor",1);yield return null;GameObject.Find("FloorNumber").GetComponent<InputField>().text="2";Click("GoToFloor",1);yield return null;
        Check(view.SelectedFloor==2&&before==JsonUtility.ToJson(s),"Direct number search mutates/generates");
        view.SelectFloor(2);yield return null;Click("KnownDossier",1);yield return null;
        int rng=s.randomState,gold=s.gold,starts=s.missionsStarted;Click("EnterMission");yield return null;
        Check(view.Popup.Visible&&s.activeMission==null&&s.randomState==rng,"Opening entry executes/generates");
        Click("Cancel",1);yield return null;Check(s.gold==gold&&s.missionsStarted==starts,"Cancel spends/starts");
        Click("EnterMission");yield return null;s.heroes[0].fatigue++;
        Click("Confirm");yield return null;Check(s.activeMission==null&&s.missionsStarted==starts,"Stale confirmation accepted");s.heroes[0].fatigue--;
        view.SelectTab(1);yield return null;Capture(owner,"Activities",1920,1080);
        view.SelectTab(2);yield return null;Capture(owner,"Recordings",1920,1080);
        Click("CloseReplayLibrary");yield return null;view.SelectTab(0);yield return null;
        foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
        {
            GameText.SetLocale(locale,false);yield return null;view.SelectFloor(2);
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2560,1080),new Vector2Int(2340,1080),new Vector2Int(2360,1640)})
                Capture(owner,"Tower-"+locale,size.x,size.y);
        }
        GameText.SetLocale("pt-BR",false);view.SelectFloor(2);Click("Presentation");yield return null;Capture(owner,"Presentation",1920,1080);
        bool priorCards=TowerPresentationPreferences.Read(s).cards;Click("CompactFloors",1);yield return null;Check(s.towerPresentation.cards!=priorCards,"Preference not persistent");
        foreach(var graphic in view.GetComponentsInChildren<Graphic>(true))Check(graphic.GetComponent<CanvasRenderer>()!=null,"Graphic missing CanvasRenderer "+graphic.name);
        int count=view.GetComponentsInChildren<Button>(true).Length;for(int i=0;i<30;i++)view.SelectFloor(i%9+1);
        Check(view.GetComponentsInChildren<Button>(true).Length==count,"Floor cells grow on selection");
        Capture(owner,"Collection",1920,1080);
        if(SessionState.GetBool(Graphics,false))foreach(int percent in new[]{80,150})
        {PlayerAccessibility.SetFontPercent(percent);yield return null;Capture(owner,"Tower-ScaledFont",1366,768);}
        PlayerAccessibility.SetFontPercent(100);yield return null;
        var polish=ExercisePolish(owner);while(polish.MoveNext())yield return polish.Current;
        Click("EnterMission");yield return null;var confirm=Named("Confirm");Click("Confirm");confirm.onClick.Invoke();yield return null;
        Check(s.activeMission!=null&&s.missionsStarted==starts+1,"Duplicate confirmation/entry refused");
    }
    static void Finish(bool pass,string message)
    {
        if(finished)return;finished=true;exit=pass?0:1;string version=SessionState.GetString("V099.OutputVersion","0.99.0");Directory.CreateDirectory("Docs/"+version);
        File.WriteAllText("Docs/"+version+"/"+(SessionState.GetBool(Graphics,false)?"ui":"playmode")+"-result.txt",(pass?"PASS ":"FAIL ")+checks+"\n"+message);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
