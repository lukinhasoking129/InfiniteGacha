using System;
using UnityEngine;

/// <summary>Engine-native, shared presentation assets. No campaign state or colliders.</summary>
public sealed class MeshyEnvironmentSet : ScriptableObject
{
    public const string Resource = "EnvironmentMeshyV103/MeshyEnvironmentSet";
    [Serializable]
    public sealed class Model
    {
        public string id;
        public Mesh[] lods;
        public Material surface;
        public Bounds bounds;
        public bool Ready => surface != null && surface.shader != null && surface.shader.isSupported &&
            lods != null && lods.Length == 3 && lods[0] != null && lods[1] != null && lods[2] != null;
        public Mesh MeshFor(GameQualityTier tier) => lods[tier == GameQualityTier.High ? 0 : tier == GameQualityTier.Medium ? 1 : 2];
    }
    public Model wall, broadleaf, evergreen, rocks, well;
    public bool Ready => wall != null && broadleaf != null && evergreen != null && rocks != null && well != null &&
        wall.Ready && broadleaf.Ready && evergreen.Ready && rocks.Ready && well.Ready;
}
