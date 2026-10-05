using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V084DomainChecks
{
    static int checks;
    public sealed class Clock : IDungeonClock
    {
        public DateTime now=new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc);
        public DateTime UtcNow=>now;
    }
    static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    public static GameSaveData Fixture()
    {
        var s=V061DomainChecks.Fixture();s.ftue=null;s.story=null;s.returnLoop=null;
        s.dungeons.clockHighWaterTicks=0;s.heroes[2].level=1;s.heroes[2].experience=0;
        return s;
    }
    public static void ReplaceCurrent(GameSaveData s)=>typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,s);
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolation required");
            checks=0;
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                var clock=new Clock();using(DungeonActivityRules.UseValidationClock(clock))
                { Lifecycle(clock);Bounds(clock);CurrencyLedger();Availability(); }
            }
            Directory.CreateDirectory("Docs/0.84.0");File.WriteAllText("Docs/0.84.0/domain-checks.txt","PASS "+checks+"\nActual runner callbacks, isolated disk restart, ledger, XP and feature prerequisites.\n");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Lifecycle(Clock clock)
    {
        var s=Fixture();ReplaceCurrent(s);Check(DailyFarmRules.Start(s,1,clock,out _),"Start");
        GameSaveService.Save();int rng=s.randomState,gold=s.gold;
        var go=new GameObject("V084DomainRunner");var runner=go.AddComponent<DungeonActivityRunner>();runner.Initialize(null);
        clock.now=clock.now.AddMinutes(60);runner.SendMessage("Update");
        Check(s.dungeons.farm.cycles==4 && s.gold>gold && RankedMaterialRules.TotalQuantity(s)>0,"No farm outside Dungeons");
        Check(s.heroes[2].experience==4*DungeonContent.Data.farmExperiencePerHero && s.heroes[2].gatheringExperience>=8,"No XP/gathering");
        runner.SendMessage("OnApplicationPause",true);clock.now=clock.now.AddMinutes(30);runner.SendMessage("OnApplicationPause",false);
        Check(s.dungeons.farm.cycles==6,"Resume did not accrue");
        runner.SendMessage("OnApplicationFocus",true);Check(s.dungeons.farm.cycles==6,"Resume double-paid");
        UnityEngine.Object.DestroyImmediate(go);GameSaveService.Save();
        clock.now=clock.now.AddMinutes(45);GameSaveService.Reload();
        Check(GameSaveService.Current.dungeons.farm.cycles==6,"Load mutated before startup");
        go=new GameObject("V084Restart");runner=go.AddComponent<DungeonActivityRunner>();runner.Initialize(null);
        s=GameSaveService.Current;Check(s.dungeons.farm.cycles==9 && s.heroes[2].experience==9*DungeonContent.Data.farmExperiencePerHero,"Closed/reopened credits missing");
        Check(s.randomState==rng,"Farm used campaign RNG");
        gold=s.gold;GameSaveService.Reload();runner.Initialize(null);Check(GameSaveService.Current.gold==gold,"Restart credit not persisted");
        clock.now=clock.now.AddDays(-1);runner.SendMessage("OnApplicationFocus",true);Check(GameSaveService.Current.gold==gold,"Rollback double-paid");
        UnityEngine.Object.DestroyImmediate(go);
        s=Fixture();ReplaceCurrent(s);Check(DailyFarmRules.Start(s,1,clock,out _),"Invalid fixture start");
        s.heroes[3].deploymentRefusalActive=true;int xp=s.heroes[2].experience,field=s.heroes[2].gatheringExperience;
        clock.now=clock.now.AddMinutes(15);go=new GameObject("V084Refusal");runner=go.AddComponent<DungeonActivityRunner>();runner.Initialize(null);
        Check(!s.dungeons.farm.active && s.heroes[2].experience==xp && s.heroes[2].gatheringExperience==field,"Partial invalid roster credited");
        UnityEngine.Object.DestroyImmediate(go);
    }
    static void CurrencyLedger()
    {
        var s=Fixture();ReplaceCurrent(s);var go=new GameObject("V084Currency");var c=go.AddComponent<CurrencyManager>();
        c.RefreshFromSave();int gold=s.gold,gems=s.gems;s.gold+=100;s.gems+=3;
        Check(c.SpendGold(10) && s.gold==gold+90 && s.gems==gems+3,"Stale gold spend lost farm credit");
        s.gold+=20;s.gems+=2;Check(c.Spend(1) && s.gold==gold+110 && s.gems==gems+4,"Stale gem spend lost credits");
        s.gold+=20;c.Add(1);Check(s.gold==gold+130,"Gem addition lost gold credit");
        s.gems+=2;c.AddGold(1);Check(s.gems==gems+7,"Gold addition lost gem credit");
        UnityEngine.Object.DestroyImmediate(go);
    }
    static void Bounds(Clock clock)
    {
        clock.now=new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc);
        var s=Fixture();ReplaceCurrent(s);Check(DailyFarmRules.Start(s,1,clock,out _),"Bounds start");
        var run=MissionSimulation.Create(new[]{s.heroes[0],s.heroes[1]},84,2,s,false);s.activeMission=run;
        int hash=MissionReplayRules.Checksum(run),rng=s.randomState;
        clock.now=clock.now.AddDays(2);var go=new GameObject("V084OfflineBounds");var runner=go.AddComponent<DungeonActivityRunner>();runner.Initialize(null);
        int maximum=DungeonContent.Data.catchupHours*60/DungeonContent.Data.farmMinutes+1;
        Check(s.dungeons.farm.cycles==maximum,"Existing inclusive catchup window changed");
        Check(s.randomState==rng && MissionReplayRules.Checksum(run)==hash,"Other team farm altered active Tower");
        Check(s.dungeons.gemBuckets.TrueForAll(b=>b.paid<=DungeonContent.Data.dailyGemCap),"Daily gem cap broken");
        int cycles=s.dungeons.farm.cycles;Check(DailyFarmRules.Stop(s,clock,out _) && !s.dungeons.farm.active,"Stop failed");
        clock.now=clock.now.AddHours(1);runner.SendMessage("OnApplicationFocus",true);
        Check(s.dungeons.farm.cycles==cycles,"Stopped farm paid");UnityEngine.Object.DestroyImmediate(go);
    }
    static void Availability()
    {
        var s=Fixture();s.highestTowerFloor=4;
        foreach(var feature in new[]{GatedFeature.Daily,GatedFeature.Farm,GatedFeature.Exploration,GatedFeature.Weekly})
            Check(!FeatureAvailabilityRules.For(s,feature).available && FeatureAvailabilityRules.For(s,feature).requirement.Length>0,"Missing floor condition "+feature);
        foreach(int floor in new[]{5,10,20})
        {
            s.highestTowerFloor=floor;
            Check(FeatureAvailabilityRules.For(s,GatedFeature.Daily).available && FeatureAvailabilityRules.For(s,GatedFeature.Farm).available,"Daily gate");
            Check(FeatureAvailabilityRules.For(s,GatedFeature.Exploration).available==(floor>=10),"Exploration gate");
            Check(FeatureAvailabilityRules.For(s,GatedFeature.Weekly).available==(floor>=20),"Weekly gate");
        }
        s.tutorialCompleted=false;Check(!FeatureAvailabilityRules.For(s,GatedFeature.Farm).available,"Tutorial gate");s.tutorialCompleted=true;
        s.nexusBuildings.RemoveAll(b=>b.type==NexusBuildingType.Smithy || b.type==NexusBuildingType.EquipmentWorkshop || b.type==NexusBuildingType.Carpentry || b.type==NexusBuildingType.ReinforcementFacility);
        foreach(var feature in new[]{GatedFeature.Crafting,GatedFeature.Cargo,GatedFeature.Reinforcement})Check(!FeatureAvailabilityRules.For(s,feature).available,"Missing facility gate");
        var carpentry=new NexusBuildingState{instanceId="v084-wood",type=NexusBuildingType.Carpentry,level=1};s.nexusBuildings.Add(carpentry);
        Check(FeatureAvailabilityRules.For(s,GatedFeature.Crafting).available,"Existing wood-only crafting path was hidden");s.nexusBuildings.Remove(carpentry);
        s.nexusBuildings.Add(new NexusBuildingState{instanceId="v084-workshop",type=NexusBuildingType.EquipmentWorkshop,level=1});
        foreach(var feature in new[]{GatedFeature.Crafting,GatedFeature.Cargo,GatedFeature.Reinforcement})Check(FeatureAvailabilityRules.For(s,feature).available,"Workshop department not recognized");
        s.nexusBuildings.RemoveAll(b=>NexusResearchRules.IsResearchFacility(b));
        var lab=new NexusBuildingState{instanceId="v084-lab",type=NexusBuildingType.MagicResearchLaboratory,level=1};s.nexusBuildings.Add(lab);
        Check(FeatureAvailabilityRules.For(s,GatedFeature.Staffing,lab).available,"Researchers incorrectly require workshop");
        for(int level=1;level<=3;level++)
        {
            lab.level=level;
            for(int track=0;track<3;track++)Check(FeatureAvailabilityRules.For(s,(GatedFeature)((int)GatedFeature.ResearchReaction+track)).available==(level>track),"Research level gate");
        }
        var training=NexusBaseRules.FindFirst(s,NexusBuildingType.TrainingGround);
        training.level=ProgressionContent.Data.instructorLevel-1;Check(!FeatureAvailabilityRules.For(s,GatedFeature.Instructor).available && !FeatureAvailabilityRules.For(s,GatedFeature.Duel).available,"Early instructor/duel");
        training.level++;Check(FeatureAvailabilityRules.For(s,GatedFeature.Instructor).available && FeatureAvailabilityRules.For(s,GatedFeature.Duel).available,"Instructor/duel absent at required level");
    }
}
