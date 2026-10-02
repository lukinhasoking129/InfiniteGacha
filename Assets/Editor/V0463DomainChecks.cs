using System;
using UnityEditor;
using UnityEngine;

public static class V0463DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            int checks = RunAll();
            Debug.Log("[V0463 Domain] PASSOU: " + checks + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    public static int RunAll()
    {
        int checks = V046ContentValidation.ValidateAll();
        int[] standard = new int[5], advanced = new int[5], premium = new int[5];
        for (int roll = 0; roll < 10000; roll++)
        {
            standard[(int)SummonRarityRules.StandardRarity(roll)]++;
            advanced[(int)SummonRarityRules.AdvancedRarity(roll)]++;
            premium[(int)SummonRarityRules.PremiumRarity(roll)]++;
        }
        Check(standard[0] == 8230 && standard[1] == 1500 && standard[2] == 270 &&
            standard[3] == 0 && standard[4] == 0, "Faixas da invocação comum mudaram.", ref checks);
        Check(advanced[1] == 8700 && advanced[2] == 1255 && advanced[3] == 40 &&
            advanced[4] == 5, "Faixas da invocação avançada mudaram.", ref checks);
        Check(premium[1] == 2800 && premium[2] == 6400 && premium[3] == 700 &&
            premium[4] == 100, "Faixas da invocação premium mudaram.", ref checks);
        Check(SummonRarityRules.StandardRarity(1770, false, 10) == Rarity.Uncommon &&
            SummonRarityRules.AdvancedRarity(0, true) == Rarity.Legendary,
            "Bônus do portal ou garantia mudou.", ref checks);

        int[] equipment = new int[8], modifiers = new int[4];
        for (int roll = 0; roll < 100000; roll++) equipment[(int)BalanceCatalog.EquipmentRankForRoll(roll)]++;
        for (int roll = 0; roll < 100; roll++) modifiers[(int)BalanceCatalog.EquipmentModifierForRoll(roll) + 1]++;
        Check(equipment[0] == 82000 && equipment[1] == 13000 && equipment[2] == 3800 &&
            equipment[3] == 900 && equipment[4] == 250 && equipment[5] == 45 &&
            equipment[6] == 5 && equipment[7] == 0,
            "Probabilidades de rank de equipamento mudaram.", ref checks);
        Check(modifiers[0] == 28 && modifiers[1] == 50 && modifiers[2] == 18 && modifiers[3] == 4,
            "Probabilidades de modificador mudaram.", ref checks);
        Check(GachaUI.StandardCost == 250 && GachaUI.AdvancedCost == 500 && GachaUI.PremiumCost == 1000 &&
            EquipmentGachaRules.CostPerPull == 100 && EquipmentGachaRules.HighRankPity == 250,
            "Custos ou pity da invocação mudaram.", ref checks);
        Check(new GameSaveData().gold == 1000 && BalanceCatalog.Economy.startingGems == 0 &&
            NexusEconomyRules.BaseGoldCapacity == 500 && NexusEconomyRules.BaseMaterialsCapacity == 40,
            "Economia inicial ou capacidade-base mudou.", ref checks);
        Check(HeroBalanceRules.ExperienceRequired(15, 2) == 120 &&
            HeroBalanceRules.ExperienceRequired(15, 7) == 600,
            "Curva de experiência por estrelas mudou.", ref checks);
        var floor = new GameSaveData { selectedTowerFloor = 1 };
        Check(CampaignRules.GemReward(floor) == 10 && CampaignRules.GoldReward(floor) == 420 &&
            CampaignRules.SupplyReward(floor) == 1,
            "Recompensas do primeiro andar divergiram da curva v071 (ouro/suprimentos preservados).", ref checks);
        return checks;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
