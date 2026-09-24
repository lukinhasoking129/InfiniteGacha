using System;
using System.Collections.Generic;

/// <summary>Explicit sandbox mode. Currency is refilled after every save while
/// the pre-test stock is kept separately so disabling the mode restores it.</summary>
public static class TestModeRules
{
    public const int InfiniteAmount = 999999;

    public static bool SetEnabled(GameSaveData save, bool enabled, out string message)
    {
        if (save == null) { message = "Save indisponível."; return false; }
        if (save.testMode == enabled)
        { message = enabled ? "Modo de teste já está ativo." : "Modo de teste já está desativado."; return false; }
        if (enabled)
        {
            save.testBackupGems = save.gems;
            save.testBackupGold = save.gold;
            save.testBackupSupplies = save.trainingSupplies;
            save.testBackupMaterials = save.nexusMaterials;
            save.testBackupEssence = save.heroEssence;
            save.testBackupSeals = save.transcendenceSeals;
            save.testBackupCores = save.apexCores;
            save.testBackupRankedMaterials = Clone(save.rankedMaterials);
            save.testModeBackupCaptured = true;
            save.testMode = true;
            EnsureInfinite(save);
            message = "MODO TESTE ATIVO: recursos e materiais serão reabastecidos para 999999 após cada ação.";
            return true;
        }
        save.testMode = false;
        if (save.testModeBackupCaptured)
        {
            save.gems = save.testBackupGems;
            save.gold = save.testBackupGold;
            save.trainingSupplies = save.testBackupSupplies;
            save.nexusMaterials = save.testBackupMaterials;
            save.heroEssence = save.testBackupEssence;
            save.transcendenceSeals = save.testBackupSeals;
            save.apexCores = save.testBackupCores;
            save.rankedMaterials = Clone(save.testBackupRankedMaterials);
        }
        save.testModeBackupCaptured = false;
        save.testBackupRankedMaterials = new List<RankedMaterialInstance>();
        message = "Modo de teste desativado; o estoque anterior ao teste foi restaurado.";
        return true;
    }

    public static void EnsureInfinite(GameSaveData save)
    {
        if (save == null || !save.testMode) return;
        save.gems = save.gold = save.trainingSupplies = save.nexusMaterials = InfiniteAmount;
        save.heroEssence = save.transcendenceSeals = save.apexCores = InfiniteAmount;
        RankedMaterialRules.EnsureTestStock(save, InfiniteAmount);
    }

    static List<RankedMaterialInstance> Clone(List<RankedMaterialInstance> source)
    {
        var result = new List<RankedMaterialInstance>();
        if (source == null) return result;
        foreach (RankedMaterialInstance item in source)
            if (item != null) result.Add(new RankedMaterialInstance { instanceId = item.instanceId, kind = item.kind,
                displayName = item.displayName, rank = item.rank, quantity = item.quantity, origin = item.origin });
        return result;
    }
}
