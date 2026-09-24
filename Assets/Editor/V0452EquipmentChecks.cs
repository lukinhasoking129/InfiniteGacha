using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V0452EquipmentChecks
{
    const string Key = "V0452.Equipment.Active";
    static bool started; static double deadline;
    static V0452EquipmentChecks() { if (SessionState.GetBool(Key, false)) Subscribe(); }
    public static void RunBatch()
    {
        if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated session required");
        SessionState.SetBool(Key, true); EditorSceneManager.OpenScene("Assets/Scenes/GachaDemo.unity");
        Subscribe(); EditorApplication.EnterPlaymode();
    }
    static void Subscribe() { deadline = EditorApplication.timeSinceStartup + 150; EditorApplication.update -= Tick; EditorApplication.update += Tick; }
    static void Tick()
    {
        if (EditorApplication.timeSinceStartup > deadline) { Finish("Timeout"); return; }
        if (!EditorApplication.isPlaying || started) return;
        var ui = UnityEngine.Object.FindObjectOfType<GachaUI>();
        if (ui == null || ui.Expedition == null || ui.StartupUI == null) return;
        started = true; ui.StartCoroutine(Safe(Check(ui)));
    }
    static IEnumerator Safe(IEnumerator work)
    {
        while (true)
        {
            bool more = false; object next = null; string error = null;
            try { more = work.MoveNext(); if (more) next = work.Current; }
            catch (Exception e) { error = e.ToString(); }
            if (error != null) { Finish(error); yield break; }
            if (!more) { Finish(null); yield break; }
            yield return next;
        }
    }
    static IEnumerator Check(GachaUI ui)
    {
        var save = GameSaveService.Current;
        var hero = CharacterSliceStage.Sample(true); hero.instanceId = "equipment-stability-hero";
        save.heroes.Clear(); save.heroes.Add(hero); save.partyHeroIds.Clear(); save.partyHeroIds.Add(hero.instanceId);
        save.activeMission = null; save.missionInProgress = false; save.tutorialCompleted = true; save.testMode = true;
        ui.StartupUI.DismissForAutomatedTest(); ui.inventory.NotifyProgressChanged();
        var run = MissionSimulation.Create(save.heroes, 452909, 2, save);
        run.briefingAcknowledged = false; run.knownInformation = "Teste de equipamentos";
        save.activeMission = run; save.missionInProgress = true;
        ui.Expedition.StartOrResume(); yield return new WaitForSecondsRealtime(.3f);
        Require(ui.Expedition.SimulationPaused, "Fixture must be paused; no wear/damage during the visual test");
        GameObject actor = GameObject.Find(hero.instanceId);
        Require(actor != null, "Arena hero exists");
        var first = actor.GetComponentInChildren<ModularCharacterView>();
        Require(first != null, "Modular hero exists"); int id = first.gameObject.GetInstanceID();
        HeroWeapon[] weapons = { HeroWeapon.LongSword, HeroWeapon.Bow, HeroWeapon.Crossbow, HeroWeapon.Staff, HeroWeapon.Axe, HeroWeapon.Spear };
        for (int i = 0; i < 60; i++)
        {
            var unit = run.heroes[0]; unit.weapon = weapons[i % weapons.Length]; unit.offHandWeapon = HeroWeapon.None;
            unit.usingRustyWeapon = unit.weaponBroken = unit.fightingUnarmed = false;
            unit.armor = i % 2 == 0 ? HeroArmor.Plate : HeroArmor.None;
            yield return new WaitForSecondsRealtime(.25f);
            var current = actor.GetComponentInChildren<ModularCharacterView>();
            Require(current != null && current.VisibleWeapon == unit.weapon, "Actual visible weapon mismatch at swap " + i);
            Require(current.gameObject.GetInstanceID() == id, "Equipment change recreated the modular body");
        }
        ui.Expedition.Retreat(); ui.Expedition.ReturnToNexus(); yield return null; yield return null;
        Require(!ui.Expedition.ArenaOpen, "Returned to Nexus after 60 verified equipment changes");
        var world = UnityEngine.Object.FindObjectOfType<NexusWorldView>();
        Require(world != null && save.nexusBuildings.Count > 0, "Nexus cache fixture exists");
        var building = save.nexusBuildings[0];
        int level = building.level, x = building.gridX, rotation = building.rotationQuarterTurns;
        int revision = world.BuildingPresentationRevision;
        world.RefreshBase(save, save.heroes); yield return null;
        Require(world.BuildingPresentationRevision == revision, "Unchanged refresh should reuse the presentation");
        for (int i = 0; i < 12; i++)
        {
            // Isolated visual fixture only: never invoke rules or write the real save.
            if (i % 3 == 0) building.level = building.level == level ? level + 1 : level;
            if (i % 3 == 1) building.gridX = building.gridX == x ? x + 1 : x;
            if (i % 3 == 2) building.rotationQuarterTurns = (building.rotationQuarterTurns + 1) % 4;
            world.RefreshBase(save, save.heroes); yield return null; yield return null;
            Require(world.BuildingPresentationRevision == ++revision, "Changed building did not invalidate the visual cache");
        }
        building.level = level; building.gridX = x; building.rotationQuarterTurns = rotation;
        world.RefreshBase(save, save.heroes); yield return null; yield return null;
    }
    static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
    static void Finish(string error)
    {
        SessionState.EraseBool(Key); EditorApplication.update -= Tick;
        string evidence = "Docs/" + GachaUI.UiVersion;
        Directory.CreateDirectory(evidence);
        File.WriteAllText(Path.Combine(evidence, "equipment-stability.txt"), error ?? "PASS: 60 actual weapon changes across six families; armor alternates; same modular body retained; return to Nexus; unchanged building cache and 12 level/position/rotation invalidations.");
        Debug.Log("V0452_EQUIPMENT_" + (error == null ? "PASS" : "FAIL " + error));
        EditorApplication.Exit(error == null ? 0 : 1);
    }
}
