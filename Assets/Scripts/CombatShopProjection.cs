using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class CombatShopProduct
{
    public readonly CombatShopBook Book;
    public readonly CombatShopGift Gift;
    public bool IsGift => Gift != null;
    public string Id => IsGift ? Gift.id : Book.id;
    public int Price => IsGift ? Gift.goldCost : Book.gemCost;
    public string Name => CombatShopView.T("product." + Id + ".name");
    public string Description => CombatShopView.T("product." + Id + ".description");
    public string Category => IsGift ? Gift.theme.ToString() : Book.category;
    public string CategoryName => CombatShopView.T("category." + Category);
    public CombatShopProduct(CombatShopBook book) { Book = book; }
    public CombatShopProduct(CombatShopGift gift) { Gift = gift; }
}

/// Read-only projection. Ensure/identity migration is confined to detached heroes.
public sealed class CombatShopProjection
{
    public readonly List<CombatShopProduct> Catalog = new List<CombatShopProduct>(19);
    public readonly List<CombatShopProduct> Results = new List<CombatShopProduct>(19);
    public HeroInstance Hero { get; private set; }
    public CombatShopProjection()
    { foreach (var b in CombatShopRules.All) Catalog.Add(new CombatShopProduct(b)); foreach (var g in CombatShopRules.Gifts) Catalog.Add(new CombatShopProduct(g)); }
    public static HeroInstance Find(GameSaveData save, string id)
    { if (string.IsNullOrEmpty(id) || save?.heroes == null) return null; return save.heroes.Find(h => h != null && h.instanceId == id && h.isAlive); }
    public static HeroInstance Copy(HeroInstance hero) => hero == null ? null : JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(hero));
    public CombatShopProduct Product(string id) => Catalog.Find(p => p.Id == id);
    public void SetHero(HeroInstance hero)
    { Hero = Copy(hero); if (Hero != null) { HeroIdentityRules.UpgradeHero(Hero); HeroSkillRules.Ensure(Hero); } }
    public int SkillCount => Hero?.abilities?.Count ?? 0;
    public int SkillCapacity => HeroSkillRules.SkillCapacity(Hero);
    public string State(GameSaveData save, CombatShopProduct product)
    {
        if (Hero == null) return "noHero";
        if (!TutorialNavigationRules.Allows(save, NexusPage.CombatShop)) return "tutorial";
        if (save.activeMission != null) return "mission";
        if (!product.IsGift && HeroSkillRules.HasLearnedAbility(Hero, product.Book.skillName)) return "learned";
        if (!product.IsGift && !HeroSkillRules.CanLearn(Hero)) return "capacity";
        if (product.IsGift && product.Gift.uniqueFunctional && Hero.receivedGiftIds.Contains(product.Id)) return "received";
        if ((product.IsGift ? save.gold : save.gems) < product.Price) return "balance";
        return "available";
    }
    public void Fill(GameSaveData save, CombatShopPreferences prefs)
    {
        var filter = prefs.Current; Results.Clear(); string search = HeroRosterQuery.Fold(filter.search);
        foreach (var p in Catalog)
        {
            if (p.IsGift != prefs.gifts || !string.IsNullOrEmpty(filter.category) && p.Category != filter.category) continue;
            string state = State(save, p);
            if (filter.availableOnly && state != "available" || filter.affordableOnly && (p.IsGift ? save.gold : save.gems) < p.Price) continue;
            if (filter.unlearnedOnly && !p.IsGift && Hero != null && HeroSkillRules.HasLearnedAbility(Hero, p.Book.skillName)) continue;
            if (p.IsGift && filter.giftType >= 0 && (p.Gift.uniqueFunctional ? 1 : 0) != filter.giftType) continue;
            if (!string.IsNullOrEmpty(search) && !HeroRosterQuery.Fold(p.Name + " " + p.CategoryName).Contains(search)) continue;
            Results.Add(p);
        }
        Results.Sort((a, b) =>
        {
            int value = filter.grouped ? string.Compare(a.CategoryName, b.CategoryName, StringComparison.Ordinal) : 0;
            if (value != 0) return value;
            switch (filter.order)
            {
                case CombatShopOrder.Price: value = a.Price.CompareTo(b.Price); break;
                case CombatShopOrder.Category: value = string.Compare(a.CategoryName, b.CategoryName, StringComparison.Ordinal); break;
                case CombatShopOrder.Availability: value = (State(save, a) == "available" ? 0 : 1).CompareTo(State(save, b) == "available" ? 0 : 1); break;
                default: value = string.Compare(HeroRosterQuery.Fold(a.Name), HeroRosterQuery.Fold(b.Name), StringComparison.Ordinal); break;
            }
            if (value != 0) return filter.descending ? -value : value;
            return string.Compare(a.Id, b.Id, StringComparison.Ordinal);
        });
    }
    public static bool EffectVerified(string id) => id == "riding_1" || id == "composure_1" || id == "pain_resistance_1" || id == "hunting_1" || id == "gathering_1";
}
