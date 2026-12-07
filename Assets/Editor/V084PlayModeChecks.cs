using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// Real game-loop + UI, opt-in and isolated. A fake clock advances minutes;
/// only the existing Update loop performs the credit, not a direct Accrue call.
[InitializeOnLoad]
public static partial class V084PlayModeChecks
{
    const string Flag="V084.Active",Graphics="V084.Graphics";
    static bool started,finished;static int checks,code;static double deadline;static string failure;
    static IDisposable clockLease;
    static V084PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Save isolation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;failure=null;deadline=EditorApplication.timeSinceStartup+180;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string message,string trace,LogType type)
    {if(!finished && (type==LogType.Error || type==LogType.Exception))failure=message;}
    static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying)
        {
            SessionState.EraseBool(Flag);SessionState.EraseBool(Graphics);EditorApplication.update-=Tick;
            Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;
        }
        if(failure!=null || EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.NavigationUI==null || ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=run.MoveNext();if(more)next=run.Current;}
            catch(Exception e){Finish(false,e.ToString());yield break;}
            if(!more){Finish(true,"Actual Nexus Update credit/XP/UI; restart covered by isolated EditMode. Three screen gates and unlock refresh.");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        var s=GameSaveService.Current;var fixture=V084DomainChecks.Fixture();var inventory=s.heroes;
        foreach(var field in typeof(GameSaveData).GetFields(BindingFlags.Public|BindingFlags.Instance))field.SetValue(s,field.GetValue(fixture));
        inventory.Clear();inventory.AddRange(fixture.heroes);s.heroes=inventory;
        var clock=new V084DomainChecks.Clock();clockLease=DungeonActivityRules.UseValidationClock(clock);
        ui.Party.Initialize(ui.inventory);ui.StartupUI.DismissForAutomatedTest();ui.currency.RefreshFromSave();
        ui.inventory.NotifyProgressChanged();ui.NavigationUI.Show(NexusPage.Nexus);yield return null;
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        Check(DungeonManagementView.ActiveView==null,"Farm screen unexpectedly open");
        Check(DailyFarmRules.Start(s,1,clock,out _),"Farm start");GameSaveService.Save();
        int gold=s.gold,rng=s.randomState;clock.now=clock.now.AddMinutes(30);
        float end=Time.unscaledTime+6;
        while(s.dungeons.farm.cycles<2 && Time.unscaledTime<end)yield return null;
        Check(s.dungeons.farm.cycles==2 && s.gold>gold,"Global Update absent outside Dungeons");
        Check(s.heroes[2].experience==2*DungeonContent.Data.farmExperiencePerHero,"Farm XP absent");
        Check(s.gold==ui.currency.gold && s.gems==ui.currency.gems,"Resource UI stale");
        gold=s.gold;Check(ui.currency.SpendGold(1) && s.gold==gold-1,"Purchase overwrote farm");
        Check(s.randomState==rng,"Campaign RNG consumed");
        Check(DailyFarmRules.Stop(s,clock,out _),"Stop");

        s.highestTowerFloor=4;ui.NavigationUI.Show(NexusPage.Mission);yield return null;yield return null;
        ui.NavigationUI.TowerView.SelectTab(1);yield return null;
        Locked(Active("OpenDungeons"),"5");Locked(Active("StartDailyMission"),"5");Capture(ui,"Torre-bloqueada");
        s.highestTowerFloor=20;ui.NavigationUI.Show(NexusPage.Mission);yield return null;
        Check(Active("OpenDungeons").interactable,"Floor gate did not refresh");Capture(ui,"Torre-liberada");

        s.nexusBuildings.RemoveAll(b=>b.type==NexusBuildingType.Smithy || b.type==NexusBuildingType.Carpentry || b.type==NexusBuildingType.EquipmentWorkshop || b.type==NexusBuildingType.ReinforcementFacility);
        ui.NavigationUI.Show(NexusPage.Equipment);yield return null;
        Click(Active("ItemActions"));yield return null;
        Locked(Active("OpenCrafting"),"Forja");Locked(Active("CraftCargo"),"Carpintaria");Capture(ui,"Itens-bloqueados");
        s.nexusBuildings.Add(new NexusBuildingState{instanceId="v084-ui-workshop",type=NexusBuildingType.EquipmentWorkshop,level=1});
        ui.NavigationUI.Show(NexusPage.Equipment);yield return null;
        Click(Active("ItemActions"));yield return null;
        Check(Active("OpenCrafting").interactable && Active("CraftCargo").interactable,"Workshop gate did not refresh");Capture(ui,"Itens-liberados");

        s.nexusBuildings.RemoveAll(b=>NexusResearchRules.IsResearchFacility(b));
        var lab=new NexusBuildingState{instanceId="v084-ui-lab",type=NexusBuildingType.MagicResearchLaboratory,level=1,gridX=-4,gridZ=-4};s.nexusBuildings.Add(lab);
        ui.NavigationUI.Show(NexusPage.Nexus);
        typeof(NexusNavigationUI).GetMethod("OpenResearch",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.NavigationUI,new object[]{lab});yield return null;
        Locked(Active("Track1"),"2");Locked(Active("Track2"),"3");Locked(Active("Alchemy"),"Alquimia");Capture(ui,"Pesquisa-bloqueada");
        lab.level=3;typeof(NexusNavigationUI).GetMethod("RefreshResearch",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.NavigationUI,null);yield return null;
        Check(Active("Track1").interactable && Active("Track2").interactable,"Research unlock refresh");Capture(ui,"Pesquisa-liberada");

        typeof(NexusNavigationUI).GetMethod("CloseResearch",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.NavigationUI,null);
        var planner=DungeonManagementView.Create(ui.gemsText.GetComponentInParent<Canvas>().transform,ui.gemsText.font);
        planner.Show(s,()=>{},weekly=>{});Click(Active("DungeonTab-2"));yield return null;
        Click(Active("StartDailyFarm"));yield return null;Click(Active("Confirm"));yield return null;Check(s.dungeons.farm.active,"Planner farm start");
        var progress=planner.GetComponentsInChildren<Text>().Single(t=>t.name=="FarmProgress");
        int instance=progress.GetInstanceID();clock.now=clock.now.AddMinutes(15);end=Time.unscaledTime+6;
        while(s.dungeons.farm.cycles<1 && Time.unscaledTime<end)yield return null;
        Check(s.dungeons.farm.cycles==1 && progress.GetInstanceID()==instance && progress.text.Contains("1 ciclos"),"Farm progress stale/rebuilt");
        Capture(ui,"Farm-progresso");Click(Active("StopDailyFarm"));yield return null;Check(!s.dungeons.farm.active,"Planner stop");planner.Hide();
    }
    static Button Active(string name)=>UnityEngine.Object.FindObjectsOfType<Button>().Single(b=>b.name==name && b.gameObject.activeInHierarchy);
    static void Locked(Button b,string condition)
    {
        var marker=b.GetComponent<FeatureLockMarker>();
        Check(!b.interactable && marker!=null && marker.Locked && marker.Requirement.Contains(condition),"Incomplete gate "+b.name);
        Check(b.GetComponentInChildren<Text>().text.Contains(marker.Requirement),"Gate relies on hover "+b.name);
    }
    static void Click(Button b)
    {Check(b.interactable,"Unavailable action "+b.name);b.OnPointerClick(new PointerEventData(EventSystem.current){button=PointerEventData.InputButton.Left});}
    static void Finish(bool ok,string why)
    {
        if(finished)return;finished=true;clockLease?.Dispose();clockLease=null;code=ok?0:1;
        Directory.CreateDirectory("Docs/0.84.0");File.WriteAllText("Docs/0.84.0/"+(SessionState.GetBool(Graphics,false)?"playmode-graphics":"playmode-headless")+".txt",(ok?"PASS ":"FAIL ")+checks+"\n"+why);
        Debug.Log("V084_PLAY_"+(ok?"PASS ":"FAIL ")+why);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
    }
}
