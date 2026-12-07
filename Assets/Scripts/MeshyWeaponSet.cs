using System;
using UnityEngine;

/// <summary>Presentation data only. Exact weapon types, never a gameplay catalog.</summary>
public sealed class MeshyWeaponSet : ScriptableObject
{
    public const string Resource = "EquipmentMeshyV104/MeshyWeaponSet";
    [Serializable] public sealed class Model
    {
        public HeroWeapon weapon;
        public Mesh[] lods;
        public Material surface;
        public Bounds bounds;
        public bool Ready => lods != null && lods.Length == 3 && lods[0] != null &&
            lods[1] != null && lods[2] != null && surface != null;
    }
    public Model[] models;
    public Model Find(HeroWeapon weapon)
    {
        if (models != null) foreach (var model in models)
            if (model != null && model.weapon == weapon && model.Ready) return model;
        return null;
    }
}
