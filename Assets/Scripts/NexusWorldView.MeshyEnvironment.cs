using System.Collections.Generic;
using UnityEngine;

/// <summary>Presentation-only integration of the five admitted Meshy models, outside protected art paths.</summary>
public sealed partial class NexusWorldView
{
    MeshyEnvironmentSet meshyEnvironmentSet;
    readonly List<Renderer> meshyWalls = new List<Renderer>();
    MaterialPropertyBlock meshyWallTint;
    public bool MeshyEnvironmentActive { get; private set; }
    public int MeshyTreeCount { get; private set; }
    public int MeshyRockCount { get; private set; }
    public int MeshyWellCount { get; private set; }
    public int MeshyWallSegmentCount { get; private set; }

    bool UseMeshyEnvironment()
    {
        if (meshyEnvironmentSet == null) meshyEnvironmentSet = Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource);
        MeshyEnvironmentActive = meshyEnvironmentSet != null && meshyEnvironmentSet.Ready;
        return MeshyEnvironmentActive;
    }
    void ResetMeshyEnvironment()
    {
        meshyWalls.Clear(); MeshyEnvironmentActive = false;
        MeshyTreeCount = MeshyRockCount = MeshyWellCount = MeshyWallSegmentCount = 0;
    }
    void FinishMeshyBatch(string name, MeshySceneryBatch batch, bool perimeter = false)
    {
        if (batch.Count == 0) return;
        var mesh = batch.Finish(name, out var materials);
        Renderer renderer = LivingObject(name, mesh, materials);
        if (perimeter) meshyWalls.Add(renderer);
    }
    void BuildMeshyPerimeter(int section)
    {
        var model = meshyEnvironmentSet.wall;
        // A low-index fallback also supports older devices that cannot draw 32-bit index buffers.
        var tier = SystemInfo.supports32bitsIndexBuffer ? GameQualityProfile.Current : GameQualityTier.Low;
        Mesh mesh = model.MeshFor(tier); var batch = new MeshySceneryBatch();
        Vector2 center = NexusEnvironmentLayout.Center(section); float radius = NexusEnvironmentLayout.WallRadius(currentSave, section);
        int firstRenderer = meshyWalls.Count, chunk = 0;
        for (int edge = 0; edge < 12; edge++)
        {
            float a = (edge * 30 + 15) * Mathf.Deg2Rad, b = ((edge + 1) * 30 + 15) * Mathf.Deg2Rad;
            Vector2 start = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
            Vector2 end = center + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * radius;
            Vector2 along = (end - start) / 4;
            float yaw = -Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
            // Preserve aspect ratio rather than stretching the textured masonry along a side.
            float scale = (along.magnitude + .03f) / model.bounds.size.x;
            for (int n = 0; n < 4; n++)
            {
                Vector2 point = Vector2.Lerp(start, end, (n + .5f) / 4);
                // Both original subsegments must be outside a gate; never seal a logical passage.
                if (NexusEnvironmentLayout.IsGateway(currentSave, section, Vector2.Lerp(start, end, (n * 2 + .5f) / 8)) ||
                    NexusEnvironmentLayout.IsGateway(currentSave, section, Vector2.Lerp(start, end, (n * 2 + 1.5f) / 8))) continue;
                if (!batch.CanAdd(mesh))
                { FinishMeshyBatch("MeshyPerimeter-" + section + "-" + chunk++, batch, true); batch = new MeshySceneryBatch(); }
                batch.Add(mesh, model.surface, Matrix4x4.TRS(new Vector3(point.x, .025f, point.y), Quaternion.Euler(0, yaw, 0), Vector3.one * scale));
                MeshyWallSegmentCount++;
            }
        }
        FinishMeshyBatch("MeshyPerimeter-" + section + "-" + chunk, batch, true);
        if (meshyWalls.Count > firstRenderer) sectionPerimeters.Add(meshyWalls[firstRenderer]);
    }
    bool FitMeshyGardenPoint(int section, NexusEnvironmentLayout.Prop prop, float extent, out Vector3 point)
    {
        Vector2 center = NexusEnvironmentLayout.Center(section);
        Vector2 planar = new Vector2(prop.point.x, prop.point.z);
        // Keep crowns/rocks inside the wall, not just the object's centre. This changes no logical cell.
        float limit = NexusEnvironmentLayout.WallRadius(currentSave, section) * Mathf.Cos(Mathf.PI / 12) - extent - .5f;
        planar = center + Vector2.ClampMagnitude(planar - center, limit);
        point = new Vector3(planar.x, .025f + NexusEnvironmentLayout.Height(currentSave, planar), planar.y);
        return !NexusEnvironmentLayout.Protected(currentSave, planar, extent) && !NexusEnvironmentLayout.IsGateway(currentSave, section, planar);
    }
    void BuildMeshyGarden(int section, List<NexusEnvironmentLayout.Prop> props)
    {
        var batch = new MeshySceneryBatch(); var foliage = new NexusSceneryBatch(); int chunk = 0;
        var tier = GameQualityProfile.Current;
        if (!SystemInfo.supports32bitsIndexBuffer && tier == GameQualityTier.High) tier = GameQualityTier.Medium;
        // One existing shrub location becomes a decorative well; never a new building or resource producer.
        int wellIndex = -1; float best = float.MaxValue; Vector3 wellPoint = Vector3.zero;
        if (section == 0)
            for (int i = 0; i < props.Count; i++)
            {
                if (props[i].kind != 1 || !FitMeshyGardenPoint(section, props[i], .9f, out var candidate)) continue;
                float score = (candidate - new Vector3(11, 0, -11)).sqrMagnitude;
                if (score < best) { best = score; wellIndex = i; wellPoint = candidate; }
            }
        for (int i = 0; i < props.Count; i++)
        {
            var prop = props[i]; MeshyEnvironmentSet.Model model = null; float scale = 1, extent = .9f;
            if (i == wellIndex) { model = meshyEnvironmentSet.well; MeshyWellCount++; }
            else if (prop.kind == 0)
            {
                model = (NexusEnvironmentLayout.Hash(currentSave.worldSeed ^ section * 7919, i) & 1) == 0 ?
                    meshyEnvironmentSet.broadleaf : meshyEnvironmentSet.evergreen;
                scale = prop.scale * .72f; extent = Mathf.Max(model.bounds.extents.x, model.bounds.extents.z) * scale + .15f;
            }
            else if (prop.kind == 2) { model = meshyEnvironmentSet.rocks; scale = prop.scale * .52f; extent = .75f; }
            if (model != null)
            {
                if (!FitMeshyGardenPoint(section, prop, extent, out var point)) continue;
                if (wellIndex >= 0 && i != wellIndex && new Vector2(point.x-wellPoint.x,point.z-wellPoint.z).magnitude < extent+1.1f) continue;
                Mesh mesh = model.MeshFor(tier);
                if (!batch.CanAdd(mesh))
                { FinishMeshyBatch("MeshyGarden-" + section + "-" + chunk++, batch); batch = new MeshySceneryBatch(); }
                batch.Add(mesh, model.surface, Matrix4x4.TRS(point, Quaternion.Euler(0, prop.yaw, 0), Vector3.one * scale));
                if (prop.kind == 0) MeshyTreeCount++; else if (prop.kind == 2) MeshyRockCount++;
            }
            else if (prop.kind == 1) foliage.Add("Canopy", prop.point + Vector3.up * .28f, new Vector3(.95f, .58f, .85f) * prop.scale, prop.yaw);
            else foliage.Add("Grass", prop.point + Vector3.up * .18f, new Vector3(.52f, .40f, .52f) * prop.scale, prop.yaw);
        }
        FinishMeshyBatch("MeshyGarden-" + section + "-" + chunk, batch);
        LivingObject("GardenFoliage-" + section, foliage.Finish("P22SmallFoliage"), new[] { livingLeaves });
    }
    void ApplyMeshyWallStyles(Color tint)
    {
        // Source material is shared and immutable; appearance preference belongs to this world instance.
        if (meshyWalls.Count == 0) return;
        if (meshyWallTint == null) meshyWallTint = new MaterialPropertyBlock();
        meshyWallTint.SetColor("_BaseColor", Color.Lerp(Color.white, tint, .35f));
        foreach (var renderer in meshyWalls) if (renderer != null) renderer.SetPropertyBlock(meshyWallTint);
    }
}
