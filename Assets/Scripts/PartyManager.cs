using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PartyManager : MonoBehaviour
{
    InventoryManager inventory;
    PartySelection selection;
    public event Action PartyChanged;
    public int Count => selection == null ? 0 : selection.Count;
    public IReadOnlyList<string> MemberIds => selection.MemberIds;
    public int ActiveTeamIndex => GameSaveService.Current == null ? 0 : GameSaveService.Current.activePartyIndex;
    public const int TeamCount = 5;

    public void Initialize(InventoryManager owner)
    {
        if (inventory != null) inventory.RosterChanged -= OnRosterChanged;
        inventory = owner;
        GameSaveData save = GameSaveService.Current;
        save.Upgrade();
        selection = new PartySelection(inventory.Heroes, save.partyHeroIds);
        inventory.RosterChanged += OnRosterChanged;
        if (selection.Normalize()) Commit();
    }

    public bool Contains(string id) => selection != null && selection.Contains(id);

    public HeroInstance MemberAt(int index)
    {
        return selection != null && index >= 0 && index < Count
            ? selection.Find(selection.MemberIds[index]) : null;
    }

    public bool Toggle(string id, out string message)
    {
        if (GameSaveService.Current.activeMission != null)
        { message = "Conclua ou abandone a missão antes de alterar a equipe."; return false; }
        if (HeroDeploymentRules.IsTeamLocked(GameSaveService.Current, ActiveTeamIndex, out message)) return false;
        bool normalized = selection.Normalize();
        int otherTeam = TeamForHero(id);
        if (!selection.Contains(id) && otherTeam >= 0 && otherTeam != ActiveTeamIndex)
        { message = "Este herói já pertence à Equipe " + (otherTeam + 1) + ". Remova-o dela antes de realocar."; return false; }
        bool removing = selection.Contains(id);
        bool changed = removing
            ? selection.TryRemove(id, out message) : selection.TryAdd(id, out message);
        if (changed && removing)
        {
            HeroInstance hero = selection.Find(id);
            HeroEquipmentLifecycleRules.UnequipAfterTeamRemoval(GameSaveService.Current, hero);
            message = GameText.Get("lifecycle82.removed", GameText.Arg("name", hero.displayName));
        }
        if (changed || normalized) Commit();
        return changed;
    }

    public bool MakeLeader(string id, out string message)
    {
        if (GameSaveService.Current.activeMission != null)
        { message = "Conclua ou abandone a missão antes de trocar o líder."; return false; }
        if (HeroDeploymentRules.IsTeamLocked(GameSaveService.Current, ActiveTeamIndex, out message)) return false;
        bool normalized = selection.Normalize();
        bool changed = selection.TryMakeLeader(id, out message);
        if (changed || normalized) Commit();
        return changed;
    }

    public bool CycleDuty(string id, out string message)
    {
        if (GameSaveService.Current.activeMission != null)
        { message = "Conclua ou abandone a missão antes de alterar funções."; return false; }
        if (HeroDeploymentRules.IsTeamLocked(GameSaveService.Current, ActiveTeamIndex, out message)) return false;
        HeroInstance hero = selection == null ? null : selection.Find(id);
        if (hero == null || !selection.Contains(id)) { message = "Este herói não está na equipe."; return false; }
        return CommitDuty(hero, (HeroSquadDuty)(((int)hero.squadDuty + 1) % Enum.GetValues(typeof(HeroSquadDuty)).Length), out message);
    }

    public bool SetDuty(string id, HeroSquadDuty duty, out string message)
    {
        if (GameSaveService.Current.activeMission != null)
        { message = "Conclua ou abandone a missão antes de alterar funções."; return false; }
        if (HeroDeploymentRules.IsTeamLocked(GameSaveService.Current, ActiveTeamIndex, out message)) return false;
        HeroInstance hero = selection == null ? null : selection.Find(id);
        if (hero == null || !selection.Contains(id) || !Enum.IsDefined(typeof(HeroSquadDuty), duty))
        { message = "Este herói não está na equipe."; return false; }
        return CommitDuty(hero, duty, out message);
    }

    bool CommitDuty(HeroInstance hero, HeroSquadDuty duty, out string message)
    {
        hero.squadDuty = duty;
        message = hero.displayName + " assumiu a função " + HeroIdentityRules.SquadDutyName(hero.squadDuty) + ".";
        Commit();
        return true;
    }

    public int TeamForHero(string id)
    {
        GameSaveData save = GameSaveService.Current;
        if (save == null || save.partyPresets == null || string.IsNullOrEmpty(id)) return -1;
        for (int i = 0; i < save.partyPresets.Count; i++)
            if (save.partyPresets[i] != null && save.partyPresets[i].heroIds != null && save.partyPresets[i].heroIds.Contains(id)) return i;
        return -1;
    }

    public bool SwitchTeam(int index, out string message)
    {
        GameSaveData save = GameSaveService.Current;
        if (save == null || save.activeMission != null)
        { message = "Não é possível trocar a equipe ativa durante uma missão."; return false; }
        save.Upgrade();
        index = Math.Max(0, Math.Min(TeamCount - 1, index));
        if (index == save.activePartyIndex)
        { message = "A Equipe " + (index + 1) + " já está ativa."; return false; }
        save.activePartyIndex = index;
        save.partyHeroIds = save.partyPresets[index].heroIds;
        selection = new PartySelection(inventory.Heroes, save.partyHeroIds);
        selection.Normalize();
        message = "Equipe " + (index + 1) + " selecionada. Apenas ela entrará na próxima atividade.";
        Commit();
        return true;
    }

    public bool RenameTeam(string requestedName, out string message)
    {
        GameSaveData save = GameSaveService.Current;
        if (save == null || save.activeMission != null) { message = "Renomeie grupos somente fora de missões."; return false; }
        string name = (requestedName ?? "").Trim();
        if (name.Length < 2) { message = "Use pelo menos 2 caracteres."; return false; }
        if (name.Length > 24) name = name.Substring(0, 24);
        save.partyPresets[save.activePartyIndex].name = name;
        message = "Grupo renomeado para " + name + ".";
        Commit();
        return true;
    }

    void OnRosterChanged()
    {
        GameSaveData save = GameSaveService.Current;
        bool changed = selection.Normalize();
        if (save != null && save.partyPresets != null)
        {
            var occupied = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < save.partyPresets.Count; i++)
            {
                PartySelection preset = new PartySelection(inventory.Heroes, save.partyPresets[i].heroIds);
                changed |= preset.Normalize();
                for (int p = preset.MemberIds.Count - 1; p >= 0; p--)
                {
                    string id = preset.MemberIds[p];
                    if (occupied.Add(id)) continue;
                    save.partyPresets[i].heroIds.Remove(id);
                    changed = true;
                }
            }
        }
        if (changed) Commit();
    }

    void Commit()
    {
        GameSaveData save = GameSaveService.Current;
        if (save != null && save.partyPresets != null && save.activePartyIndex >= 0 && save.activePartyIndex < save.partyPresets.Count)
            save.partyHeroIds = save.partyPresets[save.activePartyIndex].heroIds;
        TutorialRules.RecordPartyFormation(save);
        GameSaveService.Save();
        PartyChanged?.Invoke();
    }

    void OnDestroy()
    {
        if (inventory != null) inventory.RosterChanged -= OnRosterChanged;
    }
}
