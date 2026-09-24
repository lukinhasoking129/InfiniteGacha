using System;

public static class SummonRarityRules
{
    /// <summary>Standard altar: ★1 82.3%, ★2 15%, ★3 2.7%. ★4/★5 require a special altar or condition.</summary>
    public static Rarity StandardRarity(int roll, bool forceLegendary = false, int portalLevel = 1)
    {
        if (forceLegendary) return Rarity.Legendary;
        roll -= Math.Max(0, Math.Min(9, portalLevel - 1)) * 20;
        roll = roll < 0 ? 0 : roll > 9999 ? 9999 : roll;
        if (roll < 270) return Rarity.Rare;
        if (roll < 1770) return Rarity.Uncommon;
        return Rarity.Common;
    }

    /// <summary>Advanced altar: ★2 87%, ★3 12.55%, ★4 0.4%, ★5 0.05%.</summary>
    public static Rarity AdvancedRarity(int roll, bool forceLegendary = false, int portalLevel = 1)
    {
        if (forceLegendary) return Rarity.Legendary;
        roll -= Math.Max(0, Math.Min(9, portalLevel - 1)) * 12;
        roll = roll < 0 ? 0 : roll > 9999 ? 9999 : roll;
        if (roll < 5) return Rarity.Legendary;
        if (roll < 45) return Rarity.Epic;
        if (roll < 1300) return Rarity.Rare;
        return Rarity.Uncommon;
    }

    /// <summary>Premium altar: ★2 28%, ★3 64%, ★4 7%, ★5 1%.</summary>
    public static Rarity PremiumRarity(int roll, bool forceLegendary = false, int portalLevel = 1)
    {
        if (forceLegendary) return Rarity.Legendary;
        roll -= Math.Max(0, Math.Min(9, portalLevel - 1)) * 18;
        roll = Math.Max(0, Math.Min(9999, roll));
        if (roll < 100) return Rarity.Legendary;
        if (roll < 800) return Rarity.Epic;
        if (roll < 7200) return Rarity.Rare;
        return Rarity.Uncommon;
    }
}
