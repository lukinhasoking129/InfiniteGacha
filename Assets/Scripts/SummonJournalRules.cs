using System;
using System.Collections.Generic;

[Serializable]
public sealed class SummonHistoryEntry
{
    public int sequence, campaignDay, stars, pityAfter;
    public SummonTier tier;
    public string heroId, sourceId, name, className, origin, relationshipCircleId, bannerId;
}

[Serializable]
public sealed class CollectionEntry
{
    public string id, category, name, origin, className;
    public int rarity;
}

/// Additive journal: never fabricates lost historical pulls from the current roster.
public static class SummonJournalRules
{
    public const int HistoryLimit = 100;
    public static void Upgrade(GameSaveData save)
    {
        if (save.summonHistory == null) save.summonHistory = new List<SummonHistoryEntry>();
        if (save.collectionJournal == null) save.collectionJournal = new List<CollectionEntry>();
        save.collectionJournal.RemoveAll(value => value == null || string.IsNullOrWhiteSpace(value.id));
        save.summonHistory.RemoveAll(value => value == null);
        while (save.summonHistory.Count > HistoryLimit) save.summonHistory.RemoveAt(0);
        if (save.heroes != null) foreach (HeroInstance hero in save.heroes) MarkHero(save, hero);
        if (save.equipmentInventory != null) foreach (EquipmentInstance item in save.equipmentInventory)
            if (item != null) Mark(save, new CollectionEntry { id = "equipment:" + (int)item.kind + ":" +
                (item.kind == EquipmentKind.Weapon ? (int)item.weapon : (int)item.armor) + ":" + (int)item.rank,
                category = "equipment", name = item.displayName, origin = item.origin, rarity = (int)item.rank });
        if (save.rankedMaterials != null) foreach (RankedMaterialInstance item in save.rankedMaterials)
            if (item != null && item.quantity > 0) Mark(save, new CollectionEntry {
                id = "material:" + (int)item.kind, category = "material", name = item.displayName,
                origin = item.origin, rarity = (int)item.rank });
    }

    public static void Record(GameSaveData save, IReadOnlyList<HeroInstance> results, SummonTier tier, int initialPity)
    {
        Upgrade(save);
        int first = save.totalPulls - results.Count + 1;
        int pity = initialPity;
        for (int i = 0; i < results.Count; i++)
        {
            HeroInstance hero = results[i];
            if (hero == null) continue;
            if (tier != SummonTier.Standard) pity = hero.starGrade >= 5 ? 0 : pity + 1;
            MarkHero(save, hero);
            if (SummonBannerRules.IsFeatured(hero))
                Mark(save, new CollectionEntry { id = "banner:" + SummonBannerRules.Current(save).id,
                    category = "hero", name = hero.displayName, origin = hero.origin,
                    className = HeroClassRules.DisplayClass(hero), rarity = hero.starGrade });
            save.summonHistory.Add(new SummonHistoryEntry { sequence = first + i, campaignDay = save.campaignDay,
                stars = hero.starGrade, tier = tier, heroId = hero.instanceId, sourceId = hero.sourceCharacterId,
                name = hero.displayName, className = HeroClassRules.DisplayClass(hero), origin = hero.origin,
                relationshipCircleId = hero.relationshipCircleId, pityAfter = pity,
                bannerId = SummonBannerRules.IsFeatured(hero) ? SummonBannerRules.Current(save).id : null });
        }
        while (save.summonHistory.Count > HistoryLimit) save.summonHistory.RemoveAt(0);
    }

    static void MarkHero(GameSaveData save, HeroInstance hero)
    {
        if (hero == null) return;
        Mark(save, new CollectionEntry { id = "hero:" + hero.instanceId, category = "hero", name = hero.displayName, className = HeroClassRules.DisplayClass(hero),
            origin = hero.origin, rarity = hero.starGrade });
    }

    static void Mark(GameSaveData save, CollectionEntry entry)
    {
        CollectionEntry old = save.collectionJournal.Find(value => value != null && value.id == entry.id);
        if (old == null) save.collectionJournal.Add(entry);
        else if (entry.rarity > old.rarity)
        { old.rarity = entry.rarity; old.name = entry.name; old.className = entry.className; old.origin = entry.origin; }
    }
}
