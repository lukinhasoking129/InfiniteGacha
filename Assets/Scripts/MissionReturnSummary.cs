using System;
using System.Collections.Generic;

/// Presentation receipt only: currency and development have already been settled.
[Serializable]
public sealed class MissionReturnSummary
{
    public int version = 1, floor, gold, gems, materials, supplies, essence, seals, cores, refundedGold;
    public string activityKey;
    public bool victory;
    public List<MissionRewardEntry> loot = new List<MissionRewardEntry>();
    public List<MissionHeroChange> heroes = new List<MissionHeroChange>();
}

[Serializable]
public sealed class MissionRewardEntry
{
    public string itemName;
    public bool equipment;
    public RankedMaterialKind materialKind;
    public int quantity;
}

[Serializable]
public sealed class MissionHeroChange
{
    public string heroId, heroName;
    public int oldLevel, newLevel;
    public bool died;
    public bool conditionCaptured;
    public int oldHealth,newHealth,oldFatigue,newFatigue,oldStress,newStress,oldTrauma,newTrauma;
    public InjuryType oldInjury,newInjury;
    public MentalState oldMental,newMental;
    public List<MissionSkillChange> skills = new List<MissionSkillChange>();
}

[Serializable]
public sealed class MissionSkillChange
{
    public string name, description;
    public int oldLevel, newLevel;
    public bool combined;
}

