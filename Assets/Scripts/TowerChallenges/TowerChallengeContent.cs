using System;
using UnityEngine;

[Serializable]
public sealed class TowerChallengeDocument
{
    public int schemaVersion;
    public int bossHealthMin, bossHealthMax, bossAttackMin, bossAttackMax, bossDefense;
    public float secondTeamSeconds, thirdTeamSeconds, captureSeconds, blessingSeconds, blessingCooldown;
    public int blessingDamagePercent;
    public float missionSeconds, spawnInterval;
    public int maximumLivingMinions, barrierHealthPercent, barrierAttackPercent;
    public int[] stoneFirstClearFloors;
    public string[] bossPrefixes, bossEpithets, forms, skills, weaknesses;
}

public static class TowerChallengeContent
{
    static TowerChallengeDocument cached;
    public static TowerChallengeDocument Data
    {
        get
        {
            if (cached != null) return cached;
            var asset = Resources.Load<TextAsset>("Content/tower-challenges-v1");
            if (asset == null) throw new InvalidOperationException("Missing tower-challenges-v1 data.");
            cached = JsonUtility.FromJson<TowerChallengeDocument>(asset.text);
            Validate(cached);
            return cached;
        }
    }
    public static void Validate(TowerChallengeDocument value)
    {
        if (value == null || value.schemaVersion != 1 || value.bossHealthMin < 1000 ||
            value.bossHealthMax < value.bossHealthMin || value.bossAttackMin <= 0 || value.bossAttackMax < value.bossAttackMin ||
            value.bossDefense < 0 || value.captureSeconds <= 0 || value.secondTeamSeconds < 0 ||
            value.thirdTeamSeconds < value.secondTeamSeconds || value.blessingSeconds <= 0 ||
            value.blessingCooldown < value.blessingSeconds || value.missionSeconds <= value.thirdTeamSeconds ||
            value.spawnInterval <= 0 || value.maximumLivingMinions < 1 || value.blessingDamagePercent <= 100)
            throw new InvalidOperationException("Invalid tower challenge ranges/schema.");
        Unique(value.bossPrefixes); Unique(value.bossEpithets); Unique(value.forms); Unique(value.skills); Unique(value.weaknesses);
        if (value.stoneFirstClearFloors == null) throw new InvalidOperationException("Missing regeneration drop table.");
        var seen = new System.Collections.Generic.HashSet<int>();
        foreach (int floor in value.stoneFirstClearFloors)
            if (floor < 1 || floor > 100 || !seen.Add(floor)) throw new InvalidOperationException("Invalid stone floor.");
    }
    static void Unique(string[] values)
    {
        if (values == null || values.Length == 0) throw new InvalidOperationException("Empty boss bank.");
        var seen = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        foreach (string value in values)
            if (string.IsNullOrWhiteSpace(value) || !seen.Add(value)) throw new InvalidOperationException("Duplicate/empty boss id.");
    }
}
