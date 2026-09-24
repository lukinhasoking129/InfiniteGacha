using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// Combines immutable render-only leaves. Colliders, animated props, floor and
/// interactive objective hierarchies remain intact. Small spatial cells retain culling.
public static class StaticSceneryBatch
{
    struct Key
    {
        public Material material;
        public int x, z;
        public ShadowCastingMode shadows;
        public bool receive;
    }

    public static int Combine(Transform world, Transform dynamicRoot)
    {
        if (!PresentationPerformance.Enabled || world == null) return 0;
        var groups = new Dictionary<Key, List<MeshFilter>>();
        foreach (var filter in world.GetComponentsInChildren<MeshFilter>())
        {
            var renderer = filter.GetComponent<MeshRenderer>();
            if (renderer == null || !renderer.enabled || filter.sharedMesh == null ||
                !filter.sharedMesh.isReadable || filter.sharedMesh.subMeshCount != 1 ||
                filter.transform.childCount != 0 || filter.GetComponent<AnimeWorldMotion>() != null ||
                dynamicRoot != null && filter.transform.IsChildOf(dynamicRoot) ||
                filter.name.Contains("Floor") || filter.name.Contains("BiomeArtwork") ||
                filter.name.Contains("Objective") || filter.name.Contains("Portal") ||
                renderer.sharedMaterial == null || renderer.HasPropertyBlock()) continue;
            var collider = filter.GetComponent<Collider>();
            if (collider != null && collider.enabled) continue;
            // Never silently discard other behaviours/components.
            bool extra = false;
            foreach (Component component in filter.GetComponents<Component>())
                if (!(component is Transform) && !(component is MeshFilter) && !(component is MeshRenderer) &&
                    !(component is Collider)) { extra = true; break; }
            if (extra) continue;
            Vector3 local = world.InverseTransformPoint(filter.transform.position);
            var key = new Key { material = renderer.sharedMaterial, x = Mathf.FloorToInt(local.x / 12),
                z = Mathf.FloorToInt(local.z / 12), shadows = renderer.shadowCastingMode, receive = renderer.receiveShadows };
            if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<MeshFilter>();
            list.Add(filter);
        }
        int removed = 0;
        foreach (var entry in groups)
        {
            if (entry.Value.Count < 2) continue;
            var instances = new CombineInstance[entry.Value.Count];
            int vertices = 0;
            for (int i = 0; i < instances.Length; i++)
            {
                var filter = entry.Value[i]; vertices += filter.sharedMesh.vertexCount;
                instances[i] = new CombineInstance { mesh = filter.sharedMesh,
                    transform = world.worldToLocalMatrix * filter.transform.localToWorldMatrix };
            }
            var mesh = new Mesh { name = "SceneryBatch", indexFormat = vertices > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.CombineMeshes(instances, true, true, false);
            var go = new GameObject("SceneryBatch_" + entry.Key.x + "_" + entry.Key.z);
            go.layer = world.gameObject.layer; go.transform.SetParent(world, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>(); renderer.sharedMaterial = entry.Key.material;
            renderer.shadowCastingMode = entry.Key.shadows; renderer.receiveShadows = entry.Key.receive;
            go.AddComponent<PresentationMeshOwner>().OwnedMesh = mesh;
            foreach (var filter in entry.Value)
            {
                filter.GetComponent<Renderer>().enabled = false;
                Object.Destroy(filter.gameObject); removed++;
            }
        }
        return removed;
    }
}
