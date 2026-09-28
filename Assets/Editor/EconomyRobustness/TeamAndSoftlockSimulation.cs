using System;
using System.Collections.Generic;
using UnityEngine;

public static class TeamAndSoftlockSimulation
{
    public static void Run(string folder, EconomyTestBudgets budget, SimulationAssertions test, Action<string> trace)
    {
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv(folder + "/teams.csv", "sample", "floor", "weapons", "formation", "duties", "phase", "seconds", "damage", "deaths", "hash"))
        {
            var random = new DeterministicRandom(560801);
            HeroWeapon[] weapons = { HeroWeapon.Sword, HeroWeapon.Shield, HeroWeapon.Bow, HeroWeapon.Crossbow, HeroWeapon.Staff, HeroWeapon.Spear, HeroWeapon.Dagger, HeroWeapon.Axe };
            for (int sample = 0; sample < budget.teamSamples; sample++)
            {
                int floor = new[] { 1, 5, 10 }[sample % 3];
                var save = SimulationContext.Fresh(560800); context.Use(save);
                var party = CampaignSimulation.MakeParty(save, floor == 10 ? 10 : 5, 2, 10);
                var labels = new List<string>(); var duties = new List<string>();
                foreach (var hero in party)
                {
                    hero.weapon = weapons[random.Range(0, weapons.Length)];
                    hero.squadDuty = (HeroSquadDuty)random.Range(0, 7);
                    labels.Add(hero.weapon.ToString()); duties.Add(hero.squadDuty.ToString());
                }
                var run = MissionSimulation.Create(party, TowerRules.StableFloorSeed(save, floor), floor, save);
                run.formation = (SquadFormation)random.Range(0, 4);
                int ticks = SimulationContext.Simulate(run, budget.maxMissionTicks);
                int damage = 0; foreach (var hero in run.heroes) { damage += hero.damageDealt; test.Require(hero.hp <= hero.maxHp && hero.attack >= 0, "Invalid team combat state"); }
                int hash = MissionReplayRules.Checksum(run);
                csv.Row(sample, floor, string.Join(";", labels), run.formation, string.Join(";", duties), run.phase, ticks * .05d, damage, run.heroes.FindAll(h => h.dead).Count, hash);
                trace("team:" + sample + ":" + ticks + ":" + hash);
            }
        }
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv(folder + "/softlocks.csv", "id", "priority", "seed", "reachable", "observed", "recovery_or_decision"))
        {
            var save = SimulationContext.Fresh(560901); save.gold = save.gems = save.nexusMaterials = 0; context.Use(save);
            bool entered = CampaignRules.StartMission(save, out _);
            test.Require(!entered && NexusHousingRules.LivingCount(save) == 0 && save.gold < GachaUI.StandardCost, "Zero roster softlock probe changed");
            Risk(csv, budget, test, "NO_LIVING_HERO_NO_PULL", "P0", save, "simulated total loss + spent balance", "No mission party, no purchase, no passive gold; new game is the only current recovery. Owner must decide permadeath campaign policy.");
            save.gold = GachaUI.StandardCost; save.heroes.Add(context.Gacha.Pull(1)[0]); save.partyHeroIds.Add(save.heroes[0].instanceId);
            test.Require(CampaignRules.StartMission(save, out _), "Usable hero + no materials incorrectly blocks floor 1");
            csv.Row("NO_MATERIAL_WITH_HERO", "none", save.worldSeed, "synthetic", "recoverable", "Floor 1 can be attempted for resources; victory not guaranteed");

            save = SimulationContext.Fresh(560902); context.Use(save); save.highestTowerFloor = 9; save.selectedTowerFloor = 10;
            CampaignSimulation.MakeParty(save, 9, 2, 10);
            for (int i = 0; i < 5; i++) save.partyHeroIds.Add(save.heroes[i].instanceId);
            for (int i = 5; i < 9; i++) save.partyPresets[1].heroIds.Add(save.heroes[i].instanceId);
            test.Require(!CampaignRules.StartMission(save, out _), "Floor 10 accepted fewer than ten heroes");
            Risk(csv, budget, test, "TEN_HERO_GATE", "P1", save, "floor 9 checkpoint + one death/spent roster", "Nine people cannot enter floor 10; replay earlier floors to recruit if a usable group remains. If no survivor/balance, P0 above.");

            save = SimulationContext.Fresh(560903); context.Use(save); var party = CampaignSimulation.MakeParty(save, 5, 1, 5);
            foreach (var hero in party)
            {
                save.partyHeroIds.Add(hero.instanceId); hero.deploymentRefusalActive = true;
                hero.deploymentDemandType = "Trust"; hero.deploymentDemandTarget = 100; hero.masterApproval = 0;
            }
            save.partyPresets[0].outOfControl = true; save.partyPresets[0].outOfControlReason = "Test demands";
            foreach (var hero in party) save.partyPresets[0].outOfControlHeroIds.Add(hero.instanceId);
            test.Require(!CampaignRules.StartMission(save, out _), "Out of control group silently deployed");
            Risk(csv, budget, test, "ALL_TEAMS_REFUSE", "P1", save, "synthetic locked group", "Meet demands or use another group. No tested guaranteed exit if every person refuses and all balances are depleted.");

            save = SimulationContext.Fresh(560904); context.Use(save); var capped = CampaignSimulation.MakeParty(save, 1, 1, 10)[0];
            test.Require(!NexusRules.Promote(save, capped.instanceId, out _), "Promotion without hall/catalyst allowed");
            Risk(csv, budget, test, "LEVEL_CAP_CATALYST", "P1", save, "level cap", "Replay/daily gathering can provide ingredients; promotion requires hall, potential, essence and catalyst. Automatic bot does not assume free catalysts.");

            save = SimulationContext.Fresh(560905); context.Use(save); save.highestTowerFloor = 5;
            var collector = CampaignSimulation.MakeParty(save, 1, 2, 10)[0]; save.partyHeroIds.Add(collector.instanceId);
            test.Require(CampaignRules.StartDailyDungeon(save, out _), "Daily dungeon not available");
            int priorGold = save.gold; MissionSimulation.Retreat(save.activeMission);
            test.Require(CampaignRules.SettleMission(save, out _), "Daily exit cannot settle");
            if (save.gold > priorGold)
                Risk(csv, budget, test, "DUNGEON_EMPTY_EXIT_GOLD", "P1", save, "reachable real command", "Empty immediate daily exit grants " + (save.gold - priorGold) + " gold. Repeatable source exploit; fix requires approved economy change.");
            else csv.Row("DUNGEON_EMPTY_EXIT_GOLD", "none", save.worldSeed, "real command", "not detected", "zero payout");
        }
    }
    static void Risk(SimulationCsv csv, EconomyTestBudgets budget, SimulationAssertions test, string id, string priority, GameSaveData save, string reachable, string explanation)
    {
        test.Require(Array.IndexOf(budget.registeredRisks, id) >= 0, "Unregistered softlock: " + id);
        csv.Row(id, priority, save.worldSeed, reachable, "REGISTERED_NOT_FIXED", explanation);
    }
}
