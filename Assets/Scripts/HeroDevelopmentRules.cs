using System;
using System.Collections.Generic;

/// <summary>
/// Persistent training and weapon-development rules. Training never grants XP:
/// it creates growth tendencies and opportunities to discover techniques.
/// </summary>
public static class HeroDevelopmentRules
{
    public const int CurrentVersion = 1;
    public const int ProficiencyThreshold = 18;
    const int MaximumBias = 40;

    public static void Ensure(HeroInstance hero)
    {
        if (hero == null) return;
        if (hero.weaponPractice == null) hero.weaponPractice = new List<HeroWeaponPractice>();
        hero.growthBiasStrength = ClampBias(hero.growthBiasStrength);
        hero.growthBiasIntelligence = ClampBias(hero.growthBiasIntelligence);
        hero.growthBiasResistance = ClampBias(hero.growthBiasResistance);
        hero.growthBiasAgility = ClampBias(hero.growthBiasAgility);
        if (hero.trainingDevelopmentVersion < CurrentVersion)
            hero.trainingDevelopmentVersion = CurrentVersion;
    }

    public static string ApplyTraining(HeroInstance hero, TrainingFocus focus, int intensity, int seed)
    {
        if (hero == null) return "Treino indisponível.";
        if (!Enum.IsDefined(typeof(TrainingFocus), focus)) return "Treino indisponível.";
        if (focus == TrainingFocus.WeaponUse && !TrainingEffectRules.HasEquipment(hero))
            return GameText.GetSource("training78.equipFirst");
        Ensure(hero);
        intensity = Math.Max(1, Math.Min(10, intensity));
        bool repeated = hero.trainingSessions > 0 && hero.lastTrainingFocus == focus;
        hero.trainingFocusStreak = repeated ? hero.trainingFocusStreak + 1 : 1;
        hero.lastTrainingFocus = focus;
        int bias = 2 + intensity;
        switch (focus)
        {
            case TrainingFocus.Attack:
                hero.growthBiasStrength = ClampBias(hero.growthBiasStrength + bias);
                hero.growthBiasResistance = ClampBias(hero.growthBiasResistance + Math.Max(1, intensity / 2));
                break;
            case TrainingFocus.Defense:
                hero.growthBiasResistance = ClampBias(hero.growthBiasResistance + bias);
                hero.growthBiasStrength = ClampBias(hero.growthBiasStrength + Math.Max(1, intensity / 2));
                break;
            case TrainingFocus.Agility:
                hero.growthBiasAgility = ClampBias(hero.growthBiasAgility + bias);
                hero.growthBiasResistance = ClampBias(hero.growthBiasResistance + 1);
                break;
            default:
                ApplyWeaponGrowthBias(hero, bias, intensity);
                break;
        }

        string drawback = "";
        // Excessive specialization has a predictable cost, so the player can
        // make a deliberate choice instead of suffering an invisible roll.
        if (hero.trainingFocusStreak > 0 && hero.trainingFocusStreak % 6 == 0)
        {
            switch (focus)
            {
                case TrainingFocus.Attack:
                    if (hero.intelligence > 1) { hero.intelligence--; hero.focus = Math.Max(1, hero.focus - 1); drawback = " Excesso de força: Intelecto -1."; }
                    break;
                case TrainingFocus.Defense:
                    if (hero.agility > 1) { hero.agility--; drawback = " Excesso defensivo: Agilidade -1."; }
                    break;
                case TrainingFocus.Agility:
                    if (hero.resistance > 1) { hero.resistance--; hero.defense = Math.Max(0, hero.defense - 1); drawback = " Excesso de mobilidade: Vitalidade -1."; }
                    break;
                case TrainingFocus.WeaponUse:
                    if (hero.willpower > 1) { hero.willpower--; drawback = " Excesso de repetição: Vontade -1."; }
                    break;
            }
        }

        string development = "";
        if (focus == TrainingFocus.WeaponUse)
        {
            RecordPractice(hero, hero.weapon, 2 + intensity, true, seed, out development);
            if (hero.offHandWeapon != HeroWeapon.None && hero.offHandWeapon != hero.weapon)
            {
                string offHandDevelopment;
                RecordPractice(hero, hero.offHandWeapon, 1 + intensity / 2, true,
                    unchecked(seed ^ 0x51E1D), out offHandDevelopment);
                development = Join(development, offHandDevelopment);
            }
        }
        else if (focus == TrainingFocus.Defense &&
            (hero.weapon == HeroWeapon.Shield || hero.offHandWeapon == HeroWeapon.Shield))
            RecordPractice(hero, HeroWeapon.Shield, 2 + intensity, true, seed, out development, focus);
        return "Tendência de crescimento preparada: " + FocusBiasText(focus) + "." + drawback +
            (string.IsNullOrEmpty(development) ? "" : " " + development);
    }

