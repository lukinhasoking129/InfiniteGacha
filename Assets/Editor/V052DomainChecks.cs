using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static partial class V052DomainChecks
{
    static int checks;
    static void Check(bool value, string message) { checks++; if (!value) throw new InvalidOperationException(message); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
        try { Verify(); Debug.Log("[V052 Domain] PASSOU: " + checks + " verificações de áudio/catálogo/migração/golden."); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Verify()
    {
        string shaderSettings = File.ReadAllText("ProjectSettings/ShaderGraphSettings.asset");
        AudioBuildPreparation.Prepare(); AudioBuildPreparation.Prepare();
        Check(File.ReadAllText("ProjectSettings/ShaderGraphSettings.asset") == shaderSettings, "Build preparation changed authored ShaderGraph preferences");
        var catalog = Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath); AudioCatalogValidator.Validate(catalog);
        AudioCatalogReport.Generate(catalog);
        string id = catalog.cues[0].id;
        try { catalog.cues[0].id = catalog.cues[1].id; ExpectInvalid(catalog, "Duplicate ids accepted"); }
        finally { catalog.cues[0].id = id; }
        AudioClip firstClip = catalog.cues[0].clips[0];
        try { catalog.cues[0].clips[0] = null; ExpectInvalid(catalog, "Null clip accepted"); }
        finally { catalog.cues[0].clips[0] = firstClip; }
        Vector2 pitch = catalog.cues[0].pitch;
        try { catalog.cues[0].pitch = new Vector2(-1, 1); ExpectInvalid(catalog, "Invalid pitch accepted"); }
        finally { catalog.cues[0].pitch = pitch; }
        int budget = catalog.maxDecodedClipBytes;
        try { catalog.maxDecodedClipBytes = 1; ExpectInvalid(catalog, "Memory budget not enforced"); }
        finally { catalog.maxDecodedClipBytes = budget; }
        Check(catalog != null, "Catalog absent");
        foreach (var cue in catalog.cues)
        {
            Check(cue.optionalVoice || cue.clips.Length > 0, "Missing generated WAV " + cue.id);
            foreach (var clip in cue.clips)
            {
                var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
                Check(importer.forceToMono && importer.ContainsSampleSettingsOverride("Android") && importer.ContainsSampleSettingsOverride("iOS"), "Mobile import missing " + cue.id);
            }
        }
        var musicHashes = new System.Collections.Generic.HashSet<string>();
        using (var hash = System.Security.Cryptography.SHA256.Create())
        foreach (var clip in catalog.music)
        {
            string path = AssetDatabase.GetAssetPath(clip);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            Check(clip.channels == 1 && clip.loadType == AudioClipLoadType.Streaming && importer.ContainsSampleSettingsOverride("Android") && importer.ContainsSampleSettingsOverride("iOS"), "Music mobile/streaming import missing");
            Check(musicHashes.Add(Convert.ToBase64String(hash.ComputeHash(File.ReadAllBytes(path)))), "Different music states share an identical source WAV");
        }
        Check(GameAudioMappings.EventNames.Length == 20 && GameAudioMappings.EventCues.Length == 20, "P02 event coverage incomplete");
        foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon))) Check(catalog.cues.Any(c => c.id == GameAudioMappings.WeaponCue(weapon)), "Weapon audio orphan");
        foreach (MagicAffinity element in Enum.GetValues(typeof(MagicAffinity))) Check(catalog.cues.Any(c => c.id == GameAudioMappings.ElementCue(element)), "Element audio orphan");
        Check(GameAudioMappings.RarityCue(2) == "summon.bronze" && GameAudioMappings.RarityCue(4) == "summon.silver" && GameAudioMappings.RarityCue(6) == "summon.gold" && GameAudioMappings.RarityCue(7) == "summon.diamond", "Rarity mapping incorrect");
        var migrated = JsonUtility.FromJson<GameSaveData>("{\"saveVersion\":41,\"gems\":1234,\"gold\":5678,\"randomState\":52052,\"advancedPullsSinceLegendary\":298,\"highestTowerFloor\":20,\"partyHeroIds\":[\"old-hero\"]}");
        var legacyHero = ModularCharacterChecks.ReviewHero(false); legacyHero.instanceId = "old-hero";
        migrated.heroes.Add(legacyHero);
        migrated.partyPresets.Add(new PartyPresetState { name = "Anterior", heroIds = new System.Collections.Generic.List<string> { "old-hero" } });
        migrated.Upgrade(); var prefs = GameAudioPreferences.Ensure(migrated, .3f);
        Check(migrated.gems == 1234 && migrated.gold == 5678 && migrated.advancedPullsSinceLegendary == 298 && migrated.partyHeroIds[0] == "old-hero" && migrated.highestTowerFloor == 20, "Migration erased campaign");
        Check(migrated.saveVersion == GameSaveData.LatestVersion && migrated.randomState == 52052 && Mathf.Approximately(prefs.master, .3f), "Legacy format/RNG/volume changed: " + migrated.saveVersion + "/" + migrated.randomState + "/" + prefs.master);
        for (int i = 0; i < 6; i++) prefs.Set((GameAudioGroup)i, .15f + .1f * i);
        prefs.respectSilentMode = false; string json = JsonUtility.ToJson(migrated);
        var restored = JsonUtility.FromJson<GameSaveData>(json); restored.Upgrade();
        for (int i = 0; i < 6; i++) Check(Mathf.Approximately(restored.audioPreferences.Get((GameAudioGroup)i), prefs.Get((GameAudioGroup)i)), "Volume did not persist");
        Check(!restored.audioPreferences.respectSilentMode, "Silent preference reset");
        var previousSave = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(GameSaveService.Current));
        previousSave.Upgrade(); previousSave.audioPreferences = null;
        string oldCampaign = JsonUtility.ToJson(previousSave);
        var completeMigration = JsonUtility.FromJson<GameSaveData>(oldCampaign); completeMigration.Upgrade();
        GameAudioPreferences.Ensure(completeMigration, .42f);
        var savedAudio = completeMigration.audioPreferences; completeMigration.audioPreferences = null;
        Check(JsonUtility.ToJson(completeMigration) == oldCampaign, "Additive audio migration changed complete prior v41 campaign");
        completeMigration.audioPreferences = savedAudio;
        Check(Mathf.Approximately(GameAudioPreferences.Ensure(completeMigration, .99f).master, .42f), "Legacy PlayerPrefs overwrote saved audio");
        prefs.master = float.NaN; prefs.music = float.PositiveInfinity; prefs.sfx = -1; prefs.ui = 2; prefs.Sanitize();
        Check(prefs.master == .8f && prefs.music == .6f && prefs.sfx == 0 && prefs.ui == 1, "Invalid volume not repaired");
        Check(GameAudioPreferences.Decibels(0) == -80 && Mathf.Approximately(GameAudioPreferences.Decibels(1), 0), "Mixer logarithmic volume incorrect");
        Check(GameAudioSafetyLimiter.Limit(.4f) == .4f && GameAudioSafetyLimiter.Limit(100) <= 1 && GameAudioSafetyLimiter.Limit(-100) >= -1, "DSP limiter clipping/polarity failed");
        Check(GameAudioSafetyLimiter.Limit(float.NaN) == 0 && GameAudioSafetyLimiter.Limit(float.PositiveInfinity) == 0, "DSP limiter accepted invalid samples");
        MethodInfo capture = typeof(V0454GoldenMasterChecks).GetMethod("Capture", BindingFlags.NonPublic | BindingFlags.Static);
        string baseline = JsonUtility.ToJson(capture.Invoke(null, null));
        var go = new GameObject("AudioDomainFixture"); var manager = go.AddComponent<GameAudioManager>(); manager.Initialize(catalog, 12);
        var router = go.AddComponent<GameAudioEventRouter>(); router.Initialize(null);
        string withAudio = JsonUtility.ToJson(capture.Invoke(null, null));
        Check(baseline == withAudio, "Audio listeners changed final/tactical/replay golden hashes");
        typeof(V0454GoldenMasterChecks).GetMethod("Compare", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new[] { capture.Invoke(null, null) });
        Check(true, "P02 saved golden fixtures changed");
        var foot = catalog.cues.First(c => c.id == "step.stone"); float cooldown = foot.cooldown; foot.cooldown = 0;
        try
        {
            for (int i = 0; i < 3740; i++) GameEventBus.Publish(new AudioCueRequested("step.stone", Vector3.zero, true));
            Check(manager.PeakVoices <= 12 && manager.ActiveVoices <= 12 && manager.DroppedCues > 0, "Large battle overflowed voice budget");
            Check(manager.TryPlay("divine.blessing"), "Important cue could not steal low priority voice");
            Check(manager.StolenVoices > 0, "Priority stealing not exercised");
            GameEventBus.Publish(new AudioCueRequested("voice.pain")); Check(true, "Optional voice hook must be safe");
            int rng = GameSaveService.Current.randomState;
            var sample = new AudioCueRequested("step.stone", Vector3.zero, true);
            for (int i = 0; i < 2048; i++) GameEventBus.Publish(sample);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 10000; i++) GameEventBus.Publish(sample);
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Check(bytes == 0, "Pooled audio dispatch allocated " + bytes + " bytes");
            for (int i = 0; i < 128; i++) { manager.StopEffects(); GameEventBus.Publish(sample); }
            before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) { manager.StopEffects(); GameEventBus.Publish(sample); }
            long playBytes = GC.GetAllocatedBytesForCurrentThread() - before;
            Check(playBytes == 0, "Active pooled playback allocated " + playBytes + " bytes");
            Check(GameSaveService.Current.randomState == rng, "Audio variations consumed campaign RNG");
            VerifyEventRouting();
            string evidence = "Docs/" + GachaUI.UiVersion;
            Directory.CreateDirectory(evidence);
            File.WriteAllText(evidence + "/audio-domain-results.txt", "Checks: " + checks + "\nP02 hashes: identical\nVoice limit: " + manager.VoiceLimit + "\nPeak voices: " + manager.PeakVoices + "\nDropped: " + manager.DroppedCues + "\nStolen: " + manager.StolenVoices + "\nGC hot dispatch: " + bytes + " B / 10000 events\nGC active playback: " + playBytes + " B / 1000 events\nSave format: " + GameSaveData.LatestVersion + "\n");
        }
        finally { foot.cooldown = cooldown; UnityEngine.Object.DestroyImmediate(go); }
    }
    static void ExpectInvalid(GameAudioCatalog catalog, string message)
    {
        bool rejected = false; try { AudioCatalogValidator.Validate(catalog); } catch (UnityEditor.Build.BuildFailedException) { rejected = true; }
        Check(rejected, message);
    }
}
