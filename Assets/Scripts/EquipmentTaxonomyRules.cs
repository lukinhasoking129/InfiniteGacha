using System;

public enum WeaponFamily { None, Sword, Dagger, Axe, Polearm, Bow, Crossbow, Impact, Staff, Firearm, Shield, Thrown }
public enum ArmorFamily { None, Cloth, Padded, Leather, Mail, Scale, Lamellar, Brigandine, Plate, Samurai, Arcane, Modern }

/// <summary>
/// Cultural models stay distinct inventory items while mastery is shared by
/// the physical family. A hero trained with axes therefore understands both a
/// modern axe and a historical battle axe without learning duplicate skills.
/// </summary>
public static class EquipmentTaxonomyRules
{
    static readonly EquipmentTaxonomyDocument catalog = ContentCatalogLoader.Load<EquipmentTaxonomyDocument>(
        "Content/v1/equipment-taxonomy", 1);

    static WeaponCatalogRecord Weapon(HeroWeapon weapon)
    {
        int index = (int)weapon;
        return index >= 0 && index < catalog.weapons.Length ? catalog.weapons[index] : null;
    }

    static ArmorCatalogRecord Armor(HeroArmor armor)
    {
        int index = (int)armor;
        return index >= 0 && index < catalog.armors.Length ? catalog.armors[index] : null;
    }

    public static WeaponFamily Family(HeroWeapon weapon)
    {
        WeaponCatalogRecord definition = Weapon(weapon);
        return definition == null ? WeaponFamily.None : (WeaponFamily)definition.family;
    }

    public static ArmorFamily Family(HeroArmor armor)
    {
        ArmorCatalogRecord definition = Armor(armor);
        return definition == null ? ArmorFamily.None : (ArmorFamily)definition.family;
    }

    public static HeroWeapon MasteryRepresentative(HeroWeapon weapon)
    {
        switch (Family(weapon))
        {
            case WeaponFamily.Sword: return HeroWeapon.Sword;
            case WeaponFamily.Dagger: return HeroWeapon.Dagger;
            case WeaponFamily.Axe: return HeroWeapon.Axe;
            case WeaponFamily.Polearm: return HeroWeapon.Spear;
            case WeaponFamily.Bow: return HeroWeapon.Bow;
            case WeaponFamily.Crossbow: return HeroWeapon.Crossbow;
            case WeaponFamily.Firearm: return HeroWeapon.Pistol;
            case WeaponFamily.Impact: return HeroWeapon.Mace;
            case WeaponFamily.Staff: return HeroWeapon.Staff;
            case WeaponFamily.Shield: return HeroWeapon.Shield;
            case WeaponFamily.Thrown: return HeroWeapon.Chakram;
            default: return weapon;
        }
    }

    public static HeroWeapon VisualRepresentative(HeroWeapon weapon)
    {
        WeaponCatalogRecord definition = Weapon(weapon);
        return definition == null ? weapon : (HeroWeapon)definition.visualRepresentative;
    }

    public static string WeaponName(HeroWeapon weapon)
    {
        WeaponCatalogRecord definition = Weapon(weapon);
        return definition == null ? "Arma desconhecida" : definition.name;
    }

    public static string ArmorName(HeroArmor armor)
    {
        ArmorCatalogRecord definition = Armor(armor);
        return definition == null ? "Armadura desconhecida" : definition.name;
    }

    public static WeaponHandedness Handedness(HeroWeapon weapon)
    {
        WeaponCatalogRecord definition = Weapon(weapon);
        return definition == null ? WeaponHandedness.OneHanded : (WeaponHandedness)definition.handedness;
    }

    public static bool CanStore(HeroWeapon weapon)
    {
        WeaponCatalogRecord definition = Weapon(weapon);
        return definition != null && definition.canStore;
    }

    public static int ArmorDefense(HeroArmor armor)
    {
        ArmorCatalogRecord definition = Armor(armor);
        return definition == null ? 0 : definition.defense;
    }

    public static float ArmorSpeedPenalty(HeroArmor armor)
    {
        ArmorCatalogRecord definition = Armor(armor);
        return definition == null ? 0.05f : definition.speedPenalty;
    }

