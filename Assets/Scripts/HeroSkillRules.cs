using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Persistent multi-skill model. Every summoned ability starts at level one;
/// synthesis can inherit one ability and records how its lineage may evolve.
/// </summary>
public static class HeroSkillRules
{
    public const int CurrentVersion = 8;

    static readonly string[] CivilianProfessions =
    {
        "Fazendeiro", "Caçador", "Padeiro", "Carpinteiro", "Mercenário iniciante", "Lenhador",
        "Mineiro", "Pastor", "Pescador", "Carregador", "Artesão", "Cozinheiro",
        "Mensageiro", "Estalajadeiro", "Novato", "Aldeão"
    };

    static readonly string[][] ApprenticeProfessionsByRole =
    {
        new[] { "Recruta", "Lutador de rua", "Lenhador da milícia" },
        new[] { "Escudeiro", "Guarda novato", "Aprendiz de sentinela" },
        new[] { "Espadachim aprendiz", "Caçador de recompensas novato", "Lutador de rua" },
        new[] { "Caçador aprendiz", "Batedor", "Patrulheiro novato" },
        new[] { "Aprendiz de mago", "Escriba arcano", "Alquimista aprendiz" },
        new[] { "Herbalista", "Curandeiro aprendiz", "Socorrista de campanha" }
    };

    static readonly string[][] ProfessionsByRole =
    {
        new[] { "Soldado", "Mercenário", "Fazendeiro", "Lenhador" },
        new[] { "Cavaleiro", "Guarda de muralha", "Ferreiro", "Sentinela" },
        new[] { "Espadachim", "Cavaleiro errante", "Duelista", "Caçador de recompensas" },
        new[] { "Caçador", "Batedor", "Patrulheiro", "Pastor das fronteiras" },
        new[] { "Aprendiz de mago", "Escriba", "Alquimista", "Astrólogo" },
        new[] { "Curandeiro", "Sacerdote", "Herbalista", "Médico de campanha" }
    };

    public static void Ensure(HeroInstance hero)
    {
        if (hero == null) return;
        int stableSeed = StableHash(hero.instanceId ?? hero.displayName);
        if (string.IsNullOrWhiteSpace(hero.profession))
            hero.profession = ProfessionFor(hero.role, hero.starGrade, stableSeed);
        if (hero.abilities == null) hero.abilities = new List<HeroSkillInstance>();
        if (hero.synthesisTendencies == null) hero.synthesisTendencies = new List<string>();
        if (hero.skills == null) hero.skills = new List<string>();

        if (hero.skillGenerationVersion < CurrentVersion)
        {
            // Old campaigns keep the skills they already owned. A truly empty
            // list is generated once; zero skills is a valid persistent result.
            if (hero.abilities.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(hero.primarySkillName))
                    Add(hero, hero.primarySkillName, Math.Max(1, hero.primarySkillLevel), "Domínio", hero.profession);
                foreach (string legacy in hero.skills)
                    if (!string.IsNullOrWhiteSpace(legacy) && !Has(hero, legacy))
                        Add(hero, legacy, 1, "Técnica", hero.profession);
            }
            if (hero.abilities.Count == 0) GenerateInitialSkills(hero, stableSeed);
            foreach (HeroSkillInstance existing in hero.abilities)
            {
                if (existing == null || existing.inheritedBySynthesis || existing.category != "Domínio") continue;
                if (existing.displayName.IndexOf("Combate desarmado", StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    hero.role == HeroRole.Support && existing.displayName.IndexOf("Controle mágico", StringComparison.CurrentCultureIgnoreCase) >= 0)
                    existing.displayName = ProfessionMastery(hero, existing.displayName.IndexOf("superior", StringComparison.CurrentCultureIgnoreCase) >= 0 ?
                        "superior" : existing.displayName.IndexOf("intermedi", StringComparison.CurrentCultureIgnoreCase) >= 0 ? "intermediária" : "inferior");
            }
            // Earlier versions stored civilian work as if it were a combat
            // ability. Those competencies now live in hero.aptitudes.
            for (int i = hero.abilities.Count - 1; i >= 0; i--)
                if (IsCivilAbility(hero.abilities[i]))
                {
                    hero.skills.Remove(hero.abilities[i].displayName);
                    hero.abilities.RemoveAt(i);
                }
            RepairFalseImpactShieldFusion(hero);
            hero.skillGenerationVersion = CurrentVersion;
        }

        for (int i = hero.abilities.Count - 1; i >= 0; i--)
        {
            HeroSkillInstance skill = hero.abilities[i];
            if (skill == null || string.IsNullOrWhiteSpace(skill.displayName)) { hero.abilities.RemoveAt(i); continue; }
            skill.level = Math.Max(1, skill.level);
            if (string.IsNullOrWhiteSpace(skill.skillId)) skill.skillId = SkillId(skill.displayName, i);
            if (string.IsNullOrWhiteSpace(skill.category)) skill.category = "Técnica";
            if (string.IsNullOrWhiteSpace(skill.lineage)) skill.lineage = hero.profession;
            EnsureAssimilatedNames(skill);
            if (skill.category == "Habilidade ativa" || skill.category == "Despertar" || skill.category == "Ascensão") skill.activeCombat = true;
            ConfigureResource(hero, skill);
            ConfigureTimedEffect(skill);
            if (string.IsNullOrWhiteSpace(skill.description)) skill.description = DescriptionFor(skill.displayName, hero.role, skill.activeCombat);
            else if (skill.category != null && skill.category.IndexOf("Combinação", StringComparison.OrdinalIgnoreCase) >= 0 &&
                skill.description.IndexOf("seus efeitos dependem", StringComparison.OrdinalIgnoreCase) >= 0)
                skill.description = "Integra os princípios nomeados em " + skill.displayName +
                    "; a técnica exige que arma, posição e condição mental sejam compatíveis com ambos os fundamentos.";
            if (!hero.skills.Contains(skill.displayName)) hero.skills.Add(skill.displayName);
        }
        RemoveDuplicates(hero);
        EnforceCapacity(hero);
        if (hero.abilities.Count > 0)
        {
            hero.primarySkillName = hero.abilities[0].displayName;
            hero.primarySkillLevel = hero.abilities[0].level;
        }
        else
        {
            hero.primarySkillName = null;
            hero.primarySkillLevel = 1;
        }
    }

