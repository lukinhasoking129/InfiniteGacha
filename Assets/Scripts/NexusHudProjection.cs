using System;
using System.Collections.Generic;

[Serializable]
public sealed class NexusHudPreferences
{
    public int schemaVersion = 1;
    public bool expanded, showObjectives = true, showActivities, labelsAll, dockLeft;
    public int[] shortcuts = { 0, 1, 3, 4, 7, 2, 5, 6 };
    public static NexusHudPreferences Read(GameSaveData save)
    {
        var source = save?.nexusHudPreferences;
        var copy = new NexusHudPreferences();
        if (source == null) return copy;
        copy.expanded = source.expanded; copy.showObjectives = source.showObjectives;
        copy.showActivities = source.showActivities; copy.labelsAll = source.labelsAll; copy.dockLeft = source.dockLeft;
        var order = new List<int>(8);
        if (source.shortcuts != null) foreach (int id in source.shortcuts) if (id >= 0 && id < 8 && !order.Contains(id)) order.Add(id);
        for (int id = 0; id < 8; id++) if (!order.Contains(id)) order.Add(id);
        copy.shortcuts = order.ToArray(); return copy;
    }
}

public readonly struct NexusHudActivity
{
    public readonly string title, body, buildingId;
    public NexusHudActivity(string title, string body, string buildingId = null) { this.title = title; this.body = body; this.buildingId = buildingId; }
}

/// Read-only projection. Never calls Ensure/Accrue/Refresh or installs gameplay state.
public static class NexusHudProjection
{
    public static string T(string id, params TextArgument[] args) => GameText.Get("base96." + id, args);
    public static string Identity(GameSaveData s)
    {
        // The legacy DisplayName lazily initializes missing names. Projection must not.
        var names = s;
        if (s != null && NexusNamingRules.IsRevealed(s) && string.IsNullOrWhiteSpace(s.waitingRoomName))
            names = new GameSaveData { highestTowerFloor = s.highestTowerFloor, worldSeed = s.worldSeed };
        return GameText.LocalizeLiteral(NexusNamingRules.DisplayName(names));
    }
    public static string Progress(GameSaveData s) => T("progress", GameText.Arg("plaza", NexusBaseRules.CoreLevel(s)),
        GameText.Arg("account", s.settlement?.accountLevel ?? 1), GameText.Arg("floor", s.highestTowerFloor));
    public static string NextChallenge(GameSaveData s)
    {
        int floor=NextSpecialFloor(s);
        return floor > TowerRules.MaxFloor ? GameText.Get("return.goal.complete") : T("nextChallenge", GameText.Arg("floor", floor));
    }
    public static int NextSpecialFloor(GameSaveData s)
    {
        int floor = s.highestTowerFloor + 1;
        while (floor <= TowerRules.MaxFloor && !TowerRules.IsSpecialMissionFloor(s, floor)) floor++;
        return floor;
    }
    public static string Building(GameSaveData s, NexusBuildingState b)
    {
        if (b == null) return "";
        var d = NexusBuildingCatalog.Get(b);
        string value = GameText.LocalizeLiteral(d?.function ?? d?.description ?? "");
        value += "\n" + T("buildingLevel", GameText.Arg("level", b.level));
        if (b.storedGold >= 1 || b.storedMaterials >= 1) value += "\n" + T("stored", GameText.Arg("gold", (int)b.storedGold), GameText.Arg("materials", (int)b.storedMaterials));
        if (b.type == NexusBuildingType.NexusCore) value += "\n" + Progress(s);
        else if (b.level < (d?.maxLevel ?? 10)) value += "\n" + T("upgradeCost", GameText.Arg("materials", NexusBaseRules.UpgradeCost(b)), GameText.Arg("gems", NexusBaseRules.UpgradeGemCost(b)));
        return value;
    }
    public static string Resident(GameSaveData s, HeroInstance h, string activity)
    {
        if (h == null || !h.isAlive) return "";
        int team = HeroRosterProjection.TeamIndex(s, h.instanceId);
        string value = h.Stars + " · " + T("level", GameText.Arg("level", h.level)) + "\n" + GameText.LocalizeLiteral(HeroClassRules.DisplayClass(h));
        value += "\n" + (team < 0 ? T("freeHero") : T("team", GameText.Arg("team", team + 1), GameText.Arg("name", s.partyPresets[team].name))) + " · " + GameText.LocalizeLiteral(HeroIdentityRules.SquadDutyName(h.squadDuty));
        if (!string.IsNullOrEmpty(activity)) value += "\n" + GameText.LocalizeLiteral(activity);
        if (h.injuryDays > 0) value += "\n" + GameText.LocalizeLiteral(NexusRules.InjuryName(h.injuryType));
        if (h.mentalState != MentalState.Stable) value += "\n" + GameText.LocalizeLiteral(MentalStateRules.StateName(h.mentalState));
        string demand = h.deploymentRefusalActive ? HeroDemandText.Full(s, h) : "";
        if (!string.IsNullOrEmpty(demand)) value += "\n" + GameText.LocalizeLiteral(demand);
        return value;
    }
    public static void Activities(GameSaveData s, long ticks, List<NexusHudActivity> rows)
    {
        rows.Clear(); if (s == null) return;
        if (s.nexusTrainingHeroIds?.Count > 0) rows.Add(new NexusHudActivity(T("training"), T("assigned", GameText.Arg("count", s.nexusTrainingHeroIds.Count)), NexusBaseRules.FindFirst(s, NexusBuildingType.TrainingGround)?.instanceId));
        if (s.progression?.physicalSessions != null) foreach (var job in s.progression.physicalSessions)
        {
            var hero = s.heroes.Find(h => h != null && h.instanceId == job.heroId);
            rows.Add(new NexusHudActivity(T("physical"), (hero?.displayName ?? "—") + " · " + Remaining(job.endsTicks, ticks), NexusBaseRules.FindFirst(s, NexusBuildingType.TrainingGround)?.instanceId));
        }
        if (s.dungeons?.farm?.active == true) rows.Add(new NexusHudActivity(T("farm"), T("farmStatus", GameText.Arg("team", s.dungeons.farm.teamIndex + 1), GameText.Arg("cycles", s.dungeons.farm.cycles)) + " · " + Remaining(s.dungeons.farm.nextTicks, ticks)));
        if (s.dungeons?.assignments != null) foreach (var job in s.dungeons.assignments) rows.Add(new NexusHudActivity(T("exploration"), job.teamName + " · " + Remaining(job.endsTicks, ticks)));
        foreach (var b in s.nexusBuildings)
        {
            if (b == null) continue;
            if (b.storedGold >= 1 || b.storedMaterials >= 1) rows.Add(new NexusHudActivity(GameText.LocalizeLiteral(NexusBaseRules.DisplayName(b)), T("stored", GameText.Arg("gold", (int)b.storedGold), GameText.Arg("materials", (int)b.storedMaterials)), b.instanceId));
        }
        // Research is point-based, not a timer. Never invents a running job.
        int points = s.heroReactionResearchPoints + s.facilityPerformanceResearchPoints + s.dungeonDepthResearchPoints;
        if (points > 0) rows.Add(new NexusHudActivity(T("research"), T("researchPoints", GameText.Arg("count", points)), NexusBaseRules.FindFirst(s, NexusBuildingType.MagicResearchLaboratory)?.instanceId));
    }
    public static string Remaining(long end, long now) => end <= now ? T("ready") : T("remaining", GameText.Arg("minutes", Math.Max(1, (end - now + TimeSpan.TicksPerMinute - 1) / TimeSpan.TicksPerMinute)));
}
