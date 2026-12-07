using UnityEngine;

/// <summary>Temporary family visuals. Actual weapon identity and gameplay remain untouched.</summary>
public readonly struct MeshyWeaponFamilyProfile
{
    public readonly HeroWeapon model;
    public readonly Vector3 scale;
    MeshyWeaponFamilyProfile(HeroWeapon model, float length, float width = 1f)
    { this.model = model; scale = new Vector3(width, width, length); }

    public static bool TryResolve(HeroWeapon weapon, out MeshyWeaponFamilyProfile profile)
    {
        profile = default;
        HeroWeapon model;
        // Use the official family, not VisualRepresentative: firearms and thrown
        // weapons can share representatives without sharing a compatible silhouette.
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Sword: model = HeroWeapon.Sword; break;
            case WeaponFamily.Dagger: model = HeroWeapon.Dagger; break;
            case WeaponFamily.Axe: model = HeroWeapon.Axe; break;
            case WeaponFamily.Polearm: model = HeroWeapon.Spear; break;
            case WeaponFamily.Impact: model = HeroWeapon.Warhammer; break;
            case WeaponFamily.Staff: model = HeroWeapon.Staff; break;
            default: return false;
        }
        float length = 1f, width = 1f;
        // Native meshes use +Z and have their origin at the physical grip.
        // Length changes never move that grip or widen a handle proportionally.
        switch (weapon)
        {
            case HeroWeapon.ShortSword: case HeroWeapon.Wakizashi: length = .74f; break;
            case HeroWeapon.LongSword: case HeroWeapon.Katana: length = 1.15f; break;
            case HeroWeapon.Nodachi: case HeroWeapon.Zweihander: length = 1.45f; break;
            case HeroWeapon.Rapier: length = 1.12f; width = .8f; break;
            case HeroWeapon.Scimitar: case HeroWeapon.Sabre: case HeroWeapon.Dao: length = .96f; break;
            case HeroWeapon.Khopesh: case HeroWeapon.Kopis: length = .9f; break;
            case HeroWeapon.Kukri: length = 1.18f; break;
            case HeroWeapon.Seax: length = 1.35f; break;
            case HeroWeapon.GreatAxe: length = 1.35f; break;
            case HeroWeapon.DaneAxe: length = 1.4f; break;
            case HeroWeapon.Tomahawk: length = .74f; break;
            case HeroWeapon.ShortSpear: length = .72f; break;
            case HeroWeapon.Javelin: length = .82f; break;
            case HeroWeapon.Pike: length = 1.4f; break;
            case HeroWeapon.Halberd: case HeroWeapon.Glaive: case HeroWeapon.Guandao:
            case HeroWeapon.WarScythe: length = 1.12f; break;
            case HeroWeapon.Mace: case HeroWeapon.Club: length = .72f; break;
            case HeroWeapon.Flail: case HeroWeapon.MorningStar: length = .85f; break;
            case HeroWeapon.Kanabo: length = 1.25f; break;
            case HeroWeapon.MeteorHammer: length = .9f; break;
            case HeroWeapon.Wand: length = .38f; width = .7f; break;
            case HeroWeapon.Grimoire: length = .9f; break;
        }
        profile = new MeshyWeaponFamilyProfile(model, length, width);
        return true;
    }
}
