using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Regression checks for v0.37 construction-resource economy and storage.
public static class V037DomainChecks
{
    [MenuItem("Infinite Gacha/Validar regras v0.37.0")]
    public static void RunMenu() { Debug.Log("[v0.37] PASSOU: " + RunAll() + " verificações."); }

    public static void RunBatch()
    {
        try { Debug.Log("[v0.37] PASSOU: " + RunAll() + " verificações."); EditorApplication.Exit(0); }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    static int RunAll()
    {
        int checks = 0;
        Check(NexusEconomyRules.BaseMaterialsCapacity == 40,
            "A reserva-base de construção não foi ampliada para 40.", ref checks);

        var arsenalSave = new GameSaveData
        {
            nexusBuildings = new List<NexusBuildingState>
            {
                new NexusBuildingState { instanceId = "arsenal", type = NexusBuildingType.Forge, level = 1 }
            }
        };
        Check(NexusEconomyRules.MaterialsCapacity(arsenalSave) == 140,
            "O Arsenal Nível 1 não acrescentou 100 espaços de materiais.", ref checks);

        var workshopSave = new GameSaveData
        {
            nexusBuildings = new List<NexusBuildingState>
            {
                new NexusBuildingState { instanceId = "workshop", type = NexusBuildingType.EquipmentWorkshop, level = 2 }
            }
        };
        Check(NexusEconomyRules.MaterialsCapacity(workshopSave) == 440,
            "A Oficina Nível 2 não acrescentou 400 espaços de materiais.", ref checks);

        Check(TowerRules.MaterialReward(new MissionRun { floor = 1, currentRoomType = TowerRoomType.Battle }) == 3,
            "Combate comum inicial não concede 3 materiais.", ref checks);
        Check(TowerRules.MaterialReward(new MissionRun { floor = 20, currentRoomType = TowerRoomType.Elite }) == 6,
            "Elite do andar 20 não concede 6 materiais.", ref checks);
        Check(TowerRules.MaterialReward(new MissionRun
        {
            floor = 40, currentRoomType = TowerRoomType.Boss, optionalObjectiveCompleted = true
        }) == 14, "Chefe com objetivo opcional não recebeu o bônus de construção esperado.", ref checks);
        Check(TowerRules.MaterialReward(new MissionRun
        {
            floor = 1, currentRoomType = TowerRoomType.Battle, replayingFloor = true
        }) == 3, "Replay não preservou a recompensa integral do andar.", ref checks);

        var daily = new MissionRun { isDailyDungeon = true, dailyMaterialDelivered = 5 };
        Check(CampaignRules.ConstructionMaterialsEarned(daily, true) == 14 &&
            CampaignRules.ConstructionMaterialsEarned(daily, false) == 10,
            "Carga diária entregue não foi convertida em materiais de construção.", ref checks);

        var rewardSave = new GameSaveData();
        RankedMaterialInstance floorReward = RankedMaterialRules.AwardForFloor(rewardSave,
            new MissionRun { seed = 370, floor = 31, currentRoomType = TowerRoomType.Battle });
        Check(floorReward != null && floorReward.quantity == 3,
            "Andares médios não concedem o lote ampliado de materiais ranqueados.", ref checks);
        RankedMaterialInstance dailyReward = RankedMaterialRules.AwardDaily(rewardSave,
            new MissionRun { isDailyDungeon = true, dailyMaterialDelivered = 6,
                dailyMaterialKind = RankedMaterialKind.IronOre });
        Check(dailyReward != null && dailyReward.quantity == 3,
            "A dungeon diária não converte duas cargas em um material ranqueado.", ref checks);
        return checks;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
