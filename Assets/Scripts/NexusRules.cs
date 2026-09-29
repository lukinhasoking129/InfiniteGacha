using System;
using System.Collections.Generic;

// Numeric values stay stable so older saves become the matching rebuilt sites.
public enum NexusFacility { Storage, Refectory, TrainingGround, Inn }

/// <summary>
/// Guaranteed part of a synthesis. It is calculated from the sacrificed
/// person rather than from a flat recipe, and never contains experience.
/// Keeping this transient avoids changing the save schema.
/// </summary>
public sealed class SynthesisTransfer
{
    public int strength;
    public int intelligence;
    public int resistance;
    public int agility;
    public int potential;
    public string materialFactors;

    public string AttributeText()
    {
        return "FOR +" + strength + " • INT +" + intelligence + " • VIT +" + resistance + " • AGI +" + agility;
    }
}

/// <summary>
/// Persistent Nexus facilities, hero evolution and mission consequences.
/// This domain layer deliberately has no Unity dependency, so all irreversible
/// choices can be tested before the view offers them to the player.
/// </summary>
public static class NexusRules
{
    public const int MaxFacilityLevel = 10;
    public const int SevenStarFloor = 100;
    public const int SevenStarMissions = 60;
    public const int SevenStarMaterials = 700;
    public const int SevenStarEssence = 140;
    public const int SevenStarSeals = 10;
    public const int SevenStarCores = 1;

    static HeroInstance Find(GameSaveData save, string id)
    {
        if (save == null || save.heroes == null || string.IsNullOrEmpty(id)) return null;
        return save.heroes.Find(hero => hero != null && hero.instanceId == id);
    }

    static bool CanChange(GameSaveData save, string id, out HeroInstance hero, out string message)
    {
        hero = Find(save, id);
        if (save == null) { message = "Dados do Nexus indisponíveis."; return false; }
        if (save.activeMission != null) { message = "Conclua a expedição antes de alterar o Nexus."; return false; }
        if (hero == null || !hero.isAlive) { message = "Selecione um herói vivo."; return false; }
        HeroIdentityRules.UpgradeHero(hero);
        message = "";
        return true;
    }

    public static int FacilityLevel(GameSaveData save, NexusFacility facility)
    {
        if (save == null) return 1;
        switch (facility)
        {
            case NexusFacility.Storage: return Math.Max(1, save.forgeLevel);
            case NexusFacility.Refectory: return Math.Max(1, save.infirmaryLevel);
            case NexusFacility.TrainingGround: return Math.Max(1, save.trainingHallLevel);
            default: return Math.Max(1, save.dormitoryLevel);
        }
    }

    public static string FacilityName(NexusFacility facility)
    {
        switch (facility)
        {
            case NexusFacility.Storage: return "ARMAZÉM";
            case NexusFacility.Refectory: return "REFEITÓRIO";
            case NexusFacility.TrainingGround: return "CAMPO DE TREINAMENTO";
            default: return "ESTALAGENS";
        }
    }

    public static string FacilityBenefit(NexusFacility facility, int level)
    {
        level = Math.Max(1, Math.Min(MaxFacilityLevel, level));
        switch (facility)
        {
            case NexusFacility.Storage: return "manutenção de itens até +" + level;
            case NexusFacility.Refectory: return "estresse -" + (2 + level * 2) + " ao descansar";
            case NexusFacility.TrainingGround: return "treino x" + TrainingPower(level);
            default: return "moral/amizade nível " + level;
        }
    }

    public static int UpgradeCost(GameSaveData save, NexusFacility facility)
    {
        int level = FacilityLevel(save, facility);
        return level >= MaxFacilityLevel ? 0 : 8 + level * 7;
    }

    public static bool UpgradeFacility(GameSaveData save, NexusFacility facility, out string message)
    {
        if (save == null) { message = "Dados do Nexus indisponíveis."; return false; }
        if (save.activeMission != null) { message = "Conclua a expedição antes de reformar o Nexus."; return false; }
        int level = FacilityLevel(save, facility);
        if (level >= MaxFacilityLevel) { message = FacilityName(facility) + " já está no nível máximo."; return false; }
        int cost = UpgradeCost(save, facility);
        int gemCost = 1 + level / 2;
        if (save.nexusMaterials < cost) { message = "Materiais insuficientes: são necessários " + cost + "."; return false; }
        if (save.gems < gemCost) { message = "Gemas insuficientes: são necessárias " + gemCost + "."; return false; }
        save.nexusMaterials -= cost;
        save.gems -= gemCost;
        level++;
        switch (facility)
        {
            case NexusFacility.Storage: save.forgeLevel = level; break;
            case NexusFacility.Refectory: save.infirmaryLevel = level; break;
            case NexusFacility.TrainingGround: save.trainingHallLevel = level; break;
            case NexusFacility.Inn: save.dormitoryLevel = level; break;
        }
        message = FacilityName(facility) + " aprimorada para o nível " + level + " por " + cost +
            " materiais e " + gemCost + " gemas.";
        return true;
    }