    public static void GenerateInitialSkills(HeroInstance hero, int seed)
    {
        if (hero == null) return;
        if (string.IsNullOrWhiteSpace(hero.profession)) hero.profession = ProfessionFor(hero.role, hero.starGrade, seed);
        hero.abilities = new List<HeroSkillInstance>();
        hero.skills = new List<string>();
        var random = new DeterministicRandom(unchecked(seed ^ hero.starGrade * 104729));
        int skillCount = InitialSkillCount(hero.starGrade, random);
        hero.skillGenerationVersion = CurrentVersion;
        if (skillCount <= 0)
        {
            hero.primarySkillName = null;
            hero.primarySkillLevel = 1;
            return;
        }
        string tier = hero.starGrade >= 5 ? "superior" : hero.starGrade >= 3 ? "intermediária" : "inferior";
        bool readyAbility = hero.starGrade >= 4 || hero.starGrade <= 1 && random.Range(0, 100) < 20;
        Add(hero, readyAbility ? RoleActiveName(hero.role) : ProfessionMastery(hero, tier), 1,
            readyAbility ? "Habilidade ativa" : "Domínio", hero.profession, readyAbility);
        if (skillCount >= 2) Add(hero, hero.starGrade >= 3 ? "Lógica de combate" : RoleFoundation(hero.role), 1, "Conhecimento", hero.profession);
        if (skillCount >= 3) Add(hero, MentalityName(hero.profession), 1, "Mentalidade", hero.profession);
        if (skillCount >= 4) Add(hero, SignaturePotential(hero.role), 1, "Potencial", hero.profession);
        hero.primarySkillName = hero.abilities[0].displayName;
        hero.primarySkillLevel = 1;
    }

