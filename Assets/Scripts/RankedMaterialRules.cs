using System;
using System.Collections.Generic;
using System.Text;

// The first five numeric values are intentionally stable for old saves.
public enum RankedMaterialKind
{
    Leather, IronOre, ArcaneFiber, EtherCrystal, MonsterCore,
    Wood, RawMeat,
    LowWindAttributeStone, LowFireAttributeStone, LowWaterAttributeStone, LowEarthAttributeStone,
    TemperedSteel, MoonSilver, LifeTreeWood, DragonScale, StarMetal,
    // Append-only progression catalysts found primarily in exploration
    // dungeons. They are distinct materials, not alternate ranks of one item.
    AdvancementStoneLow, AdvancementStoneMid, AdvancementStoneHigh
}

[Serializable]
public sealed class RankedMaterialInstance
{
    public string instanceId;
    public RankedMaterialKind kind;
    public string displayName;
    public EquipmentRank rank;
    public EquipmentRankModifier rankModifier;
    public int quantity = 1;
    public string origin;
}

/// <summary>
/// Every material has one identity and one immutable rank. Rank is no longer a
/// suffix randomly attached to the same generic resource: Madeira is always F,
/// while Madeira da Árvore da Vida is a different S-rank material.
/// </summary>
public static class RankedMaterialRules
{
    static readonly RankedMaterialKind[] RewardKinds =
    {
        RankedMaterialKind.Wood, RankedMaterialKind.Leather, RankedMaterialKind.IronOre,
        RankedMaterialKind.LowWindAttributeStone, RankedMaterialKind.LowFireAttributeStone,
        RankedMaterialKind.LowWaterAttributeStone, RankedMaterialKind.LowEarthAttributeStone,
        RankedMaterialKind.ArcaneFiber, RankedMaterialKind.MonsterCore, RankedMaterialKind.TemperedSteel,
        RankedMaterialKind.EtherCrystal, RankedMaterialKind.MoonSilver, RankedMaterialKind.LifeTreeWood,
        RankedMaterialKind.DragonScale, RankedMaterialKind.StarMetal
    };

    public static void InitializeNewGame(GameSaveData save)
    {
        if (save == null) return;
        if (save.rankedMaterials == null) save.rankedMaterials = new List<RankedMaterialInstance>();
        Add(save, RankedMaterialKind.Wood, EquipmentRank.F, 3, "Suprimentos iniciais");
        Add(save, RankedMaterialKind.Leather, EquipmentRank.F, 2, "Suprimentos iniciais");
        Add(save, RankedMaterialKind.IronOre, EquipmentRank.F, 2, "Suprimentos iniciais");
    }

    public static void UpgradeInventory(GameSaveData save)
    {
        if (save == null) return;
        if (save.rankedMaterials == null) save.rankedMaterials = new List<RankedMaterialInstance>();
        var merged = new Dictionary<RankedMaterialKind, RankedMaterialInstance>();
        foreach (RankedMaterialInstance old in save.rankedMaterials)
        {
            if (old == null || old.quantity <= 0 || !Enum.IsDefined(typeof(RankedMaterialKind), old.kind)) continue;
            if (!merged.TryGetValue(old.kind, out RankedMaterialInstance item))
            {
                item = Create(old.kind, 0, old.origin);
                merged.Add(old.kind, item);
            }
            item.quantity += Math.Max(0, old.quantity);
            if (!string.IsNullOrWhiteSpace(old.origin)) item.origin = old.origin;
        }
        save.rankedMaterials = new List<RankedMaterialInstance>(merged.Values);
    }

