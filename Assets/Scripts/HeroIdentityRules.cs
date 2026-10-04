using System;
using System.Collections.Generic;

/// Persistent identity, growth and relationship rules. No Unity APIs or file writes.
public static class HeroIdentityRules
{
    public const int CurrentIdentityVersion = 10;
    public const int CurrentPersonProfileVersion = 3;
    public const int MinHeroStars = 1;
    public const int MaxGachaStars = 5;
    public const int MaxHeroStars = 7;

    public static int GachaStarsFromRarity(int rarityIndex)
    {
        return Math.Max(MinHeroStars, Math.Min(MaxGachaStars, rarityIndex + 1));
    }

    static readonly string[] Goals =
    {
        "proteger alguém que não conseguiu salvar em seu mundo",
        "provar que sua origem não determina seu valor",
        "encontrar um caminho de volta para casa",
        "tornar-se forte o bastante para escolher o próprio destino",
        "descobrir por que foi escolhido pelo Nexus",
        "construir uma nova família entre os invocados"
    };

    static readonly string[] Quirks =
    {
        "conta os passos antes de entrar em uma sala",
        "afina a arma quando está preocupado",
        "memoriza a posição de todas as saídas",
        "divide a comida antes de comer",
        "faz perguntas durante os piores momentos",
        "nunca dorme de costas para uma porta",
        "guarda pequenos objetos das missões",
        "dá nomes aos próprios equipamentos"
    };

    public static void UpgradeRoster(List<HeroInstance> heroes)
    {
        if (heroes == null) return;
        foreach (HeroInstance hero in heroes) UpgradeHero(hero);
    }

    public static void UpgradeHero(HeroInstance hero)
    {
        if (hero == null)
            return;
        if (hero.skills == null) hero.skills = new List<string>();
        if (hero.traits == null) hero.traits = new List<HeroTraitInstance>();
        if (hero.bonds == null) hero.bonds = new List<HeroBond>();
        if (hero.aptitudes == null) hero.aptitudes = new List<HeroAptitudeInstance>();
        if (hero.weaponAffinities == null) hero.weaponAffinities = new List<HeroWeaponAffinity>();
        if (hero.weaponPractice == null) hero.weaponPractice = new List<HeroWeaponPractice>();
        if (hero.missionHistory == null) hero.missionHistory = new List<HeroMissionRecord>();
        if (hero.healedInjuryHistory == null) hero.healedInjuryHistory = new List<string>();
        if (hero.mentalScars == null) hero.mentalScars = new List<string>();
        if (hero.masterDecisionHistory == null) hero.masterDecisionHistory = new List<string>();
        if (hero.receivedGiftIds == null) hero.receivedGiftIds = new List<string>();
        int seed = StableHash(hero.instanceId ?? hero.displayName ?? "hero");
        int loadedIdentityVersion = hero.identityVersion;
        int loadedPersonProfileVersion = hero.personProfileVersion;
        if (hero.identityVersion < 2)
        {
            // Stable assignment means opening an old save never consumes gacha RNG
            // and always gives the same identity to the same individual.
            var random = new DeterministicRandom(seed);
            hero.growthType = (HeroGrowthType)random.Range(0, 4);
            hero.drive = (HeroDrive)random.Range(0, 6);
            hero.tactic = PreferredTactic(hero.temperament, random.Range(0, 5));
            hero.personalGoal = Goals[random.Range(0, Goals.Length)];
            hero.quirk = Quirks[random.Range(0, Quirks.Length)];
            hero.courage = 35 + random.Range(0, 46);
            hero.teamwork = 30 + random.Range(0, 51);
            hero.growthRevealed = hero.missionsCompleted > 0 || hero.trainingSessions >= 3;
        }
        if (loadedIdentityVersion < 7)
        {
            hero.potentialRevealed = hero.missionsCompleted >= 2 || hero.trainingSessions >= 3;
            hero.profession = NormalizeProfession(hero.role, hero.profession, hero.starGrade, seed);
            if (!hero.isTutorialHero || string.IsNullOrWhiteSpace(hero.background) || BackgroundConflicts(hero.role, hero.background))
                hero.background = BackgroundFor(hero.role, hero.profession, seed);
        }
        // v0.20 temporarily assigned a role weapon to every unequipped hero.
        // Restore the intended rule: the save keeps no forged weapon equipped;
        // combat lends the same rusty sword to everyone.
        if (loadedIdentityVersion == 7 && string.IsNullOrEmpty(hero.equippedMainHandId))
        {
            hero.weapon = HeroWeapon.None;
            hero.weaponSlotVersion = 1;
        }
        if (hero.visualSeed == 0) hero.visualSeed = seed == 0 ? 0x13579BDF : seed;
        if (loadedIdentityVersion < 9)
        {
            hero.squadDuty = DefaultDuty(hero.role);
            hero.appearance = AppearanceFor(hero);
        }
        // Every pre-v0.27 roster entry remains a combatant. Only people
        // explicitly rolled by the new summoning rules may be civilian-only.
        if (loadedPersonProfileVersion < 3) hero.isCombatant = true;
        if (hero.awakeningName == null) hero.awakeningName = "";
        hero.starGrade = Math.Max(MinHeroStars, Math.Min(MaxHeroStars, hero.starGrade));
        EnsureCoreAttributes(hero);
        HeroSkillRules.Ensure(hero);
        HeroDevelopmentRules.Ensure(hero);
        MentalStateRules.UpgradeHero(hero);
        EnsurePersonProfile(hero, seed);
        HeroClassRules.Ensure(hero);
        hero.identityVersion = CurrentIdentityVersion;
    }