    public static void PreparePhysical(HeroInstance hero, int intensity)
    {
        Ensure(hero);
        hero.growthBiasStrength = ClampBias(hero.growthBiasStrength + 2 + intensity);
        hero.growthBiasResistance = ClampBias(hero.growthBiasResistance + 1 + intensity / 2);
        hero.trainingFocusStreak = hero.lastTrainingFocus == TrainingFocus.Attack ? hero.trainingFocusStreak + 1 : 1;
        hero.lastTrainingFocus = TrainingFocus.Attack;
        if (hero.trainingFocusStreak % 6 == 0 && hero.intelligence > 1) { hero.intelligence--; hero.focus = Math.Max(1,hero.focus-1); }
    }

    public static string RecordMissionUse(HeroInstance hero, HeroWeapon weapon, HeroWeapon offHand, int actions, int seed)
    {
        if (hero == null || actions <= 0) return "";
        string result;
        RecordPractice(hero, weapon == HeroWeapon.None ? HeroWeapon.Sword : weapon,
            Math.Max(1, Math.Min(16, actions / 2 + 1)), false, seed, out result);
        if (offHand == HeroWeapon.Shield)
        {
            string shield;
            RecordPractice(hero, HeroWeapon.Shield, Math.Max(1, Math.Min(10, actions / 3 + 1)), false,
                unchecked(seed ^ 0x5A1E1D), out shield);
            result = Join(result, shield);
        }
        return result;
    }

    public static string RecordDutyExperience(HeroInstance hero, HeroSquadDuty duty, int actions, int seed)
    {
        if (hero == null || actions <= 0) return "";
        Ensure(hero);
        int beforeTier = hero.squadDutyExperience / 24;
        HeroProgressionRules.RecordDuty(hero, duty, actions);
        hero.squadDutyExperience = Math.Max(0, hero.squadDutyExperience + Math.Min(18, actions));
        int afterTier = hero.squadDutyExperience / 24;
        if (afterTier <= beforeTier) return "";
        string skill;
        string description;
        switch (duty)
        {
            case HeroSquadDuty.Defender: skill = "Guarda de equipe básica"; description = "Desenvolvida protegendo aliados como defensor da equipe."; break;
            case HeroSquadDuty.Striker: skill = "Execução ofensiva básica"; description = "Desenvolvida atuando como finalizador da equipe."; break;
            case HeroSquadDuty.Support: skill = "Coordenação de suporte básica"; description = "Desenvolvida apoiando e estabilizando aliados em missão."; break;
            case HeroSquadDuty.Scout: skill = "Leitura de terreno básica"; description = "Desenvolvida explorando rotas e ameaças para a equipe."; break;
            case HeroSquadDuty.Ranged: skill = "Controle de distância básico"; description = "Desenvolvida mantendo alcance, linha de tiro e espaço para a equipe."; break;
            case HeroSquadDuty.Controller: skill = "Controle de campo básico"; description = "Desenvolvida interrompendo ameaças e coordenando zonas de combate."; break;
            default: skill = "Pressão de vanguarda básica"; description = "Desenvolvida sustentando o avanço na linha de frente."; break;
        }
        if (HeroSkillRules.HasLearnedAbility(hero, skill)) return "";
        var random = new DeterministicRandom(unchecked(seed ^ hero.visualSeed ^ (int)duty * 65537 ^ afterTier * 7919));
        int chance = Math.Min(72, 24 + afterTier * 8 + hero.missionsCompleted * 2);
        if (random.Range(0, 100) >= chance) return "";
        HeroSkillRules.AddDevelopedAbility(hero, skill, "Função de equipe", HeroIdentityRules.SquadDutyName(duty), description);
        HeroSkillInstance created = hero.abilities == null ? null : hero.abilities.Find(value => value != null && value.displayName == skill);
        if (created != null)
        {
            created.activeCombat = false;
            created.resourceType = SkillResourceType.Passive;
            created.manaCost = 0;
            created.cooldownSeconds = 0;
            created.description = description;
        }
        string combination;
        string result = hero.displayName + " desenvolveu " + skill + " por experiência na função " + HeroIdentityRules.SquadDutyName(duty) + ".";
        if (HeroSkillRules.TryCombineCompatibleSkills(hero, out combination) && !string.IsNullOrEmpty(combination))
            result += " " + combination;
        return result;
    }

