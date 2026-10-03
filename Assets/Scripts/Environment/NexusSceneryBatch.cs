using System.Collections.Generic;
using UnityEngine;

/// Uses the exact P22 arena meshes, not new primitive stand-ins. Temporary sources never render.
public sealed class NexusSceneryBatch
{
    readonly List<CombineInstance> parts = new List<CombineInstance>();
    static readonly Dictionary<string, Mesh> sources = new Dictionary<string, Mesh>();
    static Mesh Source(string key)
    {
        if (sources.TryGetValue(key, out var found)) return found;
        var obj = new GameObject("MeshSource", typeof(MeshFilter));
        var unit = new Mesh { vertices = new[] { Vector3.one * -.5f, Vector3.one * .5f } }; unit.RecalculateBounds();
        obj.GetComponent<MeshFilter>().sharedMesh = unit;
        StylizedBiomeMeshesP22.Apply(obj, key); found = obj.GetComponent<MeshFilter>().sharedMesh;
        Object.DestroyImmediate(obj); Object.DestroyImmediate(unit); sources[key] = found; return found;
    }
    public void Add(string shape, Vector3 point, Vector3 size, float yaw = 0)
    { parts.Add(new CombineInstance { mesh = Source(shape), transform = Matrix4x4.TRS(point, Quaternion.Euler(0, yaw, 0), size) }); }
    public Mesh Finish(string name)
    {
        var mesh = new Mesh { name = name };
        if (parts.Count != 0) mesh.CombineMeshes(parts.ToArray(), true, true);
        return mesh;
    }
    public static Mesh Terrain(GameSaveData save, int section)
    {
        const int sides = 96, rings = 18;
        var vertices = new List<Vector3>(); var uv = new List<Vector2>();
        var paving = new List<int>(); var gardens = new List<int>(); Vector2 center = NexusEnvironmentLayout.Center(section);
        float radius = NexusEnvironmentLayout.Radius(save, section);
        for (int ring = 0; ring <= rings; ring++) for (int side = 0; side <= sides; side++)
        {
            float a = side * Mathf.PI * 2 / sides;
            // Follow the original dodecagon edge rather than extending the floor into the void.
            float edgeAngle = Mathf.Repeat(a - 15 * Mathf.Deg2Rad, Mathf.PI / 6) - Mathf.PI / 12;
            float edge = radius * Mathf.Cos(Mathf.PI / 12) / Mathf.Cos(edgeAngle);
            Vector2 p = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * edge * ring / rings;
            vertices.Add(new Vector3(p.x, .015f + NexusEnvironmentLayout.Height(save, p), p.y));
            uv.Add(p / 3.6f + new Vector2((save.worldSeed & 255) * .037f, ((save.worldSeed >> 8) & 255) * .037f));
        }
        for (int ring = 0; ring < rings; ring++) for (int side = 0; side < sides; side++)
        {
            int a = ring * (sides + 1) + side, b = a + 1, c = a + sides + 1, d = c + 1;
            Vector3 p = (vertices[a] + vertices[b] + vertices[c] + vertices[d]) / 4;
            var faces = NexusEnvironmentLayout.Paving(save, new Vector2(p.x, p.z)) ? paving : gardens;
            faces.Add(a); faces.Add(b); faces.Add(c); faces.Add(b); faces.Add(d); faces.Add(c);
        }
        // Give the expanded garden a stone edge instead of a floating paper-thin sheet.
        int skirt = vertices.Count;
        for (int side = 0; side <= sides; side++)
        {
            Vector3 p = vertices[rings * (sides + 1) + side];
            vertices.Add(p); vertices.Add(new Vector3(p.x, -.8f, p.z));
            uv.Add(new Vector2(side / 6f, 1)); uv.Add(new Vector2(side / 6f, 0));
            if (side == sides) continue;
            int a = skirt + side * 2;
            paving.Add(a); paving.Add(a+2); paving.Add(a+1); paving.Add(a+1); paving.Add(a+2); paving.Add(a+3);
        }
        var mesh = new Mesh { name = "NexusLivingTerrain-" + section, subMeshCount = 2 };
        mesh.SetVertices(vertices); mesh.SetUVs(0, uv); mesh.SetTriangles(paving, 0); mesh.SetTriangles(gardens, 1);
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }
    public static Mesh Wall(GameSaveData save, int section)
    {
        var v = new List<Vector3>(); var f = new List<int>(); Vector2 center = NexusEnvironmentLayout.Center(section);
        float r = NexusEnvironmentLayout.WallRadius(save, section);
        for (int edge = 0; edge < 12; edge++)
        {
            float a = (edge * 30 + 15) * Mathf.Deg2Rad, b = ((edge + 1) * 30 + 15) * Mathf.Deg2Rad;
            Vector2 start = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            Vector2 end = center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * r;
            for (int n = 0; n < 8; n++)
            {
                Vector2 p = Vector2.Lerp(start, end, (n + .5f) / 8);
                if (NexusEnvironmentLayout.IsGateway(save, section, p)) continue;
                Vector2 along = (end - start) / 8; float yaw = -Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
                Block(v, f, new Vector3(p.x, .70f, p.y), new Vector3(along.magnitude + .015f, 1.4f, .42f), yaw);
                Block(v, f, new Vector3(p.x, 1.45f, p.y), new Vector3(along.magnitude + .03f, .13f, .58f), yaw);
                if (n % 2 == 0) Block(v, f, new Vector3(p.x, 1.62f, p.y), new Vector3(.44f, .28f, .55f), yaw);
            }
        }
        var mesh = new Mesh { name = "SectionPerimeter-" + section }; mesh.SetVertices(v); mesh.SetTriangles(f, 0);
        mesh.RecalculateNormals(); mesh.RecalculateBounds(); return mesh;
    }
    public static void Block(List<Vector3> v, List<int> f, Vector3 point, Vector3 size, float yaw = 0)
    {
        int first = v.Count; var q = Quaternion.Euler(0, yaw, 0);
        foreach (var p in new[] { new Vector3(-1,-1,-1), new Vector3(1,-1,-1), new Vector3(1,1,-1), new Vector3(-1,1,-1),
            new Vector3(-1,-1,1),new Vector3(1,-1,1),new Vector3(1,1,1),new Vector3(-1,1,1) })
            v.Add(point + q * Vector3.Scale(p, size * .5f));
        foreach (int n in new[] {0,2,1,0,3,2,4,5,6,4,6,7,0,4,7,0,7,3,1,2,6,1,6,5,3,7,6,3,6,2,0,1,5,0,5,4}) f.Add(first + n);
    }
}
