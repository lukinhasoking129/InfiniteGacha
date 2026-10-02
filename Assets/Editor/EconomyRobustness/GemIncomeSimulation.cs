using System;
using System.IO;
using UnityEngine;

/// P21 scenario extension: executed domain transactions plus explicit, non-player timing assumptions.
public static class GemIncomeSimulation
{
    public static void Run(string folder, SimulationAssertions test)
    {
        var before=JsonUtility.FromJson<BalanceCatalogDocument>(File.ReadAllText("Docs/0.71.0/Baseline/balance.json")).economy;
        var oldDungeon=JsonUtility.FromJson<DungeonContentDocument>(File.ReadAllText("Docs/0.71.0/Baseline/dungeons.json"));
        using(var csv=new SimulationCsv(folder+"/gem-rhythm.csv","curve","scenario","day","tower","contract","daily","weekly","feats","reserve","net_balance","advanced_pulls","assumed_minutes"))
        using(var summary=new SimulationCsv(folder+"/gem-summary.csv","curve","scenario","floor","days_first_advanced","gross_28days","reserve_28days","advanced_28days","premium_28days"))
        for(int curve=0;curve<2;curve++)foreach(int floor in new[]{8,26,56})
        {
            var s=new GameSaveData{worldSeed=71011,tutorialCompleted=true,highestTowerFloor=floor,featRulesVersion=2};DungeonActivityRules.Install(s);
            int first=0,gross=0,reserveTotal=0;
            for(int day=1;day<=28;day++)
            {
                s.activeMission=new MissionRun{floor=floor,isSpecialMission=false};
                int tower=3*(curve==0?LegacyReward(before,floor,false):CampaignRules.GemReward(s));
                int contract=curve==0?8+floor/10:GemIncomeRules.Contract(floor);
                int daily=curve==0?oldDungeon.dailyGemCap:DungeonActivityRules.PayGems(s,false,710000+day,DungeonContent.Data.dailyClearGems);
                int weekly=floor>=20 && day%7==0 ? curve==0?oldDungeon.weeklyGemCap:DungeonActivityRules.PayGems(s,true,710000+day/7,DungeonContent.Data.weeklyClearGems):0;
                // Mature/stalled accounts: don't pretend one-time feats/exploration recur daily.
                int reserve=floor<20?10:15,income=tower+contract+daily+weekly;
                gross+=income;reserveTotal+=reserve;s.gems+=income-reserve;
                if(first==0 && s.gems>=GachaUI.AdvancedCost)first=day;
                csv.Row(curve==0?"v070":"v071","stalled_floor_"+floor,day,tower,contract,daily,weekly,0,reserve,s.gems,s.gems/GachaUI.AdvancedCost,40);
            }
            summary.Row(curve==0?"v070":"v071","stalled_floor_"+floor,floor,first,gross,reserveTotal,s.gems/GachaUI.AdvancedCost,s.gems/GachaUI.PremiumCost);
            if(curve==1)test.Require(floor<20?first>=7&&first<=9:first>=5&&first<=7,"Advanced rhythm outside declared target at "+floor+": "+first);
        }
        using(var csv=new SimulationCsv(folder+"/gem-floor-curve.csv","floor","special","before","after","delta"))
        for(int floor=1;floor<=100;floor++)for(int special=0;special<2;special++)
        {
            var s=new GameSaveData{activeMission=new MissionRun{floor=floor,isSpecialMission=special==1}};
            int a=LegacyReward(before,floor,special==1),b=CampaignRules.GemReward(s);test.Require(b>=a,"Gem curve decreased");csv.Row(floor,special==1,a,b,b-a);
        }
    }
    // Exact pre-change GemReward arithmetic, with the checkpoint's authoritative JSON.
    static int LegacyReward(EconomyBalanceRecord b,int floor,bool special) => special?b.gemSpecialBase+floor/b.gemSpecialFloorDivisor:
        floor%10==0?b.gemTenthBase+floor/b.gemTenthFloorDivisor:floor%5==0?b.gemFifthBase+floor/b.gemFifthFloorDivisor:b.gemStandardBase+floor/b.gemStandardFloorDivisor;
    public static void RunBatch()
    {
        try{if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var t=new SimulationAssertions();Directory.CreateDirectory("Docs/Economy/v0.71.0");Run("Docs/Economy/v0.71.0",t);
            File.WriteAllText("Docs/0.71.0/gem-simulation.txt","PASS "+t.Count+" checks; model assumptions, not human timing.\n");UnityEditor.EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);UnityEditor.EditorApplication.Exit(1);}
    }
}