    public static void ApplyVariantCombatProfile(HeroWeapon weapon, ref HeroCombatStats stats)
    {
        // The original thirteen weapons receive their base profile in
        // CampaignRules for save compatibility. Appended cultural variants
        // inherit a family profile here before their individual distinction.
        if ((int)weapon > (int)HeroWeapon.ShortSpear)
        {
            switch (Family(weapon))
            {
                case WeaponFamily.Sword: stats.attack += 4; stats.attackInterval = 0.92f; break;
                case WeaponFamily.Dagger: stats.attack += 2; stats.range = 1.2f; stats.attackInterval = 0.64f; break;
                case WeaponFamily.Axe: stats.attack += 7; stats.range = 1.8f; stats.attackInterval = 1.3f; break;
                case WeaponFamily.Polearm: stats.attack += 3; stats.range = 2.6f; stats.attackInterval = 1.15f; break;
                case WeaponFamily.Bow: stats.attack += 2; stats.range = 7f; stats.attackInterval = 1.3f; break;
                case WeaponFamily.Crossbow: stats.attack += 5; stats.range = 7.5f; stats.attackInterval = 1.6f; break;
                case WeaponFamily.Impact: stats.attack += 6; stats.defense += 1; stats.attackInterval = 1.28f; break;
                case WeaponFamily.Staff: stats.attack += 1; stats.focus += 5; stats.range = 5f; stats.attackInterval = 1.2f; break;
                case WeaponFamily.Firearm: stats.attack += 6; stats.range = 8f; stats.attackInterval = 1.5f; break;
                case WeaponFamily.Thrown: stats.attack += 3; stats.range = 5f; stats.attackInterval = 0.85f; break;
            }
        }
        switch (weapon)
        {
            case HeroWeapon.Longbow: stats.range += 1.8f; stats.attack += 2; stats.attackInterval += 0.18f; break;
            case HeroWeapon.RecurveBow: case HeroWeapon.CompositeBow: stats.range = Math.Max(stats.range, 7.5f); stats.speed += 0.12f; break;
            case HeroWeapon.RepeatingCrossbow: stats.range = Math.Max(stats.range, 7f); stats.attackInterval = Math.Min(stats.attackInterval, 0.85f); break;
            case HeroWeapon.Pike: stats.range = Math.Max(stats.range, 3.5f); stats.attackInterval += 0.22f; break;
            case HeroWeapon.Halberd: case HeroWeapon.Guandao: stats.attack += 3; stats.range = Math.Max(stats.range, 2.8f); break;
            case HeroWeapon.Nodachi: case HeroWeapon.GreatAxe: stats.attack += 4; stats.attackInterval += 0.25f; break;
            case HeroWeapon.Rapier: stats.focus += 3; stats.attackInterval = Math.Min(stats.attackInterval, 0.76f); break;
            case HeroWeapon.Katana: case HeroWeapon.Jian: stats.attack += 2; stats.focus += 2; break;
            case HeroWeapon.Wand: stats.focus += 4; stats.range = Math.Max(stats.range, 5.5f); break;
            case HeroWeapon.Grimoire: stats.focus += 7; stats.range = Math.Max(stats.range, 6.5f); stats.attackInterval += 0.15f; break;
            case HeroWeapon.Musket: stats.attack += 9; stats.range = Math.Max(stats.range, 10f); stats.attackInterval = Math.Max(stats.attackInterval, 2.0f); break;
            case HeroWeapon.Rifle: stats.attack += 7; stats.range = Math.Max(stats.range, 11f); stats.attackInterval = Math.Max(stats.attackInterval, 1.55f); break;
            case HeroWeapon.Pistol: stats.attack += 4; stats.range = Math.Max(stats.range, 6.5f); break;
            case HeroWeapon.Chakram: stats.range = Math.Max(stats.range, 5.2f); stats.attackInterval = Math.Min(stats.attackInterval, 0.82f); break;
            case HeroWeapon.HookSword: stats.focus += 3; stats.defense += 1; break;
            case HeroWeapon.MeteorHammer: stats.range = Math.Max(stats.range, 3.2f); stats.focus += 2; break;
            case HeroWeapon.MorningStar: stats.attack += 3; break;
            case HeroWeapon.Zweihander: stats.attack += 5; stats.range = Math.Max(stats.range, 2.5f); stats.attackInterval += 0.25f; break;
            case HeroWeapon.Sabre: case HeroWeapon.Kopis: stats.attackInterval = Math.Min(stats.attackInterval, 0.82f); break;
            case HeroWeapon.Khopesh: stats.attack += 2; stats.defense += 1; break;
            case HeroWeapon.WarScythe: stats.range = Math.Max(stats.range, 3f); stats.attack += 2; break;
            case HeroWeapon.Sling: stats.range = Math.Max(stats.range, 6.4f); stats.attack -= 1; break;
            case HeroWeapon.Blowgun: stats.range = Math.Max(stats.range, 5.8f); stats.focus += 4; stats.attack -= 2; break;
        }
    }
}
