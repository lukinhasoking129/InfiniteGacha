using System;
using System.Collections.Generic;

// Presentation only. Never read by campaign, combat or replay rules.
public enum RosterScope { All, Assigned, Free, Favorites }
public enum RosterGrouping { Team, Stars, None }
public enum RosterOrder { Name, Level, Stars, Strength, Intelligence, Resistance, Agility }

[Serializable]
public sealed class HeroRosterFilter
{
    public string search = "";
    public RosterScope scope;
    public int team = -1, stars = -1, duty = -1, race = -1, family = -1, condition = -1;
    public string heroClass = "";
    public HeroRosterFilter Copy() => (HeroRosterFilter)MemberwiseClone();
    public void Clear() { search = heroClass = ""; scope = RosterScope.All; team = stars = duty = race = family = condition = -1; }
}

[Serializable]
public sealed class HeroRosterSavedView
{
    public string name;
    public HeroRosterFilter filter;
    public RosterOrder order;
    public bool descending;
    public RosterGrouping grouping;
    public bool compact;
    public bool collapseSummary;
    public int size;
    public bool showDuty = true, showTeam = true, showClass = true;
}

[Serializable]
public sealed class HeroRosterPreferences
{
    public int schemaVersion = 1;
    public HeroRosterFilter filter = new HeroRosterFilter();
    public RosterOrder order = RosterOrder.Name;
    public bool descending, compact, collapseSummary;
    public RosterGrouping grouping = RosterGrouping.Team;
    public int size = 1;
    public bool showDuty = true, showTeam = true, showClass = true;
    public List<HeroRosterSavedView> savedViews = new List<HeroRosterSavedView>();

    public void Normalize()
    {
        if (schemaVersion != 1) { RestoreDefault(); schemaVersion = 1; }
        if (filter == null) filter = new HeroRosterFilter();
        if (savedViews == null) savedViews = new List<HeroRosterSavedView>();
        if (!Enum.IsDefined(typeof(RosterOrder), order)) order = RosterOrder.Name;
        if (!Enum.IsDefined(typeof(RosterGrouping), grouping)) grouping = RosterGrouping.Team;
        if (!Enum.IsDefined(typeof(RosterScope), filter.scope)) filter.scope = RosterScope.All;
        size = Math.Max(0, Math.Min(2, size));
        filter.search = filter.search ?? ""; filter.heroClass = filter.heroClass ?? "";
    }
    public bool SaveView(string requested)
    {
        Normalize(); string name = (requested ?? "").Trim();
        if (name.Length == 0) return false;
        if (name.Length > 40) name = name.Substring(0, 40);
        var view = new HeroRosterSavedView { name = name, filter = filter.Copy(), order = order,
            descending = descending, grouping = grouping, compact = compact, size = size,
            showDuty = showDuty, showTeam = showTeam, showClass = showClass, collapseSummary = collapseSummary };
        int index = savedViews.FindIndex(v => v != null && string.Equals(v.name, name, StringComparison.OrdinalIgnoreCase));
        if (index >= 0) savedViews[index] = view;
        else if (savedViews.Count < 20) savedViews.Add(view);
        else return false;
        return true;
    }
    public void LoadView(HeroRosterSavedView view)
    {
        if (view?.filter == null) return;
        filter = view.filter.Copy(); order = view.order; descending = view.descending;
        grouping = view.grouping; compact = view.compact; size = view.size; collapseSummary = view.collapseSummary;
        showDuty = view.showDuty; showTeam = view.showTeam; showClass = view.showClass;
        Normalize();
    }
    public void RestoreDefault()
    {
        filter = new HeroRosterFilter(); order = RosterOrder.Name; descending = compact = collapseSummary = false;
        grouping = RosterGrouping.Team; size = 1; showDuty = showTeam = showClass = true;
    }
}
