using System;
using System.Threading;
using UnityEngine;

/// Final listener DSP guard. No Unity API, locks, allocations or campaign data on the audio thread.
public sealed class GameAudioSafetyLimiter : MonoBehaviour
{
    int blocks;
    volatile float inputPeak, outputPeak;
    public int ProcessedBlocks => Volatile.Read(ref blocks);
    public float InputPeak => inputPeak;
    public float OutputPeak => outputPeak;
    public static float Limit(float sample)
    {
        if (float.IsNaN(sample) || float.IsInfinity(sample)) return 0;
        float magnitude = Math.Abs(sample);
        if (magnitude <= .8f) return sample;
        float excess = magnitude - .8f;
        float limited = .8f + .2f * excess / (excess + .2f);
        return sample < 0 ? -limited : limited;
    }
    void OnAudioFilterRead(float[] data, int channels)
    {
        float before = inputPeak, after = outputPeak;
        for (int i = 0; i < data.Length; i++)
        {
            float value = data[i]; before = Math.Max(before, Math.Abs(value));
            value = Limit(value); data[i] = value; after = Math.Max(after, Math.Abs(value));
        }
        inputPeak = before; outputPeak = after; Interlocked.Increment(ref blocks);
    }
}
