using UnityEngine;

/// Availability metadata for UI validation; no per-frame work.
public sealed class FeatureLockMarker : MonoBehaviour
{
    public bool Locked {get;internal set;}
    public string Requirement {get;internal set;}
}
