using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[Serializable]
public sealed class TowerPresentationPreferences
{
    public int version = 1;
    public bool cards = true, showDossier, showConditions = true, descending, detailedResult;
    public static TowerPresentationPreferences Read(GameSaveData save)
    {
        var source = save?.towerPresentation;
        return source == null || source.version != 1 ? new TowerPresentationPreferences() :
            JsonUtility.FromJson<TowerPresentationPreferences>(JsonUtility.ToJson(source));
    }
}

public enum TowerFloorVisibility { Cleared, Next, Locked }

/// Presentation only. In particular Record/PreEntryIntel/Ensure never receive the live save.
public static class TowerPresentationProjection
{
    // Same injected clock/high-water semantics as the domain, without committing
    // the high-water mark while rendering a countdown. The lifecycle owns Tick.
    public static long DungeonNow(GameSaveData save) => Math.Max(DungeonActivityRules.Clock.UtcNow.ToUniversalTime().Ticks,
        DungeonActivityRules.Enabled(save)?save.dungeons.clockHighWaterTicks:0);
    public static int DungeonRotation(GameSaveData save,bool weekly) => weekly?
        DungeonActivityRules.Week(DungeonNow(save)):DungeonActivityRules.Day(DungeonNow(save));
    public static GameSaveData Detached(GameSaveData save) => save == null ? null :
        JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save));
    public static TowerFloorVisibility Visibility(GameSaveData save, int floor) => floor <= (save?.highestTowerFloor ?? 0) ?
        TowerFloorVisibility.Cleared : floor == Math.Min(TowerRules.MaxFloor, (save?.highestTowerFloor ?? 0) + 1) ? TowerFloorVisibility.Next : TowerFloorVisibility.Locked;
    public static int NextSpecial(GameSaveData save)
    {
        for (int floor = Math.Max(1, (save?.highestTowerFloor ?? 0) + 1); floor <= TowerRules.MaxFloor; floor++)
            if (TowerRules.IsSpecialMissionFloor(save, floor)) return floor;
        return 0;
    }
    public static void FillFloors(List<int> output, GameSaveData save, int decade, int filter, bool descending)
    {
        output.Clear(); int start = Math.Max(0, Math.Min(9, decade)) * 10 + 1;
        for (int floor = start; floor < start + 10; floor++)
        {
            var visibility = Visibility(save, floor);
            if (filter == 1 && visibility != TowerFloorVisibility.Cleared || filter == 2 && visibility != TowerFloorVisibility.Next ||
                filter == 3 && !TowerRules.IsSpecialMissionFloor(save, floor)) continue;
            output.Add(floor);
        }
        if (descending) output.Reverse();
    }
    public static string Dossier(GameSaveData save, int floor)
    {
        if (Visibility(save, floor) == TowerFloorVisibility.Locked) return TowerMissionView.T("unknown");
        var copy = Detached(save); copy.activeMission = null; copy.selectedTowerFloor = floor;
        return GameText.LocalizeLiteral(TowerRules.PreEntryIntel(copy, floor));
    }
    public static string Rewards(GameSaveData save, int floor)
    {
        if (Visibility(save, floor) == TowerFloorVisibility.Locked) return TowerMissionView.T("unknownRewards");
        var copy = Detached(save); copy.selectedTowerFloor = floor;
        // The reward service uses activeMission.isSpecialMission. A descriptor is
        // sufficient; do NOT simulate a future mission or roll an encounter here.
        copy.activeMission = new MissionRun { floor = floor, isSpecialMission = TowerRules.IsSpecialMissionFloor(copy, floor) };
        return TowerMissionView.T("rewards", GameText.Arg("gold", CampaignRules.GoldReward(copy)),
            GameText.Arg("gems", CampaignRules.GemReward(copy)), GameText.Arg("supplies", CampaignRules.SupplyReward(copy)));
    }
    public static List<HeroInstance> Members(GameSaveData save, int team)
    {
        var result = new List<HeroInstance>();
        var ids = team == save?.activePartyIndex ? save.partyHeroIds :
            save?.partyPresets != null && team >= 0 && team < save.partyPresets.Count ? save.partyPresets[team]?.heroIds : null;
        PreparationTeamRoster.Fill(result, save?.heroes, ids); return result;
    }
    public static int[] RequiredTeams(GameSaveData save, int floor) => floor == 20 && TowerChallengeRules.Enabled(save) ?
        new[] { save.activePartyIndex, save.specialMissionSecondaryPartyIndex, save.specialMissionThirdPartyIndex } :
        TowerRules.RequiresTwoTeams(floor) ? new[] { save.activePartyIndex, save.specialMissionSecondaryPartyIndex } : new[] { save.activePartyIndex };
    public static string EntryBlock(GameSaveData save, int floor)
    {
        if (save == null) return TowerMissionView.T("missingSave");
        if (save.activeMission != null) return ""; // resume/result/choice are owned by the controller
        var copy = Detached(save);
        if (!copy.tutorialCompleted)
        {
            var stage = TutorialRules.Stage(copy);
            bool ready = stage == TutorialStage.FirstTowerFloor ? Members(copy, copy.activePartyIndex).Count >= 2 :
                (stage == TutorialStage.BurningVillage || stage == TutorialStage.VillageCombat) && TutorialRules.Hero(copy) != null;
            return ready ? "" : GameText.LocalizeLiteral(TutorialRules.Guidance(copy));
        }
        if (Visibility(copy, floor) == TowerFloorVisibility.Locked) return TowerMissionView.T("previousRequired", GameText.Arg("floor", floor - 1));
        if (!DemoBuildRules.AllowsFloor(floor, DemoBuildRules.Enabled)) return GameText.Get("ftue.demo.limit");
        int required = TowerRules.RequiredCoreLevel(floor);
        if (NexusBaseRules.CoreLevel(copy) < required) return GameText.Get("access84.plaza", GameText.Arg("level", required));
        if (!TowerChallengeRules.CanReplay(copy, floor)) return GameText.Get("tower58.stoneRequired");
        int[] teams = RequiredTeams(copy, floor); var unique = new HashSet<int>(); var heroes = new HashSet<string>();
        foreach (int index in teams)
        {
            if (index < 0 || index >= PartyManager.TeamCount || !unique.Add(index)) return TowerMissionView.T("distinctTeams");
            if (DungeonActivityRules.TeamReserved(copy, index)) return DungeonText.Get("reserved");
            var members = Members(copy, index);
            var configured = index == copy.activePartyIndex ? copy.partyHeroIds : copy.partyPresets != null && index < copy.partyPresets.Count ? copy.partyPresets[index]?.heroIds : null;
            if (configured == null || members.Count != configured.Count || members.Count > PartySelection.Capacity)
                return TowerMissionView.T("invalidRoster",GameText.Arg("team",TeamPreparationProjection.TeamName(copy,index)));
            if (members.Count == 0 || teams.Length > 1 && members.Count != PartySelection.Capacity)
                return TowerMissionView.T("teamRequired", GameText.Arg("team", TeamPreparationProjection.TeamName(copy, index)),
                    GameText.Arg("count", teams.Length > 1 ? PartySelection.Capacity : 1));
            foreach (var h in members)
                if (h.currentHealth <= 0 || h.fatigue >= 80 || !heroes.Add(h.instanceId))
                    return TowerMissionView.T("unavailableHero", GameText.Arg("hero", h.displayName));
        }
        // Refusal is never rerolled by consultation. The admission command has the final say.
        return "";
    }
    public static string EntryStamp(GameSaveData save, int floor)
    {
        if (save == null) return "";
        var copy = Detached(save); var stamp = new StringBuilder();
        stamp.Append(floor).Append('|').Append(copy.worldSeed).Append('|').Append(copy.highestTowerFloor).Append('|')
            .Append(copy.activePartyIndex).Append('|').Append(copy.specialMissionSecondaryPartyIndex).Append('|')
            .Append(copy.specialMissionThirdPartyIndex).Append('|').Append(copy.tutorialCompleted).Append('|')
            .Append(NexusBaseRules.CoreLevel(copy)).Append('|').Append(copy.towerChallenges?.regenerationStones ?? 0)
            .Append('|').Append(copy.activeMission == null).Append('|').Append(TutorialRules.Stage(copy));
        foreach (int index in RequiredTeams(copy, floor))
        {
            if(index<0||index>=PartyManager.TeamCount){stamp.Append('|').Append(index);continue;}
            stamp.Append('|').Append(DungeonActivityRules.TeamReserved(copy, index));
            foreach (var h in Members(copy, index)) stamp.Append('|').Append(JsonUtility.ToJson(h));
        }
        return stamp.ToString();
    }
    public static string ReplayEvidence(MissionReplayRecord record)
    {
        if (!ReadableReplay(record)) return TowerMissionView.T("replayUnreadable");
        if (!record.completed) return TowerMissionView.T("replayPartial");
        if (record.integrityVersion == 0) return GameText.Get("replay90.LegacyUnverifiable");
        // Snapshot consistency is NOT a successful replay of all commands.
        return TowerMissionView.T(ReplayIntegrityRules.RecordedSnapshotValid(record) ? "snapshotConsistent" : "snapshotInvalid");
    }
    public static bool ReadableReplay(MissionReplayRecord record)
    {
        if(record==null||string.IsNullOrEmpty(record.initialRunJson))return false;
        try{var run=JsonUtility.FromJson<MissionRun>(record.initialRunJson);return run?.heroes!=null&&run.heroes.Count>0;}
        catch{return false;}
    }
}
