using System;

public enum BattlefieldType { OpenPlains, Forest, Ruins, BurningVillage, Cavern, Swamp, FrozenPass }

public static class BattlefieldRules
{
    public static BattlefieldType Choose(MissionRun run)
    {
        if (run == null) return BattlefieldType.Ruins;
        if (run.isTutorial) return BattlefieldType.BurningVillage;
        var random = new DeterministicRandom(unchecked(run.seed ^ run.floor * 48611 ^ run.currentNodeId * 7919));
        return (BattlefieldType)random.Range(0, 7);
    }

    public static string Name(BattlefieldType field)
    {
        switch (field)
        {
            case BattlefieldType.OpenPlains: return "PLANÍCIES ABERTAS";
            case BattlefieldType.Forest: return "FLORESTA DENSA";
            case BattlefieldType.Ruins: return "RUÍNAS ANTIGAS";
            case BattlefieldType.BurningVillage: return "VILA EM CHAMAS";
            case BattlefieldType.Cavern: return "CAVERNA DE CRISTAIS";
            case BattlefieldType.Swamp: return "PÂNTANO";
            case BattlefieldType.FrozenPass: return "PASSAGEM CONGELADA";
            default: return field.ToString().ToUpperInvariant();
        }
    }

    public static string Effect(BattlefieldType field)
    {
        switch (field)
        {
            case BattlefieldType.OpenPlains: return "Projéteis recebem +15% de alcance e +10% de dano.";
            case BattlefieldType.Forest: return "A mata reduz em 20% o alcance de projéteis.";
            case BattlefieldType.Ruins: return "Cobertura de pedra concede +2 de defesa a todos.";
            case BattlefieldType.BurningVillage: return "Fogo e fumaça tornam o campo imprevisível; sem bônus seguro.";
            case BattlefieldType.Cavern: return "Magia e cajados causam +15% de dano.";
            case BattlefieldType.Swamp: return "A lama reduz em 20% a velocidade de movimento.";
            case BattlefieldType.FrozenPass: return "O gelo reduz em 10% a velocidade, mas amplia projéteis em 5%.";
            default: return "Sem efeito.";
        }
    }

    public static string TextureResourcePath(BattlefieldType field)
    {
        switch (field)
        {
            case BattlefieldType.OpenPlains: return "Textures/Battlefields/OpenPlains";
            case BattlefieldType.Forest: return "Textures/Battlefields/ForestAnime";
            case BattlefieldType.Ruins: return "Textures/Battlefields/Ruins";
            case BattlefieldType.BurningVillage: return "Textures/Battlefields/BurningVillage";
            case BattlefieldType.Cavern: return "Textures/Battlefields/Cavern";
            case BattlefieldType.Swamp: return "Textures/Battlefields/Swamp";
            case BattlefieldType.FrozenPass: return "Textures/Battlefields/FrozenPass";
            default: return "Textures/Battlefields/NexusStone";
        }
    }

    public static float SpeedMultiplier(BattlefieldType field) => field == BattlefieldType.Swamp ? 0.8f : field == BattlefieldType.FrozenPass ? 0.9f : 1f;

    public static float RangeMultiplier(BattlefieldType field, CombatUnit unit)
    {
        if (!IsRanged(unit)) return 1f;
        return field == BattlefieldType.OpenPlains ? 1.15f : field == BattlefieldType.Forest ? 0.8f : field == BattlefieldType.FrozenPass ? 1.05f : 1f;
    }

    public static int AttackPercent(BattlefieldType field, CombatUnit unit)
    {
        if (field == BattlefieldType.OpenPlains && IsRanged(unit)) return 110;
        if (field == BattlefieldType.Cavern && (unit.weapon == HeroWeapon.Staff || unit.role == HeroRole.Arcanist)) return 115;
        return 100;
    }

    public static int DefenseBonus(BattlefieldType field) => field == BattlefieldType.Ruins ? 2 : 0;

    static bool IsRanged(CombatUnit unit)
    {
        return unit != null && (unit.weapon == HeroWeapon.Bow || unit.weapon == HeroWeapon.Crossbow ||
            unit.weapon == HeroWeapon.Staff || unit.role == HeroRole.Ranger || unit.role == HeroRole.Arcanist);
    }
}
