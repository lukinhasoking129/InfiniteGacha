using System;
using System.Collections.Generic;

public enum SettlementAccess { Everyone, Commoners, Nobles }
[Flags] public enum SettlementFood { Basics = 1, Meat = 2, Wheat = 4 }

[Serializable] public sealed class SettlementState
{
    public int rulesVersion;
    public int plazaExperience;
    public int accountExperience;
    public int accountLevel = 1;
    public int minimumBuildRadius = 5;
    public int lastNeedsDay;
    public int wheatStock;
    public List<SettlementUpgradeStamp> upgrades = new List<SettlementUpgradeStamp>();
    public List<DormitoryFloorState> floors = new List<DormitoryFloorState>();
    public List<SettlementResidentState> residents = new List<SettlementResidentState>();
    public List<SettlementPolicy> policies = new List<SettlementPolicy>();
    public List<SettlementSectionPolicy> sections = new List<SettlementSectionPolicy>();
}
[Serializable] public sealed class SettlementUpgradeStamp { public string buildingId; public int highestLevel; }
[Serializable] public sealed class DormitoryFloorState
{
    public string buildingId;
    public int floor;
    public int bedQuality = 1;
    public int sofaQuality;
    public SettlementFood food = SettlementFood.Basics | SettlementFood.Meat | SettlementFood.Wheat;
    public SettlementAccess access;
    public string cookHeroId;
}
[Serializable] public sealed class SettlementResidentState
{
    public string heroId, buildingId;
    public int floor;
    public bool noble;
    public int effort;
    public string reactionKey;
}
[Serializable] public sealed class SettlementPolicy { public string buildingId; public SettlementAccess access; }
[Serializable] public sealed class SettlementSectionPolicy { public int section; public SettlementAccess access; }

[Serializable] public sealed class SettlementContentDocument
{
    public int schemaVersion;
    public int upgradeXpPerLevel;
    public int[] accountXpThresholds;
    public int[] dormitoryCapacity;
    public int[] dormitoryFloors;
    public int[] sectionUnlockLevels;
    public int[] sectionX;
    public int[] sectionZ;
    public int sectionRadius;
    public int materialsRewardPercent;
    public int furnitureMaterials;
    public int bathMoraleBase;
    public int loungeStressBase;
    public int wellbeingLevelsPerStep;
    public string[] nobleTerms;
    public SettlementUnlockRecord[] unlocks;
}
[Serializable] public sealed class SettlementUnlockRecord { public string buildingId; public int researchLevel; }

public static class SettlementContent
{
    static SettlementContentDocument data;
    public static SettlementContentDocument Data => data ?? (data = ContentCatalogLoader.Load<SettlementContentDocument>("Content/v1/settlement", 1));
    public static void Validate(SettlementContentDocument value)
    {
        if (value == null || value.schemaVersion != 1 || value.upgradeXpPerLevel <= 0 ||
            value.dormitoryCapacity == null || value.dormitoryCapacity.Length != 10 ||
            value.dormitoryFloors == null || value.dormitoryFloors.Length != 10 ||
            value.accountXpThresholds == null || value.accountXpThresholds.Length != 10 ||
            value.sectionUnlockLevels == null || value.sectionX == null || value.sectionZ == null ||
            value.sectionUnlockLevels.Length != value.sectionX.Length || value.sectionX.Length != value.sectionZ.Length ||
            value.sectionRadius < 3 || value.materialsRewardPercent < 100 || value.unlocks == null || value.nobleTerms == null ||
            value.bathMoraleBase <= 0 || value.loungeStressBase <= 0 || value.wellbeingLevelsPerStep < 1 || value.wellbeingLevelsPerStep > 10)
            throw new InvalidOperationException("Settlement: invalid schema/budget.");
        for (int i = 0; i < 10; i++)
            if (value.dormitoryCapacity[i] < 10 || value.dormitoryFloors[i] < 1 || value.dormitoryFloors[i] > 5 ||
                (i > 0 && (value.dormitoryCapacity[i] < value.dormitoryCapacity[i - 1] || value.accountXpThresholds[i] <= value.accountXpThresholds[i - 1])))
                throw new InvalidOperationException("Settlement: invalid progression curve.");
        if (value.dormitoryCapacity[2] < 40 || value.dormitoryCapacity[2] > 50 || value.dormitoryFloors[2] < 2)
            throw new InvalidOperationException("Settlement: level 3 requires two floors and 40–50 beds.");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in value.unlocks)
            if (entry == null || !ids.Add(entry.buildingId) || NexusBuildingCatalog.Get(entry.buildingId) == null || entry.researchLevel < 1 || entry.researchLevel > 10)
                throw new InvalidOperationException("Settlement: orphan/duplicate unlock.");
    }
}
