using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V055PlayModeChecks
{
    const string Active="V055.Play.Active";
    static bool started,finished; static int code,checks; static double deadline;
    static string folder,error; static Canvas canvas;
    static V055PlayModeChecks() { if(SessionState.GetBool(Active,false)) Subscribe(); }
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
        SessionState.SetBool(Active,true); EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        deadline=EditorApplication.timeSinceStartup+850; started=finished=false; checks=0; error=null;
        EditorApplication.update-=Tick; EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe; Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type)
    { if(!finished && (type==LogType.Error || type==LogType.Exception || type==LogType.Assert)) error=text; }
    static void Check(bool value,string text) { checks++; if(!value) throw new InvalidOperationException(text); }
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying) { SessionState.EraseBool(Active); EditorApplication.update-=Tick; EditorApplication.Exit(code); return; }
        if(!finished && (error != null || EditorApplication.timeSinceStartup>deadline)) { Finish(false,error ?? "timeout"); return; }
        if(started || !EditorApplication.isPlaying) return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();
        if(ui==null || ui.StartupUI==null || ui.GetComponent<WorldDialogueController>()==null) return;
        started=true; ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(!finished) {
            bool more; object next=null;
            try { more=work.MoveNext(); if(more) next=work.Current; }
            catch(Exception e) { Debug.LogException(e); Finish(false,e.Message); yield break; }
            if(!more) { Finish(true,"24 world/scenes completed"); yield break; }
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder="Docs/0.55.0/"+(GameInput.TouchMode?"TouchSim":"PC"); Directory.CreateDirectory(folder);
        canvas=ui.gemsText.GetComponentInParent<Canvas>();
        var dialogue=ui.GetComponent<WorldDialogueController>(); dialogue.enabled=false;
        var guide=ui.GetComponent<FtueController>(); guide.enabled=false;
        var field=typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic);
        foreach(int seed in V055DomainChecks.Seeds) {
            var save=V055DomainChecks.Fixture(seed); field.SetValue(null,save);
            var hero=WorldNamedHeroRules.Resolve(save,WorldContent.Named.roles[0]); save.heroes.Add(hero);
            ui.inventory.GetType().GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.inventory,null);
            ui.gacha.GetType().GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.gacha,null);
            ui.Party.Initialize(ui.inventory); ui.currency.RefreshFromSave(); ui.StartupUI.DismissForAutomatedTest();
            ui.NavigationUI.Show(NexusPage.Nexus); yield return null;
            File.WriteAllText(Path.Combine(folder,"world-"+seed+".json"),JsonUtility.ToJson(save.worldIdentity,true));
            foreach(var scene in WorldContent.Story.scenes) {
                V055DomainChecks.PrepareScene(save,scene,hero); int rng=save.randomState;
                Check(WorldStoryRules.Queue(save,scene.trigger,save.highestTowerFloor,hero) && dialogue.OpenPending(),"Cannot open "+scene.id);
                yield return null; Click("StoryText"); Click("StoryNext"); yield return null; Click("StoryText");
                string name=seed+"-"+scene.id;
                Capture(name,1920,1080); Capture(name,1280,720); Capture(name,2556,1179);
                if(scene.id=="first-encounter") { Capture(name,2520,1080); Capture(name,2360,1640); }
                var recipient=hero.isAlive?hero:WorldStoryRules.Leader(save); int trust=recipient.trust;
                Click("StoryChoice_listen"); yield return null;
                Check(!dialogue.Visible && recipient.trust==Math.Min(100,trust+3) && save.randomState==rng,"Choice/close/RNG broken");
            }
            dialogue.ShowLog(); yield return null; Capture(seed+"-log",1920,1080); Click("LogClose"); yield return null;
            // Exercise skip and typewriter speed via real pointer, not direct callbacks.
            var other=WorldNamedHeroRules.Resolve(save,WorldContent.Named.roles[1]); save.heroes.Add(other);
            Check(WorldStoryRules.Queue(save,"first_named",10,other) && dialogue.OpenPending(),"Other role first encounter missing");
            yield return null; float speed=save.story.charactersPerSecond; Click("StorySpeed");
            Check(save.story.charactersPerSecond != speed,"Speed button failed");
            Click("StorySkip"); Check(!dialogue.Visible,"Skip blocked"); yield return null;
            // Automatic observer path (no arbitrary queue): a real refusal notification.
            save.story.completed.Remove("refusal"); dialogue.enabled=true;
            GameEventBus.Publish(new HeroReactionRequested(other.instanceId,HeroReactionKind.Refusal));
            yield return new WaitForSecondsRealtime(.4f);
            Check(dialogue.Visible && save.story.activeScene=="refusal","Refusal observer not wired");
            Click("StorySkip"); dialogue.enabled=false; yield return null;
            dialogue.enabled=true; yield return new WaitForSecondsRealtime(.35f);
            Check(!dialogue.Visible,"Unexpected repeated scene after completion");
            Click("WorldStories"); yield return null; Capture(seed+"-menu-log",2556,1179); Click("LogClose");
            dialogue.enabled=false; yield return null;
            ui.NavigationUI.Show(NexusPage.Altar); yield return null;
            Click("Probabilities"); yield return null; Capture(seed+"-summon-rates",1920,1080); Capture(seed+"-summon-rates",2556,1179);
            ui.NavigationUI.Show(NexusPage.Nexus); yield return null;
        }
        File.WriteAllText(Path.Combine(folder,"checks.txt"),"PASS "+checks+"\n24 scenes, three seeds; pointer raycasts; captured real Unity Canvas/portraits.\nMobile = simulated pointer/aspect, not device certification.\n");
    }
    static void Click(string name)
    {
        Canvas.ForceUpdateCanvases();
        foreach(var button in UnityEngine.Object.FindObjectsOfType<Button>()) {
            if(button.name != name || !button.interactable) continue;
            var root=button.GetComponentInParent<Canvas>().rootCanvas;
            var pos=RectTransformUtility.WorldToScreenPoint(root.worldCamera,button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var pointer=new PointerEventData(EventSystem.current){position=pos,pointerId=GameInput.TouchMode?0:-1,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>(); EventSystem.current.RaycastAll(pointer,hits);
            Check(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==button.gameObject,"Pointer blocked: "+name);
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler); return;
        }
        throw new InvalidOperationException("Missing button "+name);
    }
    static void Finish(bool pass,string text)
    { if(finished) return; finished=true; code=pass?0:1; Debug.Log("V055_PLAYMODE_"+(pass?"PASS ":"FAIL ")+text); EditorApplication.isPlaying=false; }
}
