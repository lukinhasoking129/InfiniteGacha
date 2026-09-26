using System;
using UnityEngine;

[Serializable]
public sealed class GameAudioPreferences
{
    public bool initialized;
    public float master = .8f, music = .6f, sfx = .8f, ui = .65f, voice = .8f, ambience = .5f;
    public bool respectSilentMode = true;
    public void Sanitize()
    {
        master = Clean(master, .8f); music = Clean(music, .6f); sfx = Clean(sfx, .8f);
        ui = Clean(ui, .65f); voice = Clean(voice, .8f); ambience = Clean(ambience, .5f);
    }
    static float Clean(float value, float fallback) => float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp01(value);
    public float Get(GameAudioGroup group)
    {
        switch (group) { case GameAudioGroup.Master: return master; case GameAudioGroup.Music: return music;
            case GameAudioGroup.SFX: return sfx; case GameAudioGroup.UI: return ui; case GameAudioGroup.Voice: return voice; default: return ambience; }
    }
    public void Set(GameAudioGroup group, float value)
    {
        value = Clean(value, 0);
        switch (group) { case GameAudioGroup.Master: master = value; break; case GameAudioGroup.Music: music = value; break;
            case GameAudioGroup.SFX: sfx = value; break; case GameAudioGroup.UI: ui = value; break; case GameAudioGroup.Voice: voice = value; break; default: ambience = value; break; }
    }
    // Called once from presentation startup, not during campaign migration or simulation.
    public static GameAudioPreferences Ensure(GameSaveData save, float legacyMaster = .8f)
    {
        if (save.audioPreferences == null || !save.audioPreferences.initialized)
            save.audioPreferences = new GameAudioPreferences { initialized = true, master = Clean(legacyMaster, .8f) };
        save.audioPreferences.Sanitize(); return save.audioPreferences;
    }
    public static float Decibels(float linear) => linear <= .0001f ? -80 : 20 * Mathf.Log10(linear);
}
