using System;
using System.Diagnostics;
using UnityEngine;

/// Same checks run in Unity and in the lightweight harness with the REAL
/// UnityEngine vector assembly (no replacement math or copy of the solver).
public static class V083TrafficChecks
{
    [Serializable] public sealed class Result
    {
        public int checks, residents = 50, frames = 1200, arrived, waits, detours, maxPairChecks;
        public float minimumDistance = float.MaxValue;
        public int legacyBlockedSteps;
        public float legacyRecoveryJump;
        public long warmAllocatedBytes;
        public double baselineMedianMs, medianMs, p95Ms;
        public string scope = "Local controller only; not whole-game FPS/GPU/render certification";
    }
    static Result result;
    static void Check(bool ok, string why) { result.checks++; if (!ok) throw new InvalidOperationException(why); }
    static bool Corridor(Vector3 a, Vector3 b) => Mathf.Abs(b.z) < .65f;
    static bool SolidWall(Vector3 a, Vector3 b) => b.x <= 0;
    public static Result Run()
    {
        result = new Result();
        LegacyDeadlock(); Encounter(false); Encounter(true); OccupiedDestination(); Door(); Wall(); Recovery(); Swept(); Population(); Benchmark();
        return result;
    }
    static void LegacyDeadlock()
    {
        // Reproduce the v082 Update conditions in an unobstructed one-cell
        // encounter. This is a mathematical slice, not a pre-change screenshot.
        var p = new[] { Vector3.left, Vector3.right }; var blocked = new float[2];
        var goals = new[] { Vector3.right, Vector3.left };
        for (int frame = 0; frame < 200 && result.legacyRecoveryJump == 0; frame++)
            for (int i = 0; i < 2; i++)
            {
                Vector3 next = Vector3.MoveTowards(p[i], goals[i], .05f);
                if ((next - p[1 - i]).sqrMagnitude < .62f * .62f)
                {
                    result.legacyBlockedSteps++; blocked[i] += .05f;
                    if (blocked[i] > 1.8f)
                    {
                        // First ring candidate of TryNearestFreeResidentPosition:
                        // rounded cell 0 plus (-1,0), free in this fixture.
                        Vector3 recovery = Vector3.left * 2.05f;
                        Check((recovery - p[1 - i]).magnitude >= .62f, "Legacy recovery fixture occupied");
                        result.legacyRecoveryJump = (recovery - p[i]).magnitude; break;
                    }
                }
                else { blocked[i] = 0; p[i] = next; }
            }
        Check(result.legacyBlockedSteps >= 36 && result.legacyRecoveryJump > 1,
            "Legacy collision/deadlock/teleport not reproduced");
    }
    static void Encounter(bool crossing)
    {
        var p = new[] { new Vector3(-2, 0, 0), crossing ? new Vector3(0, 0, -2) : new Vector3(2, 0, 0) };
        var goals = new[] { new Vector3(2, 0, 0), crossing ? new Vector3(0, 0, 2) : new Vector3(-2, 0, 0) };
        var controller = new ResidentLocalAvoidance();
        for (int frame = 0; frame < 600; frame++)
        {
            controller.Begin(2); for (int i = 0; i < 2; i++) controller.Set(i, p[i], goals[i], true, true);
            for (int i = 0; i < 2; i++) if (controller.TryStep(i, .025f, true, crossing ? null : Corridor, out Vector3 next))
            { Check((next - p[i]).magnitude <= .0251f, "Teleport during encounter"); p[i] = next; }
            Check(Vector3.Distance(p[0], p[1]) >= ResidentLocalAvoidance.Clearance - .0001f, "Encounter body collision");
        }
        Check((p[0] - goals[0]).magnitude < .05f && (p[1] - goals[1]).magnitude < .05f,
            crossing ? "Crossing deadlock" : "Head-on deadlock");
    }
    static void OccupiedDestination()
    {
        var c = new ResidentLocalAvoidance(); c.Begin(3);
        c.Set(0, Vector3.zero, Vector3.zero, true, false);
        c.Set(1, Vector3.left, Vector3.zero, true, true);
        c.Set(2, Vector3.right, Vector3.zero, true, true);
        for (int i = 1; i < 3; i++)
        {
            c.TryStep(i, .05f, true, null, out Vector3 p);
            Check(p.magnitude >= ResidentLocalAvoidance.Clearance, "Occupied destination stolen");
        }
        c.Begin(2); c.Set(0, Vector3.zero, Vector3.zero, false, false);
        c.Set(1, Vector3.left, Vector3.zero, true, true);
        Check(c.TryStep(1, .05f, false, null, out _), "Hidden interior blocks traffic");
    }
    static void Door()
    {
        var c = new ResidentLocalAvoidance(); var p = new[] { Vector3.zero, Vector3.left };
        c.Begin(2); c.Set(0, p[0], p[0], true, false); c.Set(1, p[1], p[0], true, true);
        for (int frame = 0; frame < 60; frame++)
        {
            c.Begin(2); c.Set(0, p[0], p[0], true, false); c.Set(1, p[1], p[0], true, true);
            if (c.TryStep(1, .05f, false, null, out Vector3 next)) p[1] = next;
            Check(Mathf.Abs(p[1].z) < .0001f && p[1].magnitude >= ResidentLocalAvoidance.Clearance - .0001f, "Door collision/lateral escape");
        }
        c.Begin(2); c.Set(0, p[0], p[0], false, false); c.Set(1, p[1], p[0], true, true);
        Check(c.TryStep(1, .05f, false, null, out _), "Door did not release after occupant entered");
    }
    static void Wall()
    {
        var c = new ResidentLocalAvoidance(); c.Begin(1);
        c.Set(0, Vector3.zero, Vector3.right, true, true);
        c.TryStep(0, .05f, true, SolidWall, out Vector3 p);
        Check(p.x <= 0, "Detour penetrated wall");
    }
    static void Recovery()
    {
        var c = new ResidentLocalAvoidance(); c.Begin(2);
        c.Set(0, Vector3.zero, Vector3.zero, true, false);
        c.Set(1, Vector3.right * .5f, Vector3.right * 2, true, true);
        Check(c.TryStep(1, .05f, false, null, out Vector3 p) && p.x > .5f, "Legacy overlap cannot separate gradually");
    }
    static void Swept()
    {
        var c = new ResidentLocalAvoidance(); c.Begin(2);
        c.Set(0, Vector3.left, Vector3.right, true, true);
        c.Set(1, Vector3.right, Vector3.left, true, true);
        Check(!c.TryStep(0, 2, false, null, out _), "Swept step crossed another body");
        c.Begin(1); c.Set(0, Vector3.zero, Vector3.zero, true, true);
        Check(c.TryStep(0, .05f, false, null, out Vector3 p) && p == Vector3.zero, "Exact waypoint cannot finish");
        c.Set(0, Vector3.zero, Vector3.right, true, true);
        Check(c.TryStep(0, .05f, false, null, out p) && p.x > 0, "Changed destination retains stale lane");
    }
    static void Fill(Vector3[] p, Vector3[] g)
    {
        for (int i = 0; i < p.Length; i++)
        {
            int lane = i / 10, offset = i % 5; bool right = i % 10 >= 5;
            p[i] = new Vector3((right ? 1 : -1) * (2 + offset * 1.7f), 0, (lane - 2) * 2.4f);
            g[i] = new Vector3(-p[i].x, 0, p[i].z);
        }
    }
    static void Population()
    {
        var c = new ResidentLocalAvoidance(); var p = new Vector3[50]; var goals = new Vector3[50]; Fill(p, goals);
        for (int frame = 0; frame < result.frames; frame++)
        {
            c.Begin(50); for (int i = 0; i < 50; i++) c.Set(i, p[i], goals[i], true, true);
            for (int i = 0; i < 50; i++) if (c.TryStep(i, .05f, true, null, out Vector3 next))
            { Check((next - p[i]).magnitude <= .0501f, "Population teleported"); p[i] = next; }
            for (int i = 0; i < 50; i++) for (int j = i + 1; j < 50; j++)
            {
                float distance = Vector3.Distance(p[i], p[j]); result.minimumDistance = Mathf.Min(result.minimumDistance, distance);
                Check(distance >= ResidentLocalAvoidance.Clearance - .0002f, "Population collision " + i + "/" + j);
            }
            result.waits += c.Waits; result.detours += c.Detours;
            result.maxPairChecks = Math.Max(result.maxPairChecks, c.PairChecks);
        }
        int arrived = 0; for (int i = 0; i < 50; i++) if ((p[i] - goals[i]).magnitude < .05f) arrived++;
        result.arrived = arrived;
        string details = ""; for (int i = 0; i < 10; i++) details += "\n" + i + ": " + p[i] + " -> " + goals[i];
        Check(arrived >= 40, "Population traffic stuck: arrived " + arrived + "/50" + details);
    }
    static void Benchmark()
    {
        var c = new ResidentLocalAvoidance(); var p = new Vector3[50]; var g = new Vector3[50]; Fill(p, g);
        var times = new double[300]; var baseline = new double[300]; var timer = new Stopwatch();
        for (int pass = -100; pass < 300; pass++)
        {
            timer.Restart();
            for (int repetition = 0; repetition < 10; repetition++)
                for (int i = 0; i < 50; i++)
                {
                    Vector3 next = Vector3.MoveTowards(p[i], g[i], .0167f);
                    for (int j = 0; j < 50; j++) if (i != j && (next - p[j]).sqrMagnitude < .62f * .62f) break;
                }
            timer.Stop(); if (pass >= 0) baseline[pass] = timer.Elapsed.TotalMilliseconds / 10;
            timer.Restart();
            for (int repetition = 0; repetition < 10; repetition++)
            {
                c.Begin(50); for (int i = 0; i < 50; i++) c.Set(i, p[i], g[i], true, true);
                for (int i = 0; i < 50; i++) c.TryStep(i, .0167f, true, null, out _);
            }
            timer.Stop(); if (pass >= 0) times[pass] = timer.Elapsed.TotalMilliseconds / 10;
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int frame = 0; frame < 1000; frame++)
        {
            c.Begin(50); for (int i = 0; i < 50; i++) c.Set(i, p[i], g[i], true, true);
            for (int i = 0; i < 50; i++) c.TryStep(i, .0167f, true, null, out _);
        }
        result.warmAllocatedBytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Array.Sort(times); Array.Sort(baseline); result.medianMs = times[150]; result.p95Ms = times[285]; result.baselineMedianMs = baseline[150];
        Check(result.warmAllocatedBytes == 0, "Warm controller allocates");
        Check(result.p95Ms < 1.0, "Local 50-resident controller exceeds 1 ms P95");
    }
}
