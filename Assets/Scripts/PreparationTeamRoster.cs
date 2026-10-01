using System.Collections.Generic;

/// <summary>Read-only preparation selection. IDs come from PartyManager, the
/// same active team consumed by Tower and dungeon entry rules.</summary>
public static class PreparationTeamRoster
{
    public static bool Contains(IReadOnlyList<string> members, string id)
    {
        if (members == null || string.IsNullOrEmpty(id)) return false;
        for (int i = 0; i < members.Count; i++) if (members[i] == id) return true;
        return false;
    }

    public static void Fill(List<HeroInstance> output, IReadOnlyList<HeroInstance> heroes, IReadOnlyList<string> members)
    {
        output.Clear();
        if (heroes == null || members == null) return;
        for (int i = 0; i < members.Count; i++)
        {
            string id = members[i];
            if (string.IsNullOrEmpty(id)) continue;
            bool added = false;
            for (int p = 0; p < output.Count; p++) if (output[p].instanceId == id) { added = true; break; }
            if (added) continue;
            for (int h = 0; h < heroes.Count; h++)
            {
                HeroInstance hero = heroes[h];
                if (hero == null || !hero.isAlive || hero.instanceId != id) continue;
                output.Add(hero); break;
            }
        }
    }

    public static HeroInstance Selected(IReadOnlyList<HeroInstance> team, string id)
    {
        if (team == null || team.Count == 0) return null;
        for (int i = 0; i < team.Count; i++) if (team[i].instanceId == id) return team[i];
        return team[0];
    }

    public static HeroInstance Move(IReadOnlyList<HeroInstance> team, string id, int direction)
    {
        if (team == null || team.Count == 0) return null;
        int index = 0;
        for (int i = 0; i < team.Count; i++) if (team[i].instanceId == id) { index = i; break; }
        index = ((index + direction) % team.Count + team.Count) % team.Count;
        return team[index];
    }
}
