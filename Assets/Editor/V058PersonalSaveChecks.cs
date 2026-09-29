using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// Optional local proof: reads original files, upgrades detached objects, never writes them.
public static class V058PersonalSaveChecks
{
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation session required");
            var store = new GameSaveDiskStore(Application.persistentDataPath);
            var report = new List<string>(); int checkedFiles = 0;
            foreach (string path in new[] { store.PrimaryPath, store.BackupPath })
            {
                if (!File.Exists(path)) continue;
                string original = File.ReadAllText(path), hash = GameSaveDiskStore.Hash(original);
                var data = store.Read(path);
                Require(data != null, "Existing save was unreadable");
                int version = data.saveVersion, gems = data.gems, gold = data.gold, pity = data.pullsSinceLastLegendary,
                    advancedPity = data.advancedPullsSinceLegendary, pulls = data.totalPulls, floor = data.highestTowerFloor, rng = data.randomState;
                string[] heroes = data.heroes.Select(h => h.instanceId).ToArray();
                string[] equipment = data.equipmentInventory.Select(e => e.instanceId).ToArray();
                string[] replays = data.missionReplays.Select(r => r.replayId + ":" + r.finalChecksum).ToArray();
                string[] presets = data.partyPresets.Select(p => string.Join("|", p.heroIds)).ToArray();
                data.Upgrade();
                Require(data.saveVersion == GameSaveData.LatestVersion && data.gems == gems && data.gold == gold && data.pullsSinceLastLegendary == pity &&
                    data.advancedPullsSinceLegendary == advancedPity && data.totalPulls == pulls && data.highestTowerFloor == floor && data.randomState == rng,
                    "Migration changed currency, pity, tower or campaign RNG");
                Require(heroes.SequenceEqual(data.heroes.Select(h => h.instanceId)) && equipment.SequenceEqual(data.equipmentInventory.Select(e => e.instanceId)),
                    "Migration changed roster/equipment ownership");
                Require(replays.SequenceEqual(data.missionReplays.Select(r => r.replayId + ":" + r.finalChecksum)) &&
                    presets.SequenceEqual(data.partyPresets.Select(p => string.Join("|", p.heroIds))), "Migration changed replay archive or groups");
                Require(GameSaveDiskStore.Hash(File.ReadAllText(path)) == hash, "Original was written by read-only migration check");
                checkedFiles++; report.Add(Path.GetFileName(path) + ": PASS migration " + version + " ->43; original unchanged; heroes=" +
                    heroes.Length + ", equipment=" + equipment.Length + ", replays=" + replays.Length);
            }
            Directory.CreateDirectory("Docs/0.58.0");
            File.WriteAllText("Docs/0.58.0/personal-migration-readonly.txt", checkedFiles == 0 ? "NOT MEASURED: no local save\n" : string.Join("\n", report));
            Debug.Log("V058_PERSONAL_READONLY_PASS files=" + checkedFiles); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
