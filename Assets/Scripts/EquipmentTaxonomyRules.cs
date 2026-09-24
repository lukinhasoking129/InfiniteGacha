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
    public static WeaponFamily Family(HeroWeapon weapon)
    {
        switch (weapon)
        {
            case HeroWeapon.Sword: case HeroWeapon.ShortSword: case HeroWeapon.LongSword: case HeroWeapon.Katana:
            case HeroWeapon.Wakizashi: case HeroWeapon.Jian: case HeroWeapon.Dao: case HeroWeapon.Nodachi:
            case HeroWeapon.Rapier: case HeroWeapon.Scimitar: case HeroWeapon.Falchion: return WeaponFamily.Sword;
            case HeroWeapon.Dagger: case HeroWeapon.Kukri: case HeroWeapon.Seax: return WeaponFamily.Dagger;
            case HeroWeapon.Axe: case HeroWeapon.GreatAxe: case HeroWeapon.Tomahawk: case HeroWeapon.DaneAxe: return WeaponFamily.Axe;
            case HeroWeapon.Spear: case HeroWeapon.ShortSpear: case HeroWeapon.Naginata: case HeroWeapon.Glaive:
            case HeroWeapon.Halberd: case HeroWeapon.Pike: case HeroWeapon.Guandao: case HeroWeapon.Trident:
            case HeroWeapon.Javelin: case HeroWeapon.WarScythe: return WeaponFamily.Polearm;
            case HeroWeapon.Bow: case HeroWeapon.RecurveBow: case HeroWeapon.Longbow: case HeroWeapon.CompositeBow:
            case HeroWeapon.Sling: case HeroWeapon.Blowgun: return WeaponFamily.Bow;
            case HeroWeapon.Crossbow: case HeroWeapon.RepeatingCrossbow: return WeaponFamily.Crossbow;
            case HeroWeapon.Mace: case HeroWeapon.Warhammer: case HeroWeapon.Flail: case HeroWeapon.Club:
            case HeroWeapon.Kanabo: case HeroWeapon.MeteorHammer: case HeroWeapon.MorningStar: return WeaponFamily.Impact;
            case HeroWeapon.Staff: case HeroWeapon.Wand: case HeroWeapon.Grimoire: return WeaponFamily.Staff;
            case HeroWeapon.Musket: case HeroWeapon.Pistol: case HeroWeapon.Rifle: return WeaponFamily.Firearm;
            case HeroWeapon.Shield: return WeaponFamily.Shield;
            case HeroWeapon.Chakram: return WeaponFamily.Thrown;
            case HeroWeapon.HookSword: case HeroWeapon.Zweihander: case HeroWeapon.Sabre:
            case HeroWeapon.Khopesh: case HeroWeapon.Kopis: return WeaponFamily.Sword;
            default: return WeaponFamily.None;
        }
    }

    public static ArmorFamily Family(HeroArmor armor)
    {
        switch (armor)
        {
            case HeroArmor.Cloth: return ArmorFamily.Cloth;
            case HeroArmor.Padded: return ArmorFamily.Padded;
            case HeroArmor.Leather: return ArmorFamily.Leather;
            case HeroArmor.Chainmail: return ArmorFamily.Mail;
            case HeroArmor.Scale: return ArmorFamily.Scale;
            case HeroArmor.Lamellar: return ArmorFamily.Lamellar;
            case HeroArmor.Brigandine: return ArmorFamily.Brigandine;
            case HeroArmor.Plate: return ArmorFamily.Plate;
            case HeroArmor.Samurai: return ArmorFamily.Samurai;
            case HeroArmor.ArcaneRobe: return ArmorFamily.Arcane;
            case HeroArmor.ModernVest: return ArmorFamily.Modern;
            case HeroArmor.Gambeson: return ArmorFamily.Padded;
            case HeroArmor.Hauberk: return ArmorFamily.Mail;
            case HeroArmor.CoatOfPlates: return ArmorFamily.Brigandine;
            case HeroArmor.MirrorArmor: case HeroArmor.MountainPattern: return ArmorFamily.Scale;
            case HeroArmor.DoMaru: case HeroArmor.OYoroi: return ArmorFamily.Samurai;
            case HeroArmor.Linothorax: return ArmorFamily.Padded;
            case HeroArmor.LoricaSegmentata: case HeroArmor.Cuirass: return ArmorFamily.Plate;
            case HeroArmor.PlateCarrier: return ArmorFamily.Modern;
            default: return ArmorFamily.None;
        }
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
        switch (Family(weapon))
        {
            case WeaponFamily.Dagger: case WeaponFamily.Thrown: return HeroWeapon.Dagger;
            case WeaponFamily.Axe: return HeroWeapon.Axe;
            case WeaponFamily.Polearm: return weapon == HeroWeapon.Javelin ? HeroWeapon.ShortSpear : HeroWeapon.Spear;
            case WeaponFamily.Bow: return HeroWeapon.Bow;
            case WeaponFamily.Crossbow: case WeaponFamily.Firearm: return HeroWeapon.Crossbow;
            case WeaponFamily.Impact: return weapon == HeroWeapon.Warhammer || weapon == HeroWeapon.Kanabo ? HeroWeapon.Warhammer : HeroWeapon.Mace;
            case WeaponFamily.Staff: return HeroWeapon.Staff;
            case WeaponFamily.Shield: return HeroWeapon.Shield;
            case WeaponFamily.Sword:
                if (weapon == HeroWeapon.Nodachi) return HeroWeapon.LongSword;
                if (weapon == HeroWeapon.Wakizashi) return HeroWeapon.ShortSword;
                if (weapon == HeroWeapon.LongSword || weapon == HeroWeapon.ShortSword) return weapon;
                return HeroWeapon.Sword;
            default: return weapon;
        }
    }

    public static string WeaponName(HeroWeapon weapon)
    {
        string[] names = { "Sem arma", "Espada", "Lança", "Arco", "Cajado", "Maça", "Espada curta", "Espada longa", "Machado", "Escudo", "Adaga", "Besta", "Martelo de guerra", "Lança curta",
            "Katana", "Wakizashi", "Jian", "Dao", "Nodachi", "Rapieira", "Cimitarra", "Falcata", "Kukri", "Naginata", "Glaive", "Alabarda", "Pique", "Guandao", "Tridente", "Azagaia", "Arco recurvo", "Arco longo", "Arco composto", "Besta de repetição", "Mangual", "Clava", "Kanabō", "Machado grande", "Tomahawk", "Mosquete", "Pistola", "Rifle", "Chakram", "Varinha", "Grimório", "Seax", "Machado dinamarquês", "Espada-gancho", "Martelo meteoro", "Maça-estrela", "Zweihänder", "Sabre", "Khopesh", "Kopis", "Foice de guerra", "Funda", "Zarabatana" };
        int index = (int)weapon;
        return index >= 0 && index < names.Length ? names[index] : "Arma desconhecida";
    }

    public static string ArmorName(HeroArmor armor)
    {
        string[] names = { "Sem armadura", "Vestes de tecido", "Armadura de couro", "Armadura de placas", "Gibão acolchoado", "Cota de malha", "Armadura de escamas", "Armadura lamelar", "Brigandina", "Armadura samurai", "Vestes arcanas", "Colete balístico", "Gambeson", "Hauberk", "Cota de placas", "Armadura de espelhos", "Armadura padrão montanha", "Dō-maru", "Ō-yoroi", "Linotórax", "Lorica segmentata", "Couraça", "Porta-placas tático" };
        int index = (int)armor;
        return index >= 0 && index < names.Length ? names[index] : "Armadura desconhecida";
    }

    public static WeaponHandedness Handedness(HeroWeapon weapon)
    {
        switch (weapon)
        {
            case HeroWeapon.Bow: case HeroWeapon.RecurveBow: case HeroWeapon.Longbow: case HeroWeapon.CompositeBow:
            case HeroWeapon.Staff: case HeroWeapon.Crossbow: case HeroWeapon.RepeatingCrossbow: case HeroWeapon.Warhammer:
            case HeroWeapon.Nodachi: case HeroWeapon.Pike: case HeroWeapon.Glaive: case HeroWeapon.Halberd:
            case HeroWeapon.Guandao: case HeroWeapon.Musket: case HeroWeapon.Rifle: case HeroWeapon.Grimoire:
            case HeroWeapon.DaneAxe: case HeroWeapon.Zweihander: case HeroWeapon.WarScythe:
                return WeaponHandedness.TwoHanded;
            case HeroWeapon.Spear: case HeroWeapon.LongSword: case HeroWeapon.Axe: case HeroWeapon.Katana:
            case HeroWeapon.Naginata: case HeroWeapon.Trident: case HeroWeapon.GreatAxe: case HeroWeapon.Kanabo:
                return WeaponHandedness.Versatile;
            default: return WeaponHandedness.OneHanded;
        }
    }

    public static bool CanStore(HeroWeapon weapon) => weapon == HeroWeapon.Dagger || weapon == HeroWeapon.ShortSword ||
        weapon == HeroWeapon.ShortSpear || weapon == HeroWeapon.Wakizashi || weapon == HeroWeapon.Kukri ||
        weapon == HeroWeapon.Javelin || weapon == HeroWeapon.Tomahawk || weapon == HeroWeapon.Pistol || weapon == HeroWeapon.Wand ||
        weapon == HeroWeapon.Seax || weapon == HeroWeapon.Sling || weapon == HeroWeapon.Blowgun;

    public static int ArmorDefense(HeroArmor armor)
    {
        switch (Family(armor))
        {
            case ArmorFamily.Padded: return 2;
            case ArmorFamily.Mail: return 4;
            case ArmorFamily.Scale: case ArmorFamily.Lamellar: case ArmorFamily.Brigandine: return 5;
            case ArmorFamily.Samurai: return 6;
            case ArmorFamily.Arcane: return 2;
            case ArmorFamily.Modern: return 5;
            default: return 0;
        }
    }

    public static float ArmorSpeedPenalty(HeroArmor armor)
    {
        switch (Family(armor))
        {
            case ArmorFamily.Mail: return 0.30f;
            case ArmorFamily.Scale: case ArmorFamily.Lamellar: case ArmorFamily.Brigandine: return 0.42f;
            case ArmorFamily.Samurai: return 0.48f;
            case ArmorFamily.Modern: return 0.20f;
            default: return 0.05f;
        }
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
