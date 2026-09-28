using System;
using System.Collections.Generic;
using UnityEngine;

public static class CampaignSimulation
{
    public static void Run(string folder, EconomyTestBudgets budget, SimulationAssertions test, Action<string> trace)
    {
        using (var curves = new SimulationCsv(folder + "/experience.csv", "stars", "level", "cap", "xp_next", "cumulative_xp_from_level1", "promotion_materials", "promotion_essence", "catalyst"))
        for (int stars = 1; stars <= 7; stars++)
        {
            long xp = 0; var hero = new HeroInstance { starGrade = stars }; int cap = NexusRules.LevelCap(hero);
            for (int level = 1; level <= cap; level++)
            {
                int next = HeroBalanceRules.ExperienceRequired(level, stars);
                test.Require(next > 0 && cap <= 99, "Invalid EXP/cap");
                curves.Row(stars, level, cap, next, xp, stars == 7 ? "" : (stars < 6 ? 4 + stars * 4 : 700).ToString(),
                    stars == 7 ? "" : (stars < 6 ? stars : 140).ToString(), stars == 7 ? "not_applicable" : AdvancementRules.CatalystFor(stars).ToString());
                if (level < cap) xp += next;
            }
        }
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv(folder + "/campaigns.csv", "seed", "mode", "attempt", "floor", "result", "reason", "logical_seconds", "estimated_total_seconds", "deaths", "gold", "gems", "materials", "gold_delta", "gem_delta", "material_delta"))
        using (var milestones = new SimulationCsv(folder + "/time-to-floor.csv", "seed", "mode", "floor", "status", "estimated_seconds", "preparation_seconds_assumption", "highest_cleared"))
        using (var ledger = new SimulationCsv(folder + "/resource-ledger.csv", "seed", "mode", "floor", "source_or_sink", "gold", "gems", "materials", "supplies", "essence"))
        {
            foreach (int seed in budget.campaignSeeds) for (int mode = 0; mode < 2; mode++)
            {
                GameSaveData save = V054DomainChecks.NewFixture(seed);
                if (mode == 1) WorldIdentityRules.InitializeNew(save);
                context.Use(save);
                var inventoryGo = new GameObject("CampaignBotInventory");
                var inventory = inventoryGo.AddComponent<InventoryManager>();
                try
                {
                    var book = new CampaignResourceLedger(ledger, seed, mode, save);
                    FtueRules.Advance(save);
                    test.Require(FtueRules.ClaimStarter(save, context.Gacha, inventory), "Real starter claim failed");
                    save.Upgrade();
                    save.mortalityRulesVersion=0; // The immutable v056 campaign/time golden uses legacy mortality.
                    save.towerChallenges = new TowerChallengeSave { rulesVersion = 0 }; // Freeze the same historical encounter cohort; v058 has its own end-to-end checks.
                    book.Record(save, 0, "ftue_starter");
                    save.ftue.skipped = true; // Skip tips only; tutorial rules and earned combat outcomes still apply.
                    int target = 1, deaths = 0; double elapsed = 0;
                    var measured = new Dictionary<int, double>();
                    for (int attempt = 0; attempt < budget.maxCampaignAttempts && target <= 100; attempt++)
                    {
                        if (!save.tutorialCompleted && TutorialRules.Stage(save) == TutorialStage.Synthesis)
                        {
                            var chamber = NexusBaseRules.FindFirst(save, NexusBuildingType.Temple);
                            if (chamber == null) NexusBaseRules.TryPlace(save, NexusBuildingType.Temple, -3, 3, 1, out chamber, out _);
                            HeroInstance receiver = TutorialRules.Hero(save);
                            HeroInstance donor = save.heroes.Find(h => h != receiver && h.isAlive && !save.partyHeroIds.Contains(h.instanceId));
                            if (donor != null) NexusRules.Synthesize(save, receiver.instanceId, donor.instanceId, out _);
                        }
                        book.Record(save, target, "tutorial_preparation");
                        int beforeGold = save.gold, beforeGems = save.gems, beforeMat = save.nexusMaterials;
                        Prepare(save, context, target);
                        book.Record(save, target, "preparation");
                        save.selectedTowerFloor = target;
                        bool started = CampaignRules.StartMission(save, out string message);
                        book.Record(save, target, "mission_entry");
                        if (!started)
                        {
                            csv.Row(seed, mode, attempt, target, "BLOCKED", message, 0, elapsed, deaths, save.gold, save.gems, save.nexusMaterials, 0, 0, 0);
                            trace("campaign:" + seed + ":" + mode + ":" + target + ":blocked"); break;
                        }
                        MissionRun run = save.activeMission;
                        beforeGold = save.gold; beforeGems = save.gems; beforeMat = save.nexusMaterials;
                        int ticks = SimulationContext.Simulate(run, budget.maxMissionTicks);
                        elapsed += ticks * .05d + budget.preparationSecondsPerMission;
                        int lost = run.heroes.FindAll(h => h.dead).Count;
                        if (run.phase == MissionPhase.Active)
                        {
                            csv.Row(seed, mode, attempt, target, "CENSORED_STALL", run.objectiveType, ticks * .05d, elapsed, deaths, save.gold, save.gems, save.nexusMaterials, 0, 0, 0);
                            trace("campaign:" + seed + ":" + mode + ":" + target + ":stall"); break;
                        }
                        MissionPhase phase = run.phase;
                        test.Require(CampaignRules.SettleMission(save, out message), "Settlement failed");
                        lost = save.recentDeathIds.Count; deaths += lost;
                        test.Require(save.gold >= 0 && save.gems >= 0 && save.nexusMaterials >= 0, "Negative campaign resources");
                        book.Record(save, target, phase == MissionPhase.Victory ? "victory" : "failure");
                        csv.Row(seed, mode, attempt, target, phase, "", ticks * .05d, elapsed, deaths, save.gold, save.gems, save.nexusMaterials,
                            save.gold - beforeGold, save.gems - beforeGems, save.nexusMaterials - beforeMat);
                        trace("campaign:" + seed + ":" + mode + ":" + target + ":" + phase + ":" + ticks + ":" + lost + ":" + save.gold + ":" + save.gems + ":" + save.nexusMaterials);
                        if (phase == MissionPhase.Victory) measured[target] = elapsed;
                        target = save.highestTowerFloor + 1;
                        if (phase == MissionPhase.Defeat && save.heroes.FindAll(h => h.isAlive).Count == 0 && save.gold < GachaUI.StandardCost) break;
                    }
                    foreach (int milestone in new[] { 1, 5, 10, 20, 50, 100 })
                        milestones.Row(seed, mode, milestone, measured.ContainsKey(milestone) ? "observed_bot_model" : "not_reached_censored",
                            measured.ContainsKey(milestone) ? measured[milestone].ToString(System.Globalization.CultureInfo.InvariantCulture) : "",
                            budget.preparationSecondsPerMission, save.highestTowerFloor);
                    test.Require(save.highestTowerFloor >= budget.minimumCampaignFloor, "Campaign reaches fewer floors than configured baseline");
                    book.VerifyClosing(save, test);
                    test.Require(target > 100 || Array.IndexOf(budget.knownCampaignBlockedFloors, target) >= 0,
                        "Unregistered campaign block/stall at floor " + target);
                }
                finally { UnityEngine.Object.DestroyImmediate(inventoryGo); }
            }
        }
        SweepFloors(folder, budget, test, trace);
    }

    static void Prepare(GameSaveData save, SimulationContext context, int floor)
    {
        CampaignRules.Rest(save, out _);
        int desired = floor == 10 ? 10 : 5;
        int living = save.heroes.FindAll(h => h.isAlive).Count;
        while (living < desired && save.gold >= GachaUI.StandardCost && NexusEconomyRules.CanReceiveHeroes(save, 1, out _))
        {
            save.gold -= GachaUI.StandardCost; var hero = context.Gacha.Pull(1)[0]; save.heroes.Add(hero); living++;
        }
        NexusBuildingState core = NexusBaseRules.FindFirst(save, NexusBuildingType.NexusCore);
        while (core.level < TowerRules.RequiredCoreLevel(floor) && NexusBaseRules.TryUpgrade(save, core.instanceId, out _)) { }
        foreach (HeroInstance hero in save.heroes)
            if (hero.isAlive && hero.level >= NexusRules.LevelCap(hero)) NexusRules.Promote(save, hero.instanceId, out _);
        save.partyHeroIds.Clear(); foreach (PartyPresetState team in save.partyPresets) team.heroIds.Clear();
        var ready = save.heroes.FindAll(h => h.isAlive && h.currentHealth > 0);
        ready.Sort((a, b) => (b.strength + b.resistance).CompareTo(a.strength + a.resistance));
        for (int i = 0; i < ready.Count && i < desired; i++)
        {
            if (i < 5) save.partyHeroIds.Add(ready[i].instanceId);
            else save.partyPresets[1].heroIds.Add(ready[i].instanceId);
        }
        save.partyPresets[0].heroIds = save.partyHeroIds; save.activePartyIndex = 0;
    }

    static void SweepFloors(string folder, EconomyTestBudgets budget, SimulationAssertions test, Action<string> trace)
    {
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv(folder + "/floor-sweep.csv", "floor", "fixture_stars", "fixture_level", "party", "objective", "phase", "logical_seconds", "deaths", "damage", "gold_reward", "gem_reward", "materials", "final_hash", "note"))
        {
            for (int floor = 1; floor <= 100; floor++)
            {
                var save = SimulationContext.Fresh(560700); context.Use(save);
                int stars = Math.Min(6, 2 + floor / 20), level = Math.Min(stars * 10, Math.Max(4, floor / 2));
                var party = MakeParty(save, floor == 10 ? 10 : 5, stars, level);
                MissionRun run = MissionSimulation.Create(party, TowerRules.StableFloorSeed(save, floor), floor, save);
                int ticks = SimulationContext.Simulate(run, budget.maxMissionTicks);
                int damage = 0; foreach (var unit in run.heroes) damage += unit.damageDealt;
                int dead = run.heroes.FindAll(u => u.dead).Count;
                int hash = MissionReplayRules.Checksum(run);
                test.Require(!float.IsNaN(run.elapsed) && run.elapsed >= 0, "Invalid mission clock");
                csv.Row(floor, stars, level, party.Count, run.objectiveType, run.phase, ticks * .05d, dead, damage,
                    CampaignRules.GoldReward(new GameSaveData { activeMission = run }), CampaignRules.GemReward(new GameSaveData { activeMission = run }),
                    run.materialsCollected, hash, "independent earned-stat fixture; rewards quoted, not forced/earned victory; Active=censored");
                trace("floor:" + floor + ":" + ticks + ":" + hash);
            }
        }
    }

    public static List<HeroInstance> MakeParty(GameSaveData save, int count, int stars, int level)
    {
        var party = new List<HeroInstance>();
        for (int i = 0; i < count; i++)
        {
            var hero = new HeroInstance { instanceId = "survey-" + i, displayName = "Fixture " + i, profession = "Guarda", starGrade = stars,
                potential = 60, visualSeed = 560900 + i, role = (HeroRole)(i % 5), maxHealth = 80, currentHealth = 80,
                strength = 10, resistance = 8, intelligence = 7, agility = 9, attack = 10, defense = 8, focus = 7,
                weapon = i % 5 == 3 ? HeroWeapon.Bow : HeroWeapon.Sword, armor = HeroArmor.Leather, isAlive = true };
            HeroIdentityRules.InitializeGenerated(hero, 560900 + i);
            while (hero.level < level) CampaignRules.AddExperience(hero, CampaignRules.ExperienceRequired(hero));
            save.heroes.Add(hero); party.Add(hero);
        }
        return party;
    }
}
