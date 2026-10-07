using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// Regression for teardown after removal of the native path cache.
public static class V0901DomainChecks
{
    static int checks;
    static void Require(bool ok, string message)
    { checks++; if (!ok) throw new InvalidOperationException(message); }

    public static void RunBatch()
    {
        GameObject first = null, second = null;
        FieldInfo active = typeof(TacticalNavMeshRuntime).GetField("active", BindingFlags.Static | BindingFlags.NonPublic);
        MethodInfo cleanup = typeof(TacticalNavMeshRuntime).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.NonPublic);
        object previous = active == null ? null : active.GetValue(null);
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0;
            string saveBefore = JsonUtility.ToJson(GameSaveService.Current);
            Require(active != null && previous == null, "Test requires an isolated scene singleton");
            Require(cleanup != null, "Missing navigation teardown hook");
            Require(typeof(TacticalNavMeshRuntime).GetField("paths", BindingFlags.Instance | BindingFlags.NonPublic) == null,
                "Removed path cache must not be reintroduced to mask a compiler error");
            first = new GameObject("V0901_UnregisteredNavMesh");
            first.AddComponent<TacticalNavMeshRuntime>();
            cleanup.Invoke(first.GetComponent<TacticalNavMeshRuntime>(), null);
            UnityEngine.Object.DestroyImmediate(first); first = null;
            Require(active.GetValue(null) == null, "Destroying an unbuilt surface left a singleton");

            first = new GameObject("V0901_OldSurface");
            var oldSurface = first.AddComponent<TacticalNavMeshRuntime>();
            second = new GameObject("V0901_ActiveSurface");
            var newSurface = second.AddComponent<TacticalNavMeshRuntime>();
            // Inject ownership only: no scene baking, render load or campaign RNG.
            active.SetValue(null, newSurface);
            // EditMode does not dispatch lifecycle messages for this runtime-only component.
            // Exercise the hook explicitly here; V092 PlayMode checks actual destruction.
            cleanup.Invoke(oldSurface, null);
            UnityEngine.Object.DestroyImmediate(first); first = null;
            Require(ReferenceEquals(active.GetValue(null), newSurface), "An old surface cleared its replacement");
            cleanup.Invoke(newSurface, null); UnityEngine.Object.DestroyImmediate(second); second = null;
            Require(active.GetValue(null) == null, "Active surface did not clear its singleton on destruction");
            Require(!TacticalNavMeshRuntime.ActiveReady, "Destroyed surface still reported ready");
            bool steered = TacticalNavMeshRuntime.TrySteer("test", 0f, 0f, 3f, 4f, out float x, out float z);
            Require(!steered && x == 3f && z == 4f, "No-surface compatibility fallback changed");
            Require(JsonUtility.ToJson(GameSaveService.Current) == saveBefore, "Teardown changed save/RNG");
            Directory.CreateDirectory("Docs/0.90.1");
            File.WriteAllText("Docs/0.90.1/navmesh-cleanup-domain.txt", "PASS " + checks +
                " checks: unbuilt/old/active surface destruction, singleton, fallback and unchanged validation save.\n" +
                "Explicit EditMode hook; real native destruction covered by V092 PlayMode. No render/NavMesh bake/player certification.\n");
            Debug.Log("V0901_DOMAIN_PASS " + checks);
            active.SetValue(null, previous);
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            if (first != null) UnityEngine.Object.DestroyImmediate(first);
            if (second != null) UnityEngine.Object.DestroyImmediate(second);
            if (active != null) active.SetValue(null, previous);
            Debug.LogException(e); EditorApplication.Exit(1);
        }
    }
}
