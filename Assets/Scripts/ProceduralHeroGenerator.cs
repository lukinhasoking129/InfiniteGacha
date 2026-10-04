using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Converte um resultado de raridade/arquetipo em uma pessoa unica.
/// Os bancos abaixo sao deliberadamente locais nesta primeira versao; depois
/// eles poderao virar ScriptableObjects editaveis e receber novos mundos.
/// </summary>
public sealed class ProceduralHeroGenerator
{
    private readonly DeterministicRandom random;

    private static readonly string[] FemaleNames =
    {
        "Ayla", "Brina", "Celia", "Daria", "Elara", "Freya", "Iria", "Kaia",
        "Lena", "Mira", "Neris", "Orla", "Rhea", "Sena", "Talia", "Yuna",
        "Adela", "Beatrix", "Cirene", "Elowen", "Fara", "Giselle", "Hilda", "Iskra",
        "Juna", "Liora", "Maelis", "Nadia", "Odette", "Petra", "Rowan", "Sabine",
        "Thea", "Una", "Vera", "Willa", "Xara", "Ysra", "Zélia", "Helena"
    };

    private static readonly string[] MaleNames =
    {
        "Aren", "Bram", "Cael", "Dorian", "Eiden", "Garen", "Ilan", "Joren",
        "Kael", "Lucan", "Marek", "Nolan", "Orin", "Ronan", "Tarek", "Varen",
        "Alric", "Bastian", "Cedric", "Dain", "Emric", "Fenris", "Hadrian", "Ivar",
        "Kellan", "Leoric", "Magnus", "Niall", "Oskar", "Perrin", "Quinn", "Rael",
        "Sten", "Torin", "Ulric", "Valen", "Wystan", "Xander", "Yorik", "Zeph"
    };

    private static readonly string[] NeutralNames =
    {
        "Ari", "Ash", "Eris", "Noa", "Ren", "Sage", "Sol", "Vale",
        "Aven", "Ciel", "Dara", "Echo", "Fenn", "Gray", "Haven", "Indra",
        "Joss", "Lux", "Mica", "Nyx", "Onyx", "Pax", "Rune", "Winter"
    };

    private static readonly string[] FamilyNames =
    {
        "Aster", "Briar", "Corven", "Dorn", "Eld", "Falk", "Grimm", "Hale",
        "Iver", "Korr", "Meral", "Neral", "Ordan", "Rusk", "Vhal", "Wynn",
        "Aldren", "Blackwood", "Cinder", "Dunwall", "Ember", "Frost", "Gale", "Hart",
        "Ironwood", "Jasper", "Kestrel", "Lorne", "Moon", "North", "Oak", "Pike",
        "Quill", "Reed", "Stone", "Thorne", "Umber", "Voss", "Ward", "Yarrow"
    };

    private static readonly string[] Origins =
    {
        "Fronteira de Aster", "Reino Arruinado de Caldris", "Ilhas de Nym",
        "Floresta de Neral", "Cidades Livres de Meral", "Estepes de Vhal",
        "Principado de Ordan", "Subterraneos de Korr", "Costa das Cinzas",
        "Arquipelago de Lumen", "Terras Altas de Wynn", "Dominio de Briar"
    };

    private static readonly string[] Builds =
    {
        "porte esguio", "porte compacto", "corpo robusto", "estrutura atletica",
        "aparencia fragil", "ombros largos"
    };

    private static readonly string[] Hair =
    {
        "cabelos negros e curtos", "cabelos castanhos presos", "cabelos ruivos ondulados",
        "cabelos loiros raspados nas laterais", "cabelos grisalhos", "cabelos brancos desalinhados",
        "cabelos azul-escuros", "cabeca raspada"
    };

    private static readonly string[] Eyes =
    {
        "olhos castanhos", "olhos verdes", "olhos cinzentos", "olhos azuis",
        "olhos ambar", "olhos quase negros"
    };

    private sealed class TraitTemplate
    {
        public string id;
        public string name;
        public string description;
        public int hp;
        public int atk;
        public int def;
        public int agi;
        public int focus;
        public int will;
        public int potential;

