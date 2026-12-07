using UnityEngine;

public static partial class V118PlayModeChecks
{
    static MissionRun Fixture()
    {
        var run=new MissionRun{floor=1,phase=MissionPhase.Active,briefingAcknowledged=true,weather=MissionWeather.Clear,timeOfDay=MissionTimeOfDay.Day,battlefield=BattlefieldType.OpenPlains};
        var weapons=new[]{HeroWeapon.LongSword,HeroWeapon.Mace,HeroWeapon.Pistol,HeroWeapon.Staff};
        for(int i=0;i<4;i++)
        {
            var unit=V115DomainChecks.Sample(weapons[i]);unit.id="audio-source-"+i;unit.x=(i-1.5f)*1.7f;unit.z=0;unit.hp=unit.maxHp=1000;unit.flash=unit.attackEffect=0;run.heroes.Add(unit);
            var target=V115DomainChecks.Sample(HeroWeapon.Sword);target.id="audio-target-"+i;target.x=unit.x;target.z=-2.7f;target.hp=target.maxHp=1000;target.flash=target.attackEffect=0;target.enemy=i>=2;target.armor=i==0?HeroArmor.Plate:i==1?HeroArmor.Cloth:HeroArmor.None;run.enemies.Add(target);
        }
        run.controlledId=run.heroes[1].id;return run;
    }
    static void AuthorFrame(MissionRun run,int frame)
    {
        foreach(var u in run.heroes)u.attackEffect=Mathf.Max(0,u.attackEffect-.05f);
        foreach(var u in run.enemies){u.attackEffect=Mathf.Max(0,u.attackEffect-.05f);u.windup=0;}
        // Explicit controlled facts, same identity/material/values before and after. Not a simulated match.
        if(frame==12)Fact(run,0,false,8);
        if(frame==32)Fact(run,0,true,16);
        if(frame==52)Fact(run,1,false,8);
        if(frame==72)Fact(run,2,false,8);
        if(frame==92){Fact(run,3,false,8);GameEventBus.Publish(new SkillCast(1,run.heroes[3].id,"fixture"));}
        if(frame==110)Fact(run,0,false,0);
        if(frame>=30&&frame<100)run.heroes[1].x+=.035f;
        if(frame>=120&&frame<210&&frame%10==0)for(int i=0;i<4;i++)Fact(run,i,frame%30==0,8);
        if(frame==140||frame==180)GameEventBus.Publish(new UiConfirm("audio-essential-command"));
        if(frame==160)GameEventBus.Publish(new SkillAwakened(run.heroes[0].id,"fixture"));
        if(frame>=120&&frame<127){run.enemies[2].windup=(127-frame)*.05f;run.enemies[2].pendingTargetId=run.heroes[2].id;}
        if(frame==128){var a=run.enemies[2];var b=run.heroes[2];a.attackEffect=.18f;GameEventBus.Publish(new HeroHit(1,a.id,b.id,8));GameEventBus.Publish(new HeroDamaged(1,b.id,8,b.hp));}
        if(frame==218){run.enemies[0].nearDeath=true;GameEventBus.Publish(new HeroNearDeath(1,run.enemies[0].id));}
        if(frame==220){run.enemies[0].dead=true;run.enemies[0].hp=0;GameEventBus.Publish(new HeroDied(1,run.enemies[0].id));run.enemies[3].hp=0;}
        run.elapsed=(frame+1)*.05f;
    }
    static void Fact(MissionRun run,int index,bool critical,int damage)
    {
        var a=run.heroes[index];var b=run.enemies[index];a.attackEffect=.18f;a.lastTargetId=b.id;
        GameEventBus.Publish(new HeroHit(1,a.id,b.id,damage));
        if(!b.enemy&&damage>0)GameEventBus.Publish(new HeroDamaged(1,b.id,damage,b.hp));
        if(critical)GameEventBus.Publish(new CriticalHit(1,a.id,b.id,damage));
    }
}
