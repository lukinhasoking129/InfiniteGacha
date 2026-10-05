using System;
using System.Collections.Generic;

/// Account rotation and transactions; never used to rewrite old mission snapshots.
public static class DungeonActivityRules
{
    static IDungeonClock clock = new SystemDungeonClock();
    public static IDungeonClock Clock => clock;
    public static IDisposable UseValidationClock(IDungeonClock replacement)
    {
        if(!GameSaveService.IsValidationSession || replacement==null)
            throw new InvalidOperationException("An isolated validation clock is required.");
        return new ClockScope(replacement);
    }
    sealed class ClockScope : IDisposable
    {
        readonly IDungeonClock previous;
        public ClockScope(IDungeonClock replacement){previous=clock;clock=replacement;}
        public void Dispose(){clock=previous;}
    }
    public static bool Enabled(GameSaveData s) => s?.dungeons != null && s.dungeons.rulesVersion == 1;
    public static void Install(GameSaveData s)
    {
        if (s == null) return;
        // JsonUtility writes a null nested object as a zero-valued inline object.
        // Only install over an empty legacy shell; never discard populated or future state.
        var old=s.dungeons;
        if(old!=null && (old.rulesVersion!=0 || old.explorationSequence!=0 || old.farmSequence!=0 ||
            old.clockHighWaterTicks!=0 || FarmHasProgress(old.farm) || old.assignments?.Count>0 ||
            old.reports?.Count>0 || old.gemBuckets?.Count>0 || old.informedFloors?.Count>0))return;
        s.dungeons = new DungeonAccountState {rulesVersion=1};
    }
    static bool FarmHasProgress(DailyFarmState f)=>f!=null && (f.active || f.sequence!=0 || f.cycles!=0 ||
        f.materialsDelivered!=0 || f.gemsEarned!=0 || f.nextTicks!=0 || f.heroIds?.Count>0);
    public static void Normalize(GameSaveData s)
    {
        if(!Enabled(s))return;
        var d=s.dungeons;
        if(d.gemBuckets==null)d.gemBuckets=new List<DungeonGemBucket>();
        if(d.informedFloors==null)d.informedFloors=new List<int>();
        if(d.assignments==null)d.assignments=new List<ExplorationAssignment>();
        if(d.reports==null)d.reports=new List<ExplorationReturnReport>();
        d.gemBuckets.RemoveAll(x=>x==null);
        d.assignments.RemoveAll(x=>x==null);
        d.reports.RemoveAll(x=>x==null);
        if(d.farm!=null&&d.farm.heroIds==null){d.farm.heroIds=new List<string>();d.farm.active=false;}
    }
    public static long Now(GameSaveData s, IDungeonClock clock)
    {
        long ticks = clock.UtcNow.ToUniversalTime().Ticks;
        if (!Enabled(s)) return ticks;
        s.dungeons.clockHighWaterTicks = Math.Max(s.dungeons.clockHighWaterTicks, ticks);
        return s.dungeons.clockHighWaterTicks;
    }
    public static int Day(long ticks) => (int)(ticks / TimeSpan.TicksPerDay);
    // 0001-01-01 is Monday. A weekly bucket always begins Monday 00:00 UTC.
    public static int Week(long ticks) => Day(ticks) / 7;
    public static int Rotation(GameSaveData s, bool weekly, IDungeonClock clock) => weekly ? Week(Now(s,clock)) : Day(Now(s,clock));
    static int Mod(long n,int d) => (int)((n % d + d) % d);
    public static GameSaveData RotationSave(GameSaveData s, bool weekly, int key)
    {
        return new GameSaveData { worldSeed = s.worldSeed, campaignDay = key + 1,
            highestTowerFloor = weekly ? Math.Min(100, s.highestTowerFloor + 25) : s.highestTowerFloor };
    }
    public static RankedMaterialKind Material(GameSaveData s,bool weekly,int key)
    {
        var rotation = RotationSave(s,weekly,key);
        var difficulty = DailyDungeonRules.DifficultyForDay(rotation);
        int max = Math.Min(7, (int)difficulty * 2 + (weekly ? 3 : 1));
        var kinds = new List<RankedMaterialKind>();
        for(int i=0;i<DungeonContent.Data.dailyMaterials.Length;i++)
        {
            int k=DungeonContent.Data.dailyMaterials[i];
            // Disjoint date-parity banks guarantee tomorrow's identity differs, without RNG history or recursion.
            if(i%2==Mod(key,2) && (int)RankedMaterialRules.FixedRank((RankedMaterialKind)k)<=max)kinds.Add((RankedMaterialKind)k);
        }
        return kinds[Mod((long)s.worldSeed / 7 + (long)key / 2 * 3, kinds.Count)];
    }
    public static void Configure(MissionRun run,GameSaveData s,bool weekly,int key)
    {
        DailyDungeonRules.Configure(run,RotationSave(s,weekly,key));
        run.dungeon = new DungeonRunState { version=1,weekly=weekly,rotationKey=key };
        run.isSpecialMission=false;run.specialMissionId=null;run.encounter=null;
        run.dailyMaterialKind=Material(s,weekly,key);run.dailyMaterialRank=RankedMaterialRules.FixedRank(run.dailyMaterialKind);
        int rank=(int)run.dailyMaterialRank;
        run.dailyDungeonDifficulty=rank<=1?DailyDungeonDifficulty.Easy:rank<=3?DailyDungeonDifficulty.Normal:
            rank==4?DailyDungeonDifficulty.Hard:rank==5?DailyDungeonDifficulty.Extreme:DailyDungeonDifficulty.Infernal;
        run.dailyMaterialTarget=6+(int)run.dailyDungeonDifficulty*2;
        if(run.dailyResources.Count>run.dailyMaterialTarget)run.dailyResources.RemoveRange(run.dailyMaterialTarget,run.dailyResources.Count-run.dailyMaterialTarget);
        if(weekly)
            run.dailyMaterialTarget*=2;
        run.objectiveTarget=run.dailyMaterialTarget;
        var resourceRandom=new DeterministicRandom(unchecked(run.seed ^ 0x61A1));
        while(run.dailyResources.Count<run.dailyMaterialTarget)run.dailyResources.Add(new DailyResourceState {x=resourceRandom.Range(-210,271)/10f,z=resourceRandom.Range(-160,191)/10f});
        int faunaLimit=Math.Min(7,1+(int)run.dailyDungeonDifficulty);
        if(run.enemies.Count>faunaLimit)run.enemies.RemoveRange(faunaLimit,run.enemies.Count-faunaLimit);
        foreach(var enemy in run.enemies)
        {enemy.maxHp=enemy.hp=20+rank*18;enemy.attack=4+rank*3;enemy.defense=rank;}
        DungeonGatheringLayout.Configure(run);
        run.missionMapName=DungeonText.Source(weekly?"weeklyName":"dailyName")+" • "+DailyDungeonRules.DungeonName(run.dailyDungeonType,run.dailyDungeonDifficulty);
        run.primaryObjectiveText=DungeonText.Source("gather",GameText.Arg("count",run.dailyMaterialTarget),GameText.Arg("material",DailyDungeonRules.MaterialText(run)));
        run.failureConditionText=DungeonText.Source("safeReturn");
        run.rewardPreviewText=DungeonText.Source("gemBudget",GameText.Arg("cap",weekly?DungeonContent.Data.weeklyGemCap:DungeonContent.Data.dailyGemCap));
        run.knownInformation=run.missionMapName+"\n"+run.primaryObjectiveText+"\n"+run.failureConditionText;
        WorldEncounterRules.ApplyDungeon(s,run);
    }
    public static bool Start(GameSaveData s,bool weekly,IDungeonClock clock,out string message)
    {
        message=DungeonText.Source("unavailable");
        if(!Enabled(s) || s.activeMission!=null || !s.tutorialCompleted || s.highestTowerFloor<(weekly?20:5))return false;
        var heroes=new List<HeroInstance>();
        foreach(string id in s.partyHeroIds)
        {
            var h=s.heroes.Find(x=>x!=null && x.instanceId==id);
            if(h==null || !h.isAlive || IsReserved(s,id)){message=DungeonText.Source("reserved");return false;}
            heroes.Add(h);
        }
        if(heroes.Count==0)return false;
        if(!HeroDeploymentRules.PrepareTeam(s,s.activePartyIndex,Math.Max(1,s.highestTowerFloor),heroes,out var ready,out message) || ready.Count==0)return false;
        int key=Rotation(s,weekly,clock);int seed=unchecked(s.worldSeed ^ key*982451653 ^ (weekly?0x61BEE:0x0DA11E5));
        s.activeMission=MissionSimulation.Create(ready,seed,Math.Max(1,s.highestTowerFloor),s,false);
        Configure(s.activeMission,s,weekly,key);s.missionInProgress=true;s.missionsStarted++;
        ReturnRules.BeginMission(s,clock);
        message=s.activeMission.knownInformation;return true;
    }
    public static bool SafeGathering(MissionRun run)=>run?.dungeon!=null && run.dungeon.version==1 && run.isDailyDungeon;
    public static int Gems(GameSaveData s,MissionRun run,bool won)
    {
        if(!SafeGathering(run)||!won)return 0;
        return PayGems(s,run.dungeon.weekly,run.dungeon.rotationKey,run.dungeon.weekly?DungeonContent.Data.weeklyClearGems:DungeonContent.Data.dailyClearGems);
    }
    // Reserves the entitlement, not currency; caller credits the returned amount exactly once.
    public static int PayGems(GameSaveData s,bool weekly,int key,int requested)
    {
        var list=s.dungeons.gemBuckets;var bucket=list.Find(b=>b.key==key && b.weekly==weekly);
        if(bucket==null){bucket=new DungeonGemBucket {key=key,weekly=weekly};list.Add(bucket);}
        int amount=Math.Max(0,Math.Min(requested,(weekly?DungeonContent.Data.weeklyGemCap:DungeonContent.Data.dailyGemCap)-bucket.paid));
        bucket.paid+=amount;return amount;
    }
    public static bool IsReserved(GameSaveData s,string id)
    {
        if(!Enabled(s))return false;
        if(s.dungeons.farm?.active==true && s.dungeons.farm.heroIds.Contains(id))return true;
        return s.dungeons.assignments.Exists(j=>j.budgets.Exists(b=>b.heroId==id));
    }
    public static bool TeamReserved(GameSaveData s,int team)
    {
        if(!Enabled(s)||team<0||team>=s.partyPresets.Count)return false;
        return s.partyPresets[team].heroIds.Exists(id=>IsReserved(s,id));
    }
    public static bool Accrue(GameSaveData s,IDungeonClock clock)
    {
        if(!Enabled(s))return false;
        long now=Now(s,clock);bool changed=DailyFarmRules.Accrue(s,now);
        for(int i=s.dungeons.assignments.Count-1;i>=0;i--)
            if(s.dungeons.assignments[i].endsTicks<=now)
            {ExplorationDelegationRules.Complete(s,s.dungeons.assignments[i]);s.dungeons.assignments.RemoveAt(i);changed=true;}
        return changed;
    }
}
