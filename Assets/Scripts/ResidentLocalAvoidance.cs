using System;
using UnityEngine;

/// Presentation-only traffic controller. Keeps the existing grid routes, but
/// resolves continuous body occupancy and crossing priority before each step.
/// Buffers grow only when the population grows; no allocation in the warm loop.
public sealed class ResidentLocalAvoidance
{
    public const float Clearance = .72f;
    const float Anticipation = 1.05f;
    Vector3[] positions = new Vector3[64], committed = new Vector3[64], goals = new Vector3[64];
    bool[] active = new bool[64], walking = new bool[64];
    Vector3[] laneRight = new Vector3[64], laneForward = new Vector3[64], laneOrigin = new Vector3[64];
    float[] laneRemaining = new float[64];
    float[] priorityWait = new float[64];
    int count;
    public int PairChecks { get; private set; }
    public int Waits { get; private set; }
    public int Detours { get; private set; }

    public void Begin(int population)
    {
        if (population > positions.Length)
        {
            int capacity = Math.Max(population, positions.Length * 2);
            positions = new Vector3[capacity]; committed = new Vector3[capacity]; goals = new Vector3[capacity];
            active = new bool[capacity]; walking = new bool[capacity];
            Array.Resize(ref laneRight, capacity); Array.Resize(ref laneForward, capacity);
            Array.Resize(ref laneOrigin, capacity); Array.Resize(ref laneRemaining, capacity);
            Array.Resize(ref priorityWait, capacity);
        }
        if (population != count) { Array.Clear(laneRemaining, 0, laneRemaining.Length); Array.Clear(priorityWait, 0, priorityWait.Length); }
        count = population; PairChecks = Waits = Detours = 0;
    }

    public void Set(int index, Vector3 position, Vector3 goal, bool visible, bool moving)
    {
        if ((goals[index] - goal).sqrMagnitude > .000001f) { laneRemaining[index] = 0; priorityWait[index] = 0; }
        positions[index] = committed[index] = position; goals[index] = goal;
        active[index] = visible; walking[index] = moving && (goal - position).sqrMagnitude > .000001f;
        if (!visible || !walking[index]) { laneRemaining[index] = 0; priorityWait[index] = 0; }
    }

    public bool TryStep(int index, float distance, bool allowDetour,
        Func<Vector3, Vector3, bool> canTraverse, out Vector3 next)
    {
        Vector3 start = positions[index]; next = start;
        if (!active[index] || distance <= 0f) return false;
        Vector3 direction = goals[index] - start; direction.y = 0;
        if (direction.sqrMagnitude < .000001f) return true;
        if (!walking[index]) return false;
        // A blocked endpoint is not an obstacle to circle around indefinitely.
        // Wait outside clearance. The world layer reserves goal CELLS; this
        // narrow guard also makes direct callers safe for an occupied point.
        if (direction.sqrMagnitude < Anticipation * Anticipation * 4)
        for (int j = 0; j < count; j++)
        {
            if (j == index || !active[j]) continue;
            PairChecks++;
            if (walking[j] && j < index && (goals[j] - goals[index]).sqrMagnitude < .000001f)
            { Waits++; return false; }
            if (!walking[j] && (positions[j] - goals[index]).sqrMagnitude < Clearance * Clearance &&
                (start - goals[index]).sqrMagnitude < Anticipation * Anticipation * 4)
            { Waits++; return false; }
        }
        direction.Normalize();
        bool headOn, stationary;
        bool anticipate = Encounter(index, direction, out headOn, out stationary);
        if (!anticipate) priorityWait[index] = 0;
        Vector3 direct = Vector3.MoveTowards(start, goals[index], distance);
        if (allowDetour && (headOn || stationary) && anticipate && laneRemaining[index] <= 0)
        {
            laneOrigin[index] = start; laneForward[index] = direction;
            laneRight[index] = new Vector3(direction.z, 0, -direction.x); laneRemaining[index] = 2.1f;
        }
        if (allowDetour && laneRemaining[index] > 0 && (goals[index] - start).sqrMagnitude > .36f)
        {
            float offset = Vector3.Dot(start - laneOrigin[index], laneRight[index]);
            Vector3 lane = laneForward[index] * .5f + laneRight[index] * Mathf.Clamp((.48f - offset) * 3, -1, 1);
            Vector3 candidate = start + lane.normalized * distance;
            if (Accept(index, candidate, canTraverse))
            { next = candidate; laneRemaining[index] -= distance; Detours++; return true; }
        }
        else laneRemaining[index] = 0;
        if (allowDetour && anticipate && !headOn && !stationary)
        {
            // A prediction is not an indefinite lock. After a short courtesy
            // wait, retry against real swept occupancy (which remains mandatory).
            priorityWait[index] += distance;
            if (priorityWait[index] < .3f) { Waits++; return false; }
            anticipate = false;
        }
        // In a crossing the earlier resident has right of way. Opposite streams
        // both keep right. A destination is never treated as available just
        // because two routes happened to reserve the same grid waypoint.
        if ((!anticipate || !allowDetour) && Accept(index, direct, canTraverse)) { next = direct; return true; }
        if (allowDetour)
        {
            Vector3 right = new Vector3(direction.z, 0, -direction.x);
            Vector3 side = start + (direction * .35f + right * .94f).normalized * distance;
            if (Accept(index, side, canTraverse)) { next = side; Detours++; return true; }
            side = start + right * distance;
            if (Accept(index, side, canTraverse)) { next = side; Detours++; return true; }
            // Do not switch to the other lane during an oncoming encounter.
            if (!headOn)
            {
                side = start + (direction * .35f - right * .94f).normalized * distance;
                if (Accept(index, side, canTraverse)) { next = side; Detours++; return true; }
            }
        }
        Waits++; return false;
    }

