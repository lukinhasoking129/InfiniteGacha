using System;
using System.Collections.Generic;
using UnityEngine;

/// Presentation only. The private variation generator never consumes campaign or Unity global RNG.
public sealed partial class GameAudioManager : MonoBehaviour
{
    sealed class Voice
    {
        public AudioSource source;
        public double until, started;
        public int priority;
        public GameAudioRole role;
        public float gain;public bool authored;
    }
    public static GameAudioManager Instance { get; private set; }
    GameAudioCatalog catalog;
    readonly Dictionary<string, int> lookup = new Dictionary<string, int>(StringComparer.Ordinal);
    Voice[] voices;
    double[] cooldowns;
    uint variation = 0xA0D1052u;
    public int PeakVoices { get; private set; }
    public int DroppedCues { get; private set; }
    public int StolenVoices { get; private set; }
    public int PlayedCues { get; private set; }
    public int VoiceLimit => voices == null ? 0 : voices.Length;
    public GameMusicState MusicState { get; private set; }
    public float MusicDuckDb => duckLevel;
    public GameAudioCatalog Catalog => catalog;
    public int ActiveVoices
    {
        get { int count = 0; double now = AudioSettings.dspTime; if (voices != null) foreach (Voice voice in voices) if (voice.until > now) count++; return count; }
    }
    public static GameAudioManager Create(GachaUI owner)
    {
        if (Instance != null) return Instance;
        var go = new GameObject("GameAudio");
        var manager = go.AddComponent<GameAudioManager>();
        manager.Initialize(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath));
        go.AddComponent<GameAudioEventRouter>().Initialize(owner);
        go.AddComponent<GameAudioWorldObserver>().Initialize(owner, manager);
        if (owner != null && owner.gemsText != null) go.AddComponent<HeroAudioReactionView>().Initialize(owner);
        if (GameSaveService.IsValidationSession && Array.IndexOf(Environment.GetCommandLineArgs(), "-p12AudioSmoke") >= 0)
            go.AddComponent<GameAudioSmokeProbe>().Initialize(manager);
        return manager;
    }
    public void Initialize(GameAudioCatalog data, int limitOverride = 0)
    {
        if (voices != null) throw new InvalidOperationException("Audio pool already initialized");
        Instance = this; catalog = data;
        if (catalog == null) throw new InvalidOperationException("Generate the P12 audio catalog before building");
        GameAudioPreferences.Ensure(GameSaveService.Current, PlayerPrefs.GetFloat("InfiniteGacha_MasterVolume", .8f));
        AudioListener.volume = 1;
        cooldowns = new double[catalog.cues.Length*RoleCount];
        lastVariants = new int[catalog.cues.Length];
        for (int i = 0; i < lastVariants.Length; i++) lastVariants[i] = -1;
        for (int i = 0; i < catalog.cues.Length; i++) lookup.Add(catalog.cues[i].id, i);
        InitializeLayers();
        int limit = limitOverride > 0 ? limitOverride : Application.isMobilePlatform ? catalog.mobileVoices : catalog.desktopVoices;
        voices = new Voice[Mathf.Clamp(limit, 1, 32)];
        for (int i = 0; i < voices.Length; i++)
        {
            var child = new GameObject("Voice-" + i); child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>(); source.playOnAwake = false; source.dopplerLevel = 0;
            voices[i] = new Voice { source = source };
        }
        InitializeMusic(); InitializeLifecycle(); ApplyPreferences();
        GameEventBus.Subscribe<AudioCueRequested>(PlayRequest);
        GameEventBus.Subscribe<MusicStateRequested>(MusicRequest);
        GameEventBus.Subscribe<AudioPreferencesChanged>(PreferencesChanged);
        GameEventBus.Subscribe<AmbienceRequested>(AmbienceRequest);
        GameEventBus.Subscribe<AudioDuckRequested>(DuckRequest);
    }
    void PreferencesChanged(AudioPreferencesChanged value) { ApplyPreferences(); }
    void AmbienceRequest(AmbienceRequested value) { SetAmbience(value.id); }
    void DuckRequest(AudioDuckRequested value) { Duck(value.seconds); }
    void PlayRequest(AudioCueRequested value) { TryPlay(value); }
    float NextVariation() { variation ^= variation << 13; variation ^= variation >> 17; variation ^= variation << 5; return (variation & 0xFFFFFF) / 16777216f; }
    public bool TryPlay(string id, Vector3 position = default, bool spatial = false)
        => TryPlay(new AudioCueRequested(id, position, spatial));
    public void Duck(float seconds) { duckUntil = Math.Max(duckUntil, AudioSettings.dspTime + seconds); }
    public void StopEffects() { if (voices != null) foreach (Voice voice in voices) { voice.source.Stop(); voice.until = 0; } }
    void Update() { if (voices != null) { UpdateLifecycle(); UpdateMusic(); UpdateVoiceMix(); } }
    void OnDestroy()
    {
        GameEventBus.Unsubscribe<AudioCueRequested>(PlayRequest); GameEventBus.Unsubscribe<MusicStateRequested>(MusicRequest);
        GameEventBus.Unsubscribe<AudioPreferencesChanged>(PreferencesChanged); DisposeLifecycle();
        GameEventBus.Unsubscribe<AmbienceRequested>(AmbienceRequest);
        GameEventBus.Unsubscribe<AudioDuckRequested>(DuckRequest);
        if (Instance == this) Instance = null;
    }
}
