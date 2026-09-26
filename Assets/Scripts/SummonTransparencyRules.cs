using System;

public static class SummonTransparencyRules
{
    public static int[] RarityCounts(SummonTier tier, int portalLevel, bool guaranteed = false)
    {
        var counts = new int[5];
        for (int roll = 0; roll < 10000; roll++)
        {
            Rarity rarity = tier == SummonTier.Standard ? SummonRarityRules.StandardRarity(roll, false, portalLevel) :
                tier == SummonTier.Advanced ? SummonRarityRules.AdvancedRarity(roll, guaranteed, portalLevel) :
                SummonRarityRules.PremiumRarity(roll, guaranteed, portalLevel);
            counts[(int)rarity]++;
        }
        return counts;
    }
    public static bool NextIsGuaranteed(GachaSystem gacha, SummonTier tier) => tier != SummonTier.Standard &&
        gacha.advancedPityThreshold > 0 && gacha.AdvancedPullsSinceLastLegendary + 1 >= gacha.advancedPityThreshold;
    public static int PortalLevel(GameSaveData save)
    {
        NexusBuildingState altar = NexusBaseRules.FindFirst(save, NexusBuildingType.Altar);
        return altar == null ? 0 : Math.Max(1, altar.level);
    }
}
