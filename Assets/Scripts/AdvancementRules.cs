using System;

/// <summary>
/// Authoritative catalyst and facility rules for increasing a hero's star grade.
/// Attribute stones remain useful crafting ingredients; advancement consumes a
/// deliberately synthesized catalyst so promotion is never a loose menu action.
/// </summary>
public static class AdvancementRules
{
    public static NexusBuildingState Hall(GameSaveData save) =>
        NexusBaseRules.FindFirst(save, NexusBuildingType.AdvancementHall);

    public static bool HasUsableHall(GameSaveData save, int targetStars, out string message)
    {
        NexusBuildingState hall = Hall(save);
        if (hall == null)
        {
            message = "Construa o Salão do Avanço encostado à Câmara de Síntese antes de promover um herói.";
            return false;
        }
        if (HeroProgressionRules.Enabled(save) && !NexusBaseRules.AnnexConnected(save,hall))
        { message=ProgressionText.Get("hallRequired");return false; }
        int maximum = Math.Min(HeroIdentityRules.MaxHeroStars, Math.Max(2, hall.level + 1));
        if (targetStars > maximum)
        {
            message = "Salão do Avanço Nível " + hall.level + " permite avanço até ★" + maximum +
                ". Melhore-o antes deste ritual.";
            return false;
        }
        message = "Salão do Avanço disponível.";
        return true;
    }

    public static RankedMaterialKind CatalystFor(int currentStars)
    {
        if (currentStars <= 2) return RankedMaterialKind.AdvancementStoneLow;
        if (currentStars <= 4) return RankedMaterialKind.AdvancementStoneMid;
        return RankedMaterialKind.AdvancementStoneHigh;
    }

    public static bool HasCatalyst(GameSaveData save, int currentStars)
    {
        RankedMaterialKind kind = CatalystFor(currentStars);
        return RankedMaterialRules.Count(save, kind, RankedMaterialRules.FixedRank(kind)) > 0;
    }

    public static bool TryConsumeCatalyst(GameSaveData save, int currentStars, out string message)
    {
        RankedMaterialKind kind = CatalystFor(currentStars);
        return RankedMaterialRules.TryConsume(save, kind, RankedMaterialRules.FixedRank(kind), 1, out message);
    }

    public static string CatalystRequirement(int currentStars)
    {
        RankedMaterialKind kind = CatalystFor(currentStars);
        return RankedMaterialRules.MaterialLabel(kind) + " x1";
    }

    /// <summary>Exact low-grade recipe requested by the waiting-room progression.</summary>
    public static bool TrySynthesizeLowStone(GameSaveData save, out string message)
    {
        if (save == null) { message = "Dados da Sala de Espera indisponíveis."; return false; }
        if (save.activeMission != null) { message = "Finalize a missão antes de operar o Salão do Avanço."; return false; }
        if (Hall(save) == null)
        { message = "A receita exige um Salão do Avanço construído e ligado à Câmara de Síntese."; return false; }
        if (HeroProgressionRules.Enabled(save) && !NexusBaseRules.AnnexConnected(save,Hall(save)))
        { message=ProgressionText.Get("hallRequired");return false; }
        RankedMaterialKind[] ingredients =
        {
            RankedMaterialKind.LowWindAttributeStone,
            RankedMaterialKind.LowFireAttributeStone,
            RankedMaterialKind.LowWaterAttributeStone
        };
        foreach (RankedMaterialKind ingredient in ingredients)
            if (RankedMaterialRules.Count(save, ingredient, EquipmentRank.F) < 1)
            {
                message = "Receita incompleta: Vento(D-) + Fogo(D-) + Água(D-) são necessários. Falta " +
                    RankedMaterialRules.MaterialLabel(ingredient) + ".";
                return false;
            }
        foreach (RankedMaterialKind ingredient in ingredients)
            RankedMaterialRules.TryConsume(save, ingredient, EquipmentRank.F, 1, out _);
        RankedMaterialRules.Add(save, RankedMaterialKind.AdvancementStoneLow,
            RankedMaterialRules.FixedRank(RankedMaterialKind.AdvancementStoneLow), 1, "Salão do Avanço");
        message = "Síntese concluída: Vento + Fogo + Água formaram 1 " +
            RankedMaterialRules.MaterialLabel(RankedMaterialKind.AdvancementStoneLow) + ".";
        return true;
    }
}
