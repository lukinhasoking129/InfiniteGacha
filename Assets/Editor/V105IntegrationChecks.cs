using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V105IntegrationChecks
{
    const string Active="V105.Integration",Report="V105.IntegrationReport";
    static bool started,ended; static int checks,code; static double deadline; static string failure;
    static string Folder=>SessionState.GetString(Report,"Docs/0.105.0/WorldCaptures");
    static V105IntegrationChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated session required");
        SessionState.SetBool(Active,true);SessionState.SetString(Report,"Docs/0.105.0/WorldCaptures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=ended=false;checks=code=0;failure=null;deadline=EditorApplication.timeSinceStartup+360;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type)
    {if(!ended&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying)
        {SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(ended)return;
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(started||!EditorApplication.isPlaying||ui?.NavigationUI?.BaseHud==null||ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator task)
    {
        using(GameSaveService.OpenIsolatedValidationStore())
        while(!ended)
        {
            bool more;object value=null;
            try{more=task.MoveNext();if(more)value=task.Current;}catch(Exception e){Debug.LogException(e);Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Actual Base/arena integration, bounded responsive targets, world ray mapping, presentation-only checks; Windows GPU only.");yield break;}
            yield return value;
        }
    }
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Finish(bool success,string reason)
    {
        if(ended)return;ended=true;code=success?0:1;Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder+"/result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static IEnumerator Run(GachaUI ui)
    {
        Directory.CreateDirectory(Folder);V1002Capture.Folder=Folder;
        var s=GameSaveService.Current;s.tutorialCompleted=true;s.ftue=null;s.story=null;s.activeMission=null;
        s.heroes.Clear();s.partyHeroIds.Clear();foreach(var p in s.partyPresets)p.heroIds.Clear();s.tacticsResearchLevel=10;
        typeof(InventoryManager).GetField("heroes",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(ui.inventory,s.heroes);
        for(int i=0;i<5;i++)
        {
            var h=CharacterSliceStage.Sample(i%2!=0);h.instanceId="render-fixture-"+i;
            h.trust=h.morale=h.courage=95;h.temperament=HeroTemperament.Disciplined;
            s.heroes.Add(h);s.partyHeroIds.Add(h.instanceId);
        }
        ui.StartupUI.DismissForAutomatedTest();ui.inventory.NotifyProgressChanged();ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null;yield return null;V105DomainChecks.Quality(GameQualityTier.Medium);
        var world=ui.NavigationUI.AudioWorldView;
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
            V1002Capture.Save(ui,"Base-Medium",size.x,size.y,()=>{ui.NavigationUI.SharedNavigation.Layout();ui.NavigationUI.BaseHud.Layout();world.RenderHudValidationFrame();});
        V105DomainChecks.Quality(GameQualityTier.High);
        V1002Capture.Save(ui,"Base-High",1920,1080,()=>{ui.NavigationUI.SharedNavigation.Layout();ui.NavigationUI.BaseHud.Layout();world.RenderHudValidationFrame();});
        V105DomainChecks.Quality(GameQualityTier.Low);
        V1002Capture.Save(ui,"Base-Low",1366,768,()=>{ui.NavigationUI.SharedNavigation.Layout();ui.NavigationUI.BaseHud.Layout();world.RenderHudValidationFrame();});
        V105DomainChecks.Quality(GameQualityTier.Medium);
        ui.Expedition.StartOrResume();Check(ui.Expedition.Run!=null&&ui.Expedition.ArenaOpen,"Arena did not open "+ui.Expedition.LastMessage);
        ui.Expedition.AcceptBriefing();ui.Expedition.enabled=false;
        var run=ui.Expedition.Run;var arena=ui.GetComponent<ExpeditionArenaView>();
        var briefing=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/MissionBriefingPopup");
        if(briefing!=null)briefing.gameObject.SetActive(false);
        yield return null;yield return null;
        string unchanged=JsonUtility.ToJson(s);int checksum=MissionReplayRules.Checksum(run);
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
            V1002Capture.Save(ui,"Arena-Medium",size.x,size.y,()=>
            {
                arena.RenderState(run,false);
                typeof(ExpeditionArenaView).GetMethod("RefreshArenaViewport",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(arena,null);
                var cam=GameObject.Find("ExpeditionArenaCamera")?.GetComponent<Camera>()??
                    (Camera)typeof(ExpeditionArenaView).GetField("arenaCamera",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(arena);
                Check(cam!=null&&cam.targetTexture!=null,"Arena target missing");
                Check(Mathf.Abs(cam.aspect-(float)cam.targetTexture.width/cam.targetTexture.height)<.001f,"Arena aspect mismatch");
                var projected=cam.WorldToViewportPoint(cam.transform.position+cam.transform.forward*10);
                var ray=cam.ViewportPointToRay(projected);Check(Vector3.Dot(ray.direction,cam.transform.forward)>.999f,"Center ray mapping changed");
                cam.Render();
            });
        Check(unchanged==JsonUtility.ToJson(s),"Responsive render changes campaign");
        Check(checksum==MissionReplayRules.Checksum(run),"Rendering changes mission/replay");
        Check(arena.ViewportResolution.x<=2560 && arena.ViewportResolution.y<=2560,"Arena exceeded viewport budget");
        File.WriteAllText(Folder+"/scope.txt","Actual existing UI/scenery/5 disposable heroes. No personal save. Medium multi-resolution, High/Low Base. Not Android/iOS hardware or real touch. Simulation held after briefing; no FPS claim.");
    }
}
