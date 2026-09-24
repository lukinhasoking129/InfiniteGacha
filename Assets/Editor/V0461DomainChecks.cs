using System;
using UnityEditor;
using UnityEngine;

public static class V0461DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            int checks = RunAll();
            Debug.Log("[V0461 Domain] PASSOU: " + checks + " verificações.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
    }

    public static int RunAll()
    {
        int checks = 0;
        MaterialCatalogDocument materials = ContentCatalogLoader.Load<MaterialCatalogDocument>(
            "Content/v1/materials", 1);
        foreach (MaterialCatalogRecord item in materials.entries)
        {
            RankedMaterialKind kind = (RankedMaterialKind)item.legacyKind;
            Check(RankedMaterialRules.DisplayName(kind) == item.name &&
                RankedMaterialRules.FixedRank(kind) == (EquipmentRank)item.rank &&
                RankedMaterialRules.FixedModifier(kind) == (EquipmentRankModifier)item.modifier &&
                RankedMaterialRules.IsAttributeStone(kind) == item.attributeStone,
                "Material não corresponde ao dado: " + item.id, ref checks);
        }
        EquipmentTaxonomyDocument equipment = ContentCatalogLoader.Load<EquipmentTaxonomyDocument>(
            "Content/v1/equipment-taxonomy", 1);
        foreach (WeaponCatalogRecord item in equipment.weapons)
        {
            HeroWeapon weapon = (HeroWeapon)item.legacyWeapon;
            Check(EquipmentTaxonomyRules.WeaponName(weapon) == item.name &&
                EquipmentTaxonomyRules.Family(weapon) == (WeaponFamily)item.family &&
                EquipmentTaxonomyRules.Handedness(weapon) == (WeaponHandedness)item.handedness &&
                EquipmentTaxonomyRules.CanStore(weapon) == item.canStore &&
                EquipmentTaxonomyRules.VisualRepresentative(weapon) == (HeroWeapon)item.visualRepresentative,
                "Arma não corresponde ao dado: " + item.id, ref checks);
        }
        foreach (ArmorCatalogRecord item in equipment.armors)
        {
            HeroArmor armor = (HeroArmor)item.legacyArmor;
            Check(EquipmentTaxonomyRules.ArmorName(armor) == item.name &&
                EquipmentTaxonomyRules.Family(armor) == (ArmorFamily)item.family &&
                EquipmentTaxonomyRules.ArmorDefense(armor) == item.defense &&
                Math.Abs(EquipmentTaxonomyRules.ArmorSpeedPenalty(armor) - item.speedPenalty) < 0.0001f,
                "Armadura não corresponde ao dado: " + item.id, ref checks);
        }
        Check(RankedMaterialRules.FixedRank(RankedMaterialKind.Wood) == EquipmentRank.F &&
            RankedMaterialRules.FixedRank(RankedMaterialKind.LifeTreeWood) == EquipmentRank.S,
            "Identidades e ranks dos materiais foram confundidos.", ref checks);
        var hero = new HeroInstance { starGrade = 3, role = HeroRole.Vanguard,
            squadDuty = HeroSquadDuty.Striker, weapon = HeroWeapon.Sword,
            strength = 20, intelligence = 8, resistance = 12, agility = 10 };
        HeroClassRules.Refresh(hero);
        Check(hero.heroClassName == "Espadachim de Ruptura" &&
            HeroClassRules.DisplayClass(hero) == hero.heroClassName,
            "Nome de classe não veio da gramática em dados.", ref checks);
        return checks;
    }

    static void Check(bool condition, string message, ref int checks)
    {
        if (!condition) throw new InvalidOperationException(message);
        checks++;
    }
}
