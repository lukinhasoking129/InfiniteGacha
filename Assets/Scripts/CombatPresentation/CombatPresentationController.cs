using System;
using UnityEngine;

/// Read-only display subscriber. All buffers and render objects are allocated at startup.
[DefaultExecutionOrder(-80)]
public sealed partial class CombatPresentationController : MonoBehaviour
{
    public static CombatPresentationController Instance { get; private set; }
    public CombatFxProfile Profile { get; private set; }
    public IPresentationTime TimeSource { get; private set; } = new PresentationTime();
    public int SpawnedThisFrame { get; private set; }
    public int PeakSpawnedPerFrame { get; private set; }
    public int PeakParticles { get; private set; }
    public int DroppedParticles { get; private set; }
    public int DroppedEvents { get; private set; }
    public int ProcessedHits { get; private set; }
    public int DramaCount { get; private set; }
    public int ActiveParticles { get; private set; }
    public int ActiveNumbers { get; private set; }
    public bool MobileBudget { get; private set; }
    public int ParticleLimit => MobileBudget ? Profile.mobileParticles : Profile.pcParticles;
    public int FrameSpawnLimit => MobileBudget ? Profile.mobileSpawnPerFrame : Profile.pcSpawnPerFrame;
    GachaUI owner;
    ExpeditionArenaView arena;
    MissionRun run;
    Camera cameraView, offsetCamera;
    Vector3 baseCameraPosition;
    float baseCameraFov, baseCameraSize;
    bool offsetApplied, subscribed, wasVisible, presentationPaused;
    float shakeRemaining, shakeStrength, dramaRemaining, nextDrama, realClock;
    uint presentationRandom = 0x530b3;
    readonly CombatPresentationPreferences defaultPreferences = new CombatPresentationPreferences();
    CombatPresentationPreferences Preferences => GameSaveService.Current.combatPresentation ?? defaultPreferences;
    public bool EffectsEnabled => Preferences.enabled;
    public bool ReducedFlashes => Preferences.reduceFlashes || PlayerAccessibility.ReduceMotion;
    public bool ReducedShake => Preferences.reduceShake || PlayerAccessibility.ReduceMotion;

