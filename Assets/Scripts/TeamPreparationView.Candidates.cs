using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class TeamPreparationView
{
    readonly HeroRosterQuery query = new HeroRosterQuery(); readonly List<TeamCandidateRow> candidateRows = new List<TeamCandidateRow>();
    ScrollRect candidateScroll; RectTransform candidateContent; Text candidateCount; float candidateWidth, candidateHeight, candidatePosition; int candidateColumns=1;
    public void OpenCandidates()
    {
        if (prepare || !TeamPreparationProjection.Editable(Save, viewedTeam) || members.Count >= PartySelection.Capacity) { SetStatus(T("activateHint")); return; }
        var rows = Dialog("TeamCandidates", T("chooseCandidate"));
        rows.parent.parent.gameObject.SetActive(false); Destroy(rows.parent.parent.gameObject);
        var input = ui.Input("SearchTeamCandidate", dialog, GameText.Get("roster91.search"), value => { preferences.candidates.filter.search = value; candidatePosition = 0; QueryCandidates(); SchedulePreferences(); }); input.SetTextWithoutNotify(preferences.candidates.filter.search);
        var tools = Row("CandidateTools", dialog); ui.Button("TeamCandidateFilters", tools, T("filters"), OpenCandidateFilters);
        ui.Button("TeamCandidateOrder", tools, T("sort"), () => Choice(T("sort"), new[] { T("name"), T("levelSort"), T("starsSort") }, i => { preferences.candidates.order = new[] { RosterOrder.Name, RosterOrder.Level, RosterOrder.Stars }[i]; SchedulePreferences(); candidatePosition = 0; OpenCandidates(); }));
        Action("CandidateOrderDirection", tools, preferences.candidates.descending ? "↓" : "↑", () => { preferences.candidates.descending = !preferences.candidates.descending; SchedulePreferences(); OpenCandidates(); },50);
        ui.Button("ClearCandidateFilters", tools, T("clear"), () => { preferences.candidates.filter.Clear(); preferences.availableCandidatesOnly = false; SchedulePreferences(); candidatePosition = 0; OpenCandidates(); });
        ui.Button("CandidateViewMode", tools, T(preferences.candidates.compact ? "cards" : "list"), () => { preferences.candidates.compact = !preferences.candidates.compact; SchedulePreferences(); candidatePosition = 0; OpenCandidates(); });
        candidateCount = ui.Text("CandidateCount", dialog, "", ui.FontSize - 3);
        candidateScroll = ui.Scroll("TeamCandidatesScroll", dialog, out candidateContent, false);
        candidateScroll.onValueChanged.AddListener(_ => { candidatePosition = candidateContent.anchoredPosition.y; ReconcileCandidates(); });
        pendingTeam = viewedTeam; QueryCandidates();
    }
    void QueryCandidates()
    {
        query.Fill(Save.heroes, Save, preferences.candidates);
        if (preferences.availableCandidatesOnly) query.Results.RemoveAll(h => query.Team(h) >= 0);
        candidateCount.text = T(query.Results.Count == 0 ? "noCandidates" : "candidateCount", GameText.Arg("count", query.Results.Count));
        Canvas.ForceUpdateCanvases(); ReflowCandidates();
    }
    void ReflowCandidates()
    {
        if (candidateScroll == null) return; candidateWidth = candidateScroll.viewport.rect.width; candidateHeight = Mathf.Max(165, ui.FontSize * 6 + 22, ui.Target + 24);
        candidateColumns = preferences.candidates.compact ? 1 : Mathf.Max(1,Mathf.Min(2,Mathf.FloorToInt(candidateWidth/Mathf.Max(650,ui.FontSize*30))));
        candidateContent.sizeDelta = new Vector2(0, Mathf.CeilToInt(query.Results.Count/(float)candidateColumns) * (candidateHeight + 10) + 8);
        candidatePosition = Mathf.Clamp(candidatePosition, 0, Mathf.Max(0, candidateContent.rect.height - candidateScroll.viewport.rect.height));
        candidateContent.anchoredPosition = new Vector2(0,candidatePosition); ReconcileCandidates();
    }
    void ReconcileCandidates()
    {
        if (candidateScroll == null || candidateHeight <= 0) return;
        int first = Mathf.Max(0, (int)(candidateContent.anchoredPosition.y / (candidateHeight + 10)) - 1)*candidateColumns;
        int end = Mathf.Min(query.Results.Count, first + (Mathf.CeilToInt(candidateScroll.viewport.rect.height / (candidateHeight + 10)) + 3)*candidateColumns), n = 0;
        for (int i = first; i < end; i++)
        {
            if (n == candidateRows.Count) { var root = RosterUiElements.Rect("PooledTeamCandidate", candidateContent); var row = root.gameObject.AddComponent<TeamCandidateRow>(); row.Initialize(ui, AddCandidate); candidateRows.Add(row); }
            var card = candidateRows[n++]; var h = query.Results[i]; int team = query.Team(h); card.gameObject.SetActive(true);
            card.Bind(h, team < 0 ? T("available") : T(team == viewedTeam ? "inThisTeam" : "inOtherTeam", GameText.Arg("team", TeamPreparationProjection.TeamName(Save, team))), team < 0 && members.Count < PartySelection.Capacity);
            float width = Mathf.Max(220,(candidateWidth-16-(candidateColumns-1)*12)/candidateColumns);
            Place((RectTransform)card.transform, 8+i%candidateColumns*(width+12), 8+i/candidateColumns*(candidateHeight+10),width,candidateHeight);
        }
        for (int i = n; i < candidateRows.Count; i++) candidateRows[i].gameObject.SetActive(false);
    }
    public void AddCandidate(string id)
    {
        int team = viewedTeam;
        if (pendingTeam != team || team != party.ActiveTeamIndex || !TeamPreparationProjection.Editable(Save, team) || TeamPreparationProjection.Find(Save,id) == null || party.TeamForHero(id) >= 0 || party.Count >= PartySelection.Capacity)
        { SetStatus(T("changed")); return; }
        CloseDialog(); if (party.Toggle(id, out var message)) selected[team] = id; SetStatus(GameText.LocalizeLiteral(message)); RefreshData();
    }
    void OpenCandidateFilters()
    {
        var rows = Dialog("TeamCandidateFilters", T("filters")); var f = preferences.candidates.filter;
        ui.Button("FilterCandidateAvailability", rows, T("availableFilter"), () => Choice(T("availableFilter"), new[] { T("all"), T("available") }, i => { preferences.availableCandidatesOnly = i == 1; CandidateFilterChanged(); }));
        ui.Button("FilterCandidateStars", rows, GameText.Get("roster91.stars"), () => Choice(GameText.Get("roster91.stars"), new[] { T("all"), "★1", "★2", "★3", "★4", "★5", "★6", "★7" }, i => { f.stars = i == 0 ? -1 : i; CandidateFilterChanged(); }));
        var duties = new List<int> { -1 }; var labels = new List<string> { T("all") }; foreach (HeroSquadDuty d in Enum.GetValues(typeof(HeroSquadDuty))) { duties.Add((int)d); labels.Add(GameText.Get("roster68.duty." + d)); }
        ui.Button("FilterCandidateDuty", rows, GameText.Get("roster91.duty"), () => Choice(GameText.Get("roster91.duty"), labels, i => { f.duty = duties[i]; CandidateFilterChanged(); }));
        var classes = new List<string> { "" }; var names = new List<string> { T("all") }; foreach (var h in Save.heroes) if (h != null && h.isAlive && !classes.Contains(HeroRosterQuery.Class(h))) { classes.Add(HeroRosterQuery.Class(h)); names.Add(GameText.LocalizeLiteral(HeroRosterQuery.Class(h))); }
        ui.Button("FilterCandidateClass", rows, GameText.Get("roster91.class"), () => Choice(GameText.Get("roster91.class"), names, i => { f.heroClass = classes[i]; CandidateFilterChanged(); }));
        var races = new List<int> { -1 }; var raceNames = new List<string> { T("all") }; foreach (HeroRace r in Enum.GetValues(typeof(HeroRace))) { races.Add((int)r); raceNames.Add(GameText.Get("roster68.race." + r)); }
        ui.Button("FilterCandidateRace", rows, GameText.Get("roster91.race"), () => Choice(GameText.Get("roster91.race"), raceNames, i => { f.race = races[i]; CandidateFilterChanged(); }));
        ui.Button("ApplyCandidateFilters", dialog, T("apply"), OpenCandidates);
    }
    void CandidateFilterChanged() { candidatePosition = 0; SchedulePreferences(); OpenCandidates(); }
}

