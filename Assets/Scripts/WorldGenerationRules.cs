using System;

public enum HeroRace { Human, Sylvan, Beastkin, Dwarf, Fae, Demonkin, Draconid, Revenant }
public enum WorldDifficulty { Standard, Lenient, Hostile, Calamity }
public enum WorldMagicLaw { Dormant, Ritual, Abundant, Unstable }
public enum WorldSociety { Integrated, BorderTension, CityStates, SegregatedKingdoms }
public enum WorldEnemyArchetype
{
    Goblins, Bandits, Wolves, Slimes,
    Undead, Kobolds, Orcs, GiantInsects, Cultists, Automatons, FungalCreatures, Harpies
}
public enum CombatCameraMode { Isometric, ThirdPerson }
public enum CombatControlMode { ManualLeader, Automatic }

/// <summary>Builds one deterministic world profile without consuming either gacha RNG.</summary>
public static class WorldGenerationRules
{
    public const int CurrentProfileVersion = 3;

    static readonly string[] Prefixes = { "Aster", "Neral", "Vhal", "Lumen", "Caldris", "Meral", "Ordan", "Erynd" };
    static readonly string[] Suffixes = { "a Fraturada", "das Cinzas", "dos Dois Sóis", "do Véu", "das Coroas", "Abissal", "da Aurora", "Sem Lua" };
    static readonly string[] Threats = { "os Sem-Rosto", "a Hoste Cinzenta", "os Peregrinos do Vazio", "a Coroa Oca", "os Devoradores de Ecos", "a Legião sem Estandarte" };

    public static void UpgradeSave(GameSaveData save)
    {
        if (save == null) return;
        if (save.worldSeed == 0)
        {
            int source = save.randomState == 0 ? 0x13579BDF : save.randomState;
            save.worldSeed = unchecked(source ^ (int)0x6C8E9CF5u);
            if (save.worldSeed == 0) save.worldSeed = 0x2468ACE;
        }
        var random = new DeterministicRandom(save.worldSeed);
        int prefix = random.Range(0, Prefixes.Length);
        int suffix = random.Range(0, Suffixes.Length);
        int difficultyRoll = random.Range(0, 100);
        if (save.worldProfileVersion <= 0)
        {
            save.worldName = Prefixes[prefix] + ", " + Suffixes[suffix];
            save.worldDifficulty = difficultyRoll < 14 ? WorldDifficulty.Lenient : difficultyRoll < 66 ? WorldDifficulty.Standard :
                difficultyRoll < 91 ? WorldDifficulty.Hostile : WorldDifficulty.Calamity;
            save.worldMagicLaw = (WorldMagicLaw)random.Range(0, 4);
            save.worldSociety = (WorldSociety)random.Range(0, 4);
            save.worldThreat = Threats[random.Range(0, Threats.Length)];
            save.worldHumanPercent = 42 + random.Range(0, 27);
        }
        if (save.worldProfileVersion < CurrentProfileVersion)
        {
            var enemyRandom = new DeterministicRandom(unchecked(save.worldSeed ^ 0x51A7E));
            save.worldEnemyArchetype = (WorldEnemyArchetype)enemyRandom.Range(0, Enum.GetValues(typeof(WorldEnemyArchetype)).Length);
        }
        save.worldProfileVersion = CurrentProfileVersion;
        if (string.IsNullOrWhiteSpace(save.worldName)) save.worldName = Prefixes[prefix] + ", " + Suffixes[suffix];
        if (string.IsNullOrWhiteSpace(save.worldThreat)) save.worldThreat = Threats[random.Range(0, Threats.Length)];
        save.worldHumanPercent = Math.Max(30, Math.Min(75, save.worldHumanPercent));
        if (save.isometricCameraQuarterTurns < 0 || save.isometricCameraQuarterTurns > 3) save.isometricCameraQuarterTurns = 0;
        if (save.heroes != null)
            foreach (HeroInstance hero in save.heroes) AssignRace(save, hero);
    }

    public static void AssignRace(GameSaveData save, HeroInstance hero)
    {
        if (WorldIdentityRules.IsGenerated(save)) { WorldIdentityRules.ResolveProcedural(save, hero); return; }
        if (hero == null || hero.raceVersion >= CurrentProfileVersion) return;
        int seed = unchecked((save == null ? 0x2468ACE : save.worldSeed) ^ hero.visualSeed ^ StableHash(hero.instanceId));
        var random = new DeterministicRandom(seed);
        int humanPercent = save == null ? 55 : Math.Max(30, Math.Min(75, save.worldHumanPercent));
        int roll = random.Range(0, 100);
        hero.race = roll < humanPercent ? HeroRace.Human : (HeroRace)(1 + random.Range(0, 7));
        hero.raceVersion = CurrentProfileVersion;
    }