    public static RankedMaterialInstance AwardForFloor(GameSaveData save, MissionRun run)
    {
        if (save == null || run == null) return null;
        var random = new DeterministicRandom(unchecked(run.seed ^ run.floor * 65537 ^ run.roomsCleared * 7919));
        EquipmentRank maximum = RankForFloor(run.floor);
        var eligible = EligibleRewards(maximum, Math.Max(0, (int)maximum - 1));
        RankedMaterialKind kind = eligible[random.Range(0, eligible.Count)];
        int quantity = 2 + Math.Min(3, Math.Max(0, run.floor / 30)) +
            (run.currentRoomType == TowerRoomType.Boss ? 2 : run.currentRoomType == TowerRoomType.Elite ? 1 : 0) +
            (run.isSpecialMission ? 2 : 0);
        return Add(save, kind, FixedRank(kind), quantity, "Andar " + run.floor + " • " + BattlefieldRules.Name(run.battlefield));
    }

    public static RankedMaterialInstance AwardDaily(GameSaveData save, MissionRun run)
    {
        if (save == null || run == null || !run.isDailyDungeon || run.dailyMaterialDelivered <= 0) return null;
        int quantity = Math.Max(1, run.dailyMaterialDelivered / 2);
        return Add(save, run.dailyMaterialKind, FixedRank(run.dailyMaterialKind), quantity,
            "Dungeon diária • dia " + save.campaignDay + " • " + DailyDungeonRules.DungeonName(run.dailyDungeonType));
    }

    public static EquipmentRank RankForFloor(int floor)
    {
        if (floor >= 100) return EquipmentRank.Z;
        if (floor >= 86) return EquipmentRank.S;
        if (floor >= 71) return EquipmentRank.A;
        if (floor >= 56) return EquipmentRank.B;
        if (floor >= 41) return EquipmentRank.C;
        if (floor >= 26) return EquipmentRank.D;
        if (floor >= 11) return EquipmentRank.E;
        return EquipmentRank.F;
    }

    public static EquipmentRank FixedRank(RankedMaterialKind kind)
    {
        switch (kind)
        {
            case RankedMaterialKind.Wood:
            case RankedMaterialKind.RawMeat: return EquipmentRank.F;
            case RankedMaterialKind.Leather: return EquipmentRank.E;
            case RankedMaterialKind.LowWindAttributeStone:
            case RankedMaterialKind.LowFireAttributeStone:
            case RankedMaterialKind.LowWaterAttributeStone:
            case RankedMaterialKind.LowEarthAttributeStone: return EquipmentRank.D;
            case RankedMaterialKind.AdvancementStoneLow: return EquipmentRank.D;
            case RankedMaterialKind.IronOre: return EquipmentRank.C;
            case RankedMaterialKind.ArcaneFiber:
            case RankedMaterialKind.MonsterCore:
            case RankedMaterialKind.TemperedSteel: return EquipmentRank.B;
            case RankedMaterialKind.AdvancementStoneMid: return EquipmentRank.B;
            case RankedMaterialKind.EtherCrystal:
            case RankedMaterialKind.MoonSilver: return EquipmentRank.A;
            case RankedMaterialKind.LifeTreeWood:
            case RankedMaterialKind.DragonScale: return EquipmentRank.S;
            case RankedMaterialKind.AdvancementStoneHigh: return EquipmentRank.S;
            default: return EquipmentRank.Z;
        }
    }

    public static EquipmentRankModifier FixedModifier(RankedMaterialKind kind)
    {
        return IsAttributeStone(kind) ? EquipmentRankModifier.Minus : EquipmentRankModifier.Standard;
    }

    public static bool IsAttributeStone(RankedMaterialKind kind)
    {
        return kind == RankedMaterialKind.LowWindAttributeStone || kind == RankedMaterialKind.LowFireAttributeStone ||
            kind == RankedMaterialKind.LowWaterAttributeStone || kind == RankedMaterialKind.LowEarthAttributeStone;
    }

    public static int TotalQuantity(GameSaveData save)
    {
        if (save?.rankedMaterials == null) return 0;
        int total = 0;
        foreach (RankedMaterialInstance item in save.rankedMaterials) if (item != null) total += Math.Max(0, item.quantity);
        return total;
    }

    public static int Count(GameSaveData save, RankedMaterialKind kind, EquipmentRank minimumRank)
    {
        if (save?.rankedMaterials == null) return 0;
        int total = 0;
        foreach (RankedMaterialInstance item in save.rankedMaterials)
            if (item != null && item.kind == kind && FixedRank(kind) >= minimumRank) total += Math.Max(0, item.quantity);
        return total;
    }

