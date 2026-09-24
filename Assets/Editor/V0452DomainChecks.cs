using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V0452DomainChecks
{
    public static void RunBatch()
    {
        var report = new StringBuilder(); int failed = 0;
        foreach (Type suite in new[] { typeof(GachaDomainChecks), typeof(V032DomainChecks), typeof(V033DomainChecks),
            typeof(V034DomainChecks), typeof(V035DomainChecks), typeof(V036DomainChecks), typeof(V037DomainChecks),
            typeof(V038DomainChecks), typeof(V039DomainChecks) })
        {
            try
            {
                var method = suite.GetMethod("RunAll", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                object count = method.Invoke(null, null);
                report.AppendLine(suite.Name + ": PASS " + count);
            }
            catch (Exception e) { failed++; report.AppendLine(suite.Name + ": FAIL " + (e.InnerException ?? e)); }
        }
        try { CheckPresentation(); report.AppendLine("V0452: PASS presentation purity, distance budget, immediate events, previous save migration"); }
        catch (Exception e) { failed++; report.AppendLine("V0452: FAIL " + e); }
        string evidence = "Docs/" + GachaUI.UiVersion;
        Directory.CreateDirectory(evidence); File.WriteAllText(Path.Combine(evidence, "domain-checks.txt"), report.ToString());
        Debug.Log(report.ToString()); EditorApplication.Exit(failed == 0 ? 0 : 1);
    }
    static void CheckPresentation()
    {
        Require(GameSaveService.IsValidationSession, "Isolated session required");
        var cameraObject = new GameObject("BudgetTestCamera"); var root = new GameObject("BudgetTestHero");
        try
        {
            var camera = cameraObject.AddComponent<Camera>(); camera.orthographic = true; camera.orthographicSize = 30;
            root.transform.position = new Vector3(0, 0, 10);
            var unit = new CombatUnit { hp = 80, weapon = HeroWeapon.LongSword, x = 4, z = 8 };
            string before = JsonUtility.ToJson(unit); int rng = GameSaveService.Current.randomState;
            var budget = new CharacterPresentationBudget(camera, root.transform, null);
            Require(budget.ShouldSample(unit, 1), "First sample");
            Require(!budget.ShouldSample(unit, 1.001f), "Small distant actor should not sample every frame");
            Require(JsonUtility.ToJson(unit) == before && GameSaveService.Current.randomState == rng, "Presentation mutated simulation");
            unit.hp = 0; Require(budget.ShouldSample(unit, 1.002f), "Death must bypass budget");
            unit.weapon = HeroWeapon.Bow; Require(budget.ShouldSample(unit, 1.003f), "Gear must bypass budget");
            unit.attackEffect = 1; Require(budget.ShouldSample(unit, 1.004f), "Attack must bypass budget");
        }
        finally { UnityEngine.Object.DestroyImmediate(root); UnityEngine.Object.DestroyImmediate(cameraObject); }
        // Read-only migration against the pre-existing player save; no Load/Save calls.
        string path = GameSaveService.SavePath;
        if (!File.Exists(path)) throw new InvalidOperationException("Previous save fixture missing: " + path);
        string original = File.ReadAllText(path); var old = JsonUtility.FromJson<GameSaveData>(original);
        int gems = old.gems, gold = old.gold, heroes = old.heroes.Count, items = old.equipmentInventory.Count;
        string replays = JsonUtility.ToJson(new ReplayWrapper { replays = old.missionReplays });
        string progression = JsonUtility.ToJson(new ProgressWrapper { parties = old.partyPresets,
            activeParty = old.partyHeroIds, floors = old.towerFloorRecords, highestFloor = old.highestTowerFloor });
        string roster = JsonUtility.ToJson(new RosterWrapper { heroes = old.heroes, equipment = old.equipmentInventory });
        old.Upgrade();
        Require(gems == old.gems && gold == old.gold && heroes == old.heroes.Count && items == old.equipmentInventory.Count,
            "Migration changed existing economy/roster/items");
        Require(replays == JsonUtility.ToJson(new ReplayWrapper { replays = old.missionReplays }), "Migration changed archived replays");
        Require(progression == JsonUtility.ToJson(new ProgressWrapper { parties = old.partyPresets,
            activeParty = old.partyHeroIds, floors = old.towerFloorRecords, highestFloor = old.highestTowerFloor }), "Migration changed teams/tower");
        Require(roster == JsonUtility.ToJson(new RosterWrapper { heroes = old.heroes, equipment = old.equipmentInventory }), "Migration changed hero/equipment data");
        Require(original == File.ReadAllText(path), "Real save was modified");
    }
    [Serializable] sealed class ReplayWrapper { public System.Collections.Generic.List<MissionReplayRecord> replays; }
    [Serializable] sealed class ProgressWrapper
    {
        public System.Collections.Generic.List<PartyPresetState> parties;
        public System.Collections.Generic.List<string> activeParty;
        public System.Collections.Generic.List<TowerFloorRecord> floors;
        public int highestFloor;
    }
    [Serializable] sealed class RosterWrapper
    {
        public System.Collections.Generic.List<HeroInstance> heroes;
        public System.Collections.Generic.List<EquipmentInstance> equipment;
    }
    static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    public static void PolishWithoutRegeneration()
    {
        try
        {
            typeof(ModularPolishChecks).GetMethod("Run", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { true });
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e.InnerException ?? e); EditorApplication.Exit(1); }
    }
}
