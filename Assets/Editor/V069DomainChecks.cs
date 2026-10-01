using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V069DomainChecks
{
    static int checks;
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static GameSaveData Fixture()
    {
        var save = V061DomainChecks.Fixture(); save.ftue = null; save.story = null;
        save.tutorialCompleted = true; save.selectedTowerFloor = 1;
        for (int i = 0; i < save.heroes.Count; i++)
        {
            var hero = save.heroes[i]; hero.squadDuty = (HeroSquadDuty)(i % 7);
            hero.displayName = "Integrante " + (i + 1);
            hero.masterApproval = hero.summoningAcceptance = hero.courage = hero.leaderTrust = 100;
            hero.fatigue = hero.stress = hero.trauma = 0; hero.deploymentRefusalActive = false;
        }
        save.heroes[0].squadDuty = HeroSquadDuty.Vanguard; save.heroes[1].squadDuty = HeroSquadDuty.Support;
        save.heroes[2].squadDuty = HeroSquadDuty.Ranged; save.heroes[3].squadDuty = HeroSquadDuty.Defender;
        return save;
    }
    static void Select(GameSaveData save, int index)
    { save.activePartyIndex = index; save.partyHeroIds = save.partyPresets[index].heroIds; }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation/save isolation required");
            var save = Fixture(); var rows = new List<HeroInstance>(); string before = JsonUtility.ToJson(save);
            for (int i = 0; i < PartyManager.TeamCount; i++)
            {
                PreparationTeamRoster.Fill(rows, save.heroes, save.partyPresets[i].heroIds);
                Check(rows.Select(h => h.instanceId).SequenceEqual(save.partyPresets[i].heroIds), "List differs from team " + i);
                Check(rows.All(h => HeroRosterProjection.TeamIndex(save, h.instanceId) == i), "Other/free hero admitted");
            }
            Check(JsonUtility.ToJson(save) == before, "Roster mutated save/RNG");
            PreparationTeamRoster.Fill(rows, save.heroes, save.partyPresets[0].heroIds);
            string old = rows[0].instanceId;
            Check(PreparationTeamRoster.Move(rows, old, -1) == rows[rows.Count - 1], "Previous doesn't wrap");
            Check(PreparationTeamRoster.Move(rows, old, 1) == rows[1], "Next differs from team order");
            PreparationTeamRoster.Fill(rows, save.heroes, save.partyPresets[1].heroIds);
            Check(PreparationTeamRoster.Selected(rows, old) == rows[0], "Stale selection from other team accepted");
            Check(!PreparationTeamRoster.Contains(save.partyPresets[1].heroIds, old), "Stale action scope");
            PreparationTeamRoster.Fill(rows, save.heroes, save.partyPresets[2].heroIds);
            Check(rows.Count == 0 && PreparationTeamRoster.Selected(rows, old) == null && PreparationTeamRoster.Move(rows, old, 1) == null, "Empty team fell back to inventory");
            var ids = new List<string> { save.heroes[0].instanceId, save.heroes[0].instanceId, "missing", save.heroes[1].instanceId };
            save.heroes[1].isAlive = false; PreparationTeamRoster.Fill(rows, save.heroes, ids);
            Check(rows.Count == 1, "Dead/missing/duplicate hero admitted"); save.heroes[1].isAlive = true;
            Rest(); MissionFlows(); Migration();
            foreach (HeroSquadDuty duty in Enum.GetValues(typeof(HeroSquadDuty)))
                Check(GameText.HasKey("roster68.duty." + duty, "pt-BR") && GameText.HasKey("roster68.duty." + duty, "en"), "Duty missing " + duty);
            foreach (var entry in GameText.ReadDocument("pt-BR").entries.Where(e => e.key.StartsWith("prepare69.")))
                Check(GameText.HasKey(entry.key, "en"), "Missing EN " + entry.key);
            Directory.CreateDirectory("Docs/0.69.0"); File.WriteAllText("Docs/0.69.0/domain-result.txt", "PASS " + checks);
            Debug.Log("V069_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Rest()
    {
        var save = Fixture(); foreach (var h in save.heroes) { h.fatigue = 50; h.currentHealth = h.maxHealth - 10; }
        int rng = save.randomState, day = save.campaignDay;
        Check(CampaignRules.RestActiveTeam(save, out _), "Team rest failed");
        Check(save.heroes.Where(h => save.partyHeroIds.Contains(h.instanceId)).All(h => h.fatigue == 0), "Members not rested");
        Check(save.heroes.Where(h => !save.partyHeroIds.Contains(h.instanceId)).All(h => h.fatigue == 50 && h.currentHealth == h.maxHealth - 10), "Non-team hero received rest");
        Check(save.campaignDay == day + 1 && save.randomState == rng, "Clock/RNG changed incorrectly");
        Select(save, 2); string before = JsonUtility.ToJson(save);
        Check(!CampaignRules.RestActiveTeam(save, out _) && JsonUtility.ToJson(save) == before, "Empty team rest changed save");
        Select(save, 1); save.activeMission = new MissionRun(); before = JsonUtility.ToJson(save);
        Check(!CampaignRules.RestActiveTeam(save, out _) && JsonUtility.ToJson(save) == before, "Mission rest allowed");
        save.activeMission = null;
        Check(CampaignRules.Rest(save, out _) && save.heroes.All(h => h.fatigue == 0), "Legacy global rest regressed");
    }
    static void MissionFlows()
    {
        for (int team = 0; team < 2; team++)
        {
            var tower = Fixture(); Select(tower, team);
            Check(CampaignRules.StartMission(tower, out string message), "Tower launch: " + message);
            Check(tower.activeMission.heroes.Select(h => h.id).SequenceEqual(tower.partyHeroIds), "Tower used wrong team");
            var daily = Fixture(); Select(daily, team);
            Check(CampaignRules.StartDailyMission(daily, out message), "Daily contract: " + message);
            Check(daily.activeMission.heroes.Select(h => h.id).SequenceEqual(daily.partyHeroIds), "Daily contract used wrong team");
            var dungeon = Fixture(); Select(dungeon, team);
            Check(DungeonActivityRules.Start(dungeon, false, new V061DomainChecks.Clock(), out message), "Dungeon launch: " + message);
            Check(dungeon.activeMission.heroes.Select(h => h.id).SequenceEqual(dungeon.partyHeroIds), "Dungeon used wrong team");
        }
    }
    static void Migration()
    {
        var previous = Fixture(); string teams = JsonUtility.ToJson(previous); int rng = previous.randomState;
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(previous, false);
            GameSaveService.Reload(); var loaded = GameSaveService.Current;
            Check(loaded.saveVersion == GameSaveData.LatestVersion && GameSaveData.LatestVersion == 46, "Unnecessary schema bump");
            Check(loaded.gold == previous.gold && loaded.gems == previous.gems && loaded.randomState == rng, "Balances/RNG lost");
            Check(loaded.heroes.Count == previous.heroes.Count && loaded.equipmentInventory.Count == previous.equipmentInventory.Count, "Inventory lost");
            Check(loaded.partyPresets.SelectMany(p => p.heroIds).SequenceEqual(previous.partyPresets.SelectMany(p => p.heroIds)), "Teams lost");
        }
        Check(JsonUtility.ToJson(previous) == teams, "Migration changed source fixture");
    }
}