    public static bool TryConsume(GameSaveData save, RankedMaterialKind kind, EquipmentRank minimumRank, int quantity,
        out string message)
    {
        quantity = Math.Max(1, quantity);
        int available = Count(save, kind, minimumRank);
        if (available < quantity)
        {
            message = "Requer " + MaterialLabel(kind) + " x" + quantity + "; disponível: " + available + ".";
            return false;
        }
        int remaining = quantity;
        foreach (RankedMaterialInstance item in save.rankedMaterials)
        {
            if (remaining <= 0) break;
            if (item == null || item.kind != kind) continue;
            int used = Math.Min(remaining, item.quantity);
            item.quantity -= used;
            remaining -= used;
        }
        save.rankedMaterials.RemoveAll(item => item == null || item.quantity <= 0);
        message = MaterialLabel(kind) + " x" + quantity + " consumido.";
        return true;
    }

    public static bool TryConsumeAnyAttributeStone(GameSaveData save, int quantity, out string message)
    {
        int total = 0;
        foreach (RankedMaterialKind kind in RewardKinds)
            if (IsAttributeStone(kind)) total += Count(save, kind, EquipmentRank.F);
        if (total < quantity)
        { message = "O avanço requer " + quantity + " Pedra(s) de Atributo de Baixo Nível (D-)."; return false; }
        int remaining = quantity;
        foreach (RankedMaterialKind kind in RewardKinds)
        {
            if (!IsAttributeStone(kind) || remaining <= 0) continue;
            int used = Math.Min(remaining, Count(save, kind, EquipmentRank.F));
            if (used > 0) { TryConsume(save, kind, EquipmentRank.F, used, out _); remaining -= used; }
        }
        message = quantity + " Pedra(s) de Atributo consumida(s).";
        return true;
    }

    public static string DisplayName(RankedMaterialKind kind) => Name(kind);
    public static string RankLabel(RankedMaterialKind kind) => RankLabel(FixedRank(kind), FixedModifier(kind));
    public static string MaterialLabel(RankedMaterialKind kind) => Name(kind) + "(" + RankLabel(kind) + ")";

    public static void EnsureTestStock(GameSaveData save, int quantity)
    {
        if (save == null) return;
        if (save.rankedMaterials == null) save.rankedMaterials = new List<RankedMaterialInstance>();
        quantity = Math.Max(1, quantity);
        foreach (RankedMaterialKind kind in Enum.GetValues(typeof(RankedMaterialKind)))
        {
            RankedMaterialInstance item = save.rankedMaterials.Find(value => value != null && value.kind == kind);
            if (item == null)
            {
                item = Create(kind, 0, "Modo de teste");
                save.rankedMaterials.Add(item);
            }
            item.instanceId = Id(kind);
            item.displayName = Name(kind);
            item.rank = FixedRank(kind);
            item.rankModifier = FixedModifier(kind);
            item.origin = "Modo de teste";
            item.quantity = Math.Max(item.quantity, quantity);
        }
    }

    public static string InventorySummary(GameSaveData save, int maximumEntries = 5)
    {
        if (save?.rankedMaterials == null || save.rankedMaterials.Count == 0) return "Nenhum material ranqueado";
        var copy = new List<RankedMaterialInstance>(save.rankedMaterials);
        copy.Sort((a, b) => { int rank = b.rank.CompareTo(a.rank); return rank != 0 ? rank : string.Compare(a.displayName, b.displayName, StringComparison.CurrentCultureIgnoreCase); });
        var text = new StringBuilder();
        for (int i = 0; i < copy.Count && i < maximumEntries; i++)
        {
            if (text.Length > 0) text.Append(" • ");
            text.Append(copy[i].displayName).Append('(').Append(RankLabel(copy[i].kind)).Append(") x").Append(copy[i].quantity);
        }
        return text.ToString();
    }

