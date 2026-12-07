using System;
using System.IO;
using System.Reflection;
using UnityEngine;

public static partial class V117DomainChecks
{
    static void MobileBudgets()
    {
        var node=new GameObject("V117 simulated mobile budgets");var fx=node.AddComponent<CombatPresentationController>();
        fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),true);
        var prefs=CombatPresentationPreferences.Ensure(GameSaveService.Current);prefs.enabled=true;
        var stroke=typeof(CombatPresentationController).GetMethod("Stroke",Private);
        long before=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();int cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length;
        int textures=Resources.FindObjectsOfTypeAll<RenderTexture>().Length;var watch=System.Diagnostics.Stopwatch.StartNew();
        try
        {
            for(int frame=0;frame<40;frame++)
            {
                fx.TickForValidation(.016667f);
                for(int i=0;i<200;i++)stroke.Invoke(fx,new object[]{Vector3.zero,Vector3.up,Vector3.one,Vector3.right,Color.white,.09f});
                fx.CompleteWeaponMotionForValidation();Check(fx.ActiveWeaponStrokes<=48&&fx.SpawnedThisFrame<=32,"Mobile stroke/frame caps");
            }
            int active=fx.ActiveWeaponStrokes;float clock=fx.TimeSource.Clock;fx.TickForValidation(.1f,true);fx.CompleteWeaponMotionForValidation();
            Check(fx.ActiveWeaponStrokes==active&&fx.TimeSource.Clock==clock,"Paused trails did not freeze");
            var launch=typeof(CombatPresentationController).GetMethod("LaunchBolt",Private);
            fx.ResetPresentation();
            for(int i=0;i<12;i++)Check((bool)launch.Invoke(fx,new object[]{Vector3.zero,Vector3.forward}),"Bounded bolt pool rejected free slot");
            Check(!(bool)launch.Invoke(fx,new object[]{Vector3.zero,Vector3.forward}),"Bolt pool exceeded 12 slots");
            Check(!(bool)launch.Invoke(fx,new object[]{new Vector3(float.NaN,0,0),Vector3.forward}),"Nonfinite bolt admitted");
            for(int i=0;i<100;i++){fx.ResetPresentation();fx.enabled=false;fx.enabled=true;}
            Check(fx.GetComponentsInChildren<MeshRenderer>(true).Length==2&&fx.ActiveWeaponStrokes==0,"Reset grew renderers/retained strokes");
            Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras&&Resources.FindObjectsOfTypeAll<RenderTexture>().Length==textures,"FX allocated camera/RT");
            watch.Stop();File.WriteAllText(folder+"/mobile-budget.txt","Windows logical budget, NOT Android/iOS certification.\n40frames*200stroke requests; peak="+fx.PeakWeaponStrokes+
                "; 100reset/enable cycles; draw objects=2; cameras/RT unchanged.\nBatch ms="+watch.Elapsed.TotalMilliseconds+"; managed bytes before="+before+"; after="+UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()+
                "\nIncludes reflection/assertion allocation in test harness; not runtime per-impact allocation or FPS.\n");
        }
        finally{UnityEngine.Object.DestroyImmediate(node);}
    }
}
