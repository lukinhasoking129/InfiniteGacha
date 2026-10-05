using System.Collections.Generic;
using UnityEngine;

public sealed partial class NexusWorldView
{
    // Cache only the existing terrain/footprints, NOT a new route planner.
    // Avoid calling OccupiesCell's yield iterator or Find's capturing lambdas
    // for every body sample during warm movement.
    readonly HashSet<Vector2Int> residentTerrainCells = new HashSet<Vector2Int>();
    readonly List<Rect> residentTerrainBounds = new List<Rect>(32);
    GameSaveData residentTerrainSave;
    int residentTerrainRevision = -1;

    NexusBuildingState FindResidentTrafficBuilding(string id)
    {
        if (currentSave?.nexusBuildings == null || string.IsNullOrEmpty(id)) return null;
        foreach (var b in currentSave.nexusBuildings) if (b != null && b.instanceId == id) return b;
        return null;
    }

    void CacheResidentTerrain()
    {
        if (residentTerrainSave == currentSave && residentTerrainRevision == BuildingPresentationRevision) return;
        residentTerrainSave = currentSave; residentTerrainRevision = BuildingPresentationRevision;
        residentTerrainCells.Clear(); residentTerrainBounds.Clear();
        if (currentSave == null) return;
        int radius = NexusBaseRules.BuildRadius(currentSave), minX = -radius, minZ = -radius, maxX = radius, maxZ = radius;
        bool settlement = SettlementRules.Enabled(currentSave);
        if (settlement)
        {
            var data = SettlementContent.Data;
            for (int i = 1; i < SettlementRules.SectionCount(currentSave); i++)
            {
                minX = Mathf.Min(minX, data.sectionX[i] - data.sectionRadius); maxX = Mathf.Max(maxX, data.sectionX[i] + data.sectionRadius);
                minZ = Mathf.Min(minZ, data.sectionZ[i] - data.sectionRadius); maxZ = Mathf.Max(maxZ, data.sectionZ[i] + data.sectionRadius);
            }
        }
        for (int x = minX; x <= maxX; x++) for (int z = minZ; z <= maxZ; z++)
            if (settlement ? SettlementRules.IsWalkableArea(currentSave, x, z) : x * x + z * z <= radius * radius + radius / 2)
                residentTerrainCells.Add(new Vector2Int(x, z));
        if (currentSave.nexusBuildings == null) return;
        float margin = ResidentLocalAvoidance.Clearance * .5f;
        foreach (var b in currentSave.nexusBuildings)
        {
            if (b == null) continue;
            var d = NexusBuildingCatalog.Get(b);
            if (d == null) { residentTerrainCells.Remove(new Vector2Int(b.gridX, b.gridZ)); continue; }
            bool rotated = b.rotationQuarterTurns % 2 != 0;
            int width = rotated ? d.footprintDepth : d.footprintWidth;
            int depth = rotated ? d.footprintWidth : d.footprintDepth;
            int x0 = b.gridX - (width - 1) / 2, z0 = b.gridZ - (depth - 1) / 2;
            for (int x = x0; x < x0 + width; x++) for (int z = z0; z < z0 + depth; z++)
                residentTerrainCells.Remove(new Vector2Int(x, z));
            if (b.type != NexusBuildingType.NexusCore && b.type != NexusBuildingType.TowerGate && width > 0 && depth > 0)
                residentTerrainBounds.Add(Rect.MinMaxRect((x0 - .5f) * 2.05f - margin, (z0 - .5f) * 2.05f - margin,
                    (x0 + width - .5f) * 2.05f + margin, (z0 + depth - .5f) * 2.05f + margin));
        }
    }
}
