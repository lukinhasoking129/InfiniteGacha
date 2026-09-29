using System;
using System.IO;
using System.Collections;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[InitializeOnLoad]
public static partial class V060PlayModeChecks
{
    const string Flag="V060.Play.Active";
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static bool started,finished;static int checks,code;static double deadline;static string error,folder;static Canvas canvas;
    static V060PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolation required");
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");SessionState.SetBool(Flag,true);Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        started=finished=false;checks=0;error=null;deadline=EditorApplication.timeSinceStartup+550;
        EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;
    }
    static void Observe(string text,string trace,LogType type){if(!finished && (type==LogType.Error || type==LogType.Exception || type==LogType.Assert))error=text;}
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    static void Tick()
    {
        if(finished && !EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(!finished && (error!=null || EditorApplication.timeSinceStartup>deadline)){Finish(false,error??"Timeout");return;}
        if(started || !EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null || ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while(!finished)
        {
            bool more;object next=null;
            try{more=work.MoveNext();if(more)next=work.Current;}
            catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){Finish(true,"Class choices, conversion, instructor, physical training, duel and notices");yield break;}
            yield return next;
        }
    }
    static IEnumerator Run(GachaUI ui)
    {
        folder="Docs/0.60.0/"+(GameInput.TouchMode?"TouchSim":"PC");Directory.CreateDirectory(folder);
        var s=V060DomainChecks.Fixture(8);var h=V060DomainChecks.PendingHero(s);V058ManualScene.Inject(ui,s);
        canvas=ui.gemsText.GetComponentInParent<Canvas>();ui.NavigationUI.Show(NexusPage.Nexus);yield return new WaitForSecondsRealtime(.4f);
        typeof(NexusNavigationUI).GetField("selectedBaseHero",Private).SetValue(ui.NavigationUI,h);
        Open(ui,s,NexusBuildingType.AdvancementHall);yield return null;
        var view=ProgressionManagementView.ActiveView;Check(view!=null,"Class UI not routed from Hall");int rng=s.randomState;
        foreach(string locale in new[]{"pt-BR","en","qps-ploc"})
        {GameText.SetLocale(locale,false);yield return null;foreach(var size in Sizes())Capture(locale+"-classes",size.x,size.y,view.transform);}
        GameText.SetLocale("pt-BR",false);yield return null;Click("DeferClass");yield return null;Check(h.progression.deferredDay==s.campaignDay,"Deferral button inert");
        Capture("Classe-adiada",1920,1080,view.transform);string option=h.progression.options[0].id,name=h.progression.options[0].name;
        Click("ChooseClass-"+option);yield return null;Check(!HeroProgressionRules.ClassPending(h) && h.heroClassName==name && h.level==20,"Class button failed");
        Click("CloseProgression");yield return null;Open(ui,s,NexusBuildingType.ConversionChamber);yield return null;view=ProgressionManagementView.ActiveView;
        var donor=s.heroes[1];donor.equippedMainHandId=donor.equippedOffHandId=donor.equippedArmorId=donor.storedSecondaryWeaponId=donor.equippedCargoId=donor.equippedConsumableId=null;
        donor.carriedGeneralItemIds?.Clear();donor.carriedConsumableIds?.Clear();view.Refresh();yield return null;
        foreach(string locale in new[]{"pt-BR","en","qps-ploc"})
        {GameText.SetLocale(locale,false);yield return null;foreach(var size in Sizes())Capture(locale+"-conversao",size.x,size.y,view.transform);}
        GameText.SetLocale("pt-BR",false);yield return null;Click("ConvertHero-"+donor.instanceId);yield return null;
        Check(s.heroes.Contains(donor),"Conversion happened before confirmation");foreach(var size in Sizes())Capture("Confirmar-conversao",size.x,size.y,view.transform);
        Click("ConfirmConversion");yield return null;Check(!s.heroes.Contains(donor) && RankedMaterialRules.Count(s,RankedMaterialKind.SpiritStoneBasic,EquipmentRank.F)>0,"Confirmed conversion failed");
        Click("CloseProgression");yield return null;Open(ui,s,NexusBuildingType.TrainingGround);yield return null;view=ProgressionManagementView.ActiveView;
        foreach(string locale in new[]{"pt-BR","en","qps-ploc"})
        {GameText.SetLocale(locale,false);yield return null;foreach(var size in Sizes())Capture(locale+"-treino",size.x,size.y,view.transform);}
        GameText.SetLocale("pt-BR",false);yield return null;var mentor=s.heroes[1];mentor.level=20;mentor.starGrade=2;mentor.fatigue=mentor.injuryDays=mentor.trauma=0;
        Click("TrainingMode-4");yield return null;Click("Instructor-"+mentor.instanceId);yield return null;
        Check(s.progression.instructorId==mentor.instanceId,"Instructor selection inert");foreach(var size in Sizes())Capture("Instrutor",size.x,size.y,view.transform);
        Click("TrainingMode-0");yield return null;h.fatigue=h.injuryDays=h.trauma=0;var other=s.heroes[2];other.fatigue=other.injuryDays=other.trauma=0;view.Refresh();yield return null;
        Click("SelectTraining-"+h.instanceId);yield return null;Click("SelectTraining-"+other.instanceId);yield return null;
        int supplies=s.trainingSupplies,xp=h.experience;ScrollToBottom(view);Click("StartTraining");yield return null;
        Check(s.trainingSupplies==supplies-2 && h.experience==xp,"Group training UI gave XP or wrong charge");
        ScrollToTop(view);Click("SelectTraining-"+other.instanceId);yield return null;Click("TrainingMode-3");yield return null;
        ScrollToBottom(view);Click("TrainingWeights");yield return null;ScrollToBottom(view);Click("StartTraining");yield return null;
        Check(s.progression.physicalSessions.Count==1,"Solo physical timer not started");foreach(var size in Sizes())Capture("Fisico-em-andamento",size.x,size.y,view.transform);
        Check(TrainingFacilityRules.CompletePhysical(s,s.progression.physicalSessions[0].endsTicks,out _),"Physical completion failed");
        ScrollToTop(view);Click("TrainingMode-5");yield return null;h.courage=other.courage=80;h.masterApproval=other.masterApproval=90;h.fatigue=other.fatigue=0;
        Click("DuelHero-"+h.instanceId);yield return null;Click("DuelHero-"+other.instanceId);yield return null;
        foreach(var size in Sizes())Capture("Duelo-consentimento",size.x,size.y,view.transform);Click("ConfirmDuel");yield return null;Check(h.fatigue>0,"Duel has no effect");
        Click("CloseProgression");yield return null;h.abilities.Clear();h.skills.Clear();var notice=ui.GetComponent<HeroSkillNoticeView>();int notices=notice.NoticesShown;
        HeroSkillRules.AddDevelopedAbility(h,"Proficiência com espada básica","Proficiência","Test","Test");yield return null;
        Check(notice.NoticesShown==notices+1 && notice.LastNotice.Contains("espada"),"New skill notice missing");Capture("Aviso-nova-habilidade",1920,1080,null);
        HeroSkillRules.AddDevelopedAbility(h,"Proficiência com escudo básica","Proficiência","Test","Test");HeroSkillRules.TryCombineCompatibleSkills(h,out _);yield return null;
        Check(notice.LastNotice.Contains("COMBINADAS"),"Combination notice missing");Capture("Aviso-combinacao",1920,1080,null);
        Check(s.randomState==rng,"UI/presentation consumed campaign RNG");
        File.WriteAllText(folder+"/checks.txt","PASS "+checks+"\nUnity captures, real UI raycasts, pointerId "+(GameInput.TouchMode?"touch":"mouse")+". Mobile device certification not performed.\n");
    }
    static void Open(GachaUI ui,GameSaveData s,NexusBuildingType type)
    {
        var building=NexusBaseRules.FindFirst(s,type);var world=ui.NavigationUI.AudioWorldView;
        typeof(NexusWorldView).GetField("selectedBuildingId",Private).SetValue(world,building.instanceId);
        typeof(NexusNavigationUI).GetMethod("OnBaseSelection",Private).Invoke(ui.NavigationUI,new object[]{building});Capture("Contexto-"+type,1920,1080,null);Click("OpenFunction");
    }
    static void Click(string name)
    {
        Canvas.ForceUpdateCanvases();foreach(var b in UnityEngine.Object.FindObjectsOfType<Button>())
        {
            if(b.name!=name || !b.interactable)continue;var c=b.GetComponentInParent<Canvas>().rootCanvas;
            var position=RectTransformUtility.WorldToScreenPoint(c.worldCamera,b.transform.TransformPoint(((RectTransform)b.transform).rect.center));
            var pointer=new PointerEventData(EventSystem.current){position=position,pointerId=GameInput.TouchMode?0:-1,button=PointerEventData.InputButton.Left};
            var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(pointer,hits);
            Check(hits.Count>0 && ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==b.gameObject,"Pointer blocked: "+name+" at "+position+" top="+(hits.Count>0?hits[0].gameObject.name:"none"));
            ExecuteEvents.Execute(b.gameObject,pointer,ExecuteEvents.pointerClickHandler);return;
        }
        throw new InvalidOperationException("Missing button "+name);
    }
    static void ScrollToBottom(ProgressionManagementView v){var s=v.GetComponentInChildren<ScrollRect>();s.verticalNormalizedPosition=0;Canvas.ForceUpdateCanvases();}
    static void ScrollToTop(ProgressionManagementView v){var s=v.GetComponentInChildren<ScrollRect>();s.verticalNormalizedPosition=1;Canvas.ForceUpdateCanvases();}
    static Vector2Int[] Sizes()=>new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(1920,1200),new Vector2Int(2340,1080),new Vector2Int(2360,1640),new Vector2Int(2520,1080),new Vector2Int(2556,1179),new Vector2Int(2560,1440),new Vector2Int(3840,2160)};
    static void Finish(bool pass,string reason){if(finished)return;finished=true;code=pass?0:1;Debug.Log("V060_PLAYMODE_"+(pass?"PASS ":"FAIL ")+reason);EditorApplication.isPlaying=false;}
}
