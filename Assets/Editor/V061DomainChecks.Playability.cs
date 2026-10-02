using System;
using System.Collections.Generic;
using System.IO;

public static partial class V061DomainChecks
{
    static void GatheringBots()
    {
        var passing=new MissionRun {isDailyDungeon=true,dungeon=new DungeonRunState {version=1},mapHalfWidth=30,mapHalfDepth=22};
        var a=new CombatUnit {hp=100};var b=new CombatUnit {hp=100,x=.8f};passing.heroes.Add(a);passing.heroes.Add(b);
        float ax=10,az=0,bx=-10,bz=0;
        DungeonGatheringMovement.AvoidCollector(passing,a,ref ax,ref az);
        DungeonGatheringMovement.AvoidCollector(passing,b,ref bx,ref bz);
        Check(az<0 && bz>0,"Opposing collectors cannot pass each other");
        passing.dungeon.version=0;ax=10;az=0;DungeonGatheringMovement.AvoidCollector(passing,a,ref ax,ref az);
        Check(ax==10 && az==0,"Legacy movement was altered");
        var report=new List<string>{"weekly,seed,ticks,delivered,target,outcome"};
        foreach(bool weekly in new[]{false,true})
        {
            var s=Fixture();var clock=new Clock();s.partyPresets[1].heroIds.Clear();
            s.partyHeroIds.Clear();for(int i=0;i<5;i++)
            {
                var h=s.heroes[i];h.strength=h.resistance=h.intelligence=60;h.maxHealth=h.currentHealth=300;h.level=20;
                s.partyHeroIds.Add(h.instanceId);
            }
            Check(DungeonActivityRules.Start(s,weekly,clock,out string m),"Gather bot start "+m);
            var run=s.activeMission;run.briefingAcknowledged=true;int ticks=0;
            Check(Math.Abs(run.stageCenterX)<=run.mapHalfWidth && Math.Abs(run.stageCenterZ)<=run.mapHalfDepth,"Gathering stage outside terrain");
            foreach(var obstacle in run.tacticalObstacles)
            {
                float radius=DungeonGatheringLayout.Radius(obstacle);
                Check(Math.Abs(obstacle.x)+radius<run.mapHalfWidth && Math.Abs(obstacle.z)+radius<run.mapHalfDepth,"Gathering obstacle outside terrain");
                foreach(var resource in run.dailyResources)
                {
                    float dx=resource.x-obstacle.x,dz=resource.z-obstacle.z;
                    Check(dx*dx+dz*dz>(radius+1.2f)*(radius+1.2f),"Resource spawned inside blocker");
                }
            }
            while(run.phase==MissionPhase.Active && ticks<18000)
            {MissionSimulation.Step(run,.1f,0,0,false,false,true);ticks++;}
            report.Add(weekly+","+run.seed+","+ticks+","+run.dailyMaterialDelivered+","+run.dailyMaterialTarget+","+run.phase);
            Directory.CreateDirectory("Docs/0.61.0");File.WriteAllLines("Docs/0.61.0/gathering-bots.csv",report);
            Check(run.phase==MissionPhase.Victory && run.dailyMaterialDelivered>=run.dailyMaterialTarget,"Gathering bot cannot finish "+weekly+" / "+run.lastEvent);
            int gemReward=weekly?Math.Min(DungeonContent.Data.weeklyClearGems,DungeonContent.Data.weeklyGemCap):Math.Min(DungeonContent.Data.dailyClearGems,DungeonContent.Data.dailyGemCap);
            Check(CampaignRules.SettleMission(s,out _) && s.gems==100+gemReward,"Gather bot settlement incorrect");
        }
    }
}
