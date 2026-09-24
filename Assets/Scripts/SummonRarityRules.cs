using System;

public static class SummonRarityRules
{
    /// <summary>Standard altar: ★1 82.3%, ★2 15%, ★3 2.7%. ★4/★5 require a special altar or condition.</summary>
    public static Rarity StandardRarity(int roll, bool forceLegendary = false, int portalLevel = 1)
    {
        return BalanceCatalog.Summon("standard", roll, forceLegendary, portalLevel);
    }

    /// <summary>Advanced altar: ★2 87%, ★3 12.55%, ★4 0.4%, ★5 0.05%.</summary>
    public static Rarity AdvancedRarity(int roll, bool forceLegendary = false, int portalLevel = 1)
    {
        return BalanceCatalog.Summon("advanced", roll, forceLegendary, portalLevel);
    }

    /// <summary>Premium altar: ★2 28%, ★3 64%, ★4 7%, ★5 1%.</summary>
    public static Rarity PremiumRarity(int roll, bool forceLegendary = false, int portalLevel = 1)
    {
        return BalanceCatalog.Summon("premium", roll, forceLegendary, portalLevel);
    }
}