    public static string RecordFieldExperience(HeroInstance hero, int huntingActions, int gatheringActions, int seed)
    {
        if (hero == null || huntingActions <= 0 && gatheringActions <= 0) return "";
        Ensure(hero);
        int huntingTierBefore = hero.huntingExperience / 10;
        int gatheringTierBefore = hero.gatheringExperience / 10;
        hero.huntingExperience += Math.Max(0, huntingActions);
        hero.gatheringExperience += Math.Max(0, gatheringActions);
        int huntingTierAfter = hero.huntingExperience / 10;
        int gatheringTierAfter = hero.gatheringExperience / 10;
        var developed = new List<string>();
        var random = new DeterministicRandom(unchecked(seed ^ hero.visualSeed ^ hero.huntingExperience * 7919 ^ hero.gatheringExperience * 3571));
        if (huntingTierAfter > huntingTierBefore && !HeroSkillRules.HasLearnedAbility(hero, "Instinto de caça básico") &&
            random.Range(0, 100) < Math.Min(80, 28 + huntingTierAfter * 9))
        {
            HeroSkillRules.AddDevelopedAbility(hero, "Instinto de caça básico", "Técnica de campo", "Experiência de caça",
                "Desenvolvida seguindo fauna hostil e preservando partes úteis da presa.");
            HeroSkillInstance skill = hero.abilities.Find(value => value != null && value.displayName == "Instinto de caça básico");
            if (skill != null) skill.description = "Reconhece hábitos, rastros e pontos vulneráveis da fauna; melhora a aproximação e reduz danos às partes coletáveis.";
            developed.Add("Instinto de caça básico");
        }
        if (gatheringTierAfter > gatheringTierBefore && !HeroSkillRules.HasLearnedAbility(hero, "Coleta criteriosa básica") &&
            random.Range(0, 100) < Math.Min(82, 30 + gatheringTierAfter * 9))
        {
            HeroSkillRules.AddDevelopedAbility(hero, "Coleta criteriosa básica", "Técnica de coleta", "Experiência de coleta",
                "Desenvolvida extraindo e entregando recursos sem contaminar ou quebrar o material.");
            HeroSkillInstance skill = hero.abilities.Find(value => value != null && value.displayName == "Coleta criteriosa básica");
            if (skill != null) skill.description = "Identifica a parte aproveitável de um depósito e escolhe a extração adequada, reduzindo perdas durante o transporte ao portal.";
            developed.Add("Coleta criteriosa básica");
        }
        if (developed.Count == 0) return "";
        string combination;
        string result = hero.displayName + " desenvolveu " + string.Join(" e ", developed) + ".";
        if (HeroSkillRules.TryCombineCompatibleSkills(hero, out combination) && !string.IsNullOrEmpty(combination)) result += " " + combination;
        return result;
    }