    public static void InitializeGenerated(HeroInstance hero, int identitySeed)
    {
        if (hero == null) return;
        hero.identityVersion = 0;
        // Mix the independent identity roll with the instance id. This is part of
        // the hero already generated and does not touch future campaign RNG.
        int mixed = unchecked(identitySeed ^ StableHash(hero.instanceId ?? "hero"));
        var random = new DeterministicRandom(mixed);
        hero.growthType = RollGrowth(random);
        hero.drive = (HeroDrive)random.Range(0, 6);
        hero.tactic = PreferredTactic(hero.temperament, random.Range(0, 5));
        hero.personalGoal = Goals[random.Range(0, Goals.Length)];
        hero.quirk = Quirks[random.Range(0, Quirks.Length)];
        hero.courage = 32 + random.Range(0, 57);
        hero.teamwork = 28 + random.Range(0, 61);
        hero.growthRevealed = false;
        hero.potentialRevealed = false;
        hero.visualSeed = mixed == 0 ? 0x13579BDF : mixed;
        if (hero.bonds == null) hero.bonds = new List<HeroBond>();
        hero.weapon = HeroWeapon.None;
        hero.weaponSlotVersion = 1;
        hero.profession = NormalizeProfession(hero.role, hero.profession, hero.starGrade, mixed);
        hero.background = BackgroundFor(hero.role, hero.profession, mixed);
        hero.squadDuty = DefaultDuty(hero.role);
        hero.appearance = AppearanceFor(hero);
        EnsureCoreAttributes(hero);
        HeroSkillRules.Ensure(hero);
        HeroDevelopmentRules.Ensure(hero);
        EnsurePersonProfile(hero, mixed);
        HeroClassRules.Refresh(hero);
        hero.identityVersion = CurrentIdentityVersion;
    }

