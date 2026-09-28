using System;
using System.Collections;
using System.Globalization;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

/// Opt-in real wall-clock soak in the standalone game, never a player's campaign.
public sealed class RobustnessSoakProbe : MonoBehaviour
{
    [Serializable] sealed class Budget
    {
        public int soakSeconds, soakWarmupSeconds, soakSampleSeconds;
        public int soakMaxManagedGrowthBytes, soakMaxNativeGrowthBytes, soakMaxObjectGrowth;
    }
    [Serializable] sealed class Result
    {
        public string version, environment, error, gcCounter, note = "Real wall-clock session with explicit 1080p offscreen rendering, synthetic immortal combat workload; not balance or mobile/FPS certification. Growth compared at equivalent Nexus checkpoints after GC. Missing counters=-1. Sampling allocations included. Main-thread allocation delta excludes other threads.";
        public double seconds; public int samples, cycles, checkpoints;
        public long renderedFrames;
        public long managedGrowthBytes, nativeGrowthBytes, objectGrowth;
        public bool passed, completeHour;
    }
    Budget budget; Result result; GachaUI ui; GameSaveData save; string folder;
    StreamWriter csv; ProfilerRecorder allocated;
    GameplayOffscreenCapture capture;
    bool threadAllocationCounter; long threadAllocated;
    long gcSum, gcMax, frameSamples, gcFrames;
    long baseManaged = -1, baseNative, baseObjects;
    int baseCollection0, baseCollection1, baseCollection2;
    readonly System.Diagnostics.Stopwatch timer = new System.Diagnostics.Stopwatch();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        if (GameSaveService.IsValidationSession && Array.IndexOf(Environment.GetCommandLineArgs(), "-robustnessSoak") >= 0)
            new GameObject("IsolatedOneHourSoak").AddComponent<RobustnessSoakProbe>();
    }
    IEnumerator Start()
    {
        budget = JsonUtility.FromJson<Budget>(Resources.Load<TextAsset>("Validation/economy-budgets").text);
        result = new Result { version = GachaUI.UiVersion, environment = Application.platform + " / " + SystemInfo.processorType + " / " + SystemInfo.graphicsDeviceName };
        string[] args = Environment.GetCommandLineArgs(); int at = Array.IndexOf(args, "-soakOutput");
        folder = at >= 0 && at + 1 < args.Length ? Path.GetFullPath(args[at + 1]) : Path.Combine(Application.persistentDataPath, "Robustness", GachaUI.UiVersion);
        Directory.CreateDirectory(folder); Application.runInBackground = true; Application.targetFrameRate = 60;
        csv = new StreamWriter(Path.Combine(folder, "soak.csv"), false);
        csv.WriteLine("wall_seconds,stage,managed_bytes,native_allocated_bytes,native_reserved_bytes,gameobjects,materials,textures,gc0,gc1,gc2,mean_gc_bytes_frame,max_gc_bytes_frame,gc_frames,frames");
        allocated = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
        try
        {
            long before = GC.GetAllocatedBytesForCurrentThread(); GC.KeepAlive(new byte[64]);
            threadAllocated = GC.GetAllocatedBytesForCurrentThread(); threadAllocationCounter = threadAllocated > before;
        }
        catch (NotSupportedException) { threadAllocationCounter = false; }
        result.gcCounter = allocated.Valid ? "Profiler GC Allocated In Frame" : threadAllocationCounter ? "GC.GetAllocatedBytesForCurrentThread delta" : "unavailable";
        Application.logMessageReceived += OnLog;
        yield return null;
        ui = FindObjectOfType<GachaUI>();
        if (ui == null) { Finish("GachaUI unavailable"); yield break; }
        save = GameSaveService.Current; save.ftue = null; save.story = null; save.tutorialCompleted = true;
        save.heroes.Clear(); save.partyHeroIds.Clear(); save.activeMission = null;
        save.combatControlMode = CombatControlMode.Automatic; save.testMode = true;
        for (int i = 0; i < 40; i++)
        {
            var hero = CharacterSliceStage.Sample((i & 1) != 0);
            hero.instanceId = "soak-" + i; hero.visualSeed = 560000 + i; hero.displayName = "Fixture " + i;
            hero.trust = hero.morale = hero.courage = hero.teamwork = 95; hero.raceVersion = WorldGenerationRules.CurrentProfileVersion;
            hero.temperament = HeroTemperament.Disciplined; save.heroes.Add(hero);
            if (i < 5) save.partyHeroIds.Add(hero.instanceId);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Nexus);
        yield return new WaitForSecondsRealtime(5);
        capture = new GameplayOffscreenCapture(ui.gemsText.GetComponentInParent<Canvas>());
        timer.Start(); double next = 0; int stage = 0;
        baseCollection0 = GC.CollectionCount(0); baseCollection1 = GC.CollectionCount(1); baseCollection2 = GC.CollectionCount(2);
        while (timer.Elapsed.TotalSeconds < budget.soakSeconds && result.error == null)
        {
            if (timer.Elapsed.TotalSeconds >= next)
            {
                // Every three samples revisit equivalent Nexus state; pooled objects get a frame to retire.
                if (ui.Expedition.ArenaOpen) { ui.Expedition.Retreat(); ui.Expedition.ReturnToNexus(); }
                ui.NavigationUI.Show(NexusPage.Nexus); yield return null; yield return null;
                if (stage % 3 == 0)
                {
                    GC.Collect(); yield return null;
                    Sample("equivalent-nexus");
                    capture.RefreshCameras(); capture.Capture(Path.Combine(folder, "nexus-latest.png"));
                }
                else if (stage % 3 == 1)
                {
                    var run = MissionSimulation.Create(save.heroes.GetRange(0, 10), 560452, 2, save);
                    run.briefingAcknowledged = true; run.objectiveInitialized = true; run.objectiveType = MissionObjectiveType.Survival;
                    run.objectiveTarget = 100000; run.objectiveStageCount = 1; run.reinforcementsRemaining = 0;
                    foreach (var hero in run.heroes) hero.hp = hero.maxHp = 1000000;
                    while (run.enemies.Count < 30)
                    { var enemy = JsonUtility.FromJson<CombatUnit>(JsonUtility.ToJson(run.enemies[0])); enemy.id = "soak-enemy-" + run.enemies.Count; enemy.x += run.enemies.Count % 6; run.enemies.Add(enemy); }
                    foreach (var enemy in run.enemies) enemy.hp = enemy.maxHp = 1000000;
                    save.activeMission = run; save.missionInProgress = true;
                    ui.NavigationUI.Show(NexusPage.Mission); ui.Expedition.StartOrResume(); ui.Expedition.AcceptBriefing();
                    yield return null; capture.RefreshCameras(); Sample("combat-10-vs-30"); result.cycles++;
                    capture.Capture(Path.Combine(folder, "combat-latest.png"));
                }
                else
                {
                    // Reuse exact known variants: exercise refresh without creating unbounded portrait identities.
                    save.heroes[0].weapon = result.cycles % 2 == 0 ? HeroWeapon.Bow : HeroWeapon.LongSword;
                    ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Heroes);
                    yield return null; capture.RefreshCameras(); Sample("roster-equipment");
                    capture.Capture(Path.Combine(folder, "roster-latest.png"));
                }
                next = timer.Elapsed.TotalSeconds + budget.soakSampleSeconds; stage++;
            }
            yield return null;
        }
        if (ui.Expedition.ArenaOpen) { ui.Expedition.Retreat(); ui.Expedition.ReturnToNexus(); }
        ui.NavigationUI.Show(NexusPage.Nexus); yield return null; yield return null; GC.Collect(); yield return null;
        Sample("equivalent-nexus"); Finish(result.error);
    }
    void Update()
    {
        if (result != null && result.error != null && timer.IsRunning) { Finish(result.error); return; }
        if (timer.IsRunning)
        {
            long bytes = allocated.Valid ? allocated.LastValue : 0;
            if (!allocated.Valid && threadAllocationCounter)
            { long total = GC.GetAllocatedBytesForCurrentThread(); bytes = Math.Max(0, total - threadAllocated); threadAllocated = total; }
            gcSum += bytes; gcMax = Math.Max(gcMax, bytes); frameSamples++;
            if (bytes > 0) gcFrames++;
            capture?.Render(); result.renderedFrames++;
        }
    }
    void OnLog(string message, string stack, LogType type)
    { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) result.error = message + "\n" + stack; }
    void Sample(string stage)
    {
        long managed = GC.GetTotalMemory(false), native = Profiler.GetTotalAllocatedMemoryLong();
        int objects = Resources.FindObjectsOfTypeAll<GameObject>().Length;
        csv.WriteLine(string.Join(",", timer.Elapsed.TotalSeconds.ToString("F3", CultureInfo.InvariantCulture), stage, managed, native,
            Profiler.GetTotalReservedMemoryLong(), objects, Resources.FindObjectsOfTypeAll<Material>().Length, Resources.FindObjectsOfTypeAll<Texture>().Length,
            GC.CollectionCount(0) - baseCollection0, GC.CollectionCount(1) - baseCollection1, GC.CollectionCount(2) - baseCollection2,
            frameSamples > 0 && result.gcCounter != "unavailable" ? (gcSum / frameSamples).ToString() : "-1",
            result.gcCounter != "unavailable" ? gcMax.ToString() : "-1", gcFrames, frameSamples));
        csv.Flush(); gcSum = gcMax = frameSamples = gcFrames = 0; result.samples++;
        if (stage == "equivalent-nexus" && timer.Elapsed.TotalSeconds >= budget.soakWarmupSeconds)
        {
            result.checkpoints++;
            if (baseManaged < 0) { baseManaged = managed; baseNative = native; baseObjects = objects; }
            result.managedGrowthBytes = Math.Max(result.managedGrowthBytes, managed - baseManaged);
            result.nativeGrowthBytes = Math.Max(result.nativeGrowthBytes, native - baseNative);
            result.objectGrowth = Math.Max(result.objectGrowth, objects - baseObjects);
        }
        result.seconds = timer.Elapsed.TotalSeconds;
        File.WriteAllText(Path.Combine(folder, "progress.json"), JsonUtility.ToJson(result, true));
    }
    void Finish(string error)
    {
        timer.Stop(); result.seconds = timer.Elapsed.TotalSeconds; result.completeHour = result.seconds >= 3600;
        result.error = error;
        result.passed = error == null && result.completeHour && result.checkpoints >= 10 && result.renderedFrames >= 1000 &&
            result.managedGrowthBytes <= budget.soakMaxManagedGrowthBytes && result.nativeGrowthBytes <= budget.soakMaxNativeGrowthBytes && result.objectGrowth <= budget.soakMaxObjectGrowth;
        csv?.Dispose(); allocated.Dispose(); capture?.Dispose(); capture = null; Application.logMessageReceived -= OnLog;
        File.WriteAllText(Path.Combine(folder, "soak-result.json"), JsonUtility.ToJson(result, true));
        Application.Quit(result.passed ? 0 : 1);
    }
}
