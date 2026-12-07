using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Combines only rigid pieces sharing a material and an animation pivot. The
/// original transforms stay in place for injury/equipment logic; only their
/// renderers are disabled. No campaign state or random stream is touched.
/// </summary>
public sealed class AvatarMeshBatcher : MonoBehaviour
{
    readonly List<Mesh> owned = new List<Mesh>();
    public int SavedRenderers { get; private set; }

    public static void TryBatch(GameObject avatar)
    {
        if (!Application.isPlaying || !PresentationPerformance.Enabled || avatar == null ||
            avatar.GetComponent<ProceduralAvatarMaterials>() == null) return;
        var batcher = avatar.AddComponent<AvatarMeshBatcher>();
        batcher.Build();
    }

    void Build()
    {
        var pivots = new HashSet<Transform> { transform };
        string[] names = { "Torso", "Pelvis", "HeadJoint", "LeftArmJoint", "RightArmJoint", "LeftLegJoint", "RightLegJoint" };
        foreach (string name in names)
        {
            Transform pivot = transform.Find(name);
            if (pivot != null) pivots.Add(pivot);
        }
        var groups = new Dictionary<Transform, Dictionary<Material, List<MeshFilter>>>();
        MeshFilter[] filters = GetComponentsInChildren<MeshFilter>(true);
        foreach (MeshFilter filter in filters)
        {
            if (filter == null || filter.sharedMesh == null || !filter.sharedMesh.isReadable ||
                !filter.gameObject.activeInHierarchy) continue;
            // Authored LOD variants must never be combined into simultaneous geometry.
            if (filter.GetComponentInParent<LODGroup>() != null) continue;
            MeshRenderer renderer = filter.GetComponent<MeshRenderer>();
            if (renderer == null || !renderer.enabled || renderer.sharedMaterial == null) continue;
            // Keep individual eyes as a separate injury/visibility target.
            if (filter.name == "EyeL" || filter.name == "EyeR") continue;
            Transform pivot = filter.transform;
            while (pivot != null && !pivots.Contains(pivot)) pivot = pivot.parent;
            if (pivot == null) continue;
            if (!groups.TryGetValue(pivot, out var byMaterial))
                groups[pivot] = byMaterial = new Dictionary<Material, List<MeshFilter>>();
            Material material = renderer.sharedMaterial;
            if (!byMaterial.TryGetValue(material, out var members))
                byMaterial[material] = members = new List<MeshFilter>();
            members.Add(filter);
        }
        foreach (var pivotGroup in groups)
        {
            Transform pivot = pivotGroup.Key;
            foreach (var materialGroup in pivotGroup.Value)
            {
                List<MeshFilter> members = materialGroup.Value;
                if (members.Count < 2) continue;
                var pieces = new CombineInstance[members.Count];
                int vertexCount = 0;
                for (int i = 0; i < members.Count; i++)
                {
                    pieces[i] = new CombineInstance
                    {
                        mesh = members[i].sharedMesh,
                        transform = pivot.worldToLocalMatrix * members[i].transform.localToWorldMatrix
                    };
                    vertexCount += members[i].sharedMesh.vertexCount;
                }
                var mesh = new Mesh { name = "BatchedAvatarPiece" };
                if (vertexCount > 65535) mesh.indexFormat = IndexFormat.UInt32;
                mesh.CombineMeshes(pieces, true, true, false);
                if (mesh.vertexCount == 0) { Destroy(mesh); continue; }
                owned.Add(mesh);
                var combined = new GameObject("BatchedAvatarPiece", typeof(MeshFilter), typeof(MeshRenderer));
                combined.layer = gameObject.layer;
                combined.transform.SetParent(pivot, false);
                combined.GetComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = combined.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = materialGroup.Key;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                foreach (MeshFilter filter in members) filter.GetComponent<MeshRenderer>().enabled = false;
                SavedRenderers += members.Count - 1;
            }
        }
    }

    void OnDestroy()
    {
        foreach (Mesh mesh in owned) if (mesh != null) Destroy(mesh);
    }
}