    public static int TrainingPower(GameSaveData save) => TrainingPower(FacilityLevel(save, NexusFacility.TrainingGround));
    static int TrainingPower(int level) => 1 + (Math.Max(1, level) - 1) / 2;
    public static int RestRecoveryDays(GameSaveData save) => 1;

    public static bool EnhanceEquipment(GameSaveData save, string id, bool weapon, out string message)
    {
        HeroInstance hero;
        if (!CanChange(save, id, out hero, out message)) return false;
        EquipmentInstance item = EquipmentGachaRules.Find(save, weapon ? hero.equippedMainHandId : hero.equippedArmorId);
        if (item == null) { message = "Equipe " + (weapon ? "uma arma" : "uma armadura") + " antes de aprimorá-la."; return false; }
        // Route the legacy hero shortcut through the same authoritative rule
        // used by item Details. The old path incorrectly treated Storage as a
        // forge and allowed improvements without Arsenal/Workshop.
        return EquipmentGachaRules.TryImprove(save, item.instanceId, out message);
    }

    public static bool Treat(GameSaveData save, string id, out string message)
    {
        HeroInstance hero;
        if (!CanChange(save, id, out hero, out message)) return false;
        if (hero.injuryDays <= 0) { message = hero.displayName + " não possui ferimentos."; return false; }
        if (save.trainingSupplies <= 0) { message = "É necessário 1 suprimento para o tratamento."; return false; }
        save.trainingSupplies--;
        int recovery = 1;
        hero.injuryDays = Math.Max(0, hero.injuryDays - recovery);
        hero.injurySeverity = Math.Max(0, hero.injurySeverity - recovery);
        if (hero.injuryDays == 0) { hero.injuryType = InjuryType.None; hero.injurySeverity = 0; }
        message = hero.displayName + " recebeu tratamento: -" + recovery + " dia(s) de ferimento.";
        return true;
    }

    public const int MaximumHeroLevel = 99;
    public static int LevelCap(HeroInstance hero)
    {
        if (hero == null) return 10;
        return hero.starGrade >= HeroIdentityRules.MaxHeroStars ? MaximumHeroLevel : Math.Max(10, hero.starGrade * 10);
    }

    public static bool Promote(GameSaveData save, string id, out string message)
    {
        HeroInstance hero;
        if (!CanChange(save, id, out hero, out message)) return false;
        if (hero.starGrade >= HeroIdentityRules.MaxHeroStars)
        { message = hero.displayName + " já alcançou o limite absoluto de 7 estrelas."; return false; }
        if (!AdvancementRules.HasUsableHall(save, hero.starGrade + 1, out message)) return false;
        if (hero.starGrade == 6) return AscendToSevenStars(save, hero, out message);
        int requiredLevel = LevelCap(hero);
        int requiredPotential = 30 + hero.starGrade * 10;
        int materialCost = 4 + hero.starGrade * 4;
        int essenceCost = hero.starGrade;
        if (hero.level < requiredLevel || hero.potential < requiredPotential)
        {
            message = "Promoção exige nível " + requiredLevel + " e potencial " + requiredPotential + ".";
            return false;
        }
        if (save.nexusMaterials < materialCost || save.heroEssence < essenceCost)
        {
            message = "Promoção custa " + materialCost + " materiais e " + essenceCost + " essência.";
            return false;
        }
        if (!ConversionRules.HasPromotionCatalyst(save, hero.starGrade))
        {
            message = "Promoção exige " + ConversionRules.Requirement(save, hero.starGrade) +
                ". " + (HeroProgressionRules.Enabled(save) && hero.starGrade == 2 ? ProgressionText.Get("intermediateRecipe") :
                "Para estrelas baixas, sintetize Vento(D-) + Fogo(D-) + Água(D-) no Salão do Avanço.");
            return false;
        }
        save.nexusMaterials -= materialCost;
        save.heroEssence -= essenceCost;
        ConversionRules.ConsumePromotionCatalyst(save, hero.starGrade, out _);
        int preservedLevel = hero.level;
        hero.starGrade++;
        hero.level = Math.Max(1, preservedLevel);
        if (!HeroProgressionRules.Enabled(hero) || hero.starGrade == 3) HeroClassRules.Refresh(hero);
        HeroProgressionRules.OnPromotion(save, hero);
        hero.cardPortraitStar = 0;
        hero.cardPortraitFileName = null;
        hero.promotionCount++;
        hero.maxHealth += 10 + hero.starGrade * 2;
        hero.currentHealth = hero.maxHealth;
        hero.attack += 2;
        hero.defense += 2;
        hero.focus++;
        hero.strength += 2;
        hero.resistance += 2;
        hero.intelligence++;
        message = hero.displayName + " evoluiu para " + hero.Stars + ". Limite: nível " + LevelCap(hero) + ".";
        return true;
    }

