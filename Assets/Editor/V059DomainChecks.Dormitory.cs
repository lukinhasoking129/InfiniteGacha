using System;
using UnityEngine;

public static partial class V059DomainChecks
{
    static void Dormitories()
    {
        var s = Fixture(30); var dorm = NexusBaseRules.FindFirst(s, NexusBuildingType.Inn);
        dorm.level = 3; SettlementRules.Normalize(s);
        Check(DormitoryRules.Capacity(dorm) == 45 && NexusEconomyRules.HeroCapacity(s) >= 45 && DormitoryRules.FloorCount(dorm) == 2, "Dorm level3 capacity not immediate");
        var room = DormitoryRules.Floor(s, dorm.instanceId, 0); var upper = DormitoryRules.Floor(s, dorm.instanceId, 1);
        Check(room.bedQuality < upper.bedQuality, "Floors have identical default comfort");
        foreach (var h in s.heroes) Check(DormitoryRules.TryAssign(s, h.instanceId, dorm.instanceId, 0, out _), "Floor assignment failed");
        var resident = DormitoryRules.Resident(s, s.heroes[0].instanceId);
        int crowded = DormitoryRules.Discomfort(s, resident);
        for (int i = 15; i < 30; i++) DormitoryRules.TryAssign(s, s.heroes[i].instanceId, dorm.instanceId, 1, out _);
        Check(crowded > DormitoryRules.Discomfort(s, resident), "Concentration has no penalty");
        int materials = s.nexusMaterials;
        Check(DormitoryRules.TrySetFurniture(s, dorm.instanceId, 0, true, 3, out _) && s.nexusMaterials == materials - 12, "Furniture cost/effect incorrect");
        Check(DormitoryRules.TrySetFloorAccess(s, dorm.instanceId, 0, SettlementAccess.Nobles, out _) &&
            !DormitoryRules.TryAssign(s, s.heroes[1].instanceId, dorm.instanceId, 0, out _), "Commoner restriction ignored");
        Check(DormitoryRules.TrySetFood(s, dorm.instanceId, 0, 0, out _) && room.food == SettlementFood.Basics, "Unlimited basics can be disabled");
        s.heroes[2].profession = "Padeiro"; s.heroes[2].aptitudes.Clear();
        Check(!DormitoryRules.TryAssignCook(s, dorm.instanceId, 0, s.heroes[2].instanceId, out _), "Worker unlocked before workshop");
        Add(s, NexusBuildingType.EquipmentWorkshop, 5, -2, 2);
        Check(DormitoryRules.TryAssignCook(s, dorm.instanceId, 0, s.heroes[2].instanceId, out _), "Floor cook assignment failed");
        room.access = SettlementAccess.Everyone; room.food |= SettlementFood.Wheat; s.settlement.wheatStock = 3;
        Check(!DormitoryRules.TryCook(s, dorm.instanceId, 0, false, out _) && s.settlement.wheatStock == 3, "Cooking consumed stock without cafeteria");
        var cafe = Add(s, NexusBuildingType.Refectory, -2, 0, 2);
        int morale = s.heroes[0].morale = 30, stress = s.heroes[0].stress = 30;
        Check(DormitoryRules.TryCook(s, dorm.instanceId, 0, false, out _) && s.settlement.wheatStock == 2 && s.heroes[0].morale > morale && s.heroes[0].stress < stress, "Bread has no real effect");
        Check(!DormitoryRules.TryCook(s, dorm.instanceId, 0, true, out _), "Disabled meat served");
        room.food |= SettlementFood.Meat; RankedMaterialRules.Add(s, RankedMaterialKind.RawMeat, EquipmentRank.F, 2, "fixture");
        Check(DormitoryRules.TryCook(s, dorm.instanceId, 0, true, out _) && RankedMaterialRules.Count(s, RankedMaterialKind.RawMeat, EquipmentRank.F) == 1, "Meat cooking stock incorrect");
        Check(DormitoryRules.TrySetAccess(s, cafe.instanceId, -1, SettlementAccess.Nobles, out _) &&
            !DormitoryRules.TryCook(s, dorm.instanceId, 0, false, out _) && s.settlement.wheatStock == 2 &&
            !DormitoryRules.TryAssignCook(s, dorm.instanceId, 0, s.heroes[2].instanceId, out _), "Restricted cook still works or consumes ingredients");
        DormitoryRules.TrySetAccess(s, cafe.instanceId, -1, SettlementAccess.Everyone, out _);
        var smith = NexusBaseRules.FindFirst(s, NexusBuildingType.EquipmentWorkshop);
        Check(NexusStaffingRules.TryAssignChief(s, smith.instanceId, s.heroes[2].instanceId, WorkshopDepartment.Blacksmithing, out _), "Chief assignment failed");
        var run = V057DomainChecks.Run(s); var assigned = s.heroes[2].instanceId;
        Check(NexusStaffingRules.AssignedBuilding(s, assigned)?.instanceId == smith.instanceId && !DormitoryRules.TryCook(s, dorm.instanceId, 0, false, out _), "Mission erased job/allowed absent cook");
        s.activeMission = null; s.missionInProgress = false;
        Check(DormitoryRules.TrySetAccess(s, NexusBaseRules.FindFirst(s, NexusBuildingType.TrainingGround).instanceId, -1, SettlementAccess.Nobles, out _) &&
            !NexusTrainingRules.CanAssign(s, s.heroes[0], out _), "Training ignores access policy");
        room.bedQuality = room.sofaQuality = 0; room.access = SettlementAccess.Nobles;
        s.campaignDay++; s.heroes[0].masterApproval = s.heroes[0].summoningAcceptance = 0; s.heroes[0].starGrade = 1;
        var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s)); int random = s.randomState;
        Check(DormitoryRules.ApplyDailyNeeds(s, out _) && DormitoryRules.ApplyDailyNeeds(copy, out _) && s.randomState == random, "Needs consume campaign RNG");
        Check(JsonUtility.ToJson(s.heroes[0]) == JsonUtility.ToJson(copy.heroes[0]) && s.settlement.residents[0].reactionKey != null, "Daily social response not deterministic");
        int changed = s.heroes[0].stress; Check(!DormitoryRules.ApplyDailyNeeds(s, out _) && s.heroes[0].stress == changed, "Daily repeated penalty");
        Check(s.heroes.Exists(h => DormitoryRules.Resident(s, h.instanceId)?.reactionKey == "settlement.protest") &&
            s.heroes.Exists(h => DormitoryRules.Resident(s, h.instanceId)?.reactionKey == "settlement.effort"), "Missing social protest/effort exceptions");
        int prior = DormitoryRules.FoodQuality(s, s.heroes[16], upper); cafe.level++;
        Check(DormitoryRules.FoodQuality(s, s.heroes[16], upper) > prior, "Cafeteria level does not improve food");
    }
    static void Complexes()
    {
        var s = Fixture(5); s.nexusBuildings.RemoveAll(x => x.type != NexusBuildingType.NexusCore && x.type != NexusBuildingType.TowerGate);
        var arsenal = Add(s, NexusBuildingType.Forge, -2, -2, 2);
        var smith = Add(s, NexusBuildingType.Smithy, -1, -2, 2);
        var carp = Add(s, NexusBuildingType.Carpentry, 0, -2, 2);
        var reinforce = Add(s, NexusBuildingType.ReinforcementFacility, 0, -1, 2);
        Check(NexusBaseRules.AttachedComplex(s, arsenal).Count == 4 && NexusBaseRules.AnnexConnected(s, reinforce), "Chained annex absent");
        Check(NexusBaseRules.TryMove(s, arsenal.instanceId, -3, -3, out _) && carp.gridX == -1 && reinforce.gridZ == -2, "Complex translation not atomic");
        Check(NexusBaseRules.TryMove(s, arsenal.instanceId, -2, -2, 1, out _) && carp.rotationQuarterTurns == 1 && NexusBaseRules.AnnexConnected(s, reinforce), "Group rotation breaks connection");
        string before = JsonUtility.ToJson(s); Check(!NexusBaseRules.TryMove(s, arsenal.instanceId, 0, 0, out _) && before == JsonUtility.ToJson(s), "Rejected move changed state");
        Check(!NexusBaseRules.TryMove(s, arsenal.instanceId, 9, 9, out _), "Group outside platform accepted");
        Check(NexusBaseRules.TryMove(s, arsenal.instanceId, -2, -2, 0, out _), "Restore position failed");
        smith.chiefWorkerId = s.heroes[0].instanceId; carp.chiefWorkerId = s.heroes[1].instanceId; reinforce.chiefWorkerId = s.heroes[2].instanceId;
        int gems = s.gems, xp = s.settlement.accountExperience;
        Check(NexusBaseRules.TryFuseEquipmentWorkshop(s, arsenal.instanceId, out _) && s.gems == gems, "Valid fusion failed");
        var workshop = NexusBaseRules.FindFirst(s, NexusBuildingType.EquipmentWorkshop);
        for (int i = 0; i < 3; i++) Check(NexusStaffingRules.AssignedBuilding(s, s.heroes[i].instanceId) == workshop, "Fusion lost worker " + i);
        SettlementRules.RecordUpgrade(s, workshop); Check(xp == s.settlement.accountExperience, "Fusion duplicates historical upgrade XP");
        var even = Add(s, NexusBuildingType.NexusCore, 3, 3);
        var projected = NexusBaseRules.ProjectComplex(s, even, 2, 2, 1); Check(projected[0].gridX == 2 && projected[0].rotationQuarterTurns == 1, "Even footprint rotation incorrect");
        var dormant = Fixture(); dormant.facilityPerformanceResearchLevel = 0;
        Check(NexusBaseRules.TryPlace(dormant, "TacticsRoom", 99, 99, 0, out _, out _) == false, "Research building bypassed");
        Check(NexusBaseRules.TryPlace(dormant, "MagicResearchLaboratory", 99, 99, 0, out var auto, out _) == false || auto.gridX != 99, "Pre-research manual position bypassed");
    }
    static void Rewards()
    {
        var legacy = V057DomainChecks.Fixture(); var modern = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(legacy)); SettlementRules.Install(modern);
        var a = V057DomainChecks.Run(legacy); var b = V057DomainChecks.Run(modern); a.phase = b.phase = MissionPhase.Victory;
        int expected = CampaignRules.ConstructionMaterialsEarned(b, true), old = legacy.nexusMaterials, prior = modern.nexusMaterials;
        Check(CampaignRules.SettleMission(legacy, out _) && CampaignRules.SettleMission(modern, out _), "Reward settlement failed");
        Check(modern.nexusMaterials - prior == expected * 150 / 100 && legacy.nexusMaterials - old == expected, "+50% construction materials not applied");
        Check(modern.settlement.wheatStock == 0 && modern.gems == legacy.gems && modern.randomState == legacy.randomState, "Tower generated wheat or perturbed gacha RNG");
        var daily = Fixture(); var run = V057DomainChecks.Run(daily); run.isDailyDungeon = true; run.dailyMaterialDelivered = 12;
        run.dailyMaterialKind = RankedMaterialKind.Wood; run.meatCollected = 3; run.phase = MissionPhase.Victory;
        Check(CampaignRules.SettleMission(daily, out _) && daily.settlement.wheatStock == 4 && RankedMaterialRules.Count(daily, RankedMaterialKind.RawMeat, EquipmentRank.F) >= 3, "Daily-only food source absent");
    }
    static void NeedsAndDeterminism()
    {
        var bath = Fixture(); NexusBaseRules.FindFirst(bath, NexusBuildingType.Inn).level = 2;
        foreach (var hero in bath.heroes) { hero.morale = 50; hero.stress = 40; }
        var without = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(bath));
        var bathBuilding = Add(bath, NexusBuildingType.BathHouse, -2, 0); var loungeBuilding = Add(bath, NexusBuildingType.Lounge, -2, -1);
        DormitoryRules.ApplyDailyNeeds(bath, out _); DormitoryRules.ApplyDailyNeeds(without, out _);
        Check(bath.heroes[0].morale == without.heroes[0].morale + 2 && bath.heroes[0].stress == without.heroes[0].stress - 3, "Bath/lounge have no mechanical effect");
        foreach (int level in new[] { 3, 10 })
        {
            bathBuilding.level = loungeBuilding.level = level; bath.campaignDay++; without.campaignDay++;
            foreach (var hero in bath.heroes) { hero.morale = 50; hero.stress = 40; }
            foreach (var hero in without.heroes) { hero.morale = 50; hero.stress = 40; }
            DormitoryRules.ApplyDailyNeeds(bath, out _); DormitoryRules.ApplyDailyNeeds(without, out _);
            Check(bath.heroes[0].morale == without.heroes[0].morale + 2 + (level - 1) / 2 &&
                bath.heroes[0].stress == without.heroes[0].stress - 3 - (level - 1) / 2, "Bath/lounge upgrades have no effect at " + level);
        }
        var origin = V057DomainChecks.Fixture(); origin.heroes[0].origin = "Família aristocrata"; origin.heroes[0].starGrade = 1;
        origin.heroes[1].origin = "Aldeia rural"; origin.heroes[1].profession = "Carpinteiro"; origin.heroes[1].starGrade = 7;
        origin.heroes[1].background = "Pessoa de origem comum"; SettlementRules.Install(origin);
        Check(DormitoryRules.Resident(origin, origin.heroes[0].instanceId).noble && !DormitoryRules.Resident(origin, origin.heroes[1].instanceId).noble, "Privilege incorrectly follows stars instead of origin");
        var local = NexusBaseRules.FindFirst(bath, NexusBuildingType.Inn);
        Check(DormitoryRules.TrySetAccess(bath, null, 0, SettlementAccess.Nobles, out _) && !DormitoryRules.CanAccess(bath, bath.heroes[1], local), "Section restrictions have no effect");
        foreach (int floor in new[] { 1, 5, 10 })
        {
            var old = V057DomainChecks.Fixture(); var modern = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(old)); SettlementRules.Install(modern);
            var a = V057DomainChecks.Run(old, floor); var b = V057DomainChecks.Run(modern, floor);
            Check(MissionReplayRules.Checksum(a) == MissionReplayRules.Checksum(b), "Base changed initial mission " + floor);
            int ticks = 0;
            while ((a.phase == MissionPhase.Active || b.phase == MissionPhase.Active) && ticks++ < 3500)
            { MissionSimulation.Step(a, .05f, 0, 0, false, false, true); MissionSimulation.Step(b, .05f, 0, 0, false, false, true); }
            Check(a.phase == b.phase && MissionReplayRules.Checksum(a) == MissionReplayRules.Checksum(b), "Base changed combat outcome/hash " + floor);
        }
    }
}
