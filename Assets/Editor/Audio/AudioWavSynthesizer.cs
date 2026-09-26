using System;
using System.IO;
using UnityEngine;

/// Original procedural audio, deterministic local synthesis, no samples from third parties.
public static class AudioWavSynthesizer
{
    public const int SampleRate = 22050;
    public static float[] Effect(string id, int variant, float duration)
    {
        int frames = Mathf.CeilToInt(duration * SampleRate); var samples = new float[frames];
        uint seed = 2166136261; foreach (char character in id) seed = (seed ^ character) * 16777619;
        seed += (uint)variant * 7919; float filtered = 0, frequency = 160 + seed % 520;
        if (id == "summon.bronze") frequency = 220;
        else if (id == "summon.silver") frequency = 330;
        else if (id == "summon.gold") frequency = 440;
        else if (id == "summon.diamond") frequency = 660;
        bool impact = id.StartsWith("weapon.") || id.StartsWith("impact.") || id.StartsWith("step.") || id.StartsWith("combat.");
        bool ambience = id.StartsWith("ambience.");
        bool metallic = id.Contains("metal") || id.Contains("hammer") || id.Contains("shield");
        float phase = 0;
        for (int i = 0; i < frames; i++)
        {
            seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5;
            float noise = (seed & 0xFFFFFF) / 8388608f - 1;
            float time = i / (float)SampleRate, t = i / (float)Math.Max(1, frames - 1);
            filtered += (noise - filtered) * (id.Contains("snow") ? .35f : .08f);
            float envelope = Mathf.Min(1, time / .008f) * Mathf.Pow(1 - t, impact ? 3 : 1.5f);
            phase += Mathf.PI * 2 * frequency * (impact ? 1 - .7f * t : 1 + .2f * t) / SampleRate;
            float tone = Mathf.Sin(phase) + .22f * Mathf.Sin(phase * (metallic ? 2.73f : 2));
            samples[i] = ambience ? filtered * .6f * Mathf.Sin(Mathf.PI * t) :
                impact ? (filtered * .75f + tone * .25f) * envelope :
                (tone * .75f + filtered * .08f) * envelope * (.8f + .2f * Mathf.Sin(time * 24));
        }
        Normalize(samples, ambience ? .22f : .35f); return samples;
    }
    public static float[] Music(GameMusicState state)
    {
        // 120 BPM, sixteen beats, eight seconds: every loop and crossfade shares a beat grid.
        var samples = new float[SampleRate * 8];
        int[] minor = { 0, 3, 7, 10, 7, 3, 5, 7 }, major = { 0, 4, 7, 11, 7, 4, 9, 7 };
        bool bright = state == GameMusicState.Victory || state == GameMusicState.NexusDay;
        bool intense = state == GameMusicState.Intense || state == GameMusicState.Boss;
        int[] scale = bright ? major : minor;
        float[] roots = { 146.8324f, 164.8138f, 130.8128f, 146.8324f, 174.6141f, 123.4708f, 110, 97.9989f, 164.8138f, 195.9977f, 82.4069f, 110 };
        float root = roots[(int)state];
        for (int i = 0; i < samples.Length; i++)
        {
            float time = i / (float)SampleRate, beat = time * 2, within = beat - Mathf.Floor(beat);
            int note = scale[((int)beat + (int)state * 2) % scale.Length]; float pitch = root * Mathf.Pow(2, note / 12f);
            if (state == GameMusicState.Summon) pitch *= 1 + Mathf.Floor(beat / 4) * .06f;
            float pulse = Mathf.Sin(time * pitch * Mathf.PI * 2) * Mathf.Exp(-within * (intense ? 8 : 5));
            float pad = .3f * (Mathf.Sin(time * root * Mathf.PI * 2) + .2f * Mathf.Sin(time * root * 1.5f * Mathf.PI * 2));
            float bass = .18f * Mathf.Sin(time * root * .5f * Mathf.PI * 2) * Mathf.Exp(-within * 3);
            float loopFade = Mathf.Min(1, Mathf.Min(time, 8 - time) / .02f);
            samples[i] = (pulse * (intense ? .7f : .35f) + pad + bass) * loopFade;
        }
        Normalize(samples, .26f); return samples;
    }
    static void Normalize(float[] values, float peak)
    {
        float maximum = .001f; foreach (float value in values) maximum = Mathf.Max(maximum, Mathf.Abs(value));
        for (int i = 0; i < values.Length; i++) values[i] *= peak / maximum;
    }
    public static void Write(string path, float[] samples, int channels = 1, int rate = SampleRate)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var stream = new BinaryWriter(File.Open(path, FileMode.Create, FileAccess.Write)))
        {
            int bytes = samples.Length * 2;
            stream.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); stream.Write(bytes + 36);
            stream.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); stream.Write(16); stream.Write((short)1);
            stream.Write((short)channels); stream.Write(rate); stream.Write(rate * channels * 2);
            stream.Write((short)(channels * 2)); stream.Write((short)16); stream.Write(System.Text.Encoding.ASCII.GetBytes("data")); stream.Write(bytes);
            foreach (float value in samples) stream.Write((short)(Mathf.Clamp(value, -1, 1) * 32767));
        }
    }
}
