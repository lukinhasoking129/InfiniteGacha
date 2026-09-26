using System;
using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

/// Isolated executable smoke runner. Never reads/writes the player's save.
public sealed class GameAudioSmokeProbe : MonoBehaviour
{
    GameAudioManager manager;
    readonly float[] output = new float[1024];
    public void Initialize(GameAudioManager audio) { manager = audio; StartCoroutine(Run()); }
    IEnumerator Run()
    {
        manager.SendMessage("OnApplicationFocus", true);
        yield return new WaitForSecondsRealtime(1);
        float peak = 0; double energy = 0; int samples = 0; int rng = GameSaveService.Current.randomState;
        GameEventBus.Publish(new MusicStateRequested(GameMusicState.Menu));
        for (int frame = 0; frame < 180; frame++)
        {
            if (frame == 90)
            {
                // Event saturation independent of campaign: the full-battle cue count, not a new battle.
                GameAudioCue step = null;
                foreach (var cue in manager.Catalog.cues) if (cue.id == "step.stone") { step = cue; break; }
                float previousCooldown = step.cooldown; step.cooldown = 0; manager.StopEffects();
                try
                {
                    for (int i = 0; i < 3740; i++) GameEventBus.Publish(new AudioCueRequested("step.stone"));
                    GameEventBus.Publish(new AudioCueRequested("divine.blessing"));
                }
                finally { step.cooldown = previousCooldown; }
            }
            if (frame % 30 == 0) GameEventBus.Publish(new AudioCueRequested("summon.gold"));
            AudioListener.GetOutputData(output, 0);
            foreach (float value in output) { peak = Mathf.Max(peak, Mathf.Abs(value)); energy += value * value; samples++; }
            yield return null;
        }
        long bytes = 0, decodedEstimate = 0;
        foreach (var cue in manager.Catalog.cues) foreach (var clip in cue.clips)
        {
            bytes += Profiler.GetRuntimeMemorySizeLong(clip);
            if (clip.loadType == AudioClipLoadType.DecompressOnLoad) decodedEstimate += (long)clip.samples * clip.channels * 4;
        }
        foreach (var clip in manager.Catalog.music) bytes += Profiler.GetRuntimeMemorySizeLong(clip);
        var limiter = manager.GetComponentInChildren<GameAudioSafetyLimiter>();
        bool passed = peak > .00001f && peak <= 1 && limiter != null && limiter.ProcessedBlocks > 0 && manager.PeakVoices <= manager.VoiceLimit && manager.DroppedCues > 0 && manager.StolenVoices > 0 && rng == GameSaveService.Current.randomState;
        string[] args = Environment.GetCommandLineArgs(); int at = Array.IndexOf(args, "-audioOutput");
        string folder = at >= 0 && at + 1 < args.Length ? args[at + 1] : Path.Combine(Application.persistentDataPath, "AudioValidation");
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "audio-executable.csv"), "platform,output_peak,output_rms,clip_memory_bytes,decoded_short_estimate_bytes,voice_limit,peak_voices,dropped_cues,stolen_voices,limiter_blocks,rng_unchanged,passed\n" +
            Application.platform + "," + peak.ToString("R", CultureInfo.InvariantCulture) + "," + Math.Sqrt(energy / Math.Max(1, samples)).ToString("R", CultureInfo.InvariantCulture) + "," + (bytes > 0 ? bytes.ToString(CultureInfo.InvariantCulture) : "unavailable") + "," + decodedEstimate + "," + manager.VoiceLimit + "," + manager.PeakVoices + "," + manager.DroppedCues + "," + manager.StolenVoices + "," + (limiter == null ? 0 : limiter.ProcessedBlocks) + "," + (rng == GameSaveService.Current.randomState) + "," + passed + "\n");
        Debug.Log("[P12 Executable audio] output peak=" + peak + "; passed=" + passed);
        Application.Quit(passed ? 0 : 1);
    }
}