    static bool AscendToSevenStars(GameSaveData save, HeroInstance hero, out string message)
    {
        int cap = LevelCap(hero);
        if (hero.level < cap || hero.potential < 100 || hero.awakeningLevel < 3 ||
            hero.missionsCompleted < SevenStarMissions || save.highestTowerFloor < SevenStarFloor)
        {
            message = "ASCENSÃO ★7 exige nível " + cap + ", potencial 100, Despertar III, " +
                SevenStarMissions + " missões e os 100 andares concluídos.";
            return false;
        }
        if (save.nexusMaterials < SevenStarMaterials || save.heroEssence < SevenStarEssence ||
            save.transcendenceSeals < SevenStarSeals || save.apexCores < SevenStarCores)
        {
            message = "ASCENSÃO ★7 custa " + SevenStarMaterials + " materiais, " + SevenStarEssence +
                " essência, " + SevenStarSeals + " Selos da Deusa e 1 Núcleo do Ápice.";
            return false;
        }
        if (!AdvancementRules.HasCatalyst(save, hero.starGrade))
        { message = "ASCENSÃO ★7 exige " + AdvancementRules.CatalystRequirement(hero.starGrade) + "."; return false; }
        save.nexusMaterials -= SevenStarMaterials;
        save.heroEssence -= SevenStarEssence;
        save.transcendenceSeals -= SevenStarSeals;
        save.apexCores -= SevenStarCores;
        AdvancementRules.TryConsumeCatalyst(save, hero.starGrade, out _);
        int preservedLevel = hero.level;
        hero.starGrade = HeroIdentityRules.MaxHeroStars;
        hero.level = Math.Max(1, preservedLevel);
        HeroClassRules.Refresh(hero);
        hero.cardPortraitStar = 0;
        hero.cardPortraitFileName = null;
        hero.promotionCount++;
        hero.maxHealth += 60;
        hero.currentHealth = hero.maxHealth;
        hero.attack += 8;
        hero.defense += 8;
        hero.focus += 6;
        hero.strength += 12;
        hero.resistance += 12;
        hero.intelligence += 8;
        hero.agility += 8;
        if (hero.skills == null) hero.skills = new List<string>();
        const string transcendenceSkill = "Autoridade do Ápice";
        HeroSkillRules.AddAbility(hero, transcendenceSkill, "Ascensão", hero.profession);
        message = hero.displayName + " venceu o impossível e alcançou " + hero.Stars +
            ". Autoridade do Ápice foi despertada.";
        return true;
    }

    public static bool Awaken(GameSaveData save, string id, out string message)
    {
        HeroInstance hero;
        if (!CanChange(save, id, out hero, out message)) return false;
        if (hero.awakeningLevel >= 3) { message = hero.displayName + " concluiu todos os despertares."; return false; }
        int step = hero.awakeningLevel;
        int requiredMissions = 2 + step * 2;
        int requiredLevel = 5 + step * 4;
        int materialCost = 6 + step * 5;
        int essenceCost = 2 + step;
        if (hero.missionsCompleted < requiredMissions || hero.level < requiredLevel)
        {
            message = "Despertar exige nível " + requiredLevel + " e " + requiredMissions + " missões concluídas.";
            return false;
        }
        if (save.nexusMaterials < materialCost || save.heroEssence < essenceCost)
        {
            message = "Despertar custa " + materialCost + " materiais e " + essenceCost + " essência.";
            return false;
        }
        save.nexusMaterials -= materialCost;
        save.heroEssence -= essenceCost;
        hero.awakeningLevel++;
        hero.awakeningName = AwakeningName(hero.role) + " " + Roman(hero.awakeningLevel);
        hero.attack += 2 + hero.awakeningLevel;
        hero.defense += 1 + hero.awakeningLevel;
        hero.focus += 2;
        hero.willpower += 3;
        hero.strength += 2 + hero.awakeningLevel;
        hero.resistance += 1 + hero.awakeningLevel;
        hero.intelligence += 2;
        hero.maxHealth += 8;
        hero.currentHealth = hero.maxHealth;
        string skill = AwakeningSkill(hero.role);
        HeroSkillRules.AddAbility(hero, skill, "Despertar", hero.profession);
        message = hero.displayName + " despertou " + hero.awakeningName + " e aprendeu " + skill + ".";
        return true;
    }

