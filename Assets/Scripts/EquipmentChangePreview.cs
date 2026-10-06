using System;
using System.Collections.Generic;
using UnityEngine;

/// Read-only preview: run the authoritative equip rules on detached hero/items.
/// Never equip temporarily on the live save (even when the player cancels).
public sealed class EquipmentChangePreview
{
    public struct Attributes
    {
        public int strength, intelligence, resistance, agility;
        public static Attributes Read(HeroInstance hero) => new Attributes {
            strength = HeroIdentityRules.TotalStrength(hero), intelligence = HeroIdentityRules.TotalIntelligence(hero),
            resistance = HeroIdentityRules.TotalResistance(hero), agility = HeroIdentityRules.TotalAgility(hero) };
    }
    public Attributes before, after;
    public float beforeRange, afterRange; // Preparation range on detached heroes; terrain modifiers excluded.
    public string mainBefore, mainAfter, offBefore, offAfter, armorBefore, armorAfter, storedBefore, storedAfter;
    public bool offhandReleased => !string.IsNullOrEmpty(offBefore) && offAfter != offBefore;

    public static bool CanEdit(GameSaveData save, string heroId) => save != null && save.activeMission == null &&
        !string.IsNullOrEmpty(heroId) && save.heroes != null &&
        save.heroes.Exists(h => h != null && h.isAlive && h.instanceId == heroId) &&
        HeroRosterProjection.TeamIndex(save, heroId) >= 0;

    public static bool TryCreate(GameSaveData save, string heroId, string itemId, EquipmentSlot slot,
        out EquipmentChangePreview preview, out string message)
    {
        preview = null;
        message = GameText.Get("items70.teamRequired");
        if (!CanEdit(save, heroId)) return false;
        // Other heroes are read only by Equip's ownership check; only this hero
        // and items (condition/base-bonus initialization) need detached copies.
        var copy = new GameSaveData { heroes = new List<HeroInstance>(save.heroes),
            equipmentInventory = new List<EquipmentInstance>() };
        int index = copy.heroes.FindIndex(h => h != null && h.instanceId == heroId);
        var hero = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(copy.heroes[index]));
        copy.heroes[index] = hero;
        if (save.equipmentInventory != null)
            foreach (var item in save.equipmentInventory)
                copy.equipmentInventory.Add(item == null ? null : JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item)));
        EquipmentGachaRules.RefreshHeroBonuses(copy, hero);
        var result = new EquipmentChangePreview { before = Attributes.Read(hero),
            mainBefore = hero.equippedMainHandId, offBefore = hero.equippedOffHandId,
            armorBefore = hero.equippedArmorId, storedBefore = hero.storedSecondaryWeaponId };
        result.beforeRange = CampaignRules.Stats(hero).range;
        bool valid = string.IsNullOrEmpty(itemId) ? EquipmentGachaRules.Unequip(copy, heroId, slot, out message) :
            EquipmentGachaRules.Equip(copy, heroId, itemId, slot, out message);
        if (!valid) return false;
        result.after = Attributes.Read(hero); result.mainAfter = hero.equippedMainHandId;
        result.offAfter = hero.equippedOffHandId; result.armorAfter = hero.equippedArmorId;
        result.storedAfter = hero.storedSecondaryWeaponId;
        result.afterRange = CampaignRules.Stats(hero).range;
        preview = result; return true;
    }

    public bool SameOutcome(EquipmentChangePreview other) => other != null &&
        before.Equals(other.before) && after.Equals(other.after) && mainBefore == other.mainBefore && mainAfter == other.mainAfter &&
        offBefore == other.offBefore && offAfter == other.offAfter && armorBefore == other.armorBefore && armorAfter == other.armorAfter &&
        storedBefore == other.storedBefore && storedAfter == other.storedAfter && beforeRange == other.beforeRange && afterRange == other.afterRange;

    public string ComparisonText() => string.Join("\n", new[] {
        Line("strength", before.strength, after.strength), Line("intelligence", before.intelligence, after.intelligence),
        Line("resistance", before.resistance, after.resistance), Line("agility", before.agility, after.agility) });
    static string Line(string key, int before, int after)
    {
        int delta = after - before;
        string color = delta > 0 ? "9BE3C6" : delta < 0 ? "FFB2A1" : "B1C1D4";
        return GameText.Get("items70.attribute", GameText.Arg("stat", GameText.Get("items70." + key)),
            GameText.Arg("before", before), GameText.Arg("after", after),
            GameText.Arg("delta", "<b><color=#" + color + ">" + (delta > 0 ? "+" : "") + delta + "</color></b>"));
    }
}
