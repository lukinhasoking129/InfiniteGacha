using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Real existing arena construction; fixture mission, never the personal campaign.</summary>
[InitializeOnLoad]
public static partial class V107PlayModeChecks
{
    const string Active="V107.Active",Report="V107.Report";
    sealed class FixtureClock : IDungeonClock
    {public DateTime UtcNow=>new DateTime(2026,10,13,12,0,0,DateTimeKind.Utc);}
    static bool started,ended;static int checks,code;static string failure;static double deadline;
    static string Folder=>SessionState.GetString(Report,"Docs/0.107.0/Captures");
    static V107PlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Active,true);SessionState.SetString(Report,"Docs/0.107.0/Captures/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=ended=false;checks=code=0;failure=null;deadline=EditorApplication.timeSinceStartup+360;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(ended)return;
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Fixture timeout");return;}
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(started||!EditorApplication.isPlaying||ui?.StartupUI==null||ui.Expedition==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator task)
    {
        using(GameSaveService.OpenIsolatedValidationStore())
        using(DungeonActivityRules.UseValidationClock(new FixtureClock()))
        while(!ended)
        {
            bool more;object value=null;
            try{more=task.MoveNext();if(more)value=task.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Actual Mines daily arena, Forest/Plains visual fixtures, PBR/LOD/wolf and lifecycle. Windows GPU, not Android/iOS certification.");yield break;}
            yield return value;
        }
    }
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Finish(bool passed,string reason)
    {
        if(ended)return;ended=true;code=passed?0:1;MeshyBiomePresentation.UseLegacyForComparison=false;
        Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static T Field<T>(object target,string name)=>(T)target.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(target);
    static IEnumerator Run(GachaUI ui)
    {
        Directory.CreateDirectory(Folder);V1002Capture.Folder=Folder;
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.ftue=null;save.story=null;save.activeMission=null;
        save.heroes.Clear();save.partyHeroIds.Clear();foreach(var p in save.partyPresets)p.heroIds.Clear();save.tacticsResearchLevel=10;
        typeof(InventoryManager).GetField("heroes",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(ui.inventory,save.heroes);
        for(int i=0;i<5;i++)
        {
            var h=CharacterSliceStage.Sample(i%2!=0);h.instanceId="v107-isolated-"+i;
            h.trust=h.morale=h.courage=h.masterApproval=95;h.level=7;h.fatigue=h.stress=h.trauma=0;
            h.temperament=HeroTemperament.Disciplined;save.heroes.Add(h);save.partyHeroIds.Add(h.instanceId);
        }
        save.highestTowerFloor=Mathf.Max(save.highestTowerFloor,10);
        // Use the current official date rotation, not the obsolete campaign-day path.
        save.dungeons=new DungeonAccountState{rulesVersion=1};
        int key=DungeonActivityRules.Day(DungeonActivityRules.Clock.UtcNow.Ticks);
        for(int seed=1;seed<=5;seed++){save.worldSeed=seed;if(DailyDungeonRules.TypeForDay(DungeonActivityRules.RotationSave(save,false,key))==DailyDungeonType.Mines)break;}
        Check(DailyDungeonRules.TypeForDay(DungeonActivityRules.RotationSave(save,false,key))==DailyDungeonType.Mines,"Isolated deterministic rotation failed");
        ui.StartupUI.DismissForAutomatedTest();ui.inventory.NotifyProgressChanged();ui.NavigationUI.Show(NexusPage.Mission);
        yield return null;yield return null;var tier=GameQualityProfile.Current;V105DomainChecks.Quality(GameQualityTier.Medium);
        ui.Expedition.StartDailyDungeon();Check(ui.Expedition.Run!=null&&ui.Expedition.ArenaOpen,"Mines entry failed "+ui.Expedition.LastMessage);
        ui.Expedition.AcceptBriefing();ui.Expedition.enabled=false;var arena=ui.GetComponent<ExpeditionArenaView>();
        var run=ui.Expedition.Run;Check(run.isDailyDungeon&&run.dailyDungeonType==DailyDungeonType.Mines&&run.battlefield==BattlefieldType.Cavern,"Not an actual daily Mines mission");
        var briefing=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/MissionBriefingPopup");if(briefing!=null)briefing.gameObject.SetActive(false);
        var metrics=new StringBuilder("Actual existing arena pipeline, Medium Windows Editor. Simulation held after briefing. Forest/Plains are isolated visual clones, not new dungeon types. Not FPS/device/animation certification.\n");
        metrics.AppendLine(SystemInfo.graphicsDeviceName+" / "+SystemInfo.processorType);
        try
        {
            foreach(var field in new[]{BattlefieldType.Cavern,BattlefieldType.Forest,BattlefieldType.OpenPlains})
            {
                var fixture=field==BattlefieldType.Cavern?run:JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(run));fixture.battlefield=field;
                int colliderBaseline=-1;
                foreach(bool before in new[]{true,false})
                {
                    arena.Close();yield return null;yield return null;MeshyBiomePresentation.UseLegacyForComparison=before;
                    var timer=System.Diagnostics.Stopwatch.StartNew();arena.Open(fixture,false);timer.Stop();yield return null;yield return null;
                    metrics.AppendLine(field+" "+(before?"before":"after")+" Open CPU ms="+timer.Elapsed.TotalMilliseconds.ToString("F3"));
                    string unchanged=JsonUtility.ToJson(fixture);int checksum=MissionReplayRules.Checksum(fixture),rng=save.randomState;
                    var world=Field<GameObject>(arena,"world");var props=world.GetComponentsInChildren<MeshyBiomeProp>(true);
                    int colliders=world.GetComponentsInChildren<Collider>(true).Length;
                    if(before)colliderBaseline=colliders;else Check(colliders==colliderBaseline,"Visual replacement changes collider count");
                    if(before)Check(props.Length==0,"Baseline contains candidate props");
                    else
                    {
                        Check(props.Length>0,"Biome has no native props "+field);
                        var expected=field==BattlefieldType.Cavern?new[]{MeshyBiomeKind.MineCrystal,MeshyBiomeKind.MineCart,MeshyBiomeKind.MineTower}:
                            field==BattlefieldType.Forest?new[]{MeshyBiomeKind.ForestTree,MeshyBiomeKind.ForestLog}:new[]{MeshyBiomeKind.PlainsGrass,MeshyBiomeKind.PlainsRocks};
                        foreach(var kind in expected)Check(props.Any(p=>p.Kind==kind),"Missing biome visual "+kind);
                        Check(props.All(p=>p.GetComponentsInChildren<Collider>(true).Length==0),"Props change native navigation");
                        Check(arena.TacticalNavigationReady,"Native collider/navmesh pipeline lost");
                    }
                    metrics.AppendLine(field+" "+(before?"before":"after")+" colliders="+world.GetComponentsInChildren<Collider>(true).Length+" props="+props.Length+" nodes="+world.GetComponentsInChildren<Transform>(true).Length);
                    CaptureArena(ui,arena,fixture,field+"-"+(before?"Before":"After"),1920,1080);
                    if(!before&&field==BattlefieldType.Cavern)
                    {
                        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
                        {CaptureArena(ui,arena,fixture,"Mines-Daily",size.x,size.y);GC.Collect();yield return null;}
                    }
                    Check(unchanged==JsonUtility.ToJson(fixture)&&checksum==MissionReplayRules.Checksum(fixture),"Render changes mission/replay");
                    Check(rng==save.randomState,"Render consumes campaign RNG");GC.Collect();yield return null;
                }
            }
            arena.Close();yield return null;yield return null;
            foreach(var field in new[]{BattlefieldType.Cavern,BattlefieldType.Forest,BattlefieldType.OpenPlains})
            {
                var fixture=JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(run));fixture.battlefield=field;
                int count=-1;
                for(int i=0;i<3;i++)
                {
                    arena.Open(fixture,false);yield return null;
                    int nodes=Field<GameObject>(arena,"world").GetComponentsInChildren<Transform>(true).Length;
                    Check(count<0||nodes==count,"Repeated opening grows world");count=nodes;
                    arena.Close();yield return null;yield return null;
                    Check(UnityEngine.Object.FindObjectsOfType<MeshyBiomeProp>().Length==0,"Prop survives closed arena");
                }
            }
            var gallery=CheckGallery(metrics);while(gallery.MoveNext())yield return gallery.Current;
            File.WriteAllText(Folder+"/metrics.txt",metrics.ToString());
        }
        finally{MeshyBiomePresentation.UseLegacyForComparison=false;arena.Close();V105DomainChecks.Quality(tier);}
    }
    static void CaptureArena(GachaUI ui,ExpeditionArenaView arena,MissionRun run,string label,int width,int height)
    {
        V1002Capture.Save(ui,label,width,height,()=>
        {
            arena.RenderState(run,false);
            typeof(ExpeditionArenaView).GetMethod("RefreshArenaViewport",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(arena,null);
            var camera=Field<Camera>(arena,"arenaCamera");camera.Render();
        });
    }
}
