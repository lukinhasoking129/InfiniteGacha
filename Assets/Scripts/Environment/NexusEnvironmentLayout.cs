using System;
using System.Collections.Generic;
using UnityEngine;

/// Read-only, seed-based scenery planning. Never consumes campaign randomState.
public static class NexusEnvironmentLayout
{
    public const float Cell = 2.05f;
    public struct Prop { public Vector3 point; public int kind; public float scale, yaw; }
    public static Vector2 Center(int section) => section == 0 ? Vector2.zero :
        new Vector2(SettlementContent.Data.sectionX[section], SettlementContent.Data.sectionZ[section]) * Cell;
    // A presentation-only garden margin outside the unchanged building/travel grid.
    public static float Radius(GameSaveData save, int section) => section == 0 ?
        Mathf.Max(20.4f, (NexusBaseRules.BuildRadius(save) + 2.3f) * Cell) : (SettlementContent.Data.sectionRadius + 2f) * Cell;
    public static float WallRadius(GameSaveData save, int section) => section == 0 ? 19.65f : Radius(save, section) - .75f;
    public static uint Hash(int seed, int index)
    {
        unchecked { uint n = (uint)(seed ^ index * 374761393); n = (n ^ n >> 13) * 1274126177; return n ^ n >> 16; }
    }
    static float Unit(int seed, int index) => (Hash(seed, index) & 65535) / 65535f;
    public static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 d = b - a; float t = d.sqrMagnitude < .00001f ? 0 : Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude);
        return Vector2.Distance(p, a + t * d);
    }
    public static bool Protected(GameSaveData save, Vector2 p, float padding = 1.1f)
    {
        // Reserve the complete logical travel area, including paths not used this frame.
        int x = Mathf.RoundToInt(p.x / Cell), z = Mathf.RoundToInt(p.y / Cell);
        int radius = save == null ? 5 : NexusBaseRules.BuildRadius(save);
        for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++)
        {
            bool walk = SettlementRules.Enabled(save) ? SettlementRules.IsWalkableArea(save, x + dx, z + dz) :
                Mathf.Abs(x + dx) <= radius && Mathf.Abs(z + dz) <= radius &&
                (x + dx) * (x + dx) + (z + dz) * (z + dz) <= radius * radius + radius / 2;
            if (walk && Mathf.Abs(p.x - (x + dx) * Cell) < Cell * .5f + padding &&
                Mathf.Abs(p.y - (z + dz) * Cell) < Cell * .5f + padding) return true;
        }
        if (save?.nexusBuildings == null) return false;
        var core = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        Vector2 origin = core == null ? Vector2.zero : new Vector2(core.gridX, core.gridZ) * Cell;
        foreach (var b in save.nexusBuildings)
        {
            if (b == null) continue;
            var d = NexusBuildingCatalog.Get(b); if (d == null) continue;
            float width = (b.rotationQuarterTurns % 2 == 0 ? d.footprintWidth : d.footprintDepth) * Cell;
            float depth = (b.rotationQuarterTurns % 2 == 0 ? d.footprintDepth : d.footprintWidth) * Cell;
            Vector2 bp = new Vector2(b.gridX, b.gridZ) * Cell;
            if (Mathf.Abs(p.x - bp.x) < width * .5f + padding && Mathf.Abs(p.y - bp.y) < depth * .5f + padding) return true;
            if (SegmentDistance(p, origin, bp) < .6f + padding) return true;
        }
        return false;
    }
    public static float Height(GameSaveData save, Vector2 p)
    {
        if (Protected(save, p, .45f)) return 0;
        int seed = save?.worldSeed ?? 0;
        return .025f + .13f * Mathf.PerlinNoise(p.x * .18f + (seed & 255), p.y * .18f + ((seed >> 8) & 255));
    }
    public static bool Paving(GameSaveData save, Vector2 p)
    {
        if (p.sqrMagnitude < 28) return true;
        if (save?.nexusBuildings == null) return false;
        var core = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        Vector2 origin = core == null ? Vector2.zero : new Vector2(core.gridX, core.gridZ) * Cell;
        foreach (var b in save.nexusBuildings)
        {
            if (b == null) continue;
            Vector2 bp = new Vector2(b.gridX, b.gridZ) * Cell;
            if (Vector2.Distance(p, bp) < 3 || SegmentDistance(p, origin, bp) < 1.5f) return true;
        }
        return false;
    }
    public static List<Prop> Props(GameSaveData save, int section, bool low)
    {
        var list = new List<Prop>(); Vector2 center = Center(section);
        int seed = (save?.worldSeed ?? 0) ^ section * 7919;
        int wanted = low ? 22 : 42;
        for (int i = 0; i < 300 && list.Count < wanted; i++)
        {
            float a = Unit(seed, i * 3) * Mathf.PI * 2;
            float radius = Radius(save, section) * ((section == 0 ? .72f : .82f) + Unit(seed, i * 3 + 1) * (section == 0 ? .22f : .12f));
            Vector2 p = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
            if (Protected(save, p) || IsGateway(save, section, p)) continue;
            bool spaced = true;
            foreach (var old in list) if (Vector2.Distance(new Vector2(old.point.x, old.point.z), p) < 1.6f) { spaced = false; break; }
            if (!spaced) continue;
            list.Add(new Prop { point = new Vector3(p.x, .025f + Height(save, p), p.y), kind = i % 4,
                scale = .65f + Unit(seed, i * 3 + 2) * .48f, yaw = a * Mathf.Rad2Deg });
        }
        return list;
    }
    public static bool IsGateway(GameSaveData save, int section, Vector2 world)
    {
        int count = SettlementRules.SectionCount(save); Vector2 p = world - Center(section);
        if (section == 0)
        {
            if (count > 1 && p.y > 0 && Mathf.Abs(p.x) < 3.5f || count > 2 && p.x > 0 && Mathf.Abs(p.y) < 3.5f) return true;
            var gate = NexusBaseRules.FindFirst(save, NexusBuildingType.TowerGate);
            Vector2 direction = gate == null ? Vector2.up : new Vector2(gate.gridX, gate.gridZ).normalized;
            return Vector2.Dot(p, direction) > 0 && Mathf.Abs(p.x * direction.y - p.y * direction.x) < 2f;
        }
        Vector2 toward = -Center(section).normalized;
        return Vector2.Dot(p, toward) > 0 && Mathf.Abs(p.x * toward.y - p.y * toward.x) < 3.5f;
    }
}
