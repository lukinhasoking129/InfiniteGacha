using System.Collections.Generic;
using UnityEngine;

/// <summary>Ephemeral geometric promise. Never serialized, never consumes campaign RNG.</summary>
public sealed class NexusFusionReservation
{
    public string rootId;
    public readonly List<NexusBuildingState> missing = new List<NexusBuildingState>();
    public readonly HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
}

public static partial class NexusBaseRules
{
    static readonly NexusBuildingType[] EquipmentFusionParts = { NexusBuildingType.Smithy, NexusBuildingType.Carpentry, NexusBuildingType.ReinforcementFacility };
    static readonly NexusBuildingType[] MagicFusionParts = { NexusBuildingType.AlchemyLaboratory, NexusBuildingType.Library };
    static NexusBuildingType[] FusionParts(NexusBuildingType type) => type == NexusBuildingType.Forge ? EquipmentFusionParts :
        type == NexusBuildingType.MagicResearchLaboratory ? MagicFusionParts : null;

    public static List<NexusFusionReservation> FusionReservations(GameSaveData save)
    {
        var plans = new List<NexusFusionReservation>();
        if (save?.nexusBuildings == null) return plans;
        var reserved = new HashSet<Vector2Int>();
        foreach (var root in save.nexusBuildings)
            if (root != null && FusionParts(root.type) != null && TryPlanFusion(save, save.nexusBuildings, root, reserved, out var plan))
            { plans.Add(plan); reserved.UnionWith(plan.cells); }
        return plans;
    }

    // Does not require the root to be upgraded yet: reserve for its future level 2.
    static bool TryPlanFusion(GameSaveData save, List<NexusBuildingState> buildings, NexusBuildingState root,
        HashSet<Vector2Int> reserved, out NexusFusionReservation plan)
    {
        plan = null;
        var parts = FusionParts(root.type);
        if (parts == null) return false;
        var connected = ConnectedFacilities(buildings, root);
        var consumed = new List<NexusBuildingState> { root };
        var missing = new List<NexusBuildingType>();
        foreach (var type in parts)
        {
            var member = connected.Find(node => node.type == type);
            if (member == null) missing.Add(type); else consumed.Add(member);
        }
        var result = new NexusFusionReservation { rootId = root.instanceId };
        var fused = NexusBuildingCatalog.Get(root.type == NexusBuildingType.Forge ? NexusBuildingType.EquipmentWorkshop : NexusBuildingType.MagicHall);
        if (fused == null) return false;
        foreach (var cell in Cells(root.gridX, root.gridZ, fused.footprintWidth, fused.footprintDepth))
        {
            var key = new Vector2Int(cell.x, cell.z);
            if (!BuildableCell(save, cell.x, cell.z) || reserved.Contains(key)) return false;
            foreach (var other in buildings)
                if (other != null && !consumed.Contains(other) && OccupiesCell(other, cell.x, cell.z)) return false;
            result.cells.Add(key);
        }
        var occupied = new HashSet<Vector2Int>(reserved);
        foreach (var building in buildings) if (building != null) AddFootprint(occupied, building);
        // Small exact search (<=3 missing annexes), bounded by the immediate network borders.
        if (!PlaceFutureAnnexes(save, connected, occupied, missing, 0, result)) return false;
        foreach (var annex in result.missing) AddFootprint(result.cells, annex);
        plan = result; return true;
    }

    static bool PlaceFutureAnnexes(GameSaveData save, List<NexusBuildingState> network, HashSet<Vector2Int> occupied,
        List<NexusBuildingType> missing, int index, NexusFusionReservation plan)
    {
        if (index == missing.Count) return true;
        var definition = NexusBuildingCatalog.Get(missing[index]);
        if (definition == null) return false;
        // Prefer slots inside the final fused footprint, then any attached border (chains allowed).
        for (int pass = 0; pass < 2; pass++)
        {
            int count = network.Count;
            for (int n = 0; n < count; n++)
            {
                Bounds(network[n], out int minX, out int minZ, out int maxX, out int maxZ);
                for (int r = 0; r < 2; r++)
                {
                    int w = r == 0 ? definition.footprintWidth : definition.footprintDepth;
                    int d = r == 0 ? definition.footprintDepth : definition.footprintWidth;
                    for (int z = minZ - d; z <= maxZ + d; z++) for (int x = minX - w; x <= maxX + w; x++)
                    {
                        var candidate = new NexusBuildingState { type = missing[index], instanceId = "future-" + index, gridX = x, gridZ = z, rotationQuarterTurns = r, level = 1 };
                        if (!FacilitiesDirectlyLinked(network[n], candidate)) continue;
                        bool inside = true, free = true;
                        foreach (var cell in Cells(x, z, w, d))
                        {
                            var key = new Vector2Int(cell.x, cell.z);
                            if (!plan.cells.Contains(key)) inside = false;
                            if (occupied.Contains(key) || !BuildableCell(save, cell.x, cell.z)) { free = false; break; }
                        }
                        if (!free || (pass == 0) != inside) continue;
                        AddFootprint(occupied, candidate); network.Add(candidate); plan.missing.Add(candidate);
                        if (PlaceFutureAnnexes(save, network, occupied, missing, index + 1, plan)) return true;
                        network.RemoveAt(network.Count - 1); plan.missing.RemoveAt(plan.missing.Count - 1);
                        RemoveFootprint(occupied, candidate);
                    }
                }
            }
        }
        return false;
    }