    public static bool Synthesize(GameSaveData save, string receiverId, string donorId, out string message)
    {
        HeroInstance receiver;
        if (!CanChange(save, receiverId, out receiver, out message)) return false;
        HeroInstance donor = Find(save, donorId);
        if (donor == null || donor == receiver || !donor.isAlive) { message = "Escolha outro herói vivo como material."; return false; }
        if (donor.isFavorite) { message = donor.displayName + " está favoritado. Remova dos favoritos antes de usá-lo como material."; return false; }
        bool tutorialSynthesis = TutorialRules.Stage(save) == TutorialStage.Synthesis;
        if (!tutorialSynthesis && save.partyHeroIds != null && save.partyHeroIds.Contains(donor.instanceId))
        { message = "Remova o herói-material da equipe antes da síntese."; return false; }
        SynthesisTransfer transfer = CalculateSynthesisTransfer(save, receiver, donor);
        receiver.potential = Math.Min(100, receiver.potential + transfer.potential);
        receiver.strength += transfer.strength;
        receiver.intelligence += transfer.intelligence;
        receiver.resistance += transfer.resistance;
        receiver.agility += transfer.agility;
        int synthesisExperience = HeroProgressionRules.Enabled(save) ? Math.Max(1, donor.starGrade * ProgressionContent.Data.synthesisXpPerStar) :
            Math.Max(1, donor.starGrade * 2 + donor.level / 5);
        CampaignRules.AddExperience(receiver, synthesisExperience);
        HeroSkillInstance inherited;
        int inheritanceChance;
        int inheritanceSeed = unchecked(save.worldSeed ^ receiver.visualSeed ^ donor.visualSeed ^ receiver.synthesizedCount * 7919);
        int chamberLevel = SynthesisChamberLevel(save);
        // Even the guided synthesis teaches that lineage transfer is unusual;
        // the guaranteed outcome is the permanent attribute growth above.
        bool inheritedSkill = HeroSkillRules.TryInherit(receiver, donor, inheritanceSeed, false, out inherited, out inheritanceChance,
            Math.Max(0, chamberLevel - 1) * 2);
        if (inheritedSkill && inherited != null) GameEventBus.Publish(new SkillAwakened(receiver.instanceId,inherited.skillId));
        HeroTraitInstance inheritedTrait;
        int traitChance;
        bool inheritedCharacteristic = HeroSkillRules.TryInheritTrait(receiver, donor, unchecked(inheritanceSeed ^ 0x41C7),
            out inheritedTrait, out traitChance, Math.Max(0, chamberLevel - 1));
        int mentalCost = SynthesisMentalCost(receiver, donor);
        receiver.stress = Math.Min(100, receiver.stress + mentalCost);
        receiver.trauma = Math.Min(100, receiver.trauma + Math.Max(2, mentalCost / 2));
        MentalStateRules.Refresh(receiver);
        receiver.synthesizedCount++;
        if (HeroProgressionRules.Enabled(save)) save.progression.lastSynthesisDay = save.campaignDay;
        if (tutorialSynthesis) TutorialRules.RecordSynthesis(save, receiver, donor);
        if (save.partyHeroIds != null) save.partyHeroIds.Remove(donor.instanceId);
        if (save.partyPresets != null)
            foreach (PartyPresetState preset in save.partyPresets)
                if (preset != null && preset.heroIds != null) preset.heroIds.Remove(donor.instanceId);
        if (save.nexusTrainingHeroIds != null) save.nexusTrainingHeroIds.Remove(donor.instanceId);
        save.heroes.Remove(donor);
        HeroDeploymentRules.ResolveAllTeamControl(save);
        message = "RESULTADO PARA " + receiver.displayName.ToUpperInvariant() +
            "\nATRIBUTOS DO MATERIAL • " + transfer.AttributeText() +
            "\nPOTENCIAL • +" + transfer.potential +
            "\nEXP RESIDUAL • +" + synthesisExperience + " (escalada pelas " + donor.starGrade + " estrela(s) do material)" +
            "\nFATORES • " + transfer.materialFactors +
            "\nHABILIDADE (" + inheritanceChance + "%): " +
            (inheritedSkill ? inherited.displayName + " Nvl. 1 — " + inherited.developmentTendency +
                (inherited.inheritedBySynthesis ? " [herdada]" : " [desenvolvida pelo recipiente]") : "nenhuma desenvolvida") +
            "\nTRAÇO (" + traitChance + "%): " + (inheritedCharacteristic ? inheritedTrait.displayName : "nenhum herdado") +
            "\nCONSEQUÊNCIA MENTAL • estresse +" + mentalCost + " • trauma +" + Math.Max(2, mentalCost / 2) + ".";
        HeroIdentityRules.RecordMasterDecision(receiver, "O Mestre ordenou a síntese de " + donor.displayName + ".",
            receiver.temperament == HeroTemperament.Ruthless ? 1 : receiver.temperament == HeroTemperament.Compassionate ? -5 : -2);
        return true;
    }