    public static RankedMaterialInstance Add(GameSaveData save, RankedMaterialKind kind, EquipmentRank ignoredRank,
        int quantity, string origin)
    {
        if (save == null) return null;
        if (save.rankedMaterials == null) save.rankedMaterials = new List<RankedMaterialInstance>();
        RankedMaterialInstance item = save.rankedMaterials.Find(value => value != null && value.kind == kind);
        if (item == null)
        {
            item = Create(kind, 0, origin);
            save.rankedMaterials.Add(item);
        }
        item.instanceId = Id(kind);
        item.displayName = Name(kind);
        item.rank = FixedRank(kind);
        item.rankModifier = FixedModifier(kind);
        item.quantity += Math.Max(1, quantity);
        item.origin = origin;
        return item;
    }

    public static IReadOnlyList<RankedMaterialKind> EligibleForRank(EquipmentRank maximum) => EligibleRewards(maximum, 0);

    static List<RankedMaterialKind> EligibleRewards(EquipmentRank maximum, int minimumRank)
    {
        var result = new List<RankedMaterialKind>();
        foreach (RankedMaterialKind kind in RewardKinds)
        {
            int rank = (int)FixedRank(kind);
            if (rank <= (int)maximum && rank >= minimumRank) result.Add(kind);
        }
        if (result.Count == 0) result.Add(RankedMaterialKind.Wood);
        return result;
    }

    static RankedMaterialInstance Create(RankedMaterialKind kind, int quantity, string origin)
    {
        return new RankedMaterialInstance
        {
            instanceId = Id(kind), kind = kind, displayName = Name(kind), rank = FixedRank(kind),
            rankModifier = FixedModifier(kind), origin = origin, quantity = quantity
        };
    }

    static string Id(RankedMaterialKind kind) => "material_" + kind.ToString().ToLowerInvariant();

    static string RankLabel(EquipmentRank rank, EquipmentRankModifier modifier)
    {
        if (rank == EquipmentRank.Z) return "Z";
        string suffix = modifier == EquipmentRankModifier.Minus ? "-" : modifier == EquipmentRankModifier.Plus ? "+" :
            modifier == EquipmentRankModifier.PlusPlus ? "++" : "";
        return rank + suffix;
    }

    static string Name(RankedMaterialKind kind)
    {
        switch (kind)
        {
            case RankedMaterialKind.Wood: return "Madeira Comum";
            case RankedMaterialKind.RawMeat: return "Carne Fresca";
            case RankedMaterialKind.Leather: return "Couro Curtido";
            case RankedMaterialKind.IronOre: return "Minério de Ferro Puro";
            case RankedMaterialKind.ArcaneFiber: return "Fibra Arcana";
            case RankedMaterialKind.EtherCrystal: return "Cristal de Éter";
            case RankedMaterialKind.MonsterCore: return "Núcleo de Monstro Maduro";
            case RankedMaterialKind.LowWindAttributeStone: return "Pedra do Atributo Vento de Baixo Nível";
            case RankedMaterialKind.LowFireAttributeStone: return "Pedra do Atributo Fogo de Baixo Nível";
            case RankedMaterialKind.LowWaterAttributeStone: return "Pedra do Atributo Água de Baixo Nível";
            case RankedMaterialKind.LowEarthAttributeStone: return "Pedra do Atributo Terra de Baixo Nível";
            case RankedMaterialKind.TemperedSteel: return "Aço Temperado do Abismo";
            case RankedMaterialKind.MoonSilver: return "Prata Lunar";
            case RankedMaterialKind.LifeTreeWood: return "Madeira da Árvore da Vida";
            case RankedMaterialKind.DragonScale: return "Escama de Dragão Ancião";
            case RankedMaterialKind.AdvancementStoneLow: return "Pedra de Avanço Menor";
            case RankedMaterialKind.AdvancementStoneMid: return "Pedra de Avanço Refinada";
            case RankedMaterialKind.AdvancementStoneHigh: return "Pedra de Avanço Soberana";
            default: return "Metal Estelar";
        }
    }
}
