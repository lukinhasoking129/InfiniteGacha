using System;
using System.Collections.Generic;

[Serializable]
public sealed class TowerChallengeSave
{
    public int rulesVersion;
    public int regenerationStones;
    public int regenerationStonesSpent;
    public UniqueBossDefinition floor20Boss;
    public bool guardianIdentified;
    public List<RegenerationRequest> requests = new List<RegenerationRequest>();
}

[Serializable]
public sealed class RegenerationRequest
{
    public string heroId;
    public int floor;
    public bool watch;
    public bool fulfilled;
}

[Serializable]
public sealed class UniqueBossDefinition
{
    public int schemaVersion = 1;
    public int seed;
    public string name;
    public string formId;
    public string skillId;
    public string weaknessId;
    public int health, attack, defense, level;
    public int visualSeed;
}

[Serializable]
public sealed class EncounterTeamState
{
    public int firstHero, count, presetIndex;
    public bool deployed;
    public float deployedAt;
    public int assignment; // 0 boss; 1 immunity; 2 ward/divine statue.
}

[Serializable]
public sealed class EncounterCapturePoint
{
    public string id;
    public float x, z, progress;
    public bool captured;
    public bool contested;
}

[Serializable]
public sealed class ObjectiveImmunityState
{
    public string targetId;
    public string causeKey;
    public int damageMask = 7; // physical=1, elemental=2, divine=4.
    public List<string> requiredPointIds = new List<string>();
    public int blockedHits;
}

[Serializable]
public sealed class MissionPoisonState
{
    public bool weaponCoating;
    public string unitId;
    public string sourceId;
    public float remaining, pulse;
    public int damage;
}

/// Versioned state only for new missions; null in every pre-v058 replay.
[Serializable]
public sealed class TowerEncounterState
{
    public int version;
    public bool floor20;
    public UniqueBossDefinition boss;
    public string bossId;
    public int phase = 1, spawnSequence;
    public float nextSpawnAt = 20, blessingRemaining, nextBlessingAt;
    public int blessingsUsed, patternIndex, wrongPatterns;
    public List<int> blessingPattern = new List<int>();
    public List<EncounterTeamState> teams = new List<EncounterTeamState>();
    public List<EncounterCapturePoint> points = new List<EncounterCapturePoint>();
    public List<ObjectiveImmunityState> immunities = new List<ObjectiveImmunityState>();
    public List<MissionPoisonState> poisons = new List<MissionPoisonState>();
    public bool hiddenTarget, targetFound, targetJoined;
    public CombatUnit protectedNpc;
    public MissionObjectiveType originalObjective;
    public int originalStage;
}
