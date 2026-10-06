using System;
using System.Diagnostics;
using UnityEngine;

/// Exact production solver test. Also callable without opening Unity, using only DTO stubs and real vector math.
public static class V090NavigationProbe
{
    public sealed class Result { public int checks; public long warmBytes; public double medianMs,p95Ms; public int obstacles; }
    static int checks;
    static void Check(bool condition,string text){checks++;if(!condition)throw new InvalidOperationException(text);}
    public static Result Run()
    {
        checks=0;var run=new MissionRun{navigationRulesVersion=1,openWorld=true,mapHalfWidth=30,mapHalfDepth=24};
        run.tacticalObstacles.Add(new TacticalObstacleState{x=0,z=0,width=4,depth=4,height=2});
        float x=-6,z=0;
        for(int tick=0;tick<500;tick++)
        {
            Check(DeterministicNavigation.Steer(run,x,z,6,0,out float tx,out float tz),"No route");
            float d=Vector2.Distance(new Vector2(x,z),new Vector2(tx,tz));
            if(d>.001f){float step=Math.Min(.08f,d);float nx=x+(tx-x)/d*step,nz=z+(tz-z)/d*step;
                Check(DeterministicNavigation.CanStep(run,x,z,nx,nz),"Wall crossing");x=nx;z=nz;}
            if(tick%7==0)DeterministicNavigation.Invalidate(run);
        }
        Check(Vector2.Distance(new Vector2(x,z),new Vector2(6,0))<.1f,"Route stalled");
        for(int angle=0;angle<360;angle+=15)
        {
            run.tacticalObstacles[0].rotation=angle;DeterministicNavigation.Invalidate(run);
            for(int i=0;i<40;i++)
            {
                float f=i*.25f-5;bool a=DeterministicNavigation.Steer(run,-8,f,8,-f,out float ax,out float az);
                DeterministicNavigation.Steer(run,10,10,-10,-10,out _,out _);DeterministicNavigation.Invalidate(run);
                bool b=DeterministicNavigation.Steer(run,-8,f,8,-f,out float bx,out float bz);
                Check(a==b&&ax==bx&&az==bz,"Cold-cache/query-order drift");
            }
        }
        run.tacticalObstacles.Clear();
        for(int i=0;i<48;i++)run.tacticalObstacles.Add(new TacticalObstacleState{x=i%8*5-17.5f,z=i/8*5-12.5f,width=1.5f,depth=2,rotation=i*17%180});
        DeterministicNavigation.Invalidate(run);DeterministicNavigation.Steer(run,-25,0,25,0,out _,out _);
        var watch=new Stopwatch();var times=new double[100];
        // Warm both JIT paths and all graph storage before allocation accounting.
        for(int i=0;i<300;i++)DeterministicNavigation.Steer(run,-25,i%12-6,25,6-i%12,out _,out _);
        long before=GC.GetAllocatedBytesForCurrentThread();
        for(int batch=0;batch<times.Length;batch++)
        {
            watch.Restart();for(int i=0;i<40;i++)DeterministicNavigation.Steer(run,-25,i%12-6,25,6-i%12,out _,out _);
            watch.Stop();times[batch]=watch.Elapsed.TotalMilliseconds;
        }
        long bytes=GC.GetAllocatedBytesForCurrentThread()-before;Check(bytes==0,"Warm GC bytes: "+bytes);
        Array.Sort(times);return new Result{checks=checks,warmBytes=bytes,medianMs=times[50],p95Ms=times[95],obstacles=48};
    }
}
