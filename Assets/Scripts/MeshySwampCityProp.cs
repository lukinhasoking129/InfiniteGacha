using UnityEngine;

/// <summary>Capture/ownership marker. No Update, physics or gameplay behavior.</summary>
public sealed class MeshySwampCityProp : MonoBehaviour
{
    public string Kind { get; private set; }
    public void Initialize(string kind) { Kind = kind; }
}
