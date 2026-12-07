using System;
using UnityEngine;
using UnityEngine.Audio;

public enum GameAudioGroup { Master, Music, SFX, UI, Voice, Ambience }
public enum GameMusicState { Menu, NexusDay, NexusNight, Preparation, Exploration, Combat, Intense, Boss, Summon, Victory, Defeat, Mourning }
public enum HeroReactionKind { Pain, Effort, Death, Victory, Refusal }

[Serializable]
public sealed class GameAudioCue
{
    public string id;
    public AudioClip[] clips;
    public GameAudioGroup group;
    [Range(0, 255)] public int priority = 128;
    public Vector2 volume = new Vector2(.65f, .85f);
    public Vector2 pitch = new Vector2(.96f, 1.04f);
    public float cooldown = .08f;
    public bool spatial;
    public float maxDistance = 35;
    public float duckSeconds;
    public bool optionalVoice;
}

[CreateAssetMenu(menuName = "Infinite Gacha/Audio/Catalog")]
public sealed class GameAudioCatalog : ScriptableObject
{
    public int schemaVersion = 1;
    public AudioMixer mixer;
    public AudioMixerGroup[] groups;
    public GameAudioCue[] cues;
    public AudioClip[] music;
    public int desktopVoices = 24, mobileVoices = 12;
    public int maxDecodedClipBytes = 8 * 1024 * 1024;
    public float bpm = 120, crossfadeSeconds = 1.5f, duckDb = -9;
    public const string ResourcePath = "Audio/GameAudioCatalog";
}

public readonly struct AudioCueRequested
{
    public readonly string id;
    public readonly Vector3 position;
    public readonly bool spatial;
    // Optional presentation metadata, not a new domain event or persisted campaign state.
    public readonly GameAudioRole role;
    public readonly string emitter;
    public readonly float gain, pitch, duration, offset;
    public readonly uint ticket;
    public AudioCueRequested(string id, Vector3 position = default, bool spatial = false,
        GameAudioRole role = GameAudioRole.Auto, string emitter = null,
        float gain = 1, float pitch = 1, float duration = 0, float offset = 0, uint ticket = 0)
    { this.id = id; this.position = position; this.spatial = spatial; this.role = role;
      this.emitter = emitter; this.gain = gain; this.pitch = pitch; this.duration = duration; this.offset = offset; this.ticket=ticket; }
}
public readonly struct MusicStateRequested
{
    public readonly GameMusicState state;
    public MusicStateRequested(GameMusicState state) { this.state = state; }
}
public readonly struct HeroReactionRequested
{
    public readonly string heroId;
    public readonly HeroReactionKind kind;
    public HeroReactionRequested(string heroId, HeroReactionKind kind) { this.heroId = heroId; this.kind = kind; }
}
public readonly struct AudioPreferencesChanged { }
public readonly struct AudioDuckRequested
{
    public readonly float seconds;
    public AudioDuckRequested(float seconds) { this.seconds = seconds; }
}
public readonly struct AmbienceRequested
{
    public readonly string id;
    public AmbienceRequested(string id) { this.id = id; }
}
public readonly struct CraftingAudioFeedback
{
    public readonly bool success, rhythm;
    public CraftingAudioFeedback(bool success, bool rhythm) { this.success = success; this.rhythm = rhythm; }
}
public readonly struct KitchenPrepared { }
public readonly struct BuildingCompleted { }
public readonly struct DivineBlessingObserved { }
