using System;
using System.Collections.Generic;

public enum NexusResearchTrack
{
    HeroReaction,
    FacilityPerformance,
    DungeonDepth
}

/// <summary>
/// Persistent research shared by the Library, Magic Research Laboratory and
/// their fused Magic Hall. Ten gems always buy one base point; facilities and
/// researchers only accelerate bonus-point progress, never alter that price.
/// </summary>
public static class NexusResearchRules
{
    public const int GemCostPerPoint = 10;
    public const int MaxLevel = 10;

    public static bool IsResearchFacility(NexusBuildingState building) => building != null &&
        (building.type == NexusBuildingType.MagicResearchLaboratory ||
         building.type == NexusBuildingType.Library || building.type == NexusBuildingType.MagicHall);

    public static int FacilityLevel(GameSaveData save)
    {
        NexusBuildingState hall = NexusBaseRules.FindFirst(save, NexusBuildingType.MagicHall);
        if (hall != null) return Math.Max(1, hall.level);
        NexusBuildingState laboratory = NexusBaseRules.FindFirst(save, NexusBuildingType.MagicResearchLaboratory);
        NexusBuildingState library = NexusBaseRules.FindFirst(save, NexusBuildingType.Library);
        return Math.Max(laboratory == null ? 0 : laboratory.level, library == null ? 0 : library.level);
    }

    public static bool IsUnlocked(GameSaveData save, NexusResearchTrack track)
    {
        int requiredFacilityLevel = 1 + (int)track;
        return FacilityLevel(save) >= requiredFacilityLevel;
    }

    public static int Level(GameSaveData save, NexusResearchTrack track)
    {
        if (save == null) return 0;
        switch (track)
        {
            case NexusResearchTrack.FacilityPerformance: return Math.Max(0, save.facilityPerformanceResearchLevel);
            case NexusResearchTrack.DungeonDepth: return Math.Max(0, save.dungeonDepthResearchLevel);
            default: return Math.Max(0, save.heroReactionResearchLevel);
        }
    }

    public static int Points(GameSaveData save, NexusResearchTrack track)
    {
        if (save == null) return 0;
        switch (track)
        {
            case NexusResearchTrack.FacilityPerformance: return Math.Max(0, save.facilityPerformanceResearchPoints);
            case NexusResearchTrack.DungeonDepth: return Math.Max(0, save.dungeonDepthResearchPoints);
            default: return Math.Max(0, save.heroReactionResearchPoints);
        }
    }

    public static int PointsRequired(int currentLevel) => currentLevel >= MaxLevel ? 0 : 30 + Math.Max(0, currentLevel) * 30;

    public static string TrackName(NexusResearchTrack track)
    {
        switch (track)
        {
            case NexusResearchTrack.FacilityPerformance: return "Performance das Instalações";
            case NexusResearchTrack.DungeonDepth: return "Aprofundamento das Dungeons";
            default: return "Tempo de Reação dos Heróis";
        }
    }

    public static string TrackBenefit(GameSaveData save, NexusResearchTrack track)
    {
        int level = Level(save, track);
        switch (track)
        {
            case NexusResearchTrack.FacilityPerformance:
                if (SettlementRules.Enabled(save)) return SettlementText.Get(level == 0 ? "settlement.researchBenefit0" : "settlement.researchBenefit");
                return level == 0 ? "Nível 1: melhora em 5% a produção e os sistemas das instalações." :
                    "Efeito atual: instalações operam com +" + FacilityPerformancePercent(save) + "% de eficiência.";
            case NexusResearchTrack.DungeonDepth:
                return level == 0 ? "Nível 1: revela antecipadamente o objetivo provável e parte da oposição." :
                    "Efeito atual: dossiê antecipado nível " + level + ", com " + DungeonIntelFacts(save) + " camada(s) de informação.";
            default:
                return level == 0 ? "Nível 1: heróis compreendem seus status, habilidades e o dossiê do Mestre; passam a recomendar treino e função." :
                    "Efeito atual: reação em combate +" + ReactionCombatBonusPercent(save) + "% para os " +
                    ReactionBeneficiaryCapacity(save) + " heróis mais utilizados. " + ReactionBeneficiarySummary(save);
        }
    }

