using System;

public enum BattlefieldType { OpenPlains, Forest, Ruins, BurningVillage, Cavern, Swamp, FrozenPass }

public static class BattlefieldRules
{
    public static BattlefieldType Choose(MissionRun run)
    {
        if (run == null) return BattlefieldType.Ruins;
        if (run.isTutorial) return BattlefieldType.BurningVillage;
        var random = new DeterministicRandom(unchecked(run.seed ^ run.floor * 48611 ^ run.currentNodeId * 7919));
        return (BattlefieldType)random.Range(0, MissionContentCatalog.BiomeCount);
    }

    public static string Name(BattlefieldType field)
    {
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        return definition == null ? field.ToString().ToUpperInvariant() : definition.name;
    }

    public static string Effect(BattlefieldType field)
    {
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        return definition == null ? "Sem efeito." : definition.effect;
    }

    public static string TextureResourcePath(BattlefieldType field)
    {
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        return definition == null ? "Textures/Battlefields/NexusStone" : definition.textureResourcePath;
    }

    public static float SpeedMultiplier(BattlefieldType field)
    {
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        return definition == null ? 1f : definition.speedMultiplier;
    }

    public static float RangeMultiplier(BattlefieldType field, CombatUnit unit)
    {
        if (!IsRanged(unit)) return 1f;
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        return definition == null ? 1f : definition.rangedRangeMultiplier;
    }

    public static int AttackPercent(BattlefieldType field, CombatUnit unit)
    {
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        if (definition == null || unit == null) return 100;
        if (IsRanged(unit) && definition.rangedAttackPercent != 100) return definition.rangedAttackPercent;
        if ((unit.weapon == HeroWeapon.Staff || unit.role == HeroRole.Arcanist) &&
            definition.magicAttackPercent != 100) return definition.magicAttackPercent;
        return 100;
    }

    public static int DefenseBonus(BattlefieldType field)
    {
        BiomeContentRecord definition = MissionContentCatalog.Biome(field);
        return definition == null ? 0 : definition.defenseBonus;
    }

    static bool IsRanged(CombatUnit unit)
    {
        return unit != null && (unit.weapon == HeroWeapon.Bow || unit.weapon == HeroWeapon.Crossbow ||
            unit.weapon == HeroWeapon.Staff || unit.role == HeroRole.Ranger || unit.role == HeroRole.Arcanist);
    }
}
