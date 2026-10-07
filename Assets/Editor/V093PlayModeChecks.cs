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
public static partial class V093PlayModeChecks
{
    const string Flag="V093.Active",Graphics="V093.Graphics";
    static bool started,finished;static int checks,code;static double deadline;static string failure;
    static readonly List<string> metrics=new List<string>();
    static V093PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()=>Begin(false);
    public static void RunBatch()=>Begin(true);
    static string Output=>SessionState.GetString("V093.Output","Docs/0.93.0");
    public static void RunPolishHeadlessBatch(){SessionState.SetString("V093.Output","Docs/0.94.0");Begin(false);}
    public static void RunPolishBatch(){SessionState.SetString("V093.Output","Docs/0.94.0");Begin(true);}
    static void Begin(bool graphics)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        SessionState.SetBool(Flag,true);SessionState.SetBool(Graphics,graphics);EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {started=finished=false;checks=code=0;failure=null;deadline=EditorApplication.timeSinceStartup+480;metrics.Clear();metrics.Add("operation,elapsed_ms,managed_memory_bytes,objects,cameras,render_textures,scope");EditorApplication.update-=Tick;EditorApplication.update+=Tick;Application.logMessageReceived-=Observe;Application.logMessageReceived+=Observe;}
    static void Observe(string message,string trace,LogType type){if(!finished&&(type==LogType.Error||type==LogType.Exception))failure=message;}
    static void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;Application.logMessageReceived-=Observe;EditorApplication.Exit(code);return;}
        if(failure!=null||EditorApplication.timeSinceStartup>deadline){Finish(false,failure??"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui?.NavigationUI==null||ui.StartupUI==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator run)
    {
        while(!finished)
        {bool more;object next=null;try{more=run.MoveNext();if(more)next=run.Current;}catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}if(!more){Finish(true,"Selection, repeat, skip, details, UI lifecycle and immutable presentation");yield break;}yield return next;}
    }
    static IEnumerator Run(GachaUI ui)
    {
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.ftue=null;save.story=null;save.activeMission=null;save.gold=1000000;save.gems=100000;save.testMode=false;
        NexusBaseRules.FindFirst(save,NexusBuildingType.Inn).level=10;ui.currency.RefreshFromSave();ui.StartupUI.DismissForAutomatedTest();
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        var view=ui.SummonHub;Check(view!=null,"Integrated selection missing");view.Preferences.Restore();ui.Ceremony.ManualClock=true;ui.EquipmentSummons.Ceremony.ManualClock=true;
        Measure("open_selection",()=>ui.NavigationUI.Show(NexusPage.Altar));yield return null;yield return null;
        if(Output=="Docs/0.94.0")yield return V094PlayModeChecks.Selection(ui);
        string initial=Digest(save);Capture(ui,"Heroes");
        view.Select(false,SummonTier.Advanced);yield return null;Check(!GameObject.Find("SummonPullTen"),"Advanced offers unsupported x10");Capture(ui,"Advanced");
        view.Select(false,SummonTier.Premium);yield return null;Capture(ui,"Premium");view.OpenRates();yield return null;Capture(ui,"Probabilities");yield return null;Click("CloseSummonDialog");yield return null;
        view.OpenHistory();yield return null;Capture(ui,"History");yield return null;Click("CloseSummonDialog");yield return null;
        view.OpenPresentation();yield return null;Capture(ui,"Presentation");yield return null;Click("CloseSummonDialog");yield return null;
        Measure("equipment_tab",()=>view.Select(true,SummonTier.Standard));yield return null;Capture(ui,"Equipment");view.OpenHistory();yield return null;Capture(ui,"EquipmentHistory");yield return null;Click("CloseSummonDialog");yield return null;
        Check(initial==Digest(save),"Browsing changed RNG/resources/pity");
        yield return PresentationPreferences(ui);
        foreach(bool touch in new[]{false,true})
        {
            GameInput.ForceTouchForTests=touch;view.RebuildLayoutNow();view.Select(false,SummonTier.Standard);
            for(int repeat=0;repeat<3;repeat++)
            {
                int gold=save.gold,pulls=save.totalPulls;ui.OnPullOnce();yield return null;ui.Ceremony.SkipAll();yield return null;
                Check(save.gold==gold-GachaUI.StandardCost&&save.totalPulls==pulls+1,"Single hero charge");
                Check(GameObject.Find("FocusBest")==null,"Redundant best-result action in single hero result");
                if(repeat==0&&!touch){Capture(ui,"HeroGoldResult");yield return null;}
                ui.RequestRepeatHeroSummon();yield return null;Check(!GameObject.Find("SummonSpendConfirmation"),"Gold repeat confirmation");Check(save.gold==gold-2*GachaUI.StandardCost,"Gold repeat did not execute once");ui.Ceremony.Close();yield return null;
            }
            ui.OnPullAdvanced();yield return null;ui.Ceremony.SkipAll();yield return null;int gems=save.gems;string before=Digest(save);
            ui.RequestRepeatHeroSummon();yield return null;Check(GameObject.Find("ConfirmSummon")!=null,"Missing gem confirmation");
            Check(GameObject.Find("Expense").GetComponent<Text>().text.Contains(GachaUI.AdvancedCost.ToString()),"Confirmation exact cost");Capture(ui,"GemConfirmation");yield return null;Click("CancelSummon",touch?1:-1);yield return null;Check(before==Digest(save),"Cancel changed state");
            for(int repeat=0;repeat<3;repeat++){ui.RequestRepeatHeroSummon();yield return null;var button=GameObject.Find("ConfirmSummon").GetComponent<Button>();Click("ConfirmSummon",touch?1:-1);button.onClick.Invoke();yield return null;Check(save.gems==gems-GachaUI.AdvancedCost*(repeat+1),"Gem repeat duplicate charge");ui.Ceremony.SkipAll();yield return null;}
            // A valid dialog may become invalid while open. Recheck housing and balance.
            ui.RequestRepeatHeroSummon();yield return null;int beforeCount=save.heroes.Count;
            while(NexusHousingRules.LivingCount(save)<NexusEconomyRules.HeroCapacity(save))save.heroes.Add(new HeroInstance{instanceId="housing_"+save.heroes.Count,isAlive=true});
            string blocked=Digest(save);Click("ConfirmSummon",touch?1:-1);yield return null;Check(blocked==Digest(save),"Capacity changed after dialog spent resources");Click("CancelSummon",touch?1:-1);save.heroes.RemoveRange(beforeCount,save.heroes.Count-beforeCount);
            ui.RequestRepeatHeroSummon();yield return null;int reserve=save.gems;save.gems=0;blocked=Digest(save);Click("ConfirmSummon",touch?1:-1);yield return null;Check(blocked==Digest(save),"Balance changed after dialog spent resources");Click("CancelSummon",touch?1:-1);save.gems=reserve;ui.currency.RefreshFromSave();
            ui.Ceremony.Close();yield return null;view.Select(true,SummonTier.Standard);
            for(int repeat=0;repeat<3;repeat++){int gold=save.gold;ui.EquipmentSummons.PullFromSelection(1);yield return null;ui.EquipmentSummons.Ceremony.SkipAll();yield return null;if(repeat==0&&!touch){Capture(ui,"EquipmentGoldResult");yield return null;}ui.EquipmentSummons.RequestRepeat();yield return null;Check(!GameObject.Find("SummonSpendConfirmation")&&save.gold==gold-2*EquipmentGachaRules.CostPerPull,"Item repeat duplicated/confirmed gold");ui.EquipmentSummons.Ceremony.Close();yield return null;}
        }
        GameInput.ForceTouchForTests=false;
        yield return HeroResults(ui);yield return ItemResults(ui);
        view.Select(false,SummonTier.Standard);int existing=save.heroes.Count;int housing=NexusEconomyRules.HeroCapacity(save);int slots=NexusEconomyRules.HeroSlotsAvailable(save);
        Check(SummonSelectionProjection.Unavailable(save,ui.gacha,false,SummonTier.Standard,10)==null||slots<10,"Unexpected capacity projection");
        foreach(bool items in new[]{false,true})foreach(bool quick in new[]{false,true})foreach(bool skip in new[]{false,true})
        {
            var p=view.Preferences;p.quick=quick;p.skip=skip;save.summonPresentation=p;
            string before=Digest(save);
            if(items){ui.EquipmentSummons.Ceremony.Begin(new[]{save.equipmentInventory[0]});ui.EquipmentSummons.Ceremony.SkipAll();ui.EquipmentSummons.Ceremony.Close();}
            else {ui.Ceremony.Begin(new[]{save.heroes[0]});ui.Ceremony.SkipAll();ui.Ceremony.Close();}
            yield return null;Check(before==Digest(save),"Presentation option changed outcomes");
        }
        view.Preferences.Restore();save.summonPresentation=view.Preferences;GameSaveService.Save();
        var persisted=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));Check(persisted.summonPresentation!=null&&persisted.totalPulls==save.totalPulls&&persisted.advancedPullsSinceLegendary==save.advancedPullsSinceLegendary,"Confirmed pull lost in persisted snapshot");
        int cameras=Resources.FindObjectsOfTypeAll<Camera>().Length,textures=Resources.FindObjectsOfTypeAll<RenderTexture>().Length;
        for(int iteration=0;iteration<20;iteration++)
        {ui.Ceremony.Begin(new[]{save.heroes[0]});ui.Ceremony.SkipAll();yield return null;ui.Ceremony.Close();yield return null;ui.EquipmentSummons.Ceremony.Begin(new[]{save.equipmentInventory[0]});ui.EquipmentSummons.Ceremony.SkipAll();yield return null;ui.EquipmentSummons.Ceremony.Close();yield return null;}
        Check(Resources.FindObjectsOfTypeAll<Camera>().Length<=cameras&&Resources.FindObjectsOfTypeAll<RenderTexture>().Length<=textures,"Camera/RT growth during repeated presentation");
        Measure("settled_after_40_ceremonies",()=>{});
        view.Refresh();yield return null;
    }
    static IEnumerator HeroResults(GachaUI ui)
    {
        var save=GameSaveService.Current;var samples=new List<HeroInstance>();for(int i=0;i<10;i++){var h=ModularCharacterChecks.ReviewHero(i%2==1);h.instanceId="v093_hero_"+i;h.starGrade=i==7?5:1;h.displayName="Herói "+i;samples.Add(h);}
        foreach(int grade in new[]{1,5})
        {var hero=samples.First(h=>h.starGrade==grade);ui.Ceremony.Begin(new[]{hero});yield return null;ui.Ceremony.Evaluate(.25f);Capture(ui,"Hero"+grade+"Portal");ui.Ceremony.Evaluate(.72f);yield return null;Capture(ui,"Hero"+grade+"Reveal");ui.Ceremony.Evaluate(1);yield return null;Capture(ui,"Hero"+grade+"Card");ui.Ceremony.SkipAll();yield return null;ui.Ceremony.Close();yield return null;}
        Measure("hero_x10_summary",()=>{ui.Ceremony.Begin(samples);ui.Ceremony.SkipAll();});yield return null;yield return null;Capture(ui,"HeroX10");
        Check(UnityEngine.Object.FindObjectsOfType<SummonHeroCard>().Length==10,"Hidden x10 results");
        Check(UnityEngine.Object.FindObjectsOfType<SummonHeroCard>().All(c=>!c.ShowingModel),"A model active for each summary result");
        yield return SummaryContext(ui,false);
        var card=UnityEngine.Object.FindObjectsOfType<SummonHeroCard>().First();card.ShowDetails();yield return null;Capture(ui,"HeroDetails");HeroPreviewPanel.Instance.HideSummonDetails();Check(ui.Ceremony.Summary,"Detail closed summary");
        card.Flip();yield return null;var second=UnityEngine.Object.FindObjectsOfType<SummonHeroCard>().First(c=>c!=card);second.Flip();yield return null;Check(UnityEngine.Object.FindObjectsOfType<SummonHeroCard>().Count(c=>c.ShowingModel)<=1,"Multiple live models in summary");
        ui.Ceremony.Close();yield return null;ui.SummonHub.Preferences.list=true;save.summonPresentation=ui.SummonHub.Preferences;
        ui.Ceremony.Begin(samples);ui.Ceremony.SkipAll();yield return null;yield return null;Capture(ui,"HeroX10List");ui.Ceremony.Close();yield return null;ui.SummonHub.Preferences.list=false;
    }
    static IEnumerator ItemResults(GachaUI ui)
    {
        var examples=new List<EquipmentInstance>();foreach(EquipmentRank rank in new[]{EquipmentRank.F,EquipmentRank.S})
        {var item=new EquipmentInstance{instanceId="v093_item_"+rank,displayName="Lâmina do Horizonte",kind=EquipmentKind.Weapon,weapon=HeroWeapon.Sword,rank=rank};examples.Add(item);ui.EquipmentSummons.Ceremony.Begin(new[]{item});yield return null;ui.EquipmentSummons.Ceremony.Evaluate(.25f);Capture(ui,"Item"+rank+"Portal");ui.EquipmentSummons.Ceremony.Evaluate(1);yield return null;Capture(ui,"Item"+rank+"Reveal");ui.EquipmentSummons.Ceremony.SkipAll();yield return null;Click("ItemDetails");yield return null;Capture(ui,"ItemDetails"+rank);foreach(var d in UnityEngine.Object.FindObjectsOfType<EquipmentDetailsUI>())d.Hide();Check(ui.EquipmentSummons.Ceremony.Summary,"Item detail lost result");ui.EquipmentSummons.Ceremony.Close();yield return null;}
        while(examples.Count<10)examples.Add(examples[0]);Measure("item_x10_summary",()=>{ui.EquipmentSummons.Ceremony.Begin(examples);ui.EquipmentSummons.Ceremony.SkipAll();});yield return null;yield return null;Capture(ui,"ItemX10");Check(UnityEngine.Object.FindObjectsOfType<ItemIconGraphic>().Count(g=>g.gameObject.name=="EquipmentIcon")==10,"Item x10 missing results");yield return SummaryContext(ui,true);ui.EquipmentSummons.Ceremony.Close();yield return null;
        foreach(int size in new[]{0,1,2})
        {ui.SummonHub.Preferences.size=size;ui.EquipmentSummons.Ceremony.Begin(examples);ui.EquipmentSummons.Ceremony.SkipAll();yield return null;Canvas.ForceUpdateCanvases();ValidateCeremonyActions(GameObject.Find("EquipmentSummonCeremony").transform);ui.EquipmentSummons.Ceremony.Close();yield return null;}
        ui.SummonHub.Preferences.size=1;
        Check(GameObject.Find("SummonPullOne").GetComponent<Button>().interactable,"Selection stayed disabled after summary");
    }
    static string Digest(GameSaveData s)=>s.randomState+"/"+s.equipmentRandomState+"/"+s.gold+"/"+s.gems+"/"+s.totalPulls+"/"+s.totalEquipmentPulls+"/"+s.advancedPullsSinceLegendary+"/"+s.equipmentPullsSinceEpic+"/"+s.heroes.Count+"/"+s.equipmentInventory.Count;
    static void Click(string name,int pointer=-1)
    {var button=GameObject.Find(name)?.GetComponent<Button>();Check(button!=null&&button.interactable,"Missing/disabled "+name);Canvas.ForceUpdateCanvases();var data=new PointerEventData(EventSystem.current){pointerId=pointer,button=PointerEventData.InputButton.Left};
        if(SessionState.GetBool(Graphics,false)){var canvas=button.GetComponentInParent<Canvas>().rootCanvas;data.position=RectTransformUtility.WorldToScreenPoint(canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera,button.transform.TransformPoint(((RectTransform)button.transform).rect.center));var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);Check(hits.Count>0&&ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject)==button.gameObject,"Occluded "+name+" at="+data.position+" hits="+string.Join(",",hits.Take(4).Select(h=>h.gameObject.name)));}
        ExecuteEvents.Execute(button.gameObject,data,ExecuteEvents.pointerClickHandler);}
    static void Measure(string operation,Action action)
    {var timer=System.Diagnostics.Stopwatch.StartNew();action();timer.Stop();metrics.Add(operation+","+timer.Elapsed.TotalMilliseconds.ToString("F4",System.Globalization.CultureInfo.InvariantCulture)+","+GC.GetTotalMemory(false)+","+Resources.FindObjectsOfTypeAll<GameObject>().Length+","+UnityEngine.Object.FindObjectsOfType<Camera>().Length+","+Resources.FindObjectsOfTypeAll<RenderTexture>().Length+",Editor_call_not_player_frame_GC_unavailable");}
    static void Finish(bool ok,string why)
    {if(finished)return;finished=true;code=ok?0:1;Directory.CreateDirectory(Output);File.WriteAllText(Output+"/"+(SessionState.GetBool(Graphics,false)?"ui":"playmode")+"-result.txt",(ok?"PASS ":"FAIL ")+checks+"\n"+why);File.WriteAllLines(Output+"/ui-metrics.csv",metrics);Debug.Log("V093_PLAY_"+(ok?"PASS ":"FAIL ")+checks+" "+why);GameInput.ForceTouchForTests=false;if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
}
