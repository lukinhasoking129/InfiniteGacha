using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

public static partial class V113PlayModeChecks
{
    static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
    static IEnumerator RunArena(GachaUI ui)
    {
        Directory.CreateDirectory(Folder); Directory.CreateDirectory(Folder + "/Frames"); V1002Capture.Folder = Folder;
        var save = GameSaveService.Current; save.tutorialCompleted = true; save.ftue = null; save.story = null; save.activeMission = null;
        save.heroes.Clear(); save.partyHeroIds.Clear(); foreach (var team in save.partyPresets) team.heroIds.Clear(); save.tacticsResearchLevel = 10;
        typeof(InventoryManager).GetField("heroes", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(ui.inventory, save.heroes);
        for (int i = 0; i < 3; i++)
        {
            var hero = CharacterSliceStage.Sample(i % 2 != 0); hero.instanceId = "v113-isolated-" + i;
            hero.trust = hero.morale = hero.courage = hero.masterApproval = 95; hero.temperament = HeroTemperament.Disciplined;
            save.heroes.Add(hero); save.partyHeroIds.Add(hero.instanceId);
        }
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged(); ui.NavigationUI.Show(NexusPage.Mission);
        yield return null; yield return null;
        var quality = GameQualityProfile.Current; V105DomainChecks.Quality(GameQualityTier.Medium);
        ui.Expedition.StartOrResume(); Check(ui.Expedition.Run != null && ui.Expedition.ArenaOpen, "Official mission entry failed: " + ui.Expedition.LastMessage);
        ui.Expedition.AcceptBriefing(); ui.Expedition.enabled = false;
        var arena = ui.GetComponent<ExpeditionArenaView>(); var fx = CombatPresentationController.Instance;
        var fixture = JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(ui.Expedition.Run));
        fixture.briefingAcknowledged = true; fixture.isTutorial = fixture.isTutorialFirstFloor = false;
        foreach (var enemy in fixture.enemies)
        {
            enemy.enemyArchetype = WorldEnemyArchetype.Goblins; enemy.enemyVariant = EnemyVariant.Standard;
            enemy.mounted = enemy.fightingUnarmed = enemy.weaponBroken = false; enemy.weapon = HeroWeapon.Sword;
            enemy.hp = enemy.maxHp = 65; enemy.attack = 4; enemy.range = 1.6f;
        }
        foreach (var hero in fixture.heroes) { hero.hp = hero.maxHp = 250; hero.attack = 5; }
        var baseline = JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(fixture));
        // The isolated store is opened after the scene's audio manager initialized.
        // Initialize its new fixture preferences before measuring presentation purity.
        GameAudioPreferences.Ensure(save);
        string saveBefore = JsonUtility.ToJson(save); int rngBefore = save.randomState;
        File.WriteAllText(Folder + "/campaign-before-open.json", saveBefore);
        var metrics = new StringBuilder("GachaDemo official arena pipeline, isolated combat clone with goblin/Sword visual fixtures. Not a personal campaign or organic spawn probability test.\n");
        try
        {
            arena.Close(); yield return null; arena.Open(fixture, false);
            if (fx != null) fx.enabled = false; // Fixed presentation capture clock; no autonomous wall-clock effects.
            yield return null; yield return null;
            string stableSave = JsonUtility.ToJson(save);
            File.WriteAllText(Folder + "/campaign-after-open.json", stableSave);
            Check(save.randomState == rngBefore, "Arena opening changes campaign RNG");
            var world = Field<GameObject>(arena, "world"); var camera = Field<Camera>(arena, "arenaCamera");
            var views = world.GetComponentsInChildren<MeshyCreatureView>(true).Where(v => v.Kind == MeshyCreatureKind.Goblin).ToArray();
            Check(views.Length > 0, "No goblin actors in official arena");
            var observed = new System.Collections.Generic.HashSet<string>(); float accumulator = 0;
            int nodes = world.GetComponentsInChildren<Transform>(true).Length;
            for (int f = 0; f < 216; f++)
            {
                accumulator += 1f / 24;
                while (accumulator >= .05f)
                {
                    MissionSimulation.Step(fixture, .05f, 0, 0, false, false, true);
                    MissionSimulation.Step(baseline, .05f, 0, 0, false, false, true); accumulator -= .05f;
                }
                fx?.TimeSource.Advance(1f / 24, false);
                string before = JsonUtility.ToJson(fixture); arena.RenderState(fixture, false);
                Check(before == JsonUtility.ToJson(fixture), "Arena rendering mutates run");
                Check(MissionReplayRules.Checksum(fixture) == MissionReplayRules.Checksum(baseline), "Presentation changes deterministic simulation result");
                foreach (var view in views) if (view != null) { observed.Add(view.CurrentMotion); Check(view.UsesApprovedAnimation, "Arena falls back for approved goblin"); }
                Capture(camera, "Frames/" + f.ToString("00000"), jpeg: true);
                if (f == 24 || f == 100 || f == 200)
                    V1002Capture.Save(ui, "Goblin-Arena-" + f, 1920, 1080, () => camera.Render());
                var next = Frame(); while (next.MoveNext()) yield return null;
            }
            metrics.AppendLine("Observed states=" + string.Join(",", observed.OrderBy(x => x)));
            metrics.AppendLine("Initial nodes=" + nodes + "; final nodes=" + world.GetComponentsInChildren<Transform>(true).Length + "; goblins=" + views.Length);
            metrics.AppendLine("Fixed simulation step=.05s; capture presentation delta=1/24s; frames=216; not real-time FPS.");
            Check(observed.Contains("SwordSlash"), "No attack observed in official arena");
            File.WriteAllText(Folder + "/campaign-after-capture.json", JsonUtility.ToJson(save));
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
            Check(stableSave == JsonUtility.ToJson(save) && save.randomState == rngBefore, "Arena capture changes campaign/RNG");
            File.WriteAllText(Folder + "/metrics.txt", metrics.ToString());
        }
        finally { arena.Close(); V105DomainChecks.Quality(quality); }
    }
}
