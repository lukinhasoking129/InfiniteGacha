using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Shared presentation, separate responsibilities. Only explicit commands reach PartyManager.
public sealed partial class TeamPreparationView : MonoBehaviour
{
    PartyManager party; Canvas canvas; RosterUiElements ui;
    bool prepare, ready, building, dirty; float saveAt, lastWidth, lastScale; bool lastTouch;
    int viewedTeam; readonly string[] selected = new string[PartyManager.TeamCount];
    TeamPresentationPreferences preferences;
    Action exit, edit, returnActivity, suggest, rest, cargo, consumable, grip, changed, help, settings;
    Action<EquipmentSlot> equipment;
    Action<string> duel;
    readonly List<HeroInstance> members = new List<HeroInstance>(5);
    readonly List<TeamMemberCard> cards = new List<TeamMemberCard>();
    Text heading, identity, active, status, summary, empty, context;
    Button activate, rename, add, duty, leader, remove, suggestion, restAction;
    readonly List<Button> teamTabs = new List<Button>();
    ScrollRect memberScroll; RectTransform memberContent, details, body, safe, readiness;
    public bool Preparation => prepare;
    public int ViewedTeam => viewedTeam;
    public string SelectedId => viewedTeam >= 0 && viewedTeam < selected.Length ? selected[viewedTeam] : null;
    public IReadOnlyList<HeroInstance> Members => members;
    public int ActiveCandidateViews { get { int n = 0; foreach (var row in candidateRows) if (row.gameObject.activeSelf) n++; return n; } }
    GameSaveData Save => GameSaveService.Current;
    string activityLabel;
    public void SetActivityContext(string value) { activityLabel = value; if (isActiveAndEnabled) RefreshData(); }
    HeroInstance Selected => TeamPreparationProjection.Find(Save, SelectedId);
    public static string T(string key, params TextArgument[] args) => GameText.Get("team98." + key, args);
    public void Initialize(PartyManager manager, Font font, Canvas owner, bool preparation, Action onExit, Action onEdit,
        Action onReturn, Action onSuggestion, Action onRest, Action onCargo, Action onConsumable, Action onGrip,
        Action<EquipmentSlot> onEquipment, Action<string> onDuel, Action onChanged, Action onHelp = null, Action onSettings = null)
    {
        party = manager; canvas = owner; prepare = preparation; exit = onExit; edit = onEdit; returnActivity = onReturn;
        suggest = onSuggestion; rest = onRest; cargo = onCargo; consumable = onConsumable; grip = onGrip; equipment = onEquipment; duel = onDuel; changed = onChanged; help = onHelp; settings = onSettings;
        gameObject.AddComponent<SummonUiScope>(); ui = new RosterUiElements(font, canvas);
        preferences = TeamPresentationPreferences.Read(Save);
        viewedTeam = party.ActiveTeamIndex; ready = true;
        GameText.Changed += Rebuild; PlayerAccessibility.Changed += Rebuild; Rebuild();
    }
    public void Enter()
    {
        if (!ready) return;
        if (!dirty) preferences = TeamPresentationPreferences.Read(Save);
        preferences.Normalize(); if (prepare) viewedTeam = party.ActiveTeamIndex; RefreshData();
    }
    public void BrowseTeam(int index)
    {
        if (index < 0 || index >= PartyManager.TeamCount) return;
        if (prepare) { ActivateTeam(index); return; }
        CloseDialog(); viewedTeam = index; RefreshData();
    }
    public void ActivateTeam(int index)
    {
        CloseDialog(); if (Save.activeMission != null || GameSaveService.WriteProtected) { SetStatus(T("missionBlocked")); return; }
        if (index != party.ActiveTeamIndex && !party.SwitchTeam(index, out var message)) { SetStatus(GameText.LocalizeLiteral(message)); return; }
        viewedTeam = index; RefreshData(); SetStatus(T("activated", GameText.Arg("team", TeamPreparationProjection.TeamName(Save, index))));
    }
    public void SelectHero(string id)
    { if (!members.Exists(h => h.instanceId == id)) return; selected[viewedTeam] = id; RefreshData(); }
    public void RefreshData()
    {
        if (!ready || building) return;
        if (prepare) viewedTeam = party.ActiveTeamIndex;
        TeamPreparationProjection.Fill(members, Save, viewedTeam);
        if (!members.Exists(h => h.instanceId == SelectedId)) selected[viewedTeam] = members.Count == 0 ? null : members[0].instanceId;
        if (modal != null && pendingTeam >= 0 && (pendingTeam != party.ActiveTeamIndex || pendingHero != null && !members.Exists(h => h.instanceId == pendingHero))) CloseDialog();
        heading.text = T(prepare ? "prepareTitle" : "teamsTitle");
        identity.text = TeamPreparationProjection.TeamName(Save, viewedTeam) + " · " + T("occupancy", GameText.Arg("count", members.Count), GameText.Arg("capacity", PartySelection.Capacity));
        active.text = T(viewedTeam == party.ActiveTeamIndex ? "active" : "viewOnly", GameText.Arg("team", TeamPreparationProjection.TeamName(Save, party.ActiveTeamIndex)));
        active.color = viewedTeam == party.ActiveTeamIndex ? ui.Accent : Muted;
        bool canEdit = TeamPreparationProjection.Editable(Save, viewedTeam);
        activate.gameObject.SetActive(!prepare && viewedTeam != party.ActiveTeamIndex); activate.interactable = Save.activeMission == null && !GameSaveService.WriteProtected;
        rename.interactable = viewedTeam == party.ActiveTeamIndex && Save.activeMission == null && !GameSaveService.WriteProtected;
        add.interactable = canEdit && members.Count < PartySelection.Capacity;
        for (int i = 0; i < teamTabs.Count; i++) { var b = teamTabs[i]; b.GetComponent<Image>().color = i == viewedTeam ? Selection : Panel; b.interactable = !prepare || Save.activeMission == null; b.GetComponentInChildren<Text>().text = T("teamTab", GameText.Arg("number", i + 1)) + (i == party.ActiveTeamIndex ? " ✓" : ""); }
        empty.gameObject.SetActive(members.Count == 0); empty.text = T(prepare ? "emptyPrepare" : "emptyTeams");
        context.text = Save.activeMission != null ? T("missionBlocked") : !string.IsNullOrEmpty(activityLabel) ? activityLabel : T("context", GameText.Arg("floor", Save.selectedTowerFloor > 0 ? Save.selectedTowerFloor : Save.highestTowerFloor + 1));
        bool critical = members.Exists(h => h.deploymentRefusalActive) || Save.partyPresets[viewedTeam].outOfControl;
        readiness.gameObject.SetActive(preferences.showSummary || critical); summary.text = Summary(); summary.color = critical ? Warning : Muted;
        RefreshMembers(); RefreshDetails();
    }
    string Summary()
    {
        int demands = 0; foreach (var h in members) if (h.deploymentRefusalActive) demands++;
        bool uncontrolled = Save.partyPresets != null && Save.partyPresets[viewedTeam].outOfControl;
        string label = T(uncontrolled ? "uncontrolled" : demands == 0 ? "noDemands" : "readiness", GameText.Arg("count", demands));
        if (uncontrolled && demands > 0)
        {
            var progress = new List<string>();
            foreach (var h in members) if (h.deploymentRefusalActive) progress.Add(h.displayName);
            label += "\n" + string.Join(" · ", progress);
        }
        return label;
    }
    public void ShowDetails() { if (Selected != null) HeroPreviewPanel.Instance?.ShowReadOnly(Selected); }
    public void MakeLeader()
    {
        if (!TeamPreparationProjection.Editable(Save, viewedTeam) || Selected == null) return;
        party.MakeLeader(SelectedId, out var message); SetStatus(GameText.LocalizeLiteral(message)); RefreshData();
    }
    void Changed() { changed?.Invoke(); RefreshData(); }
    public void SetStatus(string value) { if (status != null) { status.text = value; status.gameObject.SetActive(!string.IsNullOrEmpty(value)); } }
    public void ReflowForCapture()
    {
        Rebuild(); Canvas.ForceUpdateCanvases();
        // Wrapping depends on the final width, which the horizontal pass has
        // only just assigned. Settle a second layout pass, without gameplay.
        LayoutRebuilder.ForceRebuildLayoutImmediate(safe); Canvas.ForceUpdateCanvases();
    }
    public void Hide() { CloseDialog(); FlushPreferences(); }
    void SchedulePreferences() { dirty = true; saveAt = Time.unscaledTime + .4f; }
    void FlushPreferences()
    { if (!dirty || GameSaveService.WriteProtected) return; dirty = false; Save.teamPresentation = JsonUtility.FromJson<TeamPresentationPreferences>(JsonUtility.ToJson(preferences)); GameSaveService.Save(); }
    void Update()
    {
        if (!ready) return; if (dirty && Time.unscaledTime >= saveAt) FlushPreferences();
        float width = ((RectTransform)transform).rect.width;
        if (Mathf.Abs(width - lastWidth) > 8 || Mathf.Abs(canvas.scaleFactor - lastScale) > .01f || lastTouch != GameInput.TouchMode) Rebuild();
        if (candidateScroll != null && Mathf.Abs(candidateWidth - candidateScroll.viewport.rect.width) > 4) ReflowCandidates();
    }
    void OnDisable() { if (ready) Hide(); }
    void OnDestroy() { GameText.Changed -= Rebuild; PlayerAccessibility.Changed -= Rebuild; }
}
