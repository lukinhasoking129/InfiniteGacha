using System;
using UnityEngine;

public enum MeshyCreatureKind { Goblin, Werewolf, Mantis, Beetle, Ogre, Horse, WolfMount }
/// <summary>Visual data only; no new species, stats, or save fields.</summary>
public sealed class MeshyCreatureSet : ScriptableObject
{
    public const string Resource = "CreaturesMeshyV106/MeshyCreatureSet";
    [Serializable] public sealed class Model
    {
        public MeshyCreatureKind kind;
        public GameObject prefab;
        public Material surface;
        public int sourceBoneCount;
        public string[] gaitBones;
        public string rightGripBone;
        public Vector3 rightGripOffset;
        public bool Ready => prefab != null && surface != null && sourceBoneCount > 0;
    }
    public Model[] models;
    public Model Find(MeshyCreatureKind kind)
    { if(models!=null)foreach(var model in models)if(model!=null&&model.kind==kind&&model.Ready)return model;return null; }
}
