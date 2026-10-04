using System;
using System.Collections.Generic;

/// <summary>Persistent circles, hostility, team synergy, requests and consensual duels.</summary>
public static class HeroRelationshipRules
{
    public static void LinkSummonSequence(GameSaveData save, List<HeroInstance> results, DeterministicRandom random)
    {
        if (save == null || results == null || results.Count == 0 || random == null) return;
        if (save.recentSummonHeroIds == null) save.recentSummonHeroIds = new List<string>();
        var connected = new List<HeroInstance>();
        if (results.Count > 1 && random.Range(0, 1000) < 120)
        {
            int take = Math.Min(results.Count, 2 + random.Range(0, 3));
            for (int i = 0; i < take; i++) connected.Add(results[i]);
        }
        else if (save.recentSummonHeroIds.Count > 0 && random.Range(0, 1000) < 45)
        {
            HeroInstance previous = save.heroes.Find(hero => hero != null &&
                hero.instanceId == save.recentSummonHeroIds[save.recentSummonHeroIds.Count - 1]);
            if (previous != null) connected.Add(previous);
            connected.Add(results[0]);
        }

        if (connected.Count >= 2)
        {
            save.relationshipSequence++;
            string id = "circle_" + save.relationshipSequence.ToString("D4");
            string name = CircleName(random);
            if(connected.Exists(hero=>hero.compositionVersion>0))name=ComposedIdentityRules.CircleName(name,
                unchecked(save.worldSeed ^ save.relationshipSequence*104729),connected[0].race);
            int expected = Math.Min(5, connected.Count + random.Range(0, 3));
            foreach (HeroInstance hero in connected)
            {
                hero.relationshipCircleId = id;
                hero.relationshipCircleName = name;
                hero.relationshipCircleSize = expected;
            }
            for (int i = 0; i < connected.Count; i++)
                for (int j = i + 1; j < connected.Count; j++)
                    AddBondPair(connected[i], connected[j], 35 + random.Range(0, 21), 0);
        }

        // An unrelated pair may immediately dislike one another. It is a
        // social state, not a forced gameplay ban.
        if (results.Count >= 2 && random.Range(0, 1000) < 35)
            AddBondPair(results[0], results[1], 0, 30 + random.Range(0, 31));

        foreach (HeroInstance hero in results) save.recentSummonHeroIds.Add(hero.instanceId);
        while (save.recentSummonHeroIds.Count > 8) save.recentSummonHeroIds.RemoveAt(0);
    }

    public static int TeamSynergyBonus(HeroInstance hero, IReadOnlyList<HeroInstance> party)
    {
        if (hero == null || party == null || string.IsNullOrWhiteSpace(hero.relationshipCircleId)) return 0;
        int present = 0;
        foreach (HeroInstance ally in party)
            if (ally != null && ally.relationshipCircleId == hero.relationshipCircleId) present++;
        if (present < 2) return 0;
        int expected = Math.Max(2, hero.relationshipCircleSize);
        return present >= expected ? 5 : Math.Max(1, present * 5 / expected);
    }

    public static int TeamConflictPenalty(HeroInstance hero, IReadOnlyList<HeroInstance> party)
    {
        if (hero == null || party == null) return 0;
        int hostility = 0;
        foreach (HeroInstance ally in party)
        {
            if (ally == null || ally == hero) continue;
            HeroBond bond = HeroIdentityRules.FindBond(hero, ally.instanceId);
            if (bond != null) hostility = Math.Max(hostility, bond.rivalry - bond.affinity);
        }
        return Math.Max(0, Math.Min(30, hostility / 3));
    }

    public static HeroInstance MostHostileRival(HeroInstance hero, IReadOnlyList<HeroInstance> party, out int hostility)
    {
        hostility = 0;
        HeroInstance rival = null;
        if (hero == null || party == null) return null;
        foreach (HeroInstance ally in party)
        {
            if (ally == null || ally == hero) continue;
            HeroBond bond = HeroIdentityRules.FindBond(hero, ally.instanceId);
            int score = bond == null ? 0 : Math.Max(0, bond.rivalry - bond.affinity);
            if (score > hostility) { hostility = score; rival = ally; }
        }
        return rival;
    }

