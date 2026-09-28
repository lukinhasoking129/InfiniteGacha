using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V053DomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
            CombatFxProfileEditor.Validate();Directory.CreateDirectory("Docs/0.53.0");
            var clock=new PresentationTime();float logicalScale=Time.timeScale;
            clock.HitStop(.04f);clock.Advance(.02f,false);Check(clock.Delta==0,"Hit stop did not freeze presentation");
            clock.Advance(.03f,false);Check(Mathf.Abs(clock.Delta-.01f)<.0001f,"Hit stop integration changed");
            clock.Slow(.3f,.5f);clock.Advance(.1f,false);Check(Mathf.Abs(clock.Delta-.03f)<.0001f,"Slow clock wrong");
            float before=clock.Clock;clock.Advance(.1f,true);Check(clock.Clock==before,"Pause advanced display");
            clock.Advance(float.NaN,false);Check(clock.Clock==before,"Invalid delta entered clock");
            Check(Time.timeScale==logicalScale,"Display clock touched Unity logical time");
            clock.CancelModifiers();clock.Advance(.05f,false);before=clock.Clock;clock.CancelModifiers();
            Check(clock.Clock==before,"Toggling effects rewound animation clock");clock.Advance(.05f,false);
            Check(Mathf.Abs(clock.Clock-before-.05f)<.0001f,"Cancellation retained a slowdown");
            string legacy=File.ReadAllText("Docs/0.45.4/golden-baseline.json");
            var capture=typeof(V0454GoldenMasterChecks).GetMethod("Capture",BindingFlags.NonPublic|BindingFlags.Static);
            object golden=capture.Invoke(null,null);
            typeof(V0454GoldenMasterChecks).GetMethod("Compare",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new[]{golden});
            Check(File.ReadAllText("Docs/0.45.4/golden-baseline.json")==legacy,"P02 baseline was overwritten");
            var profile=Resources.Load<CombatFxProfile>("CombatPresentation/Profile");
            float prior=profile.numberSeconds;
            try {profile.numberSeconds=float.NaN;bool rejected=false;try{CombatFxProfileEditor.Validate();}catch(UnityEditor.Build.BuildFailedException){rejected=true;}Check(rejected,"Invalid numeric profile accepted");}
            finally {profile.numberSeconds=prior;}
            var previousSave=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(GameSaveService.Current));previousSave.combatPresentation=null;
            string previousJson=JsonUtility.ToJson(previousSave);var restoredSave=JsonUtility.FromJson<GameSaveData>(previousJson);
            var newPreferences=CombatPresentationPreferences.Ensure(restoredSave);Check(newPreferences.enabled && !newPreferences.noBlood,"Legacy presentation defaults wrong");
            restoredSave.combatPresentation=null;Check(JsonUtility.ToJson(restoredSave)==previousJson,"Additive migration erased prior campaign");
            var save=GameSaveService.Current;var prefs=CombatPresentationPreferences.Ensure(save);
            int rng=save.randomState;var priorMission=save.activeMission;
            var go=new GameObject("P13 domain pool");var fx=go.AddComponent<CombatPresentationController>();fx.Initialize(null,profile,false);
            var report=new System.Text.StringBuilder("floor,effects_off_hash,effects_on_hash,trace_equal,replay_equal\n");
            try
            {
                foreach(int floor in new[]{1,2,5,10,20})
                {
                    var off=RunFloor(fx,floor,false);var on=RunFloor(fx,floor,true);
                    Check(off.Item1==on.Item1,"Final hash changed with presentation: "+floor);
                    Check(off.Item2==on.Item2,"Tactical trace changed: "+floor);
                    Check(off.Item3==on.Item3,"Replay changed: "+floor);
                    report.AppendLine(floor+","+off.Item1+","+on.Item1+",true,true");
                }
                File.WriteAllText("Docs/0.53.0/determinism.csv",report.ToString());
                prefs.enabled=true;prefs.reduceFlashes=prefs.reduceShake=prefs.noBlood=false;
                var attacker=new CombatUnit {id="p13-hit",weapon=HeroWeapon.Sword,hp=30,maxHp=30};
                var victim=new CombatUnit {id="p13-victim",enemy=true,hp=30,maxHp=30};
                var visualRun=new MissionRun();visualRun.heroes.Add(attacker);visualRun.enemies.Add(victim);
                fx.ResetPresentation();fx.BindForValidation(null,visualRun,null);
                GameEventBus.Publish(new HeroHit(1,attacker.id,victim.id,7));fx.TickForValidation(.01f);int withBlood=fx.ActiveParticles;
                Check(fx.ActiveNumbers==1 && withBlood>0,"Hit has no number or particles");
                fx.TickForValidation(.01f);Check(fx.TimeSource.Delta==0,"Hit did not stop display clock");
                prefs.noBlood=true;fx.ResetPresentation();GameEventBus.Publish(new HeroHit(1,attacker.id,victim.id,7));fx.TickForValidation(.01f);
                Check(fx.ActiveParticles==withBlood-4,"No-blood option did not remove blood burst");
                prefs.reduceShake=prefs.reduceFlashes=true;fx.ResetPresentation();GameEventBus.Publish(new HeroHit(1,attacker.id,victim.id,7));fx.TickForValidation(.01f);
                Check(fx.ActiveParticles==withBlood-7,"Reduced flash still emits flash burst");
                fx.TickForValidation(.01f);Check(fx.TimeSource.Delta>0,"Reduced motion still hit-stops");
                prefs.reduceShake=prefs.reduceFlashes=prefs.noBlood=false;fx.ResetPresentation();
                int dramatic=fx.DramaCount;GameEventBus.Publish(new HeroNearDeath(1,attacker.id));fx.TickForValidation(.01f);
                Check(fx.DramaCount==dramatic+1,"Near-death moment missing");
                fx.ResetPresentation();visualRun.currentRoomType=TowerRoomType.Boss;victim.hp=0;dramatic=fx.DramaCount;
                GameEventBus.Publish(new HeroHit(1,attacker.id,victim.id,7));visualRun.enemies.Remove(victim);fx.TickForValidation(.01f);
                Check(fx.ActiveNumbers==1 && fx.DramaCount==dramatic+1,"Final boss blow lost on wave replacement");
                prefs.enabled=true;fx.ResetPresentation();fx.BindForValidation(null,null,null);
                foreach(CombatFxElement tag in Enum.GetValues(typeof(CombatFxElement)))
                {fx.ResetPresentation();fx.TaggedSkillForValidation(Vector3.zero,tag,2);fx.TickForValidation(.01f);Check(fx.ActiveParticles>0,"Missing elemental display: "+tag);}
                fx.ResetPresentation();
                for(int frame=0;frame<50;frame++)
                {
                    fx.StressParticlesForValidation(3740);Check(fx.SpawnedThisFrame<=profile.pcSpawnPerFrame,"PC spawn cap exceeded");
                    fx.TickForValidation(.05f);Check(fx.ActiveParticles<=profile.pcParticles,"PC alive cap exceeded");
                }
                Check(fx.DroppedParticles>0,"Crowd saturation was not bounded");
                Check(fx.GetComponentsInChildren<MeshRenderer>().Length==1,"Particle draw objects unbounded");
                string migrated=JsonUtility.ToJson(save);var restored=JsonUtility.FromJson<GameSaveData>(migrated);
                Check(restored.saveVersion==GameSaveData.LatestVersion && restored.combatPresentation!=null,"Save format/migration changed");
                Check(restored.randomState==rng,"Presentation consumed campaign RNG");
                File.WriteAllText("Docs/0.53.0/vfx-budget-pc.csv","requests_per_frame,frames,alive_limit,peak_alive,spawn_limit,peak_spawn,dropped\n3740,50,"+
                    fx.ParticleLimit+","+fx.PeakParticles+","+fx.FrameSpawnLimit+","+fx.PeakSpawnedPerFrame+","+fx.DroppedParticles+"\n");
            }
            finally{save.activeMission=priorMission;UnityEngine.Object.DestroyImmediate(go);}
            var mobileObject=new GameObject("P13 mobile budget");var mobile=mobileObject.AddComponent<CombatPresentationController>();mobile.Initialize(null,profile,true);
            try
            {
                for(int i=0;i<50;i++){mobile.StressParticlesForValidation(3740);Check(mobile.SpawnedThisFrame<=32,"Mobile emission budget");mobile.TickForValidation(.05f);Check(mobile.ActiveParticles<=256,"Mobile alive budget");}
                File.WriteAllText("Docs/0.53.0/vfx-budget-mobile.csv","requests_per_frame,frames,alive_limit,peak_alive,spawn_limit,peak_spawn,dropped\n3740,50,"+
                    mobile.ParticleLimit+","+mobile.PeakParticles+","+mobile.FrameSpawnLimit+","+mobile.PeakSpawnedPerFrame+","+mobile.DroppedParticles+"\n");
            }
            finally{UnityEngine.Object.DestroyImmediate(mobileObject);}
            Check(GameSaveService.Current.randomState==rng,"Mobile VFX consumed campaign RNG");
            File.WriteAllText("Docs/0.53.0/domain-results.txt","Checks: "+checks+"\nGolden P02 and effects on/off final/tactical/replay hashes: passed\nNative mobile FPS/thermal: not certified\n");
            Debug.Log("[V053 Domain] PASS: "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static Tuple<int,int,int> RunFloor(CombatPresentationController fx,int floor,bool effects)
    {
        var save=new GameSaveData {tutorialCompleted=true,worldSeed=530000,worldName="P13 QA",worldDifficulty=WorldDifficulty.Standard,worldEnemyArchetype=WorldEnemyArchetype.Goblins};
        NexusBaseRules.InitializeNewLayout(save);var heroes=new List<HeroInstance>();
        for(int i=0;i<(floor==10?10:5);i++)
        {
            var hero=ModularCharacterChecks.ReviewHero(i%2==1);hero.instanceId="p13-"+i;hero.starGrade=2;hero.level=8;
            hero.attack=12;hero.defense=8;hero.currentHealth=hero.maxHealth=90;hero.trust=hero.courage=hero.morale=80;heroes.Add(hero);save.heroes.Add(hero);
        }
        var run=MissionSimulation.Create(heroes,530000+floor*37,floor,save);run.briefingAcknowledged=true;
        MissionSimulation.BeginBattle(run);MissionReplayRules.Begin(save,run);
        if(floor==10 && !effects)
        {
            Check(run.alliedNpcInitial==500 && run.enemyArmyInitial==3240,"Large mission fixture is not Valemural");
            File.WriteAllText("Docs/0.53.0/valemural-fixture.csv","floor,allied_abstract,enemy_abstract,active_hero_actors,active_enemy_actors\n10,"+run.alliedNpcInitial+","+run.enemyArmyInitial+","+run.heroes.Count+","+run.enemies.Count+"\n");
        }
        CombatPresentationPreferences.Ensure(GameSaveService.Current).enabled=effects;fx.ResetPresentation();fx.BindForValidation(null,run,null);
        int trace=17;
        for(int i=0;i<96 && run.phase==MissionPhase.Active;i++)
        {
            bool cast=i%29==0;MissionReplayRules.CaptureInput(save,run,0,0,false,cast,true);
            MissionSimulation.Step(run,.05f,0,0,false,cast,true);fx.TickForValidation(.05f);
            unchecked{trace=trace*31+MissionReplayRules.Checksum(run);}
        }
        if(run.phase==MissionPhase.Active){MissionReplayRules.RecordRetreat(save,run,true);MissionSimulation.Retreat(run,true);}
        var record=MissionReplayRules.Complete(save,run);Check(record!=null,"Replay missing");
        var playback=MissionReplayRules.CreatePlayback(record,out var cursor,out string message);Check(playback!=null,message);
        int guard=0;while(MissionReplayRules.StepPlayback(playback,cursor) && guard++<200){}
        Check(cursor.finished && cursor.checksumMatches,"Replay verification failed");
        return Tuple.Create(MissionReplayRules.Checksum(run),trace,MissionReplayRules.Checksum(playback));
    }
}
