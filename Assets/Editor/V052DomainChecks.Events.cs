using System;

public static partial class V052DomainChecks
{
    static void VerifyEventRouting()
    {
        int rng = GameSaveService.Current.randomState;
        CueFor(new HeroHit(1, "p12-router", "target", 8), "weapon.sword");
        CueFor(new HeroDamaged(1, "p12-router", 8, 90), "combat.damage");
        CueFor(new HeroDied(1, "p12-router"), "combat.death");
        CueFor(new HeroNearDeath(1, "p12-router"), "combat.near-death");
        CueFor(new SkillCast(1, "p12-router", "test"), "skill.neutral");
        CueFor(new SkillAwakened("p12-router", "test"), "skill.awakened");
        CueFor(new CriticalHit(1, "p12-router", "target", 8), "combat.critical");
        CueFor(new ObjectiveProgress(1, 1, 1), "mission.progress");
        CueFor(new FloorEntered(1), "mission.enter");
        CueFor(new FloorCleared(1), "mission.victory");
        CueFor(new FloorFailed(1), "mission.defeat");
        CueFor(new SummonStarted(SummonTier.Standard, 1), "summon.portal");
        CueFor(new SummonRevealed("p12-router", 7), "summon.diamond");
        CueFor(new ItemCrafted("test", CraftingResultGrade.SuperSuccess), "craft.excellent");
        CueFor(new BuildingUpgraded("test", (NexusBuildingType)0, 2), "building.upgrade");
        CueFor(new UiClick("TabAudio"), "ui.tab");
        CueFor(new UiConfirm("test"), "ui.confirm");
        CueFor(new HeroFavoriteChanged("p12-router", true), "ui.favorite");
        CueFor(new TutorialStepCompleted((TutorialStage)0), "tutorial.complete");
        CueFor(new AchievementUnlocked("test"), "achievement.unlock");
        CueFor(new BuildingCompleted(), "building.complete");
        CueFor(new KitchenPrepared(), "kitchen.prepare");
        CueFor(new DivineBlessingObserved(), "divine.blessing");
        CueFor(new CraftingAudioFeedback(true, true), "craft.rhythm-good");
        VerifyUiEmission();
        Check(GameSaveService.Current.randomState == rng, "P02 audio mapping consumed campaign RNG");
    }
    static void VerifyUiEmission()
    {
        var go = new UnityEngine.GameObject("TabAudio", typeof(UnityEngine.RectTransform), typeof(UnityEngine.UI.Button));
        var button = go.GetComponent<UnityEngine.UI.Button>(); var emitter = go.AddComponent<GameAudioUiEmitter>();
        emitter.SendMessage("Awake"); int clicks = 0, requests = 0; string cue = null;
        Action<UiClick> clicked = value => clicks++;
        Action<AudioCueRequested> requested = value => { requests++; cue = value.id; };
        GameEventBus.Subscribe(clicked); GameEventBus.Subscribe(requested);
        try
        {
            emitter.OnSubmit(null);
            Check(clicks == 0 && requests == 1 && cue == "ui.tab", "Audio fallback duplicated a UI fact or mapped the wrong cue");
            button.onClick.AddListener(() => GameEventBus.Publish(new UiClick(go.name)));
            button.onClick.Invoke(); emitter.OnSubmit(null);
            Check(clicks == 1, "Builder plus audio emitter dispatched duplicate UiClick facts");
            button.interactable = false; emitter.OnSubmit(null);
            Check(cue == "ui.deny" && clicks == 1, "Disabled button did not deny without claiming a UI action");
            Check(GameAudioMappings.UiCue("ConfirmAudio") == "ui.confirm", "Confirmation cue mapping changed");
            Check(GameAudioMappings.UiCue(null) == "ui.click", "Generic cue mapping changed");
        }
        finally { GameEventBus.Unsubscribe(clicked); GameEventBus.Unsubscribe(requested); UnityEngine.Object.DestroyImmediate(go); }
    }
    static void CueFor<T>(T value, string expected) where T : struct
    {
        bool observed = false;
        Action<AudioCueRequested> listener = cue => observed |= cue.id == expected;
        GameEventBus.Subscribe(listener);
        try { GameEventBus.Publish(value); Check(observed, typeof(T).Name + " did not map to " + expected); }
        finally { GameEventBus.Unsubscribe(listener); }
    }
}
