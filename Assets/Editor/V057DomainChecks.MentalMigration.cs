using System;
using System.IO;
using System.Reflection;
using UnityEngine;

public static partial class V057DomainChecks
{
    static void Mentality()
    {
        var save=Fixture();var run=Run(save);var hero=run.heroes[0];var enemy=run.enemies[0];
        hero.killingAversion=KillingAversion.Humans;enemy.enemyArchetype=WorldEnemyArchetype.Bandits;int hp=enemy.hp;
        Private("Hit",run,hero,enemy,100);Check(enemy.hp==hp && hero.refusesTarget,"Ethical restriction did not block damage");
        enemy.enemyArchetype=WorldEnemyArchetype.Goblins;Check(MissionMentalRules.CanStrike(run,hero,enemy),"Ethics blocked unrelated target");
        hero.killingAversion=KillingAversion.Animals;enemy.enemyArchetype=WorldEnemyArchetype.Wolves;
        Check(!MissionMentalRules.CanStrike(run,hero,enemy),"Animal-specific refusal missing");
        hero.mentalState=MentalState.Fury;Check(MissionMentalRules.CanStrike(run,hero,run.heroes[1]),"Fury cannot override ethics during hostile conflict");
        hero.mentalState=MentalState.Stable;hero.sanity=0;hero.mentalPenaltyPercent=0;MissionMentalRules.UpdateState(run,hero);
        Check(hero.mentalState==MentalState.Despair && MissionMentalRules.Penalty(hero)==80 && MissionMentalRules.WorseningFactor(run,hero)<=.201f,"Despair has no 80% consequence");
        save=Fixture();run=Run(save);var witness=run.heroes[1];var composed=run.heroes[2];
        witness.hasComposure=false;composed.hasComposure=true;composed.composureLevel=5;witness.sanity=composed.sanity=100;
        MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.FatalWound);
        Check(composed.sanity>witness.sanity && witness.witnessedDeaths==1,"Composure does not buffer bereavement");
        var bonded=save.heroes[1];bonded.masterApproval=15;bonded.bonds.Add(new HeroBond{targetHeroId=save.heroes[0].instanceId,affinity=90});
        run.phase=MissionPhase.Victory;CampaignRules.SettleMission(save,out _);
        Check(bonded.trauma>0 && bonded.crisisTolerance>0 && bonded.wantsToLeaveParty && !string.IsNullOrEmpty(bonded.mourningMessage),"Survivor has no grief/tolerance/protest");
        int trauma=bonded.trauma;MemorialRules.Settle(save,run);Check(bonded.trauma==trauma,"Bereavement repeatedly applied");
        save.nexusBuildings.Add(new NexusBuildingState{instanceId="hall",type=NexusBuildingType.MemoryHall});
        int stress=bonded.stress;Check(MemorialRules.Tribute(save,save.heroMemorials[0].id) && bonded.stress<stress,"Tribute gives no consolation");
        Check(!MemorialRules.Tribute(save,save.heroMemorials[0].id) && !save.heroes[0].isAlive,"Repeated tribute/temporary resurrection");
        save=Fixture();var absent=save.heroes[2];absent.bonds.Add(new HeroBond{targetHeroId=save.heroes[0].instanceId,affinity=80});
        run=MissionSimulation.Create(save.heroes.GetRange(0,2),570123,2,save);save.activeMission=run;
        MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.FatalWound);run.phase=MissionPhase.Victory;CampaignRules.SettleMission(save,out _);
        Check(absent.trauma>0 && absent.currentHealth==absent.maxHealth,"Friends in the base ignore death");
        // Existing Fury trigger: hostile rival, pressure, deterministic pulse, melee reach.
        save=Fixture();run=Run(save);hero=run.heroes[0];hero.internalHostility=100;hero.rivalHeroId=run.heroes[1].id;hero.sanity=5;
        hero.x=run.heroes[1].x;hero.z=run.heroes[1].z;
        for(int i=0;i<100 && !run.internalConflictOccurred;i++){run.elapsed=i*3.6f;Private("ResolveInternalConflict",run,.05f);}
        Check(run.internalConflictOccurred && hero.mentalState==MentalState.Fury && hero.friendlyFireAttacks>0,"Fury has no actual friendly-fire trigger");
    }
    static void Determinism()
    {
        var save=Fixture();var run=Run(save);var copy=JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(run));
        int rng=save.randomState;int summons=save.advancedPullsSinceLegendary;
        MortalityRules.MarkDead(run,run.heroes[0],HeroDeathCause.FatalWound);
        MortalityRules.MarkDead(copy,copy.heroes[0],HeroDeathCause.FatalWound);
        for(int i=0;i<120;i++){MissionSimulation.Step(run,.05f,0,0,false,false,true);MissionSimulation.Step(copy,.05f,0,0,false,false,true);}
        Check(MissionReplayRules.Checksum(run)==MissionReplayRules.Checksum(copy),"New mortality simulation is nondeterministic");
        Check(save.randomState==rng && save.advancedPullsSinceLegendary==summons,"Presentation/ethics consumed campaign RNG");
        var a=new HeroMemorialRecord();var b=new HeroMemorialRecord();MemorialRelicRules.Generate(a,save.heroes[0]);MemorialRelicRules.Generate(b,save.heroes[0]);
        Check(a.relicId==b.relicId && a.relicSeed==b.relicSeed,"Relic is not seed deterministic");
        var artisan=save.heroes[0];artisan.aptitudes.Clear();artisan.aptitudes.Add(new HeroAptitudeInstance{type=HeroAptitudeType.Cooking,level=2});
        MemorialRelicRules.Generate(a,artisan);Check(a.relicId=="cup","Relic ignores original profession");
        foreach(string value in new[]{"0.0","-1.234","2.5E-09"})
            Check(MortalityRules.LegacyChecksumJson("{\"x\":1,\"nextKillingRefusalNotice\":"+value+",\"y\":2}")=="{\"x\":1,\"y\":2}","Legacy checksum decimal filtering");
        var legacy=Run(Fixture());legacy.mortalityRulesVersion=0;int original=MissionReplayRules.Checksum(legacy);
        legacy.heroes[0].fatalCause=HeroDeathCause.Hemorrhage;legacy.heroes[0].refusedTargetId="unused";
        Check(original==MissionReplayRules.Checksum(legacy),"Added metadata invalidated old replay checksums");
        save=Fixture();run=Run(save,1);
        MissionReplayRules.Begin(save,run);
        for(int i=0;i<3000 && run.phase==MissionPhase.Active;i++)
        {
            if(run.choosingRoute)
            {var nodes=TowerRules.AvailableNodes(run);Check(nodes.Count>0,"Replay route missing");MissionReplayRules.RecordNode(save,run,nodes[0].id);TowerRules.EnterNode(run,nodes[0].id,out _);}
            if(run.awaitingRoomChoice){MissionReplayRules.RecordChoice(save,run,0);TowerRules.ResolveChoice(run,0,out _);}
            run.briefingAcknowledged=true;MissionReplayRules.CaptureInput(save,run,0,0,false,false,true);MissionSimulation.Step(run,.05f,0,0,false,false,true);
        }
        Check(run.phase!=MissionPhase.Active,"New rules replay fixture never terminates");
        var replay=MissionReplayRules.Complete(save,run);
        var playback=MissionReplayRules.CreatePlayback(replay,out var cursor,out _);
        for(int i=0;i<replay.totalTicks+5 && !cursor.finished;i++)MissionReplayRules.StepPlayback(playback,cursor);
        Check(cursor.finished && cursor.checksumMatches,"New rules replay differs from recorded combat");
    }
    static void Migration()
    {
        var save=Fixture();save.saveVersion=41;save.mortalityRulesVersion=0;
        var run=Run(save);run.mortalityRulesVersion=0;
        save.heroes[1].isAlive=false;save.heroes[1].deathFloor=5;
        string equipment=JsonUtility.ToJson(save.equipmentInventory[1]);int money=save.gold,gem=save.gems,random=save.randomState;
        save.Upgrade();Check(save.saveVersion==GameSaveData.LatestVersion && save.mortalityRulesVersion==1 && run.mortalityRulesVersion==0,"Rule-version migration changed active replay");
        Check(MemorialRules.Find(save,save.heroes[1].instanceId).equipmentState==MemorialEquipmentState.LegacyRetained &&
            EquipmentGachaRules.Find(save,"sword-1")!=null,"Legacy items retroactively lost");
        Check(save.gold==money && save.gems==gem && save.randomState==random && JsonUtility.ToJson(save.equipmentInventory[1])==equipment,"Migration changed economy/equipment");
        string json=JsonUtility.ToJson(save);var clone=JsonUtility.FromJson<GameSaveData>(json);clone.Upgrade();
        Check(clone.heroMemorials.Count==save.heroMemorials.Count && !clone.heroes[1].isAlive,"Memorial roundtrip duplicated/resurrected");
        using(GameSaveService.OpenIsolatedValidationStore())
        {
            var current=typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic);
            current.SetValue(null,clone);GameSaveService.Save();GameSaveService.Reload();
            Check(GameSaveService.Current.heroMemorials.Count==1 && !GameSaveService.Current.heroes[1].isAlive,"Disk save lost death history");
        }
        // Real previous campaign is READ ONLY. Migration runs on its copy in an isolated temporary store.
        string personal=Path.Combine(Application.persistentDataPath,"infinite_gacha_save.json");
        if(File.Exists(personal))
        {
            string original=File.ReadAllText(personal);var before=JsonUtility.FromJson<GameSaveData>(original);
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                File.WriteAllText(GameSaveService.SavePath,original);GameSaveService.Reload();var migrated=GameSaveService.Current;
                Check(migrated.gold==before.gold && migrated.gems==before.gems && migrated.heroes.Count==before.heroes.Count &&
                    migrated.highestTowerFloor==before.highestTowerFloor && migrated.missionReplays.Count==before.missionReplays.Count,"Real previous save migration lost progress");
                foreach(var replay in before.missionReplays)
                    Check(JsonUtility.ToJson(replay)==JsonUtility.ToJson(migrated.missionReplays.Find(r=>r.replayId==replay.replayId)),"Existing replay rewritten");
                GameSaveService.Save();GameSaveService.Reload();Check(GameSaveService.Current.heroMemorials.Count==migrated.heroMemorials.Count,"Real save memorial migration not durable");
            }
            Check(File.ReadAllText(personal)==original,"Personal save was touched");
        }
    }
}
