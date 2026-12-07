using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// Actual arena + HUD + pooled overlay; controlled HP facts, not a live-match benchmark.
[InitializeOnLoad]
public static partial class V120PlayModeChecks
{
    const string Key="V120.Active";
    static IEnumerator work;static IDisposable isolated;static bool ended;static int exit,checks;static string error;static double deadline;
    static string Folder=>SessionState.GetString(Key+".Output","");
    static bool Candidate=>SessionState.GetBool(Key+".Candidate",false);
    static bool TouchReview=>SessionState.GetBool(Key+".Touch",false);
    static V120PlayModeChecks(){if(SessionState.GetBool(Key,false))Subscribe();}
    public static void RunBaselineBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    public static void RunTouchBatch()=>Begin(true,true);
    static void Begin(bool candidate,bool touch=false)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        if(!candidate&&File.Exists("Docs/0.120.0/baseline-frozen.txt"))throw new InvalidOperationException("Reference frozen; never regenerate before from candidate");
        SessionState.SetBool(Key,true);SessionState.SetBool(Key+".Candidate",candidate);SessionState.SetBool(Key+".Touch",touch);
        SessionState.SetString(Key+".Output","Docs/0.120.0/Comparison/"+(touch?"Touch":candidate?"Candidate":"Baseline")+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(Folder);Subscribe();EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){work=null;ended=false;exit=checks=0;error=null;deadline=EditorApplication.timeSinceStartup+420;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;}
    static void Log(string text,string stack,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert))error=text;}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Key);EditorApplication.update-=Tick;Application.logMessageReceived-=Log;EditorApplication.Exit(exit);return;}
        if(ended)return;if(error!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,error??"Deadline");return;}if(!EditorApplication.isPlaying)return;
        try{if(work==null){isolated=GameSaveService.OpenIsolatedValidationStore();work=Sequence(Run());}if(!work.MoveNext())Finish(true,"Real arena/HUD/overlay; controlled HP facts at20fps. Silent evidence, not live match/FPS/device certification.");}
        catch(Exception e){Finish(false,e.ToString());}
    }
    static void Finish(bool ok,string reason)
    {
        if(ended)return;ended=true;exit=ok?0:1;(work as IDisposable)?.Dispose();work=null;isolated?.Dispose();isolated=null;
        File.WriteAllText(Folder+"/result.txt",(ok?"PASS ":"FAIL ")+checks+"\n"+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
    static IEnumerator Sequence(IEnumerator source){try{while(source.MoveNext()){if(source.Current is IEnumerator child){var nested=Sequence(child);try{while(nested.MoveNext())yield return nested.Current;}finally{(nested as IDisposable)?.Dispose();}}else yield return source.Current;}}finally{(source as IDisposable)?.Dispose();}}
    static IEnumerator Frame(){int start=Time.frameCount;while(Time.frameCount==start)yield return null;}
    static IEnumerator Run()
    {
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.tacticsResearchLevel=10;
        GameInput.ForceTouchForTests=TouchReview;
        var quality=GameQualityProfile.Current;V105DomainChecks.Quality(GameQualityTier.Low);
        var host=new GameObject("V120 isolated arena");var node=new GameObject("V120 UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));node.layer=5;
        var canvas=node.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=node.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
        var controller=host.AddComponent<ExpeditionController>();controller.enabled=false;var arena=host.AddComponent<ExpeditionArenaView>();arena.Initialize(controller,canvas,Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        typeof(ExpeditionController).GetField("arena",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(controller,arena);
        var fx=host.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);fx.BeginValidationSampling();
        var run=Fixture();save.activeMission=run;arena.Open(run);fx.BindForValidation(arena,run,arena.AudioCamera);fx.ResetPresentation();
        var captureNode=new GameObject("V120 evidence only camera");var capture=captureNode.AddComponent<Camera>();capture.enabled=false;capture.cullingMask=1<<5;capture.clearFlags=CameraClearFlags.SolidColor;capture.backgroundColor=Color.black;
        var target=WorldRenderTarget.Create(1280,720,"V120 HUD evidence");capture.targetTexture=target;var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
        var overlay=fx.GetComponentInChildren<Canvas>();canvas.renderMode=overlay.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=overlay.worldCamera=capture;canvas.planeDistance=1;overlay.planeDistance=2;
        scaler.enabled=false;canvas.scaleFactor=2f/3;var os=overlay.GetComponent<CanvasScaler>();os.enabled=false;overlay.scaleFactor=2f/3;
        var trace=new StringBuilder("frame,hp,maxHp,selected,checksum,numbers,dropped\n");var tape=new StringBuilder();int originalRate=Time.captureFramerate;
        Directory.CreateDirectory(Folder+"/Frames");
        try
        {
            Time.captureFramerate=20;yield return Frame();yield return Frame();
            for(int f=0;f<(TouchReview?0:160);f++)
            {
                Author(run,f);bool paused=f>=95&&f<110;string logical=JsonUtility.ToJson(run);int rng=save.randomState;
                fx.TickForValidation(.05f,paused);arena.RenderState(run,paused);var camera=arena.AudioCamera;
                Vector3 focus=arena.PresentationPosition(run.heroes[2])+Vector3.up*.7f;camera.orthographic=true;camera.orthographicSize=7.2f;camera.transform.position=focus+new Vector3(3,5,-8);camera.transform.LookAt(focus);camera.Render();
                Canvas.ForceUpdateCanvases();arena.CombatHud.Layout();fx.CompleteWeaponMotionForValidation();
                if(Folder.StartsWith("Docs/0.120.1/",StringComparison.Ordinal))V1201PlayModeChecks.RecordFrame(fx,f);
                capture.Render();WorldTextureReadback.Into(target,pixels);
                File.WriteAllBytes(Folder+"/Frames/"+f.ToString("D4")+".jpg",pixels.EncodeToJPG(85));
                if(f==23||f==44||f==75||f==128)File.WriteAllBytes(Folder+"/Frame-"+f+".png",pixels.EncodeToPNG());
                Check(logical==JsonUtility.ToJson(run)&&rng==save.randomState,"Presentation mutated HP fixture/RNG");
                string hash=GameSaveDiskStore.Hash(logical);tape.Append(hash);trace.AppendLine(f+","+run.heroes[0].hp+","+run.heroes[0].maxHp+","+run.selectedEnemyId+","+hash+","+fx.ProducedNumbers+","+fx.DroppedNumbers);
                yield return Frame();
            }
            File.WriteAllText(Folder+"/trace.csv",trace.ToString());File.WriteAllText(Folder+"/logical-tape.sha256",GameSaveDiskStore.Hash(tape.ToString()));
            if(Candidate)yield return CandidateChecks(host,node,controller,arena,fx,run,capture,canvas,overlay);
        }
        finally{Time.captureFramerate=originalRate;arena.Close();capture.targetTexture=null;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(pixels);UnityEngine.Object.DestroyImmediate(captureNode);UnityEngine.Object.DestroyImmediate(host);UnityEngine.Object.DestroyImmediate(node);V105DomainChecks.Quality(quality);GameInput.ForceTouchForTests=false;}
    }
    static IEnumerator CandidateChecks(GameObject host,GameObject node,ExpeditionController controller,ExpeditionArenaView arena,CombatPresentationController fx,MissionRun run,Camera capture,Canvas canvas,Canvas overlay)
    {yield return ValidateCandidate(host,node,controller,arena,fx,run,capture,canvas,overlay);if(Folder.StartsWith("Docs/0.120.1/",StringComparison.Ordinal))yield return V1201PlayModeChecks.Validate(node,controller,arena,fx,run,capture,canvas,overlay);}
    static MissionRun Fixture()
    {
        var run=new MissionRun{floor=1,phase=MissionPhase.Active,briefingAcknowledged=true,weather=MissionWeather.Clear,timeOfDay=MissionTimeOfDay.Day,battlefield=BattlefieldType.OpenPlains};
        for(int i=0;i<5;i++){var h=V115DomainChecks.Sample(i==1?HeroWeapon.Mace:HeroWeapon.LongSword);h.id="life-hero-"+i;h.name="Aliado "+(i+1);h.hp=h.maxHp=100;h.x=(i-2)*1.6f;run.heroes.Add(h);var e=V115DomainChecks.Sample(HeroWeapon.Sword);e.id="life-enemy-"+i;e.name=i==4?"Chefe de teste":"Alvo "+(i+1);e.enemy=true;e.enemyCommander=i==4;e.hp=e.maxHp=i==4?1800:100;e.x=h.x;e.z=-3;run.enemies.Add(e);}
        run.controlledId=run.heroes[0].id;run.selectedEnemyId=run.enemies[0].id;return run;
    }
    static void Hit(MissionRun run,int i,int amount,bool crit=false)
    {
        var h=run.heroes[i];var e=run.enemies[i];h.hp=Mathf.Max(0,h.hp-amount);e.hp=Mathf.Max(0,e.hp-amount);h.attackEffect=.18f;h.lastTargetId=e.id;
        GameEventBus.Publish(new HeroHit(1,h.id,e.id,amount));if(crit)GameEventBus.Publish(new CriticalHit(1,h.id,e.id,amount));
        GameEventBus.Publish(new HeroHit(1,e.id,h.id,amount));
    }
    static void Author(MissionRun run,int f)
    {
        foreach(var h in run.heroes)h.attackEffect=Mathf.Max(0,h.attackEffect-.05f);
        if(f==20)Hit(run,0,28);if(f==24)Hit(run,0,14);if(f==28)Hit(run,0,19,true);
        if(f==34)run.heroes[0].hp+=18;if(f==50){run.heroes[0].maxHp=150;run.heroes[0].hp=90;}
        if(f==60)run.selectedEnemyId=run.enemies[4].id;
        if(f>=66&&f<=84&&f%6==0)for(int i=0;i<5;i++)Hit(run,i,7,i==2);
        if(f==90){run.heroes[0].hp=0;run.heroes[0].nearDeath=true;run.heroes[0].bleedOutTime=18;}
        if(f==114){run.heroes[0].nearDeath=false;run.heroes[0].dead=true;}
        if(f==125)Hit(run,4,60,true);if(f==140)run.selectedEnemyId=run.enemies[1].id;
        run.elapsed=(f+1)*.05f;
    }
}
