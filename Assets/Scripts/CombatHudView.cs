using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// One persistent HUD per arena. Quick palettes intentionally have no modal shield.
public sealed partial class CombatHudView : MonoBehaviour
{
    ExpeditionController controller;Font font;RectTransform root;
    Text objective,mode,target,targetHealth,feedback,identity,orderLabel,formationLabel,critical;
    RectTransform objectivePlate,targetPlate,modePlate,roster,rosterContent,commands,actions,palette,formations;
    Button pause,attack,skill,automatic,allOrders,formationToggle;
    readonly Button[] orderButtons=new Button[8],formationButtons=new Button[4];
    readonly Button[] quickButtons=new Button[4];
    readonly Dictionary<string,Row> rows=new Dictionary<string,Row>();
    Action<string> inspect;Action options,targetPicker;
    CombatHudPreferences preferences;bool touch;Vector2 lastSize;int lastFont;float nextVitals,lastCanvasScale;
    string focusId;MissionRun run;bool paused,replay;float feedbackUntil;
    public bool ShowEnemyNames {get;set;}
    int lastDiscreteSignature=int.MinValue;
    public double LastCommandMilliseconds {get;private set;}
    public int CommandsDispatched {get;private set;}
    public bool PaletteVisible=>palette!=null&&palette.gameObject.activeSelf;
    public CombatHudPreferences Preferences=>preferences;
    public static string T(string key,params TextArgument[] args)=>CombatHudState.T(key,args);
    sealed class Row{public RectTransform root;public Text label,state,glyph;public Image health,signal;public Button button;public CombatHealthReadout readout;public int vitalSignature,presentedHp,presentedMax;public bool signatureReady;public CombatUnit vitalOwner;}
    static readonly Color Ink=new Color(.018f,.031f,.05f,.92f),Accent=new Color(.32f,.81f,.9f),Normal=new Color(.058f,.088f,.12f,.96f);
    public void Initialize(RectTransform parent,ExpeditionController service,Font typeface,Action<string> showUnit,
        Action showOptions,Action showParticipants,Action showCamera,Action chooseTarget)
    {
        controller=service;font=typeface;inspect=showUnit;options=showOptions;targetPicker=chooseTarget;
        root=RosterUiElements.Rect("CombatHud102",parent);root.gameObject.AddComponent<SummonUiScope>();RosterUiElements.Stretch(root);
        touch=GameInput.TouchMode;preferences=CombatHudPreferences.Load(touch);
        objectivePlate=Plate("Objective",root);objective=Caption("ObjectiveText",objectivePlate,18);
        targetPlate=Plate("Target",root);target=Caption("TargetText",targetPlate,17);targetHealth=Caption("TargetHealth",targetPlate,17);targetHealth.fontStyle=FontStyle.Bold;targetPlate.gameObject.AddComponent<Button>().onClick.AddListener(()=>targetPicker());
        modePlate=Plate("Mode",root);mode=Caption("ModeText",modePlate,17);
        pause=Control("Pause",modePlate,T("pause"),()=>controller.TogglePause());
        Control("Options",modePlate,T("options"),()=>options());
        roster=Plate("Participants",root);roster.gameObject.AddComponent<RectMask2D>();
        rosterContent=RosterUiElements.Rect("Content",roster);rosterContent.pivot=new Vector2(0,1);
        var scroll=roster.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=roster;scroll.content=rosterContent;scroll.movementType=ScrollRect.MovementType.Clamped;scroll.scrollSensitivity=48;
        commands=Plate("Commands",root);orderLabel=Caption("CurrentOrder",commands,18);
        feedback=Caption("Feedback",commands,15);feedback.color=new Color(.72f,.85f,.91f);
        palette=Plate("OrderPalette",root);palette.gameObject.SetActive(false);
        formations=Plate("FormationPalette",root);formations.gameObject.SetActive(false);
        for(int i=0;i<8;i++){var order=(SquadOrder)i;orderButtons[i]=Control("Order"+i,commands,"",()=>SendOrder(order));}
        if(touch)for(int i=0;i<4;i++){int slot=i;quickButtons[i]=Control("Quick"+i,commands,"",()=>SendOrder((SquadOrder)preferences.shortcuts[slot]));}
        for(int i=0;i<4;i++){var formation=(SquadFormation)i;formationButtons[i]=Control("Formation"+i,formations,"",()=>SendFormation(formation));}
        DecorateOrders();
        allOrders=Control("AllOrders",commands,T("allOrders"),()=>TogglePalette());
        actions=Plate("Actions",root);identity=Caption("Controlled",actions,15);formationLabel=Caption("FormationLabel",actions,15);
        attack=Control("Attack",actions,T("attack"),()=>controller.QueueAttack());
        skill=Control("Skill",actions,T("skill"),()=>controller.QueueSkill());
        if(touch){attack.onClick.RemoveAllListeners();skill.onClick.RemoveAllListeners();
            attack.gameObject.AddComponent<CombatHudHoldAction>().Initialize(attack,GameAction.Attack);
            skill.gameObject.AddComponent<CombatHudHoldAction>().Initialize(skill,GameAction.Skill1);}
        automatic=Control("Automatic",actions,"",()=>controller.ToggleControlMode());
        formationToggle=Control("Formations",actions,T("formations"),()=>{formations.gameObject.SetActive(!formations.gameObject.activeSelf);palette.gameObject.SetActive(false);Layout();});
        critical=Caption("CriticalAlert",root,18);critical.color=new Color(1,.72f,.51f);
        BuildQuickInspection();BuildReadability();
        GameText.Changed+=LanguageChanged;PlayerAccessibility.Changed+=AccessibilityChanged;Layout();
    }
    void LanguageChanged()
    {
        Set(attack.GetComponentInChildren<Text>(),T("attack"));Set(allOrders.GetComponentInChildren<Text>(),T("allOrders"));
        Set(formationToggle.GetComponentInChildren<Text>(),T("formations"));
        Set(modePlate.Find("Options").GetComponentInChildren<Text>(),T("options"));
        lastFont=0;nextVitals=0;lastDiscreteSignature=int.MinValue;Layout();if(run!=null)Refresh(run,paused,focusId);
    }
    void AccessibilityChanged(){Layout();nextVitals=0;if(run!=null)Refresh(run,paused,focusId);}
    RectTransform Plate(string name,Transform parent){var r=RosterUiElements.Rect(name,parent);r.gameObject.AddComponent<Image>().color=Ink;return r;}
    Text Caption(string name,Transform parent,int size)
    {
        var r=RosterUiElements.Rect(name,parent);var t=r.gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.color=new Color(.91f,.94f,.97f);
        t.supportRichText=false;t.raycastTarget=false;t.alignment=TextAnchor.MiddleLeft;t.horizontalOverflow=HorizontalWrapMode.Wrap;
        t.verticalOverflow=VerticalWrapMode.Truncate;t.resizeTextForBestFit=false;return t;
    }
    Button Control(string name,Transform parent,string text,UnityEngine.Events.UnityAction callback)
    {
        var r=Plate(name,parent);r.GetComponent<Image>().color=Normal;var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();
        var colors=b.colors;colors.highlightedColor=new Color(.7f,.9f,1);colors.selectedColor=new Color(.7f,.9f,1);colors.pressedColor=new Color(.35f,.65f,.8f);colors.fadeDuration=.04f;b.colors=colors;
        var t=Caption("Label",r,17);t.text=text;t.alignment=TextAnchor.MiddleCenter;RosterUiElements.Stretch(t.rectTransform,7);
        b.onClick.AddListener(callback);r.gameObject.AddComponent<GameAudioUiEmitter>();return b;
    }
    static void Set(Text t,string value){if(t.text!=value)t.text=value;}
    static void Place(RectTransform r,float x,float y,float width,float height)
    {r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(width,height);}
    static void Place(Component c,float x,float y,float w,float h)=>Place(c.transform as RectTransform,x,y,w,h);
    void OnDestroy(){GameText.Changed-=LanguageChanged;PlayerAccessibility.Changed-=AccessibilityChanged;}
    void OnApplicationFocus(bool focused){if(!focused&&root!=null&&root.gameObject.activeInHierarchy)GameInput.Touch.Reset();}
    void OnApplicationPause(bool background){if(background&&root!=null&&root.gameObject.activeInHierarchy)GameInput.Touch.Reset();}
    void OnDisable(){CloseQuickPanels();ClearCommandCues();if(touch)GameInput.Touch.Reset();foreach(var row in rows.Values)if(row.root!=null)Destroy(row.root.gameObject);rows.Clear();}
    public void ReleaseMission(){OnDisable();lastDiscreteSignature=int.MinValue;nextVitals=0;run=null;}
    public bool CloseQuickPanels()
    {
        bool formationOpen=formations!=null&&formations.gameObject.activeSelf,was=PaletteVisible||formationOpen||quickInspection!=null&&quickInspection.gameObject.activeSelf;
        var selected=EventSystem.current!=null?EventSystem.current.currentSelectedGameObject:null;
        bool ownsFocus=selected!=null&&(palette!=null&&selected.transform.IsChildOf(palette)||formations!=null&&selected.transform.IsChildOf(formations)||quickInspection!=null&&selected.transform.IsChildOf(quickInspection));
        var returnFocus=formationOpen?formationToggle:touch?allOrders:orderButtons[0];
        if(palette!=null)palette.gameObject.SetActive(false);if(formations!=null)formations.gameObject.SetActive(false);
        if(quickInspection!=null)quickInspection.gameObject.SetActive(false);
        if(ownsFocus)EventSystem.current.SetSelectedGameObject(returnFocus!=null&&returnFocus.gameObject.activeInHierarchy?returnFocus.gameObject:null);
        return was;
    }
    public void TogglePalette(){palette.gameObject.SetActive(!PaletteVisible);formations.gameObject.SetActive(false);Layout();}
    public bool CloseQuickPanelsOnBack()
    {
        if(!PaletteVisible&&!formations.gameObject.activeSelf&&!quickInspection.gameObject.activeSelf)return false;
        if(UnityEngine.Input.GetKeyDown(KeyCode.Escape)||GameInput.Pressed(GameAction.Cancel))
        {CloseQuickPanels();return true;}return false;
    }
    public void ReloadPreferences(){preferences=CombatHudPreferences.Load(touch);lastFont=0;Layout();}
    public void SavePreferences(){preferences.Save(touch);lastFont=0;lastDiscreteSignature=int.MinValue;Layout();}
    public void RestorePreferences(){preferences=new CombatHudPreferences();SavePreferences();}
    public void SendOrder(SquadOrder order)
    {
        var block=CombatHudState.OrderBlock(GameSaveService.Current,controller.Run,controller.IsReplayPlayback,order);
        if(TowerChoicePopup.BlocksInput||NexusCompanionUI.BlocksWorldInput)return;
        if(block!=null){Notify(T(block));CueOrder(order,false);return;}
        var timer=System.Diagnostics.Stopwatch.StartNew();bool accepted=controller.TrySetOrder(order);timer.Stop();LastCommandMilliseconds=timer.Elapsed.TotalMilliseconds;
        if(!accepted){Notify(controller.LastMessage);CueOrder(order,false);return;}CommandsDispatched++;
        CloseQuickPanels();Refresh(controller.Run,controller.SimulationPaused,focusId);
    }
    public void SendFormation(SquadFormation formation)
    {
        var block=CombatHudState.FormationBlock(GameSaveService.Current,controller.Run,controller.IsReplayPlayback,formation);
        if(TowerChoicePopup.BlocksInput||NexusCompanionUI.BlocksWorldInput)return;
        if(block!=null){Notify(T(block));int id=(int)formation;if(id>=0&&id<formationButtons.Length)Cue(formationButtons[id],false);return;}
        if(!controller.TrySelectFormation(formation))return;CloseQuickPanels();Refresh(controller.Run,controller.SimulationPaused,focusId);
    }
    void Notify(string text,bool accepted=false){Set(feedback,(accepted?"✓ ":"× ")+text);feedback.color=accepted?new Color(.73f,.92f,.88f):new Color(1,.77f,.61f);feedbackUntil=Time.unscaledTime+3;}
    public void AcknowledgeOrder(SquadOrder order){Notify(T("sent",GameText.Arg("order",GameText.LocalizeLiteral(MissionSimulation.OrderName(order)))),true);CueOrder(order,true);}
    public void AcknowledgeFormation(){Notify(T("formationSent"),true);CueFormation(true);}
}
