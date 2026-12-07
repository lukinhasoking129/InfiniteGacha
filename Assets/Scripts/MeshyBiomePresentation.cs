using System;
using UnityEngine;

/// <summary>Read-only biome/mount adapters. No campaign RNG, state changes or animation clock.</summary>
public static class MeshyBiomePresentation
{
    static MeshyBiomeSet cached;
    static MeshyCreatureSet.Model wolf;
    public static bool UseLegacyForComparison;
    public static MeshyBiomeSet Set=>cached!=null?cached:cached=Resources.Load<MeshyBiomeSet>(MeshyBiomeSet.Resource);
    public static bool IsWolfMount(string type)=>!string.IsNullOrWhiteSpace(type)&&type.IndexOf("Lobo",StringComparison.OrdinalIgnoreCase)>=0;
    public static MeshyCreatureSet.Model WolfMount
    {
        get
        {
            if(UseLegacyForComparison||Set==null)return null;
            var model=Set.Find(MeshyBiomeKind.WolfMount);if(model==null)return null;
            if(wolf==null)wolf=new MeshyCreatureSet.Model{kind=MeshyCreatureKind.WolfMount,prefab=model.prefab,
                surface=model.surface,sourceBoneCount=model.sourceBoneCount,gaitBones=model.gaitBones};
            return wolf;
        }
    }
    public static GameObject Spawn(MeshyBiomeKind kind,Transform parent,int layer,Vector3 position,float yaw=0,float scale=1)
    {
        if(UseLegacyForComparison||Set==null||kind==MeshyBiomeKind.WolfMount)return null;
        var model=Set.Find(kind);if(model==null)return null;
        var prop=UnityEngine.Object.Instantiate(model.prefab,parent,false);prop.name="MeshyBiome."+kind;
        prop.transform.localPosition=position;prop.transform.localRotation=Quaternion.Euler(0,yaw,0);
        prop.transform.localScale=Vector3.one*scale;
        foreach(var node in prop.GetComponentsInChildren<Transform>(true))node.gameObject.layer=layer;
        prop.AddComponent<MeshyBiomeProp>().Initialize(kind);return prop;
    }
    public static bool TryObstacle(BattlefieldType field,TacticalObstacleState obstacle,Transform parent,int layer)
    {
        if(MeshyWeaponsSwampCityPresentation.TryTree(field,obstacle,parent,layer))return true;
        if(obstacle==null||UseLegacyForComparison||Set==null)return false;
        MeshyBiomeKind kind;
        if(field==BattlefieldType.Forest&&obstacle.kind==1)kind=MeshyBiomeKind.ForestTree;
        else if(field==BattlefieldType.OpenPlains&&obstacle.kind==0)kind=MeshyBiomeKind.PlainsRocks;
        else if(field==BattlefieldType.Cavern&&obstacle.kind==3)kind=MeshyBiomeKind.MineCrystal;
        else if(field==BattlefieldType.Cavern&&obstacle.kind==1)kind=MeshyBiomeKind.MineTower;
        else if(field==BattlefieldType.Cavern&&obstacle.kind==2)kind=MeshyBiomeKind.MineCart;
        else return false; // Platforms/ramps and all other biomes keep their official presentation.
        var model=Set.Find(kind);if(model==null)return false;
        Vector3 size=model.geometryBounds.size;
        // Uniform scaling keeps the shape intact and inside the existing blocker footprint.
        float scale=Mathf.Min(obstacle.width/size.x,obstacle.depth/size.z,obstacle.height/size.y);
        return Spawn(kind,parent,layer,new Vector3(obstacle.x,0,obstacle.z),obstacle.rotation,scale)!=null;
    }
    public static bool TryAmbient(BattlefieldType field,Transform parent,int layer,Vector3 position,float yaw,float height=.4f)
    {
        if(field==BattlefieldType.OpenPlains)return Spawn(MeshyBiomeKind.PlainsGrass,parent,layer,position,yaw,height/.4f)!=null;
        if(field==BattlefieldType.Cavern)return Spawn(MeshyBiomeKind.MineCrystal,parent,layer,position,yaw,.32f)!=null;
        return false;
    }
    public static void BuildOutskirts(MissionRun run,Transform parent,int layer)
    {
        if(run==null||UseLegacyForComparison||Set==null)return;
        MeshyEquipmentRuinsPresentation.BuildOutskirts(run,parent,layer);
        float x=MissionSimulation.MapHalfWidth(run)+(run.battlefield==BattlefieldType.Forest?8f:2.4f);
        float z=Mathf.Clamp(run.extractionZ+5,-MissionSimulation.MapHalfDepth(run)+3,MissionSimulation.MapHalfDepth(run)-3);
        // Entirely outside the playable rectangle, with no collider/navmesh source.
        if(run.battlefield==BattlefieldType.Cavern)
        {
            Spawn(MeshyBiomeKind.MineTower,parent,layer,new Vector3(-x,0,z),35);
            Spawn(MeshyBiomeKind.MineCart,parent,layer,new Vector3(x,0,z-2),-30,1.25f);
            Spawn(MeshyBiomeKind.MineCrystal,parent,layer,new Vector3(x,0,z+2),20);
            Spawn(MeshyBiomeKind.MineCrystal,parent,layer,new Vector3(-x,0,z-3),-20,.8f);
        }
        else if(run.battlefield==BattlefieldType.Forest)
        {
            Spawn(MeshyBiomeKind.ForestTree,parent,layer,new Vector3(-x,0,z),30);
            Spawn(MeshyBiomeKind.ForestTree,parent,layer,new Vector3(x,0,z+2),-20);
            Spawn(MeshyBiomeKind.ForestLog,parent,layer,new Vector3(-x,0,z-3),45);
            Spawn(MeshyBiomeKind.ForestLog,parent,layer,new Vector3(x,0,z-2),-45);
        }
        else if(run.battlefield==BattlefieldType.OpenPlains)
        {
            Spawn(MeshyBiomeKind.PlainsRocks,parent,layer,new Vector3(-x,0,z),35);
            Spawn(MeshyBiomeKind.PlainsRocks,parent,layer,new Vector3(x,0,z+2),-20);
        }
    }
    public static bool TryLegacyLandmarks(MissionRun run,Transform parent,int layer)
    {
        if(UseLegacyForComparison||Set==null)return false;
        MeshyBiomeKind kind;
        if(run.battlefield==BattlefieldType.Forest)kind=MeshyBiomeKind.ForestTree;
        else if(run.battlefield==BattlefieldType.Cavern)kind=MeshyBiomeKind.MineCrystal;
        else if(run.battlefield==BattlefieldType.OpenPlains)kind=MeshyBiomeKind.PlainsGrass;
        else return false;
        if(Set.Find(kind)==null)return false;
        for(int i=-1;i<=1;i+=2)Spawn(kind,parent,layer,new Vector3(i*8.5f,0,5.4f),i*25);
        BuildOutskirts(run,parent,layer);return true;
    }
}
