using System;
using System.Collections.Generic;

/// <summary>
/// Persistent consent and deployment rules. Refusals are deterministic for a
/// floor and store a demand; opening the screen again never rerolls them.
/// </summary>
public static class HeroDeploymentRules
{
    const string RestDemand = "Rest";
    const string TrainingDemand = "Training";
    const string TrustDemand = "Trust";
    const string RivalDemand = "Rival";

    public static bool PrepareTeam(GameSaveData save, int teamIndex, int floor, IReadOnlyList<HeroInstance> selected,
        out List<HeroInstance> ready, out string message)
    {
        ready = new List<HeroInstance>();
        message = "";
        if (save == null || selected == null || selected.Count == 0) return true;
        ResolveAllTeamControl(save);
        PartyPresetState preset = Preset(save, teamIndex);
        if (preset != null && preset.outOfControl)
        {
            message = TemplateTextService.Source(save, "demand66.locked", null,
                GameText.Arg("team", preset.name), GameText.Arg("demands", LockedDemandSummary(save, preset)));
            return false;
        }

        HeroInstance leader = selected[0];
        bool leaderRefuses = Refuses(save, leader, leader, selected, floor, false);
        var refusals = new List<HeroInstance>();
        for (int i = 0; i < selected.Count; i++)
        {
            HeroInstance hero = selected[i];
            if (hero == null) continue;
            hero.followsLeaderOverMaster = false;
            bool refuses = i == 0 ? leaderRefuses : Refuses(save, hero, leader, selected, floor, leaderRefuses);
            if (refuses && !leaderRefuses && LeaderCanPersuade(hero, leader))
            {
                refuses = false;
                hero.followsLeaderOverMaster = true;
                hero.followsLeaderOverMasterCount++;
            }
            if (refuses) refusals.Add(hero); else ready.Add(hero);
        }

        if (refusals.Count == selected.Count)
        {
            if (preset != null)
            {
                preset.outOfControl = true;
                preset.outOfControlHeroIds = new List<string>();
                foreach (HeroInstance hero in refusals) preset.outOfControlHeroIds.Add(hero.instanceId);
                preset.outOfControlReason = DemandSummary(save, refusals);
            }
            message = TemplateTextService.Source(save, "demand66.allRefused", null,
                GameText.Arg("team", preset == null ? GameText.GetSource("demand66.team") : preset.name),
                GameText.Arg("floor", floor), GameText.Arg("demands", DemandSummary(save, refusals)));
            return false;
        }

        if (refusals.Count > 0)
        {
            var names = new List<string>();
            foreach (HeroInstance hero in refusals) names.Add(hero.displayName + " — " + HeroDemandText.Full(save, hero, true));
            message = TemplateTextService.Source(save, "demand66.partial", null,
                GameText.Arg("demands", string.Join("\n", names.ToArray())), GameText.Arg("count", ready.Count));
        }
        return true;
    }

    public static void ResolveAllTeamControl(GameSaveData save)
    {
        if (save == null || save.heroes == null || save.partyPresets == null) return;
        foreach (HeroInstance hero in save.heroes)
            if (hero != null && hero.deploymentRefusalActive && DemandSatisfied(save, hero)) ClearRefusal(hero);

        foreach (PartyPresetState preset in save.partyPresets)
        {
            if (preset == null || !preset.outOfControl) continue;
            if (preset.outOfControlHeroIds == null) preset.outOfControlHeroIds = new List<string>();
            ControlRelease release = TeamControlRelease(save, preset);
            if (release == ControlRelease.None) continue;
            preset.outOfControl = false;
            preset.outOfControlReason = release == ControlRelease.MissingMember ?
                "A Síntese rompeu o bloco rebelde; a equipe precisa reconstruir sua confiança." :
                "Uma exigência foi atendida; a equipe voltou a aceitar negociações.";
            preset.outOfControlHeroIds.Clear();
        }
    }

    enum ControlRelease { None, MissingMember, DemandMet }
    static ControlRelease TeamControlRelease(GameSaveData save, PartyPresetState preset)
    {
        if (save?.heroes == null || preset?.outOfControlHeroIds == null) return ControlRelease.None;
        bool demandMet = false;
        foreach (string id in preset.outOfControlHeroIds)
        {
            HeroInstance hero = save.heroes.Find(value => value != null && value.instanceId == id);
            if (hero == null) return ControlRelease.MissingMember;
            if (!hero.deploymentRefusalActive || DemandSatisfied(save, hero)) demandMet = true;
        }
        return demandMet ? ControlRelease.DemandMet : ControlRelease.None;
    }

