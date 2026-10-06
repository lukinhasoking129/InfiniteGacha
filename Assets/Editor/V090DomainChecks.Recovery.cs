using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V090DomainChecks
{
    public static void RecoveryBatch()
    {
        try
        {
            Require(GameSaveService.IsValidationSession,"Validation session required");checks=0;
            using(var context=new SimulationContext())
            {
                var s=SimulationContext.Fresh(90001);context.Use(s);s.highestTowerFloor=5;
                var h=CampaignSimulation.MakeParty(s,1,2,10)[0];s.partyHeroIds.Add(h.instanceId);
                for(int attempt=0;attempt<3;attempt++)
                {
                    Require(CampaignRules.StartDailyDungeon(s,out _),"Daily entry failed");
                    int gold=s.gold,gems=s.gems,materials=s.nexusMaterials,xp=h.experience,duty=h.squadDutyExperience;
                    MissionSimulation.Retreat(s.activeMission);
                    Require(CampaignRules.SettleMission(s,out _),"Daily exit failed");
                    Require(s.gold==gold&&s.gems==gems&&s.nexusMaterials==materials,"Empty exit minted currency/material");
                    Require(h.experience==xp&&h.squadDutyExperience==duty,"Empty exit minted XP/duty");
                    Require(!CampaignRules.SettleMission(s,out _),"Double settlement accepted");
                }
                Require(CampaignRules.StartDailyDungeon(s,out _),"Cargo entry failed");
                s.activeMission.dailyMaterialDelivered=3;int prior=s.gold;
                MissionSimulation.Retreat(s.activeMission);Require(CampaignRules.SettleMission(s,out _),"Delivered exit failed");
                Require(s.gold-prior==60,"Legitimate cargo payout changed");
                foreach(bool exploration in new[]{false,true})foreach(bool victory in new[]{false,true})for(int delivered=0;delivered<=12;delivered++)
                {
                    var r=new MissionRun{isDailyDungeon=!exploration,isExplorationDungeon=exploration,dailyMaterialDelivered=delivered,explorationMilestoneFloor=10};
                    int expected=delivered*(exploration?35:20)+(victory?(exploration?800:90):0);
                    Require(DungeonSettlementRewards.Gold(r,victory)==expected,"Cargo/victory regression");
                }
            }
            var save=new GameSaveData{tutorialCompleted=true,gold=0,gems=0};save.heroes.Clear();
            Require(!CampaignRecoveryRules.CanRecruit(save),"Empty balance permits pull");
            Require(CampaignRecoveryRules.Hint(save).Length>0,"All-dead state invisible");
            save.gold=GachaUI.StandardCost;Require(CampaignRecoveryRules.CanRecruit(save),"Affordable pull blocked");
            var a=new HeroInstance{instanceId="a",isAlive=true,starGrade=1,deploymentRefusalActive=true,deploymentDemandType="Rival",deploymentDemandHeroId="b"};
            var b=new HeroInstance{instanceId="b",isAlive=true,starGrade=1};
            save.heroes.Add(a);save.heroes.Add(b);save.partyPresets=new List<PartyPresetState>{new PartyPresetState{heroIds=new List<string>{"a","b"}},new PartyPresetState()};
            save.partyHeroIds=new List<string>{"a","b"};HeroDeploymentRules.ResolveAllTeamControl(save);
            Require(a.deploymentRefusalActive,"Rival in same team waived");
            save.partyHeroIds.Remove("b");save.partyPresets[0].heroIds.Remove("b");save.partyPresets[1].heroIds.Add("b");
            HeroDeploymentRules.ResolveAllTeamControl(save);Require(!a.deploymentRefusalActive&&b.isAlive,"Separating rivals did not satisfy demand");
            a.deploymentRefusalActive=true;a.deploymentDemandType="Trust";a.deploymentDemandTarget=108;a.masterApproval=100;
            HeroDeploymentRules.ResolveAllTeamControl(save);Require(!a.deploymentRefusalActive,"Impossible historical trust target retained");
            a.deploymentRefusalActive=true;a.deploymentDemandType="Trust";a.deploymentDemandTarget=53;a.masterApproval=52;
            HeroDeploymentRules.ResolveAllTeamControl(save);Require(a.deploymentRefusalActive,"Real trust target waived");
            Directory.CreateDirectory("Docs/0.90.0");File.WriteAllText("Docs/0.90.0/recovery-result.txt","PASS "+checks+"; empty exit 3x, cargo/victory, idempotence, rival teams and bounded trust. NOT a 1–100 campaign proof.\n");
            Debug.Log("V090_RECOVERY_PASS "+checks);Done();
        }
        catch(Exception e){Fail(e);}
    }
}