    /// <summary>
    /// Calculates the guaranteed gain without applying the synthesis. Strong
    /// attributes remain the main source; rarity, combat role, pertinent civil
    /// aptitudes and trait modifiers shape which attributes actually transfer.
    /// </summary>
    public static SynthesisTransfer CalculateSynthesisTransfer(HeroInstance receiver, HeroInstance donor)
    {
        var transfer = new SynthesisTransfer { materialFactors = "material indisponível" };
        if (receiver == null || donor == null) return transfer;

        HeroIdentityRules.UpgradeHero(receiver);
        HeroIdentityRules.UpgradeHero(donor);

        int roleStrength = 0, roleIntelligence = 0, roleResistance = 0, roleAgility = 0;
        switch (donor.role)
        {
            case HeroRole.Vanguard: roleStrength = 6; roleResistance = 2; break;
            case HeroRole.Guardian: roleStrength = 2; roleResistance = 7; break;
            case HeroRole.Duelist: roleStrength = 3; roleAgility = 6; break;
            case HeroRole.Ranger: roleAgility = 7; break;
            case HeroRole.Arcanist: roleIntelligence = 8; break;
            case HeroRole.Support: roleIntelligence = 5; roleResistance = 3; break;
        }

        int aptitudeStrength = 0, aptitudeIntelligence = 0, aptitudeResistance = 0, aptitudeAgility = 0;
        var pertinentAptitudes = new List<string>();
        if (donor.aptitudes != null)
        {
            foreach (HeroAptitudeInstance aptitude in donor.aptitudes)
            {
                if (aptitude == null) continue;
                int value = Math.Max(1, aptitude.level) * 2;
                bool pertinent = true;
                switch (aptitude.type)
                {
                    case HeroAptitudeType.Hunting: aptitudeStrength += value; aptitudeAgility += value; break;
                    case HeroAptitudeType.Butchery:
                    case HeroAptitudeType.Farming: aptitudeStrength += value; break;
                    case HeroAptitudeType.Smithing:
                    case HeroAptitudeType.Mining: aptitudeStrength += value; aptitudeResistance += value; break;
                    case HeroAptitudeType.Carpentry:
                    case HeroAptitudeType.AnimalHandling: aptitudeResistance += value; break;
                    case HeroAptitudeType.Scouting: aptitudeAgility += value; break;
                    case HeroAptitudeType.Cooking:
                    case HeroAptitudeType.Herbalism:
                    case HeroAptitudeType.Logistics:
                    case HeroAptitudeType.Crafting: aptitudeIntelligence += value; break;
                    default: pertinent = false; break;
                }
                if (pertinent && aptitude.isRevealed)
                    pertinentAptitudes.Add((aptitude.displayName ?? aptitude.type.ToString()) + " " + Math.Max(1, aptitude.level));
            }
        }

        int traitStrength = 0, traitIntelligence = 0, traitResistance = 0, traitAgility = 0, traitPotential = 0;
        int latentTraits = 0;
        var pertinentTraits = new List<string>();
        if (donor.traits != null)
        {
            foreach (HeroTraitInstance trait in donor.traits)
            {
                if (trait == null) continue;
                bool pertinent = trait.attackModifier != 0 || trait.focusModifier != 0 || trait.defenseModifier != 0 ||
                    trait.maxHealthModifier != 0 || trait.agilityModifier != 0 || trait.potentialModifier != 0;
                traitStrength += Math.Max(0, trait.attackModifier);
                traitIntelligence += Math.Max(0, trait.focusModifier);
                traitResistance += Math.Max(0, trait.defenseModifier) + Math.Max(0, trait.maxHealthModifier) / 12;
                traitAgility += Math.Max(0, trait.agilityModifier);
                traitPotential += Math.Max(0, trait.potentialModifier);
                if (!pertinent) continue;
                if (trait.isRevealed) pertinentTraits.Add(trait.displayName ?? "traço conhecido");
                else latentTraits++;
            }
        }

        int rarity = Math.Max(1, Math.Min(HeroIdentityRules.MaxHeroStars, donor.starGrade));
        int strengthScore = AttributeTransferScore(donor.strength, rarity, roleStrength, aptitudeStrength, traitStrength);
        int intelligenceScore = AttributeTransferScore(donor.intelligence, rarity, roleIntelligence, aptitudeIntelligence, traitIntelligence);
        int resistanceScore = AttributeTransferScore(donor.resistance, rarity, roleResistance, aptitudeResistance, traitResistance);
        int agilityScore = AttributeTransferScore(donor.agility, rarity, roleAgility, aptitudeAgility, traitAgility);
        transfer.strength = AttributeGain(strengthScore, rarity);
        transfer.intelligence = AttributeGain(intelligenceScore, rarity);
        transfer.resistance = AttributeGain(resistanceScore, rarity);
        transfer.agility = AttributeGain(agilityScore, rarity);

        // Even a very weak material must transfer one trace, but never one in
        // every category as the old flat formula did.
        if (transfer.strength + transfer.intelligence + transfer.resistance + transfer.agility == 0)
        {
            int strongest = Math.Max(Math.Max(strengthScore, intelligenceScore), Math.Max(resistanceScore, agilityScore));
            if (strongest == intelligenceScore) transfer.intelligence = 1;
            else if (strongest == resistanceScore) transfer.resistance = 1;
            else if (strongest == agilityScore) transfer.agility = 1;
            else transfer.strength = 1;
        }

        int requestedPotential = 1 + rarity / 2 + Math.Max(0, donor.potential - 50) / 25 + traitPotential / 3;
        transfer.potential = Math.Max(0, Math.Min(Math.Min(8, requestedPotential), 100 - Math.Max(0, receiver.potential)));
        string aptitudes = pertinentAptitudes.Count == 0 ? "sem aptidão pertinente revelada" : string.Join(", ", pertinentAptitudes.ToArray());
        string traits = pertinentTraits.Count == 0 && latentTraits == 0 ? "sem influência de traços" :
            (pertinentTraits.Count > 0 ? "traços " + string.Join(", ", pertinentTraits.ToArray()) : "") +
            (latentTraits > 0 ? (pertinentTraits.Count > 0 ? " e " : "") + latentTraits + " influência(s) latente(s)" : "");
        transfer.materialFactors = donor.Stars + " • afinidade " + SynthesisRoleName(donor.role) + " • " + aptitudes + " • " + traits;
        return transfer;
    }

