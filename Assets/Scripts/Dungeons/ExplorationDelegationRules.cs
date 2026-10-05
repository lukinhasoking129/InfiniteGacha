using System;
using System.Collections.Generic;

/// Delegated travel: wallet escrow, unseen journey, immutable seed and exactly-once settlement.
public static class ExplorationDelegationRules
{
    public static int KnownFacts(GameSaveData s,int milestone)
    {
        int count=0;
        if(s.towerFloorRecords!=null)foreach(var floor in s.towerFloorRecords)
            if(floor!=null&&floor.floor>milestone-10&&floor.floor<=milestone)
                count+=Bits(floor.knownConditionMask)+Bits(floor.knownEnemyMask)+(floor.clears>0?1:0);
        if(s.dungeons!=null)foreach(int floor in s.dungeons.informedFloors)if(floor>milestone && floor<=milestone+10)count++;
        return count;
    }
    static int Bits(int n){int c=0;uint v=(uint)n;while(v!=0){v&=v-1;c++;}return c;}
    public static int MaxMinutes(GameSaveData s,int milestone)=>Math.Min(120,DungeonContent.Data.explorationBaseMaxMinutes+
        KnownFacts(s,milestone)*DungeonContent.Data.minutesPerKnownFact);
    public static bool Start(GameSaveData s,int milestone,int team,int minutes,ExplorationFocus focus,
        RankedMaterialKind requested,IReadOnlyList<HeroTravelBudget> budgets,IDungeonClock clock,out string message)
    {
        message=DungeonText.Source("unavailable");
        if(!DungeonActivityRules.Enabled(s)||!ExplorationDungeonRules.IsUnlocked(s,milestone)||ExplorationDungeonRules.IsCompleted(s,milestone)||
            s.dungeons.assignments.Exists(j=>j.milestone==milestone)||team<0||team>=s.partyPresets.Count||
            minutes<DungeonContent.Data.explorationMinMinutes||minutes>MaxMinutes(s,milestone)||!Enum.IsDefined(typeof(ExplorationFocus),focus))return false;
        if(!Array.Exists(DungeonContent.Data.dailyMaterials,k=>k==(int)requested))return false;
        var roster=s.partyPresets[team].heroIds;
        if(roster.Count==0||roster.Count>5||budgets==null||budgets.Count!=roster.Count||DungeonActivityRules.TeamReserved(s,team)||s.partyPresets[team].outOfControl)return false;
        var validated=new List<HeroTravelBudget>();long total=0;
        foreach(string id in roster)
        {
            var h=s.heroes.Find(x=>x!=null&&x.instanceId==id);HeroTravelBudget budget=null;int matches=0;
            foreach(var b in budgets)if(b!=null&&b.heroId==id){budget=b;matches++;}
            if(h==null||!h.isAlive||DailyFarmRules.InMission(s,id)||h.deploymentRefusalActive||h.masterApproval<=10)
            {message=DungeonText.Source("refusal");return false;}
            if(matches!=1||budget.gold<0||budget.gold>DungeonContent.Data.maxBudgetPerHero)return false;
            total+=budget.gold;validated.Add(new HeroTravelBudget {heroId=id,gold=budget.gold});
        }
        if(total>s.gold){message=DungeonText.Source("noGold");return false;}
        long now=DungeonActivityRules.Now(s,clock);int sequence=++s.dungeons.explorationSequence;
        s.dungeons.assignments.Add(new ExplorationAssignment {sequence=sequence,milestone=milestone,region=milestone/10-1,
            minutes=minutes,focus=focus,requestedMaterial=requested,knowledge=KnownFacts(s,milestone),budgets=validated,
            startsTicks=now,endsTicks=now+minutes*TimeSpan.TicksPerMinute,teamName=s.partyPresets[team].name,
            seed=unchecked(s.worldSeed ^ milestone*982451653 ^ sequence*104729)});
        s.gold-=(int)total;message=DungeonText.Source("explorationStarted");return true;
    }
    public static void Complete(GameSaveData s,ExplorationAssignment job)
    {
        if(s.dungeons.reports.Exists(r=>r.sequence==job.sequence))return;
        var returnIds = new List<string>();
        foreach (var budget in job.budgets) returnIds.Add(budget.heroId);
        var returnSnapshot = MissionReturnSummaryRules.Capture(s, returnIds);
        var report=new ExplorationReturnReport {sequence=job.sequence,milestone=job.milestone,region=job.region,
            minutes=job.minutes,returnedTicks=job.endsTicks,teamName=job.teamName,focus=job.focus};
        var random=new DeterministicRandom(job.seed);
        foreach(var budget in job.budgets)
        {
            var h=s.heroes.Find(x=>x!=null&&x.instanceId==budget.heroId);
            var r=new ExplorationHeroReport {heroId=budget.heroId,name=h?.displayName??budget.heroId,outcomeKey="empty"};
            r.spent=budget.gold*random.Range(20,81)/100;r.refunded=budget.gold-r.spent;s.gold+=r.refunded;
            if(h!=null&&h.isAlive)
            {
                int roll=random.Range(0,100);
                if(roll>=DungeonContent.Data.emptyPercent)
                {
                    r.outcomeKey="supplies";
                    r.rare=roll>=100-DungeonContent.Data.rarePercent-Math.Min(5,budget.gold/2000);
                    r.material=r.rare?Rare(job.milestone,random):
                        RankedMaterialRules.FixedRank(job.requestedMaterial)<=RankedMaterialRules.RankForFloor(job.milestone)+1?job.requestedMaterial:RankedMaterialKind.Wood;
                    if(r.rare && Array.Exists(DungeonContent.Data.rareMaterials,k=>k==(int)job.requestedMaterial) &&
                        (int)RankedMaterialRules.FixedRank(job.requestedMaterial)<=Math.Min(7,3+job.milestone/20))r.material=job.requestedMaterial;
                    r.materialCount=1+job.minutes/15+budget.gold/2500;
                    RankedMaterialRules.Add(s,r.material,RankedMaterialRules.FixedRank(r.material),r.materialCount,DungeonText.Source("explorationOrigin"));
                    if(job.focus==ExplorationFocus.Information)
                    {
                        r.information=Math.Min(100,job.milestone+1+random.Range(0,10));
                        if(!s.dungeons.informedFloors.Contains(r.information))s.dungeons.informedFloors.Add(r.information);
                    }
                    if(job.focus==ExplorationFocus.Rest){h.stress=Math.Max(0,h.stress-8);h.morale=Math.Min(100,h.morale+5);h.fatigue=Math.Max(0,h.fatigue-20);r.outcomeKey="rested";}
                    if(job.focus==ExplorationFocus.Experience){r.experience=3+job.minutes/5;CampaignRules.AddExperience(h,r.experience);r.outcomeKey="experience";}
                    int dungeonChance=DungeonContent.Data.innerDungeonPercent+(job.focus==ExplorationFocus.InnerDungeon?DungeonContent.Data.innerFocusBonus:0);
                    // Walking adjacent regions costs part of the allocated journey, rather than teleporting.
                    int region=Math.Max(0,job.region-1+random.Range(0,3));region=Math.Min(Math.Max(0,s.highestTowerFloor/10-1),region);
                    int travelMinutes=Math.Abs(region-job.region)*10;
                    if(job.minutes>travelMinutes && random.Range(0,100)<dungeonChance && random.Range(0,100)<Math.Min(90,35+h.level*2+budget.gold/500))
                    {
                        r.innerDungeonCompleted=true;r.adventStones=1;r.outcomeKey="innerSuccess";
                        r.jewels=1;RankedMaterialRules.Add(s,RankedMaterialKind.UncutJewel,EquipmentRank.D,1,DungeonText.Source("innerOrigin"));
                        r.gold=80+job.milestone*12+random.Range(0,150);r.gems=random.Range(DungeonContent.Data.innerGemMin,DungeonContent.Data.innerGemMax+1);
                        s.gold+=r.gold;s.gems+=r.gems;
                        var stone=RankedMaterialRules.Add(s,RankedMaterialKind.AdventStone,EquipmentRank.C,1,DungeonText.Source("innerOrigin"));
                        stone.reservedForFutureUse=true;s.craftingSequence++;
                        EquipmentInstance equipment=EquipmentGachaRules.CreateCraftedItem(s,EquipmentKind.Weapon,HeroWeapon.Dagger,HeroArmor.None,
                            RankedMaterialRules.RankForFloor(job.milestone),EquipmentRankModifier.Standard,unchecked(job.seed ^ h.visualSeed),h.displayName,DungeonText.Source("innerOrigin"));
                        if(equipment!=null){equipment.origin=DungeonText.Source("innerOrigin");r.equipmentName=equipment.displayName;}
                    }
                    HeroDevelopmentRules.RecordFieldExperience(h,job.focus==ExplorationFocus.Materials?1:0,r.materialCount,unchecked(job.seed ^ h.visualSeed));
                }
            }
            report.heroes.Add(r);
        }
        s.completedExplorationDungeons.Add(job.milestone);s.dungeons.reports.Add(report);
        var receipt = MissionReturnSummaryRules.Complete(s, returnSnapshot, "exploration", job.milestone, true);
        foreach (var heroReport in report.heroes) receipt.refundedGold += heroReport.refunded;
        receipt.gold = Math.Max(0, receipt.gold - receipt.refundedGold);
        // Milestones are finite (ten), so reports can remain intact for the life of the account.
    }
    static RankedMaterialKind Rare(int milestone,DeterministicRandom random)
    {var kinds=DungeonContent.Data.rareMaterials;return (RankedMaterialKind)kinds[random.Range(0,Math.Min(kinds.Length,2+milestone/20))];}
}