    public static string TeamSynergyText(IReadOnlyList<HeroInstance> party)
    {
        if (party == null) return "CÍRCULOS • nenhum";
        var seen = new HashSet<string>();
        var parts = new List<string>();
        foreach (HeroInstance hero in party)
        {
            if (hero == null || string.IsNullOrWhiteSpace(hero.relationshipCircleId) || !seen.Add(hero.relationshipCircleId)) continue;
            int present = 0;
            foreach (HeroInstance ally in party) if (ally != null && ally.relationshipCircleId == hero.relationshipCircleId) present++;
            if (present >= 2) parts.Add((hero.relationshipCircleName ?? "Vínculo") + " " + present + "/" + Math.Max(2, hero.relationshipCircleSize) +
                (present >= hero.relationshipCircleSize ? " • ápice" : " • parcial"));
        }
        return parts.Count == 0 ? "CÍRCULOS • nenhum vínculo de invocação ativo" : "CÍRCULOS • " + string.Join(" | ", parts.ToArray());
    }

    public static void EvaluateAfterMission(GameSaveData save, List<HeroInstance> participants, bool won)
    {
        if (save == null || participants == null) return;
        foreach (HeroInstance hero in participants)
        {
            if (hero == null || hero.wantsToLeaveParty) continue;
            int hostility = 0;
            foreach (HeroInstance ally in participants)
            {
                HeroBond bond = HeroIdentityRules.FindBond(hero, ally == null ? null : ally.instanceId);
                if (bond != null) hostility = Math.Max(hostility, bond.rivalry - bond.affinity);
            }
            int pressure = hero.stress + hero.trauma + hostility + (won ? 0 : 20) - hero.leaderTrust;
            if (pressure >= 125)
            {
                hero.wantsToLeaveParty = true;
                hero.leaveRequestReason = hostility >= 35 ? "recusa-se a continuar ao lado de um rival" : "pede afastamento após a pressão da missão";
            }
        }
    }

    public static string LeaderSuggestion(GameSaveData save, int teamIndex)
    {
        if (save == null || save.partyPresets == null || teamIndex < 0 || teamIndex >= save.partyPresets.Count) return "Sem sugestão.";
        PartyPresetState team = save.partyPresets[teamIndex];
        if (team == null || team.heroIds == null || team.heroIds.Count == 0) return "O grupo ainda não possui líder para sugerir uma composição.";
        HeroInstance leader = save.heroes.Find(hero => hero != null && hero.instanceId == team.heroIds[0]);
        if (leader == null) return "Liderança indisponível.";
        HeroInstance best = null;
        int bestScore = int.MinValue;
        foreach (HeroInstance candidate in save.heroes)
        {
            if (candidate == null || !candidate.isAlive || team.heroIds.Contains(candidate.instanceId)) continue;
            bool elsewhere = save.partyPresets.Exists(preset => preset != null && preset != team && preset.heroIds != null && preset.heroIds.Contains(candidate.instanceId));
            if (elsewhere) continue;
            HeroBond bond = HeroIdentityRules.FindBond(leader, candidate.instanceId);
            int score = candidate.teamwork + candidate.squadDutyExperience / 2 + (bond == null ? 0 : bond.affinity - bond.rivalry);
            if (score > bestScore) { bestScore = score; best = candidate; }
        }
        var suggestions = new List<string>();
        HeroInstance strongestLeader = leader;
        foreach (string id in team.heroIds)
        {
            HeroInstance member = save.heroes.Find(hero => hero != null && hero.instanceId == id);
            if (member != null && HeroIdentityRules.LeadershipScore(member) > HeroIdentityRules.LeadershipScore(strongestLeader)) strongestLeader = member;
        }
        if (strongestLeader != leader) suggestions.Add("passar a liderança deste grupo a " + strongestLeader.displayName);
        if (best != null)
        {
            if (team.heroIds.Count < 5) suggestions.Add("adicionar " + best.displayName + " como " + HeroIdentityRules.SquadDutyName(best.squadDuty));
            else
            {
                HeroInstance weakest = null;
                foreach (string id in team.heroIds)
                {
                    HeroInstance member = save.heroes.Find(hero => hero != null && hero.instanceId == id);
                    if (member != null && member != leader && (weakest == null || member.teamwork < weakest.teamwork)) weakest = member;
                }
                if (weakest != null) suggestions.Add("trocar " + weakest.displayName + " por " + best.displayName);
            }
            PartyPresetState emptyOther = save.partyPresets.Find(preset => preset != null && preset != team && preset.heroIds != null && preset.heroIds.Count == 0);
            if (emptyOther != null) suggestions.Add("considerar " + best.displayName + " como líder de " + emptyOther.name);
        }
        return suggestions.Count == 0 ? leader.displayName + " sugere manter a composição atual." :
            leader.displayName + " sugere: " + string.Join("; ", suggestions.ToArray()) + ". O Mestre decide.";
    }

