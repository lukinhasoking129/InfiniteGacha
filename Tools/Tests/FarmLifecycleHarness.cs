// Boundaries only: these engine/DTO/persistence/field-growth doubles are NOT a
// Unity scene, migration test or certified build. Production methods are added
// unchanged by CheckFarmLifecycle.ps1; no copy of the farm algorithm lives here.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
namespace UnityEngine
{
    public class MonoBehaviour { }
    public static class Mathf { public static int Max(int a,int b)=>Math.Max(a,b); }
    public static class Time { public static float unscaledTime; }
}
public interface IDungeonClock { DateTime UtcNow {get;} }
public sealed class FakeClock : IDungeonClock { public DateTime now=new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc);public DateTime UtcNow=>now; }
public sealed class HeroInstance
{
    public string instanceId; public bool isAlive=true,deploymentRefusalActive;
    public int visualSeed,masterApproval=90,experience,gatheringExperience,level=1;
    public HeroInstance Clone()=>(HeroInstance)MemberwiseClone();
}
public sealed class PartyPresetState { public List<string> heroIds=new List<string>();public bool outOfControl; }
public sealed class CombatUnit { public string id; }
public sealed class MissionRun { public List<CombatUnit> heroes=new List<CombatUnit>(); }
public sealed class GameSaveData
{
    public List<HeroInstance> heroes=new List<HeroInstance>();public List<PartyPresetState> partyPresets=new List<PartyPresetState>();
    public DungeonAccountState dungeons=new DungeonAccountState{rulesVersion=1};public MissionRun activeMission;
    public bool tutorialCompleted=true;public int highestTowerFloor=20,worldSeed=84,randomState=741,gold=1000,gems=100,nexusMaterials,materialCount;
    public SettlementState settlement=new SettlementState();
    public GameSaveData Clone()
    {
        var s=(GameSaveData)MemberwiseClone();s.heroes=heroes.ConvertAll(h=>h.Clone());s.settlement=new SettlementState{wheatStock=settlement.wheatStock};
        s.dungeons=new DungeonAccountState{rulesVersion=dungeons.rulesVersion,farmSequence=dungeons.farmSequence,clockHighWaterTicks=dungeons.clockHighWaterTicks};
        foreach(var b in dungeons.gemBuckets)s.dungeons.gemBuckets.Add(new DungeonGemBucket{key=b.key,paid=b.paid,weekly=b.weekly});
        if(dungeons.farm!=null){var f=dungeons.farm;s.dungeons.farm=new DailyFarmState{active=f.active,sequence=f.sequence,teamIndex=f.teamIndex,cycles=f.cycles,materialsDelivered=f.materialsDelivered,gemsEarned=f.gemsEarned,nextTicks=f.nextTicks,heroIds=new List<string>(f.heroIds)};}
        return s;
    }
}
public sealed class SettlementState { public int wheatStock; }
public sealed class DungeonAccountState
{
    public int rulesVersion,farmSequence;public long clockHighWaterTicks;public DailyFarmState farm;
    public List<DungeonGemBucket> gemBuckets=new List<DungeonGemBucket>();public List<ExplorationAssignment> assignments=new List<ExplorationAssignment>();
}
public sealed class DailyFarmState
{
    public bool active;public int teamIndex,sequence,cycles,materialsDelivered,gemsEarned;public long nextTicks;public List<string> heroIds;
}
public sealed class DungeonGemBucket { public bool weekly;public int key,paid; }
public sealed class ExplorationAssignment { public long endsTicks;public List<HeroTravelBudget> budgets=new List<HeroTravelBudget>(); }
public sealed class HeroTravelBudget { public string heroId; }
public sealed class DungeonContentDocument { public int farmMinutes,catchupHours,farmCargoPerHero,farmExperiencePerHero,dailyGemCap,weeklyGemCap; }
public static class DungeonContent { public static DungeonContentDocument Data=new DungeonContentDocument(); }
public static class GameSaveService
{
    public static GameSaveData Current;static GameSaveData saved;public static bool WriteProtected;
    public static void Save(){saved=Current.Clone();}public static void Reload(){Current=saved.Clone();}
}
public static class DungeonText { public static string Source(string id)=>id; }
public enum RankedMaterialKind { Wood }
public enum EquipmentRank { F }
public static class RankedMaterialRules
{
    public static EquipmentRank FixedRank(RankedMaterialKind kind)=>EquipmentRank.F;
    public static void Add(GameSaveData s,RankedMaterialKind kind,EquipmentRank rank,int amount,string origin){s.materialCount+=amount;}
}
public static class HeroDevelopmentRules { public static void RecordFieldExperience(HeroInstance h,int hunt,int collect,int seed){h.gatheringExperience+=collect;} }
public static class CampaignRules { public static void AddExperience(HeroInstance h,int amount){h.experience+=amount;} }
public static class SettlementRules { public static bool Enabled(GameSaveData s)=>s.settlement!=null; }
public static class ExplorationDelegationRules { public static void Complete(GameSaveData s,ExplorationAssignment job){} }
public sealed class Economy { public int dailyCargoMaterialMultiplier; }
public static class BalanceCatalog { public static Economy Economy=new Economy(); }
public sealed class GemData { public int farmGemsPerCycle; }
public static class GemIncomeRules { public static GemData Data=new GemData(); }
public static class GameEventBus { public static void Publish(GemSpent e){} }
public struct GemSpent { public GemSpent(int amount,string reason){} }
public sealed class GachaUI { public CurrencyManager currency;public Navigation NavigationUI; }
public sealed class Navigation { public int refreshes;public void RefreshDungeonProgress(){refreshes++;} }
public sealed class DungeonManagementView { public static DungeonManagementView ActiveView;public void RefreshFarmProgress(){} }
public static partial class DungeonActivityRules
{
    public static IDungeonClock Clock;
    public static RankedMaterialKind Material(GameSaveData s,bool weekly,int key)=>RankedMaterialKind.Wood;
}
public static class FarmLightChecks
{
    static int checks;public static int LegacyLostGold,LegacyLostGems;
    static void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
    static void Callback(DungeonActivityRunner r,string name,object value=null)
    {typeof(DungeonActivityRunner).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(r,name=="Update"?null:new[]{value});}
    static GameSaveData Fixture()
    {
        var s=new GameSaveData();for(int i=0;i<4;i++)s.heroes.Add(new HeroInstance{instanceId="h"+i,visualSeed=i*61});
        s.partyPresets.Add(new PartyPresetState{heroIds=new List<string>{"h0","h1"}});
        s.partyPresets.Add(new PartyPresetState{heroIds=new List<string>{"h2","h3"}});return s;
    }
    static void Legacy(FakeClock clock)
    {
        var s=Fixture();GameSaveService.Current=s;var cached=new LegacyCurrencyManager();cached.RefreshFromSave();
        Check(DailyFarmRules.Start(s,1,clock,out _),"Legacy start");clock.now=clock.now.AddMinutes(60);
        DungeonActivityRules.Accrue(s,clock);int gold=s.gold,gems=s.gems;Check(s.dungeons.farm.cycles==4,"Old global runner hypothesis disproved");
        Check(cached.SpendGold(1),"Legacy purchase");LegacyLostGold=gold-1-s.gold;LegacyLostGems=gems-s.gems;
        Check(LegacyLostGold>0 && LegacyLostGems>0,"Stale balance loss not reproduced");
    }
    public static int Run()
    {
        checks=0;var clock=new FakeClock();DungeonActivityRules.Clock=clock;Legacy(clock);
        for(int trial=0;trial<80;trial++)
        {
            clock.now=new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc);var s=Fixture();s.worldSeed+=trial;GameSaveService.Current=s;Time.unscaledTime=0;
            var c=new CurrencyManager();c.RefreshFromSave();var owner=new GachaUI{currency=c,NavigationUI=new Navigation()};
            Check(DailyFarmRules.Start(s,1,clock,out _),"Start");GameSaveService.Save();int rng=s.randomState;
            var runner=new DungeonActivityRunner();runner.Initialize(owner);
            for(int cycle=1;cycle<=4;cycle++)
            {
                clock.now=clock.now.AddMinutes(DungeonContent.Data.farmMinutes);Time.unscaledTime+=5;
                Callback(runner,"Update");Check(s.dungeons.farm.cycles==cycle,"Nexus did not accrue");
                Check(s.heroes[2].experience==cycle*DungeonContent.Data.farmExperiencePerHero,"XP missing");
                Check(s.heroes[2].gatheringExperience>=cycle*DungeonContent.Data.farmCargoPerHero,"Gathering missing");
                Check(s.gold==c.gold && s.gems==c.gems && owner.NavigationUI.refreshes==cycle,"Visible ledger stale");
                int gold=s.gold;Check(c.SpendGold(1) && s.gold==gold-1,"Credit overwritten on purchase");
            }
            int paid=s.gold;Callback(runner,"Update");Check(s.gold==paid,"Throttle double-paid");
            Callback(runner,"OnApplicationPause",true);clock.now=clock.now.AddMinutes(30);Callback(runner,"OnApplicationPause",false);
            Check(s.dungeons.farm.cycles==6,"Background return");Callback(runner,"OnApplicationFocus",true);Check(s.dungeons.farm.cycles==6,"Focus double paid");
            GameSaveService.Save();clock.now=clock.now.AddMinutes(45);GameSaveService.Reload();s=GameSaveService.Current;
            Check(s.dungeons.farm.cycles==6,"No running process while closed");runner=new DungeonActivityRunner();runner.Initialize(owner);
            Check(s.dungeons.farm.cycles==9 && s.heroes[3].experience==9*DungeonContent.Data.farmExperiencePerHero,"Restart catchup");
            paid=s.gold;GameSaveService.Reload();runner.Initialize(owner);s=GameSaveService.Current;Check(s.gold==paid,"Restart not persisted");
            clock.now=clock.now.AddDays(-1);Callback(runner,"OnApplicationFocus",true);Check(s.gold==paid && s.randomState==rng,"Rollback/RNG");
            clock.now=clock.now.AddDays(4);Callback(runner,"OnApplicationFocus",true);
            Check(s.dungeons.farm.cycles==9+DungeonContent.Data.catchupHours*60/DungeonContent.Data.farmMinutes+1,"Offline bound");
            Check(s.dungeons.farm.nextTicks>clock.now.Ticks,"Next deadline stuck");
            Check(s.dungeons.gemBuckets.TrueForAll(b=>b.paid<=DungeonContent.Data.dailyGemCap),"Daily cap bypassed");
            int cycles=s.dungeons.farm.cycles;Check(DailyFarmRules.Stop(s,clock,out _),"Stop");clock.now=clock.now.AddHours(1);Callback(runner,"OnApplicationFocus",true);
            Check(s.dungeons.farm.cycles==cycles,"Stopped accrued");
        }
        clock.now=new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc);GameSaveService.Current=Fixture();var invalid=GameSaveService.Current;
        Check(DailyFarmRules.Start(invalid,1,clock,out _),"Refusal fixture");invalid.heroes[3].deploymentRefusalActive=true;
        clock.now=clock.now.AddMinutes(15);new DungeonActivityRunner().Initialize(null);
        Check(!invalid.dungeons.farm.active && invalid.heroes[2].experience==0 && invalid.heroes[2].gatheringExperience==0,"Partial payout");
        GameSaveService.Current=Fixture();var ledger=GameSaveService.Current;var currency=new CurrencyManager();currency.RefreshFromSave();
        ledger.gold+=100;ledger.gems+=3;Check(currency.SpendGold(1) && ledger.gold==1099 && ledger.gems==103,"Gold ledger");
        ledger.gold+=100;ledger.gems+=3;Check(currency.Spend(1) && ledger.gold==1199 && ledger.gems==105,"Gem ledger");
        ledger.gold+=10;currency.Add(1);Check(ledger.gold==1209 && ledger.gems==106,"Add gem ledger");
        ledger.gems+=10;currency.AddGold(1);Check(ledger.gold==1210 && ledger.gems==116,"Add gold ledger");
        GameSaveService.WriteProtected=true;int protectedGold=ledger.gold;clock.now=clock.now.AddDays(1);new DungeonActivityRunner().Initialize(null);
        Check(ledger.gold==protectedGold,"Protected save changed");GameSaveService.WriteProtected=false;
        return checks;
    }
}
