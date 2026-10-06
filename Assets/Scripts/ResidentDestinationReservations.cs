using System;
using System.Collections.Generic;
using UnityEngine;

/// Presentation-only waypoint leases. Existing owners retain priority until
/// arrival/cancellation; updating every request BEFORE acquisition avoids stale
/// goals and per-frame priority oscillation. No warm-loop allocations.
public sealed class ResidentDestinationReservations
{
    readonly Dictionary<Vector2Int, int> owners = new Dictionary<Vector2Int, int>(128);
    Vector2Int[] requests = new Vector2Int[64];
    bool[] enabled = new bool[64];
    int count;
    public static Vector2Int Cell(Vector3 point) => new Vector2Int(Mathf.RoundToInt(point.x / 2.05f), Mathf.RoundToInt(point.z / 2.05f));
    public void Begin(int population)
    {
        if (population == count) return;
        owners.Clear(); Array.Clear(enabled, 0, enabled.Length);
        if (population > requests.Length)
        {
            int capacity = Math.Max(population, requests.Length * 2);
            Array.Resize(ref requests, capacity); Array.Resize(ref enabled, capacity);
        }
        count = population;
    }
    public void Request(int index, Vector3 goal, bool moving)
    {
        var cell = Cell(goal);
        if (enabled[index] && (!moving || cell != requests[index])) Release(index);
        requests[index] = cell; enabled[index] = moving;
    }
    public bool TryAcquire(int index)
    {
        if (!enabled[index]) return false;
        if (owners.TryGetValue(requests[index], out int owner)) return owner == index;
        owners.Add(requests[index], index); return true;
    }
    public bool Owns(int index, Vector3 goal) => enabled[index] && requests[index] == Cell(goal) &&
        owners.TryGetValue(requests[index], out int owner) && owner == index;
    public void Release(int index)
    {
        if (enabled[index] && owners.TryGetValue(requests[index], out int owner) && owner == index) owners.Remove(requests[index]);
        enabled[index] = false;
    }
}
