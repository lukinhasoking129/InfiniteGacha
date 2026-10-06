using System.Collections.Generic;
using UnityEngine;

/// Construction-time validation of the same grid and exterior door used by residents.
/// Existing inaccessible doors are grandfathered, but edits may not remove existing access.
public static class NexusDoorAccessRules
{
    static readonly Vector2Int[] directions={Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
    public static Vector2Int Door(NexusBuildingState b)
    {
        var d=NexusBuildingCatalog.Get(b);int r=((b.rotationQuarterTurns%4)+4)%4;
        int w=d==null?1:r%2==0?d.footprintWidth:d.footprintDepth,depth=d==null?1:r%2==0?d.footprintDepth:d.footprintWidth;
        int minX=b.gridX-(w-1)/2,minZ=b.gridZ-(depth-1)/2;
        if(r==1)return new Vector2Int(minX-1,b.gridZ);if(r==2)return new Vector2Int(b.gridX,minZ+depth);
        if(r==3)return new Vector2Int(minX+w,b.gridZ);return new Vector2Int(b.gridX,minZ-1);
    }
    public static bool Enclosed(NexusBuildingType t) => t!=NexusBuildingType.NexusCore && t!=NexusBuildingType.TrainingGround &&
        t!=NexusBuildingType.Garden && t!=NexusBuildingType.TowerGate;
    public static bool Free(GameSaveData save,IReadOnlyList<NexusBuildingState> buildings,Vector2Int cell)
    {
        if(SettlementRules.Enabled(save)) {if(!SettlementRules.IsWalkableArea(save,cell.x,cell.y))return false;}
        else {int radius=NexusBaseRules.BuildRadius(save);if(Mathf.Abs(cell.x)>radius||Mathf.Abs(cell.y)>radius||cell.sqrMagnitude>radius*radius+radius/2)return false;}
        foreach(var b in buildings)if(b!=null&&NexusBaseRules.OccupiesCell(b,cell.x,cell.y))return false;
        return true;
    }
    public static HashSet<Vector2Int> Reachable(GameSaveData save,IReadOnlyList<NexusBuildingState> buildings)
    {
        var free=FreeCells(save,buildings);
        var reached=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();NexusBuildingState plaza=null;
        foreach(var b in buildings)if(b!=null&&b.type==NexusBuildingType.NexusCore){plaza=b;break;}
        var center=plaza==null?Vector2Int.zero:new Vector2Int(plaza.gridX,plaza.gridZ);var start=plaza==null?center:Door(plaza);
        if(!free.Contains(start))
        {
            bool found=false;
            for(int ring=1;ring<=64&&!found;ring++)for(int x=-ring;x<=ring&&!found;x++)for(int z=-ring;z<=ring&&!found;z++)
                if(Mathf.Abs(x)==ring||Mathf.Abs(z)==ring){var c=center+new Vector2Int(x,z);if(free.Contains(c)){start=c;found=true;}}
            if(!found)return reached;
        }
        reached.Add(start);queue.Enqueue(start);
        while(queue.Count>0)
        {
            var p=queue.Dequeue();foreach(var d in directions){var n=p+d;
                if(reached.Contains(n)||!free.Contains(n))continue;
                reached.Add(n);queue.Enqueue(n);}
        }
        return reached;
    }
    static HashSet<Vector2Int> FreeCells(GameSaveData save,IReadOnlyList<NexusBuildingState> buildings)
    {
        var free=new HashSet<Vector2Int>();int r=NexusBaseRules.BuildRadius(save),x0=-r,z0=-r,x1=r,z1=r;
        bool settlement=SettlementRules.Enabled(save);
        if(settlement)for(int i=1;i<SettlementRules.SectionCount(save);i++)
        {
            var c=SettlementContent.Data;x0=Mathf.Min(x0,c.sectionX[i]-c.sectionRadius);x1=Mathf.Max(x1,c.sectionX[i]+c.sectionRadius);
            z0=Mathf.Min(z0,c.sectionZ[i]-c.sectionRadius);z1=Mathf.Max(z1,c.sectionZ[i]+c.sectionRadius);
        }
        for(int x=Mathf.Max(-64,x0);x<=Mathf.Min(64,x1);x++)for(int z=Mathf.Max(-64,z0);z<=Mathf.Min(64,z1);z++)
            if(settlement?SettlementRules.IsWalkableArea(save,x,z):x*x+z*z<=r*r+r/2)free.Add(new Vector2Int(x,z));
        foreach(var b in buildings)
        {
            if(b==null)continue;var d=NexusBuildingCatalog.Get(b);int rot=((b.rotationQuarterTurns%4)+4)%4;
            int w=d==null?1:rot%2==0?d.footprintWidth:d.footprintDepth,depth=d==null?1:rot%2==0?d.footprintDepth:d.footprintWidth;
            int minX=b.gridX-(w-1)/2,minZ=b.gridZ-(depth-1)/2;
            for(int x=minX;x<minX+w;x++)for(int z=minZ;z<minZ+depth;z++)free.Remove(new Vector2Int(x,z));
        }
        return free;
    }
    public static bool Accessible(GameSaveData save,NexusBuildingState building) => building!=null &&
        (!Enclosed(building.type)||Reachable(save,save.nexusBuildings).Contains(Door(building)));
    public static bool Validate(GameSaveData save,IReadOnlyList<NexusBuildingState> proposed,ICollection<string> edited,out string message)
    {
        message="";if(save==null||save.navigationRulesVersion<1)return true;
        var before=Reachable(save,save.nexusBuildings);var after=Reachable(save,proposed);
        foreach(var b in proposed)
        {
            if(b==null||!Enclosed(b.type))continue;var original=NexusBaseRules.Find(save,b.instanceId);
            bool mustReach=edited.Contains(b.instanceId)||original==null||before.Contains(Door(original));
            if(mustReach&&!after.Contains(Door(b))){message=GameText.Get("door90.blocked",GameText.Arg("building",NexusBaseRules.DisplayName(b)));return false;}
        }
        return true;
    }
    public static bool ValidatePosition(GameSaveData save,NexusBuildingState moving,NexusBuildingDefinition d,int x,int z,int rotation,out string message)
    {
        message="";if(save==null||save.navigationRulesVersion<1)return true;
        var proposed=new List<NexusBuildingState>();foreach(var b in save.nexusBuildings)if(b!=moving)proposed.Add(b);
        var candidate=new NexusBuildingState{instanceId=moving==null?"preview-door":moving.instanceId,type=d.type,contentId=d.id,
            gridX=x,gridZ=z,rotationQuarterTurns=rotation,level=moving==null?1:moving.level};
        proposed.Add(candidate);return Validate(save,proposed,new HashSet<string>{candidate.instanceId},out message);
    }
    public static bool ValidateFusion(GameSaveData save,NexusBuildingState root,NexusBuildingType type,NexusBuildingState[] parts,out string message)
    {
        message="";if(save==null||save.navigationRulesVersion<1)return true;
        var removed=new HashSet<string>();foreach(var b in parts)removed.Add(b.instanceId);
        var proposed=new List<NexusBuildingState>();foreach(var b in save.nexusBuildings)if(!removed.Contains(b.instanceId))proposed.Add(b);
        var fused=new NexusBuildingState{instanceId=root.instanceId,type=type,gridX=root.gridX,gridZ=root.gridZ,rotationQuarterTurns=root.rotationQuarterTurns,level=root.level};
        proposed.Add(fused);return Validate(save,proposed,new HashSet<string>{root.instanceId},out message);
    }
}