    public static bool TryDuel(GameSaveData save, string challengerId, string opponentId, bool synthesisStake, out string message)
    {
        if (save == null || save.activeMission != null) { message = "Duelos só podem ocorrer no Nexus, fora de missões."; return false; }
        if (HeroProgressionRules.Enabled(save) && !TrainingFacilityRules.HasDuelGround(save)) { message = ProgressionText.Get("duelRequired"); return false; }
        HeroInstance a = save.heroes.Find(hero => hero != null && hero.isAlive && hero.instanceId == challengerId);
        HeroInstance b = save.heroes.Find(hero => hero != null && hero.isAlive && hero.instanceId == opponentId);
        if (a == null || b == null || a == b) { message = "Escolha dois heróis vivos diferentes."; return false; }
        HeroBond bond = HeroIdentityRules.FindBond(a, b.instanceId);
        int willingnessA = a.courage + a.masterApproval + (bond == null ? 0 : bond.rivalry);
        HeroBond reverse = HeroIdentityRules.FindBond(b, a.instanceId);
        int willingnessB = b.courage + b.masterApproval + (reverse == null ? 0 : reverse.rivalry);
        if (willingnessA < 45 || willingnessB < 45) { message = "O duelo foi recusado: ambas as partes precisam consentir."; return false; }
        if (synthesisStake && (a.isFavorite || b.isFavorite)) { message = "Um favorito não aceita uma aposta de Síntese."; return false; }
        save.duelSequence++;
        var random = new DeterministicRandom(unchecked(save.worldSeed ^ save.duelSequence * 104729 ^ a.visualSeed ^ b.visualSeed));
        int scoreA = a.strength + a.resistance + a.agility + a.level * 2 + random.Range(0, 21);
        int scoreB = b.strength + b.resistance + b.agility + b.level * 2 + random.Range(0, 21);
        HeroInstance winner = scoreA >= scoreB ? a : b;
        HeroInstance loser = winner == a ? b : a;
        AddBondPair(a, b, 2, 5);
        a.fatigue = Math.Min(100, a.fatigue + 8); b.fatigue = Math.Min(100, b.fatigue + 8);
        if (!synthesisStake) { message = winner.displayName + " venceu o duelo consentido contra " + loser.displayName + "."; return true; }
        if (save.partyPresets != null) foreach (PartyPresetState preset in save.partyPresets)
            if (preset != null && preset.heroIds != null) preset.heroIds.Remove(loser.instanceId);
        string synthesis;
        if (!NexusRules.Synthesize(save, winner.instanceId, loser.instanceId, out synthesis)) { message = synthesis; return false; }
        message = winner.displayName + " venceu; o termo aceito foi cumprido.\n" + synthesis;
        return true;
    }

    static void AddBondPair(HeroInstance a, HeroInstance b, int affinity, int rivalry)
    {
        if (a == null || b == null) return;
        AddBond(a, b.instanceId, affinity, rivalry); AddBond(b, a.instanceId, affinity, rivalry);
    }

    static void AddBond(HeroInstance hero, string targetId, int affinity, int rivalry)
    {
        if (hero.bonds == null) hero.bonds = new List<HeroBond>();
        HeroBond bond = hero.bonds.Find(value => value != null && value.targetHeroId == targetId);
        if (bond == null) { bond = new HeroBond { targetHeroId = targetId }; hero.bonds.Add(bond); }
        bond.affinity = Math.Min(100, bond.affinity + affinity);
        bond.rivalry = Math.Min(100, bond.rivalry + rivalry);
    }

    static string CircleName(DeterministicRandom random)
    {
        string[] names = { "Sobreviventes da mesma noite", "Companheiros de origem", "Juramento antigo", "Laços antes do Nexus", "Caravana perdida" };
        return names[random.Range(0, names.Length)];
    }
}
