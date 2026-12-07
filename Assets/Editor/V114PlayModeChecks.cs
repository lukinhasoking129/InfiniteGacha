using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Bounded exact-weapon fixtures. Arena integration is a separate guarded job.</summary>
[InitializeOnLoad]
public static partial class V114PlayModeChecks
{
    const string Active = "V114.Active", Report = "V114.Report", Arena = "V114.Arena", ArenaField = "V114.ArenaField", CaptureSize = "V114.CaptureSize";
    static IEnumerator task; static IDisposable isolated;
    static bool ended; static int checks, exit; static double deadline; static string error;
    static string Folder => SessionState.GetString(Report, "Docs/0.114.0/Captures");
    static V114PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch() => Start(false);
    public static void RunArenaBatch() => Start(true);
    public static void RunSwampArenaBatch() => StartArena(BattlefieldType.Swamp);
    public static void RunCityArenaBatch() => StartArena(BattlefieldType.BurningVillage);
    public static void RunSwampHighResolutionBatch() => StartArena(BattlefieldType.Swamp, true);
    public static void RunCityHighResolutionBatch() => StartArena(BattlefieldType.BurningVillage, true);
    static void StartArena(BattlefieldType field, bool highResolution = false)
    {
        SessionState.SetInt(ArenaField, (int)field); SessionState.SetBool(CaptureSize, highResolution);
        Start(true);
    }
    static void Start(bool arena)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetString(Report, "Docs/0.114.0/" + (arena ? "Arena" : "Captures") + "/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Arena, arena); SessionState.SetBool(Active, true); Subscribe();
        if (arena) EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        else EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        task = null; ended = false; checks = exit = 0; error = null;
        deadline = EditorApplication.timeSinceStartup + 240;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        Application.logMessageReceived -= Observe; Application.logMessageReceived += Observe;
    }
    static void Observe(string message, string trace, LogType type)
    { if (!ended && (type == LogType.Error || type == LogType.Exception)) error = message; }
    static void Tick()
    {
        if (ended && !EditorApplication.isPlaying)
        { SessionState.EraseBool(Active); EditorApplication.update -= Tick; Application.logMessageReceived -= Observe; EditorApplication.Exit(exit); return; }
        if (ended) return;
        if (error != null || EditorApplication.timeSinceStartup > deadline) { Finish(false, error ?? "Fixture timeout"); return; }
        if (!EditorApplication.isPlaying) return;
        try
        {
            if (task == null)
            {
                bool arena = SessionState.GetBool(Arena, false);
                var ui = arena ? UnityEngine.Object.FindObjectOfType<GachaUI>() : null;
                if (arena && (ui?.StartupUI == null || ui.Expedition == null)) return;
                isolated = GameSaveService.OpenIsolatedValidationStore(); task = arena ? RunArena(ui) : RunWeapons();
            }
            if (!task.MoveNext()) Finish(true, "Windows Editor isolated fixtures/captures; not device certification or newly authored weapon animation.");
        }
        catch (Exception e) { Finish(false, e.ToString()); }
    }
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    static IEnumerator Frame() { int start = Time.frameCount; while (Time.frameCount == start) yield return null; }
    static void Finish(bool success, string reason)
    {
        if (ended) return; ended = true; exit = success ? 0 : 1;
        (task as IDisposable)?.Dispose(); task = null; isolated?.Dispose(); isolated = null;
        MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = false;
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "/result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
    static GameObject Avatar(HeroWeapon weapon, bool female, Transform parent)
    {
        var unit = V104DomainChecks.Sample(weapon); unit.gender = female ? HeroGender.Feminino : HeroGender.Masculino;
        var avatar = ProceduralAvatarFactory.Build(unit, parent, 29);
        avatar.GetComponent<ModularCharacterView>().enabled = false;
        avatar.GetComponent<ProceduralAvatarMotion>().enabled = false;
        foreach (var lod in avatar.GetComponentsInChildren<LODGroup>(true)) if (lod.enabled) lod.ForceLOD(0);
        return avatar;
    }
    static IEnumerator RunWeapons()
    {
        Directory.CreateDirectory(Folder);
        string unchanged = JsonUtility.ToJson(GameSaveService.Current);
        int cameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length, registry = GameRenderPipeline.RegisteredCameraCount;
        var root = new GameObject("V114DisposableWeapons");
        var metrics = new StringBuilder("Windows Unity Editor, empty-scene isolated gallery. Synchronous build/refresh CPU only, not arena FPS/input latency.\n");
        metrics.AppendLine(SystemInfo.processorType + " / " + SystemInfo.graphicsDeviceName);
        try
        {
            foreach (var weapon in MeshyWeaponsSwampCityBuilder.Weapons)
                foreach (bool female in new[] { false, true })
                {
                    var watch = System.Diagnostics.Stopwatch.StartNew(); var avatar = Avatar(weapon, female, root.transform); watch.Stop();
                    metrics.AppendLine(weapon + "/" + female + " build CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3"));
                    try
                    {
                        var frame = Frame(); while (frame.MoveNext()) yield return null;
                        var view = avatar.GetComponent<ModularCharacterView>();
                        string action = ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));
                        int nodes = avatar.GetComponentsInChildren<Transform>(true).Length;
                        foreach (string motion in new[] { "Idle", "Walk", "Run", action, "Hit", "Guard", "Death" })
                            for (int phase = 0; phase < 12; phase++)
                            {
                                view.Sample(motion, phase * .06f);
                                var exact = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
                                var socket = exact.GetComponentInParent<MeshyWeaponSocket>();
                                Check(Vector3.Distance(exact.position, socket.transform.position) < .002f, "Animated grip drift " + weapon + "/" + motion);
                                Check(exact.GetComponentsInChildren<MeshRenderer>().All(r => Finite(r.bounds.center) && Finite(r.bounds.size)), "Invalid posed bounds");
                                if (weapon == HeroWeapon.Crossbow && motion == action)
                                    Check(Vector3.Dot(exact.GetComponentInChildren<MeshFilter>().transform.forward, view.Model.forward) > .999f, "Crossbow rail does not follow existing aim");
                            }
                        Check(avatar.GetComponentsInChildren<Transform>(true).Length == nodes, "Sampling rebuilds hierarchy");
                        watch.Restart(); for (int n = 0; n < 100; n++) foreach (var socket in avatar.GetComponentsInChildren<MeshyWeaponSocket>()) socket.RefreshNow();
                        watch.Stop(); metrics.AppendLine(weapon + "/" + female + " refresh100 CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3") + "; nodes=" + nodes);
                        Check(avatar.GetComponentsInChildren<Transform>(true).Length == nodes, "Refresh growth");
                        CaptureWeapon(avatar, weapon, female, action);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    yield return null; GC.Collect();
                }
            // Both socket sides exercise the exact model; not a new equip permission.
            var dual = V104DomainChecks.Sample(HeroWeapon.Wand); dual.offHandWeapon = HeroWeapon.Wand;
            var both = ProceduralAvatarFactory.Build(dual, root.transform, 29);
            try
            {
                Check(both.GetComponentsInChildren<Transform>(true).Count(t => t.name == "Meshy.Wand") == 2, "Exact off-hand missing");
                foreach (var exact in both.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Meshy.Wand"))
                {
                    Check(exact.GetComponentsInChildren<MeshFilter>().All(f => MeshyWeaponsSwampCityPresentation.Weapon(HeroWeapon.Wand).lods.Contains(f.sharedMesh)), "Off-hand uses old family");
                    Check(exact.GetComponentInParent<MeshyWeaponSocket>() != null && Vector3.Distance(exact.position, exact.GetComponentInParent<MeshyWeaponSocket>().transform.position) < .002f, "Off-hand grip drift");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(both); }
            Check(unchanged == JsonUtility.ToJson(GameSaveService.Current), "Gallery changes campaign/RNG");
            CaptureProps(root);
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
        yield return null; var cleanup = Frame(); while (cleanup.MoveNext()) yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<MeshyWeaponSocket>().Length == 0, "Socket leak");
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length == cameras && GameRenderPipeline.RegisteredCameraCount == registry, "Camera/registry leak");
        Check(!Resources.FindObjectsOfTypeAll<RenderTexture>().Any(r => r.name == "V114Capture"), "RenderTexture leak");
    }
    static bool Finite(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);
}

