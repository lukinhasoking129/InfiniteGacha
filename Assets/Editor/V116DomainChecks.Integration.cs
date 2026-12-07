using System;
using System.IO;
using System.Reflection;
using UnityEngine;

public static partial class V116DomainChecks
{
    static void CameraChecks(CombatPresentationController fx,MissionRun run,Camera camera,CombatPresentationPreferences prefs)
    {
        fx.ResetPresentation();fx.BindForValidation(null,run,camera);var position=camera.transform.position;var rotation=camera.transform.rotation;
        float fov=camera.fieldOfView;int cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        for(int i=0;i<40;i++)
        {
            Hit(run,7,i%3==0);fx.TickForValidation(.025f);fx.ApplyCameraForValidation();
            Check(camera.transform.rotation==rotation,"Impact stole camera rotation");
            Check(Vector3.Distance(position,camera.transform.position)<.04f,"Shake accumulated");
        }
        fx.ResetPresentation();Check(Vector3.Distance(position,camera.transform.position)<.0001f&&Mathf.Abs(fov-camera.fieldOfView)<.0001f,"Camera restoration");
        Hit(run,8,true);fx.TickForValidation(.02f);fx.ApplyCameraForValidation();
        camera.transform.position+=Vector3.right;var input=camera.transform.position;
        fx.ResetPresentation();Check(camera.transform.position==input,"Restoration overwrote player camera movement");
        Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras,"FX created cameras");
        camera.transform.position=position;fx.BindForValidation(null,run,null);
        // Existing router is the only sound owner. No second cue is emitted by the FX subscriber.
        int audio=0,hits=0;Action<AudioCueRequested> hear=e=>audio++;Action<HeroHit> observe=e=>hits++;
        GameEventBus.Subscribe(hear);GameEventBus.Subscribe(observe);
        try{for(int i=0;i<4;i++){Hit(run,7,true);fx.TickForValidation(.05f);}Check(hits==4&&audio==0,"FX republished damage or audio");}
        finally{GameEventBus.Unsubscribe(hear);GameEventBus.Unsubscribe(observe);}
        var save=GameSaveService.Current;save.accessibilityReduceMotion=true;fx.ResetPresentation();int stops=fx.GlobalHitStops;
        Hit(run,8,true);fx.TickForValidation(.01f);Check(fx.GlobalHitStops==stops,"Global reduce-motion ignored");save.accessibilityReduceMotion=false;
        prefs.enabled=true;prefs.reduceFlashes=prefs.reduceShake=prefs.noBlood=false;
    }
    static void Determinism(CombatPresentationController fx)
    {
        // Reuse the existing P13 simulation/replay assertions, but NOT its RunBatch:
        // that entry reads deleted goldens and recreates historical Docs. Floor 10 also writes an old report.
        var method=typeof(V053DomainChecks).GetMethod("RunFloor",BindingFlags.Static|BindingFlags.NonPublic);
        var report=new System.Text.StringBuilder("floor,off,on,replay,trace_equal\n");
        foreach(int floor in new[]{1,2,5,20})
        {
            var off=(Tuple<int,int,int>)method.Invoke(null,new object[]{fx,floor,false});
            var on=(Tuple<int,int,int>)method.Invoke(null,new object[]{fx,floor,true});
            Check(off.Item1==on.Item1&&off.Item2==on.Item2&&off.Item3==on.Item3,"Display changed sim/replay floor "+floor);
            report.AppendLine(floor+","+off.Item1+","+on.Item1+","+on.Item3+",true");
        }
        File.WriteAllText(folder+"/determinism.csv",report.ToString());
        File.WriteAllText(folder+"/historical-dependencies.txt",File.Exists("Docs/0.45.4/golden-baseline.json")?
            "Historical golden exists; not compared by this new self-consistency check.":
            "[pendente] Docs/0.45.4/golden-baseline.json absent by owner's cleanup. Not recovered, recreated or marked PASS.");
    }
}
