using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V071DomainChecks
{
    static int checks;
    static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            V071ContentValidation.Validate(); Matrix(); Transactions(); Gems(); Migration();
            Directory.CreateDirectory("Docs/0.71.0");File.WriteAllText("Docs/0.71.0/domain-results.json",JsonUtility.ToJson(new Result{passed=true,checks=checks},true));
            Debug.Log("V071_PASS "+checks);EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    [Serializable] public sealed class Result {public bool passed;public int checks;}
    public static GameSaveData Fixture(NexusBuildingType type,int level,bool worker)
    {
        var s=new GameSaveData{worldSeed=71012,gold=1000000,gems=0,tutorialCompleted=true,featRulesVersion=2};
        s.nexusBuildings=new List<NexusBuildingState>{new NexusBuildingState{instanceId="production",type=type,level=level}};
        s.heroes=new List<HeroInstance>();s.equipmentInventory=new List<EquipmentInstance>();
        if(worker)
        {
            var h=new HeroInstance{instanceId="artisan",displayName="Artífice",profession="alquimista cozinheiro",isAlive=true,aptitudes=new List<HeroAptitudeInstance>()};
            foreach(var a in new[]{HeroAptitudeType.Smithing,HeroAptitudeType.Carpentry,HeroAptitudeType.Herbalism,HeroAptitudeType.Cooking})h.aptitudes.Add(new HeroAptitudeInstance{type=a,level=10});
            s.heroes.Add(h);s.nexusBuildings[0].chiefWorkerId=h.instanceId;
        }
        RankedMaterialRules.EnsureTestStock(s,10000);return s;
    }
    static void Matrix()
    {
        using(var csv=new SimulationCsv("Docs/0.71.0/production-ceilings.csv","facility","level","worker","mode","difficulty","ceiling","available","material","skill"))
        foreach(int t in ProductionRankRules.Data.facilities)for(int level=1;level<=10;level++)for(int w=0;w<2;w++)for(int mode=0;mode<2;mode++)for(int diff=0;diff<5;diff++)
        {
            var type=(NexusBuildingType)t;var s=Fixture(type,level,w==1);var b=s.nexusBuildings[0];
            var cap=ProductionRankRules.Limit(b,w*10,(CraftingMode)mode,(CraftingDifficulty)diff,7);
            Check(cap<=EquipmentRank.Z,"Cap overflow");
            if(level==1 && w==0)Check(cap<=EquipmentRank.D,"Lv1 without artisan bypass");
            bool interactive=type==NexusBuildingType.Smithy||type==NexusBuildingType.Carpentry||type==NexusBuildingType.EquipmentWorkshop||type==NexusBuildingType.AlchemyLaboratory||type==NexusBuildingType.MagicHall;
            csv.Row(type,level,w==1,(CraftingMode)mode,(CraftingDifficulty)diff,cap,interactive||mode==0,"Z ceiling probe",w*10);
            if(type==NexusBuildingType.Smithy||type==NexusBuildingType.Carpentry||type==NexusBuildingType.EquipmentWorkshop)
            {
                var r=new EquipmentCraftingRequest{kind=EquipmentKind.Weapon,weapon=type==NexusBuildingType.Carpentry?HeroWeapon.Bow:HeroWeapon.Sword,
                    primaryMaterialKind=RankedMaterialKind.StarMetal,secondaryMaterialKind=RankedMaterialKind.DragonScale,mode=(CraftingMode)mode,difficulty=(CraftingDifficulty)diff};
                Check(EquipmentCraftingRules.Preview(s,r).rankCeiling==cap,"Equipment preview cap drift");
                EquipmentCraftingResult result;
                if(mode==1){Check(EquipmentCraftingRules.TryBeginManual(s,r,out var session,out string m),"Manual start "+m);result=EquipmentCraftingRules.CompleteManual(s,session,session.targetSteps,true,true);}
                else {Check(EquipmentCraftingRules.TryAutomatic(s,r,out result),"Auto start");}
                Check(result.item==null || result.item.rank<=cap,"Equipment exceeded cap");
                Check(result.item==null || result.item.rank<cap || result.item.rankModifier<=EquipmentRankModifier.Standard,"Suffix bypassed cap");
            }
            if(type==NexusBuildingType.AlchemyLaboratory||type==NexusBuildingType.MagicHall)
            {
                var r=new PotionCraftingRequest{primaryMaterial=RankedMaterialKind.StarMetal,catalyst=RankedMaterialKind.DragonScale,mode=(CraftingMode)mode,difficulty=(CraftingDifficulty)diff};
                Check(MagicFacilityRules.Preview(s,r).rankCeiling==cap,"Potion preview drift");
                if(mode==1){Check(MagicFacilityRules.TryBeginManual(s,r,out var session,out _),"Potion start");MagicFacilityRules.CompleteManual(s,session,session.targetSteps,true,true);}
                else Check(MagicFacilityRules.TryAutomatic(s,r,out _),"Auto potion start");
                foreach(var p in s.potions)Check(p.rank<=cap,"Potion cap bypass");
            }
            if(type==NexusBuildingType.Refectory)Check(ProductionRankRules.FoodQuality(b,w*10,100)<=1+(int)cap*2,"Food quality cap");
            if(type==NexusBuildingType.ReinforcementFacility && cap<EquipmentRank.Z)
            {
                var item=EquipmentGachaRules.CreateCraftedItem(s,EquipmentKind.Weapon,HeroWeapon.Sword,HeroArmor.None,cap,EquipmentRankModifier.Standard,719,"","");
                item.enhancementLevel=8;int gold=s.gold;
                Check(!EquipmentGachaRules.TryRankUp(s,item.instanceId,out _) && item.rank==cap && s.gold==gold,"Reinforcement bypass/spent rejected ascent");
            }
        }
    }
    static void Transactions()
    {
        var s=Fixture(NexusBuildingType.Smithy,1,false);
        var r=new EquipmentCraftingRequest{kind=EquipmentKind.Weapon,weapon=HeroWeapon.Sword,mode=CraftingMode.Manual,difficulty=CraftingDifficulty.UltraInferno,
            primaryMaterialKind=RankedMaterialKind.StarMetal,secondaryMaterialKind=RankedMaterialKind.DragonScale};
        Check(EquipmentCraftingRules.TryBeginManual(s,r,out var session,out _),"Example unavailable");
        var item=EquipmentCraftingRules.CompleteManual(s,session,session.targetSteps,true,true).item;
        Check(item.rank==EquipmentRank.D && item.rankModifier==EquipmentRankModifier.Standard,"Owner example must stop at plain D");
        var other=new NexusBuildingState{type=NexusBuildingType.Carpentry,level=10,chiefWorkerId="artisan"};s.nexusBuildings.Add(other);s.heroes=Fixture(NexusBuildingType.Carpentry,10,true).heroes;
        Check(ProductionRankRules.WorkerSkill(s,s.nexusBuildings[0],HeroAptitudeType.Smithing,out _)==0,"Worker from another installation leaked");
        s=Fixture(NexusBuildingType.ReinforcementFacility,1,false);var relic=new EquipmentInstance{instanceId="oldZ",rank=EquipmentRank.Z,rankVersion=1};s.equipmentInventory.Add(relic);
        int gold=s.gold;Check(!EquipmentGachaRules.TryRankUp(s,relic.instanceId,out _) && relic.rank==EquipmentRank.Z && s.gold==gold,"Existing Z changed");
        s=Fixture(NexusBuildingType.Carpentry,1,false);Check(CargoItemRules.TryCraftLeatherWaistBag(s,out _),"Bag creation");Check(s.cargoItems[0].rank<=EquipmentRank.F,"Bag bypass");
        s=Fixture(NexusBuildingType.Smithy,10,true);s.activeMission=new MissionRun{heroes=new List<CombatUnit>{new CombatUnit{id="artisan"}}};
        Check(ProductionRankRules.WorkerSkill(s,s.nexusBuildings[0],HeroAptitudeType.Smithing,out _)==0,"Deployed worker raises cap");
        s.activeMission=null;DungeonActivityRules.Install(s);s.dungeons.farm=new DailyFarmState{active=true,heroIds=new List<string>{"artisan"}};
        Check(ProductionRankRules.WorkerSkill(s,s.nexusBuildings[0],HeroAptitudeType.Smithing,out _)==0 && s.nexusBuildings[0].chiefWorkerId=="artisan","Farm worker is absent but must keep job");
        Check(ProductionRankRules.Limit(s.nexusBuildings[0],1,CraftingMode.Manual,CraftingDifficulty.UltraInferno,7)==EquipmentRank.D,"Novice aptitude cap bypass");
        Check(ProductionRankRules.Limit(s.nexusBuildings[0],10,CraftingMode.Manual,CraftingDifficulty.UltraInferno,0)==EquipmentRank.E,"Cheap material cap bypass");
        s=Fixture(NexusBuildingType.Refectory,1,true);var cook=s.heroes[0];cook.morale=10;cook.fatigue=cook.stress=80;
        Check(NexusEconomyRules.TryCookMeal(s,out _),"Funded cooking failed");
        Check(cook.morale==24 && cook.fatigue==60 && cook.stress==66,"Cooking exceeded lv1 artisan quality 3");
    }
    static void Gems()
    {
        var s=Fixture(NexusBuildingType.Smithy,1,false);int seed=s.randomState;
        Check(GemIncomeRules.Contract(20)==22 && GemIncomeRules.Contract(100)==30,"Contract curve");
        int reward=GemIncomeRules.FeatReward(FeatRules.Find("first_clear"));FeatRules.Record(s,null,"account:firstClear",1,31);int gems=s.gems;
        Check(gems==reward,"Account award absent");FeatRules.Record(s,null,"account:firstClear",100,31);Check(s.gems==gems,"Feat paid twice");
        var hero=new HeroInstance{instanceId="combatant",isAlive=true};FeatRules.Record(s,hero,"kill:Goblins",100,31);Check(s.gems==gems,"Per-hero gem farm");
        DungeonActivityRules.Install(s);int paid=0;for(int i=0;i<100;i++)paid+=DungeonActivityRules.PayGems(s,false,710,24);
        Check(paid==24,"Daily cap");paid=0;for(int i=0;i<100;i++)paid+=DungeonActivityRules.PayGems(s,true,100,84);Check(paid==84,"Weekly cap");
        Check(s.randomState==seed,"Reward RNG consumed");
    }
    static void Migration()
    {
        var s=V070DomainChecks.Fixture();s.gold=98765;s.gems=4321;var old=EquipmentGachaRules.CreateCraftedItem(s,EquipmentKind.Weapon,HeroWeapon.Sword,HeroArmor.None,EquipmentRank.Z,EquipmentRankModifier.Standard,71,"","");
        string before=JsonUtility.ToJson(s);var copy=JsonUtility.FromJson<GameSaveData>(before);copy.Upgrade();
        Check(copy.gold==98765 && copy.gems==4321 && copy.equipmentInventory.Find(x=>x.instanceId==old.instanceId).rank==EquipmentRank.Z,"Migration lowered old loot/balance");
        Check(JsonUtility.ToJson(s)==before,"Source save mutated");
    }
}
