using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed partial class AudioCatalogValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 15;
    public void OnPreprocessBuild(BuildReport report) { AudioBuildPreparation.Prepare(); Validate(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath)); }
    [MenuItem("Infinite Gacha/Audio/Validate catalog")]
    public static void ValidateMenu() { Validate(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath)); Debug.Log("[P12 Audio] Catalog valid."); }
    public static void Validate(GameAudioCatalog catalog)
    {
        if (catalog == null || catalog.schemaVersion != 1 || catalog.mixer == null) throw new BuildFailedException("Missing/versioned audio catalog or mixer");
        if (catalog.groups == null || catalog.groups.Length != 6 || catalog.music == null || catalog.music.Length != 12) throw new BuildFailedException("Audio groups/music count invalid");
        foreach (var group in catalog.groups) if (group == null) throw new BuildFailedException("Null mixer group");
        foreach (var clip in catalog.music) if (clip == null) throw new BuildFailedException("Missing music state");
        if (catalog.desktopVoices < 1 || catalog.desktopVoices > 29 || catalog.mobileVoices < 1 || catalog.mobileVoices > catalog.desktopVoices || catalog.bpm <= 0 || catalog.crossfadeSeconds <= 0) throw new BuildFailedException("Audio budget/beat grid invalid");
        var ids = new HashSet<string>();
        long decoded = 0;
        foreach (var cue in catalog.cues)
        {
            if (cue == null || string.IsNullOrWhiteSpace(cue.id) || !ids.Add(cue.id)) throw new BuildFailedException("Duplicate/empty audio id");
            if (cue.clips == null || (!cue.optionalVoice && cue.clips.Length == 0)) throw new BuildFailedException("Missing audio clip: " + cue.id);
            foreach (var clip in cue.clips) if (clip == null || clip.channels != 1) throw new BuildFailedException("Null/nonmono audio clip: " + cue.id);
            foreach (var clip in cue.clips) if (clip.loadType == AudioClipLoadType.DecompressOnLoad) decoded += (long)clip.samples * clip.channels * 4;
            if (!Enum.IsDefined(typeof(GameAudioGroup), cue.group) || cue.cooldown < 0 || cue.priority < 0 || cue.priority > 255 || cue.pitch.x <= 0 || cue.pitch.y < cue.pitch.x || cue.volume.x < 0 || cue.volume.y > 1 || cue.volume.y < cue.volume.x || cue.maxDistance <= 0) throw new BuildFailedException("Audio ranges invalid: " + cue.id);
        }
        foreach (var id in AudioPlaceholderBuilder.CueIds) if (!ids.Contains(id)) throw new BuildFailedException("Orphan required audio id: " + id);
        foreach (var id in GameAudioMappings.EventCues) if (!ids.Contains(id)) throw new BuildFailedException("Orphan event audio id: " + id);
        ValidateLayers(ids,ref decoded);
        if (catalog.maxDecodedClipBytes <= 0 || decoded > catalog.maxDecodedClipBytes) throw new BuildFailedException("Decoded audio exceeds the combined catalog/layer budget: " + decoded);
    }
}
