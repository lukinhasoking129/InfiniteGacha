using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V061DomainChecks
{
    public sealed class Clock : IDungeonClock
    {public DateTime now=new DateTime(2026,9,28,0,0,0,DateTimeKind.Utc);public DateTime UtcNow=>now;}
    static int checks;
    static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    public static GameSaveData Fixture(int count=6)
    {
        var s=V060DomainChecks.Fixture(count);s.highestTowerFloor=20;s.tutorialCompleted=true;s.gold=100000;s.gems=100;
        foreach(var h in s.heroes){h.isAlive=true;h.currentHealth=h.maxHealth;h.masterApproval=90;h.courage=90;h.summoningAcceptance=90;h.fatigue=0;h.deploymentRefusalActive=false;}
        s.partyPresets[0].heroIds.Add(s.heroes[0].instanceId);s.partyPresets[0].heroIds.Add(s.heroes[1].instanceId);
        s.partyPresets[1].heroIds.Add(s.heroes[2].instanceId);s.partyPresets[1].heroIds.Add(s.heroes[3].instanceId);
        s.partyHeroIds=s.partyPresets[0].heroIds;s.Upgrade();DungeonActivityRules.Install(s);return s;
    }
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolation flag required");
            checks=0;V061ContentBuildGate.Validate();Rotation();Migration();Farm();Exploration();Safety();Economy();GatheringBots();
            Directory.CreateDirectory("Docs/0.61.0");File.WriteAllText("Docs/0.61.0/domain-checks.txt","PASS "+checks+"\nUTC rotation, wallet escrow, returns, farm coexistence, migration, safety and economy.\n");
            Debug.Log("V061_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Rotation()
    {
        var s=Fixture();var clock=new Clock();int rng=s.randomState;
        int day=DungeonActivityRules.Rotation(s,false,clock),week=DungeonActivityRules.Rotation(s,true,clock);
        Check(week==DungeonActivityRules.Week(clock.now.Ticks),"Week anchor wrong");
        var types=new HashSet<DailyDungeonType>();
        for(int i=0;i<5;i++)
        {
            int key=day+i;var proxy=DungeonActivityRules.RotationSave(s,false,key);types.Add(DailyDungeonRules.TypeForDay(proxy));
            var a=new MissionRun{heroes=new List<CombatUnit>(),enemies=new List<CombatUnit>(),seed=42};
            var b=new MissionRun{heroes=new List<CombatUnit>(),enemies=new List<CombatUnit>(),seed=42};
            DungeonActivityRules.Configure(a,s,false,key);DungeonActivityRules.Configure(b,s,false,key);
            Check(JsonUtility.ToJson(a)==JsonUtility.ToJson(b),"Same date changed dungeon");
            Check(a.dailyMaterialKind!=RankedMaterialKind.AdventStone && a.dailyMaterialRank==RankedMaterialRules.FixedRank(a.dailyMaterialKind),"Material rank identity broken");
        }
        Check(types.Count==5,"Missing daily type");clock.now=clock.now.AddDays(6).AddHours(23);
        for(int i=0;i<30;i++)Check(DungeonActivityRules.Material(s,false,day+i)!=DungeonActivityRules.Material(s,false,day+i+1),"Material repeated tomorrow");
        Check(DungeonActivityRules.Rotation(s,true,clock)==week,"Week changed before Monday");
        clock.now=clock.now.AddHours(1);Check(DungeonActivityRules.Rotation(s,true,clock)==week+1,"Monday did not rotate");
        long top=s.dungeons.clockHighWaterTicks;clock.now=clock.now.AddDays(-9);
        Check(DungeonActivityRules.Now(s,clock)==top,"Clock rollback duplicated entitlement");
        Check(s.randomState==rng,"Rotation consumed campaign RNG");
        s=Fixture();s.highestTowerFloor=19;Check(!DungeonActivityRules.Start(s,true,new Clock(),out _),"Weekly unlocked below20");
        s.highestTowerFloor=20;Check(DungeonActivityRules.Start(s,true,new Clock(),out string m),"Weekly start failed "+m);
        Check(s.activeMission.dungeon.weekly && s.activeMission.dailyMaterialTarget>=12 && !s.activeMission.isSpecialMission,"Weekly not enhanced safe gathering");
    }
    static void Migration()
    {
        var s=Fixture();s.dungeons=null;s.saveVersion=44;string before=JsonUtility.ToJson(s);DungeonActivityRules.Install(s);
        var legacy=JsonUtility.FromJson<GameSaveData>(before);DungeonActivityRules.Install(legacy);
        Check(DungeonActivityRules.Enabled(legacy) && legacy.gold==100000 && legacy.heroes.Count==6,"Serialized empty legacy shell was not migrated");
        var populated=new GameSaveData {dungeons=new DungeonAccountState {rulesVersion=0,explorationSequence=3}};
        DungeonActivityRules.Install(populated);Check(populated.dungeons.explorationSequence==3,"Malformed populated state was overwritten");
        var d=s.dungeons;s.dungeons=null;Check(JsonUtility.ToJson(s)==before,"Install touched progress");s.dungeons=d;
        string installed=JsonUtility.ToJson(s);DungeonActivityRules.Install(s);Check(installed==JsonUtility.ToJson(s),"Install not idempotent");
        s=JsonUtility.FromJson<GameSaveData>(installed);s.Upgrade();Check(s.dungeons.rulesVersion==1 && s.heroes.Count==6 && s.gold==100000,"Old save lost progress");
        var future=new GameSaveData {dungeons=new DungeonAccountState {rulesVersion=2}};before=JsonUtility.ToJson(future);DungeonActivityRules.Install(future);Check(before==JsonUtility.ToJson(future),"Future rules downgraded");
        var stone=RankedMaterialRules.Add(s,RankedMaterialKind.AdventStone,EquipmentRank.C,2,"test");Check(stone.reservedForFutureUse,"Advent not marked future");
        s=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));s.Upgrade();Check(RankedMaterialRules.Count(s,RankedMaterialKind.AdventStone,EquipmentRank.C)==2,"Advent lost on reload");
        Check(!RankedMaterialRules.TryConsume(s,RankedMaterialKind.AdventStone,EquipmentRank.C,1,out _),"Future-only stone consumed");
        var craft=new EquipmentCraftingRequest {kind=EquipmentKind.Weapon,weapon=HeroWeapon.Dagger,primaryMaterialKind=RankedMaterialKind.AdventStone};
        Check(!EquipmentCraftingRules.CanBegin(s,craft,out _,out _),"Advent allowed in crafting");
        Check(!MagicFacilityRules.CanBegin(s,new PotionCraftingRequest {primaryMaterial=RankedMaterialKind.AdventStone},out _,out _),"Advent allowed in alchemy");
        string root=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"Low/DefaultCompany/InfiniteGacha/";
        var report=new List<string>();foreach(string name in new[]{"infinite_gacha_save.json","infinite_gacha_save.backup.json"})
        {
            string path=Path.Combine(root,name);if(!File.Exists(path))continue;
            var personal=JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));before=JsonUtility.ToJson(personal);DungeonActivityRules.Install(personal);
            Check(DungeonActivityRules.Enabled(personal),"Personal legacy clone did not enable dungeon cohort");
            personal.dungeons=null;Check(before==JsonUtility.ToJson(personal),"Read-only personal clone lost progress");
            report.Add(name+": all campaign fields preserved; source opened read-only, never saved.");
        }
        Directory.CreateDirectory("Docs/0.61.0");File.WriteAllLines("Docs/0.61.0/migration-readonly.txt",report);
    }
    static void Farm()
    {
        var s=Fixture();var clock=new Clock();s.nexusBuildings[0].chiefWorkerId=s.heroes[2].instanceId;
        Check(DailyFarmRules.Start(s,1,clock,out string m),"Farm start: "+m);int rng=s.randomState;
        Check(s.nexusBuildings[0].chiefWorkerId==s.heroes[2].instanceId,"Worker removed from job");
        Check(!CampaignRules.Train(s,s.heroes[2].instanceId,TrainingFocus.WeaponUse,out _),"Away hero trained");
        var party=new List<HeroInstance>{s.heroes[0],s.heroes[1]};s.activeMission=MissionSimulation.Create(party,61,2,s,false);
        int hash=MissionReplayRules.Checksum(s.activeMission);clock.now=clock.now.AddMinutes(60);
        Check(DungeonActivityRules.Accrue(s,clock),"Farm did not accrue while Tower open");
        Check(s.dungeons.farm.cycles==4 && s.dungeons.farm.materialsDelivered>=16,"Farm transactions missing");
        Check(s.gems==104,"Daily gem cap not four");Check(s.randomState==rng && MissionReplayRules.Checksum(s.activeMission)==hash,"Farm mutated Tower/RNG");
        int gold=s.gold;Check(!DungeonActivityRules.Accrue(s,clock)&&s.gold==gold,"Same timestamp double paid");
        var clone=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));clone.Upgrade();DungeonActivityRules.Accrue(clone,clock);
        Check(clone.gold==s.gold && clone.dungeons.farm.cycles==4,"Reload double paid farm");
        Check(DailyFarmRules.Stop(s,clock,out _)&&!DungeonActivityRules.IsReserved(s,s.heroes[2].instanceId),"Farm roster not released");
        s=Fixture();clock=new Clock();Check(DailyFarmRules.Start(s,0,clock,out _),"Second farm fixture");
        Check(!CampaignRules.StartMission(s,out _),"Farm group entered Tower");clock.now=clock.now.AddDays(30);DungeonActivityRules.Accrue(s,clock);
        Check(s.dungeons.farm.cycles<=33,"Offline catch-up unbounded");
    }
    public static List<HeroTravelBudget> Budgets(GameSaveData s,int team,int amount)
    {var list=new List<HeroTravelBudget>();foreach(string id in s.partyPresets[team].heroIds)list.Add(new HeroTravelBudget{heroId=id,gold=amount});return list;}
    static void Exploration()
    {
        var s=Fixture();var clock=new Clock();int max=ExplorationDelegationRules.MaxMinutes(s,10);
        var floor=TowerRules.Record(s,4,true);floor.knownConditionMask=3;floor.knownEnemyMask=1;
        Check(ExplorationDelegationRules.MaxMinutes(s,10)>max,"Knowledge failed to extend duration");
        int rng=s.randomState;
        Check(ExplorationDelegationRules.Start(s,10,1,5,ExplorationFocus.Materials,RankedMaterialKind.Wood,Budgets(s,1,100),clock,out string m),"Delegate failed "+m);
        Check(s.gold==99800 && DungeonActivityRules.TeamReserved(s,1),"Wallet escrow/reservation failed");
        Check(!ExplorationDelegationRules.Start(s,10,0,5,ExplorationFocus.Rest,RankedMaterialKind.Wood,Budgets(s,0,0),clock,out _),"Same milestone duplicated");
        var clone=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));clone.Upgrade();clock.now=clock.now.AddMinutes(5);
        DungeonActivityRules.Accrue(s,clock);DungeonActivityRules.Accrue(clone,clock);
        Check(JsonUtility.ToJson(s.dungeons.reports[0])==JsonUtility.ToJson(clone.dungeons.reports[0]) && s.gold==clone.gold && s.gems==clone.gems &&
            RankedMaterialRules.TotalQuantity(s)==RankedMaterialRules.TotalQuantity(clone),"Seed outcome changed across restart");
        Check(s.randomState==rng && s.completedExplorationDungeons.Contains(10)&&s.dungeons.reports.Count==1,"Return not persisted or RNG touched");
        Check(!DungeonActivityRules.TeamReserved(s,1),"Return did not release roster");
        int gold=s.gold;DungeonActivityRules.Accrue(s,clock);Check(s.gold==gold && s.dungeons.reports.Count==1,"Return repeated");
        bool empty=false,rare=false,inner=false,info=false;
        var records=new List<string>{"seed,empty,rare,inner,gems,materials,gold"};
        for(int seed=1;seed<=240;seed++)
        {
            s=Fixture();s.worldSeed=seed;clock=new Clock();
            var f=(ExplorationFocus)(seed%5);Check(ExplorationDelegationRules.Start(s,10,0,30,f,RankedMaterialKind.Wood,Budgets(s,0,500),clock,out _),"Sample start");
            clock.now=clock.now.AddMinutes(30);DungeonActivityRules.Accrue(s,clock);
            var report=s.dungeons.reports[0];int gems=0,mat=0;bool e=false,r=false,d=false;
            foreach(var h in report.heroes){e|=h.materialCount==0;r|=h.rare;d|=h.innerDungeonCompleted;gems+=h.gems;mat+=h.materialCount;info|=h.information>0;Check(h.spent+h.refunded==500,"Wallet conservation failed");
                if(h.innerDungeonCompleted)Check(h.adventStones==1&&h.jewels==1&&!string.IsNullOrEmpty(h.equipmentName),"Inner dungeon lacks treasure");}
            empty|=e;rare|=r;inner|=d;records.Add(seed+","+e+","+r+","+d+","+gems+","+mat+","+s.gold);
        }
        Check(empty&&rare&&inner&&info,"Outcome bank lacks empty/rare/dungeon/info");
        Directory.CreateDirectory("Docs/Economy/v0.61.0");File.WriteAllLines("Docs/Economy/v0.61.0/exploration-sample.csv",records);
    }
    static void Safety()
    {
        var s=Fixture();var clock=new Clock();Check(DungeonActivityRules.Start(s,false,clock,out _),"Daily safety setup");
        var run=s.activeMission;run.phase=MissionPhase.Defeat;MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.Hemorrhage);
        Check(CampaignRules.SettleMission(s,out _)&&s.heroes[0].isAlive && s.heroMemorials.Count==0,"Daily death became permanent");
        s=Fixture();s.activeMission=MissionSimulation.Create(new List<HeroInstance>{s.heroes[0]},11,2,s,false);
        run=s.activeMission;run.mortalityRulesVersion=1;run.phase=MissionPhase.Defeat;MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.FatalWound);
        Check(CampaignRules.SettleMission(s,out _)&&!s.heroes[0].isAlive,"Tower mortality weakened");
    }
    static void Economy()
    {
        var s=Fixture();int day=DungeonActivityRules.Day(new Clock().now.Ticks);int paid=0;
        for(int i=0;i<1000;i++)paid+=DungeonActivityRules.PayGems(s,false,day,4);
        Check(paid==4,"Repeated clears exceed daily budget");paid=0;
        for(int i=0;i<1000;i++)paid+=DungeonActivityRules.PayGems(s,true,day/7,20);
        Check(paid==20,"Repeated weekly clears exceed budget");
        Check(DungeonActivityRules.PayGems(s,false,day+1,4)==4 && DungeonActivityRules.PayGems(s,true,day/7+1,20)==20,"Next date entitlement unavailable");
        foreach(float dpi in new[]{160f,320f,480f})foreach(float scale in new[]{.667f,1f,1.4f})
            Check(72*DungeonManagementView.MobileSizing(dpi,scale)*scale/dpi*160>=47.99f,"Mobile target below48dp");
    }
}
