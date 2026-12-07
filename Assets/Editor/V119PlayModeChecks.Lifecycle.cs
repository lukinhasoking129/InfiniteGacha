using System;
using System.Collections;
using UnityEngine;

public static partial class V119PlayModeChecks
{
    static IEnumerator RunLifecycle()
    {
        var save=GameSaveService.Current;var prefs=GameAudioPreferences.Ensure(save);string original=JsonUtility.ToJson(save);
        var catalog=UnityEngine.Object.Instantiate(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath));
        foreach(var cue in catalog.cues)cue.cooldown=0;
        var node=new GameObject("V119 native lifecycle");var manager=node.AddComponent<GameAudioManager>();manager.Initialize(catalog,12);manager.enabled=false;
        var router=node.AddComponent<GameAudioEventRouter>();router.Initialize(null);
        int cues=0;Action<AudioCueRequested> receive=e=>cues++;GameEventBus.Subscribe(receive);
        try
        {
            manager.PumpCaptureForValidation();
            GameEventBus.Publish(new HeroHit(1,"source","target",8));GameEventBus.Publish(new HeroDamaged(1,"target",8,92));GameEventBus.Publish(new CriticalHit(1,"source","target",8));
            Check(router.PendingFacts==1&&cues==0,"Native pre-LateUpdate pairing failed");yield return Frame();yield return Frame();
            Check(router.PendingFacts==0&&router.ContactFeedback==1&&cues==1,"Native LateUpdate did not consolidate to one neutral contact");
            GameEventBus.Publish(new HeroHit(1,"source","target",8));router.enabled=false;
            Check(router.PendingFacts==0,"Native OnDisable retained pending cue");int contacts=router.ContactFeedback;
            GameEventBus.Publish(new HeroHit(1,"source","target",8));yield return Frame();
            Check(router.ContactFeedback==contacts&&router.PendingFacts==0,"Disabled listener still handles facts");
            for(int i=0;i<12;i++){router.enabled=true;router.enabled=false;}
            router.enabled=true;cues=0;GameEventBus.Publish(new HeroHit(1,"source","target",8));yield return Frame();yield return Frame();
            Check(cues==1,"Enable cycles multiplied subscriptions");manager.PumpCaptureForValidation();
            manager.SetCombatPaused(true);Check(!manager.TryPlay("weapon.sword")&&manager.TryPlay("ui.confirm"),"Paused combat/UI admission");yield return Frame();
            manager.SetCombatPaused(false);Check(manager.TryPlay("weapon.sword"),"Resume admission");
            int sources=node.GetComponentsInChildren<AudioSource>().Length;
            for(int i=0;i<1000;i++){manager.StopEffects();manager.TryPlay("weapon.sword");}
            Check(node.GetComponentsInChildren<AudioSource>().Length==sources&&sources==15,"Repeated native play grew sources");
            prefs.sfx=0;manager.ApplyPreferences();Check(catalog.mixer.GetFloat("SfxVolume",out float db)&&db<=-79,"SFX off not applied to existing mixer");
            prefs.sfx=.8f;manager.ApplyPreferences();
            Check(save.randomState==JsonUtility.FromJson<GameSaveData>(original).randomState,"Presentation consumed campaign RNG");
            var fx=node.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);fx.BeginValidationSampling();
            var mission=new MissionRun();mission.heroes.Add(new CombatUnit{id="fx-source",hp=100,maxHp=100,weapon=HeroWeapon.Sword});mission.enemies.Add(new CombatUnit{id="fx-target",enemy=true,hp=100,maxHp=100});
            save.activeMission=mission;CombatPresentationPreferences.Ensure(save).enabled=true;fx.BindForValidation(null,mission,null);
            string logical=JsonUtility.ToJson(mission);GameEventBus.Publish(new HeroHit(1,"fx-source","fx-target",8));GameEventBus.Publish(new HeroDamaged(1,"fx-target",8,92));GameEventBus.Publish(new CriticalHit(1,"fx-source","fx-target",8));
            fx.TickForValidation(.05f);Check(fx.ProcessedHits==1&&fx.ProducedNumbers==1&&fx.CriticalUpgrades==1,"Native overlap duplicates numbers/impacts");
            Check(fx.ImpactBursts==1&&fx.GlobalHitStops==0,"Native critical duplicates burst or freezes all units");
            Check(logical==JsonUtility.ToJson(mission),"Native feedback changed authoritative unit state");
            yield return Frame();yield return Frame();
            Check(fx.ProcessedHits==1&&fx.ProducedNumbers==1,"LateUpdate duplicated primary feedback");
        }
        finally
        {
            GameEventBus.Unsubscribe(receive);UnityEngine.Object.DestroyImmediate(node);UnityEngine.Object.DestroyImmediate(catalog);
            JsonUtility.FromJsonOverwrite(original,save);
        }
    }
}
