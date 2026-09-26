using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public static class AudioPlaceholderBuilder
{
    const string Root = "Assets/Audio/Placeholder/";
    public static readonly string[] CueIds = {
        "ui.click", "ui.confirm", "ui.deny", "ui.tab", "ui.favorite",
        "step.grass", "step.stone", "step.mud", "step.snow", "step.wood",
        "weapon.sword", "weapon.dagger", "weapon.axe", "weapon.polearm", "weapon.bow", "weapon.crossbow", "weapon.impact", "weapon.staff", "weapon.firearm", "weapon.shield", "weapon.thrown", "weapon.unarmed", "weapon.break",
        "impact.cloth", "impact.leather", "impact.metal", "combat.damage", "combat.critical", "combat.death", "combat.near-death", "combat.bleed",
        "skill.fire", "skill.water", "skill.wind", "skill.earth", "skill.light", "skill.shadow", "skill.space", "skill.neutral", "skill.awakened",
        "mission.enter", "mission.progress", "mission.victory", "mission.defeat", "summon.portal", "summon.bronze", "summon.silver", "summon.gold", "summon.diamond",
        "craft.hammer", "craft.rhythm-beat", "craft.rhythm-good", "craft.rhythm-bad", "craft.success", "craft.excellent", "craft.failure", "kitchen.prepare", "building.complete", "building.upgrade", "tutorial.complete", "achievement.unlock", "divine.blessing",
        "ambience.nexus", "ambience.wind", "ambience.rain", "ambience.storm", "voice.pain", "voice.effort", "voice.death", "voice.victory", "voice.refusal" };
    [MenuItem("Infinite Gacha/Audio/Generate original placeholders")]
    public static void Generate()
    {
        Directory.CreateDirectory(Root); Directory.CreateDirectory("Assets/Audio/Mixers"); Directory.CreateDirectory("Assets/Resources/Audio");
        var mixer = AudioMixerAssetFactory.Create("Assets/Audio/Mixers/GameAudio.mixer");
        const string path = "Assets/Resources/Audio/GameAudioCatalog.asset";
        var catalog = AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(path);
        if (catalog == null) { catalog = ScriptableObject.CreateInstance<GameAudioCatalog>(); AssetDatabase.CreateAsset(catalog, path); }
        catalog.mixer = mixer; catalog.groups = new AudioMixerGroup[6];
        string[] groups = { "Master", "Music", "SFX", "UI", "Voice", "Ambience" };
        for (int i = 0; i < groups.Length; i++)
        {
            var found = mixer.FindMatchingGroups(groups[i]);
            catalog.groups[i] = Array.Find(found, g => g.name == groups[i]);
            if (catalog.groups[i] == null) throw new InvalidOperationException("Missing mixer group " + groups[i]);
        }
        var cues = new List<GameAudioCue>();
        foreach (string id in CueIds)
        {
            bool voice = id.StartsWith("voice."), ambient = id.StartsWith("ambience.");
            var cue = new GameAudioCue { id = id, group = voice ? GameAudioGroup.Voice : ambient ? GameAudioGroup.Ambience : id.StartsWith("ui.") ? GameAudioGroup.UI : GameAudioGroup.SFX,
                optionalVoice = voice, spatial = id.StartsWith("weapon.") || id.StartsWith("impact.") || id.StartsWith("step.") || id.StartsWith("combat.") || id.StartsWith("skill."),
                priority = id.StartsWith("step.") ? 220 : id.Contains("death") || id.Contains("divine") ? 24 : id.StartsWith("ui.") ? 64 : 110,
                cooldown = id.StartsWith("step.") ? .09f : id == "combat.death" ? .18f : id == "mission.progress" ? 2 : .05f,
                duckSeconds = id.StartsWith("summon.") || id.Contains("death") || id.Contains("awakened") || id.Contains("divine") ? 1.2f : 0 };
            int count = voice ? 0 : ambient ? 1 : 2; cue.clips = new AudioClip[count];
            for (int v = 0; v < count; v++)
            {
                string wav = Root + id + "-" + v + ".wav";
                float duration = ambient ? 8 : id.StartsWith("step.") || id.StartsWith("ui.") ? .12f : id.Contains("diamond") ? 1.8f : id.Contains("gold") ? 1.3f : .45f;
                AudioWavSynthesizer.Write(wav, AudioWavSynthesizer.Effect(id, v, duration));
                Import(wav, ambient); cue.clips[v] = AssetDatabase.LoadAssetAtPath<AudioClip>(wav);
            }
            cues.Add(cue);
        }
        catalog.cues = cues.ToArray(); catalog.music = new AudioClip[Enum.GetValues(typeof(GameMusicState)).Length];
        foreach (GameMusicState state in Enum.GetValues(typeof(GameMusicState)))
        {
            string wav = Root + "music." + state + ".wav"; AudioWavSynthesizer.Write(wav, AudioWavSynthesizer.Music(state));
            Import(wav, true); catalog.music[(int)state] = AssetDatabase.LoadAssetAtPath<AudioClip>(wav);
        }
        EditorUtility.SetDirty(catalog); AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); AudioCatalogValidator.Validate(catalog);
        Debug.Log("[P12 Audio] Generated original WAVs and mixer: " + catalog.cues.Length + " cues, " + catalog.music.Length + " music states.");
    }
    static void Import(string path, bool streaming)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (AudioImporter)AssetImporter.GetAtPath(path); importer.forceToMono = true;
        var settings = importer.defaultSampleSettings; settings.compressionFormat = streaming ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
        settings.loadType = streaming ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
        settings.quality = .65f; settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate; settings.sampleRateOverride = AudioWavSynthesizer.SampleRate;
        settings.preloadAudioData = !streaming; importer.defaultSampleSettings = settings;
        importer.SetOverrideSampleSettings("Android", settings); importer.SetOverrideSampleSettings("iOS", settings); importer.SaveAndReimport();
    }
    public static void RunBatch()
    { try { Generate(); EditorApplication.Exit(0); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); } }
}