    public static bool IsEligibleResearcher(HeroInstance hero)
    {
        if (hero == null || !hero.isAlive) return false;
        string job = (hero.profession ?? "").ToLowerInvariant();
        bool intellectualTrade = job.Contains("estud") || job.Contains("escrib") || job.Contains("acad") ||
            job.Contains("alquim") || job.Contains("herbal") || job.Contains("mago") || job.Contains("astr") ||
            job.Contains("pesquis") || job.Contains("bibliotec") || job.Contains("curandeir") || job.Contains("sacerd");
        return hero.role == HeroRole.Arcanist || hero.magicAffinity != MagicAffinity.None || intellectualTrade || hero.intelligence >= 18;
    }

    public static List<HeroInstance> Researchers(GameSaveData save, NexusBuildingState building)
    {
        var result = new List<HeroInstance>();
        if (save == null || building == null || save.heroes == null) return result;
        var ids = new List<string>();
        if (!string.IsNullOrWhiteSpace(building.chiefWorkerId)) ids.Add(building.chiefWorkerId);
        if (building.assistantWorkerIds != null) ids.AddRange(building.assistantWorkerIds);
        NexusStaffDepartmentState general = NexusStaffingRules.Department(building, WorkshopDepartment.General, true);
        if (general != null)
        {
            if (!string.IsNullOrWhiteSpace(general.chiefWorkerId) && !ids.Contains(general.chiefWorkerId)) ids.Add(general.chiefWorkerId);
            if (general.assistantWorkerIds != null) foreach (string id in general.assistantWorkerIds) if (!ids.Contains(id)) ids.Add(id);
        }
        foreach (string id in ids)
        {
            HeroInstance hero = save.heroes.Find(value => value != null && value.instanceId == id);
            if (IsEligibleResearcher(hero)) result.Add(hero);
        }
        return result;
    }

    public static int EfficiencyPercent(GameSaveData save, NexusBuildingState building)
    {
        int percent = 100 + Math.Max(0, (building == null ? FacilityLevel(save) : building.level) - 1) * 10;
        foreach (HeroInstance hero in Researchers(save, building))
        {
            int intellectualAptitude = 0;
            if (hero.aptitudes != null) foreach (HeroAptitudeInstance aptitude in hero.aptitudes)
                if (aptitude != null && (aptitude.type == HeroAptitudeType.Herbalism || aptitude.type == HeroAptitudeType.Crafting ||
                    aptitude.type == HeroAptitudeType.Logistics)) intellectualAptitude += Math.Max(1, aptitude.level);
            percent += 8 + Math.Min(22, hero.intelligence / 4 + intellectualAptitude * 2);
        }
        return Math.Max(100, Math.Min(300, percent));
    }

