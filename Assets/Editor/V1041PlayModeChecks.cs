using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Bounded family fixtures, not a personal campaign or full regression run.</summary>
[InitializeOnLoad]
public static partial class V1041PlayModeChecks
{
    const string Active = "V1041.Active", Report = "V1041.Report";
    static IEnumerator task; static IDisposable isolated;
    static bool ended; static int checks, exit; static double deadline; static string error;
    static string Folder => SessionState.GetString(Report, "Docs/0.104.1/Captures");
    static V1041PlayModeChecks() { if (SessionState.GetBool(Active, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated validation required");
        SessionState.SetString(Report, "Docs/0.104.1/Captures/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss"));
        SessionState.SetBool(Active, true); Subscribe();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); EditorApplication.EnterPlaymode();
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
            if (!task.MoveNext()) Finish(true, "Family variants, both hands, refresh/fallback, captures and cleanup; isolated fixture only.");
        }
        catch (Exception e) { Finish(false, e.ToString()); }
    }
    static void Check(bool ok, string reason) { checks++; if (!ok) throw new InvalidOperationException(reason); }
    static IEnumerator Frame()
    { int start = Time.frameCount; while (Time.frameCount == start) yield return null; }
    static readonly HeroWeapon[] Weapons = { HeroWeapon.Falchion, HeroWeapon.Mace, HeroWeapon.Javelin, HeroWeapon.Wand, HeroWeapon.GreatAxe, HeroWeapon.Seax };
    static CombatUnit Sample(int i)
    {
        var unit = V104DomainChecks.Sample(Weapons[i]);
        unit.offHandWeapon = i == 0 ? HeroWeapon.Club : i == 1 ? HeroWeapon.Shield : i == 2 ? HeroWeapon.Scimitar : HeroWeapon.None;
        return unit;
    }
    static GameObject Build(CombatUnit unit, Transform parent, int index)
    {
        var avatar = ProceduralAvatarFactory.Build(unit, parent, 29);
        avatar.transform.localPosition = Vector3.right * (index - 2.5f) * 1.7f;
        var view = avatar.GetComponent<ModularCharacterView>(); view.enabled = false;
        avatar.GetComponent<ProceduralAvatarMotion>().enabled = false; view.Sample("Idle", .2f);
        foreach (var group in avatar.GetComponentsInChildren<LODGroup>(true)) if (group.enabled) group.ForceLOD(0);
        return avatar;
    }
    static int NativeCount(GameObject avatar) => Array.FindAll(avatar.GetComponentsInChildren<Transform>(true), t => t.name.StartsWith("Meshy.") && t.gameObject.activeInHierarchy).Length;
    static IEnumerator Run()
    {
        Directory.CreateDirectory(Folder);
        string untouched = JsonUtility.ToJson(GameSaveService.Current);
        int camerasBefore = UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        var root = new GameObject("V1041IsolatedFamilies"); var avatars = new GameObject[6]; var units = new CombatUnit[6];
        var metrics = new System.Text.StringBuilder("Unity Editor empty-scene, six disposable units. Not arena FPS or input latency.\n");
        try
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 6; i++) { units[i] = Sample(i); avatars[i] = Build(units[i], root.transform, i); }
            watch.Stop(); metrics.AppendLine("Build six avatars ms=" + watch.Elapsed.TotalMilliseconds);
            yield return null; var frame = Frame(); while (frame.MoveNext()) yield return null;
            for (int i = 0; i < 6; i++)
            {
                bool representedOffHand = units[i].offHandWeapon != HeroWeapon.None && MeshyWeaponPresentation.Supports(units[i].offHandWeapon);
                Check(NativeCount(avatars[i]) == (representedOffHand ? 2 : 1), "Variant/off-hand mapping " + Weapons[i]);
                Check(Array.Exists(avatars[i].GetComponentsInChildren<Transform>(true), t => t.name == "Meshy." + Weapons[i]), "Wrong main-hand identity");
                if (representedOffHand)
                    Check(Array.Exists(avatars[i].GetComponentsInChildren<Transform>(true), t => t.name == "Meshy." + units[i].offHandWeapon), "Wrong off-hand identity");
                var bindings = avatars[i].GetComponentsInChildren<MeshyWeaponSocket>(true);
                foreach (var binding in bindings)
                    foreach (var node in binding.GetComponentsInChildren<Transform>(true))
                        if (node.name.StartsWith("Meshy."))
                        { Check(Vector3.Distance(node.position, binding.transform.position) < .002f, "Grip drift");
                            Check(Vector3.Dot(node.forward, node.parent.forward) > .999f, "Authored axis lost"); }
                int count = avatars[i].GetComponentsInChildren<Transform>(true).Length;
                watch.Restart(); for (int n = 0; n < 100; n++) foreach (var binding in bindings) binding.RefreshNow();
                watch.Stop(); metrics.AppendLine(Weapons[i] + " no-op100 ms=" + watch.Elapsed.TotalMilliseconds);
                Check(count == avatars[i].GetComponentsInChildren<Transform>(true).Length, "Repeated refresh grows hierarchy");
            }
            CaptureFamilies(root, avatars);
            var changing = avatars[0].GetComponent<ModularCharacterView>();
            foreach (var weapon in new[] { HeroWeapon.Kukri, HeroWeapon.Musket, HeroWeapon.Pike, HeroWeapon.Falchion })
            {
                units[0].weapon = weapon; changing.RefreshEquipment(true);
                frame = Frame(); while (frame.MoveNext()) yield return null;
                foreach (var binding in avatars[0].GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
                bool musketFallback = weapon == HeroWeapon.Musket && MeshyEquipmentRuinsPresentation.Weapon(weapon) == null;
                Check(NativeCount(avatars[0]) == (musketFallback ? 1 : 2), "Old visual retained after swap " + weapon);
            }
            units[0].usingRustyWeapon = true; changing.RefreshEquipment(true);
            frame = Frame(); while (frame.MoveNext()) yield return null;
            foreach (var binding in avatars[0].GetComponentsInChildren<MeshyWeaponSocket>(true)) binding.RefreshNow();
            Check(NativeCount(avatars[0]) == 1, "Emergency main-hand replaced; off-hand must remain");
            Check(untouched == JsonUtility.ToJson(GameSaveService.Current), "Campaign/RNG changed");
            Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length == camerasBefore, "Capture camera leaked");
            metrics.AppendLine("Fixture transforms=" + root.GetComponentsInChildren<Transform>(true).Length);
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { UnityEngine.Object.DestroyImmediate(root); MeshyWeaponPresentation.UseLegacyForComparison = false; }
        yield return null; var cleanup = Frame(); while (cleanup.MoveNext()) yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<MeshyWeaponSocket>().Length == 0, "Socket leaked");
        Check(Array.FindAll(Resources.FindObjectsOfTypeAll<RenderTexture>(), r => r.name == "V1041CaptureTarget").Length == 0, "RenderTexture leaked");
    }
    static void Finish(bool success, string reason)
    {
        if (ended) return; ended = true; exit = success ? 0 : 1;
        (task as IDisposable)?.Dispose(); task = null; isolated?.Dispose(); isolated = null;
        Directory.CreateDirectory(Folder); File.WriteAllText(Folder + "/result.txt", (success ? "PASS " : "FAIL ") + checks + "\n" + reason);
        if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
    }
}