        public HeroTraitInstance Create(bool revealed)
        {
            return new HeroTraitInstance
            {
                traitId = id,
                displayName = name,
                description = description,
                isRevealed = revealed,
                maxHealthModifier = hp,
                attackModifier = atk,
                defenseModifier = def,
                agilityModifier = agi,
                focusModifier = focus,
                willpowerModifier = will,
                potentialModifier = potential
            };
        }
    }

    private static readonly TraitTemplate[] TraitPool =
    {
        new TraitTemplate { id = "survivor", name = "Sobrevivente", description = "Recusa-se a cair mesmo sob ferimentos graves.", hp = 10, will = 2 },
        new TraitTemplate { id = "sharp_eye", name = "Olho Afiado", description = "Percebe movimentos e pontos fracos com rapidez.", focus = 3 },
        new TraitTemplate { id = "protector", name = "Protetor", description = "Reage melhor quando um aliado esta em perigo.", def = 3, will = 1 },
        new TraitTemplate { id = "fearless", name = "Destemido", description = "Mantem a iniciativa diante de inimigos superiores.", atk = 2, will = 3 },
        new TraitTemplate { id = "quick_learner", name = "Aprendizado Rapido", description = "Transforma experiencia em dominio com eficiencia incomum.", potential = 10 },
        new TraitTemplate { id = "nimble", name = "Passos Leves", description = "Move-se com pouco ruido e muda de direcao facilmente.", agi = 3 },
        new TraitTemplate { id = "cold_blood", name = "Sangue Frio", description = "Conserva a precisao quando todos ao redor entram em panico.", focus = 2, will = 2 },
        new TraitTemplate { id = "stubborn", name = "Obstinado", description = "E dificil de convencer, mas ainda mais dificil de quebrar.", def = 1, will = 3 },
        new TraitTemplate { id = "fragile", name = "Constituicao Fragil", description = "Possui talento, mas um corpo pouco resistente.", hp = -12, potential = 5 },
        new TraitTemplate { id = "reckless", name = "Imprudente", description = "Ataca antes de avaliar completamente o perigo.", atk = 3, def = -2 },
        new TraitTemplate { id = "hesitant", name = "Hesitante", description = "A duvida atrasa suas decisoes em momentos criticos.", focus = -2, will = -1 },
        new TraitTemplate { id = "hidden_genius", name = "Talento Adormecido", description = "Ha algo extraordinario que ainda nao foi revelado.", potential = 18 }
    };

