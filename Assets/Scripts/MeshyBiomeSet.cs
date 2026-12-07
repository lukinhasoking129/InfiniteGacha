using System;
using UnityEngine;

public enum MeshyBiomeKind { WolfMount, ForestTree, ForestLog, PlainsGrass, PlainsRocks, MineCrystal, MineCart, MineTower }

/// <summary>Approved presentation assets; never a second mission or mount registry.</summary>
public sealed class MeshyBiomeSet : ScriptableObject
{
    public const string Resource="BiomesMeshyV107/MeshyBiomeSet";
    [Serializable] public sealed class Model
    {
        public MeshyBiomeKind kind;
        public GameObject prefab;
        public Material surface;
        public Bounds geometryBounds;
        public int sourceBoneCount;
        public string[] gaitBones;
        public bool Ready=>prefab!=null&&surface!=null&&geometryBounds.size.y>0;
    }
    public Model[] models;
    public Model Find(MeshyBiomeKind kind)
    {if(models!=null)foreach(var model in models)if(model!=null&&model.kind==kind&&model.Ready)return model;return null;}
}
