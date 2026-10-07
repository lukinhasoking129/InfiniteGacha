using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class SynthesisView
{
    readonly HeroRosterQuery pickerQuery = new HeroRosterQuery();
    readonly List<SynthesisCandidateCard> candidateCards = new List<SynthesisCandidateCard>();
    ScrollRect pickerScroll;
    RectTransform pickerContent;
    Text pickerCount;
    bool pickerOpen, pickerMaterial;
    float pickerPosition, pickerWidth;
    int pickerColumns;
    float pickerCellWidth, pickerCellHeight;
    public IReadOnlyList<HeroInstance> Candidates => pickerQuery.Results;
    public int ActiveCandidateCount { get { int n = 0; foreach (var c in candidateCards) if (c.gameObject.activeSelf) n++; return n; } }
    void OpenPicker(bool material)
    {
        session.Cancel(); pickerMaterial = material;
        var rows = Dialog("SynthesisHeroSelector", T(material ? "donor" : "receiver"));
        // Dialog owns its scroll; tools stay fixed and only the collection scrolls.
        var oldScroll = rows.parent.parent.gameObject;
        var frame = oldScroll.transform.parent;
        oldScroll.SetActive(false); Destroy(oldScroll);
        var tools = ui.Stack("SelectorTools", frame, false);
        ui.Input("SearchSynthesisHero", tools, GameText.Get("roster91.search"), value => { prefs.selector.filter.search = value; QueryChanged(); }).SetTextWithoutNotify(prefs.selector.filter.search);
        var row = ui.Stack("SelectorControls", tools, true); ui.RowSize(row);
        ui.Button("SynthesisFilters", row, GameText.Get("roster91.filters"), OpenPickerFilters);
        ui.Button("SynthesisSort", row, GameText.Get("roster91.sort"), OpenPickerSort);
        ui.Button("ClearSynthesisFilters", row, GameText.Get("roster91.clear"), () => { prefs.selector.filter.Clear(); QueryChanged(); OpenPicker(material); });
        pickerCount = ui.Text("SelectorCount", tools, "");
        pickerScroll = ui.Scroll("SynthesisCandidates", frame, out pickerContent, false);
        pickerScroll.onValueChanged.AddListener(_ => { pickerPosition = pickerContent.anchoredPosition.y; ReconcileCandidates(); });
        pickerOpen = true; RefreshCandidates();
    }
    void QueryChanged() { pickerPosition = 0; SchedulePreferences(); RefreshCandidates(); }
    void RefreshCandidates()
    {
        if (!pickerOpen) return;
        pickerQuery.Fill(Save.heroes, Save, prefs.selector);
        pickerCount.text = T("candidateCount", GameText.Arg("count", pickerQuery.Results.Count));
        if (pickerQuery.Results.Count == 0) pickerCount.text += " · " + GameText.Get("roster91.noResults");
        Canvas.ForceUpdateCanvases(); ReflowCandidates();
    }
    void ReflowCandidates()
    {
        if (!pickerOpen || pickerScroll == null) return;
        pickerWidth = Mathf.Max(220, pickerScroll.viewport.rect.width - 16);
        pickerColumns = HeroRosterLayout.Columns(pickerWidth, prefs.selector.size, ui.FontSize, prefs.selector.compact);
        pickerCellWidth = (pickerWidth - 14 * (pickerColumns - 1)) / pickerColumns;
        // Cards include accessible select/detail controls and a readable blocked reason.
        pickerCellHeight = prefs.selector.compact ? Mathf.Max(320, ui.FontSize * 16) : Mathf.Max(510, ui.FontSize * 26);
        int rows = (pickerQuery.Results.Count + pickerColumns - 1) / pickerColumns;
        float height = rows * (pickerCellHeight + 14) + 8;
        pickerContent.sizeDelta = new Vector2(0, height);
        pickerPosition = Mathf.Clamp(pickerPosition, 0, Mathf.Max(0, height - pickerScroll.viewport.rect.height));
        pickerContent.anchoredPosition = new Vector2(0, pickerPosition); ReconcileCandidates();
    }
    void ReconcileCandidates()
    {
        if (!pickerOpen || pickerScroll == null || pickerCellHeight <= 0) return;
        float top = pickerContent.anchoredPosition.y;
        int start = Mathf.Max(0, (int)(top / (pickerCellHeight + 14)) - 1) * pickerColumns;
        int end = Mathf.Min(pickerQuery.Results.Count, ((int)((top + pickerScroll.viewport.rect.height) / (pickerCellHeight + 14)) + 2) * pickerColumns);
        int count = 0;
        for (int i = start; i < end; i++)
        {
            if (count == candidateCards.Count)
            {
                var root = RosterUiElements.Rect("PooledSynthesisCandidate", pickerContent);
                var card = root.gameObject.AddComponent<SynthesisCandidateCard>(); card.Initialize(ui, SelectCandidate, ShowDetails); candidateCards.Add(card);
            }
            var view = candidateCards[count++]; var hero = pickerQuery.Results[i];
            var rect = (RectTransform)view.transform; rect.anchorMin = rect.anchorMax = new Vector2(0, 1); rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(8 + (i % pickerColumns) * (pickerCellWidth + 14), -(8 + (i / pickerColumns) * (pickerCellHeight + 14)));
            rect.sizeDelta = new Vector2(pickerCellWidth, pickerCellHeight); view.gameObject.SetActive(true);
            string reason = SynthesisProjection.Blocked(Save, hero, pickerMaterial, session.ReceiverId);
            view.Bind(hero, TeamLabel(pickerQuery.Team(hero)), pickerQuery.Team(hero) >= 0, reason, prefs.selector.compact, ui);
        }
        for (int i = count; i < candidateCards.Count; i++) candidateCards[i].gameObject.SetActive(false);
    }
    void SelectCandidate(HeroInstance hero) { Select(hero.instanceId, pickerMaterial); }
    void Choice(string heading, string[] labels, Action<int> selected)
    {
        var rows = Dialog("SynthesisChoice", heading);
        for (int i = 0; i < labels.Length; i++) { int index = i; ui.Button("SynthesisChoice_" + i, rows, labels[i], () => selected(index)); }
    }
    void Filter(Transform rows, string key, List<int> ids, List<string> labels, int current, Action<int> assign)
    {
        int index = ids.IndexOf(current);
        ui.Button("SynthesisFilter_" + key, rows, GameText.Get("roster91." + key) + " · " + (index < 0 ? GameText.Get("roster91.all") : labels[index]),
            () => Choice(GameText.Get("roster91." + key), labels.ToArray(), value => { assign(ids[value]); Persist(); OpenPickerFilters(); }));
    }
    void OpenPickerFilters()
    {
        var rows = Dialog("SynthesisFilterDialog", GameText.Get("roster91.filters")); var f = prefs.selector.filter;
        var starIds = new List<int> { -1 }; var starLabels = new List<string> { GameText.Get("roster91.all") };
        for (int i = 1; i <= 7; i++) { starIds.Add(i); starLabels.Add(i + "★"); }
        Filter(rows, "stars", starIds, starLabels, f.stars, v => f.stars = v);
        var ids = new List<int> { -1 }; var labels = new List<string> { GameText.Get("roster91.all") };
        foreach (HeroSquadDuty duty in Enum.GetValues(typeof(HeroSquadDuty))) { ids.Add((int)duty); labels.Add(GameText.Get("roster68.duty." + duty)); }
        Filter(rows, "duty", ids, labels, f.duty, v => f.duty = v);
        ids = new List<int> { -1 }; labels = new List<string> { GameText.Get("roster91.all") };
        foreach (HeroRace race in Enum.GetValues(typeof(HeroRace))) { ids.Add((int)race); labels.Add(GameText.Get("roster68.race." + race)); }
        Filter(rows, "race", ids, labels, f.race, v => f.race = v);
        var classes = new List<string> { "" }; foreach (var h in Save.heroes) if (h != null && h.isAlive && !classes.Contains(HeroRosterQuery.Class(h))) classes.Add(HeroRosterQuery.Class(h));
        var classLabels = classes.ConvertAll(c => c == "" ? GameText.Get("roster91.all") : GameText.LocalizeLiteral(c));
        ui.Button("SynthesisFilterClass", rows, GameText.Get("roster91.class") + " · " + (string.IsNullOrEmpty(f.heroClass) ? GameText.Get("roster91.all") : GameText.LocalizeLiteral(f.heroClass)), () => Choice(GameText.Get("roster91.class"), classLabels.ToArray(), v => { f.heroClass = classes[v]; Persist(); OpenPickerFilters(); }));
        string[] scopes = { "All", "Assigned", "Free", "Favorites" };
        ui.Button("SynthesisFilterTeam", rows, GameText.Get("roster91.teamFilter") + " · " + GameText.Get("roster91.scope." + f.scope), () => Choice(GameText.Get("roster91.teamFilter"), Array.ConvertAll(scopes, s => GameText.Get("roster91.scope." + s)), v => { f.scope = (RosterScope)v; Persist(); OpenPickerFilters(); }));
        ui.Button("ApplySynthesisFilters", rows, T("apply"), () => { pickerPosition = 0; OpenPicker(pickerMaterial); });
    }
    void OpenPickerSort()
    {
        var rows = Dialog("SynthesisOrder", GameText.Get("roster91.sort"));
        foreach (RosterOrder order in new[] { RosterOrder.Name, RosterOrder.Level, RosterOrder.Stars })
        { var selected = order; ui.Button("SynthesisOrder_" + order, rows, GameText.Get("roster91.order." + order), () => { prefs.selector.order = selected; Persist(); pickerPosition = 0; OpenPicker(pickerMaterial); }); }
        ui.Button("SynthesisOrderDirection", rows, GameText.Get(prefs.selector.descending ? "roster91.descending" : "roster91.ascending"), () => { prefs.selector.descending = !prefs.selector.descending; Persist(); OpenPicker(pickerMaterial); });
    }
}
