using System;
using UnityEngine;

public sealed partial class GameAudioManager
{
    static readonly string[] MixerParameters = { "MasterVolume", "MusicVolume", "SfxVolume", "UiVolume", "VoiceVolume", "AmbienceVolume" };
    AudioSource[] musicSources;
    int musicActive;
    bool musicReady, crossfading;
    double musicEpoch, crossfadeAt, duckUntil;
    float duckLevel, oldGain = 1;
    AudioSource ambienceSource;
    string ambienceId;
    float ambienceBaseGain;
    void InitializeMusic()
    {
        musicSources = new AudioSource[2];
        for (int i = 0; i < 2; i++)
        {
            var child = new GameObject("Music-" + i); child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>(); source.playOnAwake = false; source.loop = true;
            source.priority = 0; source.outputAudioMixerGroup = catalog.groups[(int)GameAudioGroup.Music];
            musicSources[i] = source;
        }
        var ambient = new GameObject("Ambience"); ambient.transform.SetParent(transform, false);
        ambienceSource = ambient.AddComponent<AudioSource>(); ambienceSource.playOnAwake = false;
        ambienceSource.loop = true; ambienceSource.priority = 16;
        ambienceSource.outputAudioMixerGroup = catalog.groups[(int)GameAudioGroup.Ambience];
    }
    void MusicRequest(MusicStateRequested request) { SetMusic(request.state); }
    public void SetMusic(GameMusicState state)
    {
        if (musicReady && MusicState == state) return;
        if (catalog.music == null || (int)state >= catalog.music.Length) return;
        AudioClip clip = catalog.music[(int)state]; if (clip == null) return;
        double now = AudioSettings.dspTime, beat = 60.0 / catalog.bpm;
        // During rapid tab changes, resolve the interrupted fade before reusing a source.
        if (crossfading) { musicSources[1 - musicActive].Stop(); crossfading = false; }
        int next = musicReady ? 1 - musicActive : 0;
        oldGain = musicReady ? musicSources[musicActive].volume : 0;
        crossfadeAt = musicReady ? musicEpoch + Math.Ceiling((now + .05 - musicEpoch) / beat) * beat : now + .05;
        var source = musicSources[next]; source.Stop(); source.clip = clip; source.volume = 0;
        if (!suspended) source.PlayScheduled(crossfadeAt);
        if (!musicReady) musicEpoch = crossfadeAt;
        musicActive = next; crossfading = true; musicReady = true; MusicState = state;
    }
    public void SetAmbience(string id)
    {
        if (ambienceId == id || ambienceSource == null) return;
        ambienceSource.Stop(); ambienceId = id;
        if (id == null || !lookup.TryGetValue(id, out int index)) return;
        var cue = catalog.cues[index]; if (cue.clips == null || cue.clips.Length == 0) return;
        ambienceSource.clip = cue.clips[0]; ambienceBaseGain = cue.volume.x; ambienceSource.volume = ambienceBaseGain;
        if (!suspended) ambienceSource.Play();
    }
    void UpdateMusic()
    {
        if (suspended) return;
        double now = AudioSettings.dspTime;
        if (crossfading && now >= crossfadeAt)
        {
            float t = Mathf.Clamp01((float)(now - crossfadeAt) / catalog.crossfadeSeconds);
            musicSources[musicActive].volume = Mathf.Sin(t * Mathf.PI * .5f);
            musicSources[1 - musicActive].volume = oldGain * Mathf.Cos(t * Mathf.PI * .5f);
            if (t >= 1) { crossfading = false; musicSources[1 - musicActive].Stop(); }
        }
        float target = now < duckUntil ? catalog.duckDb : 0;
        float next = Mathf.MoveTowards(duckLevel, target, Time.unscaledDeltaTime * (target < duckLevel ? 120 : 12));
        if (Mathf.Abs(next - duckLevel) > .001f) { duckLevel = next; ApplyMusicVolume(); }
    }
    public void ApplyPreferences()
    {
        if (catalog == null || catalog.mixer == null) return;
        var preferences = GameAudioPreferences.Ensure(GameSaveService.Current);
        for (int i = 0; i < MixerParameters.Length; i++)
            catalog.mixer.SetFloat(MixerParameters[i], GameAudioPreferences.Decibels(preferences.Get((GameAudioGroup)i)) + (i == 1 ? duckLevel : 0));
    }
    void ApplyMusicVolume()
    {
        if (catalog == null || catalog.mixer == null) return;
        var preferences = GameAudioPreferences.Ensure(GameSaveService.Current);
        catalog.mixer.SetFloat("MusicVolume", GameAudioPreferences.Decibels(preferences.music) + duckLevel);
    }
}
