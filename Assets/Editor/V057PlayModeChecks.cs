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
public static partial class V057PlayModeChecks
{
    const string Active="V057.Play.Active";
    static bool started,finished;static int code,checks;static double deadline;static string error,folder;static Canvas canvas;
    static V057PlayModeChecks(){if(SessionState.GetBool(Active,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        SessionState.SetBool(Active,true);EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;error=null;deadline=EditorApplication.timeSinceStartup+600;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!finished && (type==LogType.Error||type==LogType.Exception||type==LogType.Assert))error=text;}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying){SessionState.EraseBool(Active);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(!finished && (error!=null||EditorApplication.timeSinceStartup>deadline)){Finish(false,error??"timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null||ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Hall, equipment escrow, tribute, critical warning, responsive pointer flow");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder="Docs/0.57.0/"+(GameInput.TouchMode?"TouchSim":"PC");Directory.CreateDirectory(folder);
        canvas=ui.gemsText.GetComponentInParent<Canvas>();
        var story=ui.GetComponent<WorldDialogueController>();if(story!=null)story.enabled=false;
        var ftue=ui.GetComponent<FtueController>();if(ftue!=null)ftue.enabled=false;
        var save=V057DomainChecks.Fixture();save.gems=100;save.nexusMaterials=1000;
        typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,save);
        ui.inventory.GetType().GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.inventory,null);
        ui.gacha.GetType().GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(ui.gacha,null);
        ui.Party.Initialize(ui.inventory);ui.currency.RefreshFromSave();ui.StartupUI.DismissForAutomatedTest();
        bool built=false;
        for(int x=-6;x<=6 && !built;x++)for(int z=-6;z<=6 && !built;z++)
            built=NexusBaseRules.TryPlace(save,NexusBuildingType.MemoryHall,x,z,out _,out _);
        Check(built && MemorialRules.HasHall(save),"Hall cannot be bought/placed from real catalog");
        var run=V057DomainChecks.Run(save);MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.Hemorrhage);
        run.phase=MissionPhase.Victory;Check(CampaignRules.SettleMission(save,out _),"Settlement failed");
        ui.NavigationUI.Show(NexusPage.Nexus);yield return new WaitForSecondsRealtime(.8f);
        Capture("Nexus-com-Salao",1920,1080,canvas.transform.Find("NexusPanel"),false);
        var world=ui.NavigationUI.AudioWorldView;
        Check(world.TryGetBuildingScreenPoint(NexusBuildingType.MemoryHall,out var hallPoint),"Hall is outside Nexus camera");
        world.OnPointerClick(new PointerEventData(EventSystem.current){position=hallPoint,pointerId=GameInput.TouchMode?0:-1,button=PointerEventData.InputButton.Left});
        Check(world.SelectedBuilding?.type==NexusBuildingType.MemoryHall,"World pointer did not select Hall");
        yield return null;Click("OpenFunction");yield return new WaitForSecondsRealtime(.5f);
        var hall=ui.NavigationUI.MemorialHall;Check(hall.Visible && hall.Selected!=null,"Hall empty after real casualty");
        Check(!hall.GetComponentsInChildren<Text>()[0].text.Contains("{count}") && !hall.transform.Find("SafeArea/MemorialPanel/Main/Information/Details").GetComponent<Text>().text.Contains("{count}"),"Unresolved loot count in memorial");
        int random=save.randomState;int recorded=save.heroMemorials[0].appearanceSnapshot.cardPortraitStar;
        Check(recorded==save.heroes[0].starGrade,"Archive front is not a captured fixed portrait");
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
            Capture("Salao-carta",size.x,size.y,hall.transform,true);
        GameText.SetLocale("en");yield return null;
        Check(hall.transform.Find("SafeArea/MemorialPanel/Filters/FilterAll/Caption").GetComponent<Text>().text==GameText.Get("memorial.filter.all"),"Open Hall did not switch language");
        Capture("Salao-EN",1920,1080,hall.transform,true);GameText.SetLocale("pt-BR");yield return null;
        // Long histories/complete loadouts must scroll instead of shrinking or clipping text.
        var memory=hall.Selected;
        for(int i=0;i<24;i++)
        {
            var item=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(memory.equipment[0]));
            item.instanceId="layout-item-"+i;item.displayName="Equipamento histórico cerimonial de guarda das torres e dos jardins do mundo "+i;
            memory.equipment.Add(item);
        }
        hall.Select(memory.id);yield return null;Canvas.ForceUpdateCanvases();
        var information=hall.transform.Find("SafeArea/MemorialPanel/Main/Information").GetComponent<ScrollRect>();
        Capture("Salao-historico-longo",1280,720,hall.transform,true);
        Check(information.content.rect.height>information.viewport.rect.height,"Long history does not have scrollable content");
        var scrollEvent=new PointerEventData(EventSystem.current){scrollDelta=new Vector2(0,-100)};
        ExecuteEvents.Execute(information.gameObject,scrollEvent,ExecuteEvents.scrollHandler);
        Check(information.verticalNormalizedPosition<.99f,"History cannot be scrolled by pointer");
        Capture("Salao-espolio-longo",1280,720,hall.transform,true);
        memory.equipment.RemoveRange(1,24);hall.Select(memory.id);yield return null;
        Click("Flip");yield return new WaitForSecondsRealtime(.4f);Capture("Salao-modelo-3D",1920,1080,hall.transform,true);
        Check(save.randomState==random && !save.heroes[0].isAlive,"Viewing memory altered simulation");
        Click("Tribute");yield return null;Capture("Homenagem",1920,1080,hall.transform.Find("TributeOverlay"),true);Click("TributeClose");
        Click("Collect");Check(EquipmentGachaRules.Find(save,"sword-0")!=null,"UI collection didn't return weapon");
        Click("FilterLost");yield return null;Check(hall.Selected==null,"Lost filter failed");Click("FilterAll");yield return null;
        Click("Close");Check(!hall.Visible,"Hall close blocked");
        run=MissionSimulation.Create(save.heroes.GetRange(1,2),570123,2,save);save.activeMission=run;save.missionInProgress=true;
        run.briefingAcknowledged=true;run.choosingRoute=false;run.awaitingRoomChoice=false;
        ui.Expedition.StartOrResume();if(!ui.Expedition.SimulationPaused)ui.Expedition.TogglePause();
        var ethical=run.heroes[1];ethical.killingAversion=KillingAversion.Humans;ethical.mentalState=MentalState.Stable;
        run.enemies[0].enemyArchetype=WorldEnemyArchetype.Bandits;MissionMentalRules.BeforeStrike(run,ethical,run.enemies[0]);
        yield return new WaitForSecondsRealtime(.3f);
        var warning=canvas.transform.Find("MortalitySafeArea/NearDeathWarning");
        Check(warning!=null && warning.gameObject.activeSelf,"Ethical refusal is not shown");Capture("Aviso-recusa",1920,1080,warning,true);
        ethical.refusesTarget=false;ethical.sanity=0;ethical.mentalPenaltyPercent=0;MissionMentalRules.UpdateState(run,ethical);
        yield return new WaitForSecondsRealtime(.3f);Capture("Aviso-desespero",1920,1080,warning,true);
        var critical=run.heroes[0];critical.hp=0;critical.nearDeath=true;critical.bleeding=true;critical.bleedOutTime=27;
        yield return new WaitForSecondsRealtime(.6f);
        Check(warning!=null && warning.gameObject.activeSelf,"Near-death warning is invisible");
        Capture("Aviso-quase-morte",1920,1080,warning,true);Capture("Aviso-quase-morte",2556,1179,warning,true);
        Check(critical.nearDeath && critical.bleedOutTime>0 && !critical.dead,"Opening HUD changed fatal countdown");
        File.WriteAllText(folder+"/checks.txt","PASS "+checks+"\nReal Unity UI/render captures; pointer raycasts. Mobile is TouchSim/aspect, not device certification.\n");
    }
    static void Click(string name)
    {
        Canvas.ForceUpdateCanvases();
        foreach(var button in UnityEngine.Object.FindObjectsOfType<Button>())
        {
            if(button.name!=name||!button.interactable)continue;
            var root=button.GetComponentInParent<Canvas>().rootCanvas;
            var pos=RectTransformUtility.WorldToScreenPoint(root.worldCamera,button.transform.TransformPoint(((RectTransform)button.transform).rect.center));
            var pointer=new PointerEventData(EventSystem.current){position=pos,pointerId=GameInput.TouchMode?0:-1,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Check(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==button.gameObject,"Pointer blocked: "+name);
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);return;
        }
        throw new InvalidOperationException("Missing button "+name);
    }
    static void Finish(bool pass,string reason)
    {if(finished)return;finished=true;code=pass?0:1;Debug.Log("V057_PLAYMODE_"+(pass?"PASS ":"FAIL ")+reason);EditorApplication.isPlaying=false;}
}
