using System;
using System.Collections.Generic;

/// <summary>Account progression. Never steps combat or consumes campaign randomness.</summary>
public static class SettlementRules
{
    public static bool Enabled(GameSaveData save) => save?.settlement?.rulesVersion == 1;
    public static bool CustomizerUnlocked(GameSaveData save) => !Enabled(save) || save.facilityPerformanceResearchLevel >= 1;
    public static void Install(GameSaveData save)
    {
        if (save == null) return;
        if (save.settlement != null && save.settlement.rulesVersion > 1) return;
        if (Enabled(save)) { Normalize(save); return; }
        NexusBaseRules.EnsureLayout(save);
        int priorLevel = NexusBaseRules.CoreLevel(save);
        var state = new SettlementState { rulesVersion = 1, accountLevel = 1,
            minimumBuildRadius = NexusBaseRules.BuildRadius(save), lastNeedsDay = save.lastHousingEvaluationDay };
        save.settlement = state;
        // Existing upgrades are credited once; no currency, building, worker, seed or replay is removed.
        foreach (var building in save.nexusBuildings)
        {
            if (building == null) continue;
            state.upgrades.Add(new SettlementUpgradeStamp { buildingId = building.instanceId, highestLevel = building.level });
            if (CountsForPlaza(building)) for (int level = 2; level <= building.level; level++)
                state.plazaExperience += UpgradeXp(building, level);
        }
        state.accountExperience = state.plazaExperience;
        // Legacy account floors are retained; the new majority rule never downgrades a purchased center.
        var plaza = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        if (plaza != null) plaza.level = priorLevel;
        Normalize(save);
    }
    public static void Normalize(GameSaveData save)
    {
        if (!Enabled(save)) return;
        var state = save.settlement;
        if (state.upgrades == null) state.upgrades = new List<SettlementUpgradeStamp>();
        if (state.floors == null) state.floors = new List<DormitoryFloorState>();
        if (state.residents == null) state.residents = new List<SettlementResidentState>();
        if (state.policies == null) state.policies = new List<SettlementPolicy>();
        if (state.sections == null) state.sections = new List<SettlementSectionPolicy>();
        state.minimumBuildRadius = Math.Max(5, Math.Min(9, state.minimumBuildRadius));
        state.accountExperience = Math.Max(0, state.accountExperience);
        state.plazaExperience = Math.Max(0, state.plazaExperience);
        state.accountLevel = Math.Max(1, Math.Min(10, state.accountLevel));
        while (state.accountLevel < 10 && state.accountExperience >= SettlementContent.Data.accountXpThresholds[state.accountLevel]) state.accountLevel++;
        EvaluatePlaza(save);
        DormitoryRules.Normalize(save);
    }
    public static bool CountsForPlaza(NexusBuildingState building) => building != null && building.type != NexusBuildingType.NexusCore &&
        building.type != NexusBuildingType.TowerGate && !NexusBuildingCatalog.IsRetired(building.type);
    public static int UpgradeXp(NexusBuildingState building, int level) => SettlementContent.Data.upgradeXpPerLevel * level *
        (building.type == NexusBuildingType.EquipmentWorkshop ? 4 : building.type == NexusBuildingType.MagicHall ? 3 : 1);
    public static void RecordUpgrade(GameSaveData save, NexusBuildingState building)
    {
        if (!Enabled(save) || !CountsForPlaza(building)) return;
        var state = save.settlement;
        var stamp = state.upgrades.Find(x => x != null && x.buildingId == building.instanceId);
        if (stamp == null) { stamp = new SettlementUpgradeStamp { buildingId = building.instanceId, highestLevel = 1 }; state.upgrades.Add(stamp); }
        for (int level = stamp.highestLevel + 1; level <= building.level; level++)
        { int xp = UpgradeXp(building, level); state.plazaExperience += xp; state.accountExperience += xp; }
        stamp.highestLevel = Math.Max(stamp.highestLevel, building.level);
        Normalize(save);
    }
    public static int RequiredInstallations(GameSaveData save, int target)
    {
        int total = 0;
        foreach (var b in save.nexusBuildings) if (CountsForPlaza(b)) total++;
        return target == 2 ? (total + 1) / 2 : total / 2 + 1;
    }
    public static int UpgradedInstallations(GameSaveData save, int target)
    { int count = 0; foreach (var b in save.nexusBuildings) if (CountsForPlaza(b) && b.level >= target) count++; return count; }
    static void EvaluatePlaza(GameSaveData save)
    {
        var plaza = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        if (plaza == null) return;
        while (plaza.level < 10 && RequiredInstallations(save, plaza.level + 1) > 0 &&
            UpgradedInstallations(save, plaza.level + 1) >= RequiredInstallations(save, plaza.level + 1))
        { plaza.level++; GameEventBus.Publish(new BuildingUpgraded(plaza.instanceId, plaza.type, plaza.level)); }
    }
    public static int MaximumInstallationLevel(GameSaveData save) => Math.Min(10, NexusBaseRules.CoreLevel(save) + (Enabled(save) ? 1 : 0));
    public static bool CanBuild(GameSaveData save, string id, out string message)
    {
        message = "";
        if (!Enabled(save)) return true;
        // Grandfathered buildings always keep their function, staff and upgrade path.
        foreach (var unlock in SettlementContent.Data.unlocks)
            if (unlock.buildingId == id && save.facilityPerformanceResearchLevel < unlock.researchLevel)
            { message = SettlementText.Format("settlement.researchRequired", "level", unlock.researchLevel); return false; }
        return true;
    }
    public static int SectionCount(GameSaveData save)
    {
        if (!Enabled(save)) return 1;
        int count = 1;
        foreach (int level in SettlementContent.Data.sectionUnlockLevels) if (save.settlement.accountLevel >= level) count++;
        return Math.Min(SettlementContent.Data.sectionUnlockLevels.Length, count - 1);
    }
    public static int SectionAt(GameSaveData save, int x, int z)
    {
        int radius = Math.Max(NexusBaseRules.BuildRadiusForCore(NexusBaseRules.CoreLevel(save)), Enabled(save) ? save.settlement.minimumBuildRadius : 5);
        if (x * x + z * z <= radius * radius + radius / 2 && Math.Abs(x) <= radius && Math.Abs(z) <= radius) return 0;
        if (!Enabled(save)) return -1;
        var data = SettlementContent.Data;
        for (int i = 1; i < SectionCount(save); i++)
        { int dx = x - data.sectionX[i], dz = z - data.sectionZ[i]; if (dx * dx + dz * dz <= data.sectionRadius * data.sectionRadius) return i; }
        return -1;
    }
    public static bool IsWalkableArea(GameSaveData save, int x, int z)
    {
        if (SectionAt(save, x, z) >= 0) return true;
        if (!Enabled(save)) return false;
        if (SectionCount(save) > 1 && Math.Abs(x) <= 1 && z >= 5 && z <= 14) return true;
        return SectionCount(save) > 2 && Math.Abs(z) <= 1 && x >= 5 && x <= 14;
    }
    public static int FoodWheat(GameSaveData save) => Enabled(save) ? save.settlement.wheatStock : 0;
}

public static class SettlementText
{
    public static string Get(string key) => GameText.Get(key);
    public static string Format(string key, string name, object value) => GameText.Get(key, new TextArgument(name, value));
}
