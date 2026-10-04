using System;
using System.Collections.Generic;

public enum HeroDeathCause { Unknown, FatalWound, Hemorrhage, BleedOut, FriendlyFire, SpecialMissionFailure, TotalAnnihilation }
public enum MemorialEquipmentState { AwaitingCollection, Collected, Lost, LegacyRetained }
[Flags]
public enum KillingAversion { None = 0, Humans = 1, Animals = 2, All = 4 }

/// A historical snapshot, never a recruitable or resurrectable hero.
[Serializable]
public sealed class HeroMemorialRecord
{
    public string id, heroId, name, heroClass, causeText, teamName;
    public int stars, floor, campaignDay;
    public long deathUtcTicks;
    public HeroDeathCause cause;
    public HeroInstance appearanceSnapshot;
    public string relicId, relicName, relicDescription;
    public int relicSeed;
    public int relicCompositionVersion;
    public string relicWord,relicMark,relicMemory,relicPromise;
    public string survivingCarrierId;
    public MemorialEquipmentState equipmentState;
    public List<EquipmentInstance> equipment = new List<EquipmentInstance>();
    public List<CargoItemInstance> cargo = new List<CargoItemInstance>();
    public List<PotionInstance> consumables = new List<PotionInstance>();
    public bool legacyRecord;
    public bool tributeSeen;
}

public readonly struct MemorialTributeStarted
{
    public readonly string heroId, relicId;
    public MemorialTributeStarted(string heroId, string relicId) { this.heroId = heroId; this.relicId = relicId; }
}

public readonly struct MemorialEquipmentCollected
{
    public readonly string heroId;
    public readonly int count;
    public MemorialEquipmentCollected(string heroId, int count) { this.heroId = heroId; this.count = count; }
}
