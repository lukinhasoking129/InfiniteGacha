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

/// Real scene/UI checks. RunHeadlessBatch verifies behavior only, never captures/benchmarks.
[InitializeOnLoad]
public static class V072PlayModeChecks
{
    const string Flag="V072.Play.Active", Graphics="V072.Play.Graphics";
    static bool started,finished; static int checks,code; static double deadline; static string failure,folder;
    static V072PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated save required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=message;}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying)
        {SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(ui?.StartupUI==null||ui.NavigationUI==null||NexusCompanionUI.Instance==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Environment caching, independent walls, residents, Isel contexts, toast, settings and pointer input");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder=Path.GetFullPath("Docs/0.72.0/"+(SessionState.GetBool(Graphics,false)?"Captures-":"HeadlessScene-")+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
        var save=GameSaveService.Current;
        save.tutorialCompleted=true; if(save.ftue!=null)save.ftue.skipped=true;
        save.activeMission=null;save.story=null;SettlementRules.Install(save);save.settlement.accountLevel=1;save.highestTowerFloor=4;
        ui.StartupUI.DismissForAutomatedTest();ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        var world=UnityEngine.Object.FindObjectOfType<NexusWorldView>();Check(world!=null,"Missing Nexus world");
        Check(world.LivingPropCount>0&&world.SectionPerimeterCount==1,"No garden/main perimeter");
        int revision=world.LivingEnvironmentRevision;var meshes=world.LivingMeshes.ToArray();
        world.RefreshBase(save,save.heroes);yield return null;
        Check(world.LivingEnvironmentRevision==revision&&world.LivingMeshes.SequenceEqual(meshes),"UI refresh rebuilds environment");
        world.SetEnvironmentComparisonLayer(false);Capture(ui,"Nexus-previous-layer");world.SetEnvironmentComparisonLayer(true);Capture(ui,"Nexus-living-layer");
        save.settlement.accountLevel=2;world.RefreshBase(save,save.heroes);yield return null;
        Check(world.SectionPerimeterCount==2&&world.LivingRendererCount<=11,"Section2 missing or renderer budget");
        world.FocusSettlementSection(1);Capture(ui,"Section2-own-wall");world.FocusSettlementSection(0);
        var companion=NexusCompanionUI.Instance;
        foreach(var page in new[]{NexusPage.Heroes,NexusPage.Equipment,NexusPage.Mission})
        {
            ui.NavigationUI.Show(page);yield return null;Click("PersistentGuide",0);yield return null;
            Check(companion.HelpVisible&&NexusCompanionUI.BlocksWorldInput,"Persistent guide not interactive");
            var label=GameObject.Find("ContextTip").GetComponent<Text>();Check(label.text==GameText.Get(NexusLivingContent.Tip(save,page)),"Wrong guide context");
            Capture(ui,"Isel-"+page);Click("GuideClose",0);yield return null;Check(!companion.HelpVisible,"Help failed to close");
            Click("InGameSettings",0);yield return null;Check(ui.StartupUI.InGameSettingsVisible,"Settings not opened from "+page);
            Check(GameObject.Find("SettingsPanel")!=null&&NexusCompanionUI.BlocksWorldInput,"Settings not same modal");
            Capture(ui,"Settings-from-"+page);Click("Back",0);yield return null;
            Check(!ui.StartupUI.Visible&&ui.NavigationUI.CurrentPage==page,"Settings changed navigation");
        }
        ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        var plaza=NexusBaseRules.FindFirst(save,NexusBuildingType.NexusCore);
        plaza.level++;GameEventBus.Publish(new BuildingUpgraded(plaza.instanceId,plaza.type,plaza.level));yield return null;yield return null;yield return null;
        var toast=GameObject.Find("NexusPlazaToastText");Check(toast!=null&&toast.GetComponent<Text>().text==NexusLivingContent.PlazaNotice(save,plaza.level),"Plaza toast absent/wrong: "+(toast==null?"inactive":toast.GetComponent<Text>().text)+" queue="+companion.PendingNotices+" startup="+ui.StartupUI.Visible+" arena="+ui.Expedition.ArenaOpen);
        Capture(ui,"Plaza-level-toast");Click("NexusPlazaToastDismiss");yield return null;
        GameEventBus.Publish(new BuildingCompleted());Click("PersistentGuide");yield return null;
        Check(GameObject.Find("ContextTip").GetComponent<Text>().text==GameText.Get("living.built",GameText.Arg("subject",NexusBuildingCatalog.Get(save.nexusBuildings.Last()).name)),"Guide lost construction milestone");
        Capture(ui,"Isel-construction");Click("GuideClose");yield return null;yield return null;yield return null;Click("NexusPlazaToastDismiss");yield return null;
        GameEventBus.Publish(new HeroDied(1,save.heroes[0].instanceId));Click("PersistentGuide");yield return null;
        Check(GameObject.Find("ContextTip").GetComponent<Text>().text==GameText.Get("living.death",GameText.Arg("subject",save.heroes[0].displayName)),"Guide lost first-death milestone");
        Capture(ui,"Isel-first-death");Click("GuideClose");yield return null;yield return null;yield return null;Click("NexusPlazaToastDismiss");yield return null;
        // Advance resident presentation directly; no campaign Tick/Step, no simulated game time.
        var residents=(IList)typeof(NexusWorldView).GetField("residents",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(world);
        var update=typeof(NexusWorldView).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic);
        Check(residents.Count>0,"No resident routines");
        var walker=residents[0];var residentType=walker.GetType();
        residentType.GetField("wait").SetValue(walker,0f);residentType.GetField("insideBuilding").SetValue(walker,false);
        residentType.GetField("routineStep").SetValue(walker,5);
        // The resident renderer cache is instance-owned since the navigation/performance refactor.
        var visibility=typeof(NexusWorldView).GetMethod("SetResidentVisible",BindingFlags.Instance|BindingFlags.NonPublic);
        Check(visibility!=null,"Resident visibility hook missing");visibility.Invoke(world,new[]{walker,(object)true});
        var bench=typeof(NexusWorldView).GetMethod("TryBenchRoutine",BindingFlags.Instance|BindingFlags.NonPublic);
        for(int spot=0;spot<4;spot++)if((bool)bench.Invoke(world,new[]{walker,(object)spot}))break;
        Check((string)residentType.GetField("activity").GetValue(walker)==GameText.Get("living.resident.bench"),"Bench routine absent");
        // Isolate this reaction from the earlier milestone still in its 2.5s cooldown.
        residentType.GetField("reactionTime").SetValue(walker,0f);
        residentType.GetField("wait").SetValue(walker,1f);GameEventBus.Publish(new BuildingCompleted());update.Invoke(world,null);
        Check((float)residentType.GetField("reactionTime").GetValue(walker)>0&&(string)residentType.GetField("activity").GetValue(walker)==GameText.Get("living.resident.react"),"Residents ignore construction event");
        residentType.GetField("reactionTime").SetValue(walker,0f);residentType.GetField("wait").SetValue(walker,0f);
        var away=typeof(NexusWorldView).GetMethod("ResidentAway",BindingFlags.Instance|BindingFlags.NonPublic);
        Check(!(bool)away.Invoke(world,new object[]{save.heroes[0]}),"Free resident unexpectedly absent");
        save.activeMission=new MissionRun{heroes=new List<CombatUnit>{new CombatUnit{id=save.heroes[0].instanceId}}};
        Check((bool)away.Invoke(world,new object[]{save.heroes[0]}),"Hero in mission duplicated in Nexus");save.activeMission=null;
        var positions=residents.Cast<object>().Select(r=>((GameObject)r.GetType().GetField("root").GetValue(r)).transform.localPosition).ToArray();
        for(int frame=0;frame<80;frame++){yield return new WaitForSecondsRealtime(.025f);update.Invoke(world,null);}
        bool moved=residents.Cast<object>().Select((r,i)=>((GameObject)r.GetType().GetField("root").GetValue(r)).transform.localPosition!=positions[i]).Any(x=>x);
        Check(moved&&world.VisibleResidentCount>0,"Residents remain frozen");Capture(ui,"Resident-activity");
        string json=JsonUtility.ToJson(save);Click("PersistentGuide");yield return null;Click("GuideContext");yield return null;Click("GuideClose");
        Check(JsonUtility.ToJson(save)==json,"Help changed campaign");
        ui.Expedition.StartTutorialReplay();yield return null;yield return null;
        Check(ui.Expedition.ArenaOpen&&ui.Expedition.SimulationPaused,"Combat settings fixture not paused");
        var run=ui.Expedition.Run;string runBefore=JsonUtility.ToJson(run);
        Click("InGameSettings",0);yield return null;
        Check(ui.StartupUI.InGameSettingsVisible&&ui.Expedition.SimulationPaused,"Combat settings not paused");Capture(ui,"Settings-from-combat");
        Click("Back",0);yield return null;Check(ui.Expedition.SimulationPaused&&JsonUtility.ToJson(run)==runBefore,"Settings resumed originally paused fight/changed snapshot");
        ui.Expedition.AcceptBriefing();
        ui.StartupUI.OpenInGameSettings();Check(ui.Expedition.SimulationPaused,"Open settings did not pause active fight");
        ui.StartupUI.CloseInGameSettings();Check(!ui.Expedition.SimulationPaused,"Settings did not restore running state");
        ui.Expedition.PauseForBriefing();
    }
    static void Capture(GachaUI ui,string name)
    {if(SessionState.GetBool(Graphics,false))GachaUiSmokeChecks.CaptureFullCanvas(ui.gemsText.GetComponentInParent<Canvas>(),Path.Combine(folder,name+".png"));}
    static void Click(string name,int pointer=-1)
    {
        var button=GameObject.Find(name)?.GetComponent<Button>();Check(button!=null&&button.interactable,"Missing/disabled "+name);Canvas.ForceUpdateCanvases();
        var canvas=button.GetComponentInParent<Canvas>().rootCanvas;
        var data=new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left,
            position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,button.transform.TransformPoint(((RectTransform)button.transform).rect.center))};
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
        Check(hits.Count>0&&hits[0].gameObject.transform.IsChildOf(button.transform),"Occluded "+name+" by "+(hits.Count==0?"nothing":hits[0].gameObject.name)+" at "+data.position+" graphicCull="+button.targetGraphic.canvasRenderer.cull+" canvas="+button.targetGraphic.canvas.sortingOrder);
        ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success?0:1;Directory.CreateDirectory("Docs/0.72.0");
        File.WriteAllText("Docs/0.72.0/"+(SessionState.GetBool(Graphics,false)?"ui-checks.txt":"headless-scene-checks.txt"),(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        Debug.Log("V072_SCENE_"+(success?"PASS ":"FAIL ")+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
