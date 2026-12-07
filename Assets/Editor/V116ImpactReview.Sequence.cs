using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class V116ImpactReview
{
    static MissionRun Scenario(int count)
    {
        var save=GameSaveService.Current;var heroes=new List<HeroInstance>();
        for(int i=0;i<count;i++)
        {
            var hero=ModularCharacterChecks.ReviewHero(i%2==1);hero.instanceId="impact-review-"+i;hero.weapon=i==0?HeroWeapon.Sword:i==1?HeroWeapon.Mace:HeroWeapon.Staff;
            hero.trust=hero.morale=hero.courage=hero.masterApproval=95;hero.temperament=HeroTemperament.Disciplined;
            hero.currentHealth=hero.maxHealth=500;heroes.Add(hero);
        }
        var run=MissionSimulation.Create(heroes,116019,1,save);run.briefingAcknowledged=true;run.isTutorial=run.isTutorialFirstFloor=false;
        run.heroes.RemoveAll(u=>u.enemy);while(run.enemies.Count>count)run.enemies.RemoveAt(run.enemies.Count-1);
        for(int i=0;i<run.heroes.Count;i++){var u=run.heroes[i];u.x=i*2-2;u.z=0;u.hp=u.maxHp=500;u.attack=8;u.defense=3;}
        for(int i=0;i<run.enemies.Count;i++){var u=run.enemies[i];u.x=i*2-2;u.z=1.7f;u.hp=u.maxHp=500;u.attack=5;u.defense=3;u.enemyArchetype=WorldEnemyArchetype.Goblins;u.weapon=HeroWeapon.Sword;u.fightingUnarmed=false;}
        MissionSimulation.BeginBattle(run);return run;
    }
    static IEnumerator Run(GachaUI ui)
    {
        var quality=GameQualityProfile.Current;V105DomainChecks.Quality(GameQualityTier.Medium);
        var save=GameSaveService.Current;save.tutorialCompleted=true;save.ftue=null;save.story=null;
        ui.StartupUI.DismissForAutomatedTest();ui.Expedition.enabled=false;
        foreach(var world in UnityEngine.Object.FindObjectsOfType<NexusWorldView>())world.enabled=false;
        var fx=CombatPresentationController.Instance;var prefs=CombatPresentationPreferences.Ensure(save);
        prefs.enabled=true;prefs.reduceFlashes=prefs.reduceShake=prefs.noBlood=false;
        GameAudioPreferences.Ensure(save);fx.BeginValidationSampling();
        var arena=ui.GetComponent<ExpeditionArenaView>();var tape=Candidate?ReadTape():new Tape{frames=new Sample[180]};
        Check(tape.fps==20&&tape.frames.Length==180,"Unexpected baseline tape");
        var events=new List<Cue>();Action<HeroHit> hit=e=>events.Add(new Cue{actor=e.attackerId,target=e.victimId,amount=e.damage});
        Action<CriticalHit> critical=e=>{for(int i=events.Count-1;i>=0;i--)if(events[i].actor==e.attackerId&&events[i].target==e.victimId){events[i].critical=true;break;}};
        if(!Candidate){GameEventBus.Subscribe(hit);GameEventBus.Subscribe(critical);}
        Directory.CreateDirectory(Folder+"/Frames");var metrics=new System.Text.StringBuilder("Real GachaDemo arena; actual tape has 1 hero versus 3 enemies, then 3 versus 3. Controlled fixtures, not natural spawn odds.\n");
        int segment=-1;MissionRun run=null;string campaign=null;int rng=save.randomState;var recorder=new Recorder();
        try
        {
            for(int frame=0;frame<(Candidate?120:180);frame++)
            {
                int nextSegment=frame<60?0:1;
                if(nextSegment!=segment)
                {
                    segment=nextSegment;run=Candidate?tape.frames[frame].run:Scenario(segment==0?1:3);save.activeMission=run;
                    arena.Open(run,false);fx.ResetPresentation();fx.BindForValidation(arena,run,arena.AudioCamera);
                    yield return Frame();yield return Frame();campaign=JsonUtility.ToJson(save);
                }
                if(!Candidate)
                {
                    events.Clear();if(run.phase==MissionPhase.Active)MissionSimulation.Step(run,.05f,0,0,false,false,true);
                    tape.frames[frame]=new Sample{segment=segment,run=JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(run)),cues=events.ToArray()};
                }
                else
                {
                    run=tape.frames[frame].run;save.activeMission=run;fx.BindForValidation(arena,run,arena.AudioCamera);
                    foreach(var cue in tape.frames[frame].cues){GameEventBus.Publish(new HeroHit(run.floor,cue.actor,cue.target,cue.amount));if(cue.critical)GameEventBus.Publish(new CriticalHit(run.floor,cue.actor,cue.target,cue.amount));}
                }
                string state=JsonUtility.ToJson(run);fx.TickForValidation(.05f);arena.RenderState(run,false);
                fx.ApplyCameraForValidation();
                Check(state==JsonUtility.ToJson(run),"Presentation mutated logical frame");Check(save.randomState==rng,"Campaign RNG changed");
                yield return Frame();recorder.Save(arena.AudioCamera,Folder+"/Frames/"+frame.ToString("D4")+".jpg");
                if(frame==30||frame==105||frame==150)recorder.Save(arena.AudioCamera,Folder+"/Review-"+frame+".png");
                Check(fx.ActiveParticles<=fx.ParticleLimit&&fx.SpawnedThisFrame<=fx.FrameSpawnLimit,"FX pool budget exceeded");
            }
            if(!Candidate)WriteTape(tape);
            Check(fx.ProcessedHits>0,"No actual combat hits observed");
            metrics.AppendLine("Frames="+(Candidate?120:180)+"; fps=20; simulationStep=.05; hits="+fx.ProcessedHits+"; peakParticles="+fx.PeakParticles+"; peakSpawn="+fx.PeakSpawnedPerFrame);
            metrics.AppendLine("Campaign RNG unchanged. No recorded audio. Capture is deterministic offline rendering, NOT achieved live frame rate.");
            File.WriteAllText(Folder+"/metrics.txt",metrics.ToString());
        }
        finally{if(!Candidate){GameEventBus.Unsubscribe(hit);GameEventBus.Unsubscribe(critical);}recorder.Dispose();arena.Close();V105DomainChecks.Quality(quality);}
    }
}
