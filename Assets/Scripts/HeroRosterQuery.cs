using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Read-only, deterministic UI projection. Sorting never consumes campaign RNG.
public sealed class HeroRosterQuery : IComparer<HeroInstance>
{
    readonly Dictionary<string, int> teams = new Dictionary<string, int>(StringComparer.Ordinal);
    readonly Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.Ordinal);
    readonly Dictionary<HeroInstance, string> currentNames = new Dictionary<HeroInstance, string>();
    readonly HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
    HeroRosterPreferences preferences;
    public readonly List<HeroInstance> Results = new List<HeroInstance>();
    public int LivingCount { get; private set; }
    public int Team(HeroInstance hero) => hero != null && hero.instanceId != null && teams.TryGetValue(hero.instanceId, out int i) ? i : -1;
    public static string Fold(string value)
    {
        string normalized = (value ?? "").Normalize(NormalizationForm.FormD);
        var text = new StringBuilder(normalized.Length);
        foreach (char c in normalized)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) text.Append(char.ToUpperInvariant(c));
        return text.ToString().Normalize(NormalizationForm.FormC);
    }
    public void Fill(IReadOnlyList<HeroInstance> heroes, GameSaveData save, HeroRosterPreferences prefs)
    {
        preferences = prefs; prefs.Normalize(); Results.Clear(); teams.Clear(); seen.Clear(); currentNames.Clear(); LivingCount = 0;
        if (save?.partyPresets != null)
            for (int i = 0; i < save.partyPresets.Count; i++)
                if (save.partyPresets[i]?.heroIds != null)
                    foreach (string id in save.partyPresets[i].heroIds)
                        if (!string.IsNullOrEmpty(id) && !teams.ContainsKey(id)) teams.Add(id, i);
        string term = Fold(prefs.filter.search.Trim());
        if (heroes != null) foreach (HeroInstance hero in heroes)
        {
            if (hero == null || !hero.isAlive || string.IsNullOrEmpty(hero.instanceId) || !seen.Add(hero.instanceId)) continue;
            LivingCount++;
            // Cache by both immutable ID and current name; renaming invalidates just one entry.
            string nameKey = hero.instanceId + "\n" + hero.displayName;
            if (!names.TryGetValue(nameKey, out string name)) names[nameKey] = name = Fold(hero.displayName);
            currentNames.Add(hero, name);
            if (term.Length != 0 && name.IndexOf(term, StringComparison.Ordinal) < 0) continue;
            int team = Team(hero); var f = prefs.filter;
            if (f.scope == RosterScope.Assigned && team < 0 || f.scope == RosterScope.Free && team >= 0 || f.scope == RosterScope.Favorites && !hero.isFavorite) continue;
            if (f.team >= 0 && team != f.team || f.stars >= 0 && hero.starGrade != f.stars || f.duty >= 0 && (team < 0 || (int)hero.squadDuty != f.duty) || f.race >= 0 && (int)hero.race != f.race) continue;
            if (f.heroClass.Length != 0 && !string.Equals(Class(hero), f.heroClass, StringComparison.Ordinal)) continue;
            if (f.family >= 0 && (int)EquipmentTaxonomyRules.Family(hero.weapon) != f.family) continue;
            if (f.condition == 0 && hero.injuryDays <= 0 && hero.currentHealth >= hero.maxHealth || f.condition == 1 && hero.fatigue < 60 || f.condition == 2 && !hero.deploymentRefusalActive) continue;
            Results.Add(hero);
        }
        Results.Sort(this);
        // Bound presentation cache independently of long-running campaign size.
        if (names.Count > Math.Max(1024, LivingCount * 2)) names.Clear();
    }
    public static string Class(HeroInstance hero) => !string.IsNullOrWhiteSpace(hero.heroClassName) ? hero.heroClassName :
        !hero.isCombatant && !string.IsNullOrWhiteSpace(hero.profession) ? hero.profession : GameText.GetSource(hero.starGrade <= 1 ? "roster91.novice" : "roster91.apprentice");
    public int Group(HeroInstance hero) => preferences.grouping == RosterGrouping.Team ? (Team(hero) < 0 ? int.MaxValue : Team(hero)) :
        preferences.grouping == RosterGrouping.Stars ? 7 - hero.starGrade : 0;
    public int Compare(HeroInstance a, HeroInstance b)
    {
        int result = Group(a).CompareTo(Group(b)); if (result != 0) return result;
        result = preferences.order == RosterOrder.Name ? string.Compare(currentNames[a], currentNames[b], StringComparison.Ordinal) : Value(a, preferences.order).CompareTo(Value(b, preferences.order));
        if (preferences.descending) result = -result;
        return result != 0 ? result : string.Compare(a.instanceId, b.instanceId, StringComparison.Ordinal);
    }
    public static int Value(HeroInstance h, RosterOrder order)
    {
        // Base + equipment, before situational/mental multipliers. Explicitly labelled in UI.
        switch (order)
        {
            case RosterOrder.Level: return h.level;
            case RosterOrder.Stars: return h.starGrade;
            case RosterOrder.Strength: return h.strength + h.equipmentStrengthBonus;
            case RosterOrder.Intelligence: return h.intelligence + h.equipmentIntelligenceBonus;
            case RosterOrder.Resistance: return h.resistance + h.equipmentResistanceBonus;
            case RosterOrder.Agility: return h.agility + h.equipmentAgilityBonus;
            default: return 0;
        }
    }
}
