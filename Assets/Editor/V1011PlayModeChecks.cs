using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class V1011PlayModeChecks
{
    public static void EquipFixture(GameSaveData save)
    {
        // Isolated test instances, not campaign inventory or new catalog entries.
        var hero = save.heroes[0]; var template = save.equipmentInventory.First(e => e.instanceId == hero.equippedMainHandId);
        template.displayName = "Falcata de teste com identificação longa «Ari Valença»";
        var off = JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(template)); off.instanceId = "polish-off"; off.displayName = "Clava de teste do viajante «Companheiro de expedição»";
        var stored = JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(template)); stored.instanceId = "polish-stored"; stored.displayName = "Lâmina guardada de teste «Registro persistente»";
        var armor = JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(template)); armor.instanceId = "polish-armor"; armor.displayName = "Armadura de teste com nome extenso «Guarda da equipe»"; armor.kind = EquipmentKind.Armor;
        off.weapon = HeroWeapon.Club; stored.weapon = HeroWeapon.Seax;
        armor.weapon = HeroWeapon.None; armor.armor = HeroArmor.PlateCarrier;
        save.equipmentInventory.Add(off); save.equipmentInventory.Add(stored); save.equipmentInventory.Add(armor);
        hero.equippedOffHandId = off.instanceId; hero.storedSecondaryWeaponId = stored.instanceId; hero.equippedArmorId = armor.instanceId;
    }
    public static void RunBatch() { SessionState.SetBool("V101.Polish", true); V101PlayModeChecks.RunBatch(); }
    public static void RunHeadlessBatch() { SessionState.SetBool("V101.Polish", true); V101PlayModeChecks.RunHeadlessBatch(); }
    public static void Verify(HeroDetailsView view, Action<bool, string> check)
    {
        var texts = view.GetComponentsInChildren<Text>();
        check(texts.Any(t => t.name == "IdentityName" && t.text == view.Projection.Hero.displayName), "Identity/name disconnected");
        check(!texts.Any(t => t.text == HeroDetailsView.T("returnHint") || t.text == HeroDetailsView.T("persistentPortrait")), "Technical scaffolding still permanent");
        var actions = view.GetComponentsInChildren<Button>().First(b => b.name == "DetailsActions");
        check(actions.transform.IsChildOf(view.transform.Find("HeroDetailsSafeArea/HeroIdentityScroll")), "Character actions remain in unrelated footer");
        var transforms = view.GetComponentsInChildren<RectTransform>();
        foreach (string id in new[] { "Health", "Experience" })
        {
            var fill = transforms.First(t => t.name == id + "Fill"); var hero = view.Projection.Hero;
            float expected = HeroDetailsView.ProgressFraction(id == "Health" ? hero.currentHealth : hero.experience, id == "Health" ? hero.maxHealth : CampaignRules.ExperienceRequired(hero));
            check(Mathf.Abs(fill.anchorMax.x - expected) < .0001f, "Fabricated progress denominator: " + id);
        }
        check(!transforms.Any(t => t.name == "StressFill" || t.name == "TraumaFill"), "Invented mental threshold");
        foreach (var slot in new[] { EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.StoredSecondary, EquipmentSlot.Armor })
        {
            var button = view.GetComponentsInChildren<Button>().FirstOrDefault(b => b.name == "OverviewEquipment" + slot);
            check(button != null && ((RectTransform)button.transform).rect.height >= 48, "Missing visual equipment target " + slot);
            check(button.GetComponentInChildren<Text>().text == TeamPreparationView.T("slot." + slot), "Slot identity incorrect " + slot);
            var item = EquipmentGachaRules.Find(GameSaveService.Current, TeamPreparationProjection.EquipmentId(view.Projection.Hero, slot));
            check(item != null, "Four-slot fixture silently normalized away: " + slot);
            check(button.GetComponentsInChildren<Text>().Any(t => t.name == "OverviewItemName" && t.text == item.displayName), "Wrong instance projected: " + slot);
        }
        var grid = view.GetComponentsInChildren<HeroDetailsAdaptiveGrid>().First(g => g.name == "OverviewEquipmentGrid");
        var cells = grid.GetComponentsInChildren<Button>();
        check(cells.Length == 4, "Equipment projection duplicates/misses instances");
        for (int i = 1; i < cells.Length; i++)
            check(((RectTransform)cells[i].transform).rect.width > 0, "Invalid adaptive cell size");
    }
}
