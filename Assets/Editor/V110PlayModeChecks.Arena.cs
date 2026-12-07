using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

public static partial class V110PlayModeChecks
{
    static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
    static string ColliderSignature(GameObject root) => string.Join("\n", root.GetComponentsInChildren<Collider>(true)
        .Where(c => c.enabled).Select(c => c.name + "/" + c.GetType().Name + "/" + c.transform.localPosition.ToString("F4") + "/" +
            c.transform.localRotation.eulerAngles.ToString("F4") + "/" + c.transform.localScale.ToString("F4") + "/" + c.bounds.size.ToString("F4")).OrderBy(s => s));
    static IEnumerator RunArena(GachaUI ui)
    {
        Directory.CreateDirectory(Folder); V1002Capture.Folder = Folder;
        var save = GameSaveService.Current; save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        save.heroes.Clear(); save.partyHeroIds.Clear(); foreach (var p in save.partyPresets) p.heroIds.Clear(); save.tacticsResearchLevel = 10;
        typeof(InventoryManager).GetField("heroes", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(ui.inventory, save.heroes);
        for (int i = 0; i < 5; i++)
        {
            var h = CharacterSliceStage.Sample(i % 2 != 0); h.instanceId = "v110-isolated-" + i;
            h.trust = h.morale = h.courage = h.masterApproval = 95; h.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(h); save.partyHeroIds.Add(h.instanceId);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Mission);
        yield return null; yield return null;
        var tier = GameQualityProfile.Current; V105DomainChecks.Quality(GameQualityTier.Medium);
        ui.Expedition.StartOrResume(); Check(ui.Expedition.Run != null && ui.Expedition.ArenaOpen, "Official mission entry failed " + ui.Expedition.LastMessage);
        ui.Expedition.AcceptBriefing(); ui.Expedition.enabled = false;
        var arena = ui.GetComponent<ExpeditionArenaView>();
        var briefing = ui.gemsText.GetComponentInParent<Canvas>().rootCanvas.transform.Find("ExpeditionScreen/MissionBriefingPopup");
        if (briefing != null) briefing.gameObject.SetActive(false);
        var source = ui.Expedition.Run;
        var metrics = new StringBuilder("Existing GachaDemo/arena pipeline, Medium Windows Editor. Isolated visual Ruins clones; simulation held after briefing. Not a new dungeon or arena FPS benchmark.\n");
        metrics.AppendLine(SystemInfo.processorType + " / " + SystemInfo.graphicsDeviceName);
        try
        {
            foreach (bool openWorld in new[] { false, true })
            {
                var fixture = JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(source)); fixture.battlefield = BattlefieldType.Ruins; fixture.openWorld = openWorld;
                if (openWorld) fixture.tacticalObstacles = new List<TacticalObstacleState> {
                    new TacticalObstacleState { kind = 2, x = -4, z = 5, width = 3, depth = 1.5f, height = 3, rotation = 15 },
                    new TacticalObstacleState { kind = 4, x = 5, z = 6, width = 4, depth = 3, height = 2, rotation = 0 } };
                for (int i = 0; i < Mathf.Min(3, fixture.heroes.Count); i++) fixture.heroes[i].weapon = MeshyEquipmentRuinsBuilder.Weapons[i];
                string before = JsonUtility.ToJson(fixture), saveBefore = JsonUtility.ToJson(save);
                int checksum = MissionReplayRules.Checksum(fixture); string colliders = null;
                int cameras = -1, registry = -1, nodes = -1, repeat = 0;
                foreach (bool baseline in new[] { true, false, false })
                {
                    arena.Close(); yield return null; yield return null;
                    MeshyEquipmentRuinsPresentation.UsePreviousForComparison = baseline;
                    var watch = System.Diagnostics.Stopwatch.StartNew(); arena.Open(fixture, false); watch.Stop();
                    yield return null; yield return null;
                    var world = Field<GameObject>(arena, "world"); var props = world.GetComponentsInChildren<MeshyRuinsPillar>(true);
                    if (baseline) { colliders = ColliderSignature(world); Check(props.Length == 0, "Previous rendering contains new pillar"); }
                    else
                    {
                        Check(colliders == ColliderSignature(world), "Pillar changes logical obstacle geometry");
                        Check(props.Length == (openWorld ? 4 : 5), "Missing new columns/outskirts " + openWorld);
                        Check(props.All(p => p.GetComponentsInChildren<Collider>(true).Length == 0), "Decorative pillar has collider");
                        Check(arena.TacticalNavigationReady, "Navigation pipeline lost");
                        if (openWorld)
                        {
                            Check(world.GetComponentsInChildren<Transform>().Count(t => t.name == "RuinLintel") == 1, "Existing arch lintel replaced");
                            Check(world.GetComponentsInChildren<Transform>().Any(t => t.name == "ClimbablePlatform") && world.GetComponentsInChildren<Transform>().Any(t => t.name == "ClimbableRamp"), "Platform/ramp changed");
                        }
                        int currentNodes = world.GetComponentsInChildren<Transform>(true).Length;
                        Check(nodes < 0 || nodes == currentNodes, "Repeated arena opening grows hierarchy"); nodes = currentNodes;
                    }
                    int currentCameras = UnityEngine.Object.FindObjectsOfType<Camera>().Length, currentRegistry = GameRenderPipeline.RegisteredCameraCount;
                    Check(cameras < 0 || cameras == currentCameras, "Repeated arena camera growth"); cameras = currentCameras;
                    Check(registry < 0 || registry == currentRegistry, "Repeated arena registry growth"); registry = currentRegistry;
                    metrics.AppendLine((openWorld ? "OpenWorld" : "Legacy") + "/" + (baseline ? "Before" : "After") + " Open CPU ms=" + watch.Elapsed.TotalMilliseconds.ToString("F3") + "; nodes=" + world.GetComponentsInChildren<Transform>(true).Length + "; pillars=" + props.Length + "; colliders=" + world.GetComponentsInChildren<Collider>(true).Length);
                    CaptureArena(ui, arena, fixture, (openWorld ? "Ruins-OpenWorld" : "Ruins-Legacy") + (baseline ? "-Before" : repeat++ == 0 ? "-After" : "-After-Repeat"), 1920, 1080);
                    Check(before == JsonUtility.ToJson(fixture) && checksum == MissionReplayRules.Checksum(fixture), "Arena presentation changes mission/replay");
                    Check(saveBefore == JsonUtility.ToJson(save), "Arena presentation changes campaign/RNG");
                }
                if (openWorld)
                    foreach (var size in new[] { new Vector2Int(1280,720), new Vector2Int(1366,768), new Vector2Int(2560,1440), new Vector2Int(3840,2160), new Vector2Int(2520,1080), new Vector2Int(2556,1179), new Vector2Int(2360,1640) })
                    { CaptureArena(ui, arena, fixture, "Ruins-OpenWorld-After", size.x, size.y); GC.Collect(); yield return null; }
            }
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { MeshyEquipmentRuinsPresentation.UsePreviousForComparison = false; arena.Close(); V105DomainChecks.Quality(tier); }
        yield return null; yield return null;
        Check(UnityEngine.Object.FindObjectsOfType<MeshyRuinsPillar>().Length == 0, "Pillar survives closed arena");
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
