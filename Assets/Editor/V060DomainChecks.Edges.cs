using System;
using System.Collections.Generic;
using UnityEngine;

public static partial class V060DomainChecks
{
    static void Edges()
    {
        var s=Fixture();var hall=AdvancementRules.Hall(s);hall.gridX=9;hall.gridZ=9;
        Check(!AdvancementRules.HasUsableHall(s,3,out _) && !AdvancementRules.TrySynthesizeLowStone(s,out _),"Detached hall allowed a ritual");
        hall.gridX=3;hall.gridZ=3;
        for(int axis=0;axis<4;axis++)
        {
            var h=Reference("axis-"+axis);h.starGrade=2;h.level=14;HeroProgressionRules.Register(s,h);
            if(axis==0)h.growthBiasStrength=20;if(axis==1)h.growthBiasIntelligence=20;
            if(axis==2)h.growthBiasResistance=20;if(axis==3)h.growthBiasAgility=20;
            int[] before={h.strength,h.intelligence,h.resistance,h.agility};LevelTo(h,15);
            int[] after={h.strength,h.intelligence,h.resistance,h.agility};Check(after[axis]-before[axis]==6,"Talented prepared axis not calibrated");
        }
        foreach(HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
        {
            var h=Reference("choices-"+weapon);h.weapon=weapon;h.starGrade=3;HeroProgressionRules.Register(s,h);
            HeroProgressionRules.OnPromotion(s,h);
            Check(h.progression.options.Count==3,"Not three class options for weapon "+weapon);
        }
        s=Fixture();var a=s.heroes[0];var b=s.heroes[1];var c=s.heroes[2];
        a.fatigue=b.fatigue=c.fatigue=0;a.injuryDays=b.injuryDays=c.injuryDays=0;a.trauma=b.trauma=c.trauma=0;
        Check(NexusTrainingRules.Assign(s,a.instanceId,0,out _) && TrainingFacilityRules.StartPhysical(s,a,DateTime.UtcNow.Ticks,out _),"Solo start failed");
        NexusTrainingRules.Unassign(s,a.instanceId,out _);Check(NexusTrainingRules.Assign(s,b.instanceId,0,out _),"Second occupied seat unavailable");
        Check(!NexusTrainingRules.Assign(s,c.instanceId,0,out _) && TrainingFacilityRules.OccupiedSeats(s)==2,"Physical job lost its seat when deselected");
        a.level=20;Check(!TrainingFacilityRules.AssignInstructor(s,a,out _),"Physical trainee became an instructor");
        int learned=0;Action<SkillAwakened> observer=e=>learned++;
        GameEventBus.Subscribe(observer);
        try
        {
            a.abilities.Clear();a.skills.Clear();HeroSkillRules.AddAbility(a,"Compostura","Mentalidade","Test");
            HeroSkillRules.AddAbility(a,"Compostura","Mentalidade","Test");Check(learned==1,"Direct learning missing/duplicated notice");
        }
        finally{GameEventBus.Unsubscribe(observer);}
        var old=JsonUtility.FromJson<GameSaveData>("{\"saveVersion\":43,\"gems\":147,\"gold\":2971,\"heroes\":[],\"equipmentInventory\":[]}");
        old.Upgrade();Check(old.saveVersion==GameSaveData.LatestVersion && old.gems==147 && old.gold==2971,"v43 to current format migration lost currency");
    }
}
