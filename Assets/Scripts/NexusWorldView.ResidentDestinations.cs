using UnityEngine;

public sealed partial class NexusWorldView
{
    readonly ResidentDestinationReservations residentWaypoints = new ResidentDestinationReservations();

    void ReleaseResidentDestination(Resident resident)
    {
        resident.hasActivityGoal = false;
        int index = residents.IndexOf(resident);
        if (index >= 0) residentWaypoints.Release(index);
    }

    bool TryReserveResidentGoal(Resident resident, Vector2Int requested, bool exact, out Vector2Int goal)
    {
        goal = requested;
        if (ResidentGoalAvailable(resident, goal)) return ReserveResidentGoal(resident, goal);
        // Doors must never be replaced by a point beside/inside the facade.
        // Outdoor activities/queue seats may use a nearby accessible free cell.
        if (exact) return false;
        int radius = NexusBaseRules.BuildRadius(currentSave);
        for (int ring = 1; ring <= 4; ring++) for (int x = -ring; x <= ring; x++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                var candidate = requested + new Vector2Int(x, (ring - Mathf.Abs(x)) * sign);
                if (!WalkableCell(candidate, radius) || !CanResidentEnterSection(resident, candidate) ||
                    !ResidentGoalAvailable(resident, candidate)) continue;
                goal = candidate; return ReserveResidentGoal(resident, goal);
            }
        return false;
    }

    static bool ReserveResidentGoal(Resident resident, Vector2Int goal)
    { resident.activityGoal = goal; resident.hasActivityGoal = true; return true; }

    bool ResidentGoalAvailable(Resident resident, Vector2Int goal)
    {
        foreach (var other in residents)
        {
            if (other == null || other == resident || other.root == null || other.insideBuilding) continue;
            if (other.hasActivityGoal && other.activityGoal == goal) return false;
            // A stationary body occupies its cell even without an activity lease
            // (spawn, reaction, blocked/cancelled route). Moving bodies may leave.
            if ((other.wait > 0 || other.path.Count == 0) && ResidentDestinationReservations.Cell(other.root.transform.localPosition) == goal) return false;
        }
        return true;
    }

    void TurnResidentTowardsMovement(Resident resident, Vector3 movement, float delta)
    {
        movement.y = 0;
        if (movement.sqrMagnitude <= .000001f) return;
        var wanted = ProceduralAvatarFactory.RotationForMovement(movement);
        var rotation = resident.root.transform.localRotation;
        // Smoothing is supplemental: leases/occupied-goal waits fix the orbit.
        // Preserve authored -Z forward; do not spin an idle/waiting character.
        if (Quaternion.Angle(rotation, wanted) > 2f)
            resident.root.transform.localRotation = Quaternion.RotateTowards(rotation, wanted, 240f * delta);
    }
}
