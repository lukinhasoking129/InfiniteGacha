using System;
using System.Collections.Generic;

public static partial class NexusBaseRules
{
    public static bool TryAutomaticPosition(GameSaveData save, string id, out int x, out int z, out int rotation)
    {
        var data = SettlementContent.Data;
        for (int section = 0; section < SettlementRules.SectionCount(save); section++)
        {
            int radius = section == 0 ? BuildRadius(save) : data.sectionRadius;
            int cx = data.sectionX[section], cz = data.sectionZ[section];
            for (int r = 0; r < 4; r++) for (int dz = -radius; dz <= radius; dz++) for (int dx = -radius; dx <= radius; dx++)
                if (CanPlaceAt(save, id, cx + dx, cz + dz, r, null, out _)) { x = cx + dx; z = cz + dz; rotation = r; return true; }
        }
        x = z = rotation = 0; return false;
    }
    public static bool IsHousingAnnex(NexusBuildingType type) => type == NexusBuildingType.Refectory ||
        type == NexusBuildingType.BathHouse || type == NexusBuildingType.Lounge;
    public static bool AnnexConnected(GameSaveData save, NexusBuildingState building) => building != null &&
        (!IsAnnex(building.type) || HasTouchingAnnexNetwork(save, building.type, building.gridX, building.gridZ,
            building.rotationQuarterTurns, building.instanceId));

