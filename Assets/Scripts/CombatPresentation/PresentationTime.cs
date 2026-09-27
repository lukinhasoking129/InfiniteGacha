using UnityEngine;

/// Display clock only. Never pass Delta to MissionSimulation or replay input.
public interface IPresentationTime
{
    float Clock { get; }
    float Delta { get; }
    void Advance(float realDelta, bool paused);
    void HitStop(float seconds);
    void Slow(float scale, float realSeconds);
    void CancelModifiers();
    void Reset();
}

public sealed class PresentationTime : IPresentationTime
{
    float stopRemaining, slowRemaining, slowScale = 1;
    public float Clock { get; private set; }
    public float Delta { get; private set; }
    public void Advance(float realDelta, bool paused)
    {
        Delta = 0;
        if (paused || float.IsNaN(realDelta) || float.IsInfinity(realDelta) || realDelta <= 0) return;
        float dt = Mathf.Min(realDelta, .2f);
        float stopped = Mathf.Min(stopRemaining, dt); stopRemaining -= stopped;
        float available = dt - stopped;
        float slowed = Mathf.Min(slowRemaining, available);
        Delta = slowed * slowScale + available - slowed;
        slowRemaining = Mathf.Max(0, slowRemaining - dt);
        Clock += Delta;
    }
    public void HitStop(float seconds)
    { if (!float.IsNaN(seconds) && !float.IsInfinity(seconds)) stopRemaining = Mathf.Max(stopRemaining, Mathf.Clamp(seconds, 0, .075f)); }
    public void Slow(float scale, float realSeconds)
    {
        if (float.IsNaN(scale) || float.IsInfinity(scale) || float.IsNaN(realSeconds) || float.IsInfinity(realSeconds)) return;
        slowScale = Mathf.Clamp(scale, .2f, 1); slowRemaining = Mathf.Clamp(realSeconds, 0, 1.1f);
    }
    public void Reset() { Clock = Delta = stopRemaining = slowRemaining = 0; slowScale = 1; }
    public void CancelModifiers() { Delta = stopRemaining = slowRemaining = 0;slowScale = 1; }
}

[System.Serializable]
public sealed class CombatPresentationPreferences
{
    public bool enabled = true, reduceShake, reduceFlashes, noBlood;
    public static CombatPresentationPreferences Ensure(GameSaveData save)
    { return save.combatPresentation ?? (save.combatPresentation = new CombatPresentationPreferences()); }
}
