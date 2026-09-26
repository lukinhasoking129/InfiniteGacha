using System.Collections.Generic;
using UnityEngine;

/// <summary>Small authored procedural scenery meshes; shared across all arena instances.</summary>
public static class StylizedBiomeMeshesP22
{
    static readonly Dictionary<string, Mesh> cache = new Dictionary<string, Mesh>();

    public static bool Apply(GameObject target, string name)
    {
        if (target == null || string.IsNullOrEmpty(name)) return false;
        string key = null;
        if (name.Contains("Trunk")) key = "Trunk";
        else if (name.Contains("Canopy") || name.Contains("Crown")) key = "Canopy";
        else if (name.Contains("Cliff") || name.Contains("Rock") || name.Contains("Stone")) key = "Rock";
        else if (name.Contains("Column") || name.Contains("Pillar")) key = "Column";
        else if (name.Contains("House")) key = "House";
        else if (name.Contains("GrassTuft") || name == "Grass") key = "Grass";
        if (key == null) return false;
        MeshFilter filter = target.GetComponent<MeshFilter>();
        if (filter == null) return false;
        Vector3 targetSize = filter.sharedMesh.bounds.size;
        string variant = key + (targetSize.y > 1.5f ? ".Tall" : ".Unit");
        if (!cache.TryGetValue(variant, out Mesh mesh))
        {
            mesh = key == "Trunk" ? RingMesh(key, 7,
                    new[] { -.52f, -.32f, .05f, .48f }, new[] { .54f, .42f, .30f, .22f }, .08f) :
                key == "Canopy" ? RingMesh(key, 11,
                    new[] { -.47f, -.24f, .08f, .37f, .50f }, new[] { .12f, .79f, .98f, .68f, .06f }, .17f) :
                key == "Rock" ? RingMesh(key, 9,
                    new[] { -.50f, -.25f, .28f, .50f }, new[] { .69f, .98f, .75f, .34f }, .22f) :
                key == "Column" ? RingMesh(key, 10,
                    new[] { -.50f, -.44f, .32f, .50f }, new[] { .68f, .53f, .50f, .28f }, .07f) :
                key == "Grass" ? GrassMesh() : HouseMesh();
            FitSourceBounds(mesh, targetSize);
            cache.Add(variant, mesh);
        }
        filter.sharedMesh = mesh;
        return true;
    }

    static void FitSourceBounds(Mesh mesh, Vector3 size)
    {
        // Keep the original footprint/height: navigation and colliders still
        // own gameplay. Unity cylinders are two units tall, cubes only one.
        Bounds source = mesh.bounds;
        Vector3 scale = new Vector3(size.x / Mathf.Max(.001f, source.size.x),
            size.y / Mathf.Max(.001f, source.size.y), size.z / Mathf.Max(.001f, source.size.z));
        Vector3[] vertices = mesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
            vertices[i] = Vector3.Scale(vertices[i] - source.center, scale);
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    static Mesh RingMesh(string name, int sides, float[] heights, float[] radii, float roughness)
    {
        int rings = heights.Length;
        var vertices = new Vector3[sides * rings + 2];
        var uv = new Vector2[vertices.Length];
        var triangles = new List<int>((rings - 1) * sides * 6 + sides * 6);
        for (int ring = 0; ring < rings; ring++) for (int side = 0; side < sides; side++)
        {
            float phase = side * Mathf.PI * 2 / sides;
            float irregular = 1f + roughness * Mathf.Sin(side * 17.13f + ring * 23.67f);
            int index = ring * sides + side;
            float bend = name == "Trunk" ? ring * ring * .018f : 0f;
            vertices[index] = new Vector3(Mathf.Cos(phase) * radii[ring] * irregular + bend,
                heights[ring] + roughness * .13f * Mathf.Sin(side * 9.83f + ring * 2.2f),
                Mathf.Sin(phase) * radii[ring] * irregular);
            uv[index] = new Vector2(side / (float)sides, ring / (float)(rings - 1));
        }
        int bottom = sides * rings, top = bottom + 1;
        vertices[bottom] = new Vector3(0, heights[0], 0);
        vertices[top] = new Vector3(0, heights[rings - 1], 0);
        for (int ring = 0; ring < rings - 1; ring++) for (int side = 0; side < sides; side++)
        {
            int next = (side + 1) % sides;
            int a = ring * sides + side, b = ring * sides + next;
            int c = (ring + 1) * sides + side, d = (ring + 1) * sides + next;
            triangles.Add(a); triangles.Add(c); triangles.Add(b);
            triangles.Add(b); triangles.Add(c); triangles.Add(d);
        }
        for (int side = 0; side < sides; side++)
        {
            int next = (side + 1) % sides;
            triangles.Add(bottom); triangles.Add(side); triangles.Add(next);
            triangles.Add(top); triangles.Add((rings - 1) * sides + next);
            triangles.Add((rings - 1) * sides + side);
        }
        Mesh mesh = new Mesh { name = "P22_" + name };
        mesh.vertices = vertices; mesh.uv = uv; mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        return mesh;
    }

    static Mesh GrassMesh()
    {
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int blade = 0; blade < 5; blade++)
        {
            float angle = blade * 2.399f;
            float x = Mathf.Cos(angle) * .16f, z = Mathf.Sin(angle) * .16f;
            int v = vertices.Count;
            vertices.Add(new Vector3(x - .07f, -.5f, z));
            vertices.Add(new Vector3(x + .07f, -.5f, z));
            vertices.Add(new Vector3(x + .12f, .10f, z + .05f));
            vertices.Add(new Vector3(x + .19f, .50f, z + .10f));
            triangles.Add(v); triangles.Add(v + 2); triangles.Add(v + 1);
            triangles.Add(v + 1); triangles.Add(v + 2); triangles.Add(v + 3);
        }
        Mesh mesh = new Mesh { name = "P22_Grass" };
        mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        return mesh;
    }

    static Mesh HouseMesh()
    {
        // Wall base, pitched roof, deep eaves and uneven ridge in one low-cost mesh.
        var vertices = new[] {
            new Vector3(-.50f,-.5f,-.5f), new Vector3(.50f,-.5f,-.5f),
            new Vector3(.50f,-.5f,.5f), new Vector3(-.50f,-.5f,.5f),
            new Vector3(-.50f,.24f,-.5f), new Vector3(.50f,.24f,-.5f),
            new Vector3(.50f,.24f,.5f), new Vector3(-.50f,.24f,.5f),
            new Vector3(-.64f,.21f,-.62f), new Vector3(.64f,.21f,-.62f),
            new Vector3(.64f,.21f,.62f), new Vector3(-.64f,.21f,.62f),
            new Vector3(0,.50f,-.62f), new Vector3(0,.46f,.62f) };
        int[] triangles = { 0,4,1,1,4,5, 1,5,2,2,5,6, 2,6,3,3,6,7, 3,7,0,0,7,4,
            8,12,9, 9,12,10, 10,12,13, 10,13,11, 11,13,8, 8,13,12 };
        Mesh mesh = new Mesh { name = "P22_PitchedHouse" };
        mesh.vertices = vertices; mesh.triangles = triangles;
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        return mesh;
    }
}
