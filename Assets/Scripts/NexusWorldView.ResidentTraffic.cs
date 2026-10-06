using System;
using UnityEngine;

public sealed partial class NexusWorldView
{
    readonly ResidentLocalAvoidance residentTraffic = new ResidentLocalAvoidance();
    Func<Vector3, Vector3, bool> residentTraverse;
    Resident trafficMovingResident;
    public int ResidentTrafficPairChecks => residentTraffic.PairChecks;
    public int ResidentTrafficWaits => residentTraffic.Waits;
    public int ResidentTrafficDetours => residentTraffic.Detours;

    bool TryAcquireResidentDoor(Resident r, string buildingId)
    {
        if (string.IsNullOrEmpty(buildingId)) return false;
        foreach (var other in residents)
            if (other != null && other != r && other.root != null && other.doorLeaseBuildingId == buildingId) return false;
        r.doorLeaseBuildingId = buildingId;
        return true;
    }

    void SnapshotResidentTraffic()
    {
        if (residentTraverse == null) residentTraverse = CanTraverseResidentStep;
        CacheResidentTerrain();
        residentTraffic.Begin(residents.Count);
        residentWaypoints.Begin(residents.Count);
        // Two phases: release stale requests first, then acquire. An existing
        // lease survives list-order priority and is never stolen next frame.
        for (int i = 0; i < residents.Count; i++)
        {
            var r = residents[i];
            bool moving = r != null && r.root != null && !r.insideBuilding && r.wait <= 0 && r.path.Count > 0;
            residentWaypoints.Request(i, r != null ? r.destination : Vector3.zero, moving);
        }
        for (int i = 0; i < residents.Count; i++)
        {
            var r = residents[i];
            bool exists = r != null && r.root != null;
            residentTraffic.Set(i, exists ? r.root.transform.localPosition : Vector3.zero,
                exists ? r.destination : Vector3.zero, exists && !r.insideBuilding,
                exists && r.wait <= 0 && r.path.Count > 0 && residentWaypoints.TryAcquire(i));
        }
    }

    bool CanTraverseResidentStep(Vector3 before, Vector3 next)
    {
        // The body, not only its centre, must remain in free terrain. Sampling
        // the short segment also prevents sidestepping through a corner/wall.
        for (int sample = 0; sample < 3; sample++)
        {
            Vector3 p = Vector3.Lerp(before, next, sample * .5f);
            var cell = new Vector2Int(Mathf.RoundToInt(p.x / 2.05f), Mathf.RoundToInt(p.z / 2.05f));
            if (!residentTerrainCells.Contains(cell)) return false;
            if (trafficMovingResident != null)
            {
                var originCell = new Vector2Int(Mathf.RoundToInt(before.x / 2.05f), Mathf.RoundToInt(before.z / 2.05f));
                var goal = trafficMovingResident.destination;
                var goalCell = new Vector2Int(Mathf.RoundToInt(goal.x / 2.05f), Mathf.RoundToInt(goal.z / 2.05f));
                // BFS already checked the route. A lateral cell outside it must
                // respect the same resident access policy, not bypass a section.
                if (cell != originCell && cell != goalCell && !CanResidentEnterSection(trafficMovingResident, cell)) return false;
            }
            Vector2 point = new Vector2(p.x, p.z);
            for (int i = 0; i < residentTerrainBounds.Count; i++)
                if (residentTerrainBounds[i].Contains(point)) return false;
        }
        return true;
    }

    bool IsResidentDoorStep(Resident r)
    {
        if (!r.enteringBuilding && string.IsNullOrEmpty(r.exitBuildingId)) return false;
        var b = FindResidentTrafficBuilding(r.exitBuildingId ?? r.targetBuildingId);
        if (b == null) return false;
        var door = InteractionCell(b, 0);
        Vector3 exterior = new Vector3(door.x * 2.05f, .12f, door.y * 2.05f);
        var p = r.root.transform.localPosition;
        var threshold = DoorThresholdPosition(b);
        var interior = DoorInteriorPosition(b);
        // Only the existing door's straight corridor bypasses the footprint.
        // No detours are allowed here; ingress/egress waits for body clearance.
        bool northSouth = b.rotationQuarterTurns % 2 == 0;
        float lateral = northSouth ? Mathf.Abs(p.x - exterior.x) : Mathf.Abs(p.z - exterior.z);
        bool doorWaypoint = (r.destination - threshold).sqrMagnitude < .0025f ||
            (r.destination - interior).sqrMagnitude < .0025f ||
            (r.exitBuildingId != null && (r.destination - exterior).sqrMagnitude < .0025f);
        float corridorLength = (interior - exterior).magnitude + .1f;
        return doorWaypoint && lateral < .12f && (p - exterior).sqrMagnitude <= corridorLength * corridorLength;
    }
}