public sealed class TeamCandidateRow : MonoBehaviour
{
    HeroInstance hero; RawImage portrait; Text info, state; Button add;
    public void Initialize(RosterUiElements ui, Action<string> choose)
    {
        ui.Plate((RectTransform)transform, new Color(.035f,.056f,.088f)); var row = ui.Stack("Candidate",transform,true,12); RosterUiElements.Stretch(row);
        row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
        var slot = RosterUiElements.Rect("Portrait",row); RosterUiElements.Size(slot,110,88);
        var image = RosterUiElements.Rect("Image",slot); RosterUiElements.Stretch(image); portrait = image.gameObject.AddComponent<RawImage>(); portrait.raycastTarget = false;
        var fit = image.gameObject.AddComponent<AspectRatioFitter>(); fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio = .8f;
        var text = ui.Stack("CandidateIdentity",row); RosterUiElements.Size(text,-1,0,1); info = ui.Text("Identity",text,"",ui.FontSize,true); state = ui.Text("CandidateAvailability",text,"",ui.FontSize - 3);
        var actions = ui.Stack("Actions",row,true); ui.RowSize(actions); RosterUiElements.Size(actions,-1,Mathf.Max(300,ui.FontSize*13));
        add = ui.Button("AddTeamCandidate",actions,TeamPreparationView.T("add"),()=>choose(hero.instanceId));
        ui.Button("CandidateDetails",actions,TeamPreparationView.T("details"),()=>HeroPreviewPanel.Instance?.ShowReadOnly(hero));
    }
    public void Bind(HeroInstance value,string availability,bool selectable)
    {
        if (hero != value) { portrait.texture = HeroCardPortraitService.LoadCurrent(value); portrait.color = portrait.texture == null ? Color.clear : Color.white; }
        hero = value; info.text = value.displayName + " · " + value.Stars + " · " + TeamPreparationView.T("level",GameText.Arg("level",value.level)) + "\n" + GameText.LocalizeLiteral(HeroRosterQuery.Class(value)) + (value.isFavorite ? " ★" : "");
        state.text = availability; add.interactable = selectable;
    }
}
