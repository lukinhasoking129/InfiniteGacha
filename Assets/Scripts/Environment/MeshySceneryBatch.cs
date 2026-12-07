using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Combines by shared material, not by instance. Owned output only; sources stay shared.</summary>
public sealed class MeshySceneryBatch
{
    sealed class Group
    {
        public Material surface;
        public readonly List<CombineInstance> parts = new List<CombineInstance>();
    }
    readonly List<Group> groups = new List<Group>();
    int vertices;
    public int Count { get; private set; }
    public bool CanAdd(Mesh mesh) => SystemInfo.supports32bitsIndexBuffer || vertices + mesh.vertexCount < 60000;
    public void Add(Mesh mesh, Material surface, Matrix4x4 transform)
    {
        Group group = groups.Find(g => g.surface == surface);
        if (group == null) { group = new Group { surface = surface }; groups.Add(group); }
        group.parts.Add(new CombineInstance { mesh = mesh, transform = transform });
        vertices += mesh.vertexCount; Count++;
    }
    public Mesh Finish(string name, out Material[] surfaces)
    {
        var intermediate = new List<Mesh>();
        try
        {
            var parts = new CombineInstance[groups.Count]; surfaces = new Material[groups.Count];
            IndexFormat format = vertices >= 60000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            for (int i = 0; i < groups.Count; i++)
            {
                var mesh = new Mesh { name = name + "-material" + i, indexFormat = format }; intermediate.Add(mesh);
                mesh.CombineMeshes(groups[i].parts.ToArray(), true, true);
                parts[i] = new CombineInstance { mesh = mesh, transform = Matrix4x4.identity }; surfaces[i] = groups[i].surface;
            }
            var result = new Mesh { name = name, indexFormat = format };
            result.CombineMeshes(parts, false, true); result.RecalculateBounds(); return result;
        }
        finally
        {
            foreach (var mesh in intermediate)
                if (Application.isPlaying) Object.Destroy(mesh); else Object.DestroyImmediate(mesh);
        }
    }
}