    public ProceduralHeroGenerator(DeterministicRandom random)
    {
        this.random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public HeroInstance Generate(CharacterData definition, int sequence, SummonTier summonTier = SummonTier.Standard, bool compose = false, bool coherent = false)
    {
        if (definition == null)
            throw new ArgumentNullException(nameof(definition));

        // O Altar cria de 1 a 5 estrelas. A sexta e a sétima pertencem
        // exclusivamente à evolução dentro do Nexus.
        int stars = HeroIdentityRules.GachaStarsFromRarity((int)definition.rarity);
        HeroGender gender = RollGender();
        HeroRole role = RollRole(summonTier);
        HeroTemperament temperament = (HeroTemperament)random.Range(0, Enum.GetValues(typeof(HeroTemperament)).Length);

        string[] givenPool = gender == HeroGender.Feminino ? FemaleNames :
            gender == HeroGender.Masculino ? MaleNames : NeutralNames;
        string firstName = givenPool[(random.Range(0, givenPool.Length) + sequence * 7) % givenPool.Length];
        string familyName = FamilyNames[(random.Range(0, FamilyNames.Length) + sequence * 13) % FamilyNames.Length];

        var hero = new HeroInstance
        {
            instanceId = $"hero_{Mathf.Max(1, sequence):D7}_{random.NextUInt():x8}",
            sourceCharacterId = definition.characterId,
            displayName = $"{firstName} {familyName}",
            origin = random.Pick(Origins),
            background = "",
            appearance = $"{random.Pick(Builds)}, {random.Pick(Hair)} e {random.Pick(Eyes)}",
            profession = HeroSkillRules.ProfessionFor(role, stars, unchecked(sequence * 7919 + random.State)),
            gender = gender,
            role = role,
            temperament = temperament,
            starGrade = stars,
            level = 1,
            potential = Mathf.Clamp(34 + stars * 8 + random.Range(-12, 14), 15, 95),
            maxHealth = 58 + stars * 11 + random.Range(-7, 9),
            attack = 6 + stars * 2 + random.Range(-1, 3),
            defense = 3 + stars * 2 + random.Range(-1, 3),
            agility = 8 + stars * 3 + random.Range(-1, 3),
            focus = 5 + stars * 2 + random.Range(-1, 3),
            willpower = 5 + stars * 2 + random.Range(-1, 3),
            morale = random.Range(48, 76),
            trust = random.Range(12, 36),
            skills = new List<string>(),
            traits = new List<HeroTraitInstance>()
        };

        ApplyRoleBonuses(hero);
        hero.strength = Mathf.Max(1, hero.attack + (stars >= 4 ? random.Range(2, 6) : 0));
        hero.intelligence = Mathf.Max(1, hero.focus + (stars >= 4 ? random.Range(-2, 2) : 0));
        hero.resistance = Mathf.Max(1, hero.defense + (stars >= 4 ? random.Range(2, 6) : 0));

        // Uma pequena chance permite que um heroi de baixa estrela possua potencial excepcional.
        if (stars <= 2 && random.Chance(0.08f))
            hero.potential = Mathf.Clamp(hero.potential + random.Range(18, 31), 1, 100);

        int traitCount = 1 + (stars >= 3 ? 1 : 0) + (random.Chance(0.12f) ? 1 : 0);
        AddDistinctTraits(hero, traitCount);

        // Derive the deeper identity from the current roll without advancing the
        // campaign RNG again. Future summons therefore keep the saved sequence.
        HeroIdentityRules.InitializeGenerated(hero, random.State);
        AssignMagic(hero, summonTier);
        HeroSkillRules.ApplyMagicIdentity(hero);
        hero.isCombatant = !HeroIdentityRules.RollCivilianSpecialist(hero, unchecked(sequence * 104729 + random.State));
        hero.appearance = HeroIdentityRules.AppearanceFor(hero);
        hero.currentHealth = hero.maxHealth;
        hero.BindDefinition(definition);
        WorldIdentityRules.ResolveProcedural(GameSaveService.Current, hero);
        if (coherent) SummonCoherenceRules.Prepare(hero, summonTier, random.State);
        if (compose) ComposedIdentityRules.Install(hero,GameSaveService.Current);
        if (coherent) SummonCoherenceRules.Complete(hero);
        return hero;
    }

    HeroRole RollRole(SummonTier tier)
    {
        int magicChance = MagicChancePerTenThousand(tier);
        if (random.Range(0, 10000) < magicChance) return HeroRole.Arcanist;
        HeroRole[] mundane = { HeroRole.Vanguard, HeroRole.Guardian, HeroRole.Duelist, HeroRole.Ranger, HeroRole.Support };
        return mundane[random.Range(0, mundane.Length)];
    }

    public static int MagicChancePerTenThousand(SummonTier tier)
    {
        return tier == SummonTier.Premium ? 500 : tier == SummonTier.Advanced ? 150 : 0;
    }

    void AssignMagic(HeroInstance hero, SummonTier tier)
    {
        if (hero == null || hero.role != HeroRole.Arcanist) return;
        MagicAffinity[] schools = { MagicAffinity.Fire, MagicAffinity.Water, MagicAffinity.Wind, MagicAffinity.Earth,
            MagicAffinity.Support, MagicAffinity.Light, MagicAffinity.Shadow, MagicAffinity.Space };
        hero.magicAffinity = schools[random.Range(0, schools.Length)];
        hero.secondaryMagicAffinity = MagicAffinity.Telekinesis;
        int dualChance = tier == SummonTier.Premium ? 600 : 250;
        if (random.Range(0, 10000) < dualChance)
            hero.secondaryMagicAffinity = schools[random.Range(0, schools.Length)];
    }

    public void AvoidRepeatedName(HeroInstance hero, IList<HeroInstance> roster, int sequence)
    {
        if (hero == null || roster == null) return;
        if (hero.compositionVersion > 0) { ComposedIdentityRules.AvoidRepeatedName(hero,roster,GameSaveService.Current.worldSeed); return; }
        if (!string.IsNullOrEmpty(hero.worldCultureId)) { WorldIdentityRules.AvoidRepeatedName(hero,roster); return; }
        string[] pool = hero.gender == HeroGender.Feminino ? FemaleNames :
            hero.gender == HeroGender.Masculino ? MaleNames : NeutralNames;
        var usedGiven = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
        var usedFull = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
        foreach (HeroInstance other in roster)
        {
            if (other == null || string.IsNullOrWhiteSpace(other.displayName)) continue;
            usedFull.Add(other.displayName);
            string[] parts = other.displayName.Split(' ');
            if (parts.Length > 0) usedGiven.Add(parts[0]);
        }
        int start = (int)(unchecked((uint)(sequence * 17 + hero.visualSeed)) % (uint)pool.Length);
        string given = null;
        for (int i = 0; i < pool.Length; i++)
            if (!usedGiven.Contains(pool[(start + i) % pool.Length])) { given = pool[(start + i) % pool.Length]; break; }
        if (given == null) given = pool[start];
        int familyStart = (int)(unchecked((uint)(sequence * 29 + hero.visualSeed)) % (uint)FamilyNames.Length);
        for (int i = 0; i < FamilyNames.Length; i++)
        {
            string candidate = given + " " + FamilyNames[(familyStart + i) % FamilyNames.Length];
            if (!usedFull.Contains(candidate)) { hero.displayName = candidate; return; }
        }
    }

    private HeroGender RollGender()
    {
        int roll = random.Range(0, 100);
        if (roll < 48) return HeroGender.Feminino;
        if (roll < 96) return HeroGender.Masculino;
        return HeroGender.NaoBinario;
    }

    private void ApplyRoleBonuses(HeroInstance hero)
    {
        switch (hero.role)
        {
            case HeroRole.Vanguard:
                hero.maxHealth += 8;
                hero.attack += 3;
                break;
            case HeroRole.Guardian:
                hero.maxHealth += 14;
                hero.defense += 4;
                hero.agility -= 1;
                break;
            case HeroRole.Duelist:
                hero.attack += 3;
                hero.agility += 3;
                break;
            case HeroRole.Ranger:
                hero.agility += 2;
                hero.focus += 4;
                break;
            case HeroRole.Arcanist:
                hero.focus += 4;
                hero.willpower += 4;
                hero.maxHealth -= 6;
                break;
            case HeroRole.Support:
                hero.focus += 2;
                hero.willpower += 3;
                hero.defense += 1;
                break;
        }

        hero.maxHealth = Mathf.Max(1, hero.maxHealth);
        hero.agility = Mathf.Max(1, hero.agility);
    }

    private void AddDistinctTraits(HeroInstance hero, int count)
    {
        var used = new HashSet<string>();
        int safety = 0;

        while (used.Count < count && safety++ < 50)
        {
            TraitTemplate template = random.Pick(TraitPool);
            if (template == null || !used.Add(template.id))
                continue;

            int revealChance = 22 + hero.starGrade * 11;
            if (template.id == "hidden_genius") revealChance = 8 + hero.starGrade * 3;
            // Visibility must not consume extra campaign RNG for ordinary
            // traits, otherwise this presentation choice would alter future summons.
            bool revealed = template.id == "hidden_genius" ? random.Chance(revealChance / 100f) :
                StableRoll(hero.instanceId + ":" + template.id) < revealChance;
            hero.ApplyTrait(template.Create(revealed));
        }
    }

    static int StableRoll(string value)
    {
        unchecked
        {
            uint hash = 2166136261u;
            if (value != null) for (int i = 0; i < value.Length; i++) { hash ^= value[i]; hash *= 16777619u; }
            return (int)(hash % 100u);
        }
    }
}
