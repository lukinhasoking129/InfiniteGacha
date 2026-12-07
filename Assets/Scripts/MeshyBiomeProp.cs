using UnityEngine;

/// <summary>Identifies a decoration for diagnostics, without colliders or per-frame work.</summary>
public sealed class MeshyBiomeProp : MonoBehaviour
{
    public MeshyBiomeKind Kind {get;private set;}
    public void Initialize(MeshyBiomeKind kind){Kind=kind;}
}
