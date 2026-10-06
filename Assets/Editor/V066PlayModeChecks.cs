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
public static partial class V066PlayModeChecks
{
    const string Flag="V066.Play.Active";
    static bool started,finished;
    static int code,checks;
    static double deadline;
    static string failure,folder;
    static Canvas canvas;
    static V066PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag,true);EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=message;}
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null||ui.StartupUI==null||ui.NavigationUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Demand cards, preparation, action routing, live progress, PT/EN/pseudo");yield break;}yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder=Path.GetFullPath("Docs/0.66.0/Captures-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.ftue=null;save.story=null;save.gems=1000;save.gold=10000;
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        var rest=V066DomainChecks.Hero("rest","Davi","Rest");rest.fatigue=56;rest.stress=55;rest.trauma=20;rest.deploymentDemandTarget=45;
        var train=V066DomainChecks.Hero("train","Nilo","Training");train.trainingSessions=2;train.deploymentDemandTarget=5;
        var rival=V066DomainChecks.Hero("rival","Ivo","Rival");
        var trust=V066DomainChecks.Hero("trust","Lia","Trust");trust.deploymentDemandText="exige que a opinião sobre o Mestre alcance 53";
        rival.deploymentDemandHeroId=trust.instanceId;
        save.heroes.Clear();save.heroes.AddRange(new[]{rest,train,rival,trust});save.partyHeroIds.Clear();save.partyHeroIds.Add(trust.instanceId);save.partyHeroIds.Add(rival.instanceId);
        save.partyPresets[save.activePartyIndex].heroIds=new List<string>{trust.instanceId,rival.instanceId};
        ui.currency.RefreshFromSave();ui.StartupUI.DismissForAutomatedTest();canvas=ui.gemsText.GetComponentInParent<Canvas>();
        ui.NavigationUI.Show(NexusPage.Heroes);yield return null;yield return null;
        Check(trust.deploymentRefusalCount==0&&save.missionsStarted==0,"UI generated a refusal/mission instead of displaying known demands");
        var collection=HeroRosterTestAccess.Select(trust.instanceId);
        var warning=collection.GetComponentsInChildren<Text>().FirstOrDefault(t=>t.name=="DeploymentDemandWarning");
        Check(warning!=null&&warning.text.Contains("31/53")&&GameObject.Find("Hero_trust").GetComponentsInChildren<Text>().Any(t=>t.name=="Notice"&&t.text=="!"),"No pre-team card/summary warning");
        foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
        {
            GameText.SetLocale(locale,false);ui.NavigationUI.Show(NexusPage.Heroes);yield return null;
            yield return Capture(locale+"-HeroesBeforePrepare","HeroesInventory");
            Click("DemandHelp",0,"Hero_trust");yield return null;
            Check(GameObject.Find("HeroDemandModal")!=null,"Demand help did not open");
            yield return Capture(locale+"-Trust","HeroDemandModal");
            if(locale=="pt-BR")
            {Click("DemandAction",0);yield return null;Check(ui.NavigationUI.CurrentPage==NexusPage.CombatShop,"Trust shortcut did not open gifts");}
            else {Click("DemandClose",0);yield return null;}
        }
        GameText.SetLocale("pt-BR",false);trust.masterApproval=44;ui.NavigationUI.Show(NexusPage.Heroes);yield return null;
        Check(GameObject.Find("Hero_trust").GetComponentsInChildren<Text>()[0]!=null,"Card refresh missing");
        Click("DemandHelp",-1,"Hero_trust");yield return null;yield return Capture("TrustProgress44","HeroDemandModal");Click("DemandClose");yield return null;
        ui.NavigationUI.Show(NexusPage.Preparation);yield return null;
        Check(GameObject.Find("PreparationDemandWarning").GetComponentInChildren<Text>().text.Contains("44/53"),"Prepare progress stale");
        yield return Capture("PrepareBeforeAttempt","PreparationPanel");
        var preset=save.partyPresets[save.activePartyIndex];preset.outOfControl=true;
        preset.outOfControlHeroIds=new List<string>{trust.instanceId};preset.outOfControlReason="Atenda às exigências registradas.";
        ui.NavigationUI.Show(NexusPage.Party);yield return null;yield return Capture("TeamBeforeAttempt","PartyFormation");
        Check(GameObject.Find("PartyFormation").transform.Find("Heading").GetComponent<Text>().text.Contains("FORA DE CONTROLE"),"Team control warning missing");
        Click("TeamDemands",0);yield return null;yield return Capture("TeamDemands","HeroDemandModal");Click("DemandClose");yield return null;
        ui.NavigationUI.Show(NexusPage.Heroes);yield return null;
        foreach(string id in new[]{"rest","train","rival"})
        {
            // Scroll is an explicit touch/PC interaction; no hover or key-only access.
            var scroll=GameObject.Find("HeroRows").GetComponent<ScrollRect>();
            Canvas.ForceUpdateCanvases();
            ui.NavigationUI.HeroCollection.RevealHero(id);
            var row=(RectTransform)GameObject.Find("Hero_"+id).transform;
            float distance=scroll.viewport.rect.center.y-scroll.viewport.InverseTransformPoint(row.TransformPoint(row.rect.center)).y;
            float range=Mathf.Max(0,scroll.content.rect.height-scroll.viewport.rect.height);
            scroll.verticalNormalizedPosition=range>0?1-Mathf.Clamp(scroll.content.anchoredPosition.y+distance,0,range)/range:1;
            Canvas.ForceUpdateCanvases();yield return null;
            Click("DemandHelp",0,"Hero_"+id);yield return null;yield return Capture("Demand-"+id,"HeroDemandModal");
            Click("DemandAction",0);yield return null;
            if(id=="rest")
            {
                // The existing housing tick can recover fatigue while captures run; compare live state, not fixture initialization.
                var progress=GameObject.Find("PreparationDemandWarning").GetComponentInChildren<Text>().text;
                Check(ui.NavigationUI.CurrentPage==NexusPage.Preparation&&GameObject.Find("PreparedName").GetComponent<Text>().text.Contains(rest.displayName)
                    &&progress==HeroDemandText.Full(save,rest),"Rest advice selected wrong hero or stale progress: "+progress);
            }
            if(id=="train"){Check(GameObject.Find("TrainingRoster")!=null,"Training shortcut did not open roster");Click("Close",0,"TrainingRoster");yield return null;}
            if(id=="rival")Check(ui.NavigationUI.CurrentPage==NexusPage.Party,"Rival shortcut did not open teams");
            ui.NavigationUI.Show(NexusPage.Heroes);yield return null;
        }
        Check(save.missionsStarted==0&&trust.deploymentRefusalCount==0,"Opening advice changed consent state");
    }
    static void Click(string name,int pointer=-1,string ancestor=null)
    {
        if(name=="DemandHelp" && ancestor!=null && ancestor.StartsWith("Hero_"))
        {HeroRosterTestAccess.Action(ancestor.Substring(5),name);ancestor=null;}
        Button found=null;foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())
            if(b.name==name&&b.gameObject.activeInHierarchy&&(ancestor==null||b.transform.IsChildOf(GameObject.Find(ancestor).transform)))found=b;
        Check(found!=null&&found.interactable,"Missing active button "+name+" / "+ancestor);
        Canvas.ForceUpdateCanvases();var c=found.GetComponentInParent<Canvas>().rootCanvas;
        var data=new PointerEventData(EventSystem.current){pointerId=pointer,position=RectTransformUtility.WorldToScreenPoint(c.renderMode==RenderMode.ScreenSpaceOverlay?null:c.worldCamera,
            found.transform.TransformPoint(((RectTransform)found.transform).rect.center)),button=PointerEventData.InputButton.Left};
        var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);
        Check(hits.Count>0&&hits[0].gameObject.transform.IsChildOf(found.transform),"Occluded button "+name+" by "+(hits.Count>0?hits[0].gameObject.name:"none"));
        ExecuteEvents.Execute(found.gameObject,data,ExecuteEvents.pointerClickHandler);
    }
    static void Finish(bool success,string reason)
    {
        if(finished)return;finished=true;code=success?0:1;Directory.CreateDirectory("Docs/0.66.0");
        File.WriteAllText("Docs/0.66.0/ui-checks.txt",(success?"PASS ":"FAIL ")+checks+"\n"+reason+"\nCaptures: "+folder);
        Debug.Log("V066_UI_"+(success?"PASS ":"FAIL ")+reason);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
