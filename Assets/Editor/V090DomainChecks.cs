using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V090DomainChecks
{
    static int checks;
    static bool combined;
    static void Done() { if(!combined)EditorApplication.Exit(0); }
    static void Fail(Exception e) { if(combined)throw new InvalidOperationException("V090 check failed",e);Debug.LogException(e);EditorApplication.Exit(1); }
    public static void RunBatch()
    {
        try
        {
            combined=true;NavigationBatch();SimulationBatch();ReplayBatch();DoorsBatch();RecoveryBatch();
            var path=V090ResidentPathProbe.Run();
            File.WriteAllText("Docs/0.90.0/native-result.txt","PASS all v090 domain batches; path checks="+path.checks+"; path warm bytes="+path.afterBytes+". No rendering/PlayMode or full-suite certification.\n");
            combined=false;EditorApplication.Exit(0);
        }
        catch(Exception e){combined=false;Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Require(bool value,string message) { checks++;if(!value)throw new InvalidOperationException(message); }
    public static void NavigationBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
            checks=0;
            var run=new MissionRun{navigationRulesVersion=1,openWorld=true,mapHalfWidth=25,mapHalfDepth=18};
            run.tacticalObstacles.Add(new TacticalObstacleState{x=0,z=0,width=4,depth=4,height=2,rotation=0});
            float x=-6,z=0;
            for(int tick=0;tick<500;tick++)
            {
                Require(DeterministicNavigation.Steer(run,x,z,6,0,out float tx,out float tz),"Obstacle route unavailable");
                float d=Vector2.Distance(new Vector2(x,z),new Vector2(tx,tz));
                if(d>.001f){float step=Math.Min(.08f,d);float nx=x+(tx-x)/d*step,nz=z+(tz-z)/d*step;
                    Require(DeterministicNavigation.CanStep(run,x,z,nx,nz),"Route crossed blocker");x=nx;z=nz;}
                if(tick%7==0)DeterministicNavigation.Invalidate(run);
            }
            Require(Vector2.Distance(new Vector2(x,z),new Vector2(6,0))<.1f,"Did not reach other side");
            // Identical queries with a cold graph must not depend on prior query order.
            for(int angle=0;angle<360;angle+=15)
            {
                run.tacticalObstacles[0].rotation=angle;DeterministicNavigation.Invalidate(run);
                for(int i=0;i<40;i++)
                {
                    float fromZ=i*.25f-5;
                    bool a=DeterministicNavigation.Steer(run,-8,fromZ,8,-fromZ,out float ax,out float az);
                    DeterministicNavigation.Steer(run,10,10,-10,-10,out _,out _);
                    DeterministicNavigation.Invalidate(run);
                    bool b=DeterministicNavigation.Steer(run,-8,fromZ,8,-fromZ,out float bx,out float bz);
                    Require(a==b&&ax==bx&&az==bz,"Query order/cold graph drift");
                }
            }
            DeterministicNavigation.Steer(run,-8,0,8,0,out _,out _);
            long before=GC.GetAllocatedBytesForCurrentThread();
            for(int i=0;i<1000;i++)DeterministicNavigation.Steer(run,-8,0,8,0,out _,out _);
            long bytes=GC.GetAllocatedBytesForCurrentThread()-before;
            Require(bytes==0,"Warm navigation allocation: "+bytes);
            Directory.CreateDirectory("Docs/0.90.0");
            File.WriteAllText("Docs/0.90.0/navigation-result.txt","PASS "+checks+" checks; warm query bytes="+bytes+"; no scene or wall clock.\n");
            Debug.Log("V090_NAVIGATION_PASS "+checks);Done();
        }
        catch(Exception e){Fail(e);}
    }
}
