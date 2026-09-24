using System;

public static class BalanceCatalog
{
    static readonly BalanceCatalogDocument document = ContentCatalogLoader.Load<BalanceCatalogDocument>(
        "Content/v1/balance", 1);

    public static EconomyBalanceRecord Economy => document.economy;
    public static HeroBalanceRecord Hero => document.hero;

    public static Rarity Summon(string id, int roll, bool forceLegendary, int portalLevel)
    {
        if (forceLegendary) return Rarity.Legendary;
        SummonRarityTable table = null;
        foreach (SummonRarityTable candidate in document.summonTables)
            if (candidate.id == id) { table = candidate; break; }
        if (table == null) throw new InvalidOperationException("Tabela de invocação ausente: " + id);
        roll -= Math.Max(0, Math.Min(9, portalLevel - 1)) * table.portalShiftPerLevel;
        roll = Math.Max(0, Math.Min(table.rollMaximum - 1, roll));
        return (Rarity)Roll(table.bands, roll);
    }

    public static EquipmentRank EquipmentRankForRoll(int roll) =>
        (EquipmentRank)Roll(document.equipmentRankBands, roll);

    public static EquipmentRankModifier EquipmentModifierForRoll(int roll) =>
        (EquipmentRankModifier)Roll(document.equipmentModifierBands, roll);

    static int Roll(RarityRollBand[] bands, int roll)
    {
        foreach (RarityRollBand band in bands)
            if (roll < band.upperExclusive) return band.value;
        throw new InvalidOperationException("Rolagem fora da tabela validada: " + roll);
    }
}
