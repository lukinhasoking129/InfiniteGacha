using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

[Serializable]
public sealed class GameplayPerformanceResult
{
    public string scenario;
    public int frames, equipmentChanges, objectsBefore, objectsAfter, materialsBefore, materialsAfter;
    public float seconds, medianMs, p95Ms, p99Ms, percentWithin60Fps, simulationSeconds;
    public long memoryBefore, memoryAfter;
    public int gen0Collections, gen1Collections, gen2Collections;
    public double meanDraws = -1, meanSetPass = -1, meanGcBytes = -1, meanCpuMs = -1, meanGpuMs = -1;
    public long peakGcBytes = -1;
    public string cpuSource = "unavailable", gpuSource = "unavailable", gcSource = "unavailable";
}

/// Buffers allocated before measurement. Missing release-player counters remain -1.
public sealed class GameplayPerformanceMetrics : IDisposable
{
    readonly List<float> frames = new List<float>(65536);
    ProfilerRecorder gc, draw, pass, cpu, gpu;
    readonly FrameTiming[] frameTimings = new FrameTiming[1];
    double frameCpuTotal, frameGpuTotal;
    int frameCpuSamples, frameGpuSamples;
    long totalGc, maxGc, totalDraw, totalPass, totalCpu, totalGpu;
    int gcSamples, drawSamples, passSamples, cpuSamples, gpuSamples;
    long previousManagedBytes, fallbackGcTotal, fallbackGcPeak;
    int fallbackGcSamples;
    readonly float started;
    readonly int gen0, gen1, gen2;
    readonly GameplayPerformanceResult result;

    public GameplayPerformanceMetrics(string name)
    {
        result = new GameplayPerformanceResult { scenario = name,
            objectsBefore = UnityEngine.Object.FindObjectsOfType<Transform>().Length,
            materialsBefore = Resources.FindObjectsOfTypeAll<Material>().Length,
            memoryBefore = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() };
        gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
        draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 1);
        pass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", 1);
        cpu = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
        gpu = ProfilerRecorder.StartNew(ProfilerCategory.Render, "GPU Frame Time", 1);
        started = Time.realtimeSinceStartup;
        previousManagedBytes = GC.GetAllocatedBytesForCurrentThread();
        gen0 = GC.CollectionCount(0); gen1 = GC.CollectionCount(1); gen2 = GC.CollectionCount(2);
    }
    public void Sample()
    {
        frames.Add(Time.unscaledDeltaTime * 1000);
        FrameTimingManager.CaptureFrameTimings();
        if (FrameTimingManager.GetLatestTimings(1, frameTimings) > 0)
        {
            if (frameTimings[0].cpuFrameTime > 0) { frameCpuTotal += frameTimings[0].cpuFrameTime; frameCpuSamples++; }
            if (frameTimings[0].gpuFrameTime > 0) { frameGpuTotal += frameTimings[0].gpuFrameTime; frameGpuSamples++; }
        }
        if (gc.Valid && gc.Count > 0) { totalGc += gc.LastValue; maxGc = Math.Max(maxGc, gc.LastValue); gcSamples++; }
        long managed = GC.GetAllocatedBytesForCurrentThread();
        long allocated = Math.Max(0, managed - previousManagedBytes);
        previousManagedBytes = managed;
        fallbackGcTotal += allocated; fallbackGcPeak = Math.Max(fallbackGcPeak, allocated); fallbackGcSamples++;
        if (draw.Valid && draw.Count > 0) { totalDraw += draw.LastValue; drawSamples++; }
        if (pass.Valid && pass.Count > 0) { totalPass += pass.LastValue; passSamples++; }
        if (cpu.Valid && cpu.Count > 0 && cpu.LastValue > 0) { totalCpu += cpu.LastValue; cpuSamples++; }
        if (gpu.Valid && gpu.Count > 0 && gpu.LastValue > 0) { totalGpu += gpu.LastValue; gpuSamples++; }
    }
    public GameplayPerformanceResult Finish(int changes, float simulationSeconds)
    {
        result.seconds = Time.realtimeSinceStartup - started; result.frames = frames.Count;
        result.equipmentChanges = changes; result.simulationSeconds = simulationSeconds;
        frames.Sort();
        if (frames.Count > 0)
        {
            result.medianMs = frames[frames.Count / 2];
            result.p95Ms = frames[Math.Min(frames.Count - 1, (int)(frames.Count * .95f))];
            result.p99Ms = frames[Math.Min(frames.Count - 1, (int)(frames.Count * .99f))];
            int fast = 0; foreach (float ms in frames) if (ms <= 1000f / 60) fast++;
            result.percentWithin60Fps = 100f * fast / frames.Count;
        }
        if (gcSamples > 0)
        { result.meanGcBytes = (double)totalGc / gcSamples; result.peakGcBytes = maxGc; result.gcSource = "ProfilerRecorder/all-threads"; }
        else if (fallbackGcSamples > 0)
        { result.meanGcBytes = (double)fallbackGcTotal / fallbackGcSamples; result.peakGcBytes = fallbackGcPeak;
          result.gcSource = "GC.GetAllocatedBytesForCurrentThread/main-thread-only"; }
        if (drawSamples > 0) result.meanDraws = (double)totalDraw / drawSamples;
        if (passSamples > 0) result.meanSetPass = (double)totalPass / passSamples;
        if (cpuSamples > 0) { result.meanCpuMs = (double)totalCpu / cpuSamples / 1000000; result.cpuSource = "ProfilerRecorder"; }
        else if (frameCpuSamples > 0) { result.meanCpuMs = frameCpuTotal / frameCpuSamples; result.cpuSource = "FrameTimingManager"; }
        if (gpuSamples > 0) { result.meanGpuMs = (double)totalGpu / gpuSamples / 1000000; result.gpuSource = "ProfilerRecorder"; }
        else if (frameGpuSamples > 0) { result.meanGpuMs = frameGpuTotal / frameGpuSamples; result.gpuSource = "FrameTimingManager"; }
        result.objectsAfter = UnityEngine.Object.FindObjectsOfType<Transform>().Length;
        result.materialsAfter = Resources.FindObjectsOfTypeAll<Material>().Length;
        result.memoryAfter = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
        result.gen0Collections = GC.CollectionCount(0) - gen0;
        result.gen1Collections = GC.CollectionCount(1) - gen1;
        result.gen2Collections = GC.CollectionCount(2) - gen2;
        return result;
    }
    public void Dispose() { gc.Dispose(); draw.Dispose(); pass.Dispose(); cpu.Dispose(); gpu.Dispose(); }
}
