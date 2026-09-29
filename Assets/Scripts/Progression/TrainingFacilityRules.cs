using System;
using System.Collections.Generic;

public static class TrainingFacilityRules
{
    public static int OccupiedSeats(GameSaveData s)
    {
        var ids=new HashSet<string>(s.nexusTrainingHeroIds ?? new List<string>());
        if(s.progression?.physicalSessions!=null)foreach(var job in s.progression.physicalSessions)
            if(job!=null && !string.IsNullOrEmpty(job.heroId))ids.Add(job.heroId);
        return ids.Count;
    }
    public static bool HasDuelGround(GameSaveData s) => HeroProgressionRules.Enabled(s) && NexusBaseRules.FindFirst(s,NexusBuildingType.TrainingGround)?.level >= ProgressionContent.Data.instructorLevel;
    public static bool CanUseAcceleratedHealing(GameSaveData s,HeroInstance h) => !HasDuelGround(s) ||
        (!NexusTrainingRules.IsAssigned(s,h) && !s.progression.physicalSessions.Exists(x=>x.heroId==h.instanceId));
    public static bool AssignInstructor(GameSaveData s, HeroInstance h, out string message)
    {
        message=ProgressionText.Get("instructorRequired");if(!HasDuelGround(s) || s.activeMission!=null)return false;
        if(h!=null && (!h.isAlive || !s.heroes.Contains(h) || h.level<ProgressionContent.Data.instructorMinHeroLevel || h.fatigue>=90 || h.injuryDays>0 || NexusTrainingRules.IsAssigned(s,h) || s.progression.physicalSessions.Exists(x=>x.heroId==h.instanceId)))
        {message=ProgressionText.Get("instructorNotReady");return false;}
        s.progression.instructorId=h?.instanceId;message=ProgressionText.Get(h==null ? "instructorRemoved":"instructorAssigned");return true;
    }
    public static int InstructorBonus(GameSaveData s,HeroInstance novice)
    {
        if(!HasDuelGround(s) || novice==null || novice.starGrade>2)return 0;
        var h=s.heroes.Find(x=>x!=null && x.isAlive && x.instanceId==s.progression.instructorId);
        if(h==null || h==novice || h.level<=novice.level || h.fatigue>=90 || h.injuryDays>0)return 0;
        return ProgressionContent.Data.instructorPracticeBonus;
    }
    public static bool BuyWeights(GameSaveData s,out string message)
    {
        message=ProgressionText.Get("weightsRequired");
        if(HeroProgressionRules.Enabled(s) && s.progression.trainingWeights>0){message=ProgressionText.Get("weightsBought");return false;}
        if(!HeroProgressionRules.Enabled(s) || s.activeMission!=null || NexusBaseRules.FindFirst(s,NexusBuildingType.TrainingGround)==null || s.nexusMaterials<ProgressionContent.Data.weightCost)return false;
        s.nexusMaterials-=ProgressionContent.Data.weightCost;s.progression.trainingWeights++;
        message=ProgressionText.Get("weightsBought");return true;
    }
    public static bool StartPhysical(GameSaveData s,HeroInstance h,long ticks,out string message)
    {
        message=ProgressionText.Get("soloOnly");
        if(!HeroProgressionRules.Enabled(s) || h==null || !NexusTrainingRules.CanAssign(s,h,out message))return false;
        if(s.nexusTrainingHeroIds.Count>1 || s.progression.physicalSessions.Exists(x=>x.heroId==h.instanceId)){message=ProgressionText.Get("soloOnly");return false;}
        if(s.progression.physicalSessions.Count>=NexusTrainingRules.Capacity(s)){message=ProgressionText.Get("noVacancy");return false;}
        if(h.instanceId==s.progression.instructorId){message=ProgressionText.Get("instructorBusy");return false;}
        if(s.trainingSupplies<1){message=ProgressionText.Get("suppliesRequired");return false;}
        s.trainingSupplies--;
        int intensity=Math.Min(10,NexusBaseRules.FindFirst(s,NexusBuildingType.TrainingGround).level+(s.progression.trainingWeights>0?2:0));
        s.progression.physicalSessions.Add(new PhysicalTrainingSession {heroId=h.instanceId,startedTicks=ticks,endsTicks=checked(ticks+TimeSpan.TicksPerSecond*ProgressionContent.Data.physicalSeconds),intensity=intensity});
        message=ProgressionText.Get("physicalStarted");return true;
    }
    public static bool CompletePhysical(GameSaveData s,long ticks,out string message)
    {
        message="";if(!HeroProgressionRules.Enabled(s) || s.activeMission!=null)return false;
        bool changed=false;
        for(int i=s.progression.physicalSessions.Count-1;i>=0;i--)
        {
            var job=s.progression.physicalSessions[i];if(ticks<job.endsTicks)continue;
            var h=s.heroes.Find(x=>x!=null && x.isAlive && x.instanceId==job.heroId);
            if(h!=null){h.trainingSessions++;h.fatigue=Math.Min(100,h.fatigue+8);HeroDevelopmentRules.PreparePhysical(h,job.intensity);}
            s.progression.physicalSessions.RemoveAt(i);changed=true;
        }
        if(changed)message=ProgressionText.Get("physicalFinished");return changed;
    }
}
