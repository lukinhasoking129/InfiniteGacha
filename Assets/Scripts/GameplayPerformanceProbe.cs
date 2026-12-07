using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using UnityEngine;

/// Opt-in isolated executable benchmark. Never reachable from a real campaign.
public sealed class GameplayPerformanceProbe : MonoBehaviour
{
    [Serializable] public sealed class Report
    {
        public string version, mode, environment, cpu, gpu, resolution, dateUtc, quality;
        public string note = "Full game simulation + explicit OFFSCREEN world RT and 1920x1080 UI composite, uncapped. NOT presented/vsync FPS. World targets use the current bounded quality policy. -1 means unavailable. Stress fixture HP/objective extended, not campaign balance. Floor 10 armies are abstract counts, not 3740 GameObjects.";
        public string error;
        public List<GameplayPerformanceResult> scenarios = new List<GameplayPerformanceResult>();
        public int returnCycles, refreshedBuildings, unchangedRefreshes, currentSaveFormat;
        public string internalTargets;
    }
    public static bool Finished { get; private set; }
    public static bool Passed { get; private set; }
    Report report;
    GachaUI ui;
    string folder;
    GameplayOffscreenCapture capture;
    readonly HeroWeapon[] weapons = { HeroWeapon.LongSword, HeroWeapon.Bow, HeroWeapon.Crossbow,
        HeroWeapon.Spear, HeroWeapon.Axe, HeroWeapon.Staff };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        if (GameSaveService.IsValidationSession && HasArg("-v0452-performance"))
            new GameObject("IsolatedPerformanceProbe").AddComponent<GameplayPerformanceProbe>();
    }
    static bool HasArg(string name) => Array.IndexOf(Environment.GetCommandLineArgs(), name) >= 0;
    IEnumerator Start()
    {
        Finished = Passed = false;
        folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "Docs", GachaUI.UiVersion));
        if (Application.isMobilePlatform)
            folder = Path.Combine(Application.persistentDataPath, "Benchmarks", GachaUI.UiVersion);
#if UNITY_EDITOR
        folder = Path.GetFullPath("Docs/" + GachaUI.UiVersion);
