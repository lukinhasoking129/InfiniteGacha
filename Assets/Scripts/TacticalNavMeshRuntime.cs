using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Runtime NavMesh for the procedural tower territory. Combat state remains in
/// MissionRun; this service only supplies the next walkable corner, so saving
/// and deterministic domain simulation do not depend on a scene object.
/// </summary>
public sealed class TacticalNavMeshRuntime : MonoBehaviour
{
    sealed class CachedPath
    {
        public Vector2 target;
        public float expiresAt;
        public Vector3[] corners;
        public int nextCorner;
    }

    static TacticalNavMeshRuntime active;
    readonly Dictionary<string, CachedPath> paths = new Dictionary<string, CachedPath>();
    NavMeshSurface surface;
    MissionRun run;

    public bool Ready { get; private set; }
    public int LastProbeCornerCount { get; private set; }
    public bool AvoidanceProbeSucceeded { get; private set; }
    public static bool ActiveReady => active != null && active.Ready;

    public void Build(MissionRun mission, int worldLayer)
    {
        run = mission;
        Ready = false;
        LastProbeCornerCount = 0;
        AvoidanceProbeSucceeded = false;
        paths.Clear();

        surface = gameObject.GetComponent<NavMeshSurface>();
        if (surface == null) surface = gameObject.AddComponent<NavMeshSurface>();
        surface.agentTypeID = 0;
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.layerMask = 1 << worldLayer;
        surface.overrideVoxelSize = true;
        surface.voxelSize = 0.20f;
        surface.overrideTileSize = true;
        surface.tileSize = 128;
        surface.minRegionArea = 1.2f;
        surface.BuildNavMesh();

        active = this;
        Vector3 probe = ToWorld(mission == null ? 0f : mission.stageCenterX, mission == null ? 0f : mission.stageCenterZ);
        NavMeshHit hit;
        Ready = surface.navMeshData != null && NavMesh.SamplePosition(probe, out hit, 3f, NavMesh.AllAreas);
        if (Ready && mission != null)
        {
            LastProbeCornerCount = CalculateCornerCount(mission.extractionX, mission.extractionZ,
                mission.stageCenterX, mission.stageCenterZ);
            AvoidanceProbeSucceeded = ProbeObstacleAvoidance(mission);
        }
    }

    public static bool TrySteer(string unitId, float fromX, float fromZ, float targetX, float targetZ,
        out float steeringX, out float steeringZ)
    {
        steeringX = targetX;
        steeringZ = targetZ;
        return active != null && active.Ready && active.TrySteerInternal(unitId, fromX, fromZ, targetX, targetZ,
            out steeringX, out steeringZ);
    }

    bool TrySteerInternal(string unitId, float fromX, float fromZ, float targetX, float targetZ,
        out float steeringX, out float steeringZ)
    {
        steeringX = targetX;
        steeringZ = targetZ;
        if (string.IsNullOrEmpty(unitId)) return false;

        CachedPath cached;
        Vector2 requested = new Vector2(targetX, targetZ);
        bool needsPath = !paths.TryGetValue(unitId, out cached) || cached == null || cached.corners == null ||
            cached.expiresAt <= Time.unscaledTime || Vector2.SqrMagnitude(cached.target - requested) > 0.64f;
        if (needsPath)
        {
            NavMeshHit startHit, endHit;
            if (!NavMesh.SamplePosition(ToWorld(fromX, fromZ), out startHit, 2.5f, NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(ToWorld(targetX, targetZ), out endHit, 3.5f, NavMesh.AllAreas)) return false;
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(startHit.position, endHit.position, NavMesh.AllAreas, path) ||
                path.status != NavMeshPathStatus.PathComplete || path.corners.Length < 2) return false;
            cached = new CachedPath
            {
                target = requested,
                expiresAt = Time.unscaledTime + 0.30f,
                corners = path.corners,
                nextCorner = 1
            };
            paths[unitId] = cached;
        }

        Vector3 from = ToWorld(fromX, fromZ);
        cached.nextCorner = Mathf.Clamp(cached.nextCorner, 1, cached.corners.Length - 1);
        while (cached.nextCorner < cached.corners.Length - 1)
        {
            Vector3 candidate = cached.corners[cached.nextCorner];
            Vector2 delta = new Vector2(candidate.x - from.x, candidate.z - from.z);
            if (delta.sqrMagnitude > 0.36f) break;
            cached.nextCorner++;
        }
        Vector3 corner = cached.corners[cached.nextCorner];
        Vector3 local = transform.InverseTransformPoint(corner);
        steeringX = Mathf.Clamp(local.x, -MissionSimulation.MapHalfWidth(run), MissionSimulation.MapHalfWidth(run));
        steeringZ = Mathf.Clamp(local.z, -MissionSimulation.MapHalfDepth(run), MissionSimulation.MapHalfDepth(run));
        return true;
    }

