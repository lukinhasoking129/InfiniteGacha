using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public static partial class V102CombatHudChecks
{
    const string Key="V102.CombatHud.Active";
    static bool started,finished; static int code; static double deadline;static bool exceptions;
    static V102CombatHudChecks(){if(SessionState.GetBool(Key,false))Subscribe();}
    public static void RunBaselineBatch(){Begin(true);}
    public static void RunBatch(){Begin(false);}
    public static void RunTouchBatch(){SessionState.SetBool(Key+".Touch",true);Begin(false);}
    public static void RunPolishBatch(){SessionState.SetBool(Key+".Polish",true);Begin(false);}
    public static void RunPolishTouchBatch(){SessionState.SetBool(Key+".Touch",true);RunPolishBatch();}
    static string EvidenceRoot=>"Docs/"+(SessionState.GetBool(Key+".Polish",false)?"0.102.1":"0.102.0");
    static void Begin(bool baseline)
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
        SessionState.SetBool(Key,true);SessionState.SetBool(Key+".Before",baseline);
        EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){Application.logMessageReceived-=Log;Application.logMessageReceived+=Log;GameInput.ForceTouchForTests=SessionState.GetBool(Key+".Touch",false);deadline=EditorApplication.timeSinceStartup+240;EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
    static void Log(string message,string stack,LogType type){if(type==LogType.Exception||type==LogType.Error){exceptions=true;code=1;}}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Key);EditorApplication.update-=Tick;EditorApplication.Exit(code);return;}
        if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;
        var ui=UnityEngine.Object.FindObjectOfType<GachaUI>();if(ui==null||ui.StartupUI==null||ui.Expedition==null)return;
        started=true;ui.StartCoroutine(Safe(Run(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        var pending=new System.Collections.Generic.Stack<IEnumerator>();pending.Push(work);
        while(pending.Count>0){bool more;object next=null;try{var current=pending.Peek();more=current.MoveNext();if(more)next=current.Current;}catch(Exception e){Debug.LogException(e);Finish(false,e.Message);yield break;}
            if(!more){pending.Pop();continue;}if(next is IEnumerator nested)pending.Push(nested);else yield return next;}
        Finish(true,"PASS");
    }
    static IEnumerator Run(GachaUI ui)
    {
        yield return null;ui.StartupUI.DismissForAutomatedTest();
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.partyHeroIds.Clear();save.tacticsResearchLevel=10;
        for(int i=0;i<5;i++){var h=ModularCharacterChecks.ReviewHero(i%2==1);h.instanceId="v102-review-"+i;
            h.trust=h.morale=h.courage=95;h.temperament=HeroTemperament.Disciplined;save.heroes.Add(h);save.partyHeroIds.Add(h.instanceId);}
        ui.inventory.NotifyProgressChanged();ui.Expedition.StartOrResume();
        if(ui.Expedition.Run==null||!ui.Expedition.ArenaOpen)throw new InvalidOperationException("Fixture did not open arena: "+ui.Expedition.LastMessage);
        ui.Expedition.AcceptBriefing();ui.Expedition.enabled=false;
        var arena=ui.GetComponent<ExpeditionArenaView>();var run=ui.Expedition.Run;
        var briefing=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/MissionBriefingPopup");
        if(briefing!=null)briefing.gameObject.SetActive(false);
        bool baseline=SessionState.GetBool(Key+".Before",false);
        if(SessionState.GetBool(Key+".Polish",false))arena.CombatHud.RestorePreferences();
        V1002Capture.Folder=EvidenceRoot+"/"+(baseline?"Before":GameInput.TouchMode?"TouchCaptures":"Captures");
        yield return null;yield return null;
        int hash=MissionReplayRules.Checksum(run);int rng=save.randomState;
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3840,2160),new Vector2Int(2520,1080),new Vector2Int(1600,900),new Vector2Int(2360,1640)})
            V1002Capture.Save(ui,"Manual",size.x,size.y,()=>{arena.RenderState(run,false);if(SessionState.GetBool(Key+".Polish",false))VerifyPolishRoster(ui);});
        save.combatControlMode=CombatControlMode.Automatic;arena.RenderState(run,false);yield return null;
        V1002Capture.Save(ui,"Automatic",1366,768,()=>arena.RenderState(run,false));
        run.heroes[1].nearDeath=true;run.heroes[1].bleeding=true;run.heroes[1].bleedOutTime=19;run.heroes[1].hp=0;
        arena.RenderState(run,false);yield return new WaitForSecondsRealtime(.12f);
        V1002Capture.Save(ui,"Critical",1920,1080,()=>arena.RenderState(run,false));
        V1002Capture.Save(ui,"Paused",1920,1080,()=>arena.RenderState(run,true));
        if(!baseline)
        {
            run.heroes[1].nearDeath=run.heroes[1].bleeding=false;run.heroes[1].hp=run.heroes[1].maxHp;
            save.combatControlMode=CombatControlMode.ManualLeader;
            arena.RenderState(run,false);yield return new WaitForSecondsRealtime(.12f);
            var hud=arena.CombatHud;string before=JsonUtility.ToJson(save);
            hud.TogglePalette();if(TowerChoicePopup.BlocksInput)throw new InvalidOperationException("Quick orders block all input");
            V1002Capture.Save(ui,"Orders",1920,1080,()=>{arena.RenderState(run,false);hud.Layout();});
            if(before!=JsonUtility.ToJson(save))throw new InvalidOperationException("Quick palette mutated campaign");hud.CloseQuickPanels();
            foreach(string locale in new[]{"en",GameText.PseudoLocale})
            {GameText.SetLocale(locale,false);yield return new WaitForSecondsRealtime(.12f);V1002Capture.Save(ui,"Locale-"+locale,1366,768,()=>{arena.RenderState(run,false);hud.Layout();});}
            GameText.SetLocale("pt-BR",false);save.accessibilityFontPercent=150;yield return new WaitForSecondsRealtime(.12f);
            V1002Capture.Save(ui,"Font150",1366,768,()=>{arena.RenderState(run,false);hud.Layout();});save.accessibilityFontPercent=100;
            if(SessionState.GetBool(Key+".Polish",false))yield return PolishReview(ui,arena);
            CheckCommands(ui,arena);
            yield return CheckLivePalette(ui,arena);
            yield return Demonstrate(ui,arena);
        }
        File.WriteAllText(EvidenceRoot+"/"+(baseline?"baseline":"playmode")+"-results.txt",
            "Isolated validation fixture; controller Update disabled during static captures. Baseline checksum "+hash+"; RNG "+rng+". No device certification.\n");
    }
    static void CheckCommands(GachaUI ui,ExpeditionArenaView arena)
    {
        var hud=arena.CombatHud;var initial=JsonUtility.ToJson(GameSaveService.Current);
        string firstRun=null,firstReplay=null;var times=new System.Collections.Generic.List<double>();
        using(GameSaveService.OpenIsolatedValidationStore())
        {
            for(int pass=0;pass<2;pass++)
            {
                var save=JsonUtility.FromJson<GameSaveData>(initial);
                typeof(GameSaveService).GetField("current",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).SetValue(null,save);
                var run=save.activeMission;int count=save.activeMissionReplay.commands.Count;
                foreach(var order in new[]{SquadOrder.Advance,SquadOrder.Focus,SquadOrder.Protect,SquadOrder.DefendPosition,SquadOrder.PrioritizeSurvival,SquadOrder.Focus,SquadOrder.Focus})
                {if(pass==0){hud.SendOrder(order);times.Add(hud.LastCommandMilliseconds);}else ui.Expedition.SetOrder(order);}
                if(save.activeMissionReplay.commands.Count!=count+7)throw new InvalidOperationException("Sequence/repeated order lost or duplicated");
                if(!GameSaveService.LastSaveSucceeded)throw new InvalidOperationException("Official isolated save failed");
                string state=JsonUtility.ToJson(run),replay=JsonUtility.ToJson(save.activeMissionReplay);
                if(pass==0){firstRun=state;firstReplay=replay;}else if(state!=firstRun||replay!=firstReplay)throw new InvalidOperationException("HUD differs from official commands at same tick");
                if(pass==0)
                {
                    string before=JsonUtility.ToJson(save);hud.TogglePalette();hud.CloseQuickPanels();hud.SavePreferences();
                    if(before!=JsonUtility.ToJson(save))throw new InvalidOperationException("UI preferences mutated mission");
                    int prior=save.activeMissionReplay.commands.Count;hud.SendOrder(SquadOrder.Retreat);
                    if(save.activeMissionReplay.commands.Count!=prior)throw new InvalidOperationException("Tower retreat bypass");
                    ui.Expedition.SelectFormation(SquadFormation.Wedge);
                    arena.RenderState(run,false);V1002Capture.Save(ui,"Formation",1920,1080,()=>hud.Layout());
                    // Formation fixture is not part of the same-tick order comparison.
                }
            }
        }
        File.WriteAllText(EvidenceRoot+"/command-results"+(GameInput.TouchMode?"-touch":"")+".txt",
            "PASS: 7 orders including 2 deliberate repeats at the same tick; HUD matches official controller run and replay bytes. Tower retreat blocked. Presentation/preference pure.\n"+
            "Callback through synchronous official save in isolated disk store (ms): "+string.Join(", ",times)+"\nThis is not pointer-to-frame or hero obedience latency.\n");
    }
    static IEnumerator CheckLivePalette(GachaUI ui,ExpeditionArenaView arena)
    {
        var hud=arena.CombatHud;var run=ui.Expedition.Run;
        if(ui.Expedition.SimulationPaused)ui.Expedition.TogglePause();
        GameInput.Touch.Reset();GameInput.Touch.SetMove(new Vector2(.4f,.1f));
        float initialElapsed=run.elapsed;hud.TogglePalette();ui.Expedition.enabled=true;
        yield return new WaitForSecondsRealtime(.3f);
        bool advanced=run.elapsed>initialElapsed;
        bool palettePreserved=hud.PaletteVisible&&!TowerChoicePopup.BlocksInput&&!ui.Expedition.SimulationPaused;
        bool movementPreserved=GameInput.Touch.Move.sqrMagnitude>.1f;
        ui.Expedition.enabled=false;hud.CloseQuickPanels();GameInput.Touch.Reset();
        if(!advanced||!palettePreserved||!movementPreserved)throw new InvalidOperationException("Live controller did not continue with quick palette open");
        File.WriteAllText(EvidenceRoot+"/live-palette"+(GameInput.TouchMode?"-touch":"")+".txt",
            "PASS: real ExpeditionController.Update advanced mission with quick palette open; no modal block/pause, touch source movement preserved. Elapsed delta: "+(run.elapsed-initialElapsed)+". Not hardware latency certification.");
    }
    static IEnumerator Demonstrate(GachaUI ui,ExpeditionArenaView arena)
    {
        var hud=arena.CombatHud;var run=ui.Expedition.Run;var canvas=ui.gemsText.GetComponentInParent<Canvas>().rootCanvas;
        var root=canvas.transform.Find("ExpeditionScreen/CombatHud102");
        if(root.GetComponent<SummonUiScope>()==null)throw new InvalidOperationException("HUD must own its theme/localization");
        hud.CloseQuickPanels();arena.RenderState(run,false);yield return null;
        var eventSystem=UnityEngine.EventSystems.EventSystem.current;
        var orderButton=root.Find("Commands/"+(GameInput.TouchMode?"Quick1":"Order1"));
        GameInput.Touch.SetMove(new Vector2(.7f,.2f));
        int before=hud.CommandsDispatched;
        var pointer=new UnityEngine.EventSystems.PointerEventData(eventSystem){pointerId=12,button=UnityEngine.EventSystems.PointerEventData.InputButton.Left};
        UnityEngine.EventSystems.ExecuteEvents.Execute(orderButton.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
        if(hud.CommandsDispatched!=before+1||GameInput.Touch.Move.sqrMagnitude<.1f)throw new InvalidOperationException("Order gesture duplicated or cleared movement");
        hud.TogglePalette();if(TowerChoicePopup.BlocksInput||ui.Expedition.SimulationPaused)throw new InvalidOperationException("Palette pauses or globally blocks input");
        if(GameInput.TouchMode)
        {
            var attack=root.Find("Actions/Attack");var hold=attack.GetComponent<CombatHudHoldAction>();
            hold.OnPointerDown(pointer);if(!GameInput.Touch.Held(GameAction.Attack))throw new InvalidOperationException("Touch attack not held");
            hud.SendOrder(SquadOrder.DefendPosition);
            if(!GameInput.Touch.Held(GameAction.Attack)||GameInput.Touch.Move.sqrMagnitude<.1f)throw new InvalidOperationException("Order interrupted simultaneous action");
            var otherPointer=new UnityEngine.EventSystems.PointerEventData(eventSystem){pointerId=13};
            hold.OnPointerUp(otherPointer);if(!GameInput.Touch.Held(GameAction.Attack))throw new InvalidOperationException("Other pointer released owned attack");
            hold.OnPointerUp(pointer);if(GameInput.Touch.Held(GameAction.Attack))throw new InvalidOperationException("Attack stuck after pointer up");
            hold.OnPointerDown(pointer);hud.SendMessage("OnApplicationFocus",false);hold.SendMessage("OnApplicationFocus",false);
            if(GameInput.Touch.Held(GameAction.Attack)||GameInput.Touch.Pressed(GameAction.Attack))throw new InvalidOperationException("Attack held/queued after focus loss callback");
        }
        hud.CloseQuickPanels();GameInput.Touch.Reset();
        var elapsed=run.elapsed;string folder=EvidenceRoot+"/Sequence"+(GameInput.TouchMode?"-Touch":"-PC");
        string captureFolder=V1002Capture.Folder;V1002Capture.Folder=folder;
        for(int frame=0;frame<40;frame++)
        {
            if(frame%10==0)
            {
                var order=(SquadOrder)new[]{0,1,4,7}[frame/10];hud.SendOrder(order);
            }
            if(run.phase==MissionPhase.Active)MissionSimulation.Step(run,.05f,.3f,.1f,true,false,false);
            arena.RenderState(run,false);yield return null;
            V1002Capture.Save(ui,"Frame"+frame.ToString("D3"),1280,720,()=>hud.Layout());
        }
        V1002Capture.Folder=captureFolder;
        File.WriteAllText(folder+"/scope.txt","40 real Unity frames; isolated fixture driven by 0.05s domain steps and deliberate pointer callback. No physical device or hardware latency certification. Elapsed delta: "+(run.elapsed-elapsed));
        var replayField=typeof(ExpeditionController).GetField("playbackRun",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
        replayField.SetValue(ui.Expedition,JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(run)));
        before=hud.CommandsDispatched;hud.SendOrder(SquadOrder.Advance);
        if(hud.CommandsDispatched!=before)throw new InvalidOperationException("Replay accepted live order");
        V1002Capture.Save(ui,"Replay",1920,1080,()=>arena.RenderState(ui.Expedition.Run,false));replayField.SetValue(ui.Expedition,null);
        if(run.phase!=MissionPhase.Active)
        {
            // The sequence may legitimately finish this isolated mission. Verify the
            // terminal contract, then restore an active presentation fixture for focus tests.
            arena.RenderState(run,false);
            if(root.Find("Actions").gameObject.activeInHierarchy)throw new InvalidOperationException("Terminal controls remain visible");
            run.phase=MissionPhase.Active;arena.RenderState(run,false);
        }
        ui.Expedition.SelectTarget(run.enemies[0].id);yield return new WaitForSecondsRealtime(.12f);
        V1002Capture.Save(ui,"Target",1920,1080,()=>arena.RenderState(run,false));
        root.Find("Actions/Formations").GetComponent<Button>().onClick.Invoke();
        V1002Capture.Save(ui,"Formations",1920,1080,()=>{arena.RenderState(run,false);hud.Layout();});
        eventSystem.SetSelectedGameObject(root.Find("FormationPalette/Formation0").gameObject);hud.CloseQuickPanels();
        if(eventSystem.currentSelectedGameObject!=root.Find("Actions/Formations").gameObject)throw new InvalidOperationException("Keyboard focus remained inside closed palette");
        root.Find("Mode/Options").GetComponent<Button>().onClick.Invoke();yield return null;
        V1002Capture.Save(ui,"More",1920,1080,()=>ui.GetComponent<TowerChoicePopup>().ReflowForViewport());
        var choices=ui.GetComponent<TowerChoicePopup>();choices.Content.Find("Preferences").GetComponent<Button>().onClick.Invoke();yield return null;
        V1002Capture.Save(ui,"Preferences",1920,1080,()=>choices.ReflowForViewport());choices.Close();
        var row=root.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.name=="Participant"+run.heroes[0].id);
        if(row!=null){row.onClick.Invoke();yield return null;V1002Capture.Save(ui,"ParticipantConsultation",1920,1080,()=>choices.ReflowForViewport());choices.Close();}
        int objects=root.GetComponentsInChildren<Transform>().Count(t=>t.gameObject.activeInHierarchy);
        File.WriteAllText(EvidenceRoot+"/hud-metrics"+(GameInput.TouchMode?"-touch":"")+".txt","Active HUD transforms: "+objects+"\nHUD cameras: "+root.GetComponentsInChildren<Camera>(true).Length+"\nNo baseline object/GC/frame metric recorded. Capture-only camera is disposed by V1002Capture.\n");
    }
    static void Finish(bool success,string message){if(finished)return;finished=true;code=success&&!exceptions?0:1;Debug.Log("[V102 Combat HUD] "+message);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();}
}
