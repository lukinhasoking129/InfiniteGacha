using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// Persistent HUD widgets: state refresh changes text only, never rebuilds the world.
public sealed partial class NexusBaseHudView : MonoBehaviour
{
    RosterUiElements ui;
    GachaUI owner;
    NexusWorldView world;
    Canvas canvas;
    RectTransform header, dock, goals, utilities, cameraTools;
    Text identity, progress, objective, activityCaption, feedback;
    Button gold, gems, more;
    Button stories;
    GameObject menu, detail, notice;
    RectTransform menuRows, detailRows;
    NexusHudPreferences prefs;
    Button[] shortcuts = new Button[8];
    readonly Dictionary<Button,string> fixedLabels = new Dictionary<Button,string>();
    readonly List<NexusHudActivity> activities = new List<NexusHudActivity>();
    public readonly List<RectTransform> Footprint = new List<RectTransform>();
    public bool ModalVisible => detail != null && detail.activeInHierarchy || specificModal != null && specificModal.activeInHierarchy;
    public bool Reduced { get; private set; }
    public bool Visible => gameObject.activeInHierarchy;
    public event Action<NexusBuildingState> InspectBuilding;
    public Action RefreshAccessIndicators;
    float nextClock, toastUntil;
    string lastFeedback;
    Vector2 layoutSize;
    int observedFont;
    bool observedTouch;
    float observedScale;
    float Target => Mathf.Max(50, 48 * (GameInput.TouchMode && Screen.dpi > 0 ? Mathf.Max(1, Screen.dpi/160f) : 1) / Mathf.Max(.1f,canvas.scaleFactor)) * Mathf.Clamp(GameSaveService.Current.accessibilityTouchButtonPercent,100,150)/100f;
    public void Initialize(GachaUI host, NexusWorldView view, Font font, Canvas target, UnityAction[] actions, Action<Button,int> register)
    {
        owner = host; world = view; canvas = target; ui = new RosterUiElements(font, canvas); prefs = NexusHudPreferences.Read(GameSaveService.Current);
        gameObject.AddComponent<SummonUiScope>();
        header = ui.Stack("BaseIdentityResources", transform, true, 12); ui.Plate(header); Footprint.Add(header);
        header.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        var names = ui.Stack("BaseIdentity", header); RosterUiElements.Size(names, -1, 0, 1);
        identity = ui.Text("BaseWorldName", names, "", ui.FontSize + 3, true); progress = ui.Text("DistinctBaseLevels", names, "", ui.FontSize - 3);
        gold = ui.Button("BaseGold", header, "", ResourcesDetail, 170); gems = ui.Button("BaseGems", header, "", ResourcesDetail, 145);
        // Preserve the tutorial/bot navigation target name while replacing its layout.
        dock = ui.Stack("QuickBar", transform, true, 10); ui.Plate(dock); Footprint.Add(dock);
        menu = ui.Stack("BaseMoreNavigation", transform, false, 12).gameObject; ui.Plate((RectTransform)menu.transform);
        menuRows = (RectTransform)menu.transform; menu.SetActive(false);
        string[] caption = { "build", "summon", "synthesis", "heroes", "items", "shop", "prepare", "tower" };
        string[] namesById = { "Build", "Summon", "Synthesis", "Heroes", "Items", "CombatShop", "Prepare", "Tower" };
        for (int i = 0; i < 8; i++)
        {
            int id = i; shortcuts[i] = ui.Button(namesById[i], dock, T(caption[i]), () => { menu.SetActive(false); actions[id](); });
            RosterUiElements.Size(shortcuts[i].transform, ui.Target, 0, 1); register(shortcuts[i], i);
            var glyph=RosterUiElements.Rect("NavigationGlyph",shortcuts[i].transform);glyph.anchorMin=new Vector2(0,.5f);glyph.anchorMax=new Vector2(0,.5f);glyph.sizeDelta=new Vector2(26,26);glyph.anchoredPosition=new Vector2(22,0);
            var graphic=glyph.gameObject.AddComponent<NexusHudGlyph>();graphic.Code=i;graphic.color=new Color(.62f,.83f,.87f);graphic.raycastTarget=false;
            shortcuts[i].GetComponentInChildren<Text>().rectTransform.offsetMin=new Vector2(40,8);
            shortcuts[i].GetComponent<RosterButtonLabelSizer>().HorizontalInset=48;
        }
        more = LocalButton("BaseMore", dock, "more", () => { RefreshState(); Layout(); menu.SetActive(!menu.activeSelf); if (menu.activeSelf) menu.transform.SetAsLastSibling(); });
        RosterUiElements.Size(more.transform, ui.Target, 0, 1);
        utilities = ui.Stack("BaseUtilities", transform, true, 8); ui.Plate(utilities); Footprint.Add(utilities);
        // Keep the shared help/settings target IDs across Base and the other pages.
        // The companion's originals are inactive only while these local controls are shown.
        ui.Button("PersistentGuide", utilities, NexusLivingContent.Name, () => NexusCompanionUI.Instance?.ShowHelp());
        LocalButton("InGameSettings", utilities, "settings", () => owner.StartupUI.OpenInGameSettings());
        LocalButton("BaseHudOptions", utilities, "personalize", Options);
        stories = LocalButton("WorldStories", menuRows, "stories", () => { menu.SetActive(false); owner.GetComponent<WorldDialogueController>()?.OpenLogFromHud(); });
        ui.Button("BaseTeams", menuRows, TeamPreparationView.T("teamsTitle"), () => { menu.SetActive(false); owner.NavigationUI.Show(NexusPage.Party); });
        goals = ui.Stack("BaseObjectiveWidget", transform, false, 10); ui.Plate(goals); Footprint.Add(goals);
        ui.Button("BaseObjectives", goals, T("objectives"), GoalsDetail);
        objective = goals.Find("BaseObjectives").GetComponentInChildren<Text>();
        var activity = ui.Button("BaseActivities", goals, "", ActivityDetail); activityCaption = activity.GetComponentInChildren<Text>();
        cameraTools = ui.Stack("BaseCameraTools", transform, true, 8); ui.Plate(cameraTools); Footprint.Add(cameraTools);
        LocalButton("BaseRotateCamera", cameraTools, "rotate", () => world.RotateCamera());
        LocalButton("BaseResetCamera", cameraTools, "center", () => world.ResetCamera());
        ui.Button("BaseObserve", cameraTools, T("observe"), ToggleReduced);
        LocalButton("BaseCameraMenu", cameraTools, "camera", CameraDetail);
        var toast = ui.Stack("BaseFeedback", transform, false, 12); ui.Plate(toast); notice = toast.gameObject; notice.SetActive(false);
        var feedbackLine=ui.Stack("FeedbackLine",toast,true);ui.RowSize(feedbackLine);
        feedbackLine.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        feedback = ui.Text("BaseFeedbackText", feedbackLine, "");RosterUiElements.Size(feedback.transform,-1,0,1);
        ui.Button("DismissBaseFeedback",feedbackLine,"×",()=>notice.SetActive(false),Target);
        GameText.Changed += Language; GameEventBus.Subscribe<BuildingCompleted>(Built); GameEventBus.Subscribe<BuildingUpgraded>(Upgraded);
        ApplyHudFinish();
        InitializeNavigationPolish();
        Layout(); RefreshState();
    }
    public static string T(string key, params TextArgument[] args) => NexusHudProjection.T(key, args);
    Button LocalButton(string name, Transform parent, string key, UnityAction action)
    {
        var button=ui.Button(name,parent,T(key),action); fixedLabels.Add(button,key); return button;
    }
    public void RefreshState()
    {
        if (owner == null) return;
        var s = GameSaveService.Current;
        string name = NexusHudProjection.Identity(s), levels = NexusHudProjection.Progress(s);
        bool identityChanged = identity.text != name || progress.text != levels;
        identity.text = name; progress.text = levels;
        gold.GetComponentInChildren<Text>().text = T("gold", GameText.Arg("value", s.gold));
        gems.GetComponentInChildren<Text>().text = T("gems", GameText.Arg("value", s.gems));
        RefreshObjectivePolish(s);
        var dialogue = owner.GetComponent<WorldDialogueController>();
        stories.gameObject.SetActive(dialogue != null && dialogue.CanOpenLog);
        NexusHudProjection.Activities(s, DungeonActivityRules.Clock.UtcNow.Ticks, activities);
        activityCaption.text = T("activities", GameText.Arg("count", activities.Count));
        if (activityDetailOpen && ModalVisible) RefreshActivityRows();
        world?.SetHudBuildingLabels(prefs.labelsAll);
        // Reflow only when identity wraps differently or a resource needs more header space.
        // A changed balance does not rebuild widgets or the Nexus.
        if (identityChanged || LabelHeight(gold,((RectTransform)gold.transform).rect.width)+24>header.rect.height+2 ||
            LabelHeight(gems,((RectTransform)gems.transform).rect.width)+24>header.rect.height+2) Layout();
    }
    void Language() { CloseDetail(); Layout(); RefreshState(); }
    void Built(BuildingCompleted _) => RefreshState();
    void Upgraded(BuildingUpgraded _) => RefreshState();
    void Update()
    {
        var size = ((RectTransform)transform).rect.size;
        if (size != layoutSize || observedFont != PlayerAccessibility.FontPercent || observedTouch != GameInput.TouchMode || observedScale != canvas.scaleFactor) { Layout(); RefreshState(); }
        if (notice.activeSelf && Time.unscaledTime >= toastUntil) notice.SetActive(false);
        if(specificModal!=null && Input.GetKeyDown(KeyCode.Escape))CloseSpecificMenu();
        // Only existing deadlines/quantities; never Accrue or mutate gameplay.
        if (Time.unscaledTime >= nextClock) { nextClock = Time.unscaledTime + 1; RefreshClock(); }
    }
    public void Notify(string text)
    {
        if (string.IsNullOrEmpty(text) || text == lastFeedback && notice.activeSelf && Time.unscaledTime<toastUntil) return;
        lastFeedback = text; feedback.text = GameText.LocalizeLiteral(text); notice.SetActive(true); notice.transform.SetAsLastSibling(); toastUntil = Time.unscaledTime + 6;
    }
    public void CloseTransient() { menu.SetActive(false); CloseDetail(); CloseSpecificMenu(); }
    public void SetSharedControlsOccluded(bool arena) { utilities?.gameObject.SetActive(!arena && !sharedChrome); }
    void ToggleReduced()
    {
        // A tutorial can never lose its controls to a presentation preference.
        Reduced = !Reduced && !TutorialNavigationRules.Pending(GameSaveService.Current);
        menu.SetActive(false);
        Layout();
    }
    void OnEnable() { if (owner != null) { prefs = NexusHudPreferences.Read(GameSaveService.Current); Layout(); RefreshState(); EnsureGuideSnapshot(); } }
    void OnDisable() { guideCapturePending=false; if (menu != null) CloseTransient(); }
    void OnDestroy()
    {
        CloseSpecificMenu();
        GameText.Changed -= Language; GameEventBus.Unsubscribe<BuildingCompleted>(Built); GameEventBus.Unsubscribe<BuildingUpgraded>(Upgraded);
        if (guideSnapshot != null) Destroy(guideSnapshot);
    }
}