    static bool BuildableCell(GameSaveData save, int x, int z) => SettlementRules.Enabled(save) ?
        SettlementRules.SectionAt(save, x, z) >= 0 : InsideIsland(x, z, BuildRadius(save));
    static void Bounds(NexusBuildingState building, out int minX, out int minZ, out int maxX, out int maxZ)
    {
        var d = NexusBuildingCatalog.Get(building); int r = NormalizeRotation(building.rotationQuarterTurns);
        int w = d == null ? 1 : r % 2 == 0 ? d.footprintWidth : d.footprintDepth;
        int depth = d == null ? 1 : r % 2 == 0 ? d.footprintDepth : d.footprintWidth;
        minX = building.gridX - (w - 1) / 2; minZ = building.gridZ - (depth - 1) / 2;
        maxX = minX + w - 1; maxZ = minZ + depth - 1;
    }
    static void AddFootprint(HashSet<Vector2Int> cells, NexusBuildingState building)
    {
        Bounds(building, out int ax, out int az, out int bx, out int bz);
        for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++) cells.Add(new Vector2Int(x, z));
    }
    static void RemoveFootprint(HashSet<Vector2Int> cells, NexusBuildingState building)
    {
        Bounds(building, out int ax, out int az, out int bx, out int bz);
        for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++) cells.Remove(new Vector2Int(x, z));
    }
    static bool IntersectsReservation(NexusBuildingState building, HashSet<Vector2Int> reserved)
    {
        Bounds(building, out int ax, out int az, out int bx, out int bz);
        for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++) if (reserved.Contains(new Vector2Int(x,z))) return true;
        return false;
    }

    static bool FindAutomaticFusionSafePosition(GameSaveData save, string id, out int x, out int z, out int rotation)
    {
        x = z = rotation = 0;
        var definition = NexusBuildingCatalog.Get(id);
        if (save?.nexusBuildings == null || definition == null || definition.retired || definition.catalogHidden) return false;
        var plans = FusionReservations(save);
        var reserved = new HashSet<Vector2Int>(); foreach (var plan in plans) reserved.UnionWith(plan.cells);
        foreach (var plan in plans) foreach (var annex in plan.missing)
            if (annex.type == definition.type && CanPlaceAt(save, id, annex.gridX, annex.gridZ, annex.rotationQuarterTurns, null, out _))
            { x = annex.gridX; z = annex.gridZ; rotation = annex.rotationQuarterTurns; return true; }
        var data = SettlementContent.Data;
        for (int section = 0; section < SettlementRules.SectionCount(save); section++)
        {
            int radius = section == 0 ? BuildRadius(save) : data.sectionRadius;
            int cx = data.sectionX[section], cz = data.sectionZ[section];
            for (int r = 0; r < 4; r++) for (int dz = -radius; dz <= radius; dz++) for (int dx = -radius; dx <= radius; dx++)
            {
                var candidate = new NexusBuildingState { instanceId = "automatic-preview", type = definition.type,
                    contentId = definition.type == NexusBuildingType.Custom ? id : null, gridX = cx + dx, gridZ = cz + dz, rotationQuarterTurns = r };
                if (IntersectsReservation(candidate, reserved) || !CanPlaceAt(save, id, candidate.gridX, candidate.gridZ, r, null, out _)) continue;
                if (FusionParts(candidate.type) != null)
                {
                    var graph = new List<NexusBuildingState>(save.nexusBuildings) { candidate };
                    if (!TryPlanFusion(save, graph, candidate, reserved, out _)) continue;
                }
                x = candidate.gridX; z = candidate.gridZ; rotation = r; return true;
            }
        }
        return false;
    }

    public static bool TryPlaceAutomatically(GameSaveData save, string id, out NexusBuildingState placed, out string message)
    {
        placed = null;
        if (!CanStartBuild(save, id, out message)) return false;
        if (!TryAutomaticPosition(save, id, out int x, out int z, out int r))
        { message = SettlementText.Get("settlement.noFusionSafeSpace"); return false; }
        return TryPlace(save, id, x, z, r, out placed, out message);
    }
}
