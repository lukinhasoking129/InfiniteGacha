using System;

/// Local passing for the new collection cohort, without changing historical movement.
public static class DungeonGatheringMovement
{
    public static void AvoidCollector(MissionRun run,CombatUnit unit,ref float x,ref float z)
    {
        if(!DungeonActivityRules.SafeGathering(run) || unit.enemy)return;
        float dx=x-unit.x,dz=z-unit.z,length=(float)Math.Sqrt(dx*dx+dz*dz);
        if(length<.03f)return;
        dx/=length;dz/=length;
        foreach(var other in run.heroes)
        {
            if(other==unit || other.hp<=0 || other.dead)continue;
            float px=other.x-unit.x,pz=other.z-unit.z;
            if(px*px+pz*pz>1.55f*1.55f || dx*px+dz*pz<.05f || Math.Abs(dx*pz-dz*px)>.9f)continue;
            // Opposing walkers both keep right, thus taking opposite world sides.
            // A projected candidate is at most a local correction, never a teleport.
            if(TryCandidate(run,unit,dx,dz,1,out float cx,out float cz) ||
                TryCandidate(run,unit,dx,dz,-1,out cx,out cz)){x=cx;z=cz;}
            return;
        }
    }
    static bool TryCandidate(MissionRun run,CombatUnit unit,float dx,float dz,int side,out float x,out float z)
    {
        x=unit.x+dx*.35f+dz*.9f*side;z=unit.z+dz*.35f-dx*.9f*side;
        if(Math.Abs(x)>run.mapHalfWidth-.6f || Math.Abs(z)>run.mapHalfDepth-.6f)return false;
        if(TacticalNavMeshRuntime.ActiveReady)
        {
            if(!TacticalNavMeshRuntime.TryConstrain(x,z,out float nx,out float nz))return false;
            x=nx;z=nz;
        }
        foreach(var obstacle in run.tacticalObstacles)
        {
            float angle=obstacle.rotation*(float)Math.PI/180;
            float ox=x-obstacle.x,oz=z-obstacle.z;
            float localX=ox*(float)Math.Cos(angle)+oz*(float)Math.Sin(angle);
            float localZ=-ox*(float)Math.Sin(angle)+oz*(float)Math.Cos(angle);
            if(Math.Abs(localX)<obstacle.width*.5f+.45f && Math.Abs(localZ)<obstacle.depth*.5f+.45f)return false;
        }
        return true;
    }
}
