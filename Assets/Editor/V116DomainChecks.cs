using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// Fresh current-version checks. Never restores or writes deleted historical Docs.
public static partial class V116DomainChecks
{
    static int checks;
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static string folder;
    static void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException(message);}
    static T Field<T>(object value,string name)=>(T)value.GetType().GetField(name,Private).GetValue(value);
    static MissionRun Fixture()
    {
        var run=new MissionRun();
        run.heroes.Add(new CombatUnit{id="source",hp=100,maxHp=100,weapon=HeroWeapon.Sword});
        run.enemies.Add(new CombatUnit{id="target",hp=100,maxHp=100,enemy=true});
        return run;
    }
    static void Hit(MissionRun run,int amount=7,bool critical=false)
    {
        GameEventBus.Publish(new HeroHit(1,run.heroes[0].id,run.enemies[0].id,amount));
        if(critical)GameEventBus.Publish(new CriticalHit(1,run.heroes[0].id,run.enemies[0].id,amount));
    }
    public static void RunBatch()
    {
        folder="Docs/0.116.0/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        var save=GameSaveService.Current;string original=JsonUtility.ToJson(save);float scale=Time.timeScale;
        GameObject node=null,view=null;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated campaign required");CombatFxProfileEditor.Validate();
            Policy();var profile=Resources.Load<CombatFxProfile>("CombatPresentation/Profile");
            node=new GameObject("V116 domain FX");var fx=node.AddComponent<CombatPresentationController>();fx.Initialize(null,profile,false);
            view=new GameObject("V116 domain camera");var camera=view.AddComponent<Camera>();camera.transform.position=new Vector3(0,4,-10);camera.transform.LookAt(Vector3.up);
            var run=Fixture();fx.BindForValidation(null,run,null);
            save.combatPresentation=null;string emptyPrefs=JsonUtility.ToJson(save);
            Check(fx.EffectsEnabled&&!fx.ReducedFlashes,"Legacy readonly defaults");
            fx.TickForValidation(.01f);Check(emptyPrefs==JsonUtility.ToJson(save),"Read-only preference query mutated save");
            var prefs=CombatPresentationPreferences.Ensure(save);prefs.enabled=true;prefs.reduceFlashes=prefs.reduceShake=prefs.noBlood=false;
            string campaign=JsonUtility.ToJson(save),logical=JsonUtility.ToJson(run);int rng=save.randomState;
            Core(fx,run,prefs);CameraChecks(fx,run,camera,prefs);
            Check(JsonUtility.ToJson(run)==logical,"Display mutated unit/equipment/HP");
            Check(save.randomState==rng,"Display consumed campaign RNG");
            Check(JsonUtility.ToJson(save)==campaign,"Queries changed campaign");
            Determinism(fx);
            Check(Time.timeScale==scale,"Global simulation scale changed");
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nFresh current-version verification. Not a historical golden approval or a device/FPS certification.\n");
            Debug.Log("[V116 Domain] PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally
        {
            if(node!=null)UnityEngine.Object.DestroyImmediate(node);if(view!=null)UnityEngine.Object.DestroyImmediate(view);
            JsonUtility.FromJsonOverwrite(original,save);
        }
    }
    static void Policy()
    {
        var weapons=new[]{HeroWeapon.Sword,HeroWeapon.Rapier,HeroWeapon.Mace,HeroWeapon.Pistol,HeroWeapon.Staff};
        var expected=new[]{CombatImpactStyle.Cut,CombatImpactStyle.Pierce,CombatImpactStyle.Blunt,CombatImpactStyle.Projectile,CombatImpactStyle.Magic};
        for(int i=0;i<weapons.Length;i++)Check(CombatImpactPolicy.For(weapons[i]).style==expected[i],"Profile "+weapons[i]);
        Check(CombatImpactPolicy.For(HeroWeapon.Sword,false).style==CombatImpactStyle.Neutral,"Unknown source must be neutral");
        Check(CombatImpactPolicy.For(HeroWeapon.Sword,true,true).style==CombatImpactStyle.Blunt,"Unarmed profile");
        foreach(HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
        {var spec=CombatImpactPolicy.For(weapon);Check(spec.sparks>0&&spec.sparks<=8&&spec.lifetime<=.25f,"Unbounded profile "+weapon);}
        Check(!CombatImpactPolicy.Replaces(3,.2f,0,1),"Common heavy cannot replace vital");
        Check(CombatImpactPolicy.Replaces(0,1,2,.2f),"Critical takes precedence over common heavy");
        Check(CombatImpactPolicy.Priority(false,false,true,false)==1,"Kill is not automatically critical");
    }
    static void Core(CombatPresentationController fx,MissionRun run,CombatPresentationPreferences prefs)
    {
        fx.ResetPresentation();int hits=fx.ProcessedHits,numbers=fx.ProducedNumbers,stops=fx.GlobalHitStops;
        Hit(run);fx.TickForValidation(.01f);Check(fx.ProcessedHits==hits+1&&fx.ProducedNumbers==numbers+1,"One factual hit / one number");
        fx.TickForValidation(.01f);Check(fx.TimeSource.Delta>0&&fx.GlobalHitStops==stops,"Common hit froze all actors");
        fx.ResetPresentation();int flash=fx.ContactFlashes;Hit(run,0);fx.TickForValidation(.01f);
        Check(fx.NeutralZeroHits==1&&fx.ContactFlashes==flash&&fx.GlobalHitStops==stops,"Zero inferred immunity/strong response");
        var texts=fx.GetComponentsInChildren<TMPro.TextMeshProUGUI>();bool neutral=false;foreach(var t in texts)neutral|=t.text=="0";
        Check(neutral,"Zero must not say immune/block/miss");
        fx.ResetPresentation();int bursts=fx.ImpactBursts,critical=fx.CriticalUpgrades;numbers=fx.ProducedNumbers;
        Hit(run,9,true);Hit(run,6);fx.TickForValidation(.01f);
        Check(fx.ProducedNumbers==numbers+2&&fx.CriticalUpgrades==critical+1,"Critical duplicated event/number");
        Check(fx.ImpactBursts==bursts+1&&fx.SuppressedImpactBursts>0,"Per-victim simultaneous contact budget");
        Check(Field<int>(fx,"chosenPriority")==2,"Last common event overwrote critical camera priority");
        Check(fx.GlobalHitStops==stops+1,"Exceptional stop missing");
        Hit(run,8,true);fx.TickForValidation(.01f);Check(fx.GlobalHitStops==stops+1,"Selective stop frequency unbounded");
        fx.ResetPresentation();hits=fx.ProcessedHits;float clock=fx.TimeSource.Clock;Hit(run);fx.TickForValidation(.1f,true);
        Check(fx.ProcessedHits==hits&&fx.TimeSource.Clock==clock,"Paused queue advanced");fx.TickForValidation(.01f);Check(fx.ProcessedHits==hits+1,"Deferred hit lost");
        prefs.reduceShake=prefs.reduceFlashes=true;fx.ResetPresentation();stops=fx.GlobalHitStops;flash=fx.ContactFlashes;Hit(run,7,true);fx.TickForValidation(.01f);
        Check(fx.GlobalHitStops==stops&&fx.ContactFlashes==flash,"Accessibility retained stop/flash");
        prefs.enabled=false;fx.TickForValidation(.01f);Hit(run);fx.TickForValidation(.01f);
        Check(fx.ActiveParticles==0&&fx.ActiveNumbers==0,"Effects-off retained legacy visual");
        prefs.enabled=true;prefs.reduceShake=prefs.reduceFlashes=false;fx.ResetPresentation();hits=fx.ProcessedHits;
        fx.enabled=false;fx.enabled=true;fx.enabled=false;fx.enabled=true;Hit(run);fx.TickForValidation(.01f);
        Check(fx.ProcessedHits==hits+1,"Repeated enable duplicated subscribers");
        for(int i=0;i<50;i++){fx.StressParticlesForValidation(4000);fx.TickForValidation(.05f);Check(fx.ActiveParticles<=fx.ParticleLimit&&fx.PeakSpawnedPerFrame<=fx.FrameSpawnLimit,"Pool cap");}
        Check(fx.GetComponentsInChildren<MeshRenderer>().Length==1,"Particle renderer growth");fx.ResetPresentation();
    }
}
