using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[InitializeOnLoad]
public static partial class V053PlayModeChecks
{
    const string Key="V053.Impact.Play.Active";
    static bool started,finished;static int code,checks;static double deadline;
    static V053PlayModeChecks(){if(SessionState.GetBool(Key,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        Directory.CreateDirectory("Docs/0.53.0/Captures");SessionState.SetBool(Key,true);started=finished=false;
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){deadline=EditorApplication.timeSinceStartup+1200;EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying){SessionState.EraseBool(Key);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(EditorApplication.timeSinceStartup>deadline){Finish(false,"timeout");return;}
        if(started || !EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null || ui.StartupUI==null || CombatPresentationController.Instance==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(true)
        {
            bool more;object next=null;try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Checks: "+checks);yield break;}yield return next;
        }
    }
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    static IEnumerator Run(GachaUI ui)
    {
        yield return null;Canvas canvas=ui.gemsText.GetComponentInParent<Canvas>();var fx=CombatPresentationController.Instance;
        var prefs=CombatPresentationPreferences.Ensure(GameSaveService.Current);
        ui.StartupUI.ShowForAutomatedTest(true);ui.StartupUI.OpenImpactSettings();yield return null;
        var buttons=canvas.transform.Find("StartupScreen/SettingsPanel/ImpactPanel").GetComponentsInChildren<Button>();
        Check(buttons.Length==5,"Four toggles and Back missing");
        for(int i=0;i<4;i++){buttons[i].onClick.Invoke();buttons[i].onClick.Invoke();}
        string json=JsonUtility.ToJson(GameSaveService.Current);var copy=JsonUtility.FromJson<GameSaveData>(json);
        Check(copy.saveVersion==GameSaveData.LatestVersion && copy.combatPresentation.enabled==prefs.enabled,"Preferences roundtrip failed");
        foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
        {
            GameText.SetLocale(locale,false);ui.StartupUI.CloseImpactSettings();ui.StartupUI.OpenImpactSettings();yield return null;
            foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
                Capture("Docs/0.53.0/Captures/Settings-"+locale+"-"+size.x+"x"+size.y+".png",size.x,size.y);
            foreach(var text in canvas.transform.Find("StartupScreen/SettingsPanel/ImpactPanel").GetComponentsInChildren<Text>())
                Check(text.cachedTextGenerator.characterCountVisible+1>=text.text.Length,"Settings caption truncated: "+text.name);
        }
        GameText.SetLocale("pt-BR",false);ui.StartupUI.CloseImpactSettings();ui.StartupUI.DismissForAutomatedTest();
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.partyHeroIds.Clear();
        for(int i=0;i<5;i++)
        {
            var hero=ModularCharacterChecks.ReviewHero(i%2==1);hero.instanceId="p13-video-"+i;hero.trust=hero.morale=hero.courage=95;
            hero.temperament=HeroTemperament.Disciplined;save.heroes.Add(hero);save.partyHeroIds.Add(hero.instanceId);
        }
        ui.inventory.NotifyProgressChanged();ui.Expedition.StartOrResume();Check(ui.Expedition.Run!=null && ui.Expedition.ArenaOpen,"Combat unavailable");
        var enter=canvas.transform.Find("ExpeditionScreen/MissionBriefingPopup/Enter");if(enter!=null && enter.gameObject.activeInHierarchy)enter.GetComponent<Button>().onClick.Invoke();
        ui.Expedition.enabled=false;fx.BeginValidationSampling();var arena=ui.GetComponent<ExpeditionArenaView>();
        fx.BindForValidation(arena,ui.Expedition.Run,ui.Expedition.AudioCamera);
        var animator=arena.PresentationActorForValidation(ui.Expedition.Run.heroes[0].id);
        Check(animator!=null,"Modular actor unavailable");int previousPose=animator.PoseUpdates;
        fx.TickForValidation(.12f);arena.RenderState(ui.Expedition.Run,false);
        Check(animator.PoseUpdates>previousPose,"Arena did not advance the modular pose");
        previousPose=animator.PoseUpdates;fx.TimeSource.HitStop(.06f);fx.TickForValidation(.02f);arena.RenderState(ui.Expedition.Run,false);
        Check(animator.PoseUpdates==previousPose,"Hit stop did not freeze actor animation");
        string initial=JsonUtility.ToJson(ui.Expedition.Run);int rng=save.randomState;float scale=Time.timeScale;int beforeHash=0,afterHash=0;
        var samples=new string[150];var hits=new List<HeroHit>[150];var criticals=new List<CriticalHit>[150];
        List<HeroHit> currentHits=null;List<CriticalHit> currentCriticals=null;
        Action<HeroHit> captureHit=e=>{if(currentHits!=null)currentHits.Add(e);};
        Action<CriticalHit> captureCritical=e=>{if(currentCriticals!=null)currentCriticals.Add(e);};
        GameEventBus.Subscribe(captureHit);GameEventBus.Subscribe(captureCritical);
        for(int pass=0;pass<2;pass++)
        {
            prefs.enabled=pass==1;prefs.reduceShake=prefs.reduceFlashes=prefs.noBlood=false;
            fx.ResetPresentation();var run=JsonUtility.FromJson<MissionRun>(initial);save.activeMission=run;arena.Open(run,false);
            fx.BindForValidation(arena,run,ui.Expedition.AudioCamera);
            // ReleaseWorld destroys the previous native NavMesh on end-of-frame.
            // Both passes must begin after that teardown, not beside the old mesh.
            yield return null;yield return null;
            string label=pass==0?"Before":"After",folder="ReviewWork/v053-"+label;Directory.CreateDirectory(folder);
            for(int frame=0;frame<150;frame++)
            {
                if(pass==0)
                {
                    currentHits=hits[frame]=new List<HeroHit>();currentCriticals=criticals[frame]=new List<CriticalHit>();
                    if(run.phase==MissionPhase.Active)MissionSimulation.Step(run,.05f,0,0,false,frame%29==0,true);
                    samples[frame]=JsonUtility.ToJson(run);currentHits=null;currentCriticals=null;
                }
                else
                {
                    // A/B art review plays the exact same recorded logical samples.
                    // Live NavMesh caches use wall time, so two separately simulated films are not an A/B fixture.
                    run=JsonUtility.FromJson<MissionRun>(samples[frame]);save.activeMission=run;fx.BindForValidation(arena,run,ui.Expedition.AudioCamera);
                    foreach(var hit in hits[frame])GameEventBus.Publish(hit);
                    foreach(var critical in criticals[frame])GameEventBus.Publish(critical);
                }
                int untouched=MissionReplayRules.Checksum(run);
                fx.TickForValidation(1f/30f);arena.RenderState(run,false);fx.ApplyCameraForValidation();
                Check(MissionReplayRules.Checksum(run)==untouched,"Presentation mutated a recorded logical frame");
                // Supplement cue sheets exercise existing display hooks; never change HP or command state.
                if(pass==1 && frame==35)foreach(var kind in (CombatFxKind[])Enum.GetValues(typeof(CombatFxKind)))fx.NumberForValidation(arena.PresentationPosition(run.heroes[0])+Vector3.up*2.2f,12,kind);
                if(pass==1 && frame==65)GameEventBus.Publish(new SkillAwakened(run.heroes[0].id,"Compostura"));
                yield return null;
                Capture(folder+"/frame-"+frame.ToString("D4")+".png",1280,720);
                if(frame==35 || frame==65)Capture("Docs/0.53.0/Captures/Combat-"+label+"-"+frame+".png",1920,1080);
                Check(fx.ActiveParticles<=fx.ParticleLimit && fx.SpawnedThisFrame<=fx.FrameSpawnLimit,"Runtime VFX cap exceeded");
            }
            File.WriteAllText("Docs/0.53.0/video-state-"+label+".json",JsonUtility.ToJson(run,true));
            if(pass==0)beforeHash=MissionReplayRules.Checksum(run);else afterHash=MissionReplayRules.Checksum(run);
        }
        GameEventBus.Unsubscribe(captureHit);GameEventBus.Unsubscribe(captureCritical);
        Check(beforeHash==afterHash,"Video on/off simulation mismatch: "+beforeHash+" / "+afterHash);Check(save.randomState==rng && Time.timeScale==scale,"VFX changed logical RNG/time");
        Check(fx.ProcessedHits>0,"No real combat hits presented");
        Check(fx.GetComponentsInChildren<TextMeshProUGUI>(true).Length==fx.Profile.pcNumbers+1,"TMP pool unbounded");
        File.WriteAllText("Docs/0.53.0/playmode-results.txt","Checks: "+checks+"\nBefore/after simulation hash: "+beforeHash+"\nActual hits presented: "+fx.ProcessedHits+
            "\nPeak particles: "+fx.PeakParticles+"\nPeak spawn/frame: "+fx.PeakSpawnedPerFrame+"\nVideo: identical recorded logical samples/events; independent on/off simulation is in determinism.csv\nMobile images: Windows aspect simulations, not devices\n");
        Debug.Log("[V053 PlayMode] PASS: "+checks);
    }
    static void Finish(bool success,string message){if(finished)return;finished=true;code=success?0:1;Debug.Log("[V053 PlayMode] "+message);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
}
