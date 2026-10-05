using System;
using System.Collections.Generic;
using UnityEngine;

public interface IDungeonClock { DateTime UtcNow { get; } }
public sealed class SystemDungeonClock : IDungeonClock
{
    readonly System.Diagnostics.Stopwatch elapsed = System.Diagnostics.Stopwatch.StartNew();
    readonly DateTime start = DateTime.UtcNow;
    public DateTime UtcNow => new DateTime(Math.Max(DateTime.UtcNow.Ticks, start.Ticks + elapsed.Elapsed.Ticks), DateTimeKind.Utc);
}
public enum ExplorationFocus { Materials, Information, Rest, Experience, InnerDungeon }
[Serializable] public sealed class DungeonRunState { public int version, rotationKey; public bool weekly; }
[Serializable] public sealed class DungeonGemBucket { public int key, paid; public bool weekly; }
[Serializable] public sealed class HeroTravelBudget { public string heroId; public int gold; }
[Serializable] public sealed class ExplorationAssignment
{
    public int sequence, milestone, region, minutes, knowledge, seed;
    public long startsTicks, endsTicks;
    public string teamName;
    public ExplorationFocus focus;
    public RankedMaterialKind requestedMaterial;
    public List<HeroTravelBudget> budgets = new List<HeroTravelBudget>();
}
[Serializable] public sealed class ExplorationHeroReport
{
    public string heroId, name, outcomeKey, equipmentName;
    public int spent, refunded, experience, gold, gems, materialCount, information, adventStones, jewels;
    public bool rare, innerDungeonCompleted;
    public RankedMaterialKind material;
}
[Serializable] public sealed class ExplorationReturnReport
{
    public int sequence, milestone, region, minutes;
    public long returnedTicks;
    public string teamName;
    public ExplorationFocus focus;
    public List<ExplorationHeroReport> heroes = new List<ExplorationHeroReport>();
}
[Serializable] public sealed class DailyFarmState
{
    public bool active;
    public int teamIndex, sequence, cycles, materialsDelivered, gemsEarned;
    public long nextTicks;
    public List<string> heroIds = new List<string>();
}
[Serializable] public sealed class DungeonAccountState
{
    public int rulesVersion, explorationSequence, farmSequence;
    public long clockHighWaterTicks;
    public List<DungeonGemBucket> gemBuckets = new List<DungeonGemBucket>();
    public List<int> informedFloors = new List<int>();
    public List<ExplorationAssignment> assignments = new List<ExplorationAssignment>();
    public List<ExplorationReturnReport> reports = new List<ExplorationReturnReport>();
    public DailyFarmState farm;
}
[Serializable] public sealed class DungeonContentDocument
{
    public int schemaVersion, dailyGemCap, weeklyGemCap, dailyClearGems, weeklyClearGems;
    public int farmMinutes, catchupHours, farmCargoPerHero, explorationMinMinutes, explorationBaseMaxMinutes, minutesPerKnownFact;
    public int farmExperiencePerHero;
    public int emptyPercent, rarePercent, innerDungeonPercent, innerFocusBonus, innerGemMin, innerGemMax, maxBudgetPerHero;
    public int[] dailyMaterials;
    public int[] rareMaterials;
}
public static class DungeonContent
{
    public static readonly DungeonContentDocument Data = ContentCatalogLoader.Load<DungeonContentDocument>("Content/v1/dungeons", 1);
    public static void Validate(DungeonContentDocument d)
    {
        if (d == null || d.schemaVersion != 1 || d.dailyGemCap < 1 || d.weeklyGemCap <= d.dailyGemCap ||
            d.dailyClearGems < 0 || d.dailyClearGems > d.dailyGemCap || d.weeklyClearGems < 0 || d.weeklyClearGems > d.weeklyGemCap ||
            d.farmMinutes < 1 || d.catchupHours < 1 || d.catchupHours > 24 || d.farmCargoPerHero < 1 || d.farmExperiencePerHero < 1 || d.farmExperiencePerHero > 5 ||
            d.explorationMinMinutes < 1 || d.explorationBaseMaxMinutes < d.explorationMinMinutes || d.explorationBaseMaxMinutes>120 || d.minutesPerKnownFact < 0 ||
            d.emptyPercent < 0 || d.rarePercent < 0 || d.emptyPercent + d.rarePercent >= 100 ||
            d.innerDungeonPercent < 0 || d.innerFocusBonus < 0 || d.innerDungeonPercent + d.innerFocusBonus > 100 ||
            d.innerGemMin < 0 || d.innerGemMax < d.innerGemMin || d.maxBudgetPerHero < 1)
            throw new InvalidOperationException("Dungeon content: invalid budgets/probabilities.");
        ValidateKinds(d.dailyMaterials); ValidateKinds(d.rareMaterials);
        for(int parity=0;parity<2;parity++)
        {
            bool common=false;for(int i=parity;i<d.dailyMaterials.Length;i+=2)
                common|=(int)RankedMaterialRules.FixedRank((RankedMaterialKind)d.dailyMaterials[i])<=1;
            if(!common)throw new InvalidOperationException("Dungeon content: each parity bank needs an early common material.");
        }
    }
    static void ValidateKinds(int[] kinds)
    {
        if (kinds == null || kinds.Length == 0) throw new InvalidOperationException("Dungeon content: empty material bank.");
        var seen = new HashSet<int>();
        foreach (int k in kinds) if (!seen.Add(k) || !Enum.IsDefined(typeof(RankedMaterialKind), k) || k >= 16)
            throw new InvalidOperationException("Dungeon content: orphan, duplicate or progression-only material.");
    }
}
public static class DungeonText
{
    public static string Get(string id) => GameText.Get("dungeon61." + id);
    public static string Source(string id, params TextArgument[] args) => GameText.GetSource("dungeon61." + id, args);
    public static string Format(string id, params TextArgument[] args) => GameText.Get("dungeon61." + id, args);
}
