using System.Collections.Generic;
using UnityEngine;

/// <summary>Lazy, shared exact visuals; no simulation/RNG, per-frame work or aggregate set.</summary>
public static class MeshyTenWeaponsPresentation
{
    static readonly Dictionary<HeroWeapon, MeshyTenWeaponModel> cache = new Dictionary<HeroWeapon, MeshyTenWeaponModel>();
    public static bool UsePreviousForComparison;
    public static int LoadedModelCount => cache.Count;
    public static bool CanRepresent(HeroWeapon weapon)
    {
        switch (weapon)
        {
            case HeroWeapon.Shield: case HeroWeapon.Katana: case HeroWeapon.Wakizashi:
            case HeroWeapon.Pistol: case HeroWeapon.Jian: case HeroWeapon.Dao:
            case HeroWeapon.Nodachi: case HeroWeapon.Rapier: case HeroWeapon.Scimitar:
            case HeroWeapon.Falchion: return true; // Official enum/localized Falcata, not a new type.
            default: return false;
        }
    }
    public static MeshyWeaponSet.Model Weapon(HeroWeapon weapon)
    {
        if (UsePreviousForComparison || !CanRepresent(weapon)) return null;
        if (!cache.TryGetValue(weapon, out var asset))
        {
            string name = weapon == HeroWeapon.Falchion ? "Falcata" : weapon.ToString();
            asset = Resources.Load<MeshyTenWeaponModel>(MeshyTenWeaponModel.Root + "/" + name + "/Model");
            cache.Add(weapon, asset);
        }
        var model = asset != null ? asset.model : null;
        return model != null && model.weapon == weapon && model.Ready ? model : null;
    }
}