    public static HeroSquadDuty DefaultDuty(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return HeroSquadDuty.Defender;
            case HeroRole.Support: return HeroSquadDuty.Support;
            case HeroRole.Ranger: return HeroSquadDuty.Ranged;
            case HeroRole.Arcanist: return HeroSquadDuty.Controller;
            case HeroRole.Duelist: return HeroSquadDuty.Striker;
            default: return HeroSquadDuty.Vanguard;
        }
    }

    public static string SquadDutyName(HeroSquadDuty duty)
    {
        switch (duty)
        {
            case HeroSquadDuty.Defender: return "Defensor";
            case HeroSquadDuty.Striker: return "Atacante";
            case HeroSquadDuty.Support: return "Suporte";
            case HeroSquadDuty.Scout: return "Batedor";
            case HeroSquadDuty.Ranged: return "Longo alcance";
            case HeroSquadDuty.Controller: return "Controle";
            default: return "Vanguarda";
        }
    }

    public static string AppearanceFor(HeroInstance hero)
    {
        if (hero == null) return "Aparência não registrada";
        if (hero.compositionVersion > 0 && ModularCharacterFactory.Supports(hero.race,hero.weapon,hero.offHandWeapon))
            return WorldGenerationRules.RaceName(hero.race)+". "+CharacterVisualProfile.Create(hero.visualSeed,hero.gender,hero.role,hero.starGrade).Describe(hero.armor);
        var random = new DeterministicRandom(hero.visualSeed == 0 ? 0x13579BDF : hero.visualSeed);
        int skin = random.Range(0, 6);
        int hair = random.Range(0, 8);
        random.Range(0, 1000); // variação exata da roupa usada pelo modelo
        random.Range(0, 2);
        int eyes = random.Range(0, 6);
        int style = random.Range(0, 4);
        string[] skins = { "pele clara", "pele dourada", "pele morena", "pele escura", "pele pêssego", "pele bronzeada" };
        string[] hairs = { "cabelo preto", "cabelo castanho", "cabelo loiro", "cabelo prateado", "cabelo azul-escuro", "cabelo vinho", "cabelo verde-azulado", "cabelo violeta" };
        string[] eyeColors = { "olhos azuis", "olhos verdes", "olhos violetas", "olhos âmbar", "olhos ciano", "olhos rubros" };
        string[] styles = { "curto em camadas", "longo", "arrepiado", "preso lateralmente" };
        string race = string.IsNullOrEmpty(hero.worldCultureId) ? WorldGenerationRules.RaceName(hero.race) : WorldIdentityRules.RaceLabel(hero);
        return race + " de " + skins[skin] + ", " + hairs[hair] + " " + styles[style] + " e " + eyeColors[eyes] + ".";
    }

    public static bool RollCivilianSpecialist(HeroInstance hero, int seed)
    {
        if (hero == null || hero.isTutorialHero || hero.starGrade >= 3) return false;
        string job = (hero.profession ?? "").ToLowerInvariant();
        bool usefulTrade = job.Contains("ferreir") || job.Contains("carpinteir") || job.Contains("cozinheir") ||
            job.Contains("padeir") || job.Contains("artesão") || job.Contains("estalajadeir") || job.Contains("mineir");
        if (!usefulTrade) return false;
        var random = new DeterministicRandom(unchecked(seed ^ hero.visualSeed ^ 0x4C1A11));
        return random.Range(0, 100) < (hero.starGrade == 1 ? 72 : 38);
    }

    public static void EnsureCoreAttributes(HeroInstance hero)
    {
        if (hero == null) return;
        // Old saves already contain balanced attack/defense/focus values. Use
        // them once as the migration source instead of rerolling the hero.
        if (hero.strength <= 0) hero.strength = Math.Max(1, hero.attack);
        if (hero.intelligence <= 0) hero.intelligence = Math.Max(1, hero.focus);
        if (hero.resistance <= 0) hero.resistance = Math.Max(1, hero.defense);
        hero.agility = Math.Max(1, hero.agility);
        hero.primarySkillLevel = Math.Max(1, hero.primarySkillLevel);
        // The memorial is intentionally fixed. Only the recorded cause changes.
        // Rewriting it also migrates randomized epitaphs from older saves.
        if (!hero.isAlive) hero.deathEpitaph = FixedDeathEpitaph(hero);
        if (!hero.isAlive && !string.IsNullOrWhiteSpace(hero.deathReason) && !hero.deathReason.StartsWith("Causa da morte"))
            hero.deathReason = "Causa da morte — " + hero.deathReason;
        if (!hero.isAlive && string.IsNullOrWhiteSpace(hero.deathReason))
            hero.deathReason = "Causa da morte — não registrada nos arquivos antigos do Nexus.";
    }

    public static string SkillLabel(HeroInstance hero)
    {
        if (hero == null) return "Nenhuma";
        HeroSkillRules.Ensure(hero);
        if (string.IsNullOrWhiteSpace(hero.primarySkillName)) return "Nenhuma";
        return hero.primarySkillName + " (Nvl. " + hero.primarySkillLevel + ")";
    }

    public static string EffectiveSkillLabel(HeroInstance hero)
    {
        if (hero == null) return "Nenhuma";
        HeroSkillRules.Ensure(hero);
        if (string.IsNullOrWhiteSpace(hero.primarySkillName)) return "Nenhuma";
        int effective = MentalStateRules.EffectiveSkillLevel(hero);
        return hero.primarySkillName + " (Nvl. " + effective + ")";
    }

    public static string SkillsText(HeroInstance hero, bool effective = false) => HeroSkillRules.ListText(hero, effective);

    public static string CompactSkillsText(HeroInstance hero, int maximum = 16, bool includeDescriptions = false)
    {
        if (hero == null || hero.abilities == null || hero.abilities.Count == 0) return "Nenhuma";
        maximum = Math.Max(1, Math.Min(32, maximum));
        var lines = new List<string>();
        int shown = 0;
        int valid = 0;
        foreach (HeroSkillInstance skill in hero.abilities)
            if (skill != null && !string.IsNullOrWhiteSpace(skill.displayName)) valid++;
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            if (skill == null || string.IsNullOrWhiteSpace(skill.displayName)) continue;
            if (shown >= maximum) break;
            shown++;
            string resource = !skill.activeCombat ? "PASSIVA" : skill.resourceType == SkillResourceType.Mana ?
                "ATIVA • MANA " + Math.Max(0, skill.manaCost) : "ATIVA • RECARGA";
            string line = "• " + skill.displayName + " (Nvl. " + Math.Max(1, skill.level) + ") [" + resource + "]";
            if (includeDescriptions && !string.IsNullOrWhiteSpace(skill.description)) line += "\n  " + skill.description;
            if (includeDescriptions && skill.assimilatedAbilityNames != null && skill.assimilatedAbilityNames.Count > 0)
                line += "\n  ↳ Integra: " + string.Join(" • ", skill.assimilatedAbilityNames.ToArray());
            lines.Add(line);
        }
        int hidden = Math.Max(0, valid - shown);
        if (hidden > 0) lines.Add("• … mais " + hidden + " combinação(ões); use filtros futuros para consultar a linhagem completa.");
        return lines.Count == 0 ? "Nenhuma" : string.Join("\n", lines.ToArray());
    }

    public static string FixedDeathEpitaph(HeroInstance hero)
    {
        if (hero == null) return "Um herói voltou para os braços da Deusa.\nSeu espírito de luta será lembrado para sempre.";
        string stars = hero.starGrade == 1 ? "1 estrela" : Math.Max(1, hero.starGrade) + " estrelas";
        return hero.displayName + "(" + stars + ") voltou para os braços da Deusa.\n" +
            "Seu espírito de luta será lembrado para sempre.";
    }

    public static int TotalStrength(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : MentalStateRules.Apply(hero, hero.strength + hero.equipmentStrengthBonus + WorldGenerationRules.RaceStrengthBonus(hero.race));
    }

    public static int TotalIntelligence(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : MentalStateRules.Apply(hero, hero.intelligence + hero.equipmentIntelligenceBonus + WorldGenerationRules.RaceIntelligenceBonus(hero.race));
    }

    public static int TotalResistance(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : MentalStateRules.Apply(hero, hero.resistance + hero.equipmentResistanceBonus + WorldGenerationRules.RaceResistanceBonus(hero.race));
    }

    public static int TotalAgility(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : MentalStateRules.Apply(hero, hero.agility + hero.equipmentAgilityBonus + WorldGenerationRules.RaceAgilityBonus(hero.race));
    }

    public static int MaximumStrength(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : Math.Max(1, hero.strength + hero.equipmentStrengthBonus + WorldGenerationRules.RaceStrengthBonus(hero.race));
    }

    public static int MaximumIntelligence(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : Math.Max(1, hero.intelligence + hero.equipmentIntelligenceBonus + WorldGenerationRules.RaceIntelligenceBonus(hero.race));
    }

    public static int MaximumResistance(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : Math.Max(1, hero.resistance + hero.equipmentResistanceBonus + WorldGenerationRules.RaceResistanceBonus(hero.race));
    }

    public static int MaximumAgility(HeroInstance hero)
    {
        EnsureCoreAttributes(hero);
        return hero == null ? 0 : Math.Max(1, hero.agility + hero.equipmentAgilityBonus + WorldGenerationRules.RaceAgilityBonus(hero.race));
    }

    static string InitialSkillName(HeroRole role, HeroWeapon weapon)
    {
        if (weapon == HeroWeapon.Bow || weapon == HeroWeapon.Crossbow || role == HeroRole.Ranger) return "Arquearia inferior";
        if (weapon == HeroWeapon.Spear) return "Lança inferior";
        if (weapon == HeroWeapon.ShortSpear) return "Lança curta inferior";
        if (weapon == HeroWeapon.Staff || role == HeroRole.Arcanist) return "Magia inferior";
        if (weapon == HeroWeapon.Mace || weapon == HeroWeapon.Warhammer) return "Armas de impacto inferior";
        if (weapon == HeroWeapon.Axe) return "Machados inferior";
        if (weapon == HeroWeapon.Shield || role == HeroRole.Guardian) return "Defesa com escudo inferior";
        if (weapon == HeroWeapon.Dagger) return "Adagas inferior";
        if (weapon == HeroWeapon.ShortSword) return "Espada curta inferior";
        if (weapon == HeroWeapon.LongSword) return "Espada longa inferior";
        if (role == HeroRole.Support) return "Suporte inferior";
        return "Esgrima inferior";
    }

    static HeroGrowthType RollGrowth(DeterministicRandom random)
    {
        int roll = random.Range(0, 100);
        if (roll < 42) return HeroGrowthType.Constant;
        if (roll < 57) return HeroGrowthType.Prodigy;
        if (roll < 77) return HeroGrowthType.LateBloomer;
        return HeroGrowthType.Specialist;
    }

    static HeroTactic PreferredTactic(HeroTemperament temperament, int fallback)
    {
        switch (temperament)
        {
            case HeroTemperament.Brave:
            case HeroTemperament.Ruthless: return HeroTactic.Aggressive;
            case HeroTemperament.Cautious: return HeroTactic.Defensive;
            case HeroTemperament.Compassionate: return HeroTactic.Supportive;
            case HeroTemperament.Curious: return HeroTactic.Opportunist;
            case HeroTemperament.Disciplined: return HeroTactic.Balanced;
            default: return (HeroTactic)fallback;
        }
    }

    public static int AdjustExperience(HeroInstance hero, int baseAmount)
    {
        if (hero == null || baseAmount <= 0) return 0;
        UpgradeHero(hero);
        int percent;
        switch (hero.growthType)
        {
            case HeroGrowthType.Prodigy: percent = 125; break;
            case HeroGrowthType.LateBloomer: percent = hero.level < 4 ? 80 : 140; break;
            case HeroGrowthType.Specialist: percent = 105; break;
            default: percent = 100; break;
        }
        return Math.Max(1, baseAmount * percent / 100);
    }

    public static string PotentialLabel(HeroInstance hero)
    {
        if (hero == null) return "desconhecido";
        if (hero.potentialRevealed) return hero.potential + "/100";
        int observed = Math.Max(1, Math.Min(5, 1 + (hero.level + hero.trainingSessions + hero.missionsCompleted) / 3));
        return new string('?', 3) + " • indícios " + observed + "/5";
    }

    public static string TalentLabel(HeroInstance hero)
    {
        if (hero == null || hero.traits == null || hero.traits.Count == 0) return "nenhum indício registrado";
        int revealed = 0;
        foreach (HeroTraitInstance trait in hero.traits) if (trait != null && trait.isRevealed) revealed++;
        int hidden = Math.Max(0, hero.traits.Count - revealed);
        return revealed + " conhecido(s)" + (hidden > 0 ? " • " + hidden + " sinal(is) não identificado(s)" : "");
    }

    public static int DisciplineScore(HeroInstance hero)
    {
        if (hero == null) return 0;
        int value = hero.teamwork / 2 + hero.missionsCompleted * 2;
        if (hero.temperament == HeroTemperament.Disciplined) value += 35;
        if (hero.temperament == HeroTemperament.Rebellious) value -= 18;
        return Math.Max(0, Math.Min(100, value));
    }

    public static int LeadershipScore(HeroInstance hero, bool partyLeader = false)
    {
        if (hero == null) return 0;
        int value = hero.courage / 3 + hero.teamwork / 3 + hero.missionsCompleted * 3 + (partyLeader ? 20 : 0);
        if (hero.temperament == HeroTemperament.Disciplined || hero.temperament == HeroTemperament.Compassionate) value += 10;
        return Math.Max(0, Math.Min(100, value));
    }

    public static void EnsurePersonProfile(HeroInstance hero, int seed)
    {
        if (hero == null) return;
        if (hero.aptitudes == null) hero.aptitudes = new List<HeroAptitudeInstance>();
        if (hero.weaponAffinities == null) hero.weaponAffinities = new List<HeroWeaponAffinity>();
        if (hero.missionHistory == null) hero.missionHistory = new List<HeroMissionRecord>();
        if (hero.healedInjuryHistory == null) hero.healedInjuryHistory = new List<string>();
        if (hero.mentalScars == null) hero.mentalScars = new List<string>();
        if (hero.masterDecisionHistory == null) hero.masterDecisionHistory = new List<string>();
        if (hero.personProfileVersion >= CurrentPersonProfileVersion) return;

        var random = new DeterministicRandom(unchecked(seed ^ 0x5A17C3));
        string[] fears =
        {
            "ser abandonado em outro mundo", "falhar quando alguém depender dele", "fogo fora de controle",
            "lugares fechados sem rota de fuga", "corrupção mágica", "perder a própria identidade"
        };
        hero.fear = fears[random.Range(0, fears.Length)];
        hero.motivation = string.IsNullOrWhiteSpace(hero.personalGoal) ?
            "construir uma vida que ainda lhe pertença" : hero.personalGoal;
        if (hero.personProfileVersion < 1)
        {
            hero.leaderTrust = Math.Max(0, Math.Min(100, hero.teamwork / 2 + hero.trust / 2 + hero.starGrade * 3));
            // Recognition of the summoning contract grows sharply with rarity.
            // One-star civilians often arrive confused; exceptional summons
            // understand the Nexus and begin with more confidence in its Master.
            hero.summoningAcceptance = Math.Max(5, Math.Min(95, 5 + hero.starGrade * 14 + random.Range(-5, 9)));
            hero.masterApproval = Math.Max(0, Math.Min(100, 6 + hero.starGrade * 10 + hero.trust / 3 + random.Range(-6, 7)));
            hero.lastMasterDecision = "Ainda observa as decisões do Mestre.";

            AddProfessionAptitudes(hero, hero.profession, random);
            AddAffinity(hero, HeroWeapon.Sword, 38 + random.Range(0, 29), true);
            HeroWeapon preferred = PreferredWeapon(hero.role, random.Range(0, 3));
            if (preferred != HeroWeapon.Sword)
                AddAffinity(hero, preferred, 48 + random.Range(0, 38), hero.missionsCompleted >= 2);
            HeroWeapon uncertain = (HeroWeapon)(1 + random.Range(0, 12));
            if (uncertain != HeroWeapon.Sword && uncertain != preferred)
                AddAffinity(hero, uncertain, 25 + random.Range(0, 66), false);
        }
        else
        {
            // Migration preserves approval already earned, while adding the
            // missing understanding of the summoning contract.
            hero.summoningAcceptance = Math.Max(hero.summoningAcceptance,
                Math.Max(5, Math.Min(95, 8 + hero.starGrade * 13)));
            hero.masterApproval = Math.Max(hero.masterApproval, Math.Min(75, 4 + hero.starGrade * 8));
        }
        hero.personProfileVersion = CurrentPersonProfileVersion;
    }

    static void AddProfessionAptitudes(HeroInstance hero, string profession, DeterministicRandom random)
    {
        string job = string.IsNullOrWhiteSpace(profession) ? "aldeão" : profession.ToLowerInvariant();
        if (job.Contains("fazendeir")) AddAptitude(hero, HeroAptitudeType.Farming, "Agricultura", 1 + random.Range(0, 3));
        else if (job.Contains("caçador") || job.Contains("batedor") || job.Contains("patrulheiro"))
        { AddAptitude(hero, HeroAptitudeType.Hunting, "Caça", 1 + random.Range(0, 3)); AddAptitude(hero, HeroAptitudeType.Butchery, "Desossa", 1); AddAptitude(hero, HeroAptitudeType.Scouting, "Reconhecimento", 1); }
        else if (job.Contains("padeir") || job.Contains("cozinheir") || job.Contains("estalajadeir"))
            AddAptitude(hero, HeroAptitudeType.Cooking, "Alimentação", 1 + random.Range(0, 3));
        else if (job.Contains("carpinteir") || job.Contains("lenhador"))
            AddAptitude(hero, HeroAptitudeType.Carpentry, "Carpintaria", 1 + random.Range(0, 3));
        else if (job.Contains("ferreir")) AddAptitude(hero, HeroAptitudeType.Smithing, "Ferraria", 1 + random.Range(0, 3));
        else if (job.Contains("mineir")) AddAptitude(hero, HeroAptitudeType.Mining, "Mineração", 1 + random.Range(0, 3));
        else if (job.Contains("pastor")) AddAptitude(hero, HeroAptitudeType.AnimalHandling, "Manejo de animais", 1 + random.Range(0, 3));
        else if (job.Contains("herbal") || job.Contains("curandeir") || job.Contains("médic"))
            AddAptitude(hero, HeroAptitudeType.Herbalism, "Herbalismo", 1 + random.Range(0, 3));
        else if (job.Contains("artes")) AddAptitude(hero, HeroAptitudeType.Crafting, "Artesanato", 1 + random.Range(0, 3));
        else AddAptitude(hero, HeroAptitudeType.Logistics, "Rotina de base", 1 + random.Range(0, 2));
    }

    static void AddAptitude(HeroInstance hero, HeroAptitudeType type, string name, int level)
    {
        if (hero.aptitudes.Exists(value => value != null && value.type == type)) return;
        hero.aptitudes.Add(new HeroAptitudeInstance { type = type, displayName = name, level = Math.Max(1, level), isRevealed = true });
    }

    static void AddAffinity(HeroInstance hero, HeroWeapon weapon, int affinity, bool revealed)
    {
        if (hero.weaponAffinities.Exists(value => value != null && value.weapon == weapon)) return;
        hero.weaponAffinities.Add(new HeroWeaponAffinity
        { weapon = weapon, affinity = Math.Max(0, Math.Min(100, affinity)), isRevealed = revealed });
    }

    static HeroWeapon PreferredWeapon(HeroRole role, int variant)
    {
        switch (role)
        {
            case HeroRole.Guardian: return variant == 0 ? HeroWeapon.Shield : HeroWeapon.Spear;
            case HeroRole.Duelist: return variant == 0 ? HeroWeapon.ShortSword : HeroWeapon.Dagger;
            case HeroRole.Ranger: return variant == 0 ? HeroWeapon.Crossbow : HeroWeapon.Bow;
            case HeroRole.Arcanist: return HeroWeapon.Staff;
            case HeroRole.Support: return variant == 0 ? HeroWeapon.Mace : HeroWeapon.Staff;
            default: return variant == 0 ? HeroWeapon.Axe : HeroWeapon.LongSword;
        }
    }

    public static string AptitudesText(HeroInstance hero)
    {
        if (hero == null) return "Nenhuma conhecida";
        UpgradeHero(hero);
        var parts = new List<string>();
        foreach (HeroAptitudeInstance aptitude in hero.aptitudes)
            if (aptitude != null && aptitude.isRevealed)
                parts.Add(aptitude.displayName + " " + aptitude.level);
        return parts.Count == 0 ? "Nenhuma conhecida" : string.Join(" • ", parts);
    }

    public static string WeaponAffinitiesText(HeroInstance hero)
    {
        if (hero == null) return "Não avaliado";
        UpgradeHero(hero);
        var parts = new List<string>();
        int hidden = 0;
        foreach (HeroWeaponAffinity affinity in hero.weaponAffinities)
        {
            if (affinity == null) continue;
            if (!affinity.isRevealed) { hidden++; continue; }
            parts.Add(CampaignRules.WeaponName(affinity.weapon) + " " + AffinityBand(affinity.affinity));
        }
        if (hidden > 0) parts.Add(hidden + " afinidade(s) não identificada(s)");
        return parts.Count == 0 ? "Não avaliado" : string.Join(" • ", parts);
    }

    static string AffinityBand(int value) => value >= 80 ? "excelente" : value >= 60 ? "boa" : value >= 40 ? "regular" : "baixa";

    public static int CivilProductionPercent(HeroInstance hero, HeroAptitudeType type)
    {
        if (hero == null) return 0;
        UpgradeHero(hero);
        HeroAptitudeInstance aptitude = hero.aptitudes.Find(value => value != null && value.type == type);
        return aptitude == null ? 0 : Math.Min(20, 3 + aptitude.level * 3);
    }

    public static void RecordMission(HeroInstance hero, MissionRun run, CombatUnit unit, bool won)
    {
        if (hero == null || run == null || unit == null) return;
        UpgradeHero(hero);
        hero.missionHistory.Add(new HeroMissionRecord
        {
            floor = run.floor,
            missionType = MissionObjectiveRules.Name(run.objectiveType),
            outcome = won ? "Concluída" : run.phase == MissionPhase.Retreated ? "Retirada" : "Fracasso",
            enemiesDefeated = unit.kills,
            note = unit.hp <= 0 ? "Foi abatido e recuperado pelo Nexus." : MissionObjectiveRules.OptionalOutcome(run)
        });
        while (hero.missionHistory.Count > 20) hero.missionHistory.RemoveAt(0);
    }

    public static void RecordMasterDecision(HeroInstance hero, string decision, int approvalDelta)
    {
        if (hero == null || string.IsNullOrWhiteSpace(decision)) return;
        UpgradeHero(hero);
        hero.masterApproval = Math.Max(0, Math.Min(100, hero.masterApproval + approvalDelta));
        hero.lastMasterDecision = decision + (approvalDelta > 0 ? " Foi bem recebida." : approvalDelta < 0 ? " Gerou desconfiança." : " Continua sendo avaliada.");
        hero.masterDecisionHistory.Add(hero.lastMasterDecision);
        while (hero.masterDecisionHistory.Count > 12) hero.masterDecisionHistory.RemoveAt(0);
    }

    public static void RecordHealedInjury(HeroInstance hero, int floor, string injury)
    {
        if (hero == null || string.IsNullOrWhiteSpace(injury)) return;
        UpgradeHero(hero);
        hero.healedInjuryHistory.Add("Andar " + floor + " — " + injury + " (corpo restaurado pelo Nexus)");
        while (hero.healedInjuryHistory.Count > 12) hero.healedInjuryHistory.RemoveAt(0);
    }

    public static void AddMentalScar(HeroInstance hero, string scar)
    {
        if (hero == null || string.IsNullOrWhiteSpace(scar)) return;
        UpgradeHero(hero);
        if (!hero.mentalScars.Contains(scar)) hero.mentalScars.Add(scar);
        while (hero.mentalScars.Count > 8) hero.mentalScars.RemoveAt(0);
    }

    public static string BackgroundFor(HeroRole role, string profession, int seed)
    {
        string job = string.IsNullOrWhiteSpace(profession) ? "sobrevivente" : profession.ToLowerInvariant();
        if (job.Contains("curandeir") || job.Contains("herbal") || job.Contains("médic") || job.Contains("sacerd"))
            return "tratava viajantes feridos e aprendeu a manter pessoas vivas longe de qualquer hospital";
        if (job.Contains("fazendeir")) return "cultivava uma pequena propriedade e defendia a colheita com as ferramentas disponíveis";
        if (job.Contains("caçador")) return "caçava para alimentar sua aldeia, conhecendo rastros, desossa e conservação de carne";
        if (job.Contains("padeir")) return "mantinha um forno comunitário e sabia transformar provisões escassas em alimento para muitos";
        if (job.Contains("carpinteir")) return "construía casas, reparava carroças e conhecia a madeira antes de conhecer a guerra";
        if (job.Contains("mercenário iniciante")) return "havia acabado de aceitar seu primeiro contrato e ainda não aprendera a esconder o medo";
        if (job.Contains("lenhador")) return "vivia do corte de madeira e transformou força de ofício em instinto de sobrevivência";
        if (job.Contains("mineir")) return "trabalhava sob a terra e aprendeu a resistir a desabamentos e jornadas sem luz";
        if (job.Contains("pescador") || job.Contains("marinheiro")) return "sobreviveu a tempestades e aprendeu a ler perigo antes que ele se aproximasse";
        if (job.Contains("cozinheir") || job.Contains("estalajadeir")) return "cuidava de viajantes e sabia manter um grupo alimentado sob pressão";
        string[][] byRole =
        {
            new[] { "protegia caravanas em estradas hostis", "serviu na linha de frente de uma milícia sem recursos", "sobreviveu lutando para abrir rotas de fuga" },
            new[] { "guardava uma muralha que nunca recebia reforços", "protegia civis durante cercos prolongados", "aprendeu a sustentar posições quando todos recuavam" },
            new[] { "lutava em duelos para pagar uma dívida", "caçava criminosos em vielas apertadas", "sobreviveu confiando em velocidade e precisão" },
            new[] { "era batedor de uma companhia desaparecida", "caçava feras nas fronteiras de seu mundo", "mapeava trilhas antes da passagem das caravanas" },
            new[] { "estudava ruínas arcanas antes de ser levado pelo Nexus", "catalogava fenômenos mágicos proibidos", "aprendeu magia copiando fragmentos de grimórios" },
            new[] { "cuidava dos feridos de uma coluna de refugiados", "viajava entre aldeias oferecendo tratamento", "mantinha companheiros vivos com recursos improvisados" }
        };
        string[] values = byRole[Math.Max(0, Math.Min(byRole.Length - 1, (int)role))];
        return values[(int)(unchecked((uint)seed) % (uint)values.Length)];
    }

    static bool BackgroundConflicts(HeroRole role, string background)
    {
        string value = background.ToLowerInvariant();
        if ((value.Contains("curandeir") || value.Contains("tratava") || value.Contains("feridos")) && role != HeroRole.Support) return true;
        if ((value.Contains("batedor") || value.Contains("patrulheiro")) && role != HeroRole.Ranger) return true;
        if ((value.Contains("ruína") || value.Contains("ruina") || value.Contains("mago")) && role != HeroRole.Arcanist) return true;
        return false;
    }

    static string NormalizeProfession(HeroRole role, string profession, int stars, int seed)
    {
        if (string.IsNullOrWhiteSpace(profession)) return HeroSkillRules.ProfessionFor(role, stars, seed);
        string value = profession.ToLowerInvariant();
        bool healer = value.Contains("curandeir") || value.Contains("médic") || value.Contains("sacerd");
        bool arcane = value.Contains("mago") || value.Contains("astrólogo");
        bool ranged = value.Contains("batedor") || value.Contains("patrulheiro") || stars > 1 && value.Contains("caçador");
        if (healer && role != HeroRole.Support || arcane && role != HeroRole.Arcanist || ranged && role != HeroRole.Ranger)
            return HeroSkillRules.ProfessionFor(role, Math.Max(3, stars), seed);
        return profession;
    }

    public static int TeamDefenseBonus(HeroInstance hero, IReadOnlyList<HeroInstance> party)
    {
        if (hero == null || party == null || party.Count < 2) return 0;
        UpgradeHero(hero);
        int total = 0, count = 0;
        foreach (HeroInstance ally in party)
        {
            if (ally == null || ally.instanceId == hero.instanceId) continue;
            HeroBond bond = FindBond(hero, ally.instanceId);
            if (bond != null) { total += Math.Max(0, bond.affinity - bond.rivalry); count++; }
        }
        return count == 0 ? 0 : Math.Min(3, total / count / 20);
    }

    public static int TeamAttackBonus(HeroInstance hero, IReadOnlyList<HeroInstance> party)
    {
        return Math.Min(3, PositiveRelationshipAverage(hero, party) / 28);
    }

    public static int TeamFocusBonus(HeroInstance hero, IReadOnlyList<HeroInstance> party)
    {
        return Math.Min(2, PositiveRelationshipAverage(hero, party) / 35);
    }

    public static string FriendshipBonusText(IReadOnlyList<HeroInstance> party)
    {
        if (party == null || party.Count < 2) return "AMIZADE • sem vínculos ativos";
        int affinity = 0, rivalry = 0, pairs = 0;
        for (int i = 0; i < party.Count; i++)
            for (int j = i + 1; j < party.Count; j++)
            {
                HeroBond bond = FindBond(party[i], party[j] == null ? null : party[j].instanceId);
                if (bond == null) continue;
                affinity += bond.affinity; rivalry += bond.rivalry; pairs++;
            }
        if (pairs == 0) return "AMIZADE • nova equipe; vínculos crescem em missões e no Nexus";
        int net = Math.Max(0, (affinity - rivalry) / pairs);
        return "AMIZADE • vínculo médio " + net + "/100 • bônus de ataque/foco/resistência aplicado individualmente";
    }

    static int PositiveRelationshipAverage(HeroInstance hero, IReadOnlyList<HeroInstance> party)
    {
        if (hero == null || party == null || party.Count < 2) return 0;
        int total = 0, count = 0;
        foreach (HeroInstance ally in party)
        {
            if (ally == null || ally.instanceId == hero.instanceId) continue;
            HeroBond bond = FindBond(hero, ally.instanceId);
            if (bond == null) continue;
            total += Math.Max(0, bond.affinity - bond.rivalry); count++;
        }
        return count == 0 ? 0 : total / count;
    }

    public static void RecordSharedExpedition(List<HeroInstance> participants, bool won, int solidarityBonus)
    {
        if (participants == null) return;
        HeroInstance leader = participants.Find(value => value != null);
        for (int i = 0; i < participants.Count; i++)
        {
            HeroInstance hero = participants[i];
            if (hero == null) continue;
            UpgradeHero(hero);
            if (leader != null && hero != leader)
            {
                int trustChange = won ? 2 + Math.Max(0, solidarityBonus) : hero.temperament == HeroTemperament.Rebellious ? -3 : -1;
                if (leader.temperament == HeroTemperament.Compassionate || leader.temperament == HeroTemperament.Disciplined) trustChange++;
                hero.leaderTrust = Math.Max(0, Math.Min(100, hero.leaderTrust + trustChange));
            }
            hero.growthRevealed |= won || hero.trainingSessions >= 3;
            hero.potentialRevealed |= hero.missionsCompleted >= 2 || hero.trainingSessions >= 3;
            for (int j = i + 1; j < participants.Count; j++)
            {
                HeroInstance ally = participants[j];
                if (ally == null) continue;
                UpgradeHero(ally);
                int affinity = (won ? 4 : 1) + Math.Max(0, solidarityBonus);
                if (hero.drive == HeroDrive.Loyalty || ally.drive == HeroDrive.Loyalty) affinity++;
                int rivalry = hero.drive == HeroDrive.Ambition && ally.drive == HeroDrive.Ambition ? 1 : 0;
                UpdateBond(hero, ally.instanceId, affinity, rivalry);
                UpdateBond(ally, hero.instanceId, affinity, rivalry);
            }
        }
    }

    static void UpdateBond(HeroInstance hero, string targetId, int affinity, int rivalry)
    {
        HeroBond bond = FindBond(hero, targetId);
        if (bond == null)
        {
            bond = new HeroBond { targetHeroId = targetId };
            hero.bonds.Add(bond);
        }
        bond.affinity = Math.Min(100, bond.affinity + Math.Max(0, affinity));
        bond.rivalry = Math.Min(100, bond.rivalry + Math.Max(0, rivalry));
        bond.sharedMissions++;
    }

    public static HeroBond FindBond(HeroInstance hero, string targetId)
    {
        if (hero == null || hero.bonds == null || string.IsNullOrEmpty(targetId)) return null;
        return hero.bonds.Find(bond => bond != null && bond.targetHeroId == targetId);
    }

    public static void RecordNexusInteraction(HeroInstance first, HeroInstance second, int affinity, int rivalry)
    {
        if (first == null || second == null || first.instanceId == second.instanceId) return;
        UpgradeHero(first); UpgradeHero(second);
        UpdateBondWithoutMission(first, second.instanceId, affinity, rivalry);
        UpdateBondWithoutMission(second, first.instanceId, affinity, rivalry);
    }

    static void UpdateBondWithoutMission(HeroInstance hero, string targetId, int affinity, int rivalry)
    {
        HeroBond bond = FindBond(hero, targetId);
        if (bond == null)
        {
            bond = new HeroBond { targetHeroId = targetId };
            hero.bonds.Add(bond);
        }
        bond.affinity = Math.Min(100, bond.affinity + Math.Max(0, affinity));
        bond.rivalry = Math.Min(100, bond.rivalry + Math.Max(0, rivalry));
    }

    public static string GrowthName(HeroGrowthType value)
    {
        switch (value)
        {
            case HeroGrowthType.Prodigy: return "Prodígio";
            case HeroGrowthType.LateBloomer: return "Despertar tardio";
            case HeroGrowthType.Specialist: return "Especialista";
            default: return "Constante";
        }
    }

    public static string DriveName(HeroDrive value)
    {
        return new[] { "Dever", "Sobrevivência", "Ambição", "Lealdade", "Liberdade", "Descoberta" }[(int)value];
    }

    public static string TacticName(HeroTactic value)
    {
        return new[] { "Agressiva", "Equilibrada", "Defensiva", "Oportunista", "Protetora" }[(int)value];
    }

    static int StableHash(string text)
    {
        unchecked
        {
            uint hash = 2166136261u;
            for (int i = 0; i < text.Length; i++) { hash ^= text[i]; hash *= 16777619u; }
            return (int)(hash == 0 ? 0x6D2B79F5u : hash);
        }
    }
}
