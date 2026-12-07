using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Bounded exact-weapon fixtures; frame-separated captures in smaller jobs.</summary>
[InitializeOnLoad]
public static partial class V115PlayModeChecks
{
    const string Active = "V115.Active", Report = "V115.Report", Part = "V115.Part";
    static IEnumerator task; static IDisposable isolated;
    static bool ended; static int checks, exit; static double deadline; static string error;
    static string Folder => SessionState.GetString(Report, "Docs/0.115.0/Captures");
    static V115PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch() => Start(0);
    public static void RunBladesBatch() => Start(1);
    public static void RunHighResolutionBatch() => Start(2);
    public static void RunAspectsBatch() => Start(3);
    static void Start(int part)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetInt(Part, part);
        SessionState.SetString(Report, "Docs/0.115.0/Captures/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Active, true); Subscribe();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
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
                isolated = GameSaveService.OpenIsolatedValidationStore(); task = Sequence(RunWeapons());
            }
            if (!task.MoveNext()) Finish(true, "Windows Editor isolated fixtures/captures; not device certification or newly authored weapon animation.");
        }
        catch (Exception e) { Finish(false, e.ToString()); }
    }
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    static IEnumerator Frame() { int start = Time.frameCount; while (Time.frameCount == start) yield return null; }
    static IEnumerator Sequence(IEnumerator source)
    {
        try
        {
            while(source.MoveNext())
            {
                if(source.Current is IEnumerator child)
                {
                    var nested=Sequence(child);
                    try { while(nested.MoveNext()) yield return nested.Current; }
                    finally { (nested as IDisposable)?.Dispose(); }
                }
                else yield return source.Current;
            }
        }
        finally { (source as IDisposable)?.Dispose(); }
    }
    static void Finish(bool success, string reason)
    {
        if (ended) return; ended = true; exit = success ? 0 : 1;
        (task as IDisposable)?.Dispose(); task = null; isolated?.Dispose(); isolated = null;
        MeshyTenWeaponsPresentation.UsePreviousForComparison = false;
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "/result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
    static GameObject Avatar(HeroWeapon weapon, bool female, Transform parent)
    {
        var unit = V115DomainChecks.Sample(weapon); unit.gender = female ? HeroGender.Feminino : HeroGender.Masculino;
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
        var root = new GameObject("V115DisposableWeapons");
        var metrics = new StringBuilder("Windows Unity Editor, empty-scene isolated gallery. Synchronous build/refresh CPU only, not arena FPS/input latency.\n");
        metrics.AppendLine(SystemInfo.processorType + " / " + SystemInfo.graphicsDeviceName);
        metrics.AppendLine("Quality="+GameQualityProfile.Current+"; real-frame boundary and unused-asset unload after each capture.");
        try
        {
            int part = SessionState.GetInt(Part, 0);
            var weapons = part == 2 ? new[] { HeroWeapon.Shield, HeroWeapon.Pistol, HeroWeapon.Nodachi } : part == 3 ? new[] {HeroWeapon.Katana} : MeshyTenWeaponsBuilder.Weapons.Skip(part*5).Take(5);
            foreach (var weapon in weapons)
                foreach (bool female in part >= 2 ? new[] { false } : new[] { false, true })
                {
                    var watch = System.Diagnostics.Stopwatch.StartNew(); var avatar = Avatar(weapon, female, root.transform); watch.Stop();
                    metrics.AppendLine(weapon + "/" + female + " build CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3"));
                    try
                    {
                        var frame = Frame(); while (frame.MoveNext()) yield return null;
                        var view = avatar.GetComponent<ModularCharacterView>();
                        string action = weapon == HeroWeapon.Shield ? "Guard" : ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));
                        int nodes = avatar.GetComponentsInChildren<Transform>(true).Length;
                        foreach (string motion in new[] { "Idle", "Walk", "Run", action, "Hit", "Guard", "Death" })
                            for (int phase = 0; phase < 12; phase++)
                            {
                                view.Sample(motion, phase * .06f);
                                var exact = avatar.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Meshy." + weapon);
                                var socket = exact.GetComponentInParent<MeshyWeaponSocket>();
                                Check(Vector3.Distance(exact.position, socket.transform.position) < .002f, "Animated grip drift " + weapon + "/" + motion);
                                Check(exact.GetComponentsInChildren<MeshRenderer>().All(r => Finite(r.bounds.center) && Finite(r.bounds.size)), "Invalid posed bounds");
                                if (weapon == HeroWeapon.Pistol && motion == action)
                                    Check(Vector3.Dot(exact.GetComponentInChildren<MeshFilter>().transform.forward, view.Model.forward) > .999f, "Pistol barrel does not follow existing aim");
                            }
                        Check(avatar.GetComponentsInChildren<Transform>(true).Length == nodes, "Sampling rebuilds hierarchy");
                        watch.Restart(); for (int n = 0; n < 100; n++) foreach (var socket in avatar.GetComponentsInChildren<MeshyWeaponSocket>()) socket.RefreshNow();
                        watch.Stop(); metrics.AppendLine(weapon + "/" + female + " refresh100 CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3") + "; nodes=" + nodes);
                        Check(avatar.GetComponentsInChildren<Transform>(true).Length == nodes, "Refresh growth");
                        yield return CaptureWeapon(avatar, weapon, female, action);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(avatar); }
                    yield return null; GC.Collect();
                }
            // Two existing, compatible types on their original sockets; no equip permission changed.
            var dual = V115DomainChecks.Sample(HeroWeapon.Jian); dual.offHandWeapon = HeroWeapon.Shield;
            var both = ProceduralAvatarFactory.Build(dual, root.transform, 29);
            try
            {
                foreach(var weapon in new[] {HeroWeapon.Jian, HeroWeapon.Shield})
                {
                    var exact = both.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Meshy."+weapon);
                    Check(exact.GetComponentsInChildren<MeshFilter>().All(f=>MeshyTenWeaponsPresentation.Weapon(weapon).lods.Contains(f.sharedMesh)), "Wrong paired model");
                    Check(exact.GetComponentInParent<MeshyWeaponSocket>().name==(weapon==HeroWeapon.Shield?"Socket.Hand.L":"Socket.Hand.R"), "Paired socket mismatch");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(both); }
            Check(unchanged == JsonUtility.ToJson(GameSaveService.Current), "Gallery changes campaign/RNG");
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { UnityEngine.Object.DestroyImmediate(root); }
        yield return null; var cleanup = Frame(); while (cleanup.MoveNext()) yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<MeshyWeaponSocket>().Length == 0, "Socket leak");
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length == cameras && GameRenderPipeline.RegisteredCameraCount == registry, "Camera/registry leak");
        Check(!Resources.FindObjectsOfTypeAll<RenderTexture>().Any(r => r.name == "V115Capture"), "RenderTexture leak");
    }
    static bool Finite(Vector3 v) => !float.IsNaN(v.x + v.y + v.z) && !float.IsInfinity(v.x + v.y + v.z);
}