    public static bool TryBuyAndAllocatePoint(GameSaveData save, NexusBuildingState building, NexusResearchTrack track, out string message)
    {
        if (save == null || !IsResearchFacility(building)) { message = "Selecione a Biblioteca, o Laboratório de Pesquisa ou o Salão Mágico."; return false; }
        if (save.activeMission != null) { message = "A pesquisa não pode ser reorganizada durante uma missão."; return false; }
        if (!IsUnlocked(save, track))
        { message = TrackName(track) + " exige instalação de pesquisa nível " + (1 + (int)track) + ". No nível 1, somente Tempo de Reação está disponível."; return false; }
        if (Level(save, track) >= MaxLevel) { message = TrackName(track) + " já está no nível máximo."; return false; }
        List<HeroInstance> researchers = Researchers(save, building);
        if (researchers.Count == 0)
        { message = "Designe ao menos um mago, estudioso ou profissional intelectual como chefe/assistente desta instalação."; return false; }
        if (save.gems < GemCostPerPoint) { message = "Cada ponto exige 10 gemas. Faltam " + (GemCostPerPoint - save.gems) + "."; return false; }
        save.gems -= GemCostPerPoint;
        GameEventBus.Publish(new GemSpent(GemCostPerPoint, "research"));
        int efficiency = EfficiencyPercent(save, building);
        int awarded = 1;
        save.researchEfficiencyProgress += Math.Max(0, efficiency - 100);
        while (save.researchEfficiencyProgress >= 100) { save.researchEfficiencyProgress -= 100; awarded++; }
        int previousLevel = Level(save, track);
        AddPoints(save, track, awarded);
        ApplyResearchBurden(save, researchers);
        int currentLevel = Level(save, track);
        message = "10 gemas convertidas em " + awarded + (awarded == 1 ? " ponto" : " pontos") + " para " + TrackName(track) +
            " • eficiência " + efficiency + "%" + (currentLevel > previousLevel ? " • NÍVEL " + currentLevel + " ALCANÇADO" : "") + ".";
        return true;
    }

    static void AddPoints(GameSaveData save, NexusResearchTrack track, int amount)
    {
        int level = Level(save, track);
        int points = Points(save, track) + Math.Max(0, amount);
        while (level < MaxLevel && points >= PointsRequired(level))
        {
            points -= PointsRequired(level);
            level++;
        }
        switch (track)
        {
            case NexusResearchTrack.FacilityPerformance:
                save.facilityPerformanceResearchLevel = level; save.facilityPerformanceResearchPoints = points; break;
            case NexusResearchTrack.DungeonDepth:
                save.dungeonDepthResearchLevel = level; save.dungeonDepthResearchPoints = points; break;
            default:
                save.heroReactionResearchLevel = level; save.heroReactionResearchPoints = points; break;
        }
    }

    static void ApplyResearchBurden(GameSaveData save, List<HeroInstance> researchers)
    {
        foreach (HeroInstance hero in researchers)
        {
            if (hero.researchSessionDay != save.campaignDay)
            { hero.researchSessionDay = save.campaignDay; hero.researchSessionsToday = 0; }
            hero.researchSessionsToday++;
            if (hero.researchSessionsToday <= 6) continue;
            int excess = hero.researchSessionsToday - 6;
            hero.researchDiscontent = Math.Min(100, hero.researchDiscontent + 2 + excess);
            hero.stress = Math.Min(100, hero.stress + 1 + excess / 2);
            if (hero.researchSessionsToday % 3 == 0) hero.masterApproval = Math.Max(0, hero.masterApproval - 1);
            hero.lastMasterDecision = "Pesquisa prolongada no mesmo dia causou descontentamento (" + hero.researchDiscontent + "/100).";
        }
    }

    public static int ReactionCombatBonusPercent(GameSaveData save) => Math.Min(15, Level(save, NexusResearchTrack.HeroReaction) * 2);
    public static int ReactionCombatBonusPercent(GameSaveData save, HeroInstance hero) =>
        IsReactionBeneficiary(save, hero) ? ReactionCombatBonusPercent(save) : 0;
    public static int FacilityPerformancePercent(GameSaveData save) => SettlementRules.Enabled(save) ? 0 : Math.Min(50, Level(save, NexusResearchTrack.FacilityPerformance) * 5);
    public static int DungeonIntelFacts(GameSaveData save) => Math.Min(5, Level(save, NexusResearchTrack.DungeonDepth));
    public static bool HeroSelfAwarenessUnlocked(GameSaveData save) => Level(save, NexusResearchTrack.HeroReaction) >= 1;
    public static bool HeroSelfAwarenessUnlocked(GameSaveData save, HeroInstance hero) => IsReactionBeneficiary(save, hero);

