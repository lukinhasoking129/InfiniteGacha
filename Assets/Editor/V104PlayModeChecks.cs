using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Empty-scene PlayMode fixtures; never opens the player's campaign.</summary>
[InitializeOnLoad]
public static partial class V104PlayModeChecks
{
    const string Active = "V104.Active", Graphics = "V104.Graphics", Report = "V104.Report";
    static IEnumerator task; static IDisposable isolated;
    static bool ended; static int checks, exit; static double deadline; static string error;
    static string Folder => SessionState.GetString(Report, "Docs/0.104.0/PlayMode");
    static V104PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch() => Begin(true);
    public static void RunHeadlessBatch() => Begin(false);
    static void Begin(bool graphics)
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetString(Report, "Docs/0.104.0/" + (graphics ? "Captures/" : "Headless/") + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Active, true); SessionState.SetBool(Graphics, graphics);
        Subscribe(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorApplication.EnterPlaymode();
    }
    static void Subscribe()
    {
        task = null; ended = false; checks = exit = 0; error = null;
        deadline = EditorApplication.timeSinceStartup + 180;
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
            if (task == null) { isolated = GameSaveService.OpenIsolatedValidationStore(); task = Run(); }
            if (!task.MoveNext()) Finish(true, "Native weapons, hand sockets, transitions, render and cleanup; isolated fixtures, not device certification");
        }
        catch (Exception e) { Finish(false, e.ToString()); }
    }
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    static IEnumerator Frame()
    { int start = Time.frameCount; while (Time.frameCount == start) yield return null; }
    static IEnumerator Run()
    {
        Directory.CreateDirectory(Folder);
        var save = GameSaveService.Current; string untouched = JsonUtility.ToJson(save);
        int initialCameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        var root = new GameObject("V104IsolatedWeapons");
        var units = new CombatUnit[6]; var avatars = new GameObject[6];
        var metrics = new System.Text.StringBuilder("Unity Editor isolated six-hero fixture; no full-scene FPS claim\n");
        try
        {
            CheckLegacyBatching(root.transform);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 6; i++)
            {
                units[i] = V104DomainChecks.Sample(MeshyWeaponsBuilder.Weapons[i]);
                avatars[i] = ProceduralAvatarFactory.Build(units[i], root.transform, 29);
                avatars[i].transform.localPosition = Vector3.right * (i - 2.5f) * 1.75f;
                var view = avatars[i].GetComponent<ModularCharacterView>(); view.enabled = false;
                avatars[i].GetComponent<ProceduralAvatarMotion>().enabled = false;
                view.Sample("Idle", .2f);
                Check(avatars[i].GetComponentsInChildren<MeshyWeaponSocket>(true).Length == 2, "Missing socket observers");
                foreach (var group in avatars[i].GetComponentsInChildren<LODGroup>(true)) if (group.enabled) group.ForceLOD(0);
            }
            watch.Stop(); metrics.AppendLine("Build six avatars ms=" + watch.Elapsed.TotalMilliseconds);
            yield return null; var frame = Frame(); while (frame.MoveNext()) yield return null;
            for (int i = 0; i < 6; i++)
            {
                var avatar = avatars[i]; var view = avatar.GetComponent<ModularCharacterView>();
                var renderers = avatar.GetComponentsInChildren<MeshRenderer>(true);
                Check(Array.FindAll(renderers, r => r.name.StartsWith("MeshyLOD")).Length == 3, "Duplicate/missing native main-hand");
                foreach (var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true))
                    foreach (var node in binding.GetComponentsInChildren<Transform>(true))
                        if (node.name.StartsWith("Meshy."))
                        { Check(Vector3.Distance(node.position, binding.transform.position) < .002f, "Grip is not on palm socket");
                            Check(Vector3.Dot(node.forward, node.parent.forward) > .999f, "Authored tool-hand frame discarded"); }
                int transforms = avatar.GetComponentsInChildren<Transform>(true).Length;
                watch.Restart();
                for (int n = 0; n < 100; n++) foreach (var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
                watch.Stop(); metrics.AppendLine(MeshyWeaponsBuilder.Names[i] + " no-op100 ms=" + watch.Elapsed.TotalMilliseconds);
                Check(transforms == avatar.GetComponentsInChildren<Transform>(true).Length, "No-op refresh grows objects");
            }
            if (SessionState.GetBool(Graphics, false)) CaptureWeapons(root, avatars);
            // Changes occur only on disposable units, not the save or domain commands.
            var changing = avatars[0].GetComponent<ModularCharacterView>();
            foreach (var weapon in new[] { HeroWeapon.Dagger, HeroWeapon.Bow, HeroWeapon.Axe, HeroWeapon.Sword })
            {
                units[0].weapon = weapon; units[0].offHandWeapon = HeroWeapon.Dagger; changing.RefreshEquipment(true);
                frame = Frame(); while (frame.MoveNext()) yield return null;
                foreach (var binding in avatars[0].GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
                int native = Array.FindAll(avatars[0].GetComponentsInChildren<MeshRenderer>(true), r => r.name.StartsWith("MeshyLOD") && r.gameObject.activeInHierarchy).Length;
                Check(native == (weapon == HeroWeapon.Bow ? 3 : 6), "Refresh duplicates or retains previous native weapon");
            }
            units[0].usingRustyWeapon = true; changing.RefreshEquipment(true);
            frame = Frame(); while (frame.MoveNext()) yield return null;
            foreach (var binding in avatars[0].GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
            Check(Array.FindAll(avatars[0].GetComponentsInChildren<MeshRenderer>(true), r => r.name.StartsWith("MeshyLOD") && r.gameObject.activeInHierarchy).Length == 3, "Emergency main-hand should keep original; off-hand preserved");
            Check(untouched == JsonUtility.ToJson(save), "Presentation changes campaign/RNG");
            Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length == initialCameras, "Capture camera not released");
            metrics.AppendLine("Six avatars transforms=" + root.GetComponentsInChildren<Transform>(true).Length);
            metrics.AppendLine("Cameras outside transient captures=" + (UnityEngine.Object.FindObjectsOfType<Camera>().Length - initialCameras));
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { UnityEngine.Object.DestroyImmediate(root); MeshyWeaponPresentation.UseLegacyForComparison = false; }
        yield return null; var cleanupFrame = Frame(); while (cleanupFrame.MoveNext()) yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<MeshyWeaponSocket>().Length == 0, "Socket survives avatar disposal");
        Check(Array.FindAll(Resources.FindObjectsOfTypeAll<RenderTexture>(), r => r.name == "V104CaptureTarget").Length == 0, "Owned capture RenderTexture leak");
    }
    static void Finish(bool success, string reason)
    {
        if (ended) return; ended = true; exit = success ? 0 : 1;
        (task as IDisposable)?.Dispose(); task = null; isolated?.Dispose(); isolated = null;
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "/result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
