using System;
using System.Collections.Generic;
using UnityEngine;

/// The domain broadcasts facts; this adapter chooses presentation cues without affecting rules.
public sealed partial class GameAudioEventRouter : MonoBehaviour
{
    GachaUI owner;
    bool subscribed;
    readonly HashSet<string> announcedDeaths = new HashSet<string>(128, StringComparer.Ordinal);
    public void Initialize(GachaUI value) { owner = value; OnEnable(); }
    void OnEnable()
    {
        if (subscribed) return; subscribed = true;
        GameEventBus.Subscribe<HeroHit>(Hit); GameEventBus.Subscribe<HeroDamaged>(Damaged);
        GameEventBus.Subscribe<HeroDied>(Died); GameEventBus.Subscribe<HeroNearDeath>(NearDeath);
        GameEventBus.Subscribe<SkillCast>(Cast); GameEventBus.Subscribe<SkillAwakened>(Awakened);
        GameEventBus.Subscribe<CriticalHit>(Critical); GameEventBus.Subscribe<ObjectiveProgress>(Progress);
        GameEventBus.Subscribe<FloorEntered>(Entered); GameEventBus.Subscribe<FloorCleared>(Cleared);
        GameEventBus.Subscribe<FloorFailed>(Failed); GameEventBus.Subscribe<SummonStarted>(Summon);
        GameEventBus.Subscribe<SummonRevealed>(ObservedReveal); GameEventBus.Subscribe<SummonPresentationCue>(Reveal);
        GameEventBus.Subscribe<ItemCrafted>(Crafted); GameEventBus.Subscribe<BuildingUpgraded>(Upgraded);
        GameEventBus.Subscribe<UiClick>(Click); GameEventBus.Subscribe<UiConfirm>(Confirm);
        GameEventBus.Subscribe<HeroFavoriteChanged>(Favorite); GameEventBus.Subscribe<TutorialStepCompleted>(Tutorial);
        GameEventBus.Subscribe<AchievementUnlocked>(Achievement); GameEventBus.Subscribe<CraftingAudioFeedback>(CraftFeedback);
        GameEventBus.Subscribe<KitchenPrepared>(Cook); GameEventBus.Subscribe<BuildingCompleted>(Built);
        GameEventBus.Subscribe<DivineBlessingObserved>(Blessing);
        GameEventBus.Subscribe<EquipmentSummonPresentationStarted>(ItemSummon);
        GameEventBus.Subscribe<EquipmentSummonPresentationCue>(ItemReveal);
    }
    void OnDisable()
    {
        ClearPending();
        if (!subscribed) return; subscribed = false;
        GameEventBus.Unsubscribe<HeroHit>(Hit); GameEventBus.Unsubscribe<HeroDamaged>(Damaged);
        GameEventBus.Unsubscribe<HeroDied>(Died); GameEventBus.Unsubscribe<HeroNearDeath>(NearDeath);
        GameEventBus.Unsubscribe<SkillCast>(Cast); GameEventBus.Unsubscribe<SkillAwakened>(Awakened);
        GameEventBus.Unsubscribe<CriticalHit>(Critical); GameEventBus.Unsubscribe<ObjectiveProgress>(Progress);
        GameEventBus.Unsubscribe<FloorEntered>(Entered); GameEventBus.Unsubscribe<FloorCleared>(Cleared);
        GameEventBus.Unsubscribe<FloorFailed>(Failed); GameEventBus.Unsubscribe<SummonStarted>(Summon);
        GameEventBus.Unsubscribe<SummonRevealed>(ObservedReveal); GameEventBus.Unsubscribe<SummonPresentationCue>(Reveal);
        GameEventBus.Unsubscribe<ItemCrafted>(Crafted); GameEventBus.Unsubscribe<BuildingUpgraded>(Upgraded);
        GameEventBus.Unsubscribe<UiClick>(Click); GameEventBus.Unsubscribe<UiConfirm>(Confirm);
        GameEventBus.Unsubscribe<HeroFavoriteChanged>(Favorite); GameEventBus.Unsubscribe<TutorialStepCompleted>(Tutorial);
        GameEventBus.Unsubscribe<AchievementUnlocked>(Achievement); GameEventBus.Unsubscribe<CraftingAudioFeedback>(CraftFeedback);
        GameEventBus.Unsubscribe<KitchenPrepared>(Cook); GameEventBus.Unsubscribe<BuildingCompleted>(Built);
        GameEventBus.Unsubscribe<DivineBlessingObserved>(Blessing);
        GameEventBus.Unsubscribe<EquipmentSummonPresentationStarted>(ItemSummon);
        GameEventBus.Unsubscribe<EquipmentSummonPresentationCue>(ItemReveal);
    }
    void OnDestroy() { OnDisable(); }
    CombatUnit Unit(string id)
    {
        MissionRun run = owner == null || owner.Expedition == null ? GameSaveService.Current.activeMission : owner.Expedition.Run;
        if (run == null || id == null) return null;
        foreach (CombatUnit unit in run.heroes) if (unit.id == id) return unit;
        foreach (CombatUnit unit in run.enemies) if (unit.id == id) return unit;
        return null;
    }
    void Cue(string id, string actor = null, GameAudioRole role = GameAudioRole.Auto,
        float gain = 1, float pitch = 1, float duration = 0, float offset = 0)
    {
        if (id == null) return;
        Vector3 position = CuePosition(actor, out bool positional);
        GameEventBus.Publish(new AudioCueRequested(id, position, positional, role, actor, gain, pitch, duration, offset));
    }
    Vector3 CuePosition(string actor, out bool positional)
    {
#if UNITY_EDITOR
        if(owner==null&&validationArena!=null&&actor!=null)
        { positional=true; return validationArena.AudioPosition(actor); }
#endif
        positional = actor != null && owner != null && owner.Expedition != null && owner.Expedition.ArenaOpen;
        return positional ? owner.Expedition.AudioPosition(actor) : Vector3.zero;
    }
    void Reaction(string id, HeroReactionKind kind) { var unit = Unit(id); if (unit == null || !unit.enemy) GameEventBus.Publish(new HeroReactionRequested(id, kind)); }
    void Hit(HeroHit e)
    {
        QueueHit(e);
    }
    void Damaged(HeroDamaged e) { QueueDamage(e); }
    void Died(HeroDied e) { if (!announcedDeaths.Add(e.heroId)) return; Cue("combat.death", e.heroId); Reaction(e.heroId, HeroReactionKind.Death); }
    void NearDeath(HeroNearDeath e) { Cue("combat.near-death", e.heroId); Reaction(e.heroId, HeroReactionKind.Pain); }
    void Cast(SkillCast e)
    {
        MagicAffinity affinity = MagicAffinity.None;
        foreach (var hero in GameSaveService.Current.heroes) if (hero.instanceId == e.casterId) { affinity = hero.magicAffinity; break; }
        Cue(GameAudioMappings.ElementCue(affinity), e.casterId);
    }
    void Awakened(SkillAwakened e) { Cue("skill.awakened", e.heroId); }
    void Critical(CriticalHit e) { UpgradeCritical(e); }
    void Progress(ObjectiveProgress e) { if (e.progress >= 1) Cue("mission.progress"); }
    void Entered(FloorEntered e) { ClearPending(); announcedDeaths.Clear(); Cue("mission.enter"); }
    void Cleared(FloorCleared e)
    {
        Cue("mission.victory"); GameEventBus.Publish(new MusicStateRequested(GameMusicState.Victory));
        var run = owner == null || owner.Expedition == null ? null : owner.Expedition.Run;
        if (run != null) foreach (var hero in run.heroes) if (!hero.dead) Reaction(hero.id, HeroReactionKind.Victory);
    }
    void Failed(FloorFailed e) { Cue("mission.defeat"); GameEventBus.Publish(new MusicStateRequested(GameMusicState.Defeat)); }
    void Summon(SummonStarted e) { Cue("summon.portal"); GameEventBus.Publish(new MusicStateRequested(GameMusicState.Summon)); }
    void ObservedReveal(SummonRevealed e)
    {
        // A visible ceremony emits SummonPresentationCue at the real reveal, not at the RNG roll.
        if (owner == null) Cue(GameAudioMappings.RarityCue(e.rarity));
    }
    void Reveal(SummonPresentationCue e) { Cue(GameAudioMappings.RarityCue(e.rarity)); }
    void ItemSummon(EquipmentSummonPresentationStarted e) { Cue("summon.portal"); GameEventBus.Publish(new MusicStateRequested(GameMusicState.Summon)); }
    void ItemReveal(EquipmentSummonPresentationCue e) { Cue(GameAudioMappings.RarityCue(Math.Min(7,(int)e.rank+1))); }
    void Crafted(ItemCrafted e) { Cue(e.quality == CraftingResultGrade.TotalFailure ? "craft.failure" : e.quality == CraftingResultGrade.SuperSuccess ? "craft.excellent" : "craft.success"); }
    void Upgraded(BuildingUpgraded e) { Cue("building.upgrade"); }
    void Click(UiClick e) { Cue(GameAudioMappings.UiCue(e.controlId)); }
    void Confirm(UiConfirm e) { Cue("ui.confirm"); }
    void Favorite(HeroFavoriteChanged e) { Cue("ui.favorite"); }
    void Tutorial(TutorialStepCompleted e) { Cue("tutorial.complete"); }
    void Achievement(AchievementUnlocked e) { Cue("achievement.unlock"); }
    void CraftFeedback(CraftingAudioFeedback e) { Cue(e.success ? (e.rhythm ? "craft.rhythm-good" : "craft.hammer") : "craft.rhythm-bad"); }
    void Cook(KitchenPrepared e) { Cue("kitchen.prepare"); }
    void Built(BuildingCompleted e) { Cue("building.complete"); }
    void Blessing(DivineBlessingObserved e) { Cue("divine.blessing"); }
}