    public static int ReactionBeneficiaryCapacity(GameSaveData save)
    {
        int level = Level(save, NexusResearchTrack.HeroReaction);
        return level <= 0 ? 0 : Math.Min(10, level + 1);
    }

    public static int HeroUsageScore(HeroInstance hero)
    {
        if (hero == null || !hero.isAlive) return -1;
        return Math.Max(0, hero.missionsCompleted) * 1000 + Math.Max(0, hero.enemiesDefeated) * 25 +
            Math.Max(0, hero.mvpCount) * 100 + Math.Max(0, hero.squadDutyExperience) * 3 +
            Math.Max(0, hero.trainingSessions) * 8 + Math.Max(1, hero.level) * 2;
    }

    public static List<HeroInstance> ReactionBeneficiaries(GameSaveData save)
    {
        var result = new List<HeroInstance>();
        if (!HeroSelfAwarenessUnlocked(save) || save == null || save.heroes == null) return result;
        foreach (HeroInstance hero in save.heroes) if (hero != null && hero.isAlive) result.Add(hero);
        result.Sort((a, b) =>
        {
            int score = HeroUsageScore(b).CompareTo(HeroUsageScore(a));
            if (score != 0) return score;
            int mission = b.missionsCompleted.CompareTo(a.missionsCompleted);
            if (mission != 0) return mission;
            return string.Compare(a.instanceId, b.instanceId, StringComparison.Ordinal);
        });
        int capacity = ReactionBeneficiaryCapacity(save);
        if (result.Count > capacity) result.RemoveRange(capacity, result.Count - capacity);
        return result;
    }

    public static bool IsReactionBeneficiary(GameSaveData save, HeroInstance hero)
    {
        if (hero == null || !hero.isAlive) return false;
        return ReactionBeneficiaries(save).Exists(value => value != null && value.instanceId == hero.instanceId);
    }

    public static string ReactionBeneficiarySummary(GameSaveData save)
    {
        List<HeroInstance> heroes = ReactionBeneficiaries(save);
        if (heroes.Count == 0) return "Nenhum beneficiário ativo.";
        var names = new List<string>();
        foreach (HeroInstance hero in heroes) names.Add(hero.displayName);
        return "Beneficiários: " + string.Join(", ", names.ToArray()) + ".";
    }

    public static string HeroRecommendation(GameSaveData save, HeroInstance hero)
    {
        if (hero == null) return "Sem herói.";
        if (!HeroSelfAwarenessUnlocked(save)) return "AUTOPERCEPÇÃO BLOQUEADA • pesquise Tempo de Reação nível 1.";
        if (!HeroSelfAwarenessUnlocked(save, hero))
            return "AUTOPERCEPÇÃO AINDA INATIVA • no nível atual, a pesquisa alcança somente os heróis mais utilizados.";
        string function = HeroIdentityRules.SquadDutyName(HeroClassRules.RecommendedDuty(hero));
        string training = HeroClassRules.RecommendedTraining(hero);
        return "RECOMENDAÇÃO DE " + hero.displayName.ToUpperInvariant() + " • função " + function + " • treino " + training +
            " • classe " + HeroClassRules.DisplayClass(hero);
    }

    public static string StaffingRecommendation(GameSaveData save, NexusBuildingState building, HeroInstance hero)
    {
        if (hero == null || building == null) return "NEUTRO";
        bool trainingNow = save != null && save.nexusTrainingHeroIds != null && save.nexusTrainingHeroIds.Contains(hero.instanceId);
        bool research = IsResearchFacility(building);
        bool recommended = research ? IsEligibleResearcher(hero) : NexusStaffingRules.IsProfessionCompatible(building, hero);
        if (trainingNow) return "EVITE AGORA • treino em grupo ativo";
        return recommended ? "RECOMENDADO • favorece seu desenvolvimento" : "POUCO INDICADO • não usa suas melhores aptidões";
    }
}
