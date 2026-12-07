using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class V119DomainChecks
{
    static void Refinement()
    {
        var library=Resources.Load<GameAudioLayerLibrary>(GameAudioLayerLibrary.ResourcePath);
        Check(library!=null&&library.layers.Length==36,"Authored layer library incomplete");
        long decoded=Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath).cues.SelectMany(c=>c.clips).Where(c=>c!=null&&c.loadType==AudioClipLoadType.DecompressOnLoad).Sum(c=>(long)c.samples*c.channels*4);
        foreach(var layer in library.layers)
        {
            Check(layer.clips.Length==6,"Six variants required");
            foreach(var clip in layer.clips)
            {
                Check(clip!=null&&clip.channels==1&&clip.frequency==24000,"Mono24k authored clip");
                var samples=new float[clip.samples];Check(clip.GetData(samples,0),"Cannot read authored PCM");decoded+=samples.Length*4L;
                Check(samples.All(x=>!float.IsNaN(x)&&!float.IsInfinity(x)&&Mathf.Abs(x)<.69f),"Invalid/clipped sample");
                Check(Mathf.Abs(samples[0])<.0001f&&Mathf.Abs(samples[samples.Length-1])<.0001f,"No sample-authored endpoint fade");
            }
        }
        Check(decoded<=8*1024*1024,"Combined decoded budget");File.WriteAllText(folder+"/authored-budget.txt",decoded+"B total decoded cues; original catalog unchanged. Synthetic/provisional, no hearing PASS.");
        var catalog=UnityEngine.Object.Instantiate(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath));
        var node=new GameObject("V119 refined pool");var audio=node.AddComponent<GameAudioManager>();audio.Initialize(catalog,12);
        try
        {
            var before=JsonUtility.ToJson(GameSaveService.Current);float initial=audio.BackgroundGain;
            Check(audio.TryPlay("ui.click")&&audio.BackgroundGain==initial&&audio.EssentialPlayed==0,"Ordinary click ducks battle/music");
            audio.StopEffects();audio.SetCombatPaused(true);Check(audio.TryPlay("ui.confirm")&&!audio.TryPlay("weapon.sword"),"UI/pause policy");audio.SetCombatPaused(false);audio.StopEffects();
            Check(audio.TryPlay(new AudioCueRequested("weapon.sword",emitter:"a",ticket:1)),"First official ticket");
            Check(audio.TryPlay(new AudioCueRequested("weapon.sword",emitter:"b",ticket:2)),"Different attacker swallowed");
            Check(audio.TryPlay(new AudioCueRequested("weapon.sword",emitter:"a",ticket:3)),"Different official contact swallowed");
            Check(!audio.TryPlay(new AudioCueRequested("weapon.sword",emitter:"a",ticket:1)),"Duplicate ticket played twice");
            Check(audio.TryPlay(new AudioCueRequested("weapon.sword",role:GameAudioRole.Movement,emitter:"a",ticket:1)),"Movement/contact share cooldown");
            audio.StopEffects();foreach(var cue in catalog.cues)cue.cooldown=0;
            for(int bag=0;bag<8;bag++)
            {
                int mask=0;for(int i=0;i<6;i++){audio.StopEffects();Check(audio.TryPlay("weapon.staff"),"Authored playback");mask|=1<<audio.LastVariant;}
                // An earlier partial bag may span the first block; all subsequent complete bags have six members.
                if(bag>0)Check(mask==63,"Shuffle bag did not visit six variants");
            }
            Check(audio.AuthoredLayersPlayed>40&&before==JsonUtility.ToJson(GameSaveService.Current),"Authored playback missing/mutating campaign");
        }
        finally{ReleaseEditorFixture(node);UnityEngine.Object.DestroyImmediate(node);UnityEngine.Object.DestroyImmediate(catalog);}
        CameraPolicy();WeaponFacts();
    }
    static void CameraPolicy()
    {
        var node=new GameObject("V119 camera policy");var fx=node.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);
        var camera=node.AddComponent<Camera>();camera.transform.position=new Vector3(0,3,-8);camera.transform.LookAt(Vector3.up);
        var run=new MissionRun();var a=new CombatUnit{id="a",hp=100,maxHp=100,weapon=HeroWeapon.Sword};var b=new CombatUnit{id="b",enemy=true,hp=100,maxHp=100};run.heroes.Add(a);run.enemies.Add(b);
        var prefs=CombatPresentationPreferences.Ensure(GameSaveService.Current);prefs.enabled=true;prefs.reduceShake=prefs.reduceFlashes=false;
        try
        {
            fx.BindForValidation(null,run,camera);b.armor=HeroArmor.Plate;GameEventBus.Publish(new HeroHit(1,"a","b",8));b.armor=HeroArmor.Cloth;
            var queue=(Array)typeof(CombatPresentationController).GetField("pending",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(fx);
            var queued=queue.GetValue(0);Check((bool)queued.GetType().GetField("metal").GetValue(queued),"Post-fact armor change rewrote visual material proxy");
            GameEventBus.Publish(new CriticalHit(1,"a","b",8));fx.TickForValidation(.05f);
            Check(fx.GlobalHitStops==0&&fx.CameraImpulses==1,"Common critical freezes collective clock or lacks visible impulse");
            fx.ResetPresentation();b.x=1000;int cameraCount=fx.CameraImpulses;GameEventBus.Publish(new HeroHit(1,"a","b",8));GameEventBus.Publish(new CriticalHit(1,"a","b",8));fx.TickForValidation(.05f);
            Check(fx.CameraImpulses==cameraCount&&fx.CulledCameraImpacts>0,"Offscreen impact moves camera");
            b.x=0;b.hp=0;b.enemyCommander=true;run.currentRoomType=TowerRoomType.Boss;fx.ResetPresentation();GameEventBus.Publish(new HeroHit(1,"a","b",8));fx.TickForValidation(.05f);
            Check(fx.GlobalHitStops==1,"Visible official boss final exceptional display stop");
            string logical=JsonUtility.ToJson(run);fx.TickForValidation(.05f,true);Check(logical==JsonUtility.ToJson(run),"Pause changes units");
        }
        finally{ReleaseEditorFixture(node);UnityEngine.Object.DestroyImmediate(node);}
    }
    static void WeaponFacts()
    {
        foreach(var weapon in new[]{HeroWeapon.LongSword,HeroWeapon.Mace,HeroWeapon.Spear,HeroWeapon.Crossbow,HeroWeapon.Pistol,HeroWeapon.Staff})
        {
            var node=new GameObject("V119 fact sync "+weapon);var fx=node.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);
            var unit=V115DomainChecks.Sample(weapon);unit.id="weapon";unit.hp=unit.maxHp=500;unit.attackEffect=0;
            var avatar=ProceduralAvatarFactory.Build(unit,null,29);var view=avatar.GetComponent<ModularCharacterView>();view.enabled=false;avatar.GetComponent<ProceduralAvatarMotion>().enabled=false;
            try
            {
                foreach(var socket in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true))socket.RefreshNow();
                var run=new MissionRun();run.heroes.Add(unit);var victim=new CombatUnit{id="target",hp=500,maxHp=500,enemy=true,z=-2};run.enemies.Add(victim);fx.BindForValidation(null,run,null);
                var anchor=WeaponMotionAnchor.Bind(view,weapon);Check(anchor!=null,"Actual geometry anchor "+weapon);
                string state=JsonUtility.ToJson(GameSaveService.Current);var rotation=anchor.mesh.transform.localRotation;var scale=anchor.mesh.transform.localScale;
                int emitted=fx.ReleasedWeaponFacts;
                for(int action=0;action<3;action++)
                {
                    unit.attackEffect=.18f;GameEventBus.Publish(new HeroHit(1,unit.id,victim.id,7));fx.TickForValidation(.05f);view.Apply(unit,fx.TimeSource.Clock);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);
                    if(!WeaponMotionProfile.For(weapon).Trail)Check(fx.ReleasedWeaponFacts==++emitted,"Release delayed or same-motion action swallowed "+weapon);
                    for(int f=0;f<5;f++){unit.attackEffect=Mathf.Max(0,unit.attackEffect-.05f);fx.TickForValidation(.05f);view.Apply(unit,fx.TimeSource.Clock);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);}
                }
                Check(anchor.mesh.transform.localRotation==rotation&&anchor.mesh.transform.localScale==scale,"Socket/edge/scale changed");
                Check(state==JsonUtility.ToJson(GameSaveService.Current),"Weapon fact consumed RNG/campaign");
                Check(fx.ActiveWeaponStrokes<=128&&fx.PeakSpawnedPerFrame<=fx.FrameSpawnLimit,"Trail pool budget");
                if(weapon==HeroWeapon.Crossbow)
                {
                    // Controlled already-resolved target along the actual held direction, NOT auto-aim or a real collision claim.
                    view.Sample("Crossbow",.4f);victim.enemyArchetype=WorldEnemyArchetype.Bandits;
                    var point=anchor.Tip+anchor.Forward*2;victim.x=point.x;victim.z=point.z;victim.elevation=point.y-1.05f;
                    int bolts=fx.VisibleBolts;GameEventBus.Publish(new HeroHit(1,unit.id,victim.id,7));fx.TickForValidation(.05f);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);
                    Check(fx.VisibleBolts==bolts+1,"Known aligned bolt not displayed");
                    int rejected=fx.RejectedAimReconstructions;point=anchor.Tip-anchor.Forward*2;victim.x=point.x;victim.z=point.z;victim.elevation=point.y-1.05f;
                    GameEventBus.Publish(new HeroHit(1,unit.id,victim.id,7));fx.TickForValidation(.05f);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);
                    Check(fx.VisibleBolts==bolts+1&&fx.RejectedAimReconstructions==rejected+1,"Off-axis bolt invents a homing path");
                    int expired=fx.ExpiredWeaponFacts;GameEventBus.Publish(new HeroHit(1,unit.id,victim.id,7));fx.TickForValidation(.05f);fx.TickForValidation(.2f);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);
                    Check(fx.ExpiredWeaponFacts==expired+1&&fx.VisibleBolts==bolts+1,"Stale fact released long after contact");
                }
            }
            finally{ReleaseEditorFixture(node);UnityEngine.Object.DestroyImmediate(avatar);UnityEngine.Object.DestroyImmediate(node);}
        }
    }
}
