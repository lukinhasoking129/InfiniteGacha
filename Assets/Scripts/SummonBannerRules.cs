using System;
using UnityEngine;

[Serializable] public sealed class SummonBannerDefinition
{
    public string id, name, origin;
    public int stars, percentWithinRarity;
    public HeroGender gender;
}
[Serializable] public sealed class SummonBannerDocument
{
    public int schemaVersion;
    public SummonBannerDefinition[] banners;
}

/// Original named identities, selected AFTER rarity. No additional campaign RNG draws.
public static class SummonBannerRules
{
    static readonly SummonBannerDocument data = ContentCatalogLoader.Load<SummonBannerDocument>("Content/v1/summon-banners", 1);
    public static SummonBannerDefinition Current(GameSaveData save) =>
        WorldIdentityRules.IsGenerated(save) ? WorldNamedHeroRules.Banner(save) :
        data.banners[Math.Max(0, (save.highestTowerFloor / 10)) % data.banners.Length];
    public static SummonBannerDefinition[] Definitions => data.banners;
    public static bool IsFeatured(HeroInstance hero) => hero != null && hero.instanceId != null &&
        hero.instanceId.EndsWith("_featured", StringComparison.Ordinal);

    public static void Apply(GameSaveData save, HeroInstance hero, int sequence)
    {
        if (WorldIdentityRules.IsGenerated(save)) { WorldNamedHeroRules.Apply(save, hero, sequence); return; }
        SummonBannerDefinition banner = Current(save);
        if (hero.starGrade != banner.stars) return;
        // Domain-local deterministic identity channel; unrelated to UI timing or RNG state.
        var identityRandom = new DeterministicRandom(unchecked(save.worldSeed ^ sequence * 104729 ^ save.randomState));
        if (identityRandom.Range(0, 100) >= banner.percentWithinRarity) return;
        hero.displayName = banner.name;
        hero.origin = banner.origin;
        hero.gender = banner.gender;
        hero.instanceId += "_featured";
        hero.appearance = HeroIdentityRules.AppearanceFor(hero);
    }
}
