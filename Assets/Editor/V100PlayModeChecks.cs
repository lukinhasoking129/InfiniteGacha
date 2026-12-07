using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Shared chrome acceptance; fixture and device-local preferences are isolated.
[InitializeOnLoad]
public static class V100PlayModeChecks
{
    const string Flag="V100.Navigation", Graphics="V100.NavigationGraphics";
    static bool started,finished;static int checks,exit;static double deadline;
    static V100PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);SessionState.SetString("V100.Stamp",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){started=finished=false;checks=exit=0;deadline=EditorApplication.timeSinceStartup+240;EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string message,string trace,LogType type){if(!finished&&(type==LogType.Exception||type==LogType.Error))Finish(false,message+"\n"+trace);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(exit);return;}
        if(finished)return;if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;var host=UnityEngine.Object.FindObjectOfType<GachaUI>();if(host?.NavigationUI==null||host.StartupUI==null)return;
        started=true;host.StartCoroutine(Safe(Run(host)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished){bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Navigation UI flow completed");yield break;}yield return next;}
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Click(Button button,int pointer=-1)
    {
        Check(button!=null && button.gameObject.activeInHierarchy && button.interactable,"Unavailable button");
        ExecuteEvents.Execute(button.gameObject,new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left},ExecuteEvents.pointerClickHandler);
    }
    static IEnumerator Run(GachaUI owner)
    {
        using(DungeonActivityRules.UseValidationClock(new V061DomainChecks.Clock()))
        {
            var s=GameSaveService.Current;var fixture=V069DomainChecks.Fixture();s.tutorialCompleted=true;s.ftue=null;s.activeMission=null;
            s.heroes=fixture.heroes;s.partyPresets=fixture.partyPresets;s.partyHeroIds=fixture.partyHeroIds;s.activePartyIndex=0;s.highestTowerFloor=9;
            owner.StartupUI.DismissForAutomatedTest();owner.Party.Initialize(owner.inventory);owner.NavigationUI.Show(NexusPage.Mission);
            yield return null;yield return null;var view=owner.NavigationUI.SharedNavigation;
            V100NavigationMetrics.Reset();
            Check(view!=null && UnityEngine.Object.FindObjectsOfType<NexusGlobalNavigationView>().Length==1,"Multiple global navigation copies");
            string before=JsonUtility.ToJson(s);int count=view.GetComponentsInChildren<Button>(true).Length;
            for(int pass=0;pass<3;pass++)foreach(NexusPage page in Enum.GetValues(typeof(NexusPage)))
            {
                if(page==NexusPage.Nexus)continue; // Base deadline accrual is an existing command, not a read-only query.
                V100NavigationMetrics.Measure(view,"navigate_"+page,()=>owner.NavigationUI.Show(page));yield return null;yield return null;
                Check(owner.NavigationUI.CurrentPage==page,"Destination routing failed");
                Check(s.activePartyIndex==0,"Browsing changed active team");
                Check(view.Destination(page).transform.Find("CurrentDestination").gameObject.activeSelf,"Active page lacks non-color marker");
                var selected=owner.NavigationUI.CurrentPage;owner.NavigationUI.Show(selected);yield return null;
                Check(view.GetComponentsInChildren<Button>(true).Length==count,"Navigation grows persistent controls");
                if(pass==0 && SessionState.GetBool(Graphics,false))Capture(owner,"After-"+page,1366,768);
            }
            Check(before==JsonUtility.ToJson(s),"Browsing non-combat pages mutated campaign");
            V100NavigationMetrics.Measure(view,"open_more",view.OpenMenu);yield return null;Check(view.ModalVisible,"More did not open shared popup");
            Check(NexusCompanionUI.BlocksWorldInput,"Shared popup does not block an ongoing world gesture");
            foreach(NexusPage page in Enum.GetValues(typeof(NexusPage)))Check(view.Destination(page).gameObject.activeInHierarchy,"Unpinned route unreachable");
            Click(view.Destination(NexusPage.Party),0);yield return null;yield return null;Check(owner.NavigationUI.CurrentPage==NexusPage.Party && !view.ModalVisible,"Touch cannot open teams from More");
            before=JsonUtility.ToJson(s);view.OpenMenu();yield return null;
            Click(view.Destination(NexusPage.Party),0);yield return null;
            Check(!view.ModalVisible && before==JsonUtility.ToJson(s),"Clicking current destination changes gameplay");
            view.OpenOptions();yield return null;before=JsonUtility.ToJson(s);
            Click(GameObject.Find("PinDestination3").GetComponent<Button>(),0);yield return null;
            Check(before==JsonUtility.ToJson(s),"Navigation preference mutates campaign");view.CloseModal();yield return null;
            view.OpenOptions();yield return null;Check(GameObject.Find("PinDestination3")!=null,"Preference menu lost after reopen");
            if(SessionState.GetBool(Graphics,false))Capture(owner,"Personalization",1920,1080);view.CloseModal();yield return null;
            foreach(var graphic in view.GetComponentsInChildren<Graphic>(true))Check(graphic.GetComponent<CanvasRenderer>()!=null,"Missing CanvasRenderer "+graphic.name);
            Check(view.GetComponentsInChildren<Camera>(true).Length==0 && view.GetComponentsInChildren<RawImage>(true).Length==0,"Global menu owns preview/camera");
            V100NavigationMetrics.Measure(view,"balance_text",view.RefreshResources);
            V100NavigationMetrics.Save();
            foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
            {
                GameText.SetLocale(locale,false);yield return null;
                foreach(int font in new[]{80,100,150})
                {
                    PlayerAccessibility.SetFontPercent(font);yield return null;
                    if(SessionState.GetBool(Graphics,false))foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2560,1080),new Vector2Int(2340,1080),new Vector2Int(2360,1640)})Capture(owner,"Navigation-"+locale+"-font"+font,size.x,size.y);
                }
            }
            GameText.SetLocale("pt-BR",false);PlayerAccessibility.SetFontPercent(100);
        }
    }
    static void Capture(GachaUI owner,string name,int width,int height)
    {
        owner.NavigationUI.SharedNavigation.Layout();Canvas.ForceUpdateCanvases();
        bool priorTouch=GameInput.ForceTouchForTests;
        try
        {
            GameInput.ForceTouchForTests=width==2340 || width==2360;
            V100NavigationBaseline.Capture(owner,name,width,height,()=>
            {
                owner.NavigationUI.SharedNavigation.Layout();Canvas.ForceUpdateCanvases();
                if(owner.NavigationUI.CurrentPage==NexusPage.Party)owner.NavigationUI.TeamsView.Rebuild();
                if(owner.NavigationUI.CurrentPage==NexusPage.Preparation)owner.NavigationUI.PreparationView.Rebuild();
                if(owner.NavigationUI.CurrentPage==NexusPage.Mission)owner.NavigationUI.TowerView.ReflowForCapture();
                if(owner.NavigationUI.CurrentPage==NexusPage.Equipment)owner.NavigationUI.ItemCollection.RebuildLayoutNow();
                foreach(var hero in owner.GetComponentsInChildren<HeroRosterView>(false))hero.RebuildLayoutNow();
                Canvas.ForceUpdateCanvases();
                foreach(var text in owner.NavigationUI.SharedNavigation.GetComponentsInChildren<Text>())
                {
                    float h=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,text.rectTransform.rect.width),10000)))/text.pixelsPerUnit;
                    Check(h<=text.rectTransform.rect.height+3,"Global text clipped: "+text.name);
                }
            });
        }
        finally {GameInput.ForceTouchForTests=priorTouch;owner.NavigationUI.SharedNavigation.Layout();}
    }
    static void Finish(bool pass,string text)
    {
        if(finished)return;finished=true;exit=pass?0:1;Directory.CreateDirectory("Docs/0.100.0");
        File.WriteAllText("Docs/0.100.0/"+(SessionState.GetBool(Graphics,false)?"ui":"playmode")+"-result.txt",(pass?"PASS ":"FAIL ")+checks+"\n"+text);
        if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
