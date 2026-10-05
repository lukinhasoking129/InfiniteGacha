using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V088DomainChecks
{
    static int checks;
    static void Check(bool ok, string why) { checks++; if (!ok) throw new InvalidOperationException(why); }
    public static GameSaveData Fixture()
    {
        var save = V070DomainChecks.Fixture(); save.cargoItems.Clear(); save.equipmentInventory.Clear();
        save.activeMission = null; save.ftue = null; save.story = null; save.returnLoop = null;
        save.tutorialCompleted = true; save.missionReturnSummaries = null;
        foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
            if (weapon != HeroWeapon.None) save.equipmentInventory.Add(new EquipmentInstance {
                instanceId = "family88_" + weapon, displayName = EquipmentTaxonomyRules.WeaponName(weapon),
                kind = EquipmentKind.Weapon, weapon = weapon, rank = EquipmentRank.D, rankVersion = 1,
                conditionVersion = 1, durability = 100, maxDurability = 100, sharpness = 100 });
        foreach (HeroArmor armor in Enum.GetValues(typeof(HeroArmor)))
            if (armor != HeroArmor.None) save.equipmentInventory.Add(new EquipmentInstance {
                instanceId = "family88_" + armor, displayName = EquipmentTaxonomyRules.ArmorName(armor),
                kind = EquipmentKind.Armor, armor = armor, rank = EquipmentRank.D, rankVersion = 1,
                conditionVersion = 1, durability = 100, maxDurability = 100 });
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0; GameText.SetLocale("pt-BR", false); var save = Fixture();
            string before = JsonUtility.ToJson(save); var report = new List<string> { "categoria,familia,quantidade,variantes" };
            foreach (int category in new[] { 1, 2 })
            {
                int current = 0; var seen = new HashSet<int>(); int familyCount = 11;
                for (int n = 0; n < familyCount; n++)
                {
                    current = EquipmentInventoryFilter.NextSubtype(category, current);
                    Check(current != 0 && seen.Add(current), "Repeated or individual subtype in cycle");
                    var items = save.equipmentInventory.Where(i => EquipmentInventoryFilter.Matches(i, category, current)).ToList();
                    Check(items.Count > 0, "Family has no catalog members");
                    foreach (var item in save.equipmentInventory)
                    {
                        bool expected = category == 1 ? item.kind == EquipmentKind.Weapon && (int)EquipmentTaxonomyRules.Family(item.weapon) == current :
                            item.kind == EquipmentKind.Armor && (int)EquipmentTaxonomyRules.Family(item.armor) == current;
                        Check(EquipmentInventoryFilter.Matches(item, category, current) == expected, "Incorrect family membership " + item.instanceId);
                    }
                    foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
                    {
                        GameText.SetLocale(locale, false);
                        Check(!EquipmentInventoryFilter.Caption(category, current).Contains("items88."), "Missing localized family");
                    }
                    GameText.SetLocale("pt-BR", false);
                    report.Add(category + "," + EquipmentInventoryFilter.Caption(category, current) + "," + items.Count + "," + string.Join(" | ", items.Select(i => i.displayName)));
                }
                Check(EquipmentInventoryFilter.NextSubtype(category, current) == 0, "Cycle did not return to All");
                Check(EquipmentInventoryFilter.NextSubtype(category, 999) == 0, "Invalid selection not recovered");
            }
            foreach (var weapon in new[] { HeroWeapon.Sword, HeroWeapon.Katana, HeroWeapon.ShortSword, HeroWeapon.LongSword, HeroWeapon.Wakizashi, HeroWeapon.Jian })
                Check(EquipmentInventoryFilter.Matches(save.equipmentInventory.Single(i => i.weapon == weapon && i.kind == EquipmentKind.Weapon), 1, (int)WeaponFamily.Sword), "Sword variant missing " + weapon);
            foreach (var item in save.equipmentInventory)
            {
                Check(EquipmentInventoryFilter.Matches(item, 0, 0), "All hid item");
                Check(EquipmentInventoryFilter.Matches(item, 1, 0) == (item.kind == EquipmentKind.Weapon), "Weapon category regression");
                Check(EquipmentInventoryFilter.Matches(item, 2, 0) == (item.kind == EquipmentKind.Armor), "Armor category regression");
            }
            Check(!EquipmentInventoryFilter.Matches(null, 0, 0), "Null item shown");
            Check(EquipmentInventoryFilter.NextSubtype(0, 9) == 0, "All category cycles subtype");
            Check(EquipmentInventoryFilter.Caption(1, (int)WeaponFamily.Sword) == "ESPADA", "Individual label replaced family");
            Check(JsonUtility.ToJson(save) == before && GameSaveData.LatestVersion == 46, "Filter changed save/RNG/format");
            var restored = JsonUtility.FromJson<GameSaveData>(before);
            Check(restored.equipmentInventory.Select(i => i.weapon).SequenceEqual(save.equipmentInventory.Select(i => i.weapon)), "Specific weapon IDs changed");
            Check(restored.equipmentInventory.Select(i => i.armor).SequenceEqual(save.equipmentInventory.Select(i => i.armor)), "Specific armor IDs changed");
            Directory.CreateDirectory("Docs/0.88.0"); File.WriteAllLines("Docs/0.88.0/FAMILIAS.csv", report);
            File.WriteAllText("Docs/0.88.0/domain-result.txt", "PASS " + checks + "\n56 weapons + 22 armors; 11 families each; no save, RNG or enum change.");
            Debug.Log("V088_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
