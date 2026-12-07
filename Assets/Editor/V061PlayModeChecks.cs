using System;
using System.IO;
using System.Collections;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V061PlayModeChecks
{
    const string Flag="V061.Play.Active";
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool started,finished;static int checks,code;static double deadline;static string error,folder;static Canvas canvas;
    static V061PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolation required");
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");SessionState.SetBool(Flag,true);Subscribe();EditorApplication.EnterPlaymode();
    }
    public static void RunNavigationBatch()
    {
        SessionState.SetBool("V061.NavigationOnly",true);RunBatch();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;error=null;deadline=EditorApplication.timeSinceStartup+550;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!finished && (type==LogType.Error || type==LogType.Exception || type==LogType.Assert))error=text;}
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(!finished && (error!=null || EditorApplication.timeSinceStartup>deadline)){Finish(false,error??"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null || ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Daily, weekly, delegated exploration, fixed farm and return reports");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder="Docs/0.61.0/"+(GameInput.TouchMode?"TouchSim":"PC");Directory.CreateDirectory(folder);
        var s=V061DomainChecks.Fixture(6);V058ManualScene.Inject(ui,s);
        canvas=ui.gemsText.GetComponentInParent<Canvas>();ui.NavigationUI.Show(NexusPage.Mission);yield return new WaitForSecondsRealtime(.4f);
        if(SessionState.GetBool("V061.NavigationOnly",false))
        {
            SessionState.EraseBool("V061.NavigationOnly");ui.NavigationUI.OpenDungeonActivities();yield return null;
            Click("DungeonTab-4");yield return null;Click("EnterWeekly");yield return null;Click("Confirm");yield return null;Click("Enter");yield return new WaitForSecondsRealtime(.2f);
            var navigation=SceneGatheringBot(s.activeMission,ui.Expedition);
            while(navigation.MoveNext())yield return navigation.Current;
            ui.GetComponent<ExpeditionArenaView>().RenderState(s.activeMission,true);
            yield return new WaitForSecondsRealtime(.2f);Capture("Semanal-vitoria",1920,1080,null);Click("Return");
            yield break;
        }
        ui.NavigationUI.OpenDungeonActivities();yield return null;
        var view=DungeonManagementView.ActiveView;Check(view!=null,"Dungeon planner unavailable");
        int rng=s.randomState;
        foreach(string locale in new[]{"pt-BR","en","qps-ploc"})
        {
            GameText.SetLocale(locale,false);yield return null;
            for(int t=0;t<4;t++)
            {
                Click("DungeonTab-"+t);yield return null;
                foreach(var size in Sizes())Capture(locale+"-tab"+t,size.x,size.y,view.transform);
            }
        }
        GameText.SetLocale("pt-BR",false);yield return null;Click("DungeonTab-2");yield return null;
        Click("ChooseDungeonTeam");yield return null;Click("Team1");yield return null;
        Click("StartDailyFarm");yield return null;Click("Confirm");yield return null;
        Check(s.dungeons.farm?.active==true && s.dungeons.farm.teamIndex==1,"Farm UI inert");
        var clock=new V061DomainChecks.Clock {now=new DateTime(s.dungeons.farm.nextTicks,DateTimeKind.Utc)};
        DungeonActivityRules.Accrue(s,clock);view.Refresh();yield return null;
        Capture("Farm-ciclo",1920,1080,view.transform);Click("StopDailyFarm");yield return null;
        Check(!s.dungeons.farm.active,"Stop farm UI inert");
        Click("DungeonTab-1");yield return null;Click("ChooseRegion");yield return null;Click("Region10");yield return null;
        Click("MoreBudget-"+s.heroes[2].instanceId);yield return null;
        Check(FindText(view.transform,s.heroes[2].displayName).Contains("100"),"Individual budget absent");
        ScrollToBottom(view);Click("StartDelegatedExploration");yield return null;Click("Confirm");yield return null;
        Check(s.dungeons.assignments.Count==1,"Delegated start UI failed");
        var job=s.dungeons.assignments[0];clock.now=new DateTime(job.endsTicks,DateTimeKind.Utc);
        DungeonActivityRules.Accrue(s,clock);view.Refresh();yield return null;
        Check(s.dungeons.reports.Count==1,"Return report missing");
        Click("DungeonTab-3");yield return null;
        foreach(string locale in new[]{"pt-BR","en","qps-ploc"})
        {
            GameText.SetLocale(locale,false);yield return null;ScrollToTop(view);
            foreach(var size in Sizes())Capture(locale+"-retorno-topo",size.x,size.y,view.transform);
            ScrollToBottom(view);foreach(var size in Sizes())Capture(locale+"-retorno-final",size.x,size.y,view.transform);
        }
        // Separate reproducible treasure fixture, exercising actual rules rather than a fabricated report.
        var treasure=V061DomainChecks.Fixture();treasure.worldSeed=4;var c=new V061DomainChecks.Clock();
        Check(ExplorationDelegationRules.Start(treasure,10,0,30,ExplorationFocus.InnerDungeon,RankedMaterialKind.Wood,V061DomainChecks.Budgets(treasure,0,500),c,out _),"Treasure setup failed");
        c.now=c.now.AddMinutes(30);DungeonActivityRules.Accrue(treasure,c);
        Check(treasure.dungeons.reports[0].heroes.Exists(h=>h.innerDungeonCompleted),"Treasure fixture no longer clears dungeon");
        GameText.SetLocale("pt-BR",false);view.Show(treasure,null,null);yield return null;Click("DungeonTab-3");yield return null;ScrollToBottom(view);
        foreach(var size in Sizes())Capture("Masmorra-interna-tesouro",size.x,size.y,view.transform);
        view.Show(s,null,null);yield return null;
        Check(s.randomState==rng,"UI or jobs consumed campaign RNG");
        GameText.SetLocale("pt-BR",false);Click("CloseDungeons");yield return null;
        ui.NavigationUI.OpenDungeonActivities();yield return null;Click("DungeonTab-4");yield return null;Click("EnterWeekly");yield return null;Click("Confirm");yield return null;
        Check(s.activeMission?.dungeon?.weekly==true,"Weekly entry not playable");
        Click("Enter");yield return new WaitForSecondsRealtime(.2f);Capture("Semanal-em-jogo",1920,1080,null);
        int gemsBefore=s.gems;var gathering=SceneGatheringBot(s.activeMission,ui.Expedition);
        while(gathering.MoveNext())yield return gathering.Current;
        ui.GetComponent<ExpeditionArenaView>().RenderState(s.activeMission,true);
        yield return new WaitForSecondsRealtime(.2f);Capture("Semanal-vitoria",1920,1080,null);Click("Return");yield return null;
        Check(s.activeMission==null && s.gems==gemsBefore+DungeonContent.Data.weeklyGemCap,"Weekly return did not settle rewards");
        File.WriteAllText(folder+"/checks.txt","PASS "+checks+"\nUnity UI, mouse/touch pointer raycasts, 10 resolutions, PT/EN/pseudo. Not mobile hardware certification.\n");
    }
    static string FindText(Transform parent,string start)
    {
        foreach(var t in parent.GetComponentsInChildren<Text>())if(t.text.StartsWith(start,StringComparison.Ordinal))return t.text;
        throw new InvalidOperationException("Text absent "+start);
    }
    static void Click(string name)
    {
        Canvas.ForceUpdateCanvases();foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())
        {
            if(b.name!=name || !b.interactable)continue;var c=b.GetComponentInParent<Canvas>().rootCanvas;
            var position=RectTransformUtility.WorldToScreenPoint(c.worldCamera,b.transform.TransformPoint(((RectTransform)b.transform).rect.center));
            var pointer=new PointerEventData(EventSystem.current){position=position,pointerId=GameInput.TouchMode?0:-1,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            if(hits.Count==0 || ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)!=b.gameObject)
            {
                var details="button="+name+"\nposition="+position+"\ncanvas="+c.renderMode+" / "+c.worldCamera+
                    "\nscale="+b.transform.lossyScale+"\nrect="+((RectTransform)b.transform).rect+"\n";
                foreach(var g in b.GetComponentsInChildren<Graphic>())details+=g.name+" depth="+g.depth+" cull="+g.canvasRenderer.cull+" raycast="+g.raycastTarget+"\n";
                foreach(var h in hits)details+=h.gameObject.name+" depth="+h.depth+" sort="+h.sortingOrder+" camera="+h.module.eventCamera+"\n";
                File.WriteAllText(folder+"/pointer-diagnostic.txt",details);
            }
            Check(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==b.gameObject,"Pointer blocked: "+name+" at "+position+" top="+(hits.Count>0?hits[0].gameObject.name:"none"));
            ExecuteEvents.Execute(b.gameObject,pointer,ExecuteEvents.pointerClickHandler);return;
        }
        throw new InvalidOperationException("Missing button "+name);
    }
    static void ScrollToBottom(DungeonManagementView v){var s=v.GetComponentInChildren<ScrollRect>();s.verticalNormalizedPosition=0;Canvas.ForceUpdateCanvases();}
    static void ScrollToTop(DungeonManagementView v){var s=v.GetComponentInChildren<ScrollRect>();s.verticalNormalizedPosition=1;Canvas.ForceUpdateCanvases();}
    static Vector2Int[] Sizes()=>new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(1920,1200),new Vector2Int(2340,1080),new Vector2Int(2360,1640),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2560,1440),new Vector2Int(3840,2160)};
    static void Finish(bool pass,string reason){if(finished)return;finished=true;code=pass?0:1;Debug.Log("V061_PLAYMODE_"+(pass?"PASS ":"FAIL ")+reason);EditorApplication.isPlaying=false;}
}
