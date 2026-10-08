using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V096PlayModeChecks
{
    const string Active="V096.Active",Graphics="V096.Graphics";
    static bool started,ended;static int checks,code;static double deadline;static string failure;
    static readonly List<string> metrics=new List<string>();
    static V096PlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()=>Begin(true);
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunPolishBatch() { SessionState.SetString("V096.OutputVersion","0.96.1"); Begin(true); }
    public static void RunPolishHeadlessBatch() { SessionState.SetString("V096.OutputVersion","0.96.1"); Begin(false); }
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated session required");
        SessionState.SetBool(Active,true);SessionState.SetBool(Graphics,graphics);Subscribe();EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=ended=false;checks=code=0;failure=null;deadline=EditorApplication.timeSinceStartup+480;
        metrics.Clear();metrics.Add("operation,residents,milliseconds,managed_bytes,objects,cameras,render_textures,scope");
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!ended&&(type==LogType.Error||type==LogType.Exception))failure=text;}
    static void Tick()
    {
        if(ended&&!EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(started||!EditorApplication.isPlaying||ui?.NavigationUI?.BaseHud==null||ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        using(GameSaveService.OpenIsolatedValidationStore())
        while(!ended)
        {
            bool more;object value=null;
            try{more=run.MoveNext();if(more)value=run.Current;}catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"HUD, selection, official actions, preferences, layers, input, localization");yield break;}yield return value;
        }
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static IEnumerator Run(GachaUI ui)
    {
        var s=GameSaveService.Current;s.tutorialCompleted=true;s.ftue=null;s.story=null;s.activeMission=null;s.heroes.Clear();
        // This store opens after scene Awake. Rebind the test inventory, otherwise it
        // keeps the old validation roster and the scene renders only that starter hero.
        typeof(InventoryManager).GetField("heroes",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(ui.inventory,s.heroes);
        s.partyHeroIds.Clear();foreach(var p in s.partyPresets)p.heroIds.Clear();
        for(int i=0;i<10;i++){var h=CharacterSliceStage.Sample(i%2!=0);h.instanceId="hud-fixture-"+i;h.displayName="Residente "+(i+1);h.visualSeed+=i*103;s.heroes.Add(h);}
        ui.StartupUI.DismissForAutomatedTest();ui.inventory.NotifyProgressChanged();ui.NavigationUI.Show(NexusPage.Nexus);yield return null;yield return null;
        var hud=ui.NavigationUI.BaseHud;var world=ui.NavigationUI.AudioWorldView;
        Check(!ui.gemsText.gameObject.activeSelf && hud.Visible,"Legacy header still overlays base");DismissFeedback();Capture(ui,"normal");
        string before=JsonUtility.ToJson(s);Measure("refresh",10,()=>hud.RefreshState());Check(before==JsonUtility.ToJson(s),"Presentation refresh changes save");
        foreach(bool touch in new[]{false,true})
        {
            DismissFeedback();
            GameInput.ForceTouchForTests=touch;hud.Layout();
            var b=s.nexusBuildings[0];world.SelectHudBuilding(b.instanceId);yield return null;Capture(ui,"building");
            var compactContext=(RectTransform)Find("BuildingContext").transform;float compactHeight=compactContext.rect.height;
            float contextLimit=((RectTransform)compactContext.parent).rect.height*.68f;
            Check(compactHeight<=contextLimit+1,"Context exceeds viewport limit");
            Check(world.SelectedBuildingId==b.instanceId,"Selected instance changed");Click("BuildingDetails",touch);yield return null;Check(Find("BuildingContext").GetComponentInChildren<Text>(true)!=null,"Missing context");
            if(compactHeight<contextLimit-1)Check(compactContext.rect.height>compactHeight,"Expanded context did not grow for its details");
            else Check(baseDetailsActive(),"Details inaccessible in a small headless viewport");
            Capture(ui,"building-details");Click("BuildingDetails",touch);yield return null;
            Check(Find("BuildingContext").GetComponent<NexusHudInputShield>()!=null,"Context lets scroll/drag bubble");
            Invoke(ui.NavigationUI,"OnBaseHeroSelected",s.heroes[0]);yield return null;Capture(ui,"resident");
            Invoke(ui.NavigationUI,"CloseBasePopups");Click("BaseHudOptions",touch);yield return null;Capture(ui,"personalization");
            int rng=s.randomState;Click("HudActivities",touch);Click("HudDockLeft",touch);yield return null;Check(s.nexusHudPreferences.showActivities&&s.randomState==rng,"Prefs change gameplay");
            Click("CloseBaseHudDetail",touch);yield return null;Click("BaseActivities",touch);yield return null;Capture(ui,"activities");Click("CloseBaseHudDetail",touch);
            Click("BaseObjectives",touch);yield return null;Capture(ui,"objectives");Click("CloseBaseHudDetail",touch);
            Invoke(ui.NavigationUI,"ToggleConstructionCatalog");yield return null;Capture(ui,"catalog");Invoke(ui.NavigationUI,"CloseBasePopups");
            Check(world.SelectedBuildingId==b.instanceId,"Catalog clears valid selection");
            Click("PersistentGuide",touch);yield return null;Capture(ui,"help");NexusCompanionUI.Instance.CloseHelp();
            Click("InGameSettings",touch);yield return null;Check(ui.StartupUI.InGameSettingsVisible,"Shared settings unavailable in game");CaptureAt(ui,"settings",new Vector2Int(1920,1080));ui.StartupUI.CloseInGameSettings();
            Invoke(ui.NavigationUI,"CloseBasePopups");world.SelectHudBuilding(s.nexusBuildings[0].instanceId);yield return null;
            var shield=Find("BuildingContext");var pointer=new PointerEventData(EventSystem.current){position=Vector2.one*100,scrollDelta=Vector2.up};float yaw=world.CameraYaw;
            var zoomField=typeof(NexusWorldView).GetField("cameraZoom",BindingFlags.NonPublic|BindingFlags.Instance);
            var focusField=typeof(NexusWorldView).GetField("cameraFocus",BindingFlags.NonPublic|BindingFlags.Instance);
            float zoomBefore=(float)zoomField.GetValue(world);Vector3 focusBefore=(Vector3)focusField.GetValue(world);
            var dragHandler=ExecuteEvents.GetEventHandler<IDragHandler>(shield);Check(dragHandler==shield,"Context drag goes to world");
            ExecuteEvents.Execute(shield,pointer,ExecuteEvents.scrollHandler);
            ExecuteEvents.Execute(shield,pointer,ExecuteEvents.beginDragHandler);pointer.position+=Vector2.one*100;
            ExecuteEvents.Execute(shield,pointer,ExecuteEvents.dragHandler);ExecuteEvents.Execute(shield,pointer,ExecuteEvents.endDragHandler);
            Check(world.CameraYaw==yaw && (float)zoomField.GetValue(world)==zoomBefore && (Vector3)focusField.GetValue(world)==focusBefore,"Context scroll/drag moves world");
            Invoke(ui.NavigationUI,"CloseBasePopups");Click("BaseCameraMenu",touch);yield return null;CaptureAt(ui,"camera",new Vector2Int(1920,1080));Click("BaseCameraTurn",touch);Check(world.CameraYaw!=yaw,"Camera button inert");Click("CloseBaseHudDetail",touch);world.ResetCamera();
            var selected=s.nexusBuildings.Find(x=>x.type!=NexusBuildingType.TowerGate);world.SelectHudBuilding(selected.instanceId);world.BeginMoveSelected();yield return null;
            Check(world.IsEditing,"Existing edit mode inaccessible");CaptureAt(ui,"editing",new Vector2Int(1920,1080));world.CancelEditing();
            hud.Notify("Fixture: tarefa concluída");yield return null;Capture(ui,"notification");
            ui.NavigationUI.Show(NexusPage.Heroes);yield return null;Check(ui.gemsText.gameObject.activeSelf,"Other pages lost shared chrome");
            ui.NavigationUI.Show(NexusPage.Nexus);yield return null;Check(world.SelectedBuildingId==b.instanceId,"Return loses selection");
            s.nexusHudPreferences=null;hud.gameObject.SetActive(false);hud.gameObject.SetActive(true);
        }
        GameInput.ForceTouchForTests=false;
        DismissFeedback();
        foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
        {
            world.SelectHudBuilding(s.nexusBuildings[0].instanceId);yield return null;
            GameText.SetLocale(locale,false);yield return null;
            foreach(var label in new[]{new[]{"InGameSettings","settings"},new[]{"BaseHudOptions","personalize"},new[]{"BaseMore","more"},new[]{"BaseCameraMenu","camera"},new[]{"Build","build"}})
                Check(Find(label[0]).GetComponentInChildren<Text>().text==NexusBaseHudView.T(label[1]),"Stale locale label "+label[0]+" "+locale);
            Check(Find("BuildingDetails").GetComponentInChildren<Text>().text==NexusBaseHudView.T("details"),"Stale context details locale");
            Check(Find("BuildingMoreActions").GetComponentInChildren<Text>().text==NexusBaseHudView.T("moreActions"),"Stale context actions locale");
            var open=Array.Find(Find("BuildingContext").GetComponentsInChildren<Button>(true),x=>x.name=="OpenFunction");
            Check(open!=null && open.GetComponentInChildren<Text>().text==NexusBaseHudView.T("open"),"Stale open facility locale");
            CaptureAt(ui,"building-localized",new Vector2Int(1920,1080));Invoke(ui.NavigationUI,"CloseBasePopups");
            Capture(ui,"localized");
        }
        GameText.SetLocale("pt-BR",false);
        Invoke(ui.NavigationUI,"CloseBasePopups");s.accessibilityFontPercent=150;hud.Layout();yield return null;Capture(ui,"font150");s.accessibilityFontPercent=100;hud.Layout();
        for(int i=10;i<50;i++){var h=CharacterSliceStage.Sample(i%2!=0);h.instanceId="hud-fixture-"+i;h.displayName="Residente "+(i+1);h.visualSeed+=i*103;s.heroes.Add(h);}
        ui.inventory.NotifyProgressChanged();
        Measure("open",50,()=>ui.NavigationUI.Show(NexusPage.Nexus));yield return null;yield return null;
        Measure("refresh",50,()=>hud.RefreshState());Measure("building_selection",50,()=>world.SelectHudBuilding(s.nexusBuildings[0].instanceId));
        Check(world.ResidentCount==Mathf.Min(50,PresentationPerformance.ResidentDisplayLimit),"Resident count expected="+Mathf.Min(50,PresentationPerformance.ResidentDisplayLimit)+" actual="+world.ResidentCount);
        CaptureAt(ui,"residents50",new Vector2Int(1920,1080));
        if (SessionState.GetString("V096.OutputVersion","")=="0.96.1") checks += V0961PlayModeChecks.Validate(ui);
        Check(hud.GetComponentsInChildren<Camera>(true).Length==0,"HUD creates cameras");
        foreach(var g in hud.GetComponentsInChildren<Graphic>(true))Check(g.GetComponent<CanvasRenderer>()!=null,"Missing CanvasRenderer "+g.name);
    }
    static GameObject Find(string name)=>GameObject.Find(name)??throw new InvalidOperationException("Missing "+name);
    static bool baseDetailsActive()=>Array.Find(Find("BuildingContext").GetComponentsInChildren<Text>(true),x=>x.name=="Details")?.gameObject.activeSelf==true;
    static void Invoke(object target,string name,params object[] args)=>target.GetType().GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(target,args);
    static void Click(string name,bool touch)
    {
        var button=Find(name).GetComponent<Button>();Check(button!=null&&button.interactable,"Disabled "+name);
        Canvas.ForceUpdateCanvases();
        var canvas=button.GetComponentInParent<Canvas>().rootCanvas;
        var pointer=new PointerEventData(EventSystem.current){pointerId=touch?1:-1,button=PointerEventData.InputButton.Left,
            position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,
                button.transform.TransformPoint(((RectTransform)button.transform).rect.center))};
        // Headless batch GameView is not a supported landscape viewport. Test
        // dispatch/behavior there; real coordinate/raycast coverage runs with graphics.
        if(SessionState.GetBool(Graphics,false))
        {
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Check(hits.Count>0 && hits[0].gameObject.transform.IsChildOf(button.transform),"Occluded "+name+" by "+(hits.Count==0?"nothing":hits[0].gameObject.name));
        }
        ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
    }
    static void DismissFeedback()
    {if(GameObject.Find("DismissBaseFeedback")!=null)Click("DismissBaseFeedback",GameInput.ForceTouchForTests);}
    static void Measure(string op,int residents,Action action)
    {var timer=System.Diagnostics.Stopwatch.StartNew();action();timer.Stop();metrics.Add(op+","+residents+","+timer.Elapsed.TotalMilliseconds.ToString("F4",System.Globalization.CultureInfo.InvariantCulture)+","+GC.GetTotalMemory(false)+","+Resources.FindObjectsOfTypeAll<GameObject>().Length+","+UnityEngine.Object.FindObjectsOfType<Camera>().Length+","+Resources.FindObjectsOfTypeAll<RenderTexture>().Length+",Editor_call_not_FPS_GC_frame_unavailable");}
    static void Finish(bool success,string message)
    {
        if(ended)return;ended=true;code=success?0:1;string folder="Docs/"+SessionState.GetString("V096.OutputVersion","0.96.0");Directory.CreateDirectory(folder);
        File.WriteAllText(folder+"/"+(SessionState.GetBool(Graphics,false)?"ui":"playmode")+"-result.txt",(success?"PASS ":"FAIL ")+checks+"\n"+message);
        File.WriteAllLines(folder+"/hud-metrics.csv",metrics);GameInput.ForceTouchForTests=false;if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
