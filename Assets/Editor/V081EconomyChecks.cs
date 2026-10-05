using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// Targeted P21 extension. The v080 shadow only reinstates its capacity predicate;
/// rates, prices and dated rewards come from the same authoritative game data.
public static class V081EconomyChecks
{
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolation required");
            var t = new SimulationAssertions(); const string folder = "Docs/Economy/v0.81.0"; Directory.CreateDirectory(folder);
            var old = JsonUtility.FromJson<BuildingCatalogDocument>(File.ReadAllText("Docs/0.81.0/Baseline/buildings.json"));
            var oldBalance = JsonUtility.FromJson<BalanceCatalogDocument>(File.ReadAllText("Docs/0.81.0/Baseline/balance.json"));
            // Old fields are intentionally absent from runtime schemas; read their
            // archived values independently rather than reintroducing dead capacity data.
            var capacityData = JsonUtility.FromJson<OldBuildings>(File.ReadAllText("Docs/0.81.0/Baseline/buildings.json"));
            var baseData = JsonUtility.FromJson<OldBalance>(File.ReadAllText("Docs/0.81.0/Baseline/balance.json"));
            t.Require(old.entries.Length == ContentCatalogLoader.Load<BuildingCatalogDocument>("Content/v1/buildings",1).entries.Length, "Building catalog count changed");
            t.Require(oldBalance.economy.standardSummonGoldCost == GachaUI.StandardCost &&
                oldBalance.economy.equipmentSummonGoldCost == EquipmentGachaRules.CostPerPull, "Gold prices changed");
            foreach (var b in old.entries)
            {
                var current = NexusBuildingCatalog.Get(b.id);
                t.Require(current.buildCost==b.buildCost && current.upgradeBaseCost==b.upgradeBaseCost &&
                    current.goldPerHour==b.goldPerHour && current.globalMaterialsCapacityPerLevel==b.globalMaterialsCapacityPerLevel,
                    "Cost/income/material balance changed: " + b.id);
            }
            using(var detail = new SimulationCsv(folder+"/uncapped-gold-days.csv","seed","floor","day","old_gold","new_gold","old_gems","new_gems","old_claims","new_claims","gold_income","assumption"))
            using(var summary = new SimulationCsv(folder+"/uncapped-gold-summary.csv","seed","floor","old_gold","new_gold","delta_gold","delta_gems","old_claims","new_claims","unclaimed_deposit_old","unclaimed_deposit_new"))
            for(int seed=0;seed<16;seed++) foreach(int floor in new[]{8,26,56})
            {
                var c = new V076DomainChecks.Clock(); var a=V076DomainChecks.Fixture(c); a.worldSeed=810000+seed; a.highestTowerFloor=floor;
                a.gold=1000; a.gems=0; a.returnLoop=null; ReturnRules.Install(a,c);
                var b=V076DomainChecks.Fixture(c);b.worldSeed=a.worldSeed;b.highestTowerFloor=floor;b.gold=1000;b.gems=0;b.returnLoop=null;ReturnRules.Install(b,c);
                int oldClaims=0,newClaims=0;
                int capacity=baseData.economy.baseGoldCapacity;
                foreach(var building in a.nexusBuildings)
                    capacity+=capacityData.entries.First(x=>x.id==building.type.ToString()).globalGoldCapacityPerLevel*Math.Max(1,building.level);
                for(int day=1;day<=28;day++)
                {
                    // Hypothesis: 3 successful replays/day; victory/time is not asserted.
                    a.activeMission=new MissionRun {floor=floor}; b.activeMission=new MissionRun {floor=floor};
                    int earned=3*CampaignRules.GoldReward(a); a.gold+=earned; b.gold+=earned; a.activeMission=b.activeMission=null;
                    a.nexusMaterials=b.nexusMaterials=0; ReturnRules.Refresh(a,c);ReturnRules.Refresh(b,c);
                    int next=a.returnLoop.lastLoginDay==a.returnLoop.day-1?a.returnLoop.streak+1:1;
                    var reward=ReturnRules.Data.login[(next-1)%7];
                    if(capacity-a.gold>=reward.gold && ReturnRules.ClaimLogin(a,c))oldClaims++;
                    t.Require(ReturnRules.ClaimLogin(b,c),"Uncapped login blocked at seed="+seed+", floor="+floor+", day="+day+", eligible="+ReturnRules.Unlocked(b));newClaims++;
                    foreach(bool weekly in new[]{false,true})
                    {
                        if(weekly && day%7!=0)continue;
                        var left=weekly?a.returnLoop.weekly:a.returnLoop.daily;var right=weekly?b.returnLoop.weekly:b.returnLoop.daily;
                        foreach(var p in left) // Tasks assumed completed, not measured play time.
                        {
                            var task=ReturnRules.Task(p.id,weekly);p.count=task.target;
                            a.nexusMaterials=0;
                            if(capacity-a.gold>=task.reward.gold && ReturnRules.ClaimTask(a,p.id,weekly,c))oldClaims++;
                        }
                        foreach(var p in right)
                        {
                            var task=ReturnRules.Task(p.id,weekly);p.count=task.target;b.nexusMaterials=0;
                            t.Require(ReturnRules.ClaimTask(b,p.id,weekly,c),"Uncapped task blocked");newClaims++;
                        }
                    }
                    t.Require(a.gold<=b.gold && a.gems<=b.gems && a.randomState==b.randomState,"Resources decreased/RNG diverged");
                    detail.Row(seed,floor,day,a.gold,b.gold,a.gems,b.gems,oldClaims,newClaims,earned,"3 wins assumed; board completed; materials spent; no gold purchases");
                    c.time=c.time.AddDays(1);
                }
                // Dormant legacy production is injected ONCE, not treated as an income source.
                var deposit = new NexusBuildingState {instanceId="old-deposit",type=NexusBuildingType.Forge,storedGold=4500};b.nexusBuildings.Add(deposit);
                int previous=b.gold; t.Require(NexusEconomyRules.TryCollect(b,deposit.instanceId,out _) && b.gold==previous+4500,"Legacy deposit lost");
                summary.Row(seed,floor,a.gold,b.gold,b.gold-a.gold,b.gems-a.gems,oldClaims,newClaims,4500-Math.Max(0,Math.Min(4500,capacity-a.gold)),deposit.storedGold);
                t.Require(b.gold>capacity && b.gold<1000000 && b.gems<1000,"Target scenario resource-bound regression");
                t.Require(a.randomState==b.randomState && a.equipmentRandomState==b.equipmentRandomState,"Economic presentation changed RNG");
            }
            File.WriteAllText("Docs/0.81.0/gold-economy-result.txt","PASS "+t.Count+"\n48 paired 28-day models; 1344 day rows; no new passive income or changed prices. Assumptions in CSV, not measured player speed.\n");
            Debug.Log("V081_ECONOMY_PASS "+t.Count);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    [Serializable] sealed class OldBuildings { public OldBuilding[] entries; }
    [Serializable] sealed class OldBuilding { public string id; public int globalGoldCapacityPerLevel; }
    [Serializable] sealed class OldBalance { public OldEconomy economy; }
    [Serializable] sealed class OldEconomy { public int baseGoldCapacity; }
}
