using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V087DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static GameSaveData Fixture(string kind)
    {
        var save = V057DomainChecks.Fixture(2);
        save.ftue = null; save.story = null; save.testMode = false;
        foreach (var h in save.heroes)
        {
            h.level = 8; h.experience = 0; h.abilities.Clear(); h.skills.Clear(); h.weaponPractice.Clear();
            h.squadDutyExperience = 0; h.missionsCompleted = 0;
        }
        if (kind == "level") save.heroes[0].experience = CampaignRules.ExperienceRequired(save.heroes[0]) - 1;
        if (kind == "skill") save.heroes[0].weaponPractice.Add(new HeroWeaponPractice { weapon = HeroWeapon.Sword, practice = 150 });
        var run = V057DomainChecks.Run(save, 2); run.phase = MissionPhase.Victory;
        foreach (var u in run.heroes) { u.weaponPracticeActions = 0; u.kills = 0; u.gatheringActions = 0; u.huntingActions = 0; }
        if (kind == "skill")
        {
            // Fixed deterministic seed chosen by the actual development rules,
            // not an invented skill mutation. No campaign RNG is consumed.
            for (int seed = 1; seed < 100; seed++)
            {
                var clone = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(save.heroes[0]));
                HeroDevelopmentRules.RecordMissionUse(clone, run.heroes[0].weapon, HeroWeapon.None, 20,
                    unchecked(seed ^ clone.visualSeed ^ run.floor * 104729));
                if (clone.abilities.Count > 0) { run.seed = seed; break; }
            }
            run.heroes[0].weaponPracticeActions = 20;
        }
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            foreach (var kind in new[] { "level", "skill", "empty" })
            {
                var save = Fixture(kind); int gold = save.gold, gems = save.gems, mats = save.nexusMaterials, rng = save.randomState;
                int checksum = MissionReplayRules.Checksum(save.activeMission);
                var snapshot = MissionReturnSummaryRules.Capture(save, save.activeMission);
                Check(checksum == MissionReplayRules.Checksum(save.activeMission), "Snapshot altered simulation");
                Check(CampaignRules.SettleMission(save, out _), "Settlement failed");
                var receipt = MissionReturnSummaryRules.Pending(save);
                Check(receipt != null && receipt.gold == save.gold - gold && receipt.gems == save.gems - gems &&
                    receipt.materials == save.nexusMaterials - mats, "Receipt differs from actual rewards");
                Check(save.randomState == rng, "Summary touched campaign RNG");
                Check(!CampaignRules.SettleMission(save, out _) && save.missionReturnSummaries.Count == 1, "Double settlement/receipt");
                if (kind == "level") Check(receipt.heroes.Any(h => h.oldLevel == 8 && h.newLevel > h.oldLevel), "Level transition missing");
                if (kind == "skill") Check(receipt.heroes.Any(h => h.skills.Any(s => s.oldLevel == 0 && !string.IsNullOrEmpty(s.description))), "Actual development missing");
                if (kind == "empty") Check(receipt.heroes.Count == 0, "Unchanged heroes polluted receipt");
                var clone = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(save)); clone.Upgrade();
                Check(JsonUtility.ToJson(receipt) == JsonUtility.ToJson(MissionReturnSummaryRules.Pending(clone)), "Receipt lost on reload");
                int paid = save.gold;
                Check(MissionReturnSummaryRules.Acknowledge(save, receipt) && !MissionReturnSummaryRules.Acknowledge(save, receipt) && save.gold == paid, "Continue pays twice");
            }
            Diff(); Dungeons(); Defeat(); Legacy();
            Directory.CreateDirectory("Docs/0.87.0"); File.WriteAllText("Docs/0.87.0/summary-domain.txt", "PASS " + checks + "\nTower/daily/weekly/active+delegated exploration, skill/level/no-news, reload, receipt idempotency and RNG.\n");
            Debug.Log("V087_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Diff()
    {
        var save = Fixture("empty"); var hero = save.heroes[0];
        hero.abilities.Add(new HeroSkillInstance { skillId = "old", displayName = "Compostura", level = 2, description = "Controle mental" });
        var before = MissionReturnSummaryRules.Capture(save, save.activeMission);
        hero.abilities[0].skillId = "reissued"; hero.abilities[0].level = 3;
        hero.abilities.Add(new HeroSkillInstance { displayName = "Proficiência combinada", level = 1, description = "Disciplina assimilada" });
        save.heroes[1].isAlive = false;
        RankedMaterialRules.Add(save, RankedMaterialKind.Wood, EquipmentRank.F, 3, "fixture");
        save.equipmentInventory.Add(new EquipmentInstance { instanceId = "new-loot", displayName = "Adaga recebida" });
        var result = MissionReturnSummaryRules.Complete(save, before, "tower", 2, true);
        Check(result.heroes[0].skills.Count == 2 && result.heroes[0].skills[0].oldLevel == 2, "Semantic skill identity/evolution lost");
        Check(result.heroes[1].died, "Death hidden as no news");
        Check(result.loot.Any(i => i.equipment && i.itemName == "Adaga recebida") && result.loot.Any(i => !i.equipment && i.quantity == 3), "Item/material delta missing");
    }
    static void Dungeons()
    {
        foreach (var activity in new[] { "daily", "weekly", "exploration" })
        {
            var save = Fixture("empty"); var run = save.activeMission;
            run.isDailyDungeon = activity != "exploration"; run.isExplorationDungeon = activity == "exploration";
            run.explorationMilestoneFloor = 10; run.dailyMaterialDelivered = 6; run.dailyMaterialKind = RankedMaterialKind.Wood;
            if (activity == "weekly") run.dungeon = new DungeonRunState { version = 1, weekly = true, rotationKey = 1 };
            DungeonActivityRules.Install(save);
            Check(CampaignRules.SettleMission(save, out _), "Dungeon settlement failed");
            var r = MissionReturnSummaryRules.Pending(save);
            Check(r.activityKey == activity && r.loot.Count > 0, "Dungeon receipt missing/wrong activity");
            if (activity == "exploration") Check(r.floor == 10, "Exploration must display its region milestone, not its simulation floor");
        }
        var s = V061DomainChecks.Fixture(); var clock = new V061DomainChecks.Clock();
        Check(ExplorationDelegationRules.Start(s, 10, 1, 5, ExplorationFocus.Experience, RankedMaterialKind.Wood,
            V061DomainChecks.Budgets(s, 1, 100), clock, out _), "Delegated start failed");
        clock.now = clock.now.AddMinutes(5); DungeonActivityRules.Accrue(s, clock);
        var receipt = MissionReturnSummaryRules.Pending(s);
        Check(receipt != null && receipt.activityKey == "exploration" && receipt.refundedGold > 0, "Delegated receipt/refund missing");
        DungeonActivityRules.Accrue(s, clock); Check(s.missionReturnSummaries.Count == 1, "Offline accrual duplicated receipt");
    }
    static void Legacy()
    {
        // Self-contained previous envelope: no dependency on a personal campaign in CI.
        var fixture = Fixture("empty"); fixture.activeMission = null;
        string previous = JsonUtility.ToJson(fixture).Replace("\"missionReturnSummaries\":[],", "")
            .Replace("\"missionReturnSummaries\":null,", "");
        Check(!previous.Contains("missionReturnSummaries"), "Previous envelope still contains the new field");
        VerifyLegacy(previous);
        string path = Path.Combine(Application.persistentDataPath, "infinite_gacha_save.json");
        if (File.Exists(path)) VerifyLegacy(File.ReadAllText(path)); // Read-only extra check on this host.
    }
    static void VerifyLegacy(string json)
    {
        var old = JsonUtility.FromJson<GameSaveData>(json);
        int gold = old.gold, gems = old.gems, heroes = old.heroes.Count, gear = old.equipmentInventory.Count, replays = old.missionReplays.Count;
        old.Upgrade(); Check(old.gold == gold && old.gems == gems && old.heroes.Count == heroes && old.equipmentInventory.Count == gear && old.missionReplays.Count == replays,
            "Previous v46 campaign progress changed");
        Check(MissionReturnSummaryRules.Pending(old) == null && old.saveVersion == 46, "Legacy invented a return or bumped format");
    }
    static void Defeat()
    {
        var save = Fixture("empty"); var run = save.activeMission;
        run.phase = MissionPhase.Defeat; run.heroes[0].dead = true; run.heroes[0].hp = 0;
        Check(CampaignRules.SettleMission(save, out _), "Defeat did not settle");
        var receipt = MissionReturnSummaryRules.Pending(save);
        Check(!receipt.victory && receipt.heroes.Any(h => h.died), "Defeat/permanent death missing from summary");
    }
}