    public static List<NexusBuildingState> AttachedComplex(GameSaveData save, NexusBuildingState root)
    {
        var result = new List<NexusBuildingState>();
        if (root == null || save?.nexusBuildings == null) return result;
        result.Add(root);
        if (IsAnnex(root.type)) return result;
        for (int index = 0; index < result.Count; index++)
        {
            var current = result[index]; var definition = NexusBuildingCatalog.Get(current);
            if (definition == null) continue;
            int width = current.rotationQuarterTurns % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
            int depth = current.rotationQuarterTurns % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
            foreach (var candidate in save.nexusBuildings)
                if (candidate != null && !result.Contains(candidate) && IsAnnex(candidate.type) &&
                    IsParentFor(candidate.type, root.type) && FootprintsTouch(current.gridX, current.gridZ, width, depth, candidate)) result.Add(candidate);
        }
        return result;
    }
    public static List<NexusBuildingState> ProjectComplex(GameSaveData save, NexusBuildingState root, int x, int z, int rotation)
    {
        var group = AttachedComplex(save, root); var projected = new List<NexusBuildingState>(group.Count);
        rotation = NormalizeRotation(rotation);
        int turns = NormalizeRotation(rotation - root.rotationQuarterTurns);
        Center(root, out double oldX, out double oldZ);
        var rootPreview = ClonePosition(root, x, z, rotation);
        Center(rootPreview, out double newX, out double newZ);
        foreach (var b in group)
        {
            if (b == root) { projected.Add(rootPreview); continue; }
            Center(b, out double cx, out double cz); double dx = cx - oldX, dz = cz - oldZ;
            for (int t = 0; t < turns; t++) { double previous = dx; dx = dz; dz = -previous; }
            int r = NormalizeRotation(b.rotationQuarterTurns + turns);
            var definition = NexusBuildingCatalog.Get(b);
            int width = r % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
            int depth = r % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
            projected.Add(ClonePosition(b, (int)Math.Round(newX + dx - (width % 2 == 0 ? .5 : 0)),
                (int)Math.Round(newZ + dz - (depth % 2 == 0 ? .5 : 0)), r));
        }
        return projected;
    }
    static void Center(NexusBuildingState b, out double x, out double z)
    {
        var d = NexusBuildingCatalog.Get(b); int w = b.rotationQuarterTurns % 2 == 0 ? d.footprintWidth : d.footprintDepth;
        int depth = b.rotationQuarterTurns % 2 == 0 ? d.footprintDepth : d.footprintWidth;
        x = b.gridX + (w % 2 == 0 ? .5 : 0); z = b.gridZ + (depth % 2 == 0 ? .5 : 0);
    }
    static NexusBuildingState ClonePosition(NexusBuildingState b, int x, int z, int rotation) => new NexusBuildingState
    { instanceId = b.instanceId, type = b.type, contentId = b.contentId, gridX = x, gridZ = z, rotationQuarterTurns = rotation, level = b.level };
    public static bool ValidateComplexMove(GameSaveData save, NexusBuildingState root, int x, int z, int rotation, out string message)
    {
        if (!SettlementRules.CustomizerUnlocked(save)) { message = SettlementText.Get("settlement.customizerRequired"); return false; }
        if (root.type == NexusBuildingType.TowerGate) { message = SettlementText.Get("settlement.gateFixed"); return false; }
        var projected = ProjectComplex(save, root, x, z, rotation);
        var ids = new HashSet<string>(); foreach (var b in projected) ids.Add(b.instanceId);
        var occupied = new HashSet<string>();
        foreach (var b in projected)
        {
            var definition = NexusBuildingCatalog.Get(b);
            int width = b.rotationQuarterTurns % 2 == 0 ? definition.footprintWidth : definition.footprintDepth;
            int depth = b.rotationQuarterTurns % 2 == 0 ? definition.footprintDepth : definition.footprintWidth;
            foreach (var cell in Cells(b.gridX, b.gridZ, width, depth))
            {
                if (SettlementRules.SectionAt(save, cell.x, cell.z) < 0 || !occupied.Add(cell.x + ":" + cell.z))
                { message = SettlementText.Get("settlement.complexOutside"); return false; }
                foreach (var other in save.nexusBuildings)
                    if (other != null && !ids.Contains(other.instanceId) && OccupiesCell(other, cell.x, cell.z))
                    { message = SettlementText.Get("settlement.complexCollision"); return false; }
            }
        }
        // A temporary position-only graph validates connectivity without mutating the live save.
        var graph = new GameSaveData { nexusBuildings = new List<NexusBuildingState>() };
        foreach (var other in save.nexusBuildings) if (other != null && !ids.Contains(other.instanceId)) graph.nexusBuildings.Add(other);
        graph.nexusBuildings.AddRange(projected);
        foreach (var annex in graph.nexusBuildings)
            if (IsAnnex(annex.type) && (ids.Contains(annex.instanceId) || AnnexConnected(save, annex)) && !AnnexConnected(graph, annex))
            { message = SettlementText.Get("settlement.complexDisconnected"); return false; }
        message = SettlementText.Get("settlement.validPosition"); return true;
    }
    static bool MoveComplex(GameSaveData save, NexusBuildingState root, int x, int z, int rotation, out string message)
    {
        if (!ValidateComplexMove(save, root, x, z, rotation, out message)) return false;
        var positions = ProjectComplex(save, root, x, z, rotation);
        foreach (var p in positions)
        { var live = Find(save, p.instanceId); live.gridX = p.gridX; live.gridZ = p.gridZ; live.rotationQuarterTurns = p.rotationQuarterTurns; }
        message = SettlementText.Format("settlement.complexMoved", "count", positions.Count); return true;
    }
    static void PreserveFusionStaff(GameSaveData save, NexusBuildingState target, NexusBuildingState[] sources)
    {
        if (!SettlementRules.Enabled(save)) return;
        var assigned = new HashSet<string>();
        foreach (var source in sources)
        {
            WorkshopDepartment department = target.type == NexusBuildingType.EquipmentWorkshop ?
                source.type == NexusBuildingType.Carpentry ? WorkshopDepartment.Carpentry :
                source.type == NexusBuildingType.Smithy ? WorkshopDepartment.Blacksmithing : WorkshopDepartment.Armory : WorkshopDepartment.General;
            var destination = NexusStaffingRules.Department(target, department, true);
            var staff = new List<string>();
            if (source.chiefWorkerId != null) staff.Add(source.chiefWorkerId);
            if (source.assistantWorkerIds != null) staff.AddRange(source.assistantWorkerIds);
            if (source.staffDepartments != null) foreach (var d in source.staffDepartments)
            { if (d?.chiefWorkerId != null) staff.Add(d.chiefWorkerId); if (d?.assistantWorkerIds != null) staff.AddRange(d.assistantWorkerIds); }
            foreach (string id in staff)
            {
                if (string.IsNullOrEmpty(id) || !assigned.Add(id)) continue;
                if (destination.chiefWorkerId == null) destination.chiefWorkerId = id; else destination.assistantWorkerIds.Add(id);
            }
        }
        var general = NexusStaffingRules.Department(target, WorkshopDepartment.General, false);
        if (general != null) { target.chiefWorkerId = general.chiefWorkerId; target.assistantWorkerIds = new List<string>(general.assistantWorkerIds); }
        save.settlement.upgrades.Add(new SettlementUpgradeStamp { buildingId = target.instanceId, highestLevel = target.level });
    }
}
