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
    Quaternion baseCameraRotation;
    float baseCameraFov, baseCameraSize;
    bool offsetApplied, subscribed, wasVisible, presentationPaused;
    float shakeRemaining, shakeStrength, dramaRemaining, nextDrama, nextHitStop, realClock;
    Vector3 dramaFocus;
    uint presentationRandom = 0x530b3;
    CombatPresentationPreferences Preferences => CombatPresentationPreferences.Ensure(GameSaveService.Current);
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
        BuildPools(); Subscribe(); ObserveSkills();
    }
    public void BindForValidation(ExpeditionArenaView view, MissionRun mission, Camera camera)
    { arena = view; run = mission; cameraView = camera; }
    public void TickForValidation(float delta)
    { RestoreCamera();if(!EffectsEnabled){queueCount=0;ClearPools();TimeSource.CancelModifiers();TimeSource.Advance(delta,false);return;}TimeSource.Advance(delta,false);SpawnedThisFrame=0;DrainEvents();ObserveUnits();UpdateParticles(TimeSource.Delta);UpdateNumbers(TimeSource.Delta);PeakSpawnedPerFrame=Mathf.Max(PeakSpawnedPerFrame,SpawnedThisFrame);realClock+=delta;shakeRemaining=Mathf.Max(0,shakeRemaining-delta);dramaRemaining=Mathf.Max(0,dramaRemaining-delta); }
#if UNITY_EDITOR
    public void BeginValidationSampling(){enabled=false;Subscribe();}
    public void ApplyCameraForValidation(){LateUpdate();}
#endif
    void OnEnable() { if (Profile != null) Subscribe(); }
    void OnDisable() { Unsubscribe(); RestoreCamera(); TimeSource.CancelModifiers(); }
    void OnDestroy()
    {
        Unsubscribe(); RestoreCamera(); DisposePools(); if (Instance == this) Instance = null;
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
        if (!EffectsEnabled) { queueCount = 0; ClearPools(); UpdateAlert(); return; }
        if (visible)
        {
            DrainEvents(); ObserveUnits(); UpdateParticles(TimeSource.Delta); UpdateNumbers(TimeSource.Delta);
            if (!paused) { shakeRemaining = Mathf.Max(0, shakeRemaining - Time.unscaledDeltaTime); dramaRemaining = Mathf.Max(0, dramaRemaining - Time.unscaledDeltaTime); }
        }
        else queueCount = 0;
        ObserveSkills(); UpdateAlert(); PeakSpawnedPerFrame = Mathf.Max(PeakSpawnedPerFrame, SpawnedThisFrame);
    }
    void LateUpdate()
    {
        if (cameraView == null || run == null || !EffectsEnabled || presentationPaused) return;
        offsetCamera = cameraView; baseCameraPosition = cameraView.transform.position; baseCameraRotation = cameraView.transform.rotation;
        baseCameraFov = cameraView.fieldOfView; baseCameraSize = cameraView.orthographicSize; offsetApplied = true;
        if (!ReducedShake && shakeRemaining > 0)
        {
            float amplitude = shakeStrength * Mathf.Clamp01(shakeRemaining / .18f);
            cameraView.transform.position += cameraView.transform.right * (Mathf.Sin(realClock * 93) * amplitude) +
                cameraView.transform.up * (Mathf.Sin(realClock * 77 + 1) * amplitude * .55f);
        }
        if (!ReducedShake && dramaRemaining > 0)
        {
            float t = Mathf.Sin(Mathf.Clamp01(dramaRemaining / .8f) * Mathf.PI);
            cameraView.fieldOfView = baseCameraFov * (1 - t * .09f);
            cameraView.orthographicSize = baseCameraSize * (1 - t * .09f);
            // A small gaze adjustment, never moving the player's saved orbit/focus.
            Vector3 direction = dramaFocus + Vector3.up - cameraView.transform.position;
            if (direction.sqrMagnitude > .1f) cameraView.transform.rotation = Quaternion.Slerp(baseCameraRotation, Quaternion.LookRotation(direction), t * .08f);
        }
    }
    void RestoreCamera()
    {
        if (!offsetApplied || offsetCamera == null) { offsetApplied = false; return; }
        offsetCamera.transform.SetPositionAndRotation(baseCameraPosition, baseCameraRotation);
        offsetCamera.fieldOfView = baseCameraFov; offsetCamera.orthographicSize = baseCameraSize; offsetApplied = false;
    }
    public void ResetPresentation()
    { RestoreCamera(); TimeSource.CancelModifiers(); ClearPools(); snapshotCount = queueCount = 0; shakeRemaining = dramaRemaining = 0;protectionAt=0;nextDrama=nextHitStop=realClock; }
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
        if (unit == null || realClock < nextDrama || ReducedShake) return;
        nextDrama = realClock + Profile.dramaCooldown; dramaRemaining = .8f; dramaFocus = Position(unit);
        TimeSource.Slow(.35f, .65f); DramaCount++;
    }
}