    /// Same eligibility as the command, without clearing persisted consent or team state.
    public static bool IsTeamLockedReadOnly(GameSaveData save, int teamIndex)
    {
        if (DungeonActivityRules.TeamReserved(save, teamIndex)) return true;
        PartyPresetState preset = Preset(save, teamIndex);
        return preset != null && preset.outOfControl && TeamControlRelease(save, preset) == ControlRelease.None;
    }

    public static bool IsTeamLocked(GameSaveData save, int teamIndex, out string reason)
    {
        if (DungeonActivityRules.TeamReserved(save, teamIndex)) { reason = DungeonText.Source("reserved"); return true; }
        ResolveAllTeamControl(save);
        PartyPresetState preset = Preset(save, teamIndex);
        if (preset != null && preset.outOfControl)
        {
            reason = TemplateTextService.Get(save, "demand66.locked", null,
                GameText.Arg("team", preset.name), GameText.Arg("demands", LockedDemandSummary(save, preset, false)));
            return true;
        }
        reason = "";
        return false;
    }

    public static string TeamStatus(GameSaveData save, int teamIndex)
    {
        return IsTeamLocked(save, teamIndex, out string reason) ? reason : GameText.Get("demand66.control");
    }

    static bool Refuses(GameSaveData save, HeroInstance hero, HeroInstance leader, IReadOnlyList<HeroInstance> team,
        int floor, bool leaderRefuses)
    {
        if (hero == null) return true;
        if (hero.deploymentRefusalActive)
        {
            if (!DemandSatisfied(save, hero)) return true;
            ClearRefusal(hero);
        }
        int recommended = Math.Max(1, 1 + (Math.Max(1, floor) - 1) * 2 / 3);
        int readinessGap = Math.Max(0, recommended - hero.level);
        int dislike = Math.Max(0, 38 - hero.masterApproval);
        int mental = Math.Max(0, hero.stress - 45) / 2 + Math.Max(0, hero.trauma - 35) / 2;
        int risk = readinessGap * 7 + dislike + mental + (hero.wantsToLeaveParty ? 25 : 0) +
            (hero.temperament == HeroTemperament.Rebellious ? 12 : 0) - hero.starGrade * 5 - hero.missionsCompleted;
        if (leaderRefuses && hero != leader)
        {
            HeroBond bond = HeroIdentityRules.FindBond(hero, leader == null ? null : leader.instanceId);
            risk += bond == null ? 5 : Math.Max(0, bond.affinity - bond.rivalry) / 2;
        }
        if (risk < 35) return false;
        int chance = Math.Max(4, Math.Min(68, 6 + (risk - 35) * 2));
        int seed = unchecked(save.worldSeed ^ hero.visualSeed * 7919 ^ floor * 104729 ^ save.missionsStarted * 3571);
        var random = new DeterministicRandom(seed);
        if (random.Range(0, 100) >= chance) return false;
        RegisterDemand(save, hero, team, floor, recommended, readinessGap);
        return true;
    }

    static void RegisterDemand(GameSaveData save, HeroInstance hero, IReadOnlyList<HeroInstance> team, int floor, int recommended, int readinessGap)
    {
        hero.deploymentRefusalActive = true;
        hero.deploymentRefusalFloor = floor;
        hero.deploymentRefusalCount++;
        HeroInstance rival = MostHostileRival(hero, team);
        if (hero.fatigue >= 55 || hero.stress + hero.trauma / 2 >= 75)
        {
            hero.deploymentDemandType = RestDemand;
            hero.deploymentDemandTarget = 45;
        }
        else if (rival != null && Hostility(hero, rival) >= 45)
        {
            hero.deploymentDemandType = RivalDemand;
            hero.deploymentDemandHeroId = rival.instanceId;
        }
        else if (readinessGap > 0)
        {
            hero.deploymentDemandType = TrainingDemand;
            hero.deploymentDemandTarget = hero.trainingSessions + Math.Max(1, Math.Min(3, readinessGap));
        }
        else
        {
            hero.deploymentDemandType = TrustDemand;
            hero.deploymentDemandTarget = Math.Min(100, Math.Max(40, hero.masterApproval + 8));
        }
        hero.deploymentDemandText = HeroDemandText.Full(save, hero, true);
    }

