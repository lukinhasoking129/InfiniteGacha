using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static partial class V064DomainChecks
{
    static void DiskMigration()
    {
        // A previous-version fixture is saved and reloaded in a disposable
        // validation store. No write targets the owner's campaign directory.
        var old = Fixture(1); old.heroes[0].equippedTitleIds.Clear();
        string json = JsonUtility.ToJson(old);
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            File.WriteAllText(GameSaveService.SavePath, json);
            GameSaveService.Reload();
            Check(GameSaveService.Current.featRulesVersion == 2 &&
                FeatRules.ActiveTitleCount(GameSaveService.Current, GameSaveService.Current.heroes[0]) == 30,
                "Disk migration did not activate unequipped progress");
            GameSaveService.Save(); GameSaveService.Reload();
            Check(GameSaveService.Current.featRulesVersion == 2 && GameSaveService.Current.gems == 731 &&
                GameSaveService.Current.gold == 935 && GameSaveService.Current.heroes[0].equippedTitleIds.Count == 0,
                "Permanent progress not durable after restart");
        }

        string personal = Path.Combine(Application.persistentDataPath, "infinite_gacha_save.json");
        if (!File.Exists(personal)) return;
        string original = File.ReadAllText(personal);
        var before = JsonUtility.FromJson<GameSaveData>(original);
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            File.WriteAllText(GameSaveService.SavePath, original); GameSaveService.Reload();
            var after = GameSaveService.Current;
            Check(after.gold == before.gold && after.gems == before.gems && after.heroes.Count == before.heroes.Count &&
                after.highestTowerFloor == before.highestTowerFloor && after.equipmentInventory.Count == before.equipmentInventory.Count &&
                after.partyPresets.Count == before.partyPresets.Count && after.missionReplays.Count == before.missionReplays.Count,
                "Previous campaign copy lost resources, roster, equipment, teams or tower");
            foreach (HeroInstance hero in before.heroes)
            {
                var migrated = after.heroes.Find(h => h.instanceId == hero.instanceId);
                Check(migrated != null && SameProgress(hero.feats, migrated.feats) &&
                    SameIds(hero.equippedTitleIds, migrated.equippedTitleIds),
                    "Previous hero feat/selection progress changed");
            }
            Check(SameProgress(before.accountFeats, after.accountFeats), "Account feat history changed");
            foreach (MissionReplayRecord replay in before.missionReplays)
                Check(JsonUtility.ToJson(replay) == JsonUtility.ToJson(after.missionReplays.Find(r => r.replayId == replay.replayId)),
                    "Migration rewrote existing replay");
            foreach (FeatDefinition title in FeatRules.All)
                Check(FeatRules.Progress(before, before.heroes.Count > 0 ? before.heroes[0] : null, title)?.count ==
                    FeatRules.Progress(after, after.heroes.Count > 0 ? after.heroes[0] : null, title)?.count,
                    "Previous account/hero counter changed");
            GameSaveService.Save(); GameSaveService.Reload();
            Check(GameSaveService.Current.gold == before.gold && GameSaveService.Current.gems == before.gems,
                "Previous campaign copy lost money on reload");
        }
        Check(File.ReadAllText(personal) == original, "Personal campaign was modified");
    }

    static bool SameProgress(IReadOnlyList<FeatProgress> before, IReadOnlyList<FeatProgress> after)
    {
        if (before == null) return after == null || after.Count == 0;
        if (after == null || before.Count != after.Count) return false;
        for (int i = 0; i < before.Count; i++)
        {
            if (before[i] == null) { if (after[i] != null) return false; continue; }
            if (after[i] == null || before[i].id != after[i].id || before[i].count != after[i].count ||
                before[i].unlocked != after[i].unlocked) return false;
        }
        return true;
    }
    static bool SameIds(IReadOnlyList<string> before, IReadOnlyList<string> after)
    {
        if (before == null) return after == null || after.Count == 0;
        if (after == null || before.Count != after.Count) return false;
        for (int i = 0; i < before.Count; i++) if (before[i] != after[i]) return false;
        return true;
    }
}