    public static int EnemyHealthPercent(GameSaveData save)
    {
        if (WorldIdentityRules.IsGenerated(save)) return save.worldIdentity.healthPercent;
        switch (save == null ? WorldDifficulty.Standard : save.worldDifficulty)
        {
            case WorldDifficulty.Lenient: return 88;
            case WorldDifficulty.Hostile: return 118;
            case WorldDifficulty.Calamity: return 138;
            default: return 100;
        }
    }

    public static int EnemyAttackPercent(GameSaveData save)
    {
        if (WorldIdentityRules.IsGenerated(save)) return save.worldIdentity.attackPercent;
        switch (save == null ? WorldDifficulty.Standard : save.worldDifficulty)
        {
            case WorldDifficulty.Lenient: return 90;
            case WorldDifficulty.Hostile: return 115;
            case WorldDifficulty.Calamity: return 132;
            default: return 100;
        }
    }

    public static int EnemyCountBonus(GameSaveData save)
    {
        if (WorldIdentityRules.IsGenerated(save)) return save.worldIdentity.countBonus;
        WorldDifficulty difficulty = save == null ? WorldDifficulty.Standard : save.worldDifficulty;
        return difficulty == WorldDifficulty.Calamity ? 2 : difficulty == WorldDifficulty.Hostile ? 1 : 0;
    }

    public static int DeathRiskModifier(GameSaveData save)
    {
        if (WorldIdentityRules.IsGenerated(save)) return save.worldIdentity.deathModifier;
        WorldDifficulty difficulty = save == null ? WorldDifficulty.Standard : save.worldDifficulty;
        return difficulty == WorldDifficulty.Lenient ? -5 : difficulty == WorldDifficulty.Hostile ? 5 : difficulty == WorldDifficulty.Calamity ? 10 : 0;
    }

    public static string ProfileLine(GameSaveData save)
    {
        if (save == null) return "Mundo indisponível";
        return "MUNDO " + save.worldName + "  •  SEED " + SeedLabel(save.worldSeed) + "  •  " + DifficultyName(save.worldDifficulty) +
            "  •  AMEAÇA BASE: " + EnemyFamilyName(save.worldEnemyArchetype).ToUpperInvariant();
    }

    public static string Introduction(GameSaveData save)
    {
        if (save == null) return "Humanos e heterogêneos dividem um mundo ameaçado.";
        return "Em " + save.worldName + ", humanos e heterogêneos coexistem " + SocietyText(save.worldSociety) +
            ". A magia é " + MagicText(save.worldMagicLaw) + ". Ninguém conhece a verdadeira origem da ameaça chamada " + save.worldThreat + ".";
    }

    public static string RaceName(HeroRace race)
    {
        switch (race)
        {
            case HeroRace.Sylvan: return "Silvano";
            case HeroRace.Beastkin: return "Ferino";
            case HeroRace.Dwarf: return "Anão";
            case HeroRace.Fae: return "Feérico";
            case HeroRace.Demonkin: return "Demonídeo";
            case HeroRace.Draconid: return "Draconato";
            case HeroRace.Revenant: return "Revenante";
            default: return "Humano";
        }
    }

    public static string DifficultyName(WorldDifficulty difficulty)
    {
        switch (difficulty)
        {
            case WorldDifficulty.Lenient: return "DIFICULDADE CLEMENTE";
            case WorldDifficulty.Hostile: return "DIFICULDADE HOSTIL";
            case WorldDifficulty.Calamity: return "DIFICULDADE CALAMIDADE";
            default: return "DIFICULDADE PADRÃO";
        }
    }

    public static string EnemyFamilyName(WorldEnemyArchetype archetype)
    {
        switch (archetype)
        {
            case WorldEnemyArchetype.Bandits: return "bandidos";
            case WorldEnemyArchetype.Wolves: return "lobos";
            case WorldEnemyArchetype.Slimes: return "slimes";
            case WorldEnemyArchetype.Undead: return "mortos-vivos";
            case WorldEnemyArchetype.Kobolds: return "kobolds";
            case WorldEnemyArchetype.Orcs: return "orcs";
            case WorldEnemyArchetype.GiantInsects: return "insetos gigantes";
            case WorldEnemyArchetype.Cultists: return "cultistas";
            case WorldEnemyArchetype.Automatons: return "autômatos";
            case WorldEnemyArchetype.FungalCreatures: return "criaturas fúngicas";
            case WorldEnemyArchetype.Harpies: return "hárpias";
            default: return "goblins";
        }
    }

