using System;
using System.Collections.Generic;

/// Geometry for the new gathering cohort only. Never applied to legacy replay snapshots.
public static class DungeonGatheringLayout
{
    public static void Configure(MissionRun run)
    {
        // Tower construction precedes dungeon configuration, but its stage/obstacles
        // may belong to a city-sized map. Collection owns a separate bounded layout.
        run.stageCenterX=run.stageCenterZ=0;
        run.tacticalObstacles=new List<TacticalObstacleState>();
        var random=new DeterministicRandom(unchecked(run.seed ^ 0x0616A7));
        for(int attempt=0;attempt<200 && run.tacticalObstacles.Count<12;attempt++)
        {
            var obstacle=new TacticalObstacleState {kind=random.Range(0,4),
                x=random.Range(-260,261)/10f,z=random.Range(-180,181)/10f,
                width=random.Range(15,30)/10f,depth=random.Range(12,28)/10f,
                height=random.Range(12,30)/10f,rotation=random.Range(0,180)};
            float radius=Radius(obstacle)+1.2f;
            if(Near(obstacle,0,0,radius+2) || Near(obstacle,run.extractionX,run.extractionZ,radius+3))continue;
            bool blocked=false;
            foreach(var unit in run.heroes)if(Near(obstacle,unit.x,unit.z,radius+1)){blocked=true;break;}
            foreach(var resource in run.dailyResources)
                if(Near(obstacle,resource.x,resource.z,radius+1)){blocked=true;break;}
            if(blocked)continue;
            foreach(var existing in run.tacticalObstacles)
                if(Near(obstacle,existing.x,existing.z,radius+Radius(existing)+1)){blocked=true;break;}
            if(!blocked)run.tacticalObstacles.Add(obstacle);
        }
    }
    public static float Radius(TacticalObstacleState obstacle)=>.5f*(float)Math.Sqrt(
        obstacle.width*obstacle.width+obstacle.depth*obstacle.depth);
    static bool Near(TacticalObstacleState obstacle,float x,float z,float radius)
    {float dx=obstacle.x-x,dz=obstacle.z-z;return dx*dx+dz*dz<radius*radius;}
}