    /// Keeps small collision/separation corrections on the baked surface.
    /// A deliberately small sample radius prevents recovery from becoming a
    /// visible teleport to another side of an obstacle.
    public static bool TryConstrain(float x, float z, out float constrainedX, out float constrainedZ)
    {
        constrainedX = x;
        constrainedZ = z;
        if (active == null || !active.Ready) return false;
        NavMeshHit hit;
        Vector3 requested = active.ToWorld(x, z);
        if (!NavMesh.SamplePosition(requested, out hit, 0.65f, NavMesh.AllAreas)) return false;
        Vector3 local = active.transform.InverseTransformPoint(hit.position);
        Vector2 correction = new Vector2(local.x - x, local.z - z);
        if (correction.sqrMagnitude > 0.65f * 0.65f) return false;
        constrainedX = Mathf.Clamp(local.x, -MissionSimulation.MapHalfWidth(active.run), MissionSimulation.MapHalfWidth(active.run));
        constrainedZ = Mathf.Clamp(local.z, -MissionSimulation.MapHalfDepth(active.run), MissionSimulation.MapHalfDepth(active.run));
        return true;
    }

    int CalculateCornerCount(float fromX, float fromZ, float toX, float toZ)
    {
        NavMeshHit startHit, endHit;
        if (!NavMesh.SamplePosition(ToWorld(fromX, fromZ), out startHit, 3f, NavMesh.AllAreas) ||
            !NavMesh.SamplePosition(ToWorld(toX, toZ), out endHit, 3f, NavMesh.AllAreas)) return 0;
        var path = new NavMeshPath();
        return NavMesh.CalculatePath(startHit.position, endHit.position, NavMesh.AllAreas, path) ? path.corners.Length : 0;
    }

    bool ProbeObstacleAvoidance(MissionRun mission)
    {
        if (mission.tacticalObstacles == null) return false;
        foreach (TacticalObstacleState obstacle in mission.tacticalObstacles)
        {
            if (obstacle == null) continue;
            float margin = Mathf.Max(obstacle.width, obstacle.depth) * 0.75f + 2.2f;
            NavMeshHit startHit, endHit;
            if (!NavMesh.SamplePosition(ToWorld(obstacle.x - margin, obstacle.z), out startHit, 2f, NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(ToWorld(obstacle.x + margin, obstacle.z), out endHit, 2f, NavMesh.AllAreas)) continue;
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(startHit.position, endHit.position, NavMesh.AllAreas, path) ||
                path.status != NavMeshPathStatus.PathComplete || path.corners.Length < 3) continue;
            float pathLength = 0f;
            for (int i = 1; i < path.corners.Length; i++) pathLength += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            if (pathLength > Vector3.Distance(startHit.position, endHit.position) + 0.25f) return true;
        }
        return false;
    }

    Vector3 ToWorld(float x, float z) => transform.TransformPoint(new Vector3(x, 0.05f, z));

    void OnDestroy()
    {
        if (active == this) active = null;
        paths.Clear();
    }
}
