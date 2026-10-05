using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V080DomainChecks
{
    static int checks;
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static void RunBatch()
    {
        GameObject host = null;
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation isolation required");
            checks = 0; host = new GameObject("RepeatPolicyValidation");
            var policy = host.AddComponent<SummonSpendConfirmation>();
            for (int i = 0; i < 32; i++)
            {
                var a = new GameSaveData { randomState = 80000 + i, equipmentRandomState = 80100 + i, gold = 100000, tutorialCompleted = true };
                var b = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(a));
                int count = i % 2 == 0 ? 1 : 10; bool paid = false; string rejection = null;
                policy.Request(null, "item", count * EquipmentGachaRules.CostPerPull, false, () => null,
                    () => paid = EquipmentGachaRules.Pull(a, count, out _, out _), message => rejection = message);
                Check(paid && rejection == null && !policy.Busy, "Gold needs confirmation/canvas");
                Check(EquipmentGachaRules.Pull(b, count, out _, out _), "Direct control roll failed");
                Check(JsonUtility.ToJson(a) == JsonUtility.ToJson(b), "Repeat presentation altered item outcome/RNG");
                string before = JsonUtility.ToJson(a);
                policy.Request(null, "item", 100, false, () => "insufficient", () => a.gold--, message => rejection = message);
                Check(!policy.Busy && rejection == "insufficient" && JsonUtility.ToJson(a) == before, "Rejected gold repeat mutated state/opened modal");
            }
            foreach (var entry in GameText.ReadDocument("pt-BR").entries.Where(e => e.key.StartsWith("prepare80.")))
                Check(GameText.HasKey(entry.key, "en"), "Missing EN: " + entry.key);
            var describe = typeof(EquipmentGachaRules).GetMethod("WeaponAppearance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
                Check(!string.IsNullOrEmpty((string)describe.Invoke(null, new object[] { weapon })), "Weapon appearance does not terminate: " + weapon);
            Migration();
            Directory.CreateDirectory("Docs/0.80.0");
            File.WriteAllText("Docs/0.80.0/domain-result.txt", "PASS " + checks + "\nGold repeat policy, 32 paired deterministic item rolls, unchanged previous-save migration and localization.");
            Debug.Log("V080_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if (host != null) UnityEngine.Object.DestroyImmediate(host); }
    }
    static void Migration()
    {
        var previous = V079DomainChecks.Fixture(); previous.heroes[0].squadDuty = HeroSquadDuty.Ranged;
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(previous, false);
            GameSaveService.Reload(); var loaded = GameSaveService.Current;
            Check(GameSaveData.LatestVersion == 46 && loaded.saveVersion == 46, "Unnecessary schema bump");
            Check(loaded.gold == previous.gold && loaded.gems == previous.gems && loaded.randomState == previous.randomState && loaded.equipmentRandomState == previous.equipmentRandomState, "Balances/RNG reset");
            Check(loaded.totalPulls == previous.totalPulls && loaded.advancedPullsSinceLegendary == previous.advancedPullsSinceLegendary, "Pity/history reset");
            Check(loaded.heroes.Select(h => h.instanceId).SequenceEqual(previous.heroes.Select(h => h.instanceId)), "Heroes changed");
            Check(loaded.equipmentInventory.Select(i => i.instanceId).SequenceEqual(previous.equipmentInventory.Select(i => i.instanceId)), "Items changed");
            Check(loaded.partyPresets.SelectMany(p => p.heroIds).SequenceEqual(previous.partyPresets.SelectMany(p => p.heroIds)) && loaded.heroes[0].squadDuty == HeroSquadDuty.Ranged, "Team/role reset");
            Check(loaded.highestTowerFloor == previous.highestTowerFloor && loaded.missionReplays.Count == previous.missionReplays.Count, "Tower/replays changed");
        }
    }
}
