using System;
using UnityEngine;

/// Small validation-only fixtures for the batching ownership contract.
public static class PerformanceRuntimeChecks
{
    public static void CheckBatch()
    {
        if (!GameSaveService.IsValidationSession || !PresentationPerformance.Enabled) return;
        var root = new GameObject("BatchContractFixture");
        // This fixture must use a shipped Resources shader, not an editor-only
        // built-in variant that can legitimately be stripped from a player.
        var shader = Resources.Load<Shader>("ArenaFlat");
        Require(shader != null, "Shipped fixture shader available");
        var material = new Material(shader);
        try
        {
            var a = Cube(root.transform, material, "StaticA", 0, false);
            var b = Cube(root.transform, material, "StaticB", 2, false);
            var collider = Cube(root.transform, material, "Collision", 4, true);
            var objective = Cube(root.transform, material, "Dynamic", 6, false);
            int expectedVertices = a.GetComponent<MeshFilter>().sharedMesh.vertexCount * 2;
            string before = JsonUtility.ToJson(GameSaveService.Current);
            Require(StaticSceneryBatch.Combine(root.transform, objective.transform) == 2, "Only two immutable leaves can merge");
            var batch = root.transform.Find("SceneryBatch_0_0");
            Require(batch != null, "Combined mesh created");
            var mesh = batch.GetComponent<MeshFilter>().sharedMesh;
            Require(mesh.vertexCount == expectedVertices && mesh.uv.Length == expectedVertices, "Topology/UV retained");
            Require(Mathf.Abs(mesh.bounds.size.x - 3) < .01f, "World transforms retained");
            Require(collider.GetComponent<Renderer>().enabled && collider.GetComponent<Collider>().enabled &&
                objective.GetComponent<Renderer>().enabled, "Interactive/collision objects retained");
            Require(before == JsonUtility.ToJson(GameSaveService.Current), "Batching changed campaign state");
        }
        finally { root.SetActive(false); UnityEngine.Object.Destroy(root); UnityEngine.Object.Destroy(material); }
    }
    static GameObject Cube(Transform parent, Material material, string name, float x, bool collision)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(x, 0, 0); go.GetComponent<Renderer>().sharedMaterial = material;
        go.GetComponent<Collider>().enabled = collision; return go;
    }
    static void Require(bool value, string text) { if (!value) throw new InvalidOperationException(text); }
}
