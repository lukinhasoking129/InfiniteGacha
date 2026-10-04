using System;
using System.Collections.Generic;

[Serializable] public sealed class ReturnState
{
    public int rulesVersion = 1;
    public long highWaterTicks;
    public int day = -1, week = -1, lastLoginDay = -1, streak;
    public int lastContractDay = -1, missionDay = -1, missionWeek = -1, missionSequence = -1;
    public bool loginClaimed;
    public int contractFloor;
    public bool missionEligible;
    public List<ReturnProgress> daily = new List<ReturnProgress>();
    public List<ReturnProgress> weekly = new List<ReturnProgress>();
    public List<ReturnProgress> events = new List<ReturnProgress>();
    public List<string> codexClaims = new List<string>();
    public bool telemetryOptIn;
    public List<LocalMetricRow> telemetry = new List<LocalMetricRow>();
}
[Serializable] public sealed class ReturnProgress { public string id; public int count; public bool claimed; }
[Serializable] public sealed class ReturnReward { public int gems, gold, materials; }
[Serializable] public sealed class ReturnTask
{
    public string id, nameKey, trigger;
    public int target, minFloor = 5;
    public ReturnReward reward;
}
[Serializable] public sealed class ArcReturnEvent
{
    public string id, nameKey, bodyKey, trigger;
    public int startFloor, endFloor, target;
    public ReturnReward reward;
}
[Serializable] public sealed class CodexMilestone
{
    public string id, category;
    public int target;
    public ReturnReward reward;
}
[Serializable] public sealed class ReturnCatalog
{
    public int schemaVersion = 1;
    public int dailyCount, weeklyCount;
    public ReturnReward[] login;
    public ReturnTask[] daily, weekly;
    public ArcReturnEvent[] events;
    public CodexMilestone[] codex;
}
[Serializable] public sealed class LocalMetricRow
{
    public string utc, kind, context;
    public int floor, value;
}
