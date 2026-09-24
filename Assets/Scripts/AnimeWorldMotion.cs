using UnityEngine;

/// <summary>Small deterministic motion layer for magical world props.</summary>
public sealed class AnimeWorldMotion : MonoBehaviour
{
    Vector3 basePosition, baseScale;
    Quaternion baseRotation;
    float phase, bob, pulse, spin;

    public AnimeWorldMotion Configure(float bobAmount, float pulseAmount, float spinDegrees, float phaseSeed)
    {
        bob = bobAmount;
        pulse = pulseAmount;
        spin = spinDegrees;
        phase = phaseSeed;
        CaptureBase();
        return this;
    }

    void Awake() { CaptureBase(); }
    void OnEnable() { CaptureBase(); }

    void CaptureBase()
    {
        basePosition = transform.localPosition;
        baseScale = transform.localScale;
        baseRotation = transform.localRotation;
    }

    void Update()
    {
        float time = Time.unscaledTime + phase;
        if (bob > 0f)
            transform.localPosition = basePosition + Vector3.up * (Mathf.Sin(time * 1.45f) * bob);
        if (pulse > 0f)
            transform.localScale = baseScale * (1f + Mathf.Sin(time * 2.1f) * pulse);
        if (Mathf.Abs(spin) > 0.01f)
            transform.localRotation = baseRotation * Quaternion.Euler(0f, time * spin, 0f);
    }
}
