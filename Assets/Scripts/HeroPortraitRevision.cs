using System;
using System.IO;
using UnityEngine;

/// <summary>One-time P23 photograph migration, independent of release/save versions.
/// Equipment changes deliberately do not invalidate the fixed card front.</summary>
public static class HeroPortraitRevision
{
    public const string Current = "P23kit1";

    public static string FileName(HeroInstance hero, bool modular)
    {
        string id = string.IsNullOrWhiteSpace(hero?.instanceId) ? "hero" : hero.instanceId;
        foreach (char invalid in Path.GetInvalidFileNameChars()) id = id.Replace(invalid, '_');
        return id + "_star" + Math.Max(1, hero == null ? 1 : hero.starGrade) + "_" + Current +
            (modular ? "_modular.png" : "_legacy.png");
    }

    public static bool IsCurrent(HeroInstance hero, bool modular) => hero != null &&
        hero.cardPortraitStar == hero.starGrade && string.Equals(hero.cardPortraitFileName, FileName(hero, modular), StringComparison.Ordinal);

    // Rebuild the old photograph's loadout where its existing snapshot contains
    // IDs. This is a detached presentation copy, never an equipment transaction.
    public static HeroInstance CaptureAppearance(HeroInstance hero, GameSaveData save)
    {
        if (hero == null) return null;
        if (hero.cardPortraitStar != hero.starGrade || string.IsNullOrWhiteSpace(hero.cardPortraitFileName)) return hero;
        var copy = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero));
        copy.equippedMainHandId = copy.equippedWeaponId = hero.cardPortraitMainHandId;
        copy.equippedOffHandId = hero.cardPortraitOffHandId;
        copy.equippedArmorId = hero.cardPortraitArmorId;
        copy.weapon = EquipmentGachaRules.Find(save, copy.equippedMainHandId)?.weapon ?? HeroWeapon.None;
        copy.offHandWeapon = EquipmentGachaRules.Find(save, copy.equippedOffHandId)?.weapon ?? HeroWeapon.None;
        copy.armor = EquipmentGachaRules.Find(save, copy.equippedArmorId)?.armor ?? HeroArmor.None;
        return copy;
    }
}
