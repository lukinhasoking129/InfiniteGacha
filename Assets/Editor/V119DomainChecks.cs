using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static partial class V119DomainChecks
{
    static int checks; static string folder;
    static int loggedErrors;static string firstLoggedError;
    static void ObserveErrors(string message,string trace,LogType type)
    {if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert){loggedErrors++;if(firstLoggedError==null)firstLoggedError=message;}}
    static void ReleaseEditorFixture(GameObject node)
    {
        if(node==null)return;
        // EditMode need not dispatch lifecycle for fixtures that never entered play.
        foreach(var router in node.GetComponentsInChildren<GameAudioEventRouter>(true))typeof(GameAudioEventRouter).GetMethod("OnDisable",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(router,null);
        foreach(var fx in node.GetComponentsInChildren<CombatPresentationController>(true))typeof(CombatPresentationController).GetMethod("Unsubscribe",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(fx,null);
        foreach(var audio in node.GetComponentsInChildren<GameAudioManager>(true))typeof(GameAudioManager).GetMethod("OnDestroy",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(audio,null);
    }
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        folder = "Docs/0.119.0/Domain/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"); Directory.CreateDirectory(folder);
        string original = JsonUtility.ToJson(GameSaveService.Current); float scale = Time.timeScale;
        loggedErrors=0;firstLoggedError=null;Application.logMessageReceived+=ObserveErrors;
        try
        {
            Check(GameSaveService.IsValidationSession, "Isolated validation required");
            int core = (int)typeof(GachaDomainChecks).GetMethod("RunAll", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            Check(core >= 505, "Existing core suite count");
            File.WriteAllText(folder + "/core.txt", "PASS " + core + " existing pure checks. No historical Docs regenerated.");
            Catalog(); Routing(); Pool(); Refinement(); Determinism(); PreviousSave();
            Check(Time.timeScale == scale, "Audio changed global timeScale");
            Check(loggedErrors==0,"Logged errors invalidate run: "+loggedErrors+"; "+firstLoggedError);
            File.WriteAllText(folder + "/result.txt", "PASS " + checks + " current checks + " + core + " existing core. Not full historical suite/build/device/perceptual certification.");
            Debug.Log("V119_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { File.WriteAllText(folder + "/result.txt", "FAIL " + checks + "\n" + e); Debug.LogException(e); EditorApplication.Exit(1); }
        finally { Application.logMessageReceived-=ObserveErrors;JsonUtility.FromJsonOverwrite(original, GameSaveService.Current); }
    }
    static void Catalog()
    {
        var catalog = Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath); AudioCatalogValidator.Validate(catalog);
        var report = new StringBuilder("id,variant,source,rate,channels,seconds,peak,rms,provenance\n"); long decoded = 0; int absentVoices = 0;
        foreach (var cue in catalog.cues)
        {
            if (cue.optionalVoice && cue.clips.Length == 0) absentVoices++;
            for (int v = 0; v < cue.clips.Length; v++)
            {
                var clip = cue.clips[v]; string path = AssetDatabase.GetAssetPath(clip);
                Check(path.StartsWith("Assets/Audio/Placeholder/", StringComparison.Ordinal), "Unlicensed/unaudited audio source: " + path);
                Check(clip.channels == 1, "Unexpected nonmono cue");
                if (clip.loadType != AudioClipLoadType.DecompressOnLoad) continue;
                var samples = new float[clip.samples]; Check(clip.GetData(samples, 0), "Cannot audit decoded clip " + cue.id);
                double energy = 0; float peak = 0;
                bool finite = true;
                foreach (float value in samples) { finite &= !float.IsNaN(value) && !float.IsInfinity(value); peak = Mathf.Max(peak, Mathf.Abs(value)); energy += value * value; }
                Check(finite, "Nonfinite source sample");
                Check(peak > 0 && peak < 1, "Silent/clipped source"); decoded += samples.Length * 4L;
                report.AppendLine(cue.id + "," + v + "," + path + "," + clip.frequency + ",1," + clip.length.ToString("R", CultureInfo.InvariantCulture) + "," + peak.ToString("R", CultureInfo.InvariantCulture) + "," + Math.Sqrt(energy / samples.Length).ToString("R", CultureInfo.InvariantCulture) + ",original-local-synthesis-PROVISIONAL");
            }
        }
        Check(decoded <= catalog.maxDecodedClipBytes && absentVoices == 5, "Decoded budget/optional voice audit");
        File.WriteAllText(folder + "/catalog.csv", report.ToString());
        File.WriteAllText(folder + "/catalog-scope.txt", "Decoded cue bytes=" + decoded + "; missing voice IDs=" + absentVoices + ". All inspected cues are original local synthesis, not licensed field foley or approved performances. Streaming ambience/music imports checked by catalogue validator but not decoded by this audit. No hearing/naturalness PASS.");
        Check(GameAudioMappings.KnownMaterialCue(HeroArmor.None) == null && GameAudioMappings.KnownMaterialCue(HeroArmor.ArcaneRobe) == null && GameAudioMappings.KnownMaterialCue(HeroArmor.ModernVest) == null, "Unknown material masquerades as cloth/metal");
        Check(GameAudioMappings.KnownMaterialCue(HeroArmor.Plate) == "impact.metal" && GameAudioMappings.KnownMaterialCue(HeroArmor.Padded) == "impact.cloth", "Known material identity");
        foreach (var weapon in new[] { HeroWeapon.LongSword, HeroWeapon.Mace, HeroWeapon.Spear, HeroWeapon.Crossbow, HeroWeapon.Pistol, HeroWeapon.Staff })
            Check(catalog.cues.Any(c => c.id == GameAudioMappings.WeaponCue(weapon)), "Family has no cue");
        var unit = new CombatUnit { enemy = true, enemyArchetype = WorldEnemyArchetype.Wolves };
        Check(!GameAudioMixPolicy.BipedSteps(unit), "Wolf uses human steps"); unit.enemyArchetype = WorldEnemyArchetype.GiantInsects;
        Check(!GameAudioMixPolicy.BipedSteps(unit), "Insect uses human steps"); unit.enemyArchetype = WorldEnemyArchetype.Goblins;
        Check(GameAudioMixPolicy.BipedSteps(unit), "Goblin lost supported biped proxy"); unit.mounted = true;
        Check(!GameAudioMixPolicy.BipedSteps(unit), "Mounted rider uses human walking sounds");
        foreach (float value in new[] { -100f, -1f, -.4f, 0, .4f, 1f, 100f, float.NaN, float.PositiveInfinity })
        { float result = GameAudioSafetyLimiter.Limit(value); Check(!float.IsNaN(result) && result >= -1 && result <= 1, "Limiter invalid"); }
        Check(GameAudioSafetyLimiter.Limit(.4f) == .4f, "Limiter is a blanket gain change");
    }
    static void Routing()
    {
        var save = GameSaveService.Current; var prior = save.activeMission;
        var source = new CombatUnit { id = "v119-source", weapon = HeroWeapon.LongSword, hp = 100, maxHp = 100 };
        var target = new CombatUnit { id = "v119-target", armor = HeroArmor.Plate, hp = 100, maxHp = 100 };
        var run = new MissionRun { floor = 1 }; run.heroes.Add(source); run.heroes.Add(target); save.activeMission = run;
        var node = new GameObject("V119 router"); var router = node.AddComponent<GameAudioEventRouter>(); router.Initialize(null);
        var cues = new List<AudioCueRequested>(); Action<AudioCueRequested> observe = e => cues.Add(e); GameEventBus.Subscribe(observe);
        string before = JsonUtility.ToJson(save);
        try
        {
            GameEventBus.Publish(new HeroHit(1, source.id, target.id, 8)); GameEventBus.Publish(new HeroDamaged(1, target.id, 8, 92));
            GameEventBus.Publish(new CriticalHit(1, source.id, target.id, 8));
            Check(cues.Count == 0 && router.PendingFacts == 1, "Contacts not coalesced before same-frame drain"); router.PumpCaptureForValidation();
            Check(cues.Count(c => c.role == GameAudioRole.Critical) == 1 && cues.Count(c => c.role == GameAudioRole.Resonance) == 1 && cues.Count == 2, "Duplicate full impacts on critical");
            Check(router.CoalescedDamage == 1 && router.CoalescedCritical == 1, "Critical pairing counters"); cues.Clear();
            GameEventBus.Publish(new HeroHit(1, source.id, target.id, 8)); GameEventBus.Publish(new HeroDamaged(1, target.id, 8, 84));
            GameEventBus.Publish(new HeroDamaged(1, target.id, 8, 76)); router.PumpCaptureForValidation();
            Check(cues.Count(c => c.role == GameAudioRole.Contact) == 2 && cues.Count(c => c.id == "combat.damage") == 1, "Standalone damage swallowed by hit pairing"); cues.Clear();
            GameEventBus.Publish(new HeroHit(1, source.id, target.id, 0)); router.PumpCaptureForValidation();
            Check(cues.Count == 1 && cues[0].id == "combat.damage" && cues[0].gain < .3f, "Zero damage claims immunity/material/pain"); cues.Clear();
            target.armor = HeroArmor.ArcaneRobe;
            GameEventBus.Publish(new HeroHit(1, "missing-source", target.id, 1)); router.PumpCaptureForValidation();
            Check(cues.Count == 1 && cues[0].id == "combat.damage", "Unknown attacker/material invented"); cues.Clear();
            target.armor = HeroArmor.Plate;
            GameEventBus.Publish(new HeroHit(1,source.id,target.id,8));source.weapon=HeroWeapon.Mace;target.armor=HeroArmor.ArcaneRobe;
            router.PumpCaptureForValidation();
            Check(cues.Any(c=>c.id=="weapon.sword")&&cues.Any(c=>c.id=="impact.metal")&&!cues.Any(c=>c.id=="weapon.impact"),"Post-hit equipment change rewrote the recorded contact");
            cues.Clear();source.weapon=HeroWeapon.LongSword;target.armor = HeroArmor.Plate; before = JsonUtility.ToJson(save);
            GameEventBus.Publish(new HeroDied(1, target.id)); GameEventBus.Publish(new HeroDied(1, target.id));
            Check(cues.Count == 1 && cues[0].id == "combat.death", "Duplicate official death cue"); cues.Clear();
            for (int i = 0; i < 129; i++) GameEventBus.Publish(new HeroHit(1, source.id, target.id, 1));
            Check(router.PendingFacts == 128 && router.OverflowedFacts == 1, "Unbounded fact queue"); router.PumpCaptureForValidation(); cues.Clear();
            GameEventBus.Publish(new HeroHit(1, source.id, target.id, 8));
            // EditMode does not dispatch MonoBehaviour enable/disable callbacks. Exercise the adapter explicitly here;
            // the separate PlayMode check exercises actual Unity lifecycle dispatch.
            typeof(GameAudioEventRouter).GetMethod("OnDisable", BindingFlags.NonPublic|BindingFlags.Instance).Invoke(router, null);
            Check(router.PendingFacts == 0, "Disable leaves pending feedback"); GameEventBus.Publish(new HeroHit(1, source.id, target.id, 8));
            Check(router.PendingFacts == 0 && cues.Count == 0, "Disabled router still subscribed");
            Check(before == JsonUtility.ToJson(save), "Routing mutated campaign/unit/RNG");
        }
        finally { GameEventBus.Unsubscribe(observe); typeof(GameAudioEventRouter).GetMethod("OnDisable", BindingFlags.NonPublic|BindingFlags.Instance).Invoke(router, null); UnityEngine.Object.DestroyImmediate(node); save.activeMission = prior; }
    }
}
