using System;
using UnityEngine;

/// Actual transactions against explicit funded fixtures, not a forecast of earned wealth.
public static class TransactionSimulation
{
    struct Balances
    {
        public int gold, gems, materials, supplies, iron, wood, leather;
        public Balances(GameSaveData save)
        {
            gold = save.gold; gems = save.gems; materials = save.nexusMaterials; supplies = save.trainingSupplies;
            iron = Count(save, RankedMaterialKind.IronOre); wood = Count(save, RankedMaterialKind.Wood); leather = Count(save, RankedMaterialKind.Leather);
        }
        public void Write(SimulationCsv csv, GameSaveData save, string operation, string detail)
        {
            var next = new Balances(save);
            csv.Row(operation, next.gold - gold, next.gems - gems, next.materials - materials, next.supplies - supplies,
                next.iron - iron, next.wood - wood, next.leather - leather, detail, "funded controlled fixture; not campaign income");
        }
    }
    public static void Run(string folder, SimulationAssertions test)
    {
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv(folder + "/transactions.csv", "operation", "gold_delta", "gem_delta", "material_delta", "supplies_delta",
            "iron_delta", "wood_delta", "leather_delta", "detail", "assumption"))
        {
            var save = SimulationContext.Fresh(560990); context.Use(save);
            save.gold = 1000000; save.gems = 10000; save.nexusMaterials = 10000; save.trainingSupplies = 100;
            Buildings(save, csv, test);
            TrainingAndResearch(save, csv, test);
            Crafts(save, csv, test);
        }
    }
    static int Count(GameSaveData save, RankedMaterialKind kind) => RankedMaterialRules.Count(save, kind, RankedMaterialRules.FixedRank(kind));
    static void Buildings(GameSaveData save, SimulationCsv csv, SimulationAssertions test)
    {
        var before = new Balances(save);
        var core = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        int materials = NexusBaseRules.UpgradeCost(core), gems = NexusBaseRules.UpgradeGemCost(core);
        test.Require(NexusBaseRules.TryUpgrade(save, core.instanceId, out var message), "Funded city upgrade blocked: " + message);
        test.Require(save.nexusMaterials == before.materials - materials && save.gems == before.gems - gems, "Construction upgrade charged incorrect costs");
        before.Write(csv, save, "city-upgrade", message);
        before = new Balances(save); NexusBuildingState built = null;
        for (int z = -8; z <= 8 && built == null; z++) for (int x = -8; x <= 8 && built == null; x++)
            NexusBaseRules.TryPlace(save, NexusBuildingType.Inn, x, z, 0, out built, out _);
        test.Require(built != null, "No available dormitory position in fixture");
        test.Require(save.nexusMaterials == before.materials - NexusBaseRules.BuildCost(NexusBuildingType.Inn) &&
            save.gems == before.gems - NexusBaseRules.BuildGemCost(NexusBuildingType.Inn), "Building costs wrong");
        before.Write(csv, save, "dormitory-build", "real placement search; rejected cells do not charge");
        before = new Balances(save);
        test.Require(!NexusBaseRules.TryPlace(save, NexusBuildingType.Inn, 1000, 1000, out _, out _) &&
            save.gems == before.gems && save.nexusMaterials == before.materials, "Rejected construction spent resources");
        before.Write(csv, save, "invalid-build", "outside bounds rejected without spending");
    }
    static void TrainingAndResearch(GameSaveData save, SimulationCsv csv, SimulationAssertions test)
    {
        var hero = CampaignSimulation.MakeParty(save, 1, 2, 5)[0];
        var before = new Balances(save); int experience = hero.experience;
        test.Require(NexusTrainingRules.Assign(save, hero.instanceId, 0, out _) &&
            NexusTrainingRules.TrainAssigned(save, hero.instanceId, out _), "Training fixture blocked");
        test.Require(save.trainingSupplies == before.supplies - 1 && hero.experience == experience, "Training price/EXP changed");
        before.Write(csv, save, "training-session", "one person; no EXP");
        save.trainingSupplies = 0; before = new Balances(save);
        test.Require(!NexusTrainingRules.TrainAssigned(save, hero.instanceId, out _) && save.gold == before.gold && save.trainingSupplies == 0,
            "Unfunded training allowed");
        before.Write(csv, save, "unfunded-training", "zero supply rejected");
        var lab = new NexusBuildingState { instanceId = "transaction-lab", type = NexusBuildingType.MagicResearchLaboratory, level = 1 };
        save.nexusBuildings.Add(lab); lab.chiefWorkerId = hero.instanceId; hero.intelligence = 30;
        for (int point = 0; point < 30; point++)
        {
            before = new Balances(save);
            test.Require(NexusResearchRules.TryBuyAndAllocatePoint(save, lab, NexusResearchTrack.HeroReaction, out _) &&
                save.gems == before.gems - NexusResearchRules.GemCostPerPoint, "Research debit wrong");
            before.Write(csv, save, "research-point", "index=" + point + "; level=" + save.heroReactionResearchLevel + "; efficiency=" + NexusResearchRules.EfficiencyPercent(save, lab));
        }
        int originalGems = save.gems; save.gems = 0; before = new Balances(save);
        test.Require(!NexusResearchRules.TryBuyAndAllocatePoint(save, lab, NexusResearchTrack.HeroReaction, out _) && save.gems == 0,
            "Research spends negative gems");
        before.Write(csv, save, "unfunded-research", "zero gem rejected"); save.gems = originalGems;
    }
    static void Crafts(GameSaveData save, SimulationCsv csv, SimulationAssertions test)
    {
        var request = new EquipmentCraftingRequest { kind = EquipmentKind.Weapon, weapon = HeroWeapon.Sword };
        var before = new Balances(save);
        test.Require(!EquipmentCraftingRules.TryAutomatic(save, request, out _) && save.gold == before.gold, "Craft allowed without facilities");
        before.Write(csv, save, "missing-forge", "rejected without debit");
        save.nexusBuildings.Add(new NexusBuildingState { instanceId = "transaction-workshop", type = NexusBuildingType.EquipmentWorkshop, level = 5 });
        RankedMaterialRules.EnsureTestStock(save, 1000); // Explicit injection: supplies are not claimed as earned.
        for (int attempt = 0; attempt < 120; attempt++)
        {
            bool wooden = attempt % 3 == 0;
            request.weapon = wooden ? HeroWeapon.Bow : HeroWeapon.Sword;
            request.primaryMaterialKind = wooden ? RankedMaterialKind.Wood : RankedMaterialKind.IronOre;
            request.secondaryMaterialKind = attempt % 2 == 0 ? RankedMaterialKind.Leather : request.primaryMaterialKind;
            before = new Balances(save); int count = save.equipmentInventory.Count;
            var preview = EquipmentCraftingRules.Preview(save, request);
            int primaryCount = Count(save, request.primaryMaterialKind), secondaryCount = Count(save, request.secondaryMaterialKind);
            test.Require(EquipmentCraftingRules.TryAutomatic(save, request, out var result), "Funded craft blocked");
            test.Require(save.gold == before.gold - preview.goldCost && save.equipmentInventory.Count == count + (result.item == null ? 0 : 1), "Craft charged/awarded incorrectly");
            int primaryDebit = preview.materialQuantity + (preview.materialKind == preview.secondaryMaterialKind ? preview.secondaryMaterialQuantity : 0);
            test.Require(Count(save, preview.materialKind) == primaryCount - primaryDebit, "Wrong primary/alloy debit");
            if (preview.materialKind != preview.secondaryMaterialKind)
                test.Require(Count(save, preview.secondaryMaterialKind) == secondaryCount - preview.secondaryMaterialQuantity, "Wrong secondary debit");
            test.Require(save.gold >= 0, "Negative gold after craft");
            before.Write(csv, save, "automatic-craft", "attempt=" + attempt + "; chance=" + preview.successChance + "; grade=" + result.grade +
                "; item_rank=" + (result.item == null ? "none" : result.item.rank.ToString()) + "; alloy=" + preview.alloyName);
        }
        var item = save.equipmentInventory.Find(e => e != null);
        test.Require(item != null, "No crafted item for improvement probe");
        before = new Balances(save); int goldCost = 80 + (item.enhancementLevel + 1) * 70 + (int)item.rank * 45;
        test.Require(EquipmentGachaRules.TryImprove(save, item.instanceId, out _) && save.gold == before.gold - goldCost,
            "Enhancement debit wrong");
        before.Write(csv, save, "equipment-enhancement", "rank=" + item.rank + "; enhancement=" + item.enhancementLevel);
        EquipmentGachaRules.EnsureCondition(item); item.durability = 10; item.rust = 40;
        before = new Balances(save); int enhancement = item.enhancementLevel;
        test.Require(EquipmentGachaRules.TryMaintain(save, item.instanceId, out _) && item.durability == item.maxDurability &&
            item.rust == 0 && item.enhancementLevel == enhancement && save.gold < before.gold, "Maintenance debit/condition wrong");
        before.Write(csv, save, "equipment-maintenance", "does not enhance or rank up");
    }
}
