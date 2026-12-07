using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEditor;

public static partial class V114PlayModeChecks
{
    static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
    static string Colliders(GameObject root) => string.Join("\n", root.GetComponentsInChildren<Collider>(true).Where(c => c.enabled)
        .Select(c => c.name + "/" + c.GetType().Name + "/" + c.transform.localPosition.ToString("F4") + "/" + c.transform.localScale.ToString("F4") + "/" + c.bounds.size.ToString("F4")).OrderBy(s => s));
    static IEnumerator RunArena(GachaUI ui)
    {
        Directory.CreateDirectory(Folder); V1002Capture.Folder = Folder;
        var save = GameSaveService.Current; GameAudioPreferences.Ensure(save);
        save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        save.heroes.Clear(); save.partyHeroIds.Clear(); foreach (var p in save.partyPresets) p.heroIds.Clear(); save.tacticsResearchLevel = 10;
        typeof(InventoryManager).GetField("heroes", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(ui.inventory, save.heroes);
        for (int i = 0; i < 5; i++)
        {
            var h = CharacterSliceStage.Sample(i % 2 != 0); h.instanceId = "v114-fixture-" + i;
            h.trust = h.morale = h.courage = h.masterApproval = 95; h.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(h); save.partyHeroIds.Add(h.instanceId);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Mission);
        yield return null; yield return null;
        var quality = GameQualityProfile.Current; V105DomainChecks.Quality(GameQualityTier.Medium);
        ui.Expedition.StartOrResume(); Check(ui.Expedition.Run != null && ui.Expedition.ArenaOpen, "Official arena entry failed " + ui.Expedition.LastMessage);
        ui.Expedition.AcceptBriefing(); ui.Expedition.enabled = false;
        var arena = ui.GetComponent<ExpeditionArenaView>();
        var briefing = ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/MissionBriefingPopup");
        if (briefing != null) briefing.gameObject.SetActive(false);
        var source = ui.Expedition.Run; var metrics = new StringBuilder("Actual GachaDemo pipeline; disposable visual fixtures; held simulation. No device or real-time FPS certification.\n");
        try
        {
            var fields = SessionState.GetInt(ArenaField, -1) < 0 ? new[] { BattlefieldType.Swamp, BattlefieldType.BurningVillage } : new[] { (BattlefieldType)SessionState.GetInt(ArenaField, -1) };
            bool highResolution = SessionState.GetBool(CaptureSize, false);
            foreach (var field in fields) foreach (bool openWorld in highResolution ? new[] { true } : new[] { false, true })
            {
                var run = JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(source)); run.battlefield = field; run.openWorld = openWorld;
                if (!openWorld)
                {
                    // Normalize only the disposable legacy fixture: open-world positions may be outside its 20x14 floor.
                    run.stageCenterX = run.stageCenterZ = run.extractionX = 0; run.extractionZ = -6;
                    for (int i = 0; i < run.heroes.Count; i++) { run.heroes[i].x = (i - 2) * .9f; run.heroes[i].z = -3; }
                    for (int i = 0; i < run.enemies.Count; i++) { run.enemies[i].x = (i % 5 - 2) * 1.3f; run.enemies[i].z = 3 + i / 5; }
                }
                if (openWorld) run.tacticalObstacles = new List<TacticalObstacleState> {
                    new TacticalObstacleState { kind = 1, x = -4, z = 5, width = 2, depth = 2, height = 3.5f, rotation = 15 },
                    new TacticalObstacleState { kind = 4, x = 5, z = 6, width = 4, depth = 3, height = 2, rotation = 0 } };
                for (int i = 0; i < run.heroes.Count && i < 5; i++) run.heroes[i].weapon = MeshyWeaponsSwampCityBuilder.Weapons[i];
                string json = JsonUtility.ToJson(run), campaign = JsonUtility.ToJson(save); int checksum = MissionReplayRules.Checksum(run);
                string signature = null; int nodes = -1, cameras = -1, registry = -1, repeat = 0;
                foreach (bool before in new[] { true, false, false })
                {
                    arena.Close(); yield return null; yield return null;
                    MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = before;
                    var watch = System.Diagnostics.Stopwatch.StartNew(); arena.Open(run, false); watch.Stop();
                    yield return null; yield return null;
                    var world = Field<GameObject>(arena, "world"); var props = world.GetComponentsInChildren<MeshySwampCityProp>(true);
                    if (before) { signature = Colliders(world); Check(props.Length == 0, "Previous view contains new prop"); }
                    else
                    {
                        Check(signature == Colliders(world), "Decoration changed colliders");
                        int expected = field == BattlefieldType.Swamp ? (openWorld ? 5 : 4) : 2;
                        Check(props.Length == expected, "New prop count " + field + "/" + openWorld + "=" + props.Length);
                        Check(props.All(p => p.GetComponentsInChildren<Collider>(true).Length == 0), "Prop collider leaked");
                        Check(arena.TacticalNavigationReady, "Navigation unavailable");
                        int count = world.GetComponentsInChildren<Transform>(true).Length;
                        Check(nodes < 0 || nodes == count, "Repeated opening grows hierarchy"); nodes = count;
                        if (openWorld) Check(world.GetComponentsInChildren<Transform>().Any(t => t.name == "ClimbablePlatform") && world.GetComponentsInChildren<Transform>().Any(t => t.name == "ClimbableRamp"), "Platform/ramp removed");
                    }
                    int activeCameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length;
                    Check(cameras < 0 || cameras == activeCameras, "Camera growth"); cameras = activeCameras;
                    int registered = GameRenderPipeline.RegisteredCameraCount;
                    Check(registry < 0 || registry == registered, "Camera registry growth"); registry = registered;
                    string label = field + (openWorld ? "-OpenWorld" : "-Legacy") + (before ? "-Before" : "-After-" + repeat++);
                    metrics.AppendLine(label + " open CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3") + "; props=" + props.Length + "; nodes=" + world.GetComponentsInChildren<Transform>(true).Length);
                    if (!highResolution) CaptureArena(ui, arena, run, label, 1920, 1080);
                    Check(json == JsonUtility.ToJson(run) && checksum == MissionReplayRules.Checksum(run), "Mission/replay changed");
                    Check(campaign == JsonUtility.ToJson(save), "Campaign/RNG changed");
                }
                var sizes = highResolution ? new[] { new Vector2Int(2560,1440), new Vector2Int(3840,2160) } : new[] { new Vector2Int(1280,720), new Vector2Int(1366,768), new Vector2Int(2520,1080), new Vector2Int(2556,1179), new Vector2Int(2360,1640) };
                if (openWorld) foreach (var size in sizes)
                { CaptureArena(ui, arena, run, field + "-After", size.x, size.y); GC.Collect(); yield return null; }
            }
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { MeshyWeaponsSwampCityPresentation.UsePreviousForComparison = false; arena.Close(); V105DomainChecks.Quality(quality); }
        yield return null; yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<MeshySwampCityProp>().Length == 0, "Prop survives closed arena");
    }
    static void CaptureArena(GachaUI ui, ExpeditionArenaView arena, MissionRun run, string label, int width, int height)
    {
        V1002Capture.Save(ui, label, width, height, () => {
            arena.RenderState(run, false);
            typeof(ExpeditionArenaView).GetMethod("RefreshArenaViewport", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(arena, null);
            Field<Camera>(arena, "arenaCamera").Render();
        });
    }
}