/// Read-only snapshots/diffs; never normalizes heroes, rolls RNG or grants loot.
public static class MissionReturnSummaryRules
{
    public sealed class Snapshot
    {
        internal int gold, gems, materials, supplies, essence, seals, cores;
        internal readonly Dictionary<RankedMaterialKind, int> materialCounts = new Dictionary<RankedMaterialKind, int>();
        internal readonly HashSet<string> equipmentIds = new HashSet<string>(StringComparer.Ordinal);
        internal readonly Dictionary<string, HeroBefore> heroes = new Dictionary<string, HeroBefore>(StringComparer.Ordinal);
    }
    internal sealed class HeroBefore
    {
        internal int level;
        internal bool alive;
        internal int health,fatigue,stress,trauma;
        internal InjuryType injury;
        internal MentalState mental;
        internal readonly Dictionary<string, int> skills = new Dictionary<string, int>(StringComparer.Ordinal);
    }
    public static Snapshot Capture(GameSaveData save, IEnumerable<string> participants)
    {
        var before = new Snapshot { gold = save.gold, gems = save.gems, materials = save.nexusMaterials,
            supplies = save.trainingSupplies, essence = save.heroEssence, seals = save.transcendenceSeals, cores = save.apexCores };
        if (save.rankedMaterials != null) foreach (var item in save.rankedMaterials)
            if (item != null) before.materialCounts[item.kind] = Count(before.materialCounts, item.kind) + item.quantity;
        if (save.equipmentInventory != null) foreach (var item in save.equipmentInventory)
            if (item != null && item.instanceId != null) before.equipmentIds.Add(item.instanceId);
        if (participants != null) foreach (string id in participants)
        {
            if (id == null || before.heroes.ContainsKey(id)) continue;
            var hero = save.heroes.Find(h => h != null && h.instanceId == id);
            if (hero == null) continue;
            var old = new HeroBefore { level = hero.level, alive = hero.isAlive,health=hero.currentHealth,fatigue=hero.fatigue,stress=hero.stress,trauma=hero.trauma,injury=hero.injuryType,mental=hero.mentalState };
            if (hero.abilities != null) foreach (var skill in hero.abilities)
                if (skill != null) old.skills[SkillKey(skill)] = Math.Max(skill.level, SkillLevel(old.skills, SkillKey(skill)));
            before.heroes.Add(id, old);
        }
        return before;
    }
    public static Snapshot Capture(GameSaveData save, MissionRun run)
    {
        var ids = new List<string>();
        foreach (var unit in run.heroes) if (unit != null) ids.Add(unit.id);
        return Capture(save, ids);
    }
    public static MissionReturnSummary Complete(GameSaveData save, Snapshot before, string activityKey, int floor, bool victory)
    {
        var receipt = new MissionReturnSummary { activityKey = activityKey, floor = floor, victory = victory,
            gold = Math.Max(0, save.gold - before.gold), gems = Math.Max(0, save.gems - before.gems),
            materials = Math.Max(0, save.nexusMaterials - before.materials), supplies = Math.Max(0, save.trainingSupplies - before.supplies),
            essence = Math.Max(0, save.heroEssence - before.essence), seals = Math.Max(0, save.transcendenceSeals - before.seals),
            cores = Math.Max(0, save.apexCores - before.cores) };
        var totals = new Dictionary<RankedMaterialKind, int>();
        if (save.rankedMaterials != null) foreach (var item in save.rankedMaterials)
            if (item != null) totals[item.kind] = Count(totals, item.kind) + item.quantity;
        foreach (var pair in totals)
        {
            int delta = pair.Value - Count(before.materialCounts, pair.Key);
            if (delta > 0) receipt.loot.Add(new MissionRewardEntry { materialKind = pair.Key, quantity = delta });
        }
        if (save.equipmentInventory != null) foreach (var item in save.equipmentInventory)
            if (item != null && item.instanceId != null && !before.equipmentIds.Contains(item.instanceId))
                receipt.loot.Add(new MissionRewardEntry { equipment = true, itemName = item.displayName, quantity = 1 });
        foreach (var pair in before.heroes)
        {
            var hero = save.heroes.Find(h => h != null && h.instanceId == pair.Key);
            if (hero == null) continue;
            var change = new MissionHeroChange { heroId = pair.Key, heroName = hero.displayName,
                oldLevel = pair.Value.level, newLevel = hero.level, died = pair.Value.alive && !hero.isAlive,
                conditionCaptured=true,oldHealth=pair.Value.health,newHealth=hero.currentHealth,oldFatigue=pair.Value.fatigue,newFatigue=hero.fatigue,
                oldStress=pair.Value.stress,newStress=hero.stress,oldTrauma=pair.Value.trauma,newTrauma=hero.trauma,oldInjury=pair.Value.injury,newInjury=hero.injuryType,oldMental=pair.Value.mental,newMental=hero.mentalState };
            var seen = new HashSet<string>(StringComparer.Ordinal);
            if (hero.abilities != null) foreach (var skill in hero.abilities)
            {
                if (skill == null || !seen.Add(SkillKey(skill))) continue;
                int oldLevel = SkillLevel(pair.Value.skills, SkillKey(skill));
                if (skill.level > oldLevel) change.skills.Add(new MissionSkillChange { name = skill.displayName,
                    description = skill.description, oldLevel = oldLevel, newLevel = skill.level,combined=oldLevel==0&&skill.fusionDepth>0 });
            }
            bool importantCondition=change.newHealth<change.oldHealth||change.oldInjury!=change.newInjury||change.newTrauma>change.oldTrauma||
                change.oldFatigue<80&&change.newFatigue>=80||change.oldMental!=change.newMental;
            if (change.died || change.newLevel > change.oldLevel || change.skills.Count > 0 || importantCondition) receipt.heroes.Add(change);
        }
        if (save.missionReturnSummaries == null) save.missionReturnSummaries = new List<MissionReturnSummary>();
        save.missionReturnSummaries.Add(receipt);
        return receipt;
    }
    public static string Activity(MissionRun run) => run.isTutorial ? "prologue" : run.isExplorationDungeon ? "exploration" :
        run.isDailyDungeon ? run.dungeon?.weekly == true ? "weekly" : "daily" : run.isDailyMission ? "contract" : "tower";
    public static MissionReturnSummary Pending(GameSaveData save) => save?.missionReturnSummaries?.Find(r => r != null && r.version == 1);
    public static bool Acknowledge(GameSaveData save, MissionReturnSummary receipt) =>
        receipt != null && save?.missionReturnSummaries != null && save.missionReturnSummaries.Remove(receipt);
    // Development may reorder/reissue skill ids during a fusion: semantic names
    // identify the persisted technique, so unchanged skills are not announced again.
    static string SkillKey(HeroSkillInstance skill) => !string.IsNullOrEmpty(skill.displayName) ? skill.displayName : skill.skillId ?? "";
    static int SkillLevel(Dictionary<string, int> skills, string key) => skills.TryGetValue(key, out int n) ? n : 0;
    static int Count(Dictionary<RankedMaterialKind, int> counts, RankedMaterialKind key) => counts.TryGetValue(key, out int n) ? n : 0;
}
