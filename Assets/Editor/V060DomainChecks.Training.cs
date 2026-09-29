using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class V060DomainChecks
{
    public static HeroInstance PendingHero(GameSaveData s)
    {
        var h=s.heroes[0];h.level=20;h.starGrade=3;h.strength=35;h.resistance=32;h.agility=30;h.intelligence=10;
        h.weapon=HeroWeapon.Sword;h.squadDuty=HeroSquadDuty.Striker;
        h.weaponPractice=new List<HeroWeaponPractice>{new HeroWeaponPractice{weapon=HeroWeapon.Sword,practice=50},new HeroWeaponPractice{weapon=HeroWeapon.Spear,practice=20}};
        HeroProgressionRules.OnPromotion(s,h);return h;
    }
    static void ClassChoices()
    {
        var s=Fixture();var h=PendingHero(s);int rng=s.randomState,level=h.level;var duty=h.squadDuty;
        Check(h.progression.options.Count==3 && new HashSet<string>(h.progression.options.ConvertAll(x=>x.name)).Count==3,"Three distinct class choices missing");
        string before=JsonUtility.ToJson(h.progression.options[0]);var roundTrip=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));roundTrip.Upgrade();
        Check(before==JsonUtility.ToJson(roundTrip.heroes[0].progression.options[0]) && HeroProgressionRules.ClassPending(roundTrip.heroes[0]),"Pending options lost on load");
        Check(HeroProgressionRules.Defer(s,h,out _),"Class could not be deferred");
        bool changed=false;string first=JsonUtility.ToJson(new OptionBox{entries=h.progression.options});
        for(int i=1;i<=20;i++)
        {
            s.campaignDay=1+i*3;HeroProgressionRules.RefreshDelayedOptions(s);
            if(first!=JsonUtility.ToJson(new OptionBox{entries=h.progression.options}))changed=true;
            Check(h.progression.options.Count==3,"Delay lost all choices");
        }
        Check(changed && s.randomState==rng,"Delayed choices never changed or consumed campaign RNG");
        var clone=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));s.campaignDay+=3;clone.campaignDay=s.campaignDay;
        HeroProgressionRules.RefreshDelayedOptions(s);HeroProgressionRules.RefreshDelayedOptions(clone);
        Check(JsonUtility.ToJson(s)==JsonUtility.ToJson(clone),"Delay is not deterministic across reload");
        string id=h.progression.options[0].id;
        Check(HeroProgressionRules.Choose(s,h,id,out _) && h.level==level && h.squadDuty==duty && !HeroProgressionRules.ClassPending(h),"Choice reset level/duty or stayed pending");
        Check(!HeroProgressionRules.Choose(s,h,id,out _),"A chosen class was rerolled");
        Check(h.progression.chosenGrowthAxis>=0,"Chosen class has no mechanical growth effect");
        int axis=h.progression.chosenGrowthAxis;int[] values={h.strength,h.intelligence,h.resistance,h.agility};
        LevelTo(h,21);int[] after={h.strength,h.intelligence,h.resistance,h.agility};
        Check(after[axis]>values[axis],"Chosen specialization does not affect level growth");
    }
    [Serializable] sealed class OptionBox{public List<HeroClassOption> entries;}
    static void Training()
    {
        var s=Fixture();var ground=NexusBaseRules.FindFirst(s,NexusBuildingType.TrainingGround);var a=s.heroes[0];var b=s.heroes[1];var mentor=s.heroes[2];
        a.level=3;b.level=3;mentor.level=20;a.starGrade=b.starGrade=1;mentor.starGrade=2;
        a.fatigue=b.fatigue=mentor.fatigue=0;a.injuryDays=b.injuryDays=mentor.injuryDays=0;a.trauma=b.trauma=0;
        ground.level=2;Check(!TrainingFacilityRules.AssignInstructor(s,mentor,out _),"Instructor unlocked before field 3");
        ground.level=3;Check(NexusTrainingRules.Capacity(s)==2 && TrainingFacilityRules.HasDuelGround(s),"Field 3 lacks cooperative capacity/duel");
        Check(TrainingFacilityRules.AssignInstructor(s,mentor,out _) && TrainingFacilityRules.InstructorBonus(s,a)==2,"Instructor does not help novice");
        Check(!NexusTrainingRules.Assign(s,mentor.instanceId,0,out _),"Instructor simultaneously assigned as student");
        s.nexusTrainingFocus=TrainingFocus.WeaponUse;
        Check(NexusTrainingRules.Assign(s,a.instanceId,0,out _) && NexusTrainingRules.Assign(s,b.instanceId,0,out _),"Compatible pair could not be selected");
        int xp=a.experience,supplies=s.trainingSupplies,practice=HeroDevelopmentRules.Practice(a,HeroWeapon.Sword);
        Check(NexusTrainingRules.TrainAssigned(s,a.instanceId,out _) && a.experience==xp && s.trainingSupplies==supplies-2 && HeroDevelopmentRules.Practice(a,HeroWeapon.Sword)>practice,"Resource group training did not practice equipped weapons without XP");
        s.nexusTrainingFocus=TrainingFocus.Attack;supplies=s.trainingSupplies;
        Check(!NexusTrainingRules.TrainAssigned(s,a.instanceId,out _) && s.trainingSupplies==supplies,"Physical group session charged resources");
        NexusTrainingRules.Unassign(s,b.instanceId,out _);long start=new DateTime(2026,9,28,12,0,0,DateTimeKind.Utc).Ticks;
        int bias=a.growthBiasStrength;
        Check(TrainingFacilityRules.BuyWeights(s,out _) && TrainingFacilityRules.StartPhysical(s,a,start,out _),"Physical session/weights unavailable");
        Check(a.growthBiasStrength==bias && !TrainingFacilityRules.CompletePhysical(s,start+TimeSpan.TicksPerSecond*119,out _),"Physical benefits granted before completion");
        supplies=s.trainingSupplies;Check(!TrainingFacilityRules.StartPhysical(s,a,start,out _) && s.trainingSupplies==supplies,"Physical session duplicated/charged twice");
        var clone=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));clone.Upgrade();
        Check(TrainingFacilityRules.CompletePhysical(clone,start+TimeSpan.TicksPerSecond*120,out _) && clone.heroes[0].experience==xp && clone.heroes[0].growthBiasStrength>bias,"Timer did not resume from save or awarded XP");
        a.currentHealth=10;a.injuryDays=2;a.injurySeverity=2;
        Check(!TrainingFacilityRules.CanUseAcceleratedHealing(s,a),"Realistic field gets accelerated healing");
        CampaignRules.Rest(s,out _);Check(a.currentHealth==10 && a.injuryDays==2,"Rest healed the assigned field-3 student");
        NexusTrainingRules.Unassign(s,a.instanceId,out _);s.progression.physicalSessions.Clear();CampaignRules.Rest(s,out _);
        Check(a.currentHealth==a.maxHealth && a.injuryDays==1,"Recovery outside field no longer works");
        int intel=a.intelligence;for(int i=0;i<6;i++)HeroDevelopmentRules.PreparePhysical(a,3);
        Check(a.intelligence<intel,"Excess strength conditioning lacks intelligence drawback");
        ground.level=10;Check(NexusTrainingRules.Capacity(s)==4,"Training capacity exceeds/misses four");
        ground.level=2;Check(!HeroRelationshipRules.TryDuel(s,a.instanceId,b.instanceId,false,out _),"Duel without level-3 field");
        ground.level=3;a.injuryDays=b.injuryDays=0;a.courage=b.courage=80;a.masterApproval=b.masterApproval=90;
        int fatigue=a.fatigue;Check(HeroRelationshipRules.TryDuel(s,a.instanceId,b.instanceId,false,out _) && a.fatigue>fatigue,"Consented duel has no effect");
        var receiver=s.heroes[3];var donor=s.heroes[4];receiver.fatigue=0;receiver.injuryDays=0;receiver.isAlive=donor.isAlive=true;
        var transfer=NexusRules.CalculateSynthesisTransfer(s,receiver,donor);
        Check(transfer.strength<=2 && transfer.intelligence<=2 && transfer.resistance<=2 && transfer.agility<=2,"Synthesis stat cap exceeded");
    }
    static void Notifications()
    {
        var s=Fixture();var h=s.heroes[0];h.abilities.Clear();h.skills.Clear();h.primarySkillName=null;
        int learned=0,combined=0;Action<SkillAwakened> onLearn=e=>{if(e.heroId==h.instanceId)learned++;};
        Action<SkillCombined> onCombine=e=>{if(e.heroId==h.instanceId && h.abilities.Exists(x=>x.skillId==e.skillId))combined++;};
        GameEventBus.Subscribe(onLearn);GameEventBus.Subscribe(onCombine);int rng=s.randomState;
        try
        {
            HeroSkillRules.AddDevelopedAbility(h,"Proficiência com espada básica","Proficiência","Test","Test");
            HeroSkillRules.AddDevelopedAbility(h,"Proficiência com escudo básica","Proficiência","Test","Test");
            Check(HeroSkillRules.TryCombineCompatibleSkills(h,out _) && learned==2 && combined==1,"New/combined skills do not publish accurate notices");
            Check(h.abilities.Count==1 && s.randomState==rng,"Presentation events changed RNG or failed assimilation");
        }
        finally{GameEventBus.Unsubscribe(onLearn);GameEventBus.Unsubscribe(onCombine);}
    }
}
