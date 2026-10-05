using System;
using System.Collections.Generic;

/// Fixed roster, abstract gathering/deposit transactions. No concurrent CombatUnit copies.
public static class DailyFarmRules
{
    public static bool Start(GameSaveData s,int team,IDungeonClock clock,out string message)
    {
        message=DungeonText.Source("unavailable");
        if(!DungeonActivityRules.Enabled(s)||!s.tutorialCompleted||s.highestTowerFloor<5||team<0||team>=s.partyPresets.Count)return false;
        if(s.dungeons.farm?.active==true){message=DungeonText.Source("farmAlready");return false;}
        var roster=s.partyPresets[team].heroIds;
        if(roster.Count==0||roster.Count>5||DungeonActivityRules.TeamReserved(s,team))return false;
        var seen=new HashSet<string>();
        foreach(string id in roster)
        {
            var h=s.heroes.Find(x=>x!=null&&x.instanceId==id);
            if(h==null||!h.isAlive||!seen.Add(id)||InMission(s,id)||h.masterApproval<=10 || h.deploymentRefusalActive)
            {message=DungeonText.Source("refusal");return false;}
        }
        if(s.partyPresets[team].outOfControl)return false;
        s.dungeons.farm=new DailyFarmState {active=true,teamIndex=team,sequence=++s.dungeons.farmSequence,
            heroIds=new List<string>(roster),nextTicks=DungeonActivityRules.Now(s,clock)+TimeSpan.TicksPerMinute*DungeonContent.Data.farmMinutes};
        message=DungeonText.Source("farmStarted");return true;
    }
    public static bool InMission(GameSaveData s,string id)=>s.activeMission?.heroes?.Exists(u=>u!=null&&u.id==id)==true;
    public static bool Stop(GameSaveData s,IDungeonClock clock,out string message)
    {
        message=DungeonText.Source("farmStopped");
        if(s?.dungeons?.farm?.active!=true)return false;
        Accrue(s,DungeonActivityRules.Now(s,clock));s.dungeons.farm.active=false;return true;
    }
    public static bool Accrue(GameSaveData s,long now)
    {
        var farm=s.dungeons.farm;if(farm==null||!farm.active||now<farm.nextTicks)return false;
        long interval=TimeSpan.TicksPerMinute*DungeonContent.Data.farmMinutes;
        long earliest=now-TimeSpan.TicksPerHour*DungeonContent.Data.catchupHours;
        // Discard excess absence, never compress it into free extra cycles.
        if(farm.nextTicks<earliest)farm.nextTicks+=((earliest-farm.nextTicks+interval-1)/interval)*interval;
        bool changed=false;
        while(farm.active && farm.nextTicks<=now)
        {
            // Validate the WHOLE roster before awarding any hero progress.
            foreach(string id in farm.heroIds)
            {
                var hero=s.heroes.Find(x=>x!=null&&x.instanceId==id);
                if(hero==null||!hero.isAlive||InMission(s,id)||hero.deploymentRefusalActive||hero.masterApproval<=10)
                {farm.active=false;changed=true;break;}
            }
            if(!farm.active)break;
            int key=DungeonActivityRules.Day(farm.nextTicks),cargo=0;
            var random=new DeterministicRandom(unchecked(s.worldSeed ^ farm.sequence*7919 ^ farm.cycles*104729 ^ key));
            foreach(string id in farm.heroIds)
            {
                var h=s.heroes.Find(x=>x!=null&&x.instanceId==id);
                int collected=DungeonContent.Data.farmCargoPerHero+random.Range(0,2);
                cargo+=collected;
                HeroDevelopmentRules.RecordFieldExperience(h,0,collected,unchecked(s.worldSeed ^ h.visualSeed ^ farm.cycles*3571));
                CampaignRules.AddExperience(h,DungeonContent.Data.farmExperiencePerHero);
            }
            if(farm.active)
            {
                var material=DungeonActivityRules.Material(s,false,key);
                RankedMaterialRules.Add(s,material,RankedMaterialRules.FixedRank(material),cargo,DungeonText.Source("farmOrigin"));
                s.nexusMaterials+=cargo*BalanceCatalog.Economy.dailyCargoMaterialMultiplier;
                s.gold+=cargo*10;
                if(SettlementRules.Enabled(s))s.settlement.wheatStock+=Math.Max(1,cargo/3);
                int gems=DungeonActivityRules.PayGems(s,false,key,GemIncomeRules.Data.farmGemsPerCycle);s.gems+=gems;farm.gemsEarned+=gems;
                farm.materialsDelivered+=cargo;farm.cycles++;
            }
            farm.nextTicks+=interval;changed=true;
        }
        return changed;
    }
}