    public static string ResolveCrisisAwakening(HeroInstance hero, CombatUnit unit, int seed)
    {
        if (hero == null || unit == null) return "";
        bool terribleMoment = unit.nearDeath || unit.bleeding || unit.hp > 0 && unit.hp * 100 / Math.Max(1, unit.maxHp) <= 18;
        if (!terribleMoment) return "";
        HeroSkillRules.Ensure(hero);
        var random = new DeterministicRandom(unchecked(seed ^ unit.damageTaken * 7919 ^ unit.weaponPracticeActions * 104729));
        int chance = Math.Min(62, 12 + hero.willpower / 3 + hero.courage / 5 + Math.Max(0, 35 - (int)unit.sanity) / 2);
        if (random.Range(0, 100) >= chance) return "";

        string[] candidates;
        if (unit.sanity <= 24 && hero.strength >= hero.intelligence)
            candidates = new[] { "Berserk", "Fúria de Sobrevivência", "Contra-ataque Desesperado" };
        else if (hero.willpower >= 60)
            candidates = new[] { "Compostura", "Âncora Mental", "Determinação Implacável", "Sangue Frio" };
        else if (unit.bleeding || unit.damageTaken >= unit.maxHp)
            candidates = new[] { "Resistência à Dor", "Foco Doloroso", "Instinto de Sobrevivência" };
        else
            candidates = new[] { "Instinto de Sobrevivência", "Sangue Frio", "Resistência à Dor", "Compostura" };
        string name = candidates[random.Range(0, candidates.Length)];
        HeroSkillInstance existing = hero.abilities.Find(skill => skill != null && skill.displayName == name);
        if (existing != null)
        {
            existing.level = Math.Min(10, existing.level + 1);
            return name + " de " + hero.displayName + " subiu para nível " + existing.level + " sob pressão extrema.";
        }
        HeroSkillRules.AddDevelopedAbility(hero, name, "Despertar", "Crise de combate", CrisisDescription(name));
        HeroSkillInstance created = hero.abilities.Find(skill => skill != null && skill.displayName == name);
        if (created != null)
        {
            created.description = CrisisDescription(name);
            created.activeCombat = name == "Berserk" || name == "Fúria de Sobrevivência" || name == "Contra-ataque Desesperado";
            created.resourceType = created.activeCombat ? SkillResourceType.Cooldown : SkillResourceType.Passive;
            created.cooldownSeconds = created.activeCombat ? 16f : 0f;
        }
        if (name == "Berserk" && hero.role == HeroRole.Vanguard && hero.level >= 12)
            hero.awakeningName = "Berserker Desperto";
        string combination;
        string outcome = hero.displayName + " despertou " + name + " em um momento terrível.";
        if (HeroSkillRules.TryCombineCompatibleSkills(hero, out combination) && !string.IsNullOrEmpty(combination)) outcome += " " + combination;
        return outcome;
    }

    static string CrisisDescription(string name)
    {
        switch (name)
        {
            case "Berserk": return "Consome temporariamente Sanidade para elevar força e agressividade à beira da morte.";
            case "Compostura": return "Reduz a perda de Sanidade e mantém decisões lúcidas sob terror e pressão.";
            case "Resistência à Dor": return "Reduz penalidades físicas de ferimentos sem remover suas consequências.";
            case "Âncora Mental": return "Impede que a Sanidade desabe completamente enquanto o herói ainda consegue agir.";
            case "Sangue Frio": return "Amortece medo e perda de Sanidade ao receber dano sob pressão.";
            case "Foco Doloroso": return "Converte parte da dor e da vida perdida em precisão e força de ataque.";
            case "Instinto de Sobrevivência": return "Melhora reação e eficiência quando a vida cai para uma faixa crítica.";
            case "Determinação Implacável": return "Sustenta eficiência, disciplina e vontade em situações críticas.";
            case "Fúria de Sobrevivência": return "Transforma medo em uma explosão ofensiva temporária, cobrando Sanidade.";
            default: return "Cria uma resposta extrema e pessoal às condições mais terríveis do combate.";
        }
    }