    bool Encounter(int index, Vector3 direction, out bool headOn, out bool stationary)
    {
        headOn = stationary = false; bool yield = false;
        for (int j = 0; j < count; j++)
        {
            if (j == index || !active[j]) continue;
            Vector3 relative = positions[index] - positions[j]; relative.y = 0;
            if (relative.sqrMagnitude > 4 * Anticipation * Anticipation) continue;
            PairChecks++;
            Vector3 otherDirection = walking[j] ? goals[j] - positions[j] : Vector3.zero;
            otherDirection.y = 0; otherDirection.Normalize();
            Vector3 travel = direction * Anticipation;
            Vector3 otherTravel = Vector3.ClampMagnitude(goals[j] - positions[j], Anticipation);
            if (!walking[j]) otherTravel = Vector3.zero;
            if (Vector3.Dot(relative, travel - otherTravel) >= 0) continue;
            if (ClosestSquared(relative, travel - otherTravel) >= Clearance * Clearance * 1.25f) continue;
            bool opposite = walking[j] && Vector3.Dot(direction, otherDirection) < -.65f;
            if (opposite) headOn = true;
            if (!walking[j]) stationary = true;
            if (opposite || !walking[j] || j < index) yield = true;
        }
        return yield;
    }

    bool Accept(int index, Vector3 candidate, Func<Vector3, Vector3, bool> canTraverse)
    {
        Vector3 start = positions[index];
        if (canTraverse != null && !canTraverse(start, candidate)) return false;
        for (int j = 0; j < count; j++)
        {
            if (j == index || !active[j]) continue;
            Vector3 relative = start - positions[j]; relative.y = 0;
            Vector3 travel = candidate - start - (committed[j] - positions[j]); travel.y = 0;
            PairChecks++;
            float initial = relative.sqrMagnitude, limit = Clearance * Clearance;
            if (ClosestSquared(relative, travel) >= limit) continue;
            // A legacy overlap may separate gradually, never by teleportation.
            if (initial < limit && Vector3.Dot(relative, travel) > 0 &&
                (relative + travel).sqrMagnitude > initial + .000001f) continue;
            return false;
        }
        committed[index] = candidate; return true;
    }

    static float ClosestSquared(Vector3 relative, Vector3 travel)
    {
        float length = travel.sqrMagnitude;
        float t = length <= .0000001f ? 0 : Mathf.Clamp01(-Vector3.Dot(relative, travel) / length);
        return (relative + travel * t).sqrMagnitude;
    }
}
