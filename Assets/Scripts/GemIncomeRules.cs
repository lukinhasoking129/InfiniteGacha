using System;

[Serializable] public sealed class AccountFeatGemReward { public string id; public int gems; }
[Serializable] public sealed class GemIncomeDocument
{
    public int schemaVersion, dailyContractBase, dailyContractFloorDivisor, dailyContractMaxExtra, farmGemsPerCycle;
    public AccountFeatGemReward[] accountFeats;
}
public static class GemIncomeRules
{
    public static readonly GemIncomeDocument Data = ContentCatalogLoader.Load<GemIncomeDocument>("Content/v1/gem-income", 1);
    public static int Contract(int floor) => Data.dailyContractBase + Math.Min(Data.dailyContractMaxExtra, Math.Max(0, floor) / Data.dailyContractFloorDivisor);
    // Called only on a new account unlock. No retroactive grant and no per-hero farm.
    public static int FeatReward(FeatDefinition definition)
    {
        if (definition == null || definition.scope != "account") return 0;
        foreach (var r in Data.accountFeats) if (r.id == definition.id) return r.gems;
        return 0;
    }
}