    public static CombatPresentationController Create(GachaUI ui)
    {
        if (Instance != null) return Instance;
        var go = new GameObject("CombatPresentationP13"); var value = go.AddComponent<CombatPresentationController>();
        value.Initialize(ui, Resources.Load<CombatFxProfile>("CombatPresentation/Profile"), Application.isMobilePlatform);
        return value;
    }
    public void Initialize(GachaUI ui, CombatFxProfile profile, bool mobile)
    {
        if (Profile != null) return;
        if (profile == null || profile.schema != 1) throw new InvalidOperationException("Combat presentation profile missing or incompatible");
        owner = ui; Profile = profile; MobileBudget = mobile; Instance = this;
        arena = ui == null ? null : ui.GetComponent<ExpeditionArenaView>();
        pending = new DisplayEvent[Mathf.Clamp(profile.queueCapacity, 16, 1024)];
        BuildPools(); BuildWeaponStrokes(); Subscribe(); ObserveSkills();
    }
    public void BindForValidation(ExpeditionArenaView view, MissionRun mission, Camera camera)
    { arena = view; run = mission; cameraView = camera; }
    public void TickForValidation(float delta,bool paused=false)
    {
        RestoreCamera();presentationPaused=paused;
        if(!EffectsEnabled){ResetPresentation();TimeSource.Advance(delta,paused);return;}
        TimeSource.Advance(delta,paused);SpawnedThisFrame=0;
        if(paused)return;
        realClock+=delta;DrainEvents();ObserveUnits();UpdateParticles(TimeSource.Delta);UpdateNumbers(TimeSource.Delta);
        PeakSpawnedPerFrame=Mathf.Max(PeakSpawnedPerFrame,SpawnedThisFrame);
        shakeRemaining=Mathf.Max(0,shakeRemaining-delta);dramaRemaining=Mathf.Max(0,dramaRemaining-delta);
    }
#if UNITY_EDITOR
    public void BeginValidationSampling(){enabled=false;Subscribe();}
    public void ApplyCameraForValidation(){LateUpdate();}
    public void CompleteWeaponMotionForValidation(){UpdateWeaponStrokes();UpdateParticles(0);if(numbers!=null)UpdateNumbers(0,true);}
#endif
    void OnEnable() { if (Profile != null) Subscribe(); }
    void OnDisable() { Unsubscribe(); ResetPresentation(); }
    void OnDestroy()
    {
        Unsubscribe(); RestoreCamera(); DisposePools(); DisposeWeaponStrokes(); if (Instance == this) Instance = null;
    }
    void Update()
    {
        RestoreCamera(); realClock += Mathf.Min(Time.unscaledDeltaTime, .2f);
        bool visible = owner == null ? run != null : owner.Expedition != null && owner.Expedition.ArenaOpen;
        if (owner != null) { run = visible ? owner.Expedition.Run : null; cameraView = visible ? owner.Expedition.AudioCamera : null; }
        bool paused = owner != null && owner.Expedition != null && owner.Expedition.SimulationPaused;
        presentationPaused = paused || !visible;
        if (!EffectsEnabled) TimeSource.CancelModifiers();
        TimeSource.Advance(Time.unscaledDeltaTime, paused || !visible);
        SpawnedThisFrame = 0;
        if (!visible && wasVisible) { ClearPools(); TimeSource.CancelModifiers(); snapshotCount = 0; }
        wasVisible = visible;
        if (!EffectsEnabled) { ResetPresentation(); UpdateAlert(); return; }
        if (visible)
        {
            if(!paused){DrainEvents(); ObserveUnits();} UpdateParticles(TimeSource.Delta); UpdateNumbers(TimeSource.Delta);
            if (!paused) { shakeRemaining = Mathf.Max(0, shakeRemaining - Time.unscaledDeltaTime); dramaRemaining = Mathf.Max(0, dramaRemaining - Time.unscaledDeltaTime); }
        }
        else queueCount = 0;
        ObserveSkills(); UpdateAlert(); PeakSpawnedPerFrame = Mathf.Max(PeakSpawnedPerFrame, SpawnedThisFrame);
    }
    void LateUpdate() { RestoreCamera();UpdateWeaponStrokes();UpdateParticles(0);if(numbers!=null)UpdateNumbers(0,true);ApplyImpactCamera(); }
    void RestoreCamera() { RestoreImpactCamera(); }
    public void ResetPresentation()
    { RestoreCamera(); TimeSource.CancelModifiers(); ClearPools(); snapshotCount = queueCount = 0; shakeRemaining = dramaRemaining = 0;protectionAt=0;nextDrama=realClock;ResetImpacts(); }
    float Random01() { presentationRandom ^= presentationRandom << 13; presentationRandom ^= presentationRandom >> 17; presentationRandom ^= presentationRandom << 5; return (presentationRandom & 0xffff) / 65535f; }
    CombatUnit Unit(string id)
    {
        MissionRun value = owner == null || owner.Expedition == null ? run : owner.Expedition.Run ?? run;
        if (value == null || id == null) return null;
        for (int i=0;i<value.heroes.Count;i++) if(value.heroes[i].id==id) return value.heroes[i];
        for (int i=0;i<value.enemies.Count;i++) if(value.enemies[i].id==id) return value.enemies[i];
        return null;
    }
    Vector3 Position(CombatUnit unit)
    {
        if (unit == null) return Vector3.zero;
        return arena == null ? new Vector3(unit.x,unit.elevation,unit.z) : arena.PresentationPosition(unit);
    }
    void Drama(CombatUnit unit)
    {
        if (unit == null || realClock < nextDrama || ReducedShake || !VisibleImpact(ContactPoint(unit,Vector3.zero))) return;
        nextDrama = realClock + Profile.dramaCooldown; dramaRemaining = .8f;
        DramaCount++;
    }
}
