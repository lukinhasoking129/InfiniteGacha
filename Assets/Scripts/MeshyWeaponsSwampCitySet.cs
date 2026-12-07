using UnityEngine;

/// <summary>Exact-type weapon visuals and static props; not gameplay content.</summary>
public sealed class MeshyWeaponsSwampCitySet : ScriptableObject
{
    public const string Resource = "WeaponsSwampCityMeshyV114/MeshyWeaponsSwampCitySet";
    public MeshyWeaponSet.Model[] weapons;
    public GameObject swampTree, lilyPads, cityLampWall;
    public Bounds treeBounds, lilyBounds, lampBounds;
    public MeshyWeaponSet.Model Find(HeroWeapon weapon)
    {
        if (weapons != null) foreach (var entry in weapons)
            if (entry != null && entry.weapon == weapon && entry.Ready) return entry;
        return null;
    }
}
