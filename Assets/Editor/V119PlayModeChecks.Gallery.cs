using UnityEngine;

public static partial class V119PlayModeChecks
{
    static MissionRun GalleryFixture()
    {
        var run=new MissionRun{floor=1,phase=MissionPhase.Active,briefingAcknowledged=true,weather=MissionWeather.Clear,timeOfDay=MissionTimeOfDay.Day,battlefield=BattlefieldType.OpenPlains};
        var weapons=new[]{HeroWeapon.LongSword,HeroWeapon.Mace,HeroWeapon.Spear,HeroWeapon.Crossbow,HeroWeapon.Pistol,HeroWeapon.Staff};
        for(int i=0;i<weapons.Length;i++)
        {
            var unit=V115DomainChecks.Sample(weapons[i]);unit.id="gallery-source-"+i;unit.x=(i-2.5f)*1.7f;unit.z=0;unit.hp=unit.maxHp=1000;unit.flash=unit.attackEffect=0;run.heroes.Add(unit);
            var target=V115DomainChecks.Sample(HeroWeapon.Sword);target.id="gallery-target-"+i;target.x=unit.x;target.z=-2.2f;target.hp=target.maxHp=1000;target.flash=target.attackEffect=0;target.enemy=true;target.armor=i%3==0?HeroArmor.Plate:i%3==1?HeroArmor.Cloth:HeroArmor.None;run.enemies.Add(target);
        }
        run.controlledId=run.heroes[2].id;return run;
    }
    static void AuthorGallery(MissionRun run,int frame)
    {
        foreach(var unit in run.heroes)unit.attackEffect=Mathf.Max(0,unit.attackEffect-.05f);
        for(int i=0;i<6;i++)if(frame==8+i*28)Fact(run,i,i%2==0,8);
        if(frame==180||frame==200||frame==220)for(int i=0;i<6;i++)Fact(run,i,frame==200,8);
        run.elapsed=(frame+1)*.05f;
    }
}