    public static void ApplySummonLevelRoll(HeroInstance hero, int seed, SummonTier tier)
    {
        if (hero == null) return;
        Ensure(hero);
        var random = new DeterministicRandom(seed);
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            if (skill == null) continue;
            int levelTwo = tier == SummonTier.Premium ? 600 : tier == SummonTier.Advanced ? 280 : 90;
            int levelThree = tier == SummonTier.Premium ? 35 : tier == SummonTier.Advanced ? 12 : 2;
            int roll = random.Range(0, 10000);
            skill.level = roll < levelThree ? 3 : roll < levelTwo ? 2 : 1;
        }
        if (hero.abilities.Count > 0) hero.primarySkillLevel = hero.abilities[0].level;
    }

    // Birth-only: retain the original count, levels and active/passive rolls,
    // but rebuild their identities after a banner/class/weapon was resolved.
    public static void RealignSummonSkills(HeroInstance hero, HeroWeapon discipline)
    {
        if (hero == null || hero.abilities == null) return;
        var previous = new List<HeroSkillInstance>(hero.abilities);
        hero.abilities.Clear(); hero.skills.Clear();
        for (int i = 0; i < previous.Count; i++)
        {
            var old = previous[i];
            string category = i == 0 ? old.activeCombat ? "Habilidade ativa" : "Domínio" :
                i == 1 ? "Conhecimento" : i == 2 ? "Mentalidade" : "Potencial";
            Add(hero, SummonSkillName(hero, discipline, i, old.activeCombat), old.level, category, hero.profession, old.activeCombat);
        }
        hero.primarySkillName = null;
        hero.primarySkillLevel = 1;
        Ensure(hero);
        ApplyMagicIdentity(hero);
    }

    static string SummonSkillName(HeroInstance h, HeroWeapon discipline, int slot, bool active)
    {
        if (slot == 0)
        {
            if (active) return RoleActiveName(h.role);
            string tier = h.starGrade >= 5 ? "superior" : h.starGrade >= 3 ? "intermediária" : "inferior";
            return h.role == HeroRole.Support ? "Primeiros socorros " + tier : MasteryName(discipline, h.role, tier);
        }
        if (slot == 1) return h.starGrade >= 3 ? "Lógica de combate" : RoleFoundation(h.role);
        return slot == 2 ? MentalityName(h.profession) : SignaturePotential(h.role);
    }

    public static bool SummonSkillCompatible(HeroInstance h, HeroWeapon discipline, int slot, HeroSkillInstance skill)
    {
        if (skill == null) return false;
        string expected = SummonSkillName(h, discipline, slot, skill.activeCombat);
        if (h.role == HeroRole.Arcanist)
        {
            string lower = expected.ToLowerInvariant();
            if (lower.Contains("arcano") || lower.Contains("mágic"))
            {
                string school = MagicName(h.magicAffinity), original = expected;
                expected = expected.Replace("arcana", school).Replace("arcano", school).Replace("mágico", school).Replace("mágica", school);
                if (expected == original) expected += " • " + school;
            }
        }
        return skill.displayName == expected && (!skill.activeCombat || slot == 0);
    }

    public static void ApplyMagicIdentity(HeroInstance hero)
    {
        if (hero == null || hero.role != HeroRole.Arcanist || hero.magicAffinity == MagicAffinity.None) return;
        Ensure(hero);
        string school = MagicName(hero.magicAffinity);
        for (int i = 0; i < hero.abilities.Count; i++)
        {
            HeroSkillInstance skill = hero.abilities[i];
            if (skill == null) continue;
            string oldName = skill.displayName ?? "";
            string lower = oldName.ToLowerInvariant();
            if (!lower.Contains("arcano") && !lower.Contains("mágic")) continue;
            hero.skills.Remove(oldName);
            skill.displayName = oldName.Replace("arcana", school).Replace("arcano", school).Replace("mágico", school).Replace("mágica", school);
            if (skill.displayName == oldName) skill.displayName = oldName + " • " + school;
            skill.description = MagicDescription(hero.magicAffinity, skill.activeCombat);
            if (!hero.skills.Contains(skill.displayName)) hero.skills.Add(skill.displayName);
        }
        if (hero.abilities.Count > 0)
        { hero.primarySkillName = hero.abilities[0].displayName; hero.primarySkillLevel = hero.abilities[0].level; }
    }

    public static string MagicName(MagicAffinity affinity)
    {
        switch (affinity)
        {
            case MagicAffinity.Fire: return "de fogo";
            case MagicAffinity.Water: return "de água";
            case MagicAffinity.Wind: return "de vento";
            case MagicAffinity.Earth: return "de terra";
            case MagicAffinity.Support: return "de suporte";
            case MagicAffinity.Light: return "de luz";
            case MagicAffinity.Shadow: return "de sombra";
            case MagicAffinity.Space: return "espacial";
            case MagicAffinity.Telekinesis: return "telecinético";
            default: return "arcano";
        }
    }

    static string MagicDescription(MagicAffinity affinity, bool active)
    {
        string effect;
        switch (affinity)
        {
            case MagicAffinity.Fire: effect = "concentra calor e combustão para romper defesa, com risco de exaustão"; break;
            case MagicAffinity.Water: effect = "redireciona água e pressão para controlar espaço e amortecer impactos"; break;
            case MagicAffinity.Wind: effect = "comprime correntes de ar para alcance, deslocamento e cortes rápidos"; break;
            case MagicAffinity.Earth: effect = "molda solo e pedra para impacto, cobertura e contenção"; break;
            case MagicAffinity.Support: effect = "reforça temporariamente corpo, percepção ou recuperação dos aliados"; break;
            case MagicAffinity.Light: effect = "condensa luz para precisão, proteção e ruptura de sombras"; break;
            case MagicAffinity.Shadow: effect = "distorce percepção e presença para criar aberturas táticas"; break;
            case MagicAffinity.Space: effect = "encurta pequenas distâncias e altera trajetórias dentro de limites seguros"; break;
            default: effect = "move objetos próximos por força mental básica"; break;
        }
        return (active ? "Técnica ativa que " : "Conhecimento passivo que ") + effect + ".";
    }

    static int InitialSkillCount(int stars, DeterministicRandom random)
    {
        int roll = random.Range(0, 1000);
        if (stars <= 1) return roll < 75 ? 1 : 0;                 // 7,5%
        if (stars == 2) return roll < 90 ? 2 : roll < 610 ? 1 : 0;
        if (stars == 3) return roll < 300 ? 2 : roll < 880 ? 1 : 0;
        if (stars == 4) return roll < 300 ? 3 : 2;              // sempre 2–3
        return roll < 250 ? 4 : roll < 900 ? 3 : 2;             // ★5: 2–4
    }

    public static void AddAbility(HeroInstance hero, string name, string category, string lineage)
    {
        if (hero == null || string.IsNullOrWhiteSpace(name)) return;
        Ensure(hero);
        if (HasLearned(hero, name)) return;
        Add(hero, name, 1, category, lineage, category == "Despertar" || category == "Ascensão");
        var created=hero.abilities.Find(skill=>skill!=null && string.Equals(skill.displayName,name,StringComparison.CurrentCultureIgnoreCase));
        if(created!=null) GameEventBus.Publish(new SkillAwakened(hero.instanceId,created.skillId));
    }

    public static void AddDevelopedAbility(HeroInstance hero, string name, string category, string lineage, string development)
    {
        if (hero == null || string.IsNullOrWhiteSpace(name)) return;
        Ensure(hero);
        if (HasLearned(hero, name)) return;
        Add(hero, name, 1, category, lineage, false);
        HeroSkillInstance created = hero.abilities.Find(skill => skill != null &&
            string.Equals(skill.displayName, name, StringComparison.CurrentCultureIgnoreCase));
        if (created != null)
        {
            created.developmentTendency = development;
            created.description = DescriptionFor(name, hero.role, false);
            GameEventBus.Publish(new SkillAwakened(hero.instanceId, created.skillId));
        }
    }

    public static int SkillCapacity(HeroInstance hero)
    {
        return hero == null ? 0 : Math.Max(10, Math.Min(40, 5 + Math.Max(1, hero.starGrade) * 5));
    }

    public static bool CanLearn(HeroInstance hero)
    {
        Ensure(hero);
        return hero != null && hero.abilities.Count < SkillCapacity(hero);
    }

    public static HeroSkillInstance FuseAbilities(HeroInstance hero, HeroSkillInstance first, HeroSkillInstance second,
        string name, string category, string lineage, string development, string description, int depth, string signature)
    {
        if (hero == null || first == null || second == null || first == second || string.IsNullOrWhiteSpace(name)) return null;
        Ensure(hero);
        if (!hero.abilities.Contains(first) || !hero.abilities.Contains(second)) return null;
        hero.abilities.Remove(first);
        hero.abilities.Remove(second);
        if (hero.skills != null)
        {
            hero.skills.Remove(first.displayName);
            hero.skills.Remove(second.displayName);
        }
        Add(hero, name, Math.Max(first.level, second.level), category, lineage,
            first.activeCombat || second.activeCombat);
        HeroSkillInstance result = hero.abilities.Find(value => value != null &&
            string.Equals(value.displayName, name, StringComparison.CurrentCultureIgnoreCase));
        if (result != null)
        {
            result.developmentTendency = development;
            result.description = description;
            result.fusionDepth = Math.Max(1, depth);
            result.fusionSignature = signature;
            result.assimilatedAbilityNames = MergeAssimilatedNames(first, second);
            result.activeCombat = first.activeCombat || second.activeCombat;
            result.resourceType = first.resourceType == SkillResourceType.Mana || second.resourceType == SkillResourceType.Mana ?
                SkillResourceType.Mana : result.activeCombat ? SkillResourceType.Cooldown : SkillResourceType.Passive;
            result.manaCost = result.resourceType == SkillResourceType.Mana ? Math.Max(10, (first.manaCost + second.manaCost) / 2) : 0;
            result.cooldownSeconds = result.activeCombat ? Math.Max(4f, (first.cooldownSeconds + second.cooldownSeconds) * 0.5f) : 0f;
        }
        RemoveDuplicates(hero);
        EnforceCapacity(hero);
        return result;
    }

    public static bool HasAbility(HeroInstance hero, string name)
    {
        Ensure(hero);
        if (hero != null && hero.compositionVersion > 0) return HasLearned(hero,name);
        return Has(hero, name);
    }

    /// <summary>
    /// Returns true when the discipline is visible or has already been
    /// consumed by a combined skill. Development systems use this gate so a
    /// sword proficiency cannot reappear after becoming sword-and-shield.
    /// </summary>
    public static bool HasLearnedAbility(HeroInstance hero, string name)
    {
        Ensure(hero);
        return HasLearned(hero, name);
    }

    public static bool TryCombineCompatibleSkills(HeroInstance hero, out string message)
    {
        message = "";
        if (hero == null) return false;
        Ensure(hero);
        return SkillCombinationRules.TryCombineAll(hero, out message);
    }

    // Kept as a compatibility alias for saves/tests from v0.25. The underlying
    // implementation now evaluates the complete recipe catalog.
    public static bool TryCombineWeaponProficiencies(HeroInstance hero, out string message) =>
        TryCombineCompatibleSkills(hero, out message);

    public static int InheritanceChance(HeroInstance receiver, HeroInstance donor)
    {
        if (receiver == null || donor == null) return 0;
        int chance = 4 + donor.starGrade * 2 + Math.Max(0, Math.Min(5, receiver.potential / 20));
        if (receiver.role == donor.role) chance += 3;
        return Math.Max(5, Math.Min(25, chance));
    }

    public static int TraitInheritanceChance(HeroInstance receiver, HeroInstance donor)
    {
        if (receiver == null || donor == null) return 0;
        int chance = 2 + donor.starGrade + Math.Max(0, Math.Min(3, receiver.potential / 33));
        if (receiver.temperament == donor.temperament) chance += 2;
        return Math.Max(3, Math.Min(15, chance));
    }

    public static bool TryInherit(HeroInstance receiver, HeroInstance donor, int seed, bool guaranteed,
        out HeroSkillInstance inherited, out int chance, int facilityChanceBonus = 0)
    {
        inherited = null;
        chance = Math.Max(0, Math.Min(40, InheritanceChance(receiver, donor) + Math.Max(0, facilityChanceBonus)));
        if (receiver == null || donor == null) return false;
        Ensure(receiver); Ensure(donor);
        if (receiver.abilities.Count >= SkillCapacity(receiver)) return false;
        var candidates = new List<HeroSkillInstance>();
        foreach (HeroSkillInstance skill in donor.abilities)
            if (skill != null && !HasLearned(receiver, skill.displayName) && IsRelevantFor(receiver, skill)) candidates.Add(skill);
        var random = new DeterministicRandom(unchecked(seed ^ StableHash(receiver.instanceId) ^ StableHash(donor.instanceId)));
        if (!guaranteed && random.Range(0, 100) >= chance) return false;
        bool selfDevelopment = candidates.Count == 0 || random.Range(0, 100) < 35;
        HeroSkillInstance source = selfDevelopment ? null : candidates[random.Range(0, candidates.Count)];
        string developedName = selfDevelopment ? SelfDevelopmentName(receiver) : source.displayName;
        if (HasLearned(receiver, developedName)) return false;
        string tendency = selfDevelopment ? "Despertada pela reação do próprio recipiente à Síntese." :
            DevelopmentTendency(source.displayName, donor.profession);
        inherited = new HeroSkillInstance
        {
            skillId = "synthesis_" + unchecked((uint)(seed ^ StableHash(developedName))).ToString("x8"),
            displayName = developedName,
            level = 1,
            category = selfDevelopment ? "Desenvolvimento por Síntese" : source.category,
            lineage = selfDevelopment ? receiver.profession : donor.profession,
            inheritedBySynthesis = !selfDevelopment,
            inheritedFromHero = selfDevelopment ? null : donor.displayName,
            developmentTendency = tendency,
            description = selfDevelopment ? DescriptionFor(developedName, receiver.role, false) : source.description,
            activeCombat = !selfDevelopment && source.activeCombat
        };
        if (!selfDevelopment && source.composition != null && source.composition.version > 0)
        {
            inherited.composition = UnityEngine.JsonUtility.FromJson<ComposedSkillEffect>(UnityEngine.JsonUtility.ToJson(source.composition));
            inherited.fusionDepth = source.fusionDepth; inherited.fusionSignature = source.fusionSignature;
            inherited.assimilatedAbilityNames = new List<string>(source.assimilatedAbilityNames);
            inherited.resourceType = source.resourceType; inherited.manaCost = source.manaCost; inherited.cooldownSeconds = source.cooldownSeconds;
        }
        receiver.abilities.Add(inherited);
        if (!receiver.skills.Contains(inherited.displayName)) receiver.skills.Add(inherited.displayName);
        if (!string.IsNullOrWhiteSpace(tendency) && !receiver.synthesisTendencies.Contains(tendency))
            receiver.synthesisTendencies.Add(tendency);
        string combination;
        if (SkillCombinationRules.TryCombineAll(receiver, out combination) && !string.IsNullOrWhiteSpace(combination))
            receiver.synthesisTendencies.Add(combination);
        return true;
    }

    static bool IsRelevantFor(HeroInstance receiver, HeroSkillInstance skill)
    {
        if (receiver == null || skill == null) return false;
        string value = (skill.displayName ?? "").ToLowerInvariant();
        if (value.Contains("esgrima") || value.Contains("espada"))
            return receiver.weapon == HeroWeapon.Sword || receiver.weapon == HeroWeapon.ShortSword || receiver.weapon == HeroWeapon.LongSword || receiver.weapon == HeroWeapon.None;
        if (value.Contains("escudo")) return receiver.offHandWeapon == HeroWeapon.Shield || receiver.weapon == HeroWeapon.Shield || receiver.role == HeroRole.Guardian;
        if (value.Contains("arco") || value.Contains("disparo")) return receiver.role == HeroRole.Ranger || receiver.weapon == HeroWeapon.Bow || receiver.weapon == HeroWeapon.Crossbow;
        if (value.Contains("mág") || value.Contains("arcano")) return receiver.role == HeroRole.Arcanist || receiver.role == HeroRole.Support || receiver.weapon == HeroWeapon.Staff;
        if (skill.activeCombat) return receiver.role == donorRoleFallback(skill, receiver.role);
        return true;
    }

    static HeroRole donorRoleFallback(HeroSkillInstance skill, HeroRole fallback) => fallback;

    static string SelfDevelopmentName(HeroInstance receiver)
    {
        HeroWeapon weapon = receiver.weapon == HeroWeapon.None ? HeroWeapon.Sword : receiver.weapon;
        if (receiver.role == HeroRole.Arcanist) return "Condensação arcana básica";
        if (receiver.role == HeroRole.Support) return "Leitura vital básica";
        if (receiver.offHandWeapon == HeroWeapon.Shield && (weapon == HeroWeapon.Sword || weapon == HeroWeapon.ShortSword || weapon == HeroWeapon.LongSword))
            return "Postura de espada e escudo básica";
        return MasteryName(weapon, receiver.role, "básica");
    }

    public static bool TryInheritTrait(HeroInstance receiver, HeroInstance donor, int seed,
        out HeroTraitInstance inherited, out int chance, int facilityChanceBonus = 0)
    {
        inherited = null;
        chance = Math.Max(0, Math.Min(25, TraitInheritanceChance(receiver, donor) + Math.Max(0, facilityChanceBonus)));
        if (receiver == null || donor == null) return false;
        HeroIdentityRules.UpgradeHero(receiver);
        HeroIdentityRules.UpgradeHero(donor);
        var candidates = new List<HeroTraitInstance>();
        foreach (HeroTraitInstance trait in donor.traits)
        {
            if (trait == null || string.IsNullOrWhiteSpace(trait.displayName)) continue;
            bool duplicate = receiver.traits.Exists(existing => existing != null &&
                (string.Equals(existing.traitId, trait.traitId, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(existing.displayName, trait.displayName, StringComparison.CurrentCultureIgnoreCase)));
            if (!duplicate) candidates.Add(trait);
        }
        if (candidates.Count == 0) return false;
        var random = new DeterministicRandom(unchecked(seed ^ StableHash(receiver.instanceId) ^ StableHash(donor.instanceId) ^ 0x72A17));
        if (random.Range(0, 100) >= chance) return false;
        HeroTraitInstance source = candidates[random.Range(0, candidates.Count)];
        inherited = new HeroTraitInstance
        {
            traitId = "synthesis_" + (source.traitId ?? "trait") + "_" + unchecked((uint)seed).ToString("x8"),
            displayName = source.displayName,
            description = source.description + " Herdado de " + donor.displayName + " pela Síntese.",
            isRevealed = source.isRevealed,
            maxHealthModifier = source.maxHealthModifier,
            attackModifier = source.attackModifier,
            defenseModifier = source.defenseModifier,
            agilityModifier = source.agilityModifier,
            focusModifier = source.focusModifier,
            willpowerModifier = source.willpowerModifier,
            potentialModifier = source.potentialModifier
        };
        receiver.ApplyTrait(inherited);
        return true;
    }

    public static string ListText(HeroInstance hero, bool effective = false)
    {
        if (hero == null) return "Nenhuma";
        Ensure(hero);
        var text = new StringBuilder();
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            if (text.Length > 0) text.AppendLine();
            int level = effective ? MentalStateRules.Apply(hero, skill.level) : skill.level;
            text.Append("• ").Append(skill.composition != null && skill.composition.version > 0 ? ComposedSkillRules.Name(skill.composition,false) : skill.displayName).Append(" (Nvl. ").Append(Math.Max(1, level)).Append(')');
            if (!string.IsNullOrWhiteSpace(skill.developmentTendency))
                text.AppendLine().Append("  ").Append(skill.developmentTendency);
            if (!string.IsNullOrWhiteSpace(skill.description))
                text.AppendLine().Append("  ").Append(ResourceTag(skill)).Append(' ').Append(skill.composition != null && skill.composition.version > 0 ? ComposedSkillRules.Describe(skill,false) : skill.description);
        }
        return text.Length == 0 ? "Nenhuma" : text.ToString();
    }

    public static string SynthesisPreview(HeroInstance receiver, HeroInstance donor)
    {
        if (receiver == null || donor == null) return "Escolha base e material.";
        Ensure(receiver); Ensure(donor);
        HeroSkillInstance candidate = donor.abilities.Find(skill => skill != null && !HasLearned(receiver, skill.displayName));
        HeroTraitInstance possibleTrait = donor.traits.Find(trait => trait != null && !receiver.traits.Exists(existing => existing != null &&
            (string.Equals(existing.traitId, trait.traitId, StringComparison.OrdinalIgnoreCase) ||
             string.Equals(existing.displayName, trait.displayName, StringComparison.CurrentCultureIgnoreCase))));
        string possible = candidate == null ? "nenhuma técnica nova compatível" : candidate.displayName + " (Nvl. 1)";
        string trait = possibleTrait == null ? "nenhum traço novo compatível" :
            possibleTrait.isRevealed ? possibleTrait.displayName : "característica não identificada";
        return "Resultado raro: habilidade " + InheritanceChance(receiver, donor) + "% (herdar " + possible +
            " quando compatível, ou desenvolver uma técnica própria coerente com " + receiver.role + ") • traço " +
            TraitInheritanceChance(receiver, donor) + "% (" + trait + "). Linhagem: " + donor.profession + ".";
    }

    static void Add(HeroInstance hero, string name, int level, string category, string lineage, bool activeCombat = false)
    {
        if (string.IsNullOrWhiteSpace(name) || HasLearned(hero, name) || hero.abilities.Count >= SkillCapacity(hero)) return;
        var skill = new HeroSkillInstance { skillId = SkillId(name, hero.abilities.Count), displayName = name,
            level = Math.Max(1, level), category = category, lineage = lineage, activeCombat = activeCombat,
            description = DescriptionFor(name, hero.role, activeCombat) };
        ConfigureResource(hero, skill);
        ConfigureTimedEffect(skill);
        hero.abilities.Add(skill);
        if (!hero.skills.Contains(name)) hero.skills.Add(name);
    }

    static void ConfigureResource(HeroInstance hero, HeroSkillInstance skill)
    {
        if (skill == null) return;
        if (skill.composition != null && skill.composition.version > 0) return;
        if (!skill.activeCombat)
        {
            skill.resourceType = SkillResourceType.Passive;
            skill.manaCost = 0;
            skill.cooldownSeconds = 0;
            return;
        }
        string value = (skill.displayName ?? "").ToLowerInvariant();
        bool magical = hero != null && (hero.role == HeroRole.Arcanist || hero.role == HeroRole.Support) ||
            value.Contains("arcano") || value.Contains("cura") || value.Contains("vital") || value.Contains("mág");
        skill.resourceType = magical ? SkillResourceType.Mana : SkillResourceType.Cooldown;
        skill.manaCost = magical ? Math.Max(10, skill.manaCost <= 0 ? 20 : skill.manaCost) : 0;
        skill.cooldownSeconds = skill.cooldownSeconds <= 0 ? (magical ? 8f : 6f) : skill.cooldownSeconds;
    }

    static void ConfigureTimedEffect(HeroSkillInstance skill)
    {
        if (skill == null) return;
        if (skill.composition != null && skill.composition.version > 0) return;
        string value = (skill.displayName ?? "").ToLowerInvariant();
        if (value.Contains("berserk") || value.Contains("fúria de sobrevivência"))
        {
            if (skill.durationSeconds <= 0) skill.durationSeconds = 9f + Math.Min(4, Math.Max(1, skill.level));
            if (string.IsNullOrWhiteSpace(skill.afterEffectName)) skill.afterEffectName = "Exaustão da Fúria";
            if (skill.afterEffectDurationSeconds <= 0) skill.afterEffectDurationSeconds = 6f;
            if (skill.afterEffectPenaltyPercent <= 0) skill.afterEffectPenaltyPercent = 24;
            skill.description = "Eleva o poder ofensivo por " + skill.durationSeconds.ToString("0") +
                "s ao custo de Sanidade; depois causa " + skill.afterEffectName + " por " +
                skill.afterEffectDurationSeconds.ToString("0") + "s (-" + skill.afterEffectPenaltyPercent + "% de eficiência).";
        }
    }

    static string ResourceTag(HeroSkillInstance skill)
    {
        if (skill == null || !skill.activeCombat || skill.resourceType == SkillResourceType.Passive) return "[PASSIVA]";
        return skill.resourceType == SkillResourceType.Mana ? "[ATIVA • MANA " + skill.manaCost + "]" : "[ATIVA • RECARGA]";
    }

    static bool Has(HeroInstance hero, string name)
    {
        return hero != null && hero.abilities != null && hero.abilities.Exists(skill => skill != null &&
            string.Equals(skill.displayName, name, StringComparison.CurrentCultureIgnoreCase));
    }

    static bool HasLearned(HeroInstance hero, string name)
    {
        if (string.IsNullOrWhiteSpace(name) || hero == null || hero.abilities == null) return false;
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            if (skill == null) continue;
            if (string.Equals(skill.displayName, name, StringComparison.CurrentCultureIgnoreCase)) return true;
            EnsureAssimilatedNames(skill);
            if (skill.assimilatedAbilityNames != null && skill.assimilatedAbilityNames.Exists(value =>
                string.Equals(value, name, StringComparison.CurrentCultureIgnoreCase))) return true;
        }
        return false;
    }

    static void EnsureAssimilatedNames(HeroSkillInstance skill)
    {
        if (skill == null) return;
        if (skill.assimilatedAbilityNames == null) skill.assimilatedAbilityNames = new List<string>();
        if (skill.fusionDepth <= 0 || skill.assimilatedAbilityNames.Count > 0 || string.IsNullOrWhiteSpace(skill.lineage)) return;
        // v0.32 and older recorded the two source names in lineage. Recover
        // that data once so existing campaigns receive the duplicate fix.
        string[] legacySources = skill.lineage.Split(new[] { " + " }, StringSplitOptions.RemoveEmptyEntries);
        if (legacySources.Length < 2) return;
        foreach (string source in legacySources)
        {
            string value = source.Trim();
            if (!string.IsNullOrWhiteSpace(value) && !skill.assimilatedAbilityNames.Exists(existing =>
                string.Equals(existing, value, StringComparison.CurrentCultureIgnoreCase)))
                skill.assimilatedAbilityNames.Add(value);
        }
    }

    static List<string> MergeAssimilatedNames(HeroSkillInstance first, HeroSkillInstance second)
    {
        var result = new List<string>();
        AppendAssimilated(result, first);
        AppendAssimilated(result, second);
        return result;
    }

    static void AppendAssimilated(List<string> target, HeroSkillInstance source)
    {
        if (target == null || source == null) return;
        EnsureAssimilatedNames(source);
        AddAssimilatedName(target, source.displayName);
        if (source.assimilatedAbilityNames == null) return;
        foreach (string name in source.assimilatedAbilityNames) AddAssimilatedName(target, name);
    }

    static void AddAssimilatedName(List<string> target, string name)
    {
        if (string.IsNullOrWhiteSpace(name) || target.Exists(value =>
            string.Equals(value, name, StringComparison.CurrentCultureIgnoreCase))) return;
        target.Add(name.Trim());
    }

    static void RepairFalseImpactShieldFusion(HeroInstance hero)
    {
        if (hero == null || hero.abilities == null) return;
        for (int i = hero.abilities.Count - 1; i >= 0; i--)
        {
            HeroSkillInstance fused = hero.abilities[i];
            if (fused == null || !string.Equals(fused.displayName, "Bastião de impacto básico", StringComparison.CurrentCultureIgnoreCase)) continue;
            EnsureAssimilatedNames(fused);
            bool hasShieldSource = fused.assimilatedAbilityNames.Exists(name =>
                name.IndexOf("escudo", StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                name.IndexOf("bastião", StringComparison.CurrentCultureIgnoreCase) >= 0);
            bool hasDuelSource = fused.assimilatedAbilityNames.Exists(name =>
                name.IndexOf("duelo", StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                name.IndexOf("esgrima", StringComparison.CurrentCultureIgnoreCase) >= 0);
            if (hasShieldSource || !hasDuelSource) continue;

            var restored = new List<string>(fused.assimilatedAbilityNames);
            hero.abilities.RemoveAt(i);
            if (hero.skills != null) hero.skills.Remove(fused.displayName);
            foreach (string name in restored)
            {
                if (string.IsNullOrWhiteSpace(name) || Has(hero, name)) continue;
                string category = name.IndexOf("impacto", StringComparison.CurrentCultureIgnoreCase) >= 0 ?
                    "Proficiência de arma" : "Técnica";
                Add(hero, name, Math.Max(1, fused.level), category, "Técnica restaurada da assimilação corrigida", false);
            }
        }
    }

    public static string ProfessionFor(HeroRole role, int stars, int seed)
    {
        var random = new DeterministicRandom(unchecked(seed ^ stars * 3571));
        if (stars <= 1 && random.Range(0, 100) < 88)
            return CivilianProfessions[random.Range(0, CivilianProfessions.Length)];
        if (stars == 2 && random.Range(0, 100) < 68)
        {
            string[] apprentices = ApprenticeProfessionsByRole[Math.Max(0, Math.Min(ApprenticeProfessionsByRole.Length - 1, (int)role))];
            return apprentices[random.Range(0, apprentices.Length)];
        }
        int roleIndex = Math.Max(0, Math.Min(ProfessionsByRole.Length - 1, (int)role));
        string[] values = ProfessionsByRole[roleIndex];
        int index = random.Range(0, values.Length);
        return values[index];
    }

    static string MasteryName(HeroWeapon weapon, HeroRole role, string tier)
    {
        switch (EquipmentTaxonomyRules.Family(weapon))
        {
            case WeaponFamily.Bow: return "Arquearia " + tier;
            case WeaponFamily.Crossbow: return "Domínio de bestas " + tier;
            case WeaponFamily.Firearm: return "Pontaria com armas de fogo " + tier;
            case WeaponFamily.Polearm: return "Domínio de armas de haste " + tier;
            case WeaponFamily.Staff: return "Controle mágico " + tier;
            case WeaponFamily.Impact: return "Armas de impacto " + tier;
            case WeaponFamily.Axe: return "Domínio de machado " + tier;
            case WeaponFamily.Shield: return "Defesa com escudo " + tier;
            case WeaponFamily.Dagger: return "Domínio de adagas " + tier;
            case WeaponFamily.Thrown: return "Arremesso de precisão " + tier;
            case WeaponFamily.Sword: return "Esgrima " + tier;
            default: return role == HeroRole.Arcanist ? "Controle mágico " + tier : "Fundamentos de combate " + tier;
        }
    }

    static string ProfessionMastery(HeroInstance hero, string tier)
    {
        if (hero.role == HeroRole.Support) return "Primeiros socorros " + tier;
        if (hero.role == HeroRole.Arcanist) return "Controle mágico " + tier;
        if (hero.weapon != HeroWeapon.None) return MasteryName(hero.weapon, hero.role, tier);
        // An unequipped person enters combat with the Nexus' rusty sword. A
        // civilian profession remains an aptitude and never becomes a power.
        return MasteryName(HeroWeapon.Sword, hero.role, tier);
    }

    static bool IsCivilAbility(HeroSkillInstance skill)
    {
        if (skill == null || string.IsNullOrWhiteSpace(skill.displayName)) return false;
        string value = skill.displayName.ToLowerInvariant();
        return value.Contains("agricultura") || value.Contains("machado utilitário") ||
            value.Contains("ofício de mineração") || value.Contains("manejo de animais") ||
            value.Contains("pesca ") || value.StartsWith("pesca") || value.Contains("culinária") ||
            value.Contains("artesanato");
    }

    static string RoleFoundation(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return "Postura defensiva";
            case HeroRole.Duelist: return "Leitura de duelo";
            case HeroRole.Ranger: return "Mira controlada";
            case HeroRole.Arcanist: return "Fundamentos arcanos";
            case HeroRole.Support: return "Primeiros socorros";
            default: return "Instinto de batalha";
        }
    }

    static string RoleActiveName(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return "Bastião instintivo";
            case HeroRole.Duelist: return "Estocada precisa";
            case HeroRole.Ranger: return "Tiro preciso";
            case HeroRole.Arcanist: return "Explosão arcana";
            case HeroRole.Support: return "Socorro de campanha";
            default: return "Impacto de vanguarda";
        }
    }

    public static HeroSkillInstance ActiveSkill(HeroInstance hero)
    {
        if (hero == null) return null;
        Ensure(hero);
        return hero.abilities.Find(skill => skill != null && skill.activeCombat);
    }

    public static HeroSkillInstance UsableActiveSkill(HeroInstance hero)
    {
        HeroSkillInstance skill = ActiveSkill(hero);
        if (skill == null) return null;
        WeaponFamily family = EquipmentTaxonomyRules.Family(hero.weapon);
        if (hero.role == HeroRole.Ranger && family != WeaponFamily.Bow && family != WeaponFamily.Crossbow &&
            family != WeaponFamily.Firearm && family != WeaponFamily.Thrown) return null;
        return skill;
    }

    public static string DescriptionFor(string name, HeroRole role, bool active)
    {
        string value = string.IsNullOrWhiteSpace(name) ? "" : name.ToLowerInvariant();
        if (!active)
        {
            if (value.Contains("esgrima")) return "Treino passivo com espadas; melhora a leitura de golpes, mas não cria uma técnica ativa.";
            if (value.Contains("arque") || value.Contains("besta") || value.Contains("pontaria")) return "Conhecimento passivo de armas de disparo; aumenta foco e alcance quando a categoria compatível está equipada.";
            if (value.Contains("lança") || value.Contains("haste")) return "Treino passivo de distância segura e controle com lanças, naginatas, alabardas e outras armas de haste.";
            if (value.Contains("machado")) return "Maestria compartilhada pela família dos machados; converte controle e experiência em ataque quando um machado compatível está equipado.";
            if (value.Contains("impacto")) return "Maestria compartilhada por maças, martelos, mangual e outras armas contundentes; reforça ataque e leitura do impacto.";
            if (value.Contains("escudo")) return "Treino passivo de guarda; exige escudo para ser aproveitado plenamente.";
            if (value.Contains("socorros")) return "Conhecimento médico que melhora decisões de suporte e recuperação.";
            if (value.Contains("mágic") || value.Contains("arcano")) return "Conhecimento arcano passivo, dependente do foco e da experiência do herói.";
            if (value.Contains("caça") || value.Contains("rastrea")) return "Lê pegadas, vento e hábitos da presa; aumenta a eficiência ao localizar fauna e pontos vulneráveis durante a caça.";
            if (value.Contains("coleta") || value.Contains("extração")) return "Reconhece veios, fibras e partes aproveitáveis, reduzindo perdas ao extrair materiais no campo.";
            if (value.Contains("compostura") || value.Contains("sangue frio")) return "Estabiliza respiração e julgamento sob terror, retardando a perda de sanidade sem eliminar o medo.";
            if (value.Contains("dor") || value.Contains("sobreviv")) return "Permite agir apesar de ferimentos graves, mas não impede sangramento nem substitui tratamento.";
            if (value.Contains("fúria") || value.Contains("berserk")) return "Converte sanidade e autopreservação em força momentânea; o colapso mental posterior continua sendo um risco.";
            return "Disciplina passiva formada pela experiência do herói; seus benefícios dependem da situação, atributos e equipamento compatíveis.";
        }
        switch (role)
        {
            case HeroRole.Guardian: return "Ergue a guarda por quatro segundos e protege os aliados próximos.";
            case HeroRole.Support: return "Restaura vida do aliado ferido mais próximo dentro do alcance.";
            case HeroRole.Arcanist: return "Explode energia arcana no alvo e atinge inimigos próximos.";
            case HeroRole.Ranger: return "Dispara contra um alvo distante; requer arma de disparo equipada para funcionar.";
            case HeroRole.Duelist: return "Executa uma estocada concentrada contra um alvo em alcance corpo a corpo.";
            default: return "Golpeia com a arma equipada e espalha o impacto entre inimigos próximos.";
        }
    }

    /// <summary>
    /// Converts learned passive disciplines into combat numbers. The text is
    /// explanatory; this method is the authoritative gameplay effect.
    /// </summary>
    public static void ApplyPassiveCombatEffects(HeroInstance hero, ref HeroCombatStats stats)
    {
        if (hero == null || hero.abilities == null) return;
        WeaponFamily equipped = EquipmentTaxonomyRules.Family(hero.weapon == HeroWeapon.None ? HeroWeapon.Sword : hero.weapon);
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            if (skill == null || skill.activeCombat || string.IsNullOrWhiteSpace(skill.displayName)) continue;
            int level = Math.Max(1, skill.level);
            if (skill.composition != null && skill.composition.version > 0)
            {
                if (ComposedSkillRules.Requirements(skill.composition,hero.weapon,hero.offHandWeapon)) ComposedSkillRules.Apply(skill.composition,level,ref stats);
                continue;
            }
            string value = skill.displayName.ToLowerInvariant();
            bool weaponMatch =
                equipped == WeaponFamily.Sword && (value.Contains("esgrima") || value.Contains("espada")) ||
                equipped == WeaponFamily.Dagger && value.Contains("adaga") ||
                equipped == WeaponFamily.Axe && value.Contains("machado") ||
                equipped == WeaponFamily.Polearm && (value.Contains("lança") || value.Contains("haste")) ||
                equipped == WeaponFamily.Bow && (value.Contains("arque") || value.Contains("arco")) ||
                equipped == WeaponFamily.Crossbow && value.Contains("besta") ||
                equipped == WeaponFamily.Firearm && (value.Contains("fogo") || value.Contains("pontaria")) ||
                equipped == WeaponFamily.Impact && value.Contains("impacto") ||
                equipped == WeaponFamily.Staff && (value.Contains("mágic") || value.Contains("arcano") || value.Contains("cajado")) ||
                equipped == WeaponFamily.Thrown && value.Contains("arremess");
            if (weaponMatch)
            {
                stats.attack += level;
                stats.focus += Math.Max(1, level / 2);
                if (equipped == WeaponFamily.Bow || equipped == WeaponFamily.Crossbow ||
                    equipped == WeaponFamily.Firearm || equipped == WeaponFamily.Thrown)
                    stats.range += level * 0.10f;
            }
            if (value.Contains("escudo") && (hero.offHandWeapon == HeroWeapon.Shield || equipped == WeaponFamily.Shield))
                stats.defense += 1 + level;
            if (value.Contains("mira") || value.Contains("pontaria") || value.Contains("precisão"))
            { stats.focus += level; if (equipped == WeaponFamily.Bow || equipped == WeaponFamily.Crossbow || equipped == WeaponFamily.Firearm) stats.range += level * 0.12f; }
            if (value.Contains("mobil") || value.Contains("passo") || value.Contains("acrob")) stats.speed += level * 0.06f;
            if (value.Contains("guarda") || value.Contains("bastião") || value.Contains("resistência à dor")) stats.defense += Math.Max(1, level / 2);
            if (value.Contains("compostura") || value.Contains("sangue frio")) stats.focus += 1 + level;
            if (value.Contains("lógica") || value.Contains("tátic")) { stats.focus += level; stats.attackInterval *= Math.Max(0.80f, 1f - level * 0.012f); }
        }
        stats.attack = Math.Max(1, stats.attack);
        stats.defense = Math.Max(0, stats.defense);
        stats.range = Math.Max(1f, stats.range);
    }

    static void RemoveDuplicates(HeroInstance hero)
    {
        if (hero == null || hero.abilities == null) return;
        var assimilated = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
        foreach (HeroSkillInstance skill in hero.abilities)
        {
            EnsureAssimilatedNames(skill);
            if (skill?.assimilatedAbilityNames == null) continue;
            foreach (string name in skill.assimilatedAbilityNames)
                if (!string.IsNullOrWhiteSpace(name)) assimilated.Add(name.Trim());
        }
        var seenNames = new Dictionary<string, HeroSkillInstance>(StringComparer.CurrentCultureIgnoreCase);
        var seenSignatures = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = hero.abilities.Count - 1; i >= 0; i--)
        {
            HeroSkillInstance skill = hero.abilities[i];
            if (skill == null || string.IsNullOrWhiteSpace(skill.displayName)) { hero.abilities.RemoveAt(i); continue; }
            if (assimilated.Contains(skill.displayName.Trim()))
            {
                hero.abilities.RemoveAt(i);
                continue;
            }
            string signature = skill.fusionSignature;
            if (seenNames.TryGetValue(skill.displayName.Trim(), out HeroSkillInstance existing) ||
                !string.IsNullOrWhiteSpace(signature) && !seenSignatures.Add(signature))
            {
                if (existing != null) existing.level = Math.Max(existing.level, skill.level);
                hero.abilities.RemoveAt(i);
                continue;
            }
            seenNames.Add(skill.displayName.Trim(), skill);
            if (!string.IsNullOrWhiteSpace(signature)) seenSignatures.Add(signature);
        }
        hero.skills = new List<string>();
        foreach (HeroSkillInstance skill in hero.abilities) hero.skills.Add(skill.displayName);
    }

    static void EnforceCapacity(HeroInstance hero)
    {
        if (hero == null || hero.abilities == null) return;
        int capacity = SkillCapacity(hero);
        while (hero.abilities.Count > capacity)
        {
            int removeIndex = hero.abilities.Count - 1;
            for (int i = hero.abilities.Count - 1; i >= 0; i--)
                if (hero.abilities[i] != null && hero.abilities[i].fusionDepth > 0) { removeIndex = i; break; }
            string name = hero.abilities[removeIndex] == null ? null : hero.abilities[removeIndex].displayName;
            hero.abilities.RemoveAt(removeIndex);
            if (!string.IsNullOrWhiteSpace(name)) hero.skills.Remove(name);
        }
    }

    static string MentalityName(string profession)
    {
        string value = string.IsNullOrWhiteSpace(profession) ? "sobrevivente" : profession.ToLowerInvariant();
        return "Mentalidade de " + value;
    }

    static string SignaturePotential(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return "Fortaleza latente";
            case HeroRole.Duelist: return "Precisão latente";
            case HeroRole.Ranger: return "Percepção latente";
            case HeroRole.Arcanist: return "Circuito arcano latente";
            case HeroRole.Support: return "Empatia latente";
            default: return "Ímpeto latente";
        }
    }

    static string DevelopmentTendency(string skill, string profession)
    {
        string lineage = string.IsNullOrWhiteSpace(profession) ? "seu antigo portador" : profession.ToLowerInvariant();
        if (skill.IndexOf("Esgrima", StringComparison.CurrentCultureIgnoreCase) >= 0 &&
            lineage.IndexOf("cavaleiro", StringComparison.CurrentCultureIgnoreCase) >= 0)
            return "Tendência: desenvolver Esgrima de cavaleiro.";
        return "Tendência: desenvolver " + skill + " segundo a disciplina de " + lineage + ".";
    }

    static string SkillId(string name, int index) => "skill_" + unchecked((uint)(StableHash(name) ^ index * 7919)).ToString("x8");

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
