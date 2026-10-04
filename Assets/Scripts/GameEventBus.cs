using System;
using UnityEngine;

/// <summary>
/// Notification-only bridge from gameplay to presentation. Subscriptions may
/// allocate; the normal Publish path does not allocate, box or enumerate a copy.
/// Listeners must not mutate campaign state or consume its deterministic RNG.
/// </summary>
public static class GameEventBus
{
    sealed class Listener<T> where T : struct
    {
        internal readonly Action<T> callback;
        internal Listener<T> next;
        internal Listener(Action<T> callback, Listener<T> next)
        { this.callback = callback; this.next = next; }
    }

    static class Channel<T> where T : struct
    {
        internal static Listener<T> first;
    }

    public static void Subscribe<T>(Action<T> callback) where T : struct
    {
        if (callback == null) throw new ArgumentNullException(nameof(callback));
        Channel<T>.first = new Listener<T>(callback, Channel<T>.first);
    }

    public static void Unsubscribe<T>(Action<T> callback) where T : struct
    {
        Listener<T> previous = null;
        for (Listener<T> node = Channel<T>.first; node != null; node = node.next)
        {
            if (node.callback != callback) { previous = node; continue; }
            if (previous == null) Channel<T>.first = node.next;
            else previous.next = node.next;
            return;
        }
    }

    public static void Publish<T>(T value) where T : struct
    {
        for (Listener<T> node = Channel<T>.first; node != null;)
        {
            Listener<T> next = node.next;
            try { node.callback(value); }
            catch (Exception error) { Debug.LogException(error); }
            node = next;
        }
    }
}

public readonly struct HeroHit
{
    public readonly int floor, damage;
    public readonly string attackerId, victimId;
    public HeroHit(int floor, string attackerId, string victimId, int damage)
    { this.floor = floor; this.attackerId = attackerId; this.victimId = victimId; this.damage = damage; }
}
public readonly struct HeroDamaged
{
    public readonly int floor, damage, healthRemaining;
    public readonly string heroId;
    public HeroDamaged(int floor, string heroId, int damage, int healthRemaining)
    { this.floor = floor; this.heroId = heroId; this.damage = damage; this.healthRemaining = healthRemaining; }
}
public readonly struct HeroDied
{
    public readonly int floor;
    public readonly string heroId;
    public HeroDied(int floor, string heroId) { this.floor = floor; this.heroId = heroId; }
}
public readonly struct HeroNearDeath
{
    public readonly int floor;
    public readonly string heroId;
    public HeroNearDeath(int floor, string heroId) { this.floor = floor; this.heroId = heroId; }
}
public readonly struct SkillCast
{
    public readonly int floor;
    public readonly string casterId, skillName;
    public SkillCast(int floor, string casterId, string skillName)
    { this.floor = floor; this.casterId = casterId; this.skillName = skillName; }
}
public readonly struct SkillAwakened
{
    public readonly string heroId, skillId;
    public SkillAwakened(string heroId, string skillId) { this.heroId = heroId; this.skillId = skillId; }
}

public readonly struct SkillCombined
{
    public readonly string heroId, skillId;
    public SkillCombined(string heroId,string skillId){this.heroId=heroId;this.skillId=skillId;}
}
public readonly struct CriticalHit
{
    public readonly int floor, damage;
    public readonly string attackerId, victimId;
    public CriticalHit(int floor, string attackerId, string victimId, int damage)
    { this.floor = floor; this.attackerId = attackerId; this.victimId = victimId; this.damage = damage; }
}
public readonly struct ObjectiveProgress
{
    public readonly int floor, stage;
    public readonly float progress;
    public ObjectiveProgress(int floor, int stage, float progress)
    { this.floor = floor; this.stage = stage; this.progress = progress; }
}
public readonly struct FloorEntered
{
    public readonly int floor;
    public FloorEntered(int floor) { this.floor = floor; }
}
public readonly struct FloorCleared
{
    public readonly int floor;
    public FloorCleared(int floor) { this.floor = floor; }
}
public readonly struct FloorFailed
{
    public readonly int floor;
    public FloorFailed(int floor) { this.floor = floor; }
}
public readonly struct SummonStarted
{
    public readonly SummonTier tier;
    public readonly int count;
    public SummonStarted(SummonTier tier, int count) { this.tier = tier; this.count = count; }
}
public readonly struct SummonRevealed
{
    public readonly string heroId;
    public readonly int rarity;
    public SummonRevealed(string heroId, int rarity) { this.heroId = heroId; this.rarity = rarity; }
}
public readonly struct ItemCrafted
{
    public readonly string itemId;
    public readonly CraftingResultGrade quality;
    public ItemCrafted(string itemId, CraftingResultGrade quality)
    { this.itemId = itemId; this.quality = quality; }
}
public readonly struct BuildingUpgraded
{
    public readonly string buildingId;
    public readonly NexusBuildingType type;
    public readonly int level;
    public BuildingUpgraded(string buildingId, NexusBuildingType type, int level)
    { this.buildingId = buildingId; this.type = type; this.level = level; }
}
public readonly struct UiClick
{
    public readonly string controlId;
    public UiClick(string controlId) { this.controlId = controlId; }
}
public readonly struct UiConfirm
{
    public readonly string actionId;
    public UiConfirm(string actionId) { this.actionId = actionId; }
}
public readonly struct HeroFavoriteChanged
{
    public readonly string heroId;
    public readonly bool favorite;
    public HeroFavoriteChanged(string heroId, bool favorite)
    { this.heroId = heroId; this.favorite = favorite; }
}
public readonly struct TutorialStepCompleted
{
    public readonly TutorialStage stage;
    public TutorialStepCompleted(TutorialStage stage) { this.stage = stage; }
}
public readonly struct AchievementUnlocked
{
    public readonly string achievementId;
    public AchievementUnlocked(string achievementId) { this.achievementId = achievementId; }
}
public readonly struct GemSpent
{
    public readonly int amount;
    public readonly string source;
    public GemSpent(int amount, string source) { this.amount = amount; this.source = source; }
}
public readonly struct FtueMetricRecorded
{
    public readonly string step, outcome;
    public readonly float seconds;
    public FtueMetricRecorded(string step, string outcome, float seconds) { this.step = step; this.outcome = outcome; this.seconds = seconds; }
}
