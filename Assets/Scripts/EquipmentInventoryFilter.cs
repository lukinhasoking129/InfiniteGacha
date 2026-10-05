using System;

/// Presentation-only inventory projection. Enum IDs and specific item types stay unchanged.
public static class EquipmentInventoryFilter
{
    static readonly WeaponFamily[] weapons = (WeaponFamily[])Enum.GetValues(typeof(WeaponFamily));
    static readonly ArmorFamily[] armors = (ArmorFamily[])Enum.GetValues(typeof(ArmorFamily));

    public static int NextSubtype(int category, int current)
    {
        if (category == 1)
        {
            int index = Array.IndexOf(weapons, (WeaponFamily)current);
            return (int)weapons[(index + 1) % weapons.Length];
        }
        if (category == 2)
        {
            int index = Array.IndexOf(armors, (ArmorFamily)current);
            return (int)armors[(index + 1) % armors.Length];
        }
        return 0;
    }

    public static bool Matches(EquipmentInstance item, int category, int subtype)
    {
        if (item == null) return false;
        if (category == 1 && item.kind != EquipmentKind.Weapon) return false;
        if (category == 2 && item.kind != EquipmentKind.Armor) return false;
        if (category == 0 || subtype == 0) return true;
        return category == 1 ? EquipmentTaxonomyRules.Family(item.weapon) == (WeaponFamily)subtype :
            category == 2 && EquipmentTaxonomyRules.Family(item.armor) == (ArmorFamily)subtype;
    }

    public static string Caption(int category, int subtype)
    {
        if (category == 0 || subtype == 0) return GameText.Get("items88.all");
        return GameText.Get(category == 1 ? "items88.weapon." + (WeaponFamily)subtype :
            "items88.armor." + (ArmorFamily)subtype);
    }
}
