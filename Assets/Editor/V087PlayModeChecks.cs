using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V087PlayModeChecks
{
    const string Flag = "V087.Active", Graphics = "V087.Graphics";
    static bool started, finished;
    static int checks, code;
    static double deadline;
    static string failure;
    static V087PlayModeChecks() { if (SessionState.GetBool(Flag, false)) Subscribe(); }
    public static void RunHeadlessBatch() => Begin(false);
    public static void RunBatch() => Begin(true);
    static void Begin(bool graphics)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag,true); SessionState.SetBool(Graphics,graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity"); Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started = finished = false; checks = code = 0; failure = null; deadline = EditorApplication.timeSinceStartup + 180;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!finished && (type == LogType.Error || type == LogType.Exception)) failure = message; }
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    static void Tick()
    {
        if (finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Flag); SessionState.EraseBool(Graphics); EditorApplication.update -= Tick;
            Application.logMessageReceived -= Observe; EditorApplication.Exit(code); return;
        }
        if (failure != null || EditorApplication.timeSinceStartup > deadline) { Finish(false,failure??"Timeout"); return; }
        if (started || !EditorApplication.isPlaying) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui?.NavigationUI == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while (!finished)
        {
            bool more; object next=null;
            try { more=run.MoveNext(); if(more)next=run.Current; }
            catch(Exception e) { Finish(false,e.ToString()); yield break; }
            if(!more) { Finish(true,"Real controller returns, level/skill/no-news, mouse+touch continue, reload, exploration and pending queue."); yield break; }
            yield return next;
        }
    }
    static void Install(GachaUI ui, GameSaveData fixture)
    {
        var save=GameSaveService.Current; var heroes=save.heroes;
        foreach(var field in typeof(GameSaveData).GetFields(BindingFlags.Public|BindingFlags.Instance)) field.SetValue(save,field.GetValue(fixture));
        heroes.Clear(); heroes.AddRange(fixture.heroes); save.heroes=heroes;
        save.ftue=null;save.story=null;save.returnLoop=null;save.tutorialCompleted=true;
        ui.Party.Initialize(ui.inventory);ui.StartupUI.DismissForAutomatedTest();ui.currency.RefreshFromSave();ui.inventory.NotifyProgressChanged();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
    }
    static IEnumerator Run(GachaUI ui)
    {
        foreach(string kind in new[]{"level","skill","empty"})
        {
            Install(ui,V087DomainChecks.Fixture(kind));var save=GameSaveService.Current;
            ui.Expedition.ReturnToNexus();yield return null;yield return null;
            var view=ui.Expedition.ReturnSummaryView;
            Check(view.Visible && save.activeMission==null && NexusCompanionUI.BlocksWorldInput,"Return did not block Nexus with summary");
            var texts=view.GetComponentsInChildren<Text>().Select(t=>t.text).ToArray();
            if(kind=="level")Check(texts.Any(t=>t.Contains("8 → 9")),"Level old/new not displayed");
            if(kind=="skill")Check(view.Receipt.heroes.Any(h=>h.skills.Count>0)&&view.transform.Find("ReturnSafeArea/ReturnPanel/ReturnScroll/ReturnViewport/ReturnRows/NoHeroChanges")==null,"Skill hidden as no news");
            if(kind=="empty")Check(texts.Contains(GameText.Get("missionReturn.noNews"))&&!view.Receipt.heroes.Any(),"No-news state missing");
            Check(view.Receipt.heroes.All(h=>h.newLevel>h.oldLevel||h.skills.Count>0||h.died),"Unchanged hero shown");
            Capture(ui,kind);int gold=save.gold,gems=save.gems,rng=save.randomState;
            var continueButton=view.GetComponentsInChildren<Button>().Single(b=>b.name=="ContinueMissionReturn");
            Check(EventSystem.current.currentSelectedGameObject==continueButton.gameObject,"Keyboard focus escaped the modal");
            if(kind=="empty")ExecuteEvents.Execute(continueButton.gameObject,new BaseEventData(EventSystem.current),ExecuteEvents.submitHandler);
            else Click(continueButton,kind=="skill"?0:-1);
            yield return null;
            Check(!view.Visible && MissionReturnSummaryRules.Pending(save)==null && ui.NavigationUI.CurrentPage==NexusPage.Nexus,"Continue not returned to base");
            Check(save.gold==gold && save.gems==gems && save.randomState==rng,"Continue changed awards/RNG");
        }
        var restored=V087DomainChecks.Fixture("empty");CampaignRules.SettleMission(restored,out _);
        restored=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(restored));restored.Upgrade();Install(ui,restored);
        yield return null;Check(ui.Expedition.ReturnSummaryView.Visible,"Persisted receipt not presented after restart");
        Click(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<Button>().Single(),0);yield return null;
        foreach(var activity in new[]{"daily","exploration"})
        {
            var s=V087DomainChecks.Fixture("empty");s.activeMission.isDailyDungeon=activity=="daily";
            s.activeMission.isExplorationDungeon=activity=="exploration";s.activeMission.explorationMilestoneFloor=10;
            s.activeMission.dailyMaterialDelivered=4;s.activeMission.dailyMaterialKind=RankedMaterialKind.Wood;
            Install(ui,s);ui.Expedition.ReturnToNexus();yield return null;
            Check(ui.Expedition.ReturnSummaryView.Visible && ui.Expedition.ReturnSummaryView.Receipt.activityKey==activity,"Dungeon return missing");
            Capture(ui,activity);Click(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<Button>().Single(),0);yield return null;
        }
        Install(ui,V087DomainChecks.Fixture("empty"));GameSaveService.Current.activeMission=null;
        var snap=MissionReturnSummaryRules.Capture(GameSaveService.Current,new List<string>());
        MissionReturnSummaryRules.Complete(GameSaveService.Current,snap,"exploration",10,true);
        MissionReturnSummaryRules.Complete(GameSaveService.Current,snap,"exploration",20,true);
        yield return null;Check(ui.Expedition.ReturnSummaryView.Visible,"Background exploration queue not shown");
        Click(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<Button>().Single(),0);yield return null;
        Check(ui.Expedition.ReturnSummaryView.Visible && ui.Expedition.ReturnSummaryView.Receipt.floor==20,"Second exploration receipt skipped");
        Click(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<Button>().Single(),0);yield return null;
        Check(!MissionReturnSummaryView.AnyVisible,"Queue didn't release controls");
        var narrated=V055DomainChecks.Fixture(55001);var narrative=narrated.story;
        Install(ui,narrated);var current=GameSaveService.Current;current.story=narrative;
        narrative.pendingScene=WorldContent.Story.scenes[0].id;narrative.pendingHero=current.heroes[0].instanceId;
        var narrativeSnapshot=MissionReturnSummaryRules.Capture(current,new List<string>());
        MissionReturnSummaryRules.Complete(current,narrativeSnapshot,"tower",1,true);
        yield return new WaitForSecondsRealtime(.4f);
        var dialogue=ui.GetComponent<WorldDialogueController>();
        Check(ui.Expedition.ReturnSummaryView.Visible&&!dialogue.Visible&&narrative.pendingScene!=null,"Narrative occluded the receipt");
        Check(!dialogue.OpenPending(),"Dialogue shortcut bypassed the mission receipt");
        Click(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<Button>().Single(),0);
        yield return new WaitForSecondsRealtime(.4f);
        Check(dialogue.Visible&&narrative.pendingScene==null,"Narrative didn't resume after Continue");dialogue.Close();
    }
    static void Click(Button button,int pointerId)
    {
        Canvas.ForceUpdateCanvases();var rect=(RectTransform)button.transform;
        var canvas=button.GetComponentInParent<Canvas>().rootCanvas;
        var pointer=new PointerEventData(EventSystem.current){pointerId=pointerId,button=PointerEventData.InputButton.Left,
            position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,rect.TransformPoint(rect.rect.center))};
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
        Check(hits.Count>0 && (hits[0].gameObject==button.gameObject || hits[0].gameObject.transform.IsChildOf(button.transform)),"Continue raycast occluded");
        button.OnPointerClick(pointer);
    }
    static void Finish(bool ok,string why)
    {
        if(finished)return;finished=true;code=ok?0:1;Directory.CreateDirectory("Docs/0.87.0");
        File.WriteAllText("Docs/0.87.0/summary-playmode-"+(SessionState.GetBool(Graphics,false)?"graphics":"headless")+".txt",(ok?"PASS ":"FAIL ")+checks+"\n"+why);
        Debug.Log("V087_PLAY_"+(ok?"PASS ":"FAIL ")+checks+" "+why);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
