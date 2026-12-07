using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Tower presentation: ten pooled floor cells, a selected dossier, and distinct activity/archive pages.
public sealed partial class TowerMissionView : MonoBehaviour
{
    Canvas canvas; Font font; RosterUiElements ui; TowerChoicePopup popup;
    Action start, prepare, teams, dungeons, daily, archive, prologue, abandon, legacyDaily;
    Action<int> room, choice, secondTeam, thirdTeam, legacyExplore, request;
    TowerPresentationPreferences preferences; GameSaveData lastSave;
    RectTransform safe, body, floorContent, detailContent, auxiliaryContent;
    ScrollRect floorsScroll, detailScroll, auxiliaryScroll;
    Text heading, progress, status, selection, rewards, known, teamSummary, warning;
    Button enter, prepareButton, dossierButton, backList, rangeButton, filterButton;
    GameObject towerBody, auxiliaryBody, rangeRow; bool narrow, detailMode, ready;
    int selectedFloor, decade, filter, tab; float lastWidth;
    readonly List<int> floors = new List<int>(10);
    readonly List<Button> floorCells = new List<Button>(10), tabs = new List<Button>(3);
    readonly List<TowerFloorCardView> floorCards=new List<TowerFloorCardView>(10);
    TowerCardGridLayout floorGrid;
    public Action<int> OpenActivity;
    public Text Status => status;
    public int SelectedFloor => selectedFloor;
    public int ActiveFloorCells => floors.Count;
    public TowerChoicePopup Popup => popup;
    public static string T(string key, params TextArgument[] args) => GameText.Get("tower99." + key, args);
    GameSaveData Save => GameSaveService.Current;
    public void Initialize(Canvas owner, Font uiFont, Action onStart, Action onPrepare, Action onTeams,
        Action onDungeons, Action onDaily, Action onArchive, Action onPrologue, Action onAbandon,
        Action<int> onRoom, Action<int> onChoice, Action<int> onSecond, Action<int> onThird,
        Action onLegacyDaily, Action<int> onLegacyExplore, Action<int> onRequest)
    {
        canvas = owner; font = uiFont; start = onStart; prepare = onPrepare; teams = onTeams;
        dungeons = onDungeons; daily = onDaily; archive = onArchive; prologue = onPrologue; abandon = onAbandon;
        room = onRoom; choice = onChoice; secondTeam = onSecond; thirdTeam = onThird;
        legacyDaily = onLegacyDaily; legacyExplore = onLegacyExplore; request = onRequest;
        gameObject.AddComponent<SummonUiScope>(); popup = gameObject.AddComponent<TowerChoicePopup>(); popup.Initialize(canvas,font);
        preferences = TowerPresentationPreferences.Read(Save); ready = true;
        GameText.Changed += Rebuild; PlayerAccessibility.Changed += Rebuild; Rebuild();
    }
    public void Enter()
    {
        if (!ready) return;
        if (lastSave != Save) { selectedFloor = TowerRules.SelectedFloor(Save); decade = (selectedFloor-1)/10; filter = 0; tab = 0; lastSave = Save; }
        preferences = TowerPresentationPreferences.Read(Save); RefreshData();
    }
    void Rebuild()
    {
        if (!ready) return;
        float floorPosition = floorsScroll == null ? 1 : floorsScroll.verticalNormalizedPosition;
        float detailPosition = detailScroll == null ? 1 : detailScroll.verticalNormalizedPosition;
        popup.Close(); foreach (Transform child in transform) { child.gameObject.SetActive(false); Destroy(child.gameObject); }
        ui = new RosterUiElements(font, canvas); floorCells.Clear(); floorCards.Clear(); tabs.Clear();
        safe = ui.Stack("TowerSafeArea", transform, false, 14); RosterUiElements.Stretch(safe); safe.gameObject.AddComponent<SafeAreaInset>();
        safe.gameObject.AddComponent<Image>().color = new Color(.009f,.016f,.031f,.985f);
        var header = ui.Stack("TowerHeader", safe, true); ui.RowSize(header);
        heading = ui.Text("Title", header, T("title"), ui.FontSize+7,true); RosterUiElements.Size(heading.transform,-1,-1,2);
        ui.Button("Presentation",header,T("presentation"),ShowPreferences,180);
        var navigation = ui.Stack("MissionTabs",safe,true); ui.RowSize(navigation);
        string[] names = { "floors", "activities", "recordings" };
        for (int i=0;i<3;i++) { int index=i; tabs.Add(ui.Button("MissionTab"+i,navigation,T(names[i]),()=>SelectTab(index))); }
        progress=ui.Text("Progress",header,"",ui.FontSize-3); progress.color=ui.Accent;
        progress.transform.SetSiblingIndex(1);RosterUiElements.Size(progress.transform,-1,-1,2);
        var tools=ui.Stack("FloorTools",safe,true); rangeRow=tools.gameObject; RosterUiElements.Size(tools,ui.Target);
        rangeButton=ui.Button("Decade",tools,T("range"),ShowDecades);
        filterButton=ui.Button("FloorFilter",tools,T("all"),ShowFilters);
        ui.Button("BrowseFloors",tools,T("browse"),ShowFloorTools);
        ui.Button("NextUncleared",tools,T("nextFloor"),()=>{filter=0;SelectFloor(Math.Min(100,Save.highestTowerFloor+1));decade=(selectedFloor-1)/10;RefreshData();});
        body=ui.Stack("MissionBody",safe,true); RosterUiElements.Size(body,-1,-1,1); body.GetComponent<LayoutElement>().flexibleHeight=1;
        var tower=ui.Stack("TowerCollectionAndDossier",body,true); RosterUiElements.Size(tower,-1,-1,1); towerBody=tower.gameObject;
        floorsScroll=ui.Scroll("FloorCollection",tower,out floorContent,false); RosterUiElements.Size(floorsScroll.transform,-1,-1,2);
        floorGrid=floorContent.gameObject.AddComponent<TowerCardGridLayout>();floorGrid.padding=new RectOffset(10,10,10,10);
        floorContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        detailScroll=ui.Scroll("SelectedFloorDossier",tower,out detailContent); RosterUiElements.Size(detailScroll.transform,-1,-1,1);
        BuildDossier();
        var aux=ui.Stack("ActivityAndRouteArea",body); RosterUiElements.Size(aux,-1,-1,1); auxiliaryBody=aux.gameObject;
        auxiliaryScroll=ui.Scroll("ActivityScroll",aux,out auxiliaryContent);
        status=ui.Text("MissionStatus",safe,"",ui.FontSize-3); status.color=new Color(.83f,.86f,.91f);
        var actions=ui.Stack("EntryActions",safe,true); RosterUiElements.Size(actions,ui.Target+12);
        prepareButton=ui.Button("PrepareTeam",actions,T("prepare"),()=>prepare?.Invoke());
        enter=ui.Button("EnterMission",actions,T("enter"),()=>start?.Invoke()); enter.GetComponent<Image>().color=new Color(.10f,.30f,.36f,1);
        lastWidth=((RectTransform)transform).rect.width; Reflow(); RefreshData();
        floorsScroll.verticalNormalizedPosition=floorPosition; detailScroll.verticalNormalizedPosition=detailPosition;
    }
    void BuildDossier()
    {
        backList=ui.Button("BackToFloors",detailContent,T("backToFloors"),()=>{detailMode=false;Reflow();});
        selection=ui.Text("SelectedFloor",detailContent,"",ui.FontSize+6,true); selection.color=ui.Accent;
        warning=ui.Text("EntryRequirement",detailContent,"",ui.FontSize-2); warning.color=new Color(1,.73f,.42f);
        rewards=ui.Text("SelectedRewards",detailContent,"",ui.FontSize); rewards.verticalOverflow=VerticalWrapMode.Overflow;
        dossierButton=ui.Button("KnownDossier",detailContent,T("showDossier"),()=>{preferences.showDossier=!preferences.showDossier;PersistPreferences();RefreshData();});
        known=ui.Text("KnownInformation",detailContent,"",ui.FontSize-2); known.verticalOverflow=VerticalWrapMode.Overflow;
        BuildDossierBlocks();
        ui.Text("TeamHeading",detailContent,T("participants"),ui.FontSize,true);
        BuildTeamReview();
        var edit=ui.Stack("TeamActions",detailContent,true); RosterUiElements.Size(edit,ui.Target);
        ui.Button("EditTeams",edit,T("teams"),()=>teams?.Invoke());
        ui.Button("ChooseSecondary",edit,T("secondary"),()=>ShowTeamChoices(false));
        ui.Button("ChooseThird",detailContent,T("third"),()=>ShowTeamChoices(true));
    }
    public void SelectFloor(int floor)
    {
        if (floor<1 || floor>100 || Save.activeMission!=null || !Save.tutorialCompleted) return;
        popup.Close(); selectedFloor=floor; detailMode=true; RefreshData(); Reflow(); detailScroll.verticalNormalizedPosition=1;
    }
    public void SelectTab(int index) { if(index<0 || index>2)return; popup.Close();if(index==2){archive?.Invoke();return;}tab=index;RefreshData(); }
    public void RefreshData()
    {
        if (!ready || Save==null || selection==null) return;
        if(selectedFloor<1) {selectedFloor=TowerRules.SelectedFloor(Save);decade=(selectedFloor-1)/10;}
        bool run=Save.activeMission!=null, tutorial=!Save.tutorialCompleted;
        heading.text=T(run?"activeMission":"title");
        int special=TowerPresentationProjection.NextSpecial(Save);
        progress.text=T("progress",GameText.Arg("floor",Save.highestTowerFloor),GameText.Arg("special",special==0?"—":special.ToString()))+"\n"+TeamPreparationProjection.TeamName(Save,Save.activePartyIndex);
        for(int i=0;i<tabs.Count;i++)tabs[i].GetComponent<Image>().color=i==tab?new Color(.09f,.23f,.29f,1):new Color(.035f,.052f,.081f,1);
        tabs[2].interactable=!run&&!tutorial;
        rangeRow.SetActive(tab==0 && !run && !tutorial);
        towerBody.SetActive(tab==0 && !run && !tutorial); auxiliaryBody.SetActive(tab!=0 || run || tutorial);
        if(towerBody.activeSelf) {RefreshFloors();RefreshDossier();}
        else RefreshAuxiliary();
        enter.gameObject.SetActive(tab==0);
        if(run) {var r=Save.activeMission;enter.interactable=!r.awaitingRoomChoice && !r.choosingRoute;Caption(enter,T(r.phase==MissionPhase.Active?"resume":"result"));}
        else {string blocked=TowerPresentationProjection.EntryBlock(Save,selectedFloor);enter.interactable=string.IsNullOrEmpty(blocked)&&!GameSaveService.WriteProtected;Caption(enter,T(tutorial?"continueTutorial":selectedFloor<=Save.highestTowerFloor?"refightFloor":"enterFloor",GameText.Arg("floor",selectedFloor)));}
        prepareButton.gameObject.SetActive(tab==0);prepareButton.interactable=!run; Caption(prepareButton,T("prepare"));
        Reflow();
    }
    void RefreshFloors()
    {
        TowerPresentationProjection.FillFloors(floors,Save,decade,filter,preferences.descending);
        Caption(rangeButton,T("decade",GameText.Arg("from",decade*10+1),GameText.Arg("to",decade*10+10)));
        Caption(filterButton,T(new[]{"all","cleared","next","special"}[filter]));
        for(int i=0;i<10;i++)
        {
            if(i>=floorCells.Count) {var root=RosterUiElements.Rect("FloorCell"+i,floorContent);var card=root.gameObject.AddComponent<TowerFloorCardView>();card.Initialize(ui,SelectFloor);floorCards.Add(card);floorCells.Add(root.GetComponent<Button>());}
            var cell=floorCells[i];cell.gameObject.SetActive(i<floors.Count);if(i>=floors.Count)continue;
            floorCards[i].Bind(Save,floors[i],floors[i]==selectedFloor,!preferences.cards);
        }
        var empty=floorContent.Find("NoFloors");if(empty==null)empty=ui.Text("NoFloors",floorContent,T("noResults")).transform;empty.gameObject.SetActive(floors.Count==0);
        floorGrid.compact=!preferences.cards;LayoutRebuilder.MarkLayoutForRebuild(floorContent);
    }
    void Reflow()
    {
        narrow=((RectTransform)transform).rect.width<1050 || PlayerAccessibility.FontPercent>125;
        if(towerBody!=null && towerBody.activeSelf) {floorsScroll.gameObject.SetActive(!narrow||!detailMode);detailScroll.gameObject.SetActive(detailMode);backList.gameObject.SetActive(true);}
    }
    public void ReflowForCapture() { Reflow(); Canvas.ForceUpdateCanvases(); }
    void Update() { if(ready && Mathf.Abs(((RectTransform)transform).rect.width-lastWidth)>2) {lastWidth=((RectTransform)transform).rect.width;Reflow();} }
    public void SetStatus(string value) {if(status!=null){status.text=GameText.LocalizeLiteral(value);status.gameObject.SetActive(!string.IsNullOrEmpty(value));}}
    static void Caption(Button button,string text)=>button.GetComponentInChildren<Text>().text=text;
    void PersistPreferences() {if(!GameSaveService.WriteProtected){Save.towerPresentation=JsonUtility.FromJson<TowerPresentationPreferences>(JsonUtility.ToJson(preferences));GameSaveService.Save();}}
    void OnDisable(){if(popup!=null)popup.Close();}
    void OnDestroy(){GameText.Changed-=Rebuild;PlayerAccessibility.Changed-=Rebuild;}
}