    static bool DemandSatisfied(GameSaveData save, HeroInstance hero)
    {
        if (hero == null || !hero.deploymentRefusalActive) return true;
        switch (hero.deploymentDemandType)
        {
            case RestDemand: return hero.fatigue <= 25 && hero.stress + hero.trauma / 2 <= hero.deploymentDemandTarget;
            case TrainingDemand: return hero.trainingSessions >= hero.deploymentDemandTarget;
            case TrustDemand: return hero.masterApproval >= Math.Min(100, hero.deploymentDemandTarget);
            case RivalDemand:
                return !RivalInTeam(save, hero);
            default: return false;
        }
    }

    public static bool RivalInTeam(GameSaveData save, HeroInstance hero)
    {
        var rival = HeroDemandText.Rival(save, hero);
        return rival != null && rival.isAlive && ShareTeam(save, hero.instanceId, rival.instanceId);
    }

    static bool ShareTeam(GameSaveData save, string a, string b)
    {
        if (save.partyHeroIds != null && save.partyHeroIds.Contains(a) && save.partyHeroIds.Contains(b)) return true;
        if (save.partyPresets != null) foreach (var team in save.partyPresets)
            if (team?.heroIds != null && team.heroIds.Contains(a) && team.heroIds.Contains(b)) return true;
        return false;
    }

    static void ClearRefusal(HeroInstance hero)
    {
        if (hero == null) return;
        hero.deploymentRefusalActive = false;
        hero.deploymentDemandType = null;
        hero.deploymentDemandText = null;
        hero.deploymentDemandTarget = 0;
        hero.deploymentDemandHeroId = null;
    }

    static bool LeaderCanPersuade(HeroInstance hero, HeroInstance leader)
    {
        if (hero == null || leader == null || hero == leader) return false;
        HeroBond bond = HeroIdentityRules.FindBond(hero, leader.instanceId);
        int relationship = bond == null ? 0 : bond.affinity - bond.rivalry;
        int command = HeroIdentityRules.LeadershipScore(leader, true) + hero.leaderTrust + relationship;
        return command >= 125;
    }

    static HeroInstance MostHostileRival(HeroInstance hero, IReadOnlyList<HeroInstance> team)
    {
        HeroInstance result = null;
        int score = 0;
        if (hero == null || team == null) return null;
        foreach (HeroInstance ally in team)
        {
            int candidate = Hostility(hero, ally);
            if (ally != null && ally != hero && candidate > score) { score = candidate; result = ally; }
        }
        return result;
    }

    static int Hostility(HeroInstance hero, HeroInstance ally)
    {
        HeroBond bond = HeroIdentityRules.FindBond(hero, ally == null ? null : ally.instanceId);
        return bond == null ? 0 : Math.Max(0, bond.rivalry - bond.affinity);
    }

    public static string DemandSummary(GameSaveData save, IReadOnlyList<HeroInstance> heroes)
        => HeroDemandText.Summary(save, heroes);

    static string LockedDemandSummary(GameSaveData save, PartyPresetState preset, bool source = true)
    {
        var heroes = new List<HeroInstance>();
        if (save.heroes != null) foreach (var hero in save.heroes)
            if (hero != null && hero.deploymentRefusalActive &&
                (preset.outOfControlHeroIds != null && preset.outOfControlHeroIds.Contains(hero.instanceId) ||
                 preset.heroIds != null && preset.heroIds.Contains(hero.instanceId))) heroes.Add(hero);
        string summary = HeroDemandText.Summary(save, heroes, source);
        if (!string.IsNullOrWhiteSpace(summary)) return summary;
        if (!string.IsNullOrWhiteSpace(preset.outOfControlReason)) return preset.outOfControlReason;
        return source ? GameText.GetSource("demand66.missing") : GameText.Get("demand66.missing");
    }

    static PartyPresetState Preset(GameSaveData save, int index)
    {
        if (save == null || save.partyPresets == null || index < 0 || index >= save.partyPresets.Count) return null;
        return save.partyPresets[index];
    }
}