#endif
        string[] args = Environment.GetCommandLineArgs(); int at = Array.IndexOf(args, "-performanceOutput");
        if (at >= 0 && at + 1 < args.Length) folder = Path.GetFullPath(args[at + 1]);
        Directory.CreateDirectory(folder);
        report = new Report { version = GachaUI.UiVersion, mode = PresentationPerformance.Enabled ? "optimized" : "reference",
            environment = Application.isEditor ? "Editor" : Application.platform + " player", cpu = SystemInfo.processorType,
            gpu = SystemInfo.graphicsDeviceName, dateUtc = DateTime.UtcNow.ToString("O"), currentSaveFormat = GameSaveData.LatestVersion };
        Application.runInBackground = true; QualitySettings.SetQualityLevel(2, true);
        report.quality = QualitySettings.names[QualitySettings.GetQualityLevel()];
        QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
        yield return null;
        ui = FindObjectOfType<GachaUI>();
        if (ui == null) { Complete("GachaUI missing"); yield break; }
        IEnumerator work = Run();
        // Flatten nested enumerators so all failures reach the report and exit code.
        var stack = new Stack<IEnumerator>(); stack.Push(work);
        while (stack.Count > 0)
        {
            object next = null; bool more = false; string error = null;
            try { more = stack.Peek().MoveNext(); if (more) next = stack.Peek().Current; }
            catch (Exception e) { error = e.ToString(); }
            if (error != null) { Complete(error); yield break; }
            if (!more) { stack.Pop(); continue; }
            if (next is IEnumerator nested) stack.Push(nested); else yield return next;
        }
        Complete(null);
    }
    IEnumerator Run()
    {
        PerformanceRuntimeChecks.CheckBatch(); yield return null;
        var save = GameSaveService.Current;
        save.heroes.Clear(); save.partyHeroIds.Clear(); save.activeMission = null; save.missionInProgress = false;
        save.tutorialCompleted = true; save.testMode = true; save.combatControlMode = CombatControlMode.Automatic;
        save.ftue = null; save.story = null;
        save.randomState = 452001; save.worldSeed = 452001;
        save.worldProfileVersion = 0; WorldGenerationRules.UpgradeSave(save);
        save.worldDifficulty = WorldDifficulty.Standard; save.worldEnemyArchetype = WorldEnemyArchetype.Goblins;
        save.towerFloorRecords.Clear(); save.combatCameraMode = CombatCameraMode.Isometric;
        save.nexusCameraYaw = 0; save.nexusCameraX = save.nexusCameraZ = 0; save.nexusCameraZoom = 16.5f;
        int residentTarget = PresentationPerformance.StressBenchmark ? 48 : 12;
        for (int i = 0; i < residentTarget; i++)
        {
            var hero = CharacterSliceStage.Sample(i % 2 == 1);
            hero.instanceId = "performance-hero-" + i; hero.displayName = "Validação " + (i + 1);
            hero.visualSeed += i * 103; hero.raceVersion = WorldGenerationRules.CurrentProfileVersion;
            hero.trust = hero.morale = hero.courage = hero.teamwork = 95;
            hero.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(hero); if (i < (PresentationPerformance.StressBenchmark ? 10 : 5)) save.partyHeroIds.Add(hero.instanceId);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged();
        ui.NavigationUI.Show(NexusPage.Nexus); yield return new WaitForSecondsRealtime(4);
        capture = new GameplayOffscreenCapture(ui.gemsText.GetComponentInParent<Canvas>());
        report.resolution = Screen.width + "x" + Screen.height;
        var world = FindObjectOfType<NexusWorldView>();
        if (world.ResidentCount != residentTarget) throw new InvalidOperationException("Unexpected Nexus resident count: " + world.ResidentCount);
        int revision = world.BuildingPresentationRevision;
        for (int i = 0; i < 20; i++) { world.RefreshBase(save, save.heroes); yield return null; }
        report.unchangedRefreshes = 20; report.refreshedBuildings = world.BuildingPresentationRevision - revision;
        if (PresentationPerformance.Enabled && report.refreshedBuildings != 0)
            throw new InvalidOperationException("Unchanged Nexus refresh rebuilt buildings.");
        yield return Measure("nexus-" + residentTarget, HasArg("-performanceQuick") ? 12 : 25, false);
        int cycles = PresentationPerformance.StressBenchmark ? 2 : 3;
        for (int cycle = 0; cycle < cycles; cycle++)
        {
            bool largeMission = PresentationPerformance.StressBenchmark && cycle == 1;
            int count = PresentationPerformance.StressBenchmark ? 10 : cycle == 0 ? 2 : 10;
            var party = save.heroes.GetRange(0, count);
            var run = MissionSimulation.Create(party, 452001, largeMission ? 10 : 2, save);
            run.openWorld = true; run.briefingAcknowledged = true;
            if (!largeMission)
            {
                run.objectiveInitialized = true; run.objectiveType = MissionObjectiveType.Survival;
                run.objectiveTarget = 100000; run.objectiveStageCount = 1; run.reinforcementsRemaining = 0;
            }
            run.weather = MissionWeather.Clear; run.timeOfDay = MissionTimeOfDay.Day;
            int enemyTarget = largeMission ? 12 : PresentationPerformance.StressBenchmark ? 30 : cycle == 0 ? 4 : 20;
            while (run.enemies.Count < enemyTarget)
            {
                var extra = JsonUtility.FromJson<CombatUnit>(JsonUtility.ToJson(run.enemies[0]));
                extra.id = "performance-enemy-" + run.enemies.Count;
                extra.x += (run.enemies.Count % 5 - 2) * 1.2f; extra.z += run.enemies.Count / 5;
                run.enemies.Add(extra);
            }
            foreach (var unit in run.heroes) unit.hp = unit.maxHp = 1000000;
            run.heroes[0].usingRustyWeapon = false; run.heroes[0].weapon = HeroWeapon.LongSword;
            foreach (var unit in run.enemies) unit.hp = unit.maxHp = 1000000;
            save.activeMission = run; save.missionInProgress = true;
            ui.NavigationUI.Show(NexusPage.Mission); ui.Expedition.StartOrResume(); ui.Expedition.AcceptBriefing();
            yield return new WaitForSecondsRealtime(4);
            if (!ui.Expedition.ArenaOpen) throw new InvalidOperationException("Arena did not open.");
            var targets = Resources.FindObjectsOfTypeAll<RenderTexture>();
            report.internalTargets = "";
            foreach (var rt in targets) if (rt.IsCreated()) report.internalTargets += rt.name + ":" + rt.width + "x" + rt.height + "; ";
            string name = largeMission ? "floor-10-valemural-500-vs-3240-abstract" :
                PresentationPerformance.StressBenchmark ? "combat-10-vs-30" :
                cycle == 0 ? "combat-2-vs-4" : "combat-10-vs-20-cycle-" + cycle;
            float duration = HasArg("-performanceThermal") && PresentationPerformance.StressBenchmark && !largeMission ?
                1200 : HasArg("-performanceQuick") ? 12 : largeMission ? 30 : cycle == 0 ? 35 : 100;
            yield return Measure(name, duration, true);
            save.testMode = true; ui.Expedition.Retreat(); ui.Expedition.ReturnToNexus();
            // The mandatory return receipt now blocks world simulation. A fixture
            // must acknowledge it through the same button as the player, not
            // clear receipts or bypass the runtime input/simulation shield.
            for (int pending = 0; ui.Expedition.ReturnSummaryView?.Visible == true; pending++)
            {
                if (pending >= 16) throw new InvalidOperationException("Return receipt did not close in the isolated probe.");
                var button = Array.Find(ui.Expedition.ReturnSummaryView.GetComponentsInChildren<UnityEngine.UI.Button>(),
                    entry => entry.name == "ContinueMissionReturn");
                if (button == null || !button.interactable) throw new InvalidOperationException("Return receipt has no usable Continue action.");
                button.onClick.Invoke();
                yield return null;
            }
            yield return new WaitForSecondsRealtime(2);
            if (ui.Expedition.ArenaOpen) throw new InvalidOperationException("Arena did not close.");
            report.returnCycles++;
        }
        yield return Measure("nexus-after-missions", HasArg("-performanceQuick") ? 10 : 15, false);
        // Card reveal + portrait composition workload. This build currently has
        // no animated summon particles; the label deliberately says cards.
        save.heroes.Clear(); save.partyHeroIds.Clear(); save.gold = 1000000;
        ui.currency.RefreshFromSave();
        ui.inventory.NotifyProgressChanged();
        if (NexusEconomyRules.HeroSlotsAvailable(save) < 10)
            throw new InvalidOperationException("Benchmark needs ten empty housing slots for summon cards.");
        ui.NavigationUI.Show(NexusPage.Altar);
        ui.PullFromSelection(10,SummonTier.Standard);
        yield return new WaitForSecondsRealtime(2);
        if (ui.Ceremony == null || !ui.Ceremony.Busy || ui.Ceremony.ResultCount != 10)
            throw new InvalidOperationException("Ten-card summon reveal did not populate the UI.");
        ui.Ceremony.SkipAll(); // Existing explicit presentation action; never summons again.
        yield return null;
        if(!ui.Ceremony.Summary) throw new InvalidOperationException("Current summon summary did not open.");
        yield return Measure("summon-ten-results-cards", HasArg("-performanceQuick") ? 10 : 25, false);
    }
    IEnumerator Measure(string name, float seconds, bool combat)
    {
        var save = GameSaveService.Current;
        capture.RefreshCameras();
        for (int i = 0; i < 12; i++) { capture.Render(); yield return null; }
        float simulationStart = combat ? ui.Expedition.Run.elapsed : 0;
        using (var metrics = new GameplayPerformanceMetrics(name))
        {
            int changes = 0; float end = Time.realtimeSinceStartup + seconds, nextChange = Time.realtimeSinceStartup + 5;
            while (Time.realtimeSinceStartup < end)
            {
                yield return null;
                if (combat && ui.Expedition.SimulationPaused) ui.Expedition.TogglePause();
                if (Time.realtimeSinceStartup >= nextChange)
                {
                    var weapon = weapons[changes % weapons.Length];
                    save.heroes[0].weapon = weapon;
                    if (combat)
                    {
                        var unit = ui.Expedition.Run.heroes[0]; unit.weapon = weapon;
                        unit.usingRustyWeapon = unit.weaponBroken = unit.fightingUnarmed = false;
                        unit.weaponDurability = unit.weaponMaxDurability = 100000;
                    }
                    changes++; nextChange += 5;
                }
                metrics.Sample();
                capture.Render();
            }
            var measurement = metrics.Finish(changes, combat ? ui.Expedition.Run.elapsed - simulationStart : 0);
            report.scenarios.Add(measurement);
            if (measurement.meanDraws == 0) throw new InvalidOperationException("Zero draw calls: render benchmark invalid.");
        }
        if (combat && ui.Expedition.Run.elapsed - simulationStart < seconds * .5f)
            throw new InvalidOperationException("Benchmark measured a stopped simulation.");
        capture.Capture(Path.Combine(folder, report.environment.Replace(" ", "-") + "-" + report.mode + "-" + name + ".png"));
        Debug.Log("V0452_SCENARIO " + name);
    }
    void Complete(string error)
    {
        if (capture != null) { capture.Dispose(); capture = null; }
        report.error = error; Passed = error == null; Finished = true;
        File.WriteAllText(Path.Combine(folder, report.environment.Replace(" ", "-") + "-" + report.mode + ".json"), JsonUtility.ToJson(report, true));
        var csv = new StringBuilder("scenario,frames,medianMs,p95Ms,p99Ms,meanCpuMs,cpuSource,meanGpuMs,gpuSource,meanDraws,meanSetPass,meanGcBytes,gcSource,peakGcBytes,memoryBefore,memoryAfter,objectsBefore,objectsAfter,simulationSeconds\n");
        foreach (GameplayPerformanceResult item in report.scenarios)
        {
            csv.Append(item.scenario).Append(',').Append(item.frames).Append(',')
                .Append(item.medianMs.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(item.p95Ms.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(item.p99Ms.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(item.meanCpuMs.ToString(CultureInfo.InvariantCulture)).Append(',').Append(item.cpuSource).Append(',')
                .Append(item.meanGpuMs.ToString(CultureInfo.InvariantCulture)).Append(',').Append(item.gpuSource).Append(',')
                .Append(item.meanDraws.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(item.meanSetPass.ToString(CultureInfo.InvariantCulture)).Append(',')
                .Append(item.meanGcBytes.ToString(CultureInfo.InvariantCulture)).Append(',').Append(item.gcSource).Append(',')
                .Append(item.peakGcBytes).Append(',')
                .Append(item.memoryBefore).Append(',').Append(item.memoryAfter).Append(',')
                .Append(item.objectsBefore).Append(',').Append(item.objectsAfter).Append(',')
                .Append(item.simulationSeconds.ToString(CultureInfo.InvariantCulture)).Append('\n');
        }
        File.WriteAllText(Path.Combine(folder, report.environment.Replace(" ", "-") + "-" + report.mode + ".csv"), csv.ToString());
        Debug.Log("V0452_PERFORMANCE_" + (Passed ? "PASS " : "FAIL ") + (error ?? folder));
        if (!Application.isEditor) Application.Quit(Passed ? 0 : 1);
    }
}
