using System;
using System.Collections.Generic;

/// <summary>Read-only roster projection. Team membership precedes the user's sort;
/// filtering never changes membership, campaign RNG or the inventory order.</summary>
public static class HeroRosterProjection
{
    public static readonly HeroSquadDuty[] Duties = (HeroSquadDuty[])Enum.GetValues(typeof(HeroSquadDuty));
    public static readonly HeroRace[] Races = (HeroRace[])Enum.GetValues(typeof(HeroRace));

    public static int NextFilter(int current, int count) => current + 1 >= count ? -1 : current + 1;

    public static int LivingCount(IReadOnlyList<HeroInstance> heroes)
    {
        int count = 0;
        if (heroes != null) for (int i = 0; i < heroes.Count; i++)
            if (heroes[i] != null && heroes[i].isAlive) count++;
        return count;
    }

    public static int TeamIndex(GameSaveData save, string id)
    {
        if (save?.partyPresets == null || string.IsNullOrEmpty(id)) return -1;
        for (int i = 0; i < save.partyPresets.Count; i++)
            if (save.partyPresets[i]?.heroIds != null && save.partyPresets[i].heroIds.Contains(id)) return i;
        return -1;
    }

    public static void Fill(List<HeroInstance> output, IReadOnlyList<HeroInstance> heroes,
        GameSaveData save, int dutyFilter, int raceFilter, int sortMode, string search)
    {
        output.Clear();
        if (heroes == null) return;
        string term = (search ?? "").Trim();
        var recent = new Dictionary<HeroInstance, int>();
        var teams = new Dictionary<HeroInstance, int>();
        for (int i = heroes.Count - 1; i >= 0; i--)
        {
            HeroInstance hero = heroes[i];
            if (hero == null || !hero.isAlive || recent.ContainsKey(hero)) continue;
            if (dutyFilter >= 0 && (dutyFilter >= Duties.Length || hero.squadDuty != Duties[dutyFilter])) continue;
            if (raceFilter >= 0 && (raceFilter >= Races.Length || hero.race != Races[raceFilter])) continue;
            if (term.Length > 0 && !Matches(hero.displayName, term) && !Matches(hero.origin, term) && !Matches(hero.heroClassName, term)) continue;
            recent.Add(hero, i);
            int team = TeamIndex(save, hero.instanceId);
            teams.Add(hero, team < 0 ? int.MaxValue : team);
            output.Add(hero);
        }
        output.Sort((a, b) =>
        {
            int group = teams[a].CompareTo(teams[b]);
            if (group != 0) return group;
            if (sortMode == 1)
            {
                int stars = b.starGrade.CompareTo(a.starGrade);
                if (stars != 0) return stars;
            }
            if (sortMode == 1 || sortMode == 2)
            {
                int name = string.Compare(a.displayName, b.displayName, StringComparison.CurrentCultureIgnoreCase);
                if (name != 0) return name;
                return string.Compare(a.instanceId, b.instanceId, StringComparison.Ordinal);
            }
            return recent[b].CompareTo(recent[a]);
        });
    }

    public static bool StartsSection(IReadOnlyList<HeroInstance> heroes, GameSaveData save, int index, int pageStart) =>
        index == pageStart || TeamIndex(save, heroes[index].instanceId) != TeamIndex(save, heroes[index - 1].instanceId);

    public static int SectionCount(IReadOnlyList<HeroInstance> heroes, GameSaveData save, int team)
    {
        int count = 0;
        for (int i = 0; i < heroes.Count; i++) if (TeamIndex(save, heroes[i].instanceId) == team) count++;
        return count;
    }

    static bool Matches(string value, string term) => value != null && value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
}
