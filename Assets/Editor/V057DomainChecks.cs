using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// New rules have their own fixtures; legacy golden fixtures keep their rule version.
public static partial class V057DomainChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static GameSaveData Fixture(int count=3)
    {
        var save=V055DomainChecks.Fixture(57001);save.Upgrade();save.heroes.Clear();save.tutorialCompleted=true;
        save.equipmentInventory.Clear();
        save.mortalityRulesVersion=MortalityRules.CurrentVersion;save.saveVersion=GameSaveData.LatestVersion;
        save.partyHeroIds.Clear();save.partyPresets[0].heroIds.Clear();
        for(int i=0;i<count;i++)
        {
            var hero=new HeroInstance{instanceId="memory-"+i,displayName=i==0?"Lia Ardent":i==1?"Caio Vale":"Nara Fenn",
                gender=i%2==0?HeroGender.Feminino:HeroGender.Masculino,visualSeed=44510+i*213,
                heroClassName="Novato",role=HeroRole.Vanguard,starGrade=2,level=8,maxHealth=140,currentHealth=140,
                strength=23,resistance=22,intelligence=12,agility=20,attack=23,defense=22,
                weapon=HeroWeapon.LongSword,temperament=HeroTemperament.Disciplined,
                masterApproval=80,leaderTrust=80,teamwork=80,courage=65,willpower=65,
                killingAversionVersion=1};
            hero.race=HeroRace.Human;hero.raceVersion=WorldGenerationRules.CurrentProfileVersion;
            hero.worldCultureId=WorldContent.Culture(HeroRace.Human).id; // Explicit human fixture exercises the final modular pipeline.
            HeroIdentityRules.UpgradeHero(hero);save.heroes.Add(hero);save.partyHeroIds.Add(hero.instanceId);save.partyPresets[0].heroIds.Add(hero.instanceId);
            var item=new EquipmentInstance{instanceId="sword-"+i,displayName="Espada de viagem",kind=EquipmentKind.Weapon,
                weapon=HeroWeapon.LongSword,rankVersion=1,rank=EquipmentRank.C,conditionVersion=1,durability=70,maxDurability=80,sharpness=90};
            save.equipmentInventory.Add(item);hero.equippedMainHandId=hero.equippedWeaponId=item.instanceId;hero.weaponSlotVersion=2;
        }
        save.partyPresets[0].name="Vigília";save.Upgrade();return save;
    }
    public static MissionRun Run(GameSaveData save,int floor=2)
    {
        var run=MissionSimulation.Create(save.heroes,570123,floor,save);run.briefingAcknowledged=true;save.activeMission=run;save.missionInProgress=true;return run;
    }
    static object Private(string method,params object[] args)=>typeof(MissionSimulation).GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        try
        {
            Death();Equipment();Injuries();Mentality();Determinism();Migration();
            Directory.CreateDirectory("Docs/0.57.0");File.WriteAllText("Docs/0.57.0/domain-checks.txt","PASS "+checks+"\nNew mortality rules v1; campaign format 42; isolated save migration.\n");
            Debug.Log("V057_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Death()
    {
        var save=Fixture();var run=Run(save);var dead=run.heroes[0];
        MortalityRules.MarkDead(run,dead,HeroDeathCause.Hemorrhage);run.phase=MissionPhase.Victory;
        Check(CampaignRules.SettleMission(save,out _),"Settlement failed");var hero=save.heroes[0];
        Check(!hero.isAlive && hero.currentHealth==0,"Fatal casualty restored by return");
        CampaignRules.Rest(save,out _);save.Upgrade();
        Check(!hero.isAlive && hero.currentHealth==0,"Rest/migration resurrected a dead hero");
        Check(!NexusRules.Treat(save,hero.instanceId,out _) && !NexusRules.Promote(save,hero.instanceId,out _),"Dead hero treat/promote path");
        Check(!CampaignRules.Equip(save,hero.instanceId,HeroWeapon.LongSword,HeroArmor.None,out _),"Dead hero equipped as recruit");
        Check(MemorialRules.Find(save,hero.instanceId).cause==HeroDeathCause.Hemorrhage,"Hemorrhage cause discarded");
        int before=save.heroMemorials.Count;Check(!CampaignRules.SettleMission(save,out _) && before==save.heroMemorials.Count,"Duplicate settlement");
        foreach(bool expired in new[]{false,true})
        {
            save=Fixture();run=Run(save);var critical=run.heroes[0];critical.hp=0;critical.nearDeath=true;critical.bleeding=true;critical.bleedOutTime=expired?0:5;
            if(expired)Private("Timers",run,critical,.05f);
            run.phase=MissionPhase.Victory;CampaignRules.SettleMission(save,out _);
            Check(save.heroes[0].isAlive!=expired,"Near-death deadline ignored");
            Check(expired?save.heroes[0].currentHealth==0:save.heroes[0].currentHealth==save.heroes[0].maxHealth,"Healing before deadline not honored");
        }
        save=Fixture();run=Run(save);var bleeding=run.heroes[0];bleeding.hp=1;bleeding.bleeding=true;bleeding.bleedPulse=.99f;
        Private("Timers",run,bleeding,.05f);Check(bleeding.hp==0 && (bleeding.nearDeath||bleeding.dead),"Bleeding never reaches zero");
        if(!bleeding.dead){bleeding.bleedOutTime=.01f;Private("Timers",run,bleeding,.05f);}
        Check(bleeding.dead && bleeding.fatalCause==HeroDeathCause.Hemorrhage,"Hemorrhage did not kill permanently");
        save=Fixture();run=Run(save);run.heroes[0].hp=0;run.heroes[0].nearDeath=false;save.Upgrade();
        Check(run.heroes[0].dead,"Reload granted a new protected rescue timer");
        save=Fixture();run=Run(save);run.mortalityRulesVersion=0;run.heroes[0].hp=0;run.heroes[0].nearDeath=false;save.Upgrade();
        Check(run.heroes[0].dead && !run.heroes[0].nearDeath,"Legacy reload still manufactures protected rescue");
        save=Fixture();run=Run(save);save.heroes[0].isAlive=false;save.Upgrade();
        Check(run.heroes[0].dead && run.heroes[0].hp==0,"Reload revived a dead roster member inside active expedition");
        save=Fixture();run=Run(save);var exhausted=run.heroes[1];exhausted.sanity=exhausted.mana=exhausted.energy=0;
        exhausted.nearDeath=true;exhausted.hp=0;exhausted.bleedOutTime=3.5f;exhausted.mentalState=MentalState.Despair;
        save.Upgrade();
        Check(exhausted.sanity==0 && exhausted.mana==0 && exhausted.energy==0 && exhausted.bleedOutTime==3.5f && exhausted.mentalState==MentalState.Despair,"Reload restored depleted resources or delayed death");
        foreach(bool daily in new[]{false,true})
        {
            save=Fixture();run=Run(save);run.isDailyDungeon=daily;MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.FatalWound);
            run.phase=MissionPhase.Victory;CampaignRules.SettleMission(save,out _);Check(!save.heroes[0].isAlive,"Daily/tutorial granted immortality");
        }
    }
    static void Equipment()
    {
        var save=Fixture();var run=Run(save);var hero=save.heroes[0];
        save.cargoItems.Add(new CargoItemInstance{instanceId="bag",displayName="Bolsa"});hero.equippedCargoId="bag";
        save.potions.Add(new PotionInstance{instanceId="dose",displayName="Poção",quantity=2});
        run.heroes[0].carriedConsumables.Add(new MissionConsumableState{instanceId="dose",displayName="Poção"});
        MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.FatalWound);run.phase=MissionPhase.Victory;CampaignRules.SettleMission(save,out _);
        var record=MemorialRules.Find(save,hero.instanceId);
        Check(record.equipmentState==MemorialEquipmentState.AwaitingCollection && record.teamName=="Vigília","Missing survivor/party escrow");
        Check(EquipmentGachaRules.Find(save,"sword-0")==null && record.equipment.Count==1 && save.cargoItems.Count==0,"Dead items immediately usable");
        Check(record.consumables.Count==1 && save.potions[0].quantity==1,"Dead carried dose not escrowed");
        Check(!MemorialRules.Collect(save,record.id,false,out _),"Collection without Hall/carrier");
        Check(MemorialRules.Collect(save,record.id,true,out _) && save.cargoItems.Count==1 && save.potions[0].quantity==2,"Survivor cannot return equipment");
        Check(!MemorialRules.Collect(save,record.id,true,out _) && save.potions[0].quantity==2,"Equipment collection duplicated");
        EquipmentGachaRules.Find(save,"sword-0").durability=1;Check(record.equipment[0].durability!=1,"Memory equipment changes after recovery");
        foreach(bool special in new[]{false,true})
        {
            save=Fixture();run=Run(save);run.isSpecialMission=special;
            if(!special)foreach(var unit in run.heroes)MortalityRules.MarkDead(run,unit,HeroDeathCause.FatalWound);
            run.phase=MissionPhase.Defeat;CampaignRules.SettleMission(save,out _);
            Check(save.heroes.TrueForAll(h=>!h.isAlive) && save.heroMemorials.Count==3,"Special failure did not kill entire deployed team");
            Check(save.equipmentInventory.Count==0 && save.heroMemorials.TrueForAll(r=>r.equipmentState==MemorialEquipmentState.Lost),"Annihilation retained equipped items");
            save.nexusBuildings.Add(new NexusBuildingState{instanceId="hall",type=NexusBuildingType.MemoryHall});
            Check(!MemorialRules.Collect(save,save.heroMemorials[0].id,false,out _),"Hall bypassed total-loss rule");
        }
    }
    static void Injuries()
    {
        var run=Run(Fixture());var unit=run.heroes[0];unit.weapon=HeroWeapon.Bow;unit.range=7;unit.offHandWeapon=HeroWeapon.Shield;
        unit.injuredRegion=VitalPoint.LeftArm;unit.combatInjury=CombatInjury.SeveredArm;MortalityRules.EnforceInjury(run,unit);
        Check(unit.offHandWeapon==HeroWeapon.None && unit.fightingUnarmed && (float)Private("EffectiveRange",run,unit)<=1.11f,"Severed arm still grips bow/shield");
        var clone=JsonUtility.FromJson<CombatUnit>(JsonUtility.ToJson(run.heroes[1]));clone.x=clone.z=0;clone.speed=3;
        unit=JsonUtility.FromJson<CombatUnit>(JsonUtility.ToJson(clone));unit.combatInjury=CombatInjury.SeveredLeg;
        Private("Move",run,clone,6f,0f,.05f);Private("Move",run,unit,6f,0f,.05f);Check(unit.x<clone.x*.6f,"Lost leg has no movement consequence");
        unit=run.heroes[1];unit.range=8;float sight=(float)Private("EffectiveRange",run,unit);unit.combatInjury=CombatInjury.LostEye;
        Check((float)Private("EffectiveRange",run,unit)<sight,"Lost eye has no aiming consequence");
        unit.combatInjury=CombatInjury.CrushedHand;unit.hasPainResistance=false;int pain=(int)Private("ModifiedPower",run,unit,100);
        unit.hasPainResistance=true;unit.painResistanceLevel=4;Check((int)Private("ModifiedPower",run,unit,100)>pain,"Pain Resistance is descriptive only");
        unit=run.enemies[0];unit.injuredRegion=VitalPoint.RightArm;unit.combatInjury=CombatInjury.SeveredArm;MortalityRules.EnforceInjury(run,unit);
        Check(unit.fightingUnarmed,"Enemy limb injury has no grip effect");
    }
}
