using System;
using System.Collections.Generic;

public enum MaterialStockType { Resource, Organic, Metal, Arcane, AttributeStone, Catalyst, Relic }
[Flags]
public enum MaterialUse { Equipment = 1, Alchemy = 2, Construction = 4, Training = 8, Food = 16, Advancement = 32, Recovery = 64, Future = 128 }
public sealed class MaterialStockEntry
{
    public string id, name, rankLabel, recipeKey;
    public int quantity, rank = -1;
    public MaterialStockType type;
    public MaterialUse uses;
}

/// Read-only stock projection. Ranked ingredients and construction supplies
/// are distinct inventories, NOT a sum or a conversion between currencies.
public static class MaterialInventoryProjection
{
    public static readonly MaterialUse[] Uses = (MaterialUse[])Enum.GetValues(typeof(MaterialUse));
    public static List<MaterialStockEntry> All(GameSaveData save)
    {
        var rows = new List<MaterialStockEntry>(); if (save == null) return rows;
        var grouped = new Dictionary<RankedMaterialKind, int>();
        if (save.rankedMaterials != null) foreach (var item in save.rankedMaterials)
        {
            if (item == null || item.quantity <= 0) continue;
            grouped.TryGetValue(item.kind, out int quantity); grouped[item.kind] = quantity + item.quantity;
        }
        foreach (var pair in grouped)
        {
            var kind = pair.Key;
            var entry = new MaterialStockEntry { id = kind.ToString(), quantity = pair.Value,
                name = GameText.LocalizeLiteral(RankedMaterialRules.DisplayName(kind)),
                rank = (int)RankedMaterialRules.FixedRank(kind), rankLabel = RankedMaterialRules.RankLabel(kind),
                type = Type(kind), uses = MaterialUse.Equipment | MaterialUse.Alchemy, recipeKey = "items70.recipe.general" };
            if (kind == RankedMaterialKind.AdventStone)
            { entry.uses = MaterialUse.Future; entry.recipeKey = "items70.recipe.future"; }
            else if (kind == RankedMaterialKind.RawMeat)
            { entry.uses |= MaterialUse.Food; entry.recipeKey = "items70.recipe.meat"; }
            else if (kind == RankedMaterialKind.Wood || kind == RankedMaterialKind.Leather)
            { entry.recipeKey = "items70.recipe.bag"; }
            else if (kind == RankedMaterialKind.LowWindAttributeStone || kind == RankedMaterialKind.LowFireAttributeStone || kind == RankedMaterialKind.LowWaterAttributeStone)
            { entry.uses |= MaterialUse.Advancement; entry.recipeKey = "items70.recipe.lowStone"; }
            else if (kind == RankedMaterialKind.AdvancementStoneLow || kind == RankedMaterialKind.SpiritStoneBasic)
            { entry.uses |= MaterialUse.Advancement; entry.recipeKey = "items70.recipe.intermediate"; }
            else if (entry.type == MaterialStockType.Catalyst)
            { entry.uses |= MaterialUse.Advancement; entry.recipeKey = "items70.recipe.promotion"; }
            rows.Add(entry);
        }
        AddResource(rows, "construction", save.nexusMaterials, MaterialUse.Construction | MaterialUse.Training | MaterialUse.Advancement, "construction");
        AddResource(rows, "supplies", save.trainingSupplies, MaterialUse.Training | MaterialUse.Recovery, "supplies");
        AddResource(rows, "essence", save.heroEssence, MaterialUse.Advancement, "essence");
        AddResource(rows, "seals", save.transcendenceSeals, MaterialUse.Advancement, "seven");
        AddResource(rows, "cores", save.apexCores, MaterialUse.Advancement, "seven");
        AddResource(rows, "regeneration", save.towerChallenges == null ? 0 : save.towerChallenges.regenerationStones, MaterialUse.Recovery, "replay");
        rows.Sort((a, b) => { int type = a.type.CompareTo(b.type); if (type != 0) return type;
            int rank = b.rank.CompareTo(a.rank); return rank != 0 ? rank : string.CompareOrdinal(a.id, b.id); });
        return rows;
    }
    public static bool Matches(MaterialStockEntry row, int type, int rank, int use) => row != null &&
        (type < 0 || (int)row.type == type) && (rank < 0 || (rank == 8 ? row.rank < 0 : row.rank == rank)) &&
        (use < 0 || use < Uses.Length && (row.uses & Uses[use]) != 0);
    static void AddResource(List<MaterialStockEntry> rows, string id, int quantity, MaterialUse uses, string recipe)
    {
        if (quantity <= 0) return;
        rows.Add(new MaterialStockEntry { id = id, name = GameText.Get("items70.resource." + id), quantity = quantity,
            type = MaterialStockType.Resource, rankLabel = GameText.Get("items70.unranked"), uses = uses,
            recipeKey = "items70.recipe." + recipe });
    }
    static MaterialStockType Type(RankedMaterialKind kind)
    {
        if (RankedMaterialRules.IsAttributeStone(kind)) return MaterialStockType.AttributeStone;
        switch (kind)
        {
            case RankedMaterialKind.Wood: case RankedMaterialKind.LifeTreeWood: case RankedMaterialKind.Leather:
            case RankedMaterialKind.RawMeat: case RankedMaterialKind.DragonScale: return MaterialStockType.Organic;
            case RankedMaterialKind.IronOre: case RankedMaterialKind.TemperedSteel: case RankedMaterialKind.MoonSilver:
            case RankedMaterialKind.StarMetal: return MaterialStockType.Metal;
            case RankedMaterialKind.AdvancementStoneLow: case RankedMaterialKind.AdvancementStoneMid:
            case RankedMaterialKind.AdvancementStoneHigh: case RankedMaterialKind.SpiritStoneBasic:
            case RankedMaterialKind.EvolutionStoneIntermediate: return MaterialStockType.Catalyst;
            case RankedMaterialKind.AdventStone: return MaterialStockType.Relic;
            default: return MaterialStockType.Arcane;
        }
    }
}
