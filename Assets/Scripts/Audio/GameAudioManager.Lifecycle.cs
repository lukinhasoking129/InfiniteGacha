using UnityEngine;

public sealed partial class GameAudioManager
{
    bool suspended, appPaused, appUnfocused, silent;
    float silentCheckAt;
#if UNITY_ANDROID && !UNITY_EDITOR
    AndroidJavaObject androidAudio;
#endif
    void InitializeLifecycle()
    {
        AudioSettings.OnAudioConfigurationChanged += AudioConfigurationChanged;
#if UNITY_IOS && !UNITY_EDITOR
        AudioSettings.Mobile.stopAudioOutputOnMute = true;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
        using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
            androidAudio = activity.Call<AndroidJavaObject>("getSystemService", "audio");
#endif
    }
    void OnApplicationPause(bool paused) { appPaused = paused; RefreshSuspension(); }
    void OnApplicationQuit() { if (GameSaveService.HasSaveOnDisk) GameSaveService.Save(); }
    void OnApplicationFocus(bool focused)
    {
        bool isolatedSmoke = GameSaveService.IsValidationSession && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-p12AudioSmoke") >= 0;
        appUnfocused = !focused && !isolatedSmoke; RefreshSuspension();
    }
    void UpdateLifecycle()
    {
        if (Time.unscaledTime < silentCheckAt) return; silentCheckAt = Time.unscaledTime + 2;
#if UNITY_ANDROID && !UNITY_EDITOR
        silent = GameSaveService.Current.audioPreferences.respectSilentMode && androidAudio != null && androidAudio.Call<int>("getRingerMode") != 2;
#endif
#if UNITY_IOS && !UNITY_EDITOR
        AudioSettings.Mobile.stopAudioOutputOnMute = GameSaveService.Current.audioPreferences.respectSilentMode;
#endif
        RefreshSuspension();
    }
    void RefreshSuspension()
    {
        bool next = appPaused || appUnfocused || silent;
        if (next == suspended || voices == null) return;
        suspended = next;
        if (next)
        {
            foreach (Voice voice in voices) { voice.source.Stop(); voice.until = 0; }
            foreach (AudioSource source in musicSources) source.Pause(); ambienceSource.Pause();
        }
        else
        {
            ResetMixClock();
            // Audio device clocks can change during an interruption. Restart loops on a fresh beat.
            musicReady = false; crossfading = false; foreach (AudioSource source in musicSources) source.Stop();
            SetMusic(MusicState); if (ambienceSource.clip != null) { ambienceSource.Stop(); ambienceSource.Play(); }
        }
    }
    void AudioConfigurationChanged(bool changed)
    {
        if (voices == null) return;
        StopEffects(); ResetMixClock(); duckUntil = 0; duckLevel = 0; ApplyPreferences();
        if (!suspended) { musicReady = false; SetMusic(MusicState); }
    }
    void DisposeLifecycle()
    {
        AudioSettings.OnAudioConfigurationChanged -= AudioConfigurationChanged;
#if UNITY_ANDROID && !UNITY_EDITOR
        if (androidAudio != null) androidAudio.Dispose();
#endif
    }
}