    public static void ApplyLevelGrowth(HeroInstance hero)
    {
        if (hero == null) return;
        Ensure(hero);
        if (HeroProgressionRules.Enabled(hero)) { HeroProgressionRules.ApplyGrowth(hero); return; }
        int[] bias = { hero.growthBiasStrength, hero.growthBiasIntelligence, hero.growthBiasResistance, hero.growthBiasAgility };
        int primary = 0;
        for (int i = 1; i < bias.Length; i++) if (bias[i] > bias[primary]) primary = i;
        int secondary = primary == 0 ? 1 : 0;
        for (int i = 0; i < bias.Length; i++) if (i != primary && bias[i] > bias[secondary]) secondary = i;

        // Every level remains useful even with no preparation. Training steers
        // the two bonus points and is then partially consumed.
        hero.strength++;
        hero.resistance++;
        AddAttribute(hero, primary, 2);
        if (bias[secondary] > 0) AddAttribute(hero, secondary, 1);
        else AddRoleAttribute(hero);
        hero.maxHealth += 6 + (primary == 2 ? 3 : 0);
        hero.attack = Math.Max(hero.attack, hero.strength);
        hero.defense = Math.Max(hero.defense, hero.resistance);
        hero.focus = Math.Max(hero.focus, hero.intelligence);
        hero.growthBiasStrength = Math.Max(0, hero.growthBiasStrength - 5);
        hero.growthBiasIntelligence = Math.Max(0, hero.growthBiasIntelligence - 5);
        hero.growthBiasResistance = Math.Max(0, hero.growthBiasResistance - 5);
        hero.growthBiasAgility = Math.Max(0, hero.growthBiasAgility - 5);
    }

    public static string GrowthBiasText(HeroInstance hero)
    {
        if (hero == null) return "sem tendência preparada";
        Ensure(hero);
        return "FOR " + hero.growthBiasStrength + " • INT " + hero.growthBiasIntelligence +
            " • VIT " + hero.growthBiasResistance + " • AGI " + hero.growthBiasAgility;
    }

    public static int Practice(HeroInstance hero, HeroWeapon weapon)
    {
        Ensure(hero);
        HeroWeaponPractice state = hero?.weaponPractice?.Find(item => item != null && item.weapon == weapon);
        return state == null ? 0 : state.practice;
    }

    static void RecordPractice(HeroInstance hero, HeroWeapon weapon, int amount, bool training, int seed, out string message,
        TrainingFocus focus = TrainingFocus.WeaponUse)
    {
        message = "";
        if (hero == null || weapon == HeroWeapon.None || amount <= 0) return;
        Ensure(hero);
        // Variantes culturais e modernas compartilham a mesma base motora.
        // Assim, uma perícia em machados serve para tomahawk, machado comum e
        // machado de guerra sem gerar proficiências repetidas.
        weapon = EquipmentTaxonomyRules.MasteryRepresentative(weapon);
        HeroWeaponPractice state = hero.weaponPractice.Find(item => item != null && item.weapon == weapon);
        if (state == null)
        {
            state = new HeroWeaponPractice { weapon = weapon };
            hero.weaponPractice.Add(state);
        }
        state.practice = Math.Max(0, state.practice + amount);
        if (training) state.trainingSessions++;
        else state.missionActions += amount;

        string ability = ProficiencyName(weapon);
        if (string.IsNullOrEmpty(ability) || HeroSkillRules.HasLearnedAbility(hero, ability))
        {
            string combined;
            if (TryCombinePractice(hero, training, focus, out combined)) message = combined;
            return;
        }
        if (state.practice < ProficiencyThreshold) return;
        int chance = Math.Min(70, 18 + (state.practice - ProficiencyThreshold) * 3 + (training ? 8 : 0));
        var random = new DeterministicRandom(unchecked(seed ^ hero.visualSeed ^ (int)weapon * 104729 ^ state.practice * 7919));
        if (random.Range(0, 100) >= chance) return;
        HeroSkillRules.AddDevelopedAbility(hero, ability, "Proficiência de arma", CampaignRules.WeaponName(weapon),
            "Desenvolvida pelo uso contínuo de " + CampaignRules.WeaponName(weapon).ToLowerInvariant() + ".");
        message = hero.displayName + " desenvolveu " + ability + ".";
        string merge;
        if (TryCombinePractice(hero, training, focus, out merge)) message = Join(message, merge);
    }

    static bool TryCombinePractice(HeroInstance hero, bool training, TrainingFocus focus, out string message) =>
        training ? TrainingEffectRules.TryCombine(hero, focus, out message) :
            HeroSkillRules.TryCombineCompatibleSkills(hero, out message);

