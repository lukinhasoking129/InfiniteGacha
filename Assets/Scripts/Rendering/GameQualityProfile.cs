using UnityEngine;

public enum GameQualityTier { Low, Medium, High }

/// <summary>Device-local presentation preference; never part of campaign state or replay RNG.</summary>
public static class GameQualityProfile
{
    const string Preference = "InfiniteGacha_QualityProfile";
    static GameQualityTier current;
    public static GameQualityTier Current => current;
    public static bool Automatic => PlayerPrefs.GetInt(Preference, -1) < 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
        int stored = PlayerPrefs.GetInt(Preference, -1);
        Apply(stored < 0 ? Detect() : (GameQualityTier)Mathf.Clamp(stored, 0, 2));
    }

    public static void Cycle()
    {
        int stored = PlayerPrefs.GetInt(Preference, -1);
        int next = stored < 0 ? 0 : stored == 2 ? -1 : stored + 1;
        PlayerPrefs.SetInt(Preference, next);
        PlayerPrefs.Save();
        Apply(next < 0 ? Detect() : (GameQualityTier)next);
    }

    static GameQualityTier Detect()
    {
        int memory = SystemInfo.systemMemorySize;
        int graphics = SystemInfo.graphicsMemorySize;
        if (Application.isMobilePlatform)
            return memory > 0 && memory < 4096 || graphics > 0 && graphics < 1024 ?
                GameQualityTier.Low : GameQualityTier.Medium;
        if (graphics > 0 && graphics < 2048 || memory > 0 && memory < 8000)
            return GameQualityTier.Low;
        return graphics >= 4096 && memory >= 12000 ? GameQualityTier.High : GameQualityTier.Medium;
    }

    static void Apply(GameQualityTier tier)
    {
        current = tier;
        int index = tier == GameQualityTier.Low ? 1 : tier == GameQualityTier.Medium ? 2 : 3;
        if (index < QualitySettings.names.Length) QualitySettings.SetQualityLevel(index, true);
        QualitySettings.lodBias = tier == GameQualityTier.Low ? .55f : tier == GameQualityTier.Medium ? .8f : 1.15f;
        if (Application.isMobilePlatform) Application.targetFrameRate = tier == GameQualityTier.Low ? 30 : 60;
        GameRenderPipeline.RefreshWorldCameras();
    }
}