    public static string BasicEnemyName(WorldEnemyArchetype archetype, int index)
    {
        switch (archetype)
        {
            case WorldEnemyArchetype.Bandits: return index % 3 == 0 ? "Bandido saqueador" : index % 3 == 1 ? "Bandido das estradas" : "Bandido recruta";
            case WorldEnemyArchetype.Wolves: return index % 2 == 0 ? "Lobo cinzento" : "Lobo faminto";
            case WorldEnemyArchetype.Slimes: return index % 3 == 0 ? "Slime ácido" : index % 3 == 1 ? "Slime musgoso" : "Slime instável";
            case WorldEnemyArchetype.Undead: return index % 3 == 0 ? "Esqueleto errante" : index % 3 == 1 ? "Morto faminto" : "Soldado reanimado";
            case WorldEnemyArchetype.Kobolds: return index % 3 == 0 ? "Kobold escavador" : index % 3 == 1 ? "Kobold lanceiro" : "Kobold ardiloso";
            case WorldEnemyArchetype.Orcs: return index % 3 == 0 ? "Orc saqueador" : index % 3 == 1 ? "Orc machadeiro" : "Orc jovem";
            case WorldEnemyArchetype.GiantInsects: return index % 3 == 0 ? "Besouro couraçado" : index % 3 == 1 ? "Louva-a-deus gigante" : "Vespa da Torre";
            case WorldEnemyArchetype.Cultists: return index % 3 == 0 ? "Cultista do Véu" : index % 3 == 1 ? "Acólito sem rosto" : "Fanático da Coroa Oca";
            case WorldEnemyArchetype.Automatons: return index % 3 == 0 ? "Sentinela autômata" : index % 3 == 1 ? "Construto de ferro" : "Drone rúnico";
            case WorldEnemyArchetype.FungalCreatures: return index % 3 == 0 ? "Cogumelo voraz" : index % 3 == 1 ? "Esporo ambulante" : "Guardião micélio";
            case WorldEnemyArchetype.Harpies: return index % 3 == 0 ? "Hárpia caçadora" : index % 3 == 1 ? "Hárpia estridente" : "Filhote alado";
            default: return index % 3 == 0 ? "Goblin saqueador" : index % 3 == 1 ? "Goblin de lança" : "Goblin batedor";
        }
    }

    public static HeroRace EnemyRace(WorldEnemyArchetype archetype)
    {
        switch (archetype)
        {
            case WorldEnemyArchetype.Undead: return HeroRace.Revenant;
            case WorldEnemyArchetype.Goblins: case WorldEnemyArchetype.Kobolds: return HeroRace.Beastkin;
            case WorldEnemyArchetype.Orcs: return HeroRace.Draconid;
            case WorldEnemyArchetype.Harpies: case WorldEnemyArchetype.FungalCreatures: return HeroRace.Fae;
            case WorldEnemyArchetype.Cultists: return HeroRace.Demonkin;
            case WorldEnemyArchetype.Automatons: return HeroRace.Dwarf;
            default: return HeroRace.Human;
        }
    }

    public static int RaceStrengthBonus(HeroRace race) => race == HeroRace.Draconid ? 2 : race == HeroRace.Demonkin ? 1 : 0;
    public static int RaceIntelligenceBonus(HeroRace race) => race == HeroRace.Sylvan ? 2 : race == HeroRace.Fae || race == HeroRace.Demonkin ? 1 : 0;
    public static int RaceResistanceBonus(HeroRace race) => race == HeroRace.Dwarf || race == HeroRace.Revenant ? 2 : race == HeroRace.Fae ? -1 : 0;
    public static int RaceAgilityBonus(HeroRace race) => race == HeroRace.Beastkin ? 2 : race == HeroRace.Fae ? 1 : race == HeroRace.Dwarf ? -1 : 0;

    static string SocietyText(WorldSociety society)
    {
        switch (society)
        {
            case WorldSociety.BorderTension: return "sob uma paz frágil nas fronteiras";
            case WorldSociety.CityStates: return "em cidades-estado regidas por pactos próprios";
            case WorldSociety.SegregatedKingdoms: return "entre reinos separados e rotas comerciais comuns";
            default: return "em comunidades integradas por antigos juramentos";
        }
    }

    static string MagicText(WorldMagicLaw law)
    {
        switch (law)
        {
            case WorldMagicLaw.Dormant: return "rara e desperta apenas sob grande perigo";
            case WorldMagicLaw.Ritual: return "controlada por ritos, contratos e sacrifícios";
            case WorldMagicLaw.Unstable: return "poderosa, porém instável e perigosa";
            default: return "abundante, moldando ofícios, guerra e religião";
        }
    }

    static string SeedLabel(int seed) => unchecked((uint)seed).ToString("X8");

    static int StableHash(string value)
    {
        unchecked
        {
            int hash = 17;
            if (value != null) for (int i = 0; i < value.Length; i++) hash = hash * 31 + value[i];
            return hash;
        }
    }
}
