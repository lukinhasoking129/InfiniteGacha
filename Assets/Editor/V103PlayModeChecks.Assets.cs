using System.Linq;
using System.Reflection;
using UnityEngine;

public static partial class V103PlayModeChecks
{
    static void CheckMeshy(NexusWorldView world,GameSaveData save)
    {
        Check(world.MeshyEnvironmentActive,"Meshy set not integrated");
        Check(world.MeshyTreeCount>1&&world.MeshyRockCount>0&&world.MeshyWellCount==1&&world.MeshyWallSegmentCount>0,"Missing scenery type");
        var root=(Transform)typeof(NexusWorldView).GetField("livingEnvironment",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(world);
        Check(root.GetComponentsInChildren<Collider>(true).Length==0,"Decoration changes collision/gameplay");
        var surfaces=root.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).ToArray();
        var set=Resources.Load<MeshyEnvironmentSet>(MeshyEnvironmentSet.Resource);
        foreach(var model in new[]{set.wall,set.broadleaf,set.evergreen,set.rocks,set.well})
            Check(surfaces.Contains(model.surface),"Asset never presented: "+model.id);
        Check(world.LivingMeshes.All(m=>m!=null&&m.vertexCount>0),"Empty owned batch");
        Check(world.LivingRendererCount<=11,"Single-section renderer budget exceeded");
    }
}
