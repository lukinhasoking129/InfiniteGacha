using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V089DomainChecks
{
    static int checks;
    static readonly BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0; var save = V057DomainChecks.Fixture(); string before = JsonUtility.ToJson(save);
            Leases(); OccupiedGoal(); SharedGoal(); WorldDestinations(); WarmLeases();
            var perf = V083TrafficChecks.Run();
            Check(JsonUtility.ToJson(save) == before, "Presentation changed campaign/save");
            Directory.CreateDirectory("Docs/0.89.0/After");
            File.WriteAllText("Docs/0.89.0/After/controller-perf.json", JsonUtility.ToJson(perf, true));
            File.WriteAllText("Docs/0.89.0/After/domain.txt", "PASS " + checks + "\nExisting traffic checks: " + perf.checks);
            UnityEngine.Debug.Log("V089_DOMAIN_PASS " + checks + " + existing traffic " + perf.checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { UnityEngine.Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Leases()
    {
        var book = new ResidentDestinationReservations(); book.Begin(50);
        for (int i = 0; i < 50; i++) book.Request(i, Vector3.zero, true);
        Check(book.TryAcquire(49), "Initial owner");
        for (int frame = 0; frame < 120; frame++)
        {
            book.Begin(50);
            for (int i = 0; i < 50; i++) book.Request(i, Vector3.zero, true);
            for (int i = 0; i < 49; i++) Check(!book.TryAcquire(i), "Existing owner stolen by earlier index");
            Check(book.TryAcquire(49), "Lease oscillates between frames");
        }
        book.Request(49, Vector3.right * 2.05f, true);
        Check(book.TryAcquire(0) && book.TryAcquire(49), "Waypoint arrival did not release previous cell");
        Check(!book.Owns(0, Vector3.right * 2.05f), "Wrong cell lease");
        book.Request(0, Vector3.zero, false);
        Check(book.TryAcquire(1), "Wait/hidden/cancel did not release");
        book.Begin(20); book.Request(0, Vector3.zero, true);
        Check(book.TryAcquire(0), "Roster resize retains stale owners");
        book.Begin(130); book.Request(129, Vector3.zero, true);
        Check(book.TryAcquire(129), "Capacity growth");
        book.Request(0, new Vector3(.4f, 0, .4f), true);
        Check(!book.TryAcquire(0), "Same cell with distinct continuous targets was double-reserved");
    }
    static void OccupiedGoal()
    {
        var c = new ResidentLocalAvoidance(); Vector3 p = Vector3.left;
        for (int frame = 0; frame < 1200; frame++)
        {
            c.Begin(2); c.Set(0, Vector3.zero, Vector3.zero, true, false); c.Set(1, p, Vector3.zero, true, true);
            Check(!c.TryStep(1, .025f, true, null, out var next) && next == p, "Occupied goal orbits/spins instead of waiting");
        }
        c.Begin(2); c.Set(0, Vector3.zero, Vector3.zero, false, false); c.Set(1, p, Vector3.zero, true, true);
        Check(c.TryStep(1, .025f, true, null, out _), "Hidden occupant does not release goal");
    }
    static void SharedGoal()
    {
        var c = new ResidentLocalAvoidance(); var p = new[] { Vector3.left, Vector3.right };
        for (int frame = 0; frame < 300; frame++)
        {
            c.Begin(2); c.Set(0, p[0], Vector3.zero, true, true); c.Set(1, p[1], Vector3.zero, true, true);
            if (c.TryStep(0, .025f, true, null, out var next)) p[0] = next;
            Check(!c.TryStep(1, .025f, true, null, out _), "Shared-goal loser detours in circles");
            Check((p[0] - p[1]).magnitude >= ResidentLocalAvoidance.Clearance, "Shared goal body overlap");
        }
        Check(p[0].sqrMagnitude < .0001f, "Priority resident failed to arrive");
    }
    static void WorldDestinations()
    {
        var root = new GameObject("IsolatedGoalReservations");
        var view = root.AddComponent<NexusWorldView>();
        var list = (IList)typeof(NexusWorldView).GetField("residents", Private).GetValue(view);
        try
        {
            var save = V057DomainChecks.Fixture(); save.nexusBuildings.Clear();
            typeof(NexusWorldView).GetField("currentSave", Private).SetValue(view, save);
            var type = typeof(NexusWorldView).GetNestedType("Resident", BindingFlags.NonPublic);
            var reserve = typeof(NexusWorldView).GetMethod("TryReserveResidentGoal", Private);
            var release = typeof(NexusWorldView).GetMethod("ReleaseResidentDestination", Private);
            var seen = new HashSet<Vector2Int>();
            for (int i = 0; i < 20; i++)
            {
                var r = Activator.CreateInstance(type, true); var child = new GameObject("Agent" + i); child.transform.SetParent(root.transform);
                child.transform.localPosition = new Vector3(16 + i, .12f, 16);
                type.GetField("root").SetValue(r, child); type.GetField("wait").SetValue(r, 60f); list.Add(r);
                object[] args = { r, Vector2Int.zero, false, Vector2Int.zero };
                Check((bool)reserve.Invoke(view, args), "Nearest free activity cell unavailable " + i);
                Check(seen.Add((Vector2Int)args[3]), "Duplicate activity destination " + i);
            }
            object[] doorArgs = { list[19], Vector2Int.zero, true, Vector2Int.zero };
            Check(!(bool)reserve.Invoke(view, doorArgs), "Occupied door replaced with facade shortcut");
            release.Invoke(view, new[] { list[0] });
            Check((bool)reserve.Invoke(view, doorArgs), "Activity cancellation did not release door cell");
            type.GetField("insideBuilding").SetValue(list[19], true);
            doorArgs[0] = list[0]; Check((bool)reserve.Invoke(view, doorArgs), "Hidden interior retained outdoor goal");
        }
        finally { list.Clear(); UnityEngine.Object.DestroyImmediate(root); }
    }
    static void WarmLeases()
    {
        var book = new ResidentDestinationReservations(); book.Begin(50);
        for (int frame = 0; frame < 100; frame++) LeaseFrame(book, frame);
        long before = GC.GetAllocatedBytesForCurrentThread(); var timer = Stopwatch.StartNew();
        // Stopwatch allocation is excluded; measure ONLY the warm lease loop.
        before = GC.GetAllocatedBytesForCurrentThread();
        for (int frame = 0; frame < 1000; frame++) LeaseFrame(book, frame);
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before; timer.Stop();
        Check(bytes == 0, "Waypoint reservations allocate per frame");
        Directory.CreateDirectory("Docs/0.89.0/After");
        File.WriteAllText("Docs/0.89.0/After/lease-perf.txt", "50 residents, 1000 frames; bytes=" + bytes + "; mean ms=" + (timer.Elapsed.TotalMilliseconds / 1000).ToString("F6"));
    }
    static void LeaseFrame(ResidentDestinationReservations book, int frame)
    {
        book.Begin(50);
        for (int i = 0; i < 50; i++) book.Request(i, new Vector3(i * 2.05f, 0, frame % 2 * 2.05f), true);
        for (int i = 0; i < 50; i++) book.TryAcquire(i);
    }
}
