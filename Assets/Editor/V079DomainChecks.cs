using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V079DomainChecks
{
    static int checks;
    static readonly HashSet<HeroWeapon> Compact = new HashSet<HeroWeapon> {
        HeroWeapon.ShortSword, HeroWeapon.Dagger, HeroWeapon.ShortSpear, HeroWeapon.Wakizashi,
        HeroWeapon.Kukri, HeroWeapon.Javelin, HeroWeapon.Tomahawk, HeroWeapon.Pistol,
        HeroWeapon.Chakram, HeroWeapon.Wand, HeroWeapon.Grimoire, HeroWeapon.Seax,
        HeroWeapon.Sling, HeroWeapon.Blowgun };
    static void Check(bool value, string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static GameSaveData Fixture()
    {
        var save = V070DomainChecks.Fixture(); save.activeMission = null;
        save.equipmentInventory.Clear(); save.randomState = 790123; save.equipmentRandomState = 790456;
        foreach (HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
            save.equipmentInventory.Add(new EquipmentInstance {
                instanceId = "stored79_" + weapon, displayName = EquipmentTaxonomyRules.WeaponName(weapon),
                kind = EquipmentKind.Weapon, weapon = weapon, rankVersion = 1, rank = EquipmentRank.D,
                appearanceSeed = 79000 + (int)weapon, conditionVersion = 1, durability = 100,
                maxDurability = 100, sharpness = 100 });
        return save;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Save isolation required");
            checks = 0; GameText.SetLocale("pt-BR", false);
            AllEntries(); Restrictions(); MigrationAndLanguages(); ContentGate();
            Directory.CreateDirectory("Docs/0.79.0");
            File.WriteAllText("Docs/0.79.0/domain-result.txt", "PASS " + checks + "\n57 entries / 56 weapons; real equip, filtering, ownership, migration and deterministic RNG.");
            Debug.Log("V079_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void AllEntries()
    {
        var catalog = ContentCatalogLoader.Load<EquipmentTaxonomyDocument>("Content/v1/equipment-taxonomy", 1);
        Check(catalog.weapons.Length == 57, "Review inventory must cover all 57 entries including None");
        var report = new List<string> { "id,nome,familia,canStoreAntes,canStoreDepois,resultadoEquipar,motivo" };
        foreach (var entry in catalog.weapons)
        {
            var weapon = (HeroWeapon)entry.legacyWeapon; bool expected = Compact.Contains(weapon);
            var save = Fixture(); var hero = save.heroes[0]; string id = "stored79_" + weapon;
            Check(entry.canStore == expected && EquipmentGachaRules.CanStoreAsSecondary(weapon) == expected, "Portability mismatch " + weapon);
            Check(EquipmentGachaRules.AvailableFor(save, hero, EquipmentSlot.StoredSecondary).Any(i => i.instanceId == id) == expected, "Filter mismatch " + weapon);
            int rng = save.randomState, gearRng = save.equipmentRandomState;
            string before = JsonUtility.ToJson(save);
            bool equipped = EquipmentGachaRules.Equip(save, hero.instanceId, id, EquipmentSlot.StoredSecondary, out string message);
            Check(equipped == expected, "Stored equip " + weapon + ": " + message);
            Check(save.randomState == rng && save.equipmentRandomState == gearRng, "Equip consumed RNG " + weapon);
            if (expected)
            {
                Check(hero.storedSecondaryWeaponId == id, "Assignment missing " + weapon);
                Check(hero.equippedMainHandId == null && hero.equippedOffHandId == null, "Backup took a hand " + weapon);
                Check(message.Contains("ARMA GUARDADA") && EquipmentGachaRules.StatusText(save, EquipmentGachaRules.Find(save, id)).Contains("ARMA GUARDADA"), "Slot status missing " + weapon);
                Check(EquipmentGachaRules.Unequip(save, hero.instanceId, EquipmentSlot.StoredSecondary, out _) && hero.storedSecondaryWeaponId == null, "Cannot remove " + weapon);
            }
            else
            {
                Check(JsonUtility.ToJson(save) == before, "Rejected equip mutated save " + weapon);
                Check(message == GameText.Get("equipment79.notStorable", GameText.Arg("weapon", CampaignRules.WeaponName(weapon))) && message.Contains("chakram"), "Wrong rejection " + weapon);
            }
            bool old = expected && weapon != HeroWeapon.Chakram && weapon != HeroWeapon.Grimoire;
            report.Add(string.Join(",", entry.id, entry.name, EquipmentTaxonomyRules.Family(weapon), old, expected, equipped ? "permitido" : "bloqueado", Reason(weapon)));
        }
        Check(!EquipmentGachaRules.CanStoreAsSecondary((HeroWeapon)(-1)) && !EquipmentGachaRules.CanStoreAsSecondary((HeroWeapon)999), "Unknown enum allowed");
        Directory.CreateDirectory("Docs/0.79.0"); File.WriteAllLines("Docs/0.79.0/PORTABILIDADE.csv", report);
    }
    static string Reason(HeroWeapon weapon)
    {
        if (weapon == HeroWeapon.None) return "Sentinela sem item: não é arma";
        if (weapon == HeroWeapon.Grimoire) return "Livro portátil: usar duas mãos não altera o porte físico";
        if (weapon == HeroWeapon.Chakram) return "Disco de arremesso compacto";
        if (weapon == HeroWeapon.Javelin || weapon == HeroWeapon.ShortSpear) return "Versão curta de reserva já adotada no catálogo";
        if (weapon == HeroWeapon.Blowgun) return "Modelo compacto de zarabatana já adotado no catálogo";
        if (Compact.Contains(weapon)) return "Modelo pequeno transportável na cintura ou em estojo";
        if (weapon == HeroWeapon.MeteorHammer || weapon == HeroWeapon.Flail)
            return "Corrente ou corda com contrapeso: modelo não declarado compacto";
        if (weapon == HeroWeapon.Club || weapon == HeroWeapon.Mace || weapon == HeroWeapon.MorningStar)
            return "Modelo de impacto padrão: não é variante curta";
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Shield: return "Escudo de porte padrão: slot secundário de defesa";
            case WeaponFamily.Polearm: return "Haste longa incompatível com reserva compacta";
            case WeaponFamily.Bow: case WeaponFamily.Crossbow: return "Arco ou besta de porte padrão";
            case WeaponFamily.Firearm: return "Arma longa: não é pistola";
            case WeaponFamily.Staff: return "Cajado longo: não é varinha ou livro";
            case WeaponFamily.Axe: return "Machado longo ou pesado: não é tomahawk";
            case WeaponFamily.Impact: return "Arma de impacto longa ou pesada: não é variante compacta";
            default: return "Lâmina de porte padrão ou grande: não é versão curta";
        }
    }
    static void Restrictions()
    {
        var save = Fixture(); var h = save.heroes[0]; const string id = "stored79_Chakram";
        save.activeMission = new MissionRun(); Check(!EquipmentGachaRules.Equip(save, h.instanceId, id, EquipmentSlot.StoredSecondary, out _), "Mission lock bypassed"); save.activeMission = null;
        var item = EquipmentGachaRules.Find(save, id); item.personalHeroId = save.heroes[1].instanceId;
        Check(!EquipmentGachaRules.Equip(save, h.instanceId, id, EquipmentSlot.StoredSecondary, out _), "Personal bond bypassed"); item.personalHeroId = null;
        save.heroes[1].storedSecondaryWeaponId = id;
        Check(!EquipmentGachaRules.Equip(save, h.instanceId, id, EquipmentSlot.StoredSecondary, out _) && !EquipmentGachaRules.AvailableFor(save, h, EquipmentSlot.StoredSecondary).Contains(item), "Double ownership");
        save.heroes[1].storedSecondaryWeaponId = null;
        Check(EquipmentGachaRules.Equip(save, h.instanceId, "stored79_Longbow", EquipmentSlot.MainHand, out _), "Main two-hand equip failed");
        Check(EquipmentGachaRules.Equip(save, h.instanceId, id, EquipmentSlot.StoredSecondary, out _) && h.equippedMainHandId == "stored79_Longbow" && h.weaponGripMode == WeaponGripMode.TwoHanded, "Backup changed two-hand grip");
        Check(EquipmentGachaRules.Equip(save, h.instanceId, "stored79_Grimoire", EquipmentSlot.StoredSecondary, out _) && h.equippedMainHandId == "stored79_Longbow", "Book storage confused with handedness");
    }
    static void MigrationAndLanguages()
    {
        var previous = V070DomainChecks.Fixture(); previous.heroes[0].storedSecondaryWeaponId = "sword";
        previous.equipmentInventory.Add(Fixture().equipmentInventory.Single(i => i.weapon == HeroWeapon.Chakram));
        previous.equipmentInventory.Add(Fixture().equipmentInventory.Single(i => i.weapon == HeroWeapon.Grimoire));
        previous.heroes[1].storedSecondaryWeaponId = "stored79_Chakram";
        previous.heroes[2].storedSecondaryWeaponId = "stored79_Grimoire";
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(previous, false);
            GameSaveService.Reload(); var loaded = GameSaveService.Current;
            Check(GameSaveData.LatestVersion == 46 && loaded.gold == previous.gold && loaded.gems == previous.gems, "Unnecessary format/balance change");
            Check(loaded.equipmentInventory.Select(i => i.instanceId).SequenceEqual(previous.equipmentInventory.Select(i => i.instanceId)), "Items lost");
            Check(loaded.heroes[0].storedSecondaryWeaponId == null && loaded.equipmentInventory.Any(i => i.instanceId == "sword"), "Large item cleanup destroyed item");
            Check(loaded.heroes[1].storedSecondaryWeaponId == "stored79_Chakram" && loaded.heroes[2].storedSecondaryWeaponId == "stored79_Grimoire", "Newly allowed backup cleared at load");
            Check(loaded.partyPresets.SelectMany(p => p.heroIds).SequenceEqual(previous.partyPresets.SelectMany(p => p.heroIds)) && loaded.missionReplays.Count == previous.missionReplays.Count, "Team/replay migration");
        }
        foreach (string locale in new[] { "pt-BR", "en", GameText.PseudoLocale })
        {
            GameText.SetLocale(locale, false); var save = Fixture();
            Check(!EquipmentGachaRules.Equip(save, save.heroes[0].instanceId, "stored79_Longbow", EquipmentSlot.StoredSecondary, out string message) &&
                message == GameText.Get("equipment79.notStorable", GameText.Arg("weapon", CampaignRules.WeaponName(HeroWeapon.Longbow))), "Localized rejection mismatch " + locale);
            if (locale != GameText.PseudoLocale) Check(message.Contains("chakram"), "Localized examples missing " + locale);
        }
        foreach (string key in new[] { "equipment79.notStorable", "equipment79.storageHint" }) Check(GameText.HasKey(key, "en"), "Missing English key " + key);
        GameText.SetLocale("pt-BR", false);
    }
    static void ContentGate()
    {
        // Exercise the existing build validator against both good and future
        // bad compact-throwing records without editing the project data.
        var method = typeof(V046ContentValidation).GetMethod("ValidateEquipment", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var catalog = JsonUtility.FromJson<EquipmentTaxonomyDocument>(Resources.Load<TextAsset>("Content/v1/equipment-taxonomy").text);
        var errors = new List<string>(); method.Invoke(null, new object[] { catalog, errors }); Check(errors.Count == 0, "Valid catalog failed gate");
        catalog.weapons[(int)HeroWeapon.Chakram].canStore = false;
        method.Invoke(null, new object[] { catalog, errors }); Check(errors.Count == 1 && errors[0].Contains("canStore"), "Future thrown regression not caught");
    }
}
