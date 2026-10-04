using System;
using System.Collections.Generic;
using UnityEngine;

/// Explicit account transactions. Never a GameEventBus subscriber, never campaign RNG.
public static class ReturnRules
{
    static ReturnCatalog data;
    public static ReturnCatalog Data => data ?? (data = JsonUtility.FromJson<ReturnCatalog>(Resources.Load<TextAsset>("Content/v1/return-loop").text));
    public static bool Enabled(GameSaveData s) => s?.returnLoop != null && s.returnLoop.rulesVersion == 1;
    public static bool Unlocked(GameSaveData s) => Enabled(s) && s.tutorialCompleted && !FtueRules.Active(s) && s.highestTowerFloor >= 5;
    public static void Install(GameSaveData s, IDungeonClock clock)
    {
        if (s == null || s.returnLoop != null && s.returnLoop.rulesVersion != 0) return;
        s.returnLoop = new ReturnState();
        // A previously completed campaign-day contract is conservatively held for migration day.
        if (s.dailyMissionCompletedDay >= s.campaignDay) s.returnLoop.lastContractDay = DungeonActivityRules.Day(clock.UtcNow.ToUniversalTime().Ticks);
        Refresh(s, clock); ReturnCodex.Observe(s);
    }
    public static long Now(GameSaveData s, IDungeonClock clock)
    {
        long ticks = clock.UtcNow.ToUniversalTime().Ticks;
        if (!Enabled(s)) return ticks;
        s.returnLoop.highWaterTicks = Math.Max(ticks, Math.Max(s.returnLoop.highWaterTicks, s.dungeons?.clockHighWaterTicks ?? 0));
        return s.returnLoop.highWaterTicks;
    }
    public static bool Refresh(GameSaveData s, IDungeonClock clock)
    {
        if (!Enabled(s)) return false;
        var r = s.returnLoop;
        long now = Now(s, clock); int day = DungeonActivityRules.Day(now), week = DungeonActivityRules.Week(now);
        bool changed = false;
        if (r.day != day) { r.day = day; r.loginClaimed = false; r.daily.Clear(); r.contractFloor = 0; changed = true; }
        if (r.week != week) { r.week = week; r.weekly.Clear(); changed = true; }
        if (!Unlocked(s)) return changed;
        if (r.contractFloor == 0) { r.contractFloor = Math.Min(s.highestTowerFloor, 5 + day % Math.Max(1, s.highestTowerFloor - 4)); changed = true; }
        if (r.daily.Count == 0) { Select(s, Data.daily, Data.dailyCount, day, r.daily); changed = true; }
        if (r.weekly.Count == 0) { Select(s, Data.weekly, Data.weeklyCount, week ^ 0x076, r.weekly); changed = true; }
        return changed;
    }
    static void Select(GameSaveData s, ReturnTask[] bank, int count, int date, List<ReturnProgress> result)
    {
        var available = new List<ReturnTask>();
        foreach (var task in bank) if (s.highestTowerFloor >= task.minFloor) available.Add(task);
        var random = new DeterministicRandom(unchecked(s.worldSeed ^ date * 982451653 ^ 0x076A11));
        while (available.Count > 0 && result.Count < count)
        { int i = random.Range(0, available.Count); result.Add(new ReturnProgress { id = available[i].id }); available.RemoveAt(i); }
    }
    public static ReturnTask Task(string id, bool weekly)
    { foreach (var t in weekly ? Data.weekly : Data.daily) if (t.id == id) return t; return null; }
    public static bool ClaimLogin(GameSaveData s, IDungeonClock clock)
    {
        Refresh(s, clock); if (!Unlocked(s) || s.returnLoop.loginClaimed) return false;
        var r = s.returnLoop;
        if (r.lastLoginDay == r.day) return false;
        int next = r.lastLoginDay == r.day - 1 ? r.streak + 1 : 1;
        if (!CanGrant(s, Data.login[(next - 1) % Data.login.Length])) return false;
        r.streak = next;
        r.lastLoginDay = r.day; r.loginClaimed = true;
        Grant(s, Data.login[(r.streak - 1) % Data.login.Length]); return true;
    }
    public static bool ClaimTask(GameSaveData s, string id, bool weekly, IDungeonClock clock)
    {
        Refresh(s, clock); if (!Unlocked(s)) return false;
        var progress = (weekly ? s.returnLoop.weekly : s.returnLoop.daily).Find(p => p.id == id);
        var task = Task(id, weekly);
        if (progress == null || task == null || progress.claimed || progress.count < task.target || !CanGrant(s, task.reward)) return false;
        progress.claimed = true; Grant(s, task.reward); return true;
    }
    public static bool EventActive(GameSaveData s, ArcReturnEvent e) => Unlocked(s) && s.highestTowerFloor >= e.startFloor && s.highestTowerFloor <= e.endFloor;
    public static bool ClaimEvent(GameSaveData s, string id)
    {
        if (!Enabled(s)) return false;
        var e = Array.Find(Data.events, x => x.id == id); var p = s.returnLoop.events.Find(x => x.id == id);
        if (e == null || p == null || p.claimed || p.count < e.target || !CanGrant(s, e.reward)) return false;
        p.claimed = true; Grant(s, e.reward); return true;
    }
    public static void BeginMission(GameSaveData s, IDungeonClock clock)
    {
        if (!Enabled(s) || s.activeMission == null) return;
        Refresh(s, clock);
        s.returnLoop.missionDay = s.returnLoop.day; s.returnLoop.missionWeek = s.returnLoop.week;
        s.returnLoop.missionSequence = s.missionsStarted;
        s.returnLoop.missionEligible = Unlocked(s);
        ReturnCodex.ObserveMission(s, s.activeMission);
    }
    public static void SettleMission(GameSaveData s, MissionRun run, bool won, IDungeonClock clock)
    {
        if (!Enabled(s) || run == null || run.settled || !ReferenceEquals(s.activeMission, run)) return;
        var r = s.returnLoop;
        ReturnCodex.ObserveMission(s, run); Refresh(s, clock);
        if (r.missionSequence != s.missionsStarted)
        { if (won && run.isDailyMission) r.lastContractDay = r.day; return; } // Legacy in-flight contracts cannot mint a second UTC entitlement.
        r.missionSequence = -1; // Idempotent, before any payment/counter.
        if (won && run.isDailyMission) r.lastContractDay = Math.Max(r.lastContractDay, r.missionDay);
        if (!won || !r.missionEligible || !Unlocked(s) || run.isTutorial || run.isTutorialReplay || run.isTutorialFirstFloor || run.isExplorationDungeon) return;
        string trigger = run.isDailyMission ? "contract" : run.isDailyDungeon ? "gather" : "tower";
        if (r.missionDay == r.day) Advance(r.daily, Data.daily, trigger);
        if (r.missionWeek == r.week) Advance(r.weekly, Data.weekly, trigger);
        foreach (var e in Data.events)
            if (EventActive(s, e) && e.trigger == trigger && run.floor >= e.startFloor && run.floor <= e.endFloor)
            {
                var p = r.events.Find(x => x.id == e.id);
                if (p == null) { p = new ReturnProgress { id = e.id }; r.events.Add(p); }
                p.count = Math.Min(e.target, p.count + 1);
            }
    }
    static void Advance(List<ReturnProgress> list, ReturnTask[] bank, string trigger)
    { foreach (var p in list) { var t = Array.Find(bank, x => x.id == p.id); if (t != null && t.trigger == trigger) p.count = Math.Min(t.target, p.count + 1); } }
    public static void Grant(GameSaveData s, ReturnReward reward)
    {
        if (reward == null) return;
        s.gems += reward.gems;
        s.gold += Math.Min(reward.gold, Math.Max(0, NexusEconomyRules.GoldCapacity(s) - s.gold));
        s.nexusMaterials += Math.Min(reward.materials, Math.Max(0, NexusEconomyRules.MaterialsCapacity(s) - s.nexusMaterials));
    }
    public static bool CanGrant(GameSaveData s, ReturnReward reward) => reward != null &&
        NexusEconomyRules.GoldCapacity(s) - s.gold >= reward.gold && NexusEconomyRules.MaterialsCapacity(s) - s.nexusMaterials >= reward.materials;
    public static void Normalize(GameSaveData s)
    {
        if (!Enabled(s)) return;
        var r = s.returnLoop;
        if (r.daily == null) r.daily = new List<ReturnProgress>();
        if (r.weekly == null) r.weekly = new List<ReturnProgress>();
        if (r.events == null) r.events = new List<ReturnProgress>();
        if (r.codexClaims == null) r.codexClaims = new List<string>();
        if (r.telemetry == null) r.telemetry = new List<LocalMetricRow>();
        r.daily.RemoveAll(p => p == null); r.weekly.RemoveAll(p => p == null); r.events.RemoveAll(p => p == null);
        r.telemetry.RemoveAll(p => p == null);
        while (r.telemetry.Count > LocalReturnTelemetry.Limit) r.telemetry.RemoveAt(0);
    }
}
