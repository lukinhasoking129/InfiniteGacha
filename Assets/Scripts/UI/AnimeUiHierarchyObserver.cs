using UnityEngine;

/// <summary>Marks the theme dirty only when a runtime UI subtree changes.</summary>
public sealed class AnimeUiHierarchyObserver : MonoBehaviour
{
    public AnimeUiPolish owner;
    void OnTransformChildrenChanged()
    {
        if (owner != null) owner.NotifyHierarchyChanged();
    }
}
