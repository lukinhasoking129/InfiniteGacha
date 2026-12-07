using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static class V1002PlayModeChecks
{
    const string Flag="V1002.NavigationPolish";
    static bool started,finished;static int checks,exit;static double deadline;
    static V1002PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Flag+".Done",false);SessionState.SetInt(Flag+".Exit",0);
        SessionState.SetString(Flag+".Stamp",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=false;finished=SessionState.GetBool(Flag+".Done",false);exit=SessionState.GetInt(Flag+".Exit",0);deadline=EditorApplication.timeSinceStartup+240;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type){if(!finished && (type==LogType.Error || type==LogType.Exception))Finish(false,message+"\n"+trace);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;}
        if(finished)return;if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;var owner=UnityEngine.Object.FindObjectOfType<GachaUI>();if(owner?.NavigationUI==null || owner.StartupUI==null)return;
        started=true;owner.StartCoroutine(Safe(Run(owner)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished){bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Shared navigation, context, labels, glyphs, touch and captures.");yield break;}yield return next;}
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static IEnumerator Run(GachaUI owner)
    {
        checks+=V1002DomainChecks.CheckLayout();
        var s=GameSaveService.Current;s.tutorialCompleted=true;s.ftue=null;s.activeMission=null;s.highestTowerFloor=9;
        owner.StartupUI.DismissForAutomatedTest();owner.NavigationUI.Show(NexusPage.Nexus);yield return null;yield return null;
        V1002Capture.Folder="Docs/0.100.2/Captures/"+SessionState.GetString(Flag+".Stamp","");
        var nav=owner.NavigationUI.SharedNavigation;
        foreach(NexusPage page in Enum.GetValues(typeof(NexusPage)))
        {
            owner.NavigationUI.Show(page);yield return null;yield return null;
            Capture(owner,"After-"+page,1366,768);Capture(owner,"After-"+page,1920,1080);
            var settings=nav.transform.Find("GlobalNavigationSafeArea/SharedStatus/GlobalSettings").GetComponentInChildren<Text>();
            Check(settings.text==NexusGlobalNavigationView.T("settings") && !settings.text.Contains("\n"),"Settings multiline/empty");
            Check(!nav.Destination(page).GetComponentInChildren<Text>().text.EndsWith(" •"),"Redundant selection bullet");
        }
        nav.OpenMenu();yield return null;Capture(owner,"Menu-completo",1920,1080);
        foreach(NexusPage page in Enum.GetValues(typeof(NexusPage)))Check(nav.Destination(page).gameObject.activeInHierarchy,"Missing route "+page);
        Check(GameObject.Find("TeamsExplanation")!=null,"Teams missing contextual help");
        ExecuteEvents.Execute(nav.Destination(NexusPage.Party).gameObject,new PointerEventData(EventSystem.current){pointerId=0,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
        yield return null;Check(owner.NavigationUI.CurrentPage==NexusPage.Party && !nav.ModalVisible,"Touch route to teams failed");
        nav.OpenOptions();yield return null;Capture(owner,"Personalizacao",1920,1080);nav.CloseModal();
        owner.NavigationUI.Show(NexusPage.Nexus);yield return null;
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2560,1080),new Vector2Int(2340,1080),new Vector2Int(2360,1640)})
        {
            GameInput.ForceTouchForTests=size.x==2340 || size.x==2360;Capture(owner,"Base",size.x,size.y);
        }
        foreach(string locale in new[]{"en",GameText.PseudoLocale})
        {
            GameText.SetLocale(locale,false);PlayerAccessibility.SetFontPercent(150);yield return null;Capture(owner,"Base-"+locale+"-150",1366,768);
        }
        GameInput.ForceTouchForTests=false;GameText.SetLocale("pt-BR",false);PlayerAccessibility.SetFontPercent(100);
        foreach(var graphic in nav.GetComponentsInChildren<Graphic>(true))Check(graphic.GetComponent<CanvasRenderer>()!=null,"Missing CanvasRenderer");
        Check(nav.GetComponentsInChildren<Camera>(true).Length==0,"Navigation owns camera");
    }
    static void Capture(GachaUI owner,string label,int w,int h)
    {
        V1002Capture.Save(owner,label,w,h,()=>
        {
            owner.NavigationUI.SharedNavigation.Layout();Canvas.ForceUpdateCanvases();
            foreach(var text in owner.NavigationUI.SharedNavigation.GetComponentsInChildren<Text>())
            {
                float needed=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,text.rectTransform.rect.width),10000)))/text.pixelsPerUnit;
                Check(needed<=text.rectTransform.rect.height+2,"Clipped global label "+text.transform.parent.name+": "+text.text+" needed="+needed+" width="+text.rectTransform.rect.width+" height="+text.rectTransform.rect.height);
            }
        });
    }
    static void Finish(bool pass,string detail)
    {
        if(finished)return;finished=true;exit=pass?0:1;SessionState.SetBool(Flag+".Done",true);SessionState.SetInt(Flag+".Exit",exit);
        Directory.CreateDirectory("Docs/0.100.2");File.WriteAllText("Docs/0.100.2/playmode-result.txt",(pass?"PASS ":"FAIL ")+checks+"\n"+detail);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
