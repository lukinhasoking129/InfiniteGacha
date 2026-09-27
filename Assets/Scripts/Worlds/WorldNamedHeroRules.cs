using System;
using System.Collections.Generic;

public static class WorldNamedHeroRules
{
    public static NamedHeroDefinition Featured(GameSaveData save)
    {
        // Banners never advertise a rarity unavailable in existing summoning tables.
        var available = Array.FindAll(WorldContent.Named.roles,r => r.stars <= 5);
        int arc = Math.Max(0,save.highestTowerFloor/10);
        int offset = (int)(unchecked((uint)save.worldSeed) % (uint)available.Length);
        return available[(arc+offset)%available.Length];
    }
    public static HeroInstance Resolve(GameSaveData save, NamedHeroDefinition role)
    {
        var hero = new HeroInstance { instanceId = "role_" + role.id + "_" + unchecked((uint)save.worldSeed).ToString("x8"), visualSeed = unchecked(save.worldSeed ^ WorldIdentityRules.Hash(role.id)),
            starGrade = role.stars, gender = role.gender, role = role.role, profession = GameText.GetSource(role.classKey) };
        WorldIdentityRules.ResolveProcedural(save, hero);
        ApplyTemplate(save, hero, role);
        return hero;
    }
    public static SummonBannerDefinition Banner(GameSaveData save)
    {
        var role = Featured(save); var hero = Resolve(save, role);
        return new SummonBannerDefinition { id = role.id, name = hero.displayName, origin = hero.origin,
            stars = role.stars, gender = role.gender, percentWithinRarity = WorldContent.Named.percentWithinRarity };
    }
    public static void Apply(GameSaveData save, HeroInstance hero, int sequence)
    {
        var role = Featured(save);
        if (hero.starGrade != role.stars || (role.role == HeroRole.Arcanist && hero.role != HeroRole.Arcanist)) return;
        var rng = new DeterministicRandom(unchecked(save.worldSeed ^ sequence * 104729 ^ save.randomState));
        if (rng.Range(0,100) >= WorldContent.Named.percentWithinRarity) return;
        HeroInstance resolved = Resolve(save, role);
        hero.displayName = resolved.displayName; hero.origin = resolved.origin;
        hero.race = resolved.race; hero.worldCultureId = resolved.worldCultureId;
        ApplyTemplate(save, hero, role); hero.instanceId += "_featured";
    }
    static void ApplyTemplate(GameSaveData save, HeroInstance hero, NamedHeroDefinition role)
    {
        hero.namedRoleId = role.id; hero.role = role.role; hero.gender = role.gender; hero.temperament = role.personality;
        hero.strength = role.strength; hero.intelligence = role.intelligence;
        hero.resistance = role.resistance; hero.agility = role.agility;
        hero.maxHealth = 60 + role.resistance * 3; hero.currentHealth = hero.maxHealth;
        hero.attack = Math.Max(1, role.strength / 2); hero.defense = Math.Max(1, role.resistance / 3);
        hero.focus = Math.Max(1, role.intelligence / 2);
        hero.heroClassName = GameText.GetSource(role.classKey); hero.profession = hero.heroClassName;
        hero.heroClassVersion = HeroClassRules.CurrentVersion;
        hero.heroClassSignature = role.id; hero.isCombatant = true;
        hero.background = WorldIdentityRules.SourceText(save, role.storyKey, hero);
        hero.appearance = HeroIdentityRules.AppearanceFor(hero);
    }
}
