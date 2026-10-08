using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V076PlayModeChecks
{
    const string Flag="V076.Active", Graphics="V076.Graphics";
    static bool started,finished; static int checks,code; static double deadline; static string failure;
    static V076PlayModeChecks() { if(SessionState.GetBool(Flag,false))Subscribe(); }
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation isolation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type) { if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=text; }
    static void Check(bool value,string reason) { checks++;if(!value)throw new InvalidOperationException(reason); }
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Agenda controls, login, weekly, codex, arc event and consent/export in actual PlayMode");yield break;}yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s=GameSaveService.Current;var fixture=V076DomainChecks.Fixture(new V076DomainChecks.Clock());
        s.heroes=fixture.heroes;s.partyHeroIds=fixture.partyHeroIds;s.partyPresets=fixture.partyPresets;s.nexusBuildings=fixture.nexusBuildings;s.settlement=fixture.settlement;
        s.tutorialCompleted=true;s.ftue=null;s.story=null;s.highestTowerFloor=8;s.returnLoop=null;s.gold=s.nexusMaterials=0;s.gems=100;s.testMode=false;
        ReturnRules.Install(s,DungeonActivityRules.Clock);ui.Party.Initialize(ui.inventory);ui.StartupUI.DismissForAutomatedTest();ui.NavigationUI.Show(NexusPage.Nexus);
        yield return null;yield return new WaitForSecondsRealtime(1.1f);ui.NavigationUI.AudioWorldView.enabled=false;
        var hub=ui.GetComponent<ReturnHubUI>();Check(hub!=null,"Agenda missing");
        Capture(ui,"Nexus-Goals");
        if(Find("OpenReturnHub")!=null)Click("OpenReturnHub");
        else
        {
            // REMAKE 05 folds the old duplicate dock into the Base goal widget.
            // Follow its actual two-step UI route, not hub.Open() directly.
            Click("BaseObjectives");yield return null;Click("BaseReturnAgenda");
        }
        yield return null;yield return null;Check(hub.Visible,"Agenda does not open");Capture(ui,"Daily");
        Click("LoginAction",0);yield return null;Check(s.returnLoop.streak==1&&s.returnLoop.loginClaimed,"Touch login not credited");
        Click("PeriodAction");yield return null;Check(Find("Period").GetComponentInChildren<Text>().text==GameText.Get("return.weekly"),"Weekly switch failed");Capture(ui,"Weekly");
        Click("ReturnTab1",0);yield return null;Capture(ui,"Codex");Click("CategoryAction");yield return null;
        Check(Find("Category").GetComponentInChildren<Text>().text==GameText.Get("return.category.monster"),"Codex category failed");
        Click("ReturnTab2");yield return null;Capture(ui,"Arc-Event");
        Click("ReturnTab3",0);yield return null;Check(!s.returnLoop.telemetryOptIn,"Telemetry enabled by default");Click("ConsentAction",0);yield return null;
        Check(s.returnLoop.telemetryOptIn,"Consent failed");int rng=s.randomState;
        GameEventBus.Publish(new GemSpent(10,"research"));GameEventBus.Publish(new HeroDied(8,"opaque"));GameEventBus.Publish(new FloorCleared(8));
        GameEventBus.Publish(new FtueMetricRecorded("first_floor","completed",180));
        Check(s.returnLoop.telemetry.Count==4 && s.returnLoop.telemetry.Any(r=>r.kind=="gems_spent"&&r.value==10),"Typed telemetry integration");
        Click("ReturnTab3");yield return null;Capture(ui,"Telemetry");
        string exportDir=LocalReturnTelemetry.ExportDirectory;
        var before=Directory.Exists(exportDir)?Directory.GetFiles(exportDir,"local-metrics-*.csv"):new string[0];
        Click("ExportAction");yield return null;
        string created=Directory.GetFiles(exportDir,"local-metrics-*.csv").Except(before).Single();
        Check(File.ReadAllText(created).Contains("gems_spent"),"UI export missing records");
        // Only the one file this isolated run created, not earlier user exports.
        File.Delete(created);
        if(Directory.GetFiles(exportDir).Length==0)Directory.Delete(exportDir);
        Click("ConsentAction");yield return null;Check(!s.returnLoop.telemetryOptIn&&s.returnLoop.telemetry.Count==0,"Consent revoke failed");
        Check(s.randomState==rng,"UI/telemetry changed RNG");Click("CloseReturnHub");yield return null;Check(!hub.Visible,"Close failed");
        s.highestTowerFloor=4;hub.Open();yield return null;Check(Find("Locked")!=null,"Unlock not explained");hub.Close();yield return null;
        s.highestTowerFloor=8;
        foreach(string locale in new[]{"en",GameText.PseudoLocale})
        {GameText.SetLocale(locale,false);hub.Open();yield return null;Capture(ui,"Daily-"+locale);Click("CloseReturnHub",0);yield return null;}
        GameText.SetLocale("pt-BR",false);
    }
    static GameObject Find(string name)=>UnityEngine.Object.FindObjectsOfType<Transform>().FirstOrDefault(t=>t.name==name&&t.gameObject.activeInHierarchy)?.gameObject;
    static void Click(string name,int pointer=-1)
    {
        var b=Find(name)?.GetComponent<Button>();Check(b!=null&&b.interactable,"Button unavailable "+name);
        var data=new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left};
        if(SessionState.GetBool(Graphics,false))
        {
            Canvas.ForceUpdateCanvases();var c=b.GetComponentInParent<Canvas>().rootCanvas;
            data.position=RectTransformUtility.WorldToScreenPoint(c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera,b.transform.TransformPoint(((RectTransform)b.transform).rect.center));
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);Check(hits.Count>0&&hits[0].gameObject.transform.IsChildOf(b.transform),"Occluded "+name+": "+(hits.Count==0?"none":hits[0].gameObject.name));
        }
        ExecuteEvents.Execute(b.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Capture(GachaUI ui,string name)
    {
        if(!SessionState.GetBool(Graphics,false))return;Directory.CreateDirectory("Docs/0.76.0/Captures");
        CaptureSizes(ui.gemsText.GetComponentInParent<Canvas>(),name);
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success?0:1;Directory.CreateDirectory("Docs/0.76.0");
        File.WriteAllText("Docs/0.76.0/"+(SessionState.GetBool(Graphics,false)?"ui-result.txt":"playmode-result.txt"),(success?"PASS ":"FAIL ")+checks+"\n"+reason);
        Debug.Log("V076_PLAY_"+(success?"PASS ":"FAIL ")+checks+" "+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
