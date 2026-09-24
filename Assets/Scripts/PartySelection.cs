using System;
using System.Collections.Generic;

/// Pure party rules, shared by the game and the isolated regression checks.
public sealed class PartySelection
{
    public const int Capacity = 5;
    readonly IReadOnlyList<HeroInstance> roster;
    readonly List<string> ids;
    readonly IReadOnlyList<string> readOnlyIds;
    public IReadOnlyList<string> MemberIds => readOnlyIds;
    public int Count => ids.Count;

    public PartySelection(IReadOnlyList<HeroInstance> heroes, List<string> savedIds)
    {
        roster = heroes ?? throw new ArgumentNullException(nameof(heroes));
        ids = savedIds ?? throw new ArgumentNullException(nameof(savedIds));
        readOnlyIds = ids.AsReadOnly();
    }

    public HeroInstance Find(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        foreach (HeroInstance hero in roster)
            if (hero != null && hero.instanceId == id) return hero;
        return null;
    }

    public bool Contains(string id) => !string.IsNullOrWhiteSpace(id) && ids.Contains(id);

    public bool Normalize()
    {
        bool changed = false;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < ids.Count;)
        {
            HeroInstance hero = Find(ids[i]);
            if (i >= Capacity || hero == null || !hero.isAlive || !seen.Add(ids[i]))
            {
                ids.RemoveAt(i);
                changed = true;
            }
            else i++;
        }
        return changed;
    }

    public bool TryAdd(string id, out string message)
    {
        HeroInstance hero = Find(id);
        if (hero == null) { message = "Este herói não está no inventário."; return false; }
        if (!hero.isAlive) { message = "Um herói morto não pode entrar na equipe."; return false; }
        if (Contains(id)) { message = "Este herói já está na equipe."; return false; }
        if (ids.Count >= Capacity) { message = "Equipe cheia (5/5). Remova um integrante para abrir uma vaga."; return false; }
        ids.Add(id);
        message = hero.displayName + " entrou na equipe" + (!hero.isCombatant ?
            ". Seu ofício civil não impede combate ou treino, mas pode render mais em uma instalação." : ".");
        return true;
    }

    public bool TryRemove(string id, out string message)
    {
        if (!Contains(id)) { message = "Este herói não está na equipe."; return false; }
        ids.Remove(id);
        message = "Herói removido da equipe; ele continua no inventário.";
        return true;
    }

    public bool TryMakeLeader(string id, out string message)
    {
        int index = ids.IndexOf(id);
        if (index < 0) { message = "Adicione o herói à equipe antes de escolher o líder."; return false; }
        HeroInstance hero = Find(id);
        if (hero == null || !hero.isAlive) { message = "Este herói não pode liderar a equipe."; return false; }
        if (index == 0) { message = "Este herói já é o líder."; return false; }
        ids.RemoveAt(index);
        ids.Insert(0, id);
        message = hero.displayName + " agora lidera a equipe.";
        return true;
    }
}
