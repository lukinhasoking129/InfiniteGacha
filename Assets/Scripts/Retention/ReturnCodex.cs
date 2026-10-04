using System;
using System.Collections.Generic;

/// Extends the existing collection journal, preserving discoveries even after consuming inventory.
public static class ReturnCodex
{
    public static readonly string[] Categories = { "hero", "monster", "material", "floor", "feat", "equipment" };
    public static void Observe(GameSaveData s)
    {
        if (!ReturnRules.Enabled(s)) return;
        SummonJournalRules.Upgrade(s);
        foreach (var f in s.towerFloorRecords)
            if (f != null && (f.clears > 0 || f.knownEnemyMask != 0 || f.knownConditionMask != 0))
                Mark(s, "floor:" + f.floor, "floor", GameText.GetSource("return.codex.floor", GameText.Arg("floor", f.floor)), "", f.floor);
        foreach (var d in FeatRules.All)
        {
            bool seen = FeatRules.Progress(s, null, d)?.unlocked == true;
            if (!seen) foreach (var h in s.heroes) if (h != null && FeatRules.Progress(s, h, d)?.unlocked == true) { seen = true; break; }
            if (seen) Mark(s, "feat:" + d.id, "feat", d.name, "", 0);
        }
        if (s.activeMission != null) ObserveMission(s, s.activeMission);
    }
    public static void ObserveMission(GameSaveData s, MissionRun run)
    {
        if (!ReturnRules.Enabled(s) || run == null || run.isTutorialReplay) return;
        if (!run.isDailyDungeon && !run.isDailyMission && !run.isExplorationDungeon)
            Mark(s, "floor:" + run.floor, "floor", GameText.GetSource("return.codex.floor", GameText.Arg("floor", run.floor)), run.missionMapName, run.floor);
        if (run.enemies == null) return;
        foreach (var e in run.enemies)
            if (e != null) Mark(s, "monster:" + (int)e.enemyArchetype + ":" + (int)e.enemyVariant + ":" + e.mounted,
                "monster", WorldGenerationRules.EnemyFamilyName(e.enemyArchetype) + " · " + e.enemyVariant,
                run.enemyFactionName, e.level);
    }
    static void Mark(GameSaveData s, string id, string category, string name, string origin, int rank)
    {
        if (s.collectionJournal == null) s.collectionJournal = new List<CollectionEntry>();
        if (!s.collectionJournal.Exists(e => e != null && e.id == id))
            s.collectionJournal.Add(new CollectionEntry { id = id, category = category, name = name, origin = origin, rarity = rank });
    }
    public static int Count(GameSaveData s, string category)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var e in s.collectionJournal) if (e != null && e.category == category && !e.id.StartsWith("banner:", StringComparison.Ordinal)) ids.Add(e.id);
        return ids.Count;
    }
    public static bool Claim(GameSaveData s, string id)
    {
        if (!ReturnRules.Enabled(s)) return false;
        Observe(s); var milestone = Array.Find(ReturnRules.Data.codex, m => m.id == id);
        if (milestone == null || s.returnLoop.codexClaims.Contains(id) || Count(s, milestone.category) < milestone.target || !ReturnRules.CanGrant(s, milestone.reward)) return false;
        s.returnLoop.codexClaims.Add(id); ReturnRules.Grant(s, milestone.reward); return true;
    }
}
