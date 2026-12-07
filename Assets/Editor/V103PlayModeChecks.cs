using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static partial class V103PlayModeChecks
{
    const string Active="V103.Active", Graphics="V103.Graphics", Baseline="V103.Baseline";
    static bool started, ended; static int code, checks; static double deadline; static string error;
    static string Folder => SessionState.GetString("V103.Root","Docs/0.103.0")+"/"+SessionState.GetString("V103.Folder",SessionState.GetBool(Baseline,false)?"Baseline":"After");
    static V103PlayModeChecks(){if(SessionState.GetBool(Active,false)) Subscribe();}
    public static void RunBaselineBatch()=>Begin(true,true);
    public static void RunBaselineReflowBatch()=>Begin(true,true,"BaselineReflow");
    public static void RunBatch()=>Begin(true,false);
    public static void RunFixedBatch()=>Begin(true,false,"AfterFixed");
    public static void RunVerifiedBatch()=>Begin(true,false,"AfterVerified");
    public static void RunFinalBatch()=>Begin(true,false,"AfterFinal");
    public static void RunHeadlessBatch()=>Begin(false,false,"AfterHeadless");
    public static void RunTextureRevisionBatch()=>Begin(true,false,"After","Docs/0.103.1");
    public static void RunTextureRevisionHeadlessBatch()=>Begin(false,false,"Headless","Docs/0.103.1");
    public static void RunCurrentVersionHeadlessBatch()=>Begin(false,false,"EnvironmentRegression-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"),"Docs/"+GachaUI.UiVersion);
    static void Begin(bool graphics,bool baseline,string folder=null,string root="Docs/0.103.0")
    {
        if(!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation save required");
        if((baseline||root!="Docs/0.103.0") && Directory.Exists(root+"/"+(folder??"Baseline"))) throw new InvalidOperationException("Never overwrite baseline or texture revision evidence");
        SessionState.SetString("V103.Root",root);
        SessionState.SetString("V103.Folder",folder??(baseline?"Baseline":"After"));
        SessionState.SetBool(Active,true);SessionState.SetBool(Graphics,graphics);SessionState.SetBool(Baseline,baseline);
        Subscribe();EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=ended=false;checks=code=0;error=null;deadline=EditorApplication.timeSinceStartup+360;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type)
    {if(!ended&&(type==LogType.Error||type==LogType.Exception))error=message;}
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Timeout");return;}
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(started||!EditorApplication.isPlaying||ui?.NavigationUI?.BaseHud==null||ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator task)
    {
        using(GameSaveService.OpenIsolatedValidationStore())
        while(!ended)
        {
            bool more;object next=null;
            try{more=task.MoveNext();if(more)next=task.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Isolated Nexus presentation, save purity, cache reuse, PC/touch proportions");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s=GameSaveService.Current;s.worldSeed=103731;s.tutorialCompleted=true;s.ftue=null;s.story=null;s.returnLoop=null;
        s.activeMission=null;s.missionInProgress=false;s.missionReturnSummaries=null;s.heroes.Clear();
        typeof(InventoryManager).GetField("heroes",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(ui.inventory,s.heroes);
        s.partyHeroIds.Clear();foreach(var party in s.partyPresets)party.heroIds.Clear();
        for(int i=0;i<10;i++){var h=CharacterSliceStage.Sample(i%2!=0);h.instanceId="meshy103-"+i;h.visualSeed+=i*103;s.heroes.Add(h);}
        ui.StartupUI.DismissForAutomatedTest();ui.inventory.NotifyProgressChanged();ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null;yield return null;yield return null;
        var world=ui.NavigationUI.AudioWorldView;Check(world!=null,"Nexus absent");
        world.ResetCamera();Directory.CreateDirectory(Folder);
        yield return new WaitForSecondsRealtime(2.2f);
        var dismiss=GameObject.Find("DismissBaseFeedback");if(dismiss!=null)dismiss.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        string before=JsonUtility.ToJson(s);
        string navigationBefore=NavigationProjection(s);
        var refresh=typeof(NexusWorldView).GetMethod("RefreshLivingEnvironment",BindingFlags.NonPublic|BindingFlags.Instance);
        int revision=world.LivingEnvironmentRevision, meshes=world.LivingMeshes.Count;
        var watch=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<100;i++)refresh.Invoke(world,null);
        watch.Stop();Check(before==JsonUtility.ToJson(s),"Scenery refresh changes campaign");
        Check(revision==world.LivingEnvironmentRevision&&meshes==world.LivingMeshes.Count,"Refresh rebuilds scenery");
        if(!SessionState.GetBool(Baseline,false)) CheckMeshy(world,s);
        File.WriteAllText(Folder+"/metrics.txt","Scope: Editor fixture10, not FPS/GPU/target device\nRefresh100 ms="+watch.Elapsed.TotalMilliseconds+
            "\nLivingMeshes="+world.LivingMeshes.Count+"\nLivingRenderers="+world.LivingRendererCount+"\nActiveBatchedTriangles="+world.LivingTriangleCount+
            "\nMeshyTrees="+world.MeshyTreeCount+"\nMeshyRocks="+world.MeshyRockCount+"\nMeshyWells="+world.MeshyWellCount+"\nMeshyWallSegments="+world.MeshyWallSegmentCount+
            "\nResidentCount="+world.ResidentCount+"\nCameraCount="+UnityEngine.Object.FindObjectsOfType<Camera>().Length);
        if(SessionState.GetBool(Graphics,false))
        {
            foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
            {Capture(ui,world,size);yield return null;}
            if(!SessionState.GetBool(Baseline,false)) {CaptureGallery();CaptureOverview(ui,world);}
        }
        Check(world.SectionPerimeterCount==SettlementRules.SectionCount(s),"Section perimeter count changed");
        if(!SessionState.GetBool(Baseline,false))
        {
            for(int i=0;i<8;i++)
            {ui.NavigationUI.Show(NexusPage.Equipment);yield return null;ui.NavigationUI.Show(NexusPage.Nexus);yield return null;}
            Check(revision==world.LivingEnvironmentRevision&&meshes==world.LivingMeshes.Count,"Return recreates presentation meshes");
            File.WriteAllText(Folder+"/navigation-before.json",navigationBefore);
            File.WriteAllText(Folder+"/navigation-after.json",NavigationProjection(s));
            Check(navigationBefore==NavigationProjection(s),"Navigation changes campaign beyond official production timestamps");
            int cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length;
            world.RotateCamera();world.ResetCamera();yield return null;
            Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras,"Camera controls add cameras");
            var quality=typeof(GameQualityProfile).GetMethod("Apply",BindingFlags.Static|BindingFlags.NonPublic);
            GameQualityTier original=GameQualityProfile.Current;
            try
            {
                var summary=new System.Text.StringBuilder("Quality-only rebuild; fixture10; not hardware FPS\n");
                foreach(GameQualityTier tier in new[]{GameQualityTier.Low,GameQualityTier.Medium,GameQualityTier.High})
                {
                    string untouched=JsonUtility.ToJson(s);quality.Invoke(null,new object[]{tier});
                    var rebuild=System.Diagnostics.Stopwatch.StartNew();refresh.Invoke(world,null);rebuild.Stop();
                    Check(untouched==JsonUtility.ToJson(s),"Quality rebuild changes campaign");
                    Check(world.MeshyEnvironmentActive&&world.MeshyWellCount==1,"Quality removes asset integration");
                    summary.AppendLine(tier+": rebuild ms="+rebuild.Elapsed.TotalMilliseconds+"; triangles="+world.LivingTriangleCount+"; renderers="+world.LivingRendererCount);
                    yield return null;yield return null;
                }
                File.WriteAllText(Folder+"/quality-metrics.txt",summary.ToString());
            }
            finally {quality.Invoke(null,new object[]{original});refresh.Invoke(world,null);}
        }
    }
    static string NavigationProjection(GameSaveData save)
    {
        // Returning to Base officially accrues offline production and updates these timestamps.
        // Do not alter that gameplay service to obtain a purely visual test. Fixture has no producers.
        var copy=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
        foreach(var b in copy.nexusBuildings)if(b!=null)b.lastProductionUtcTicks=0;
        return JsonUtility.ToJson(copy);
    }
    static void Finish(bool success,string reason)
    {
        if(ended)return;ended=true;code=success?0:1;Directory.CreateDirectory(Folder);
        File.WriteAllText(Folder+"/"+(SessionState.GetBool(Graphics,false)?"playmode":"headless")+"-result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        GameInput.ForceTouchForTests=false;if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