    public static SynthesisTransfer CalculateSynthesisTransfer(GameSaveData save, HeroInstance receiver, HeroInstance donor)
    {
        SynthesisTransfer transfer = CalculateSynthesisTransfer(receiver, donor);
        int level = SynthesisChamberLevel(save);
        int quality = Math.Max(0, level - 1) / 3;
        if (quality > 0)
        {
            if (transfer.strength > 0) transfer.strength += quality;
            if (transfer.intelligence > 0) transfer.intelligence += quality;
            if (transfer.resistance > 0) transfer.resistance += quality;
            if (transfer.agility > 0) transfer.agility += quality;
            transfer.potential = Math.Min(100 - Math.Max(0, receiver == null ? 0 : receiver.potential), transfer.potential + quality);
        }
        transfer.materialFactors += " • Câmara Nível " + level + (quality > 0 ? " (transferência refinada +" + quality + ")" : "");
        if (HeroProgressionRules.Enabled(save))
        {
            var rule = ProgressionContent.Data;
            transfer.strength = Math.Min(rule.synthesisCap, transfer.strength / rule.synthesisDivisor);
            transfer.intelligence = Math.Min(rule.synthesisCap, transfer.intelligence / rule.synthesisDivisor);
            transfer.resistance = Math.Min(rule.synthesisCap, transfer.resistance / rule.synthesisDivisor);
            transfer.agility = Math.Min(rule.synthesisCap, transfer.agility / rule.synthesisDivisor);
        }
        return transfer;
    }

    static int SynthesisChamberLevel(GameSaveData save)
    {
        NexusBuildingState chamber = NexusBaseRules.FindFirst(save, NexusBuildingType.Temple);
        return chamber == null ? 0 : Math.Max(1, chamber.level);
    }

    public static string SynthesisPreview(HeroInstance receiver, HeroInstance donor)
    {
        if (receiver == null || donor == null) return "Escolha receptáculo e material.";
        GameSaveData save = GameSaveService.Current;
        SynthesisTransfer transfer = CalculateSynthesisTransfer(save, receiver, donor);
        int chamberLevel = SynthesisChamberLevel(save);
        int skillChance = Math.Min(40, HeroSkillRules.InheritanceChance(receiver, donor) + Math.Max(0, chamberLevel - 1) * 2);
        int traitChance = Math.Min(25, HeroSkillRules.TraitInheritanceChance(receiver, donor) + Math.Max(0, chamberLevel - 1));
        if (HeroProgressionRules.Enabled(save)) return ProgressionText.Format("synthesisPreview",GameText.Arg("attributes",transfer.AttributeText()),
            GameText.Arg("potential",transfer.potential),GameText.Arg("xp",Math.Max(1,donor.starGrade*ProgressionContent.Data.synthesisXpPerStar)));
        return "TRANSFERÊNCIA GARANTIDA • " + transfer.AttributeText() + " • potencial +" + transfer.potential +
            ". Nível e EXP não mudam.\nMATERIAL • " + transfer.materialFactors + ".\n" +
            "RESULTADOS RAROS • habilidade " + skillChance + "% • traço " + traitChance +
            "%. A compatibilidade do recipiente ainda decide o que pode surgir.";
    }

    static int AttributeTransferScore(int attribute, int rarity, int role, int aptitude, int trait)
    {
        return Math.Max(1, attribute) + rarity * 2 + role + Math.Min(10, aptitude) + Math.Min(8, trait);
    }

    static int AttributeGain(int score, int rarity)
    {
        return Math.Max(0, Math.Min(2 + rarity, score / 12));
    }