    static string ProficiencyName(HeroWeapon weapon)
    {
        weapon = EquipmentTaxonomyRules.MasteryRepresentative(weapon);
        switch (weapon)
        {
            case HeroWeapon.Sword:
            case HeroWeapon.ShortSword:
            case HeroWeapon.LongSword: return "Proficiência com espada básica";
            case HeroWeapon.Shield: return "Proficiência com escudo básica";
            case HeroWeapon.Spear:
            case HeroWeapon.ShortSpear: return "Proficiência com lança básica";
            case HeroWeapon.Bow:
            case HeroWeapon.Crossbow: return "Proficiência com armas de disparo básica";
            case HeroWeapon.Pistol: return "Proficiência com armas de fogo básica";
            case HeroWeapon.Chakram: return "Proficiência com armas de arremesso básica";
            case HeroWeapon.Staff: return "Proficiência com cajado básica";
            case HeroWeapon.Mace:
            case HeroWeapon.Warhammer: return "Proficiência com armas de impacto básica";
            case HeroWeapon.Axe: return "Proficiência com machado básica";
            case HeroWeapon.Dagger: return "Proficiência com adaga básica";
            default: return null;
        }
    }

    static void AddAttribute(HeroInstance hero, int index, int amount)
    {
        if (index == 0) hero.strength += amount;
        else if (index == 1) hero.intelligence += amount;
        else if (index == 2) hero.resistance += amount;
        else hero.agility += amount;
    }

    static void AddRoleAttribute(HeroInstance hero)
    {
        if (hero.role == HeroRole.Arcanist || hero.role == HeroRole.Support) hero.intelligence++;
        else if (hero.role == HeroRole.Guardian) hero.resistance++;
        else if (hero.role == HeroRole.Ranger || hero.role == HeroRole.Duelist) hero.agility++;
        else hero.strength++;
    }

    static string FocusBiasText(TrainingFocus focus)
    {
        switch (focus)
        {
            case TrainingFocus.Attack: return "principalmente Força e Vitalidade";
            case TrainingFocus.Defense: return "principalmente Vitalidade e Força";
            case TrainingFocus.Agility: return "principalmente Agilidade";
            default: return "a aptidão e os atributos das armas equipadas";
        }
    }

    static void ApplyWeaponGrowthBias(HeroInstance hero, int bias, int intensity)
    {
        HeroWeapon weapon = hero.weapon == HeroWeapon.None ? hero.offHandWeapon : hero.weapon;
        WeaponFamily family = EquipmentTaxonomyRules.Family(weapon);
        if (family == WeaponFamily.None) return;
        if (family == WeaponFamily.Staff)
        {
            hero.growthBiasIntelligence = ClampBias(hero.growthBiasIntelligence + bias);
            hero.growthBiasAgility = ClampBias(hero.growthBiasAgility + 1);
        }
        else if (family == WeaponFamily.Bow || family == WeaponFamily.Crossbow || family == WeaponFamily.Firearm ||
            family == WeaponFamily.Dagger || family == WeaponFamily.Thrown)
        {
            hero.growthBiasAgility = ClampBias(hero.growthBiasAgility + bias);
            hero.growthBiasStrength = ClampBias(hero.growthBiasStrength + Math.Max(1, intensity / 3));
        }
        else if (weapon == HeroWeapon.Shield || hero.offHandWeapon == HeroWeapon.Shield)
        {
            hero.growthBiasResistance = ClampBias(hero.growthBiasResistance + bias);
            hero.growthBiasStrength = ClampBias(hero.growthBiasStrength + Math.Max(1, intensity / 2));
        }
        else
        {
            hero.growthBiasStrength = ClampBias(hero.growthBiasStrength + bias);
            hero.growthBiasAgility = ClampBias(hero.growthBiasAgility + Math.Max(1, intensity / 3));
        }
    }

    static int ClampBias(int value) => Math.Max(0, Math.Min(MaximumBias, value));
    static string Join(string left, string right) => string.IsNullOrEmpty(left) ? right : string.IsNullOrEmpty(right) ? left : left + " " + right;
}