    static string SynthesisRoleName(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Vanguard: return "Vanguarda";
            case HeroRole.Guardian: return "Guardião";
            case HeroRole.Duelist: return "Duelista";
            case HeroRole.Ranger: return "Atirador";
            case HeroRole.Arcanist: return "Arcanista";
            case HeroRole.Support: return "Suporte";
            default: return role.ToString();
        }
    }

    public static int SynthesisMentalCost(HeroInstance receiver, HeroInstance donor)
    {
        if (receiver == null || donor == null) return 0;
        int cost = 3 + donor.starGrade * 2;
        if (receiver.temperament == HeroTemperament.Compassionate) cost += 5;
        HeroBond bond = HeroIdentityRules.FindBond(receiver, donor.instanceId);
        if (bond != null) cost += Math.Max(0, bond.affinity - bond.rivalry) / 15;
        return Math.Max(3, Math.Min(25, cost));
    }

    public static string AdministratorMessage(GameSaveData save)
    {
        if (save == null) return "Mestre, os registros do Nexus estão indisponíveis.";
        if (save.activeMission != null && save.activeMission.isTutorial)
            return "Mestre, estou acompanhando o sobrevivente. A vila está em chamas e a identidade dos invasores continua oculta.";
        if (save.activeMission != null && save.activeMission.isTutorialFirstFloor)
            return "Mestre, a equipe enfrenta três inimigos básicos no primeiro andar. Estou registrando o futuro MVP.";
        if (!save.tutorialCompleted)
            return TutorialRules.Guidance(save);
        HeroInstance dead = save.heroes == null ? null : save.heroes.FindLast(hero => hero != null && !hero.isAlive);
        if (dead != null && !string.IsNullOrEmpty(dead.deathEpitaph) && !string.IsNullOrEmpty(save.nexusEventText) &&
            save.nexusEventText.IndexOf(dead.displayName, StringComparison.CurrentCultureIgnoreCase) >= 0)
            return "Mestre… uma luz retornou à Deusa. O memorial de " + dead.displayName + " foi preservado.";
        if (save.activeMission != null) return "A conexão com a equipe permanece estável. Eu acompanharei cada sinal vindo da Torre.";
        if (save.heroes == null || !save.heroes.Exists(hero => hero != null && hero.isAlive))
            return "Bem-vindo ao Nexus, Mestre. Sou Isel. O altar aguarda sua primeira invocação.";
        HeroInstance priorityHero = null;
        int priority = 0;
        foreach (HeroInstance hero in save.heroes)
        {
            int current = HeroNeedPriority(hero);
            if (current <= priority) continue;
            priority = current;
            priorityHero = hero;
        }
        if (priorityHero != null)
            return "Mestre, relatório sobre " + priorityHero.displayName + ": " + HeroNeed(save, priorityHero);
        return "Nenhum herói possui uma necessidade urgente. A equipe está pronta para receber ordens, Mestre.";
    }

    public static string HeroNeed(GameSaveData save, HeroInstance hero)
    {
        if (hero == null) return "nenhum herói foi selecionado.";
        if (!hero.isAlive) return "seu nome permanece apenas no memorial do Nexus.";
        MentalStateRules.UpgradeHero(hero);
        if (hero.mentalState >= MentalState.Panic) return MentalStateRules.StatusMessage(hero).Replace("\n", " ") + " O Refeitório e as Estalagens são urgentes.";
        if (hero.trauma >= 45) return "carrega " + MentalStateRules.TraumaName(hero.trauma) + "; precisa de vários dias seguros no Alojamento.";
        if (hero.injuryDays > 0) return "precisa repousar; recuperação estimada em " + hero.injuryDays + " dia(s).";
        if (hero.currentHealth * 2 <= Math.Max(1, hero.maxHealth)) return "está com a vida baixa e precisa descansar.";
        if (hero.fatigue >= 70) return "está exausto e precisa descansar antes de outra expedição.";
        if (hero.stress >= 65) return "está sob estresse grave; o Refeitório e um dia de descanso são recomendados.";
        if (hero.morale <= 35) return "está com a moral baixa e precisa de descanso ou companhia.";
        bool noWeapon = string.IsNullOrEmpty(hero.equippedMainHandId);
        bool noArmor = string.IsNullOrEmpty(hero.equippedArmorId);
        if (noWeapon && noArmor) return "receberá somente uma espada enferrujada temporária na missão; ainda precisa de arma e armadura próprias.";
        if (noWeapon) return "receberá uma espada enferrujada temporária até obter uma arma forjada.";
        if (noArmor) return "precisa de uma armadura antes de entrar na Torre.";
        if (hero.level >= LevelCap(hero) && hero.starGrade < MaxPromotionStars())
            return "alcançou o limite de nível e já pode buscar a próxima evolução.";
        if (hero.level >= LevelCap(hero) && hero.starGrade == 6)
            return "alcançou 6 estrelas; a Ascensão ★7 exige o 100º andar, dez selos e o Núcleo do Ápice.";
        return "não possui uma necessidade urgente e está disponível para a equipe.";
    }

    static int HeroNeedPriority(HeroInstance hero)
    {
        if (hero == null || !hero.isAlive) return 0;
        if (hero.injuryDays > 0) return 600 + hero.injuryDays;
        if (hero.trauma >= 45) return 550 + hero.trauma;
        if (hero.currentHealth * 2 <= Math.Max(1, hero.maxHealth)) return 500;
        if (hero.fatigue >= 70) return 400 + hero.fatigue;
        if (hero.stress >= 65) return 300 + hero.stress;
        if (hero.morale <= 35) return 250 + (35 - hero.morale);
        if (string.IsNullOrEmpty(hero.equippedMainHandId) && string.IsNullOrEmpty(hero.equippedArmorId)) return 200;
        if (string.IsNullOrEmpty(hero.equippedMainHandId) || string.IsNullOrEmpty(hero.equippedArmorId)) return 150;
        if (hero.level >= LevelCap(hero) && hero.starGrade < HeroIdentityRules.MaxHeroStars) return 100;
        return 0;
    }

    static int MaxPromotionStars() => 6;

    static void ApplyInjury(HeroInstance hero, MissionRun run, int severity)
    {
        int mixed = unchecked(run.seed + hero.visualSeed * 31 + run.floor * 997);
        var random = new DeterministicRandom(mixed);
        hero.injuryType = (InjuryType)(1 + random.Range(0, 4));
        hero.injurySeverity = Math.Max(hero.injurySeverity, Math.Max(1, severity));
        hero.injuryDays = Math.Max(hero.injuryDays, hero.injurySeverity);
        hero.currentHealth = 1;
    }

    public static string InjuryName(InjuryType injury)
    {
        switch (injury)
        {
            case InjuryType.Bruised: return "Contusões";
            case InjuryType.Fracture: return "Fratura";
            case InjuryType.DeepWound: return "Ferida profunda";
            case InjuryType.ArcaneBurn: return "Queimadura arcana";
            default: return "Sem ferimentos";
        }
    }

    public static string ResolveDailyEvent(GameSaveData save)
    {
        if (save == null || save.heroes == null || save.lastNexusEventDay == save.campaignDay) return save == null ? "" : save.nexusEventText;
        save.lastNexusEventDay = save.campaignDay;
        var living = save.heroes.FindAll(hero => hero != null && hero.isAlive);
        if (living.Count == 0) return save.nexusEventText = "O Nexus permaneceu silencioso.";
        var random = new DeterministicRandom(unchecked(save.campaignDay * 92821 + living.Count * 3571));
        HeroInstance first = living[random.Range(0, living.Count)];
        int eventIndex = random.Range(0, living.Count > 1 ? 4 : 2);
        if (eventIndex == 0)
        {
            int found = 1 + FacilityLevel(save, NexusFacility.Storage) / 2;
            save.nexusMaterials += found;
            return save.nexusEventText = first.displayName + " encontrou " + found + " material(is) nos depósitos antigos.";
        }
        if (eventIndex == 1)
        {
            int morale = 3 + FacilityLevel(save, NexusFacility.Refectory);
            first.morale = Math.Min(100, first.morale + morale);
            first.stress = Math.Max(0, first.stress - morale);
            return save.nexusEventText = first.displayName + " fez uma boa refeição: moral +" + morale + " e estresse reduzido.";
        }
        HeroInstance second = living[(living.IndexOf(first) + 1 + random.Range(0, living.Count - 1)) % living.Count];
        if (eventIndex == 2)
        {
            HeroIdentityRules.RecordNexusInteraction(first, second, 5 + FacilityLevel(save, NexusFacility.Inn), 0);
            return save.nexusEventText = first.displayName + " e " + second.displayName + " compartilharam histórias nas estalagens e ficaram mais próximos.";
        }
        HeroIdentityRules.RecordNexusInteraction(first, second, 1, 3);
        first.morale = Math.Max(0, first.morale - 2);
        second.morale = Math.Max(0, second.morale - 2);
        return save.nexusEventText = first.displayName + " e " + second.displayName + " discutiram durante o treino.";
    }

    static string AwakeningName(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return "Muralha Inquebrável";
            case HeroRole.Duelist: return "Fio do Instante";
            case HeroRole.Ranger: return "Olho do Horizonte";
            case HeroRole.Arcanist: return "Núcleo Astral";
            case HeroRole.Support: return "Juramento Vital";
            default: return "Sangue da Vanguarda";
        }
    }

    static string AwakeningSkill(HeroRole role)
    {
        switch (role)
        {
            case HeroRole.Guardian: return "Égide do Nexus";
            case HeroRole.Duelist: return "Corte do Vazio";
            case HeroRole.Ranger: return "Marca Implacável";
            case HeroRole.Arcanist: return "Ruptura Astral";
            case HeroRole.Support: return "Pulso da Aurora";
            default: return "Investida do Destino";
        }
    }

    static string Roman(int value) => value == 1 ? "I" : value == 2 ? "II" : "III";
}
