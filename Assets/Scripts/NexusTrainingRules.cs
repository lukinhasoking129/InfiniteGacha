using System;
using System.Collections.Generic;

/// <summary>Resource-driven group training. Paid sessions resolve immediately and never award EXP.</summary>
public static class NexusTrainingRules
{
    public const int SessionMinutes = 0;
    public const int MaximumOfflineHours = 0;

    public static int Capacity(GameSaveData save)
    {
        NexusBuildingState ground = NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround);
        int level = ground == null ? 0 : Math.Max(1, ground.level);
        if (HeroProgressionRules.Enabled(save)) return level <= 0 ? 0 : Math.Min(4,1+(level-1)/2);
        return level <= 0 ? 0 : Math.Min(4, 1 + (level - 1) / 3);
    }

    public static List<HeroInstance> AssignedHeroes(GameSaveData save)
    {
        var result = new List<HeroInstance>();
        if (save == null || save.heroes == null) return result;
        Ensure(save);
        foreach (string id in save.nexusTrainingHeroIds)
        {
            HeroInstance hero = save.heroes.Find(value => value != null && value.isAlive && value.instanceId == id);
            if (hero != null) result.Add(hero);
        }
        return result;
    }

    public static HeroInstance AssignedHero(GameSaveData save)
    {
        List<HeroInstance> assigned = AssignedHeroes(save);
        return assigned.Count == 0 ? null : assigned[0];
    }

    public static bool IsAssigned(GameSaveData save, HeroInstance hero)
    {
        Ensure(save);
        return hero != null && save != null && save.nexusTrainingHeroIds.Contains(hero.instanceId);
    }

    public static bool Assign(GameSaveData save, string heroId, long utcTicks, out string message)
    {
        if (save == null) { message = "Dados do Nexus indisponíveis."; return false; }
        Ensure(save);
        HeroInstance hero = save.heroes == null ? null : save.heroes.Find(item => item != null && item.instanceId == heroId);
        if (save.nexusTrainingHeroIds.Contains(heroId)) return Unassign(save, heroId, out message);
        if (!CanAssign(save, hero, out message)) return false;
        save.nexusTrainingHeroIds.Add(heroId);
        save.nexusTrainingHeroId = save.nexusTrainingHeroIds[0];
        message = hero.displayName + " foi incluído no grupo de treino (" + save.nexusTrainingHeroIds.Count + "/" + Capacity(save) +
            "). Use TREINAR GRUPO para consumir suprimentos e iniciar a sessão.";
        return true;
    }

    public static bool TrainAssigned(GameSaveData save, string heroId, out string message)
    {
        if (save == null) { message = "Dados do Nexus indisponíveis."; return false; }
        Ensure(save);
        HeroInstance hero = save.heroes == null ? null : save.heroes.Find(item => item != null && item.instanceId == heroId);
        if (hero == null || !save.nexusTrainingHeroIds.Contains(heroId))
        { message = "Atribua esse herói ao Campo antes de repetir a sessão."; return false; }
        return RunGroupSession(save, out message);
    }

    public static bool CanTrainAssigned(GameSaveData save, HeroInstance hero, out string reason)
    {
        if (hero != null && DungeonActivityRules.IsReserved(save, hero.instanceId)) { reason = DungeonText.Source("reserved"); return false; }
        if (save == null) { reason = "Dados indisponíveis"; return false; }
        Ensure(save);
        if (hero == null || !save.nexusTrainingHeroIds.Contains(hero.instanceId))
        { reason = "Não atribuído"; return false; }
        if (save.activeMission != null) { reason = "Missão em andamento"; return false; }
        if (hero.injuryDays > 0) { reason = "Em recuperação"; return false; }
        if (hero.fatigue >= 90) { reason = "Fadiga muito alta"; return false; }
        if (!DormitoryRules.CanAccess(save, hero, NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround))) { reason = SettlementText.Get("settlement.accessDenied"); return false; }
        if (hero.trauma >= 70) { reason = "Trauma muito alto"; return false; }
        if (save.nexusTrainingFocus == TrainingFocus.WeaponUse && !TrainingEffectRules.HasEquipment(hero))
        { reason = GameText.GetSource("training78.equipFirst"); return false; }
        int cost = Math.Max(1, AssignedHeroes(save).Count);
        if (save.trainingSupplies < cost) { reason = "Exige " + cost + " suprimentos"; return false; }
        reason = "Treinar grupo • " + cost + " suprimento(s)";
        return true;
    }

    public static bool CanAssign(GameSaveData save, HeroInstance hero, out string reason)
    {
        if (hero != null && DungeonActivityRules.IsReserved(save, hero.instanceId)) { reason = DungeonText.Source("reserved"); return false; }
        if (save == null) { reason = "Dados indisponíveis"; return false; }
        Ensure(save);
        if (save.activeMission != null) { reason = "Missão em andamento"; return false; }
        if (NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround) == null)
        { reason = "Campo não construído"; return false; }
        if (hero == null || !hero.isAlive) { reason = "Herói indisponível"; return false; }
        if (HeroProgressionRules.Enabled(save) && (hero.instanceId == save.progression.instructorId ||
            save.progression.physicalSessions.Exists(x => x.heroId == hero.instanceId)))
        { reason = ProgressionText.Get("instructorBusy"); return false; }
        if (!DormitoryRules.CanAccess(save, hero, NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround))) { reason = SettlementText.Get("settlement.accessDenied"); return false; }
        if (hero.injuryDays > 0) { reason = "Em recuperação"; return false; }
        if (hero.fatigue >= 90) { reason = "Fadiga muito alta"; return false; }
        if (hero.trauma >= 70) { reason = "Trauma muito alto"; return false; }
        if (save.nexusTrainingHeroIds.Contains(hero.instanceId)) { reason = "Já atribuído"; return true; }
        if ((HeroProgressionRules.Enabled(save) ? TrainingFacilityRules.OccupiedSeats(save) : save.nexusTrainingHeroIds.Count) >= Capacity(save))
        { reason = "Vagas ocupadas"; return false; }
        if (save.trainingSupplies <= 0) { reason = "Sem suprimentos"; return false; }
        reason = "Pronto para treinar";
        return true;
    }

    static bool RunGroupSession(GameSaveData save, out string message)
    {
        if (save.activeMission != null) { message = "Finalize a expedição antes de treinar."; return false; }
        NexusBuildingState ground = NexusBaseRules.FindFirst(save, NexusBuildingType.TrainingGround);
        if (ground == null) { message = "Construa um Campo de Treinamento primeiro."; return false; }
        List<HeroInstance> group = AssignedHeroes(save);
        foreach (var person in group) if (!DormitoryRules.CanAccess(save, person, ground)) { message = SettlementText.Get("settlement.accessDenied"); return false; }
        if (group.Count == 0) { message = "Atribua de um a quatro heróis antes da sessão."; return false; }
        if (HeroProgressionRules.Enabled(save) && save.nexusTrainingFocus == TrainingFocus.Attack)
            return TrainingFacilityRules.StartPhysical(save, group[0], DateTime.UtcNow.Ticks, out message);
        foreach (HeroInstance hero in group)
            if (HeroProgressionRules.Enabled(save) && save.progression.physicalSessions.Exists(x=>x.heroId==hero.instanceId))
            { message=ProgressionText.Get("instructorBusy");return false; }
        foreach (HeroInstance hero in group)
            if (hero.injuryDays > 0 || hero.fatigue >= 90 || hero.trauma >= 70)
            { message = hero.displayName + " precisa se recuperar antes de treinar."; return false; }
        foreach (HeroInstance hero in group)
            if (save.nexusTrainingFocus == TrainingFocus.WeaponUse && !TrainingEffectRules.HasEquipment(hero))
            { message = hero.displayName + " — " + GameText.GetSource("training78.equipFirst"); return false; }
        int cost = group.Count;
        if (save.trainingSupplies < cost) { message = "A sessão de " + group.Count + " heróis exige " + cost + " suprimentos."; return false; }

        save.trainingSupplies -= cost;
        save.nexusTrainingSessionsCompleted++;
        var outcomes = new List<string>();
        for (int i = 0; i < group.Count; i++)
        {
            HeroInstance hero = group[i];
            hero.fatigue = Math.Min(100, hero.fatigue + 4 + Math.Max(0, group.Count - 1));
            hero.trainingSessions++;
            int seed = unchecked(save.worldSeed ^ hero.visualSeed ^ save.nexusTrainingSessionsCompleted * 7919);
            int researchIntensity = NexusResearchRules.FacilityPerformancePercent(save) / 10;
            string development = HeroDevelopmentRules.ApplyTraining(hero, save.nexusTrainingFocus,
                Math.Max(1, ground.level + researchIntensity + TrainingFacilityRules.InstructorBonus(save,hero)), seed);
            string cooperation = ResolveCooperativeGrowth(hero, group, seed, HeroProgressionRules.Enabled(save), save.nexusTrainingFocus);
            outcomes.Add(hero.displayName + " — " + development + (string.IsNullOrWhiteSpace(cooperation) ? "" : " " + cooperation));
        }
        HeroDeploymentRules.ResolveAllTeamControl(save);
        message = "TREINO COLETIVO • " + group.Count + " herói(s) • custo " + cost + " suprimentos • sem EXP.\n" +
            string.Join("\n", outcomes.ToArray());
        return true;
    }

    static string ResolveCooperativeGrowth(HeroInstance hero, List<HeroInstance> group, int seed, bool strict, TrainingFocus focus)
    {
        if (hero == null) return "";
        HeroSkillRules.Ensure(hero);
        int own = TrainingPower(hero);
        int quality = 0;
        string relation = "treino solo";
        foreach (HeroInstance partner in group)
        {
            if (partner == null || partner == hero) continue;
            int other = TrainingPower(partner);
            if (other * 100 >= own * 75 && other * 100 <= own * 135)
            { quality = Math.Max(quality, 2); relation = "parceiro de nível compatível"; }
            else if (other * 100 > own * 135)
            {
                var mentorRoll = new DeterministicRandom(unchecked(seed ^ partner.visualSeed ^ 0x4D454E54));
                if (mentorRoll.Range(0, 100) < 42) { quality = Math.Max(quality, 3); relation = "salto raro ao acompanhar alguém muito superior"; }
                else if (quality == 0) relation = "não conseguiu acompanhar o parceiro muito superior";
            }
        }
        if (hero.abilities == null || hero.abilities.Count == 0) return relation + "; nenhuma habilidade consolidada para refinar.";
        if (strict && group.Count > 1 && quality == 0) return ProgressionText.Get("inferiorNoGrowth");
        List<HeroSkillInstance> candidates = hero.abilities.FindAll(skill => TrainingEffectRules.CanRefine(hero, focus, skill));
        if (candidates.Count == 0) return GameText.GetSource("training78.noCompatible");
        var random = new DeterministicRandom(unchecked(seed ^ hero.trainingSessions * 104729));
        HeroSkillInstance skill = candidates[random.Range(0, candidates.Count)];
        if (skill == null) return relation + ".";
        if (skill.level >= 4 && quality < 2)
            return relation + "; " + skill.displayName + " Nvl. " + skill.level + " exige parceiro compatível/superior ou experiência real de combate.";
        int chance = quality == 3 ? 78 : quality == 2 ? 48 : group.Count <= 1 ? 18 : 8;
        if (random.Range(0, 100) >= chance) return relation + "; a habilidade não avançou nesta sessão.";
        int gain = quality == 3 && random.Range(0, 100) < 35 ? 2 : 1;
        int before = skill.level;
        skill.level = Math.Min(10, skill.level + gain);
        if (hero.abilities.Count > 0 && hero.abilities[0] == skill) hero.primarySkillLevel = skill.level;
        return relation + "; " + skill.displayName + " avançou do Nvl. " + before + " para o Nvl. " + skill.level + ".";
    }

    static int TrainingPower(HeroInstance hero)
    {
        int bestSkill = 0;
        if (hero != null && hero.abilities != null)
            foreach (HeroSkillInstance skill in hero.abilities) if (skill != null) bestSkill = Math.Max(bestSkill, skill.level);
        return hero == null ? 1 : Math.Max(1, hero.level * 10 + hero.starGrade * 8 + bestSkill * 5);
    }

    public static bool Unassign(GameSaveData save, long utcTicks, out string message)
    {
        HeroInstance first = AssignedHero(save);
        return first != null ? Unassign(save, first.instanceId, out message) : Fail(out message);
    }

    public static bool Unassign(GameSaveData save, string heroId, out string message)
    {
        Ensure(save);
        HeroInstance hero = save.heroes == null ? null : save.heroes.Find(value => value != null && value.instanceId == heroId);
        if (!save.nexusTrainingHeroIds.Remove(heroId)) { message = "Esse herói não está treinando."; return false; }
        save.nexusTrainingHeroId = save.nexusTrainingHeroIds.Count == 0 ? null : save.nexusTrainingHeroIds[0];
        message = (hero == null ? "O herói" : hero.displayName) + " deixou o Campo de Treino.";
        return true;
    }

    static bool Fail(out string message) { message = "Nenhum herói está designado ao treinamento."; return false; }

    public static bool Accrue(GameSaveData save, long utcTicks, out string message)
    {
        Ensure(save); return TrainingFacilityRules.CompletePhysical(save, utcTicks, out message);
    }

    public static string Status(GameSaveData save)
    {
        List<HeroInstance> assigned = AssignedHeroes(save);
        if (assigned.Count == 0) return "Nenhum herói treinando. Selecione um herói e use ATRIBUIR.";
        var names = new List<string>();
        foreach (HeroInstance hero in assigned) names.Add(hero.displayName);
        return string.Join(", ", names.ToArray()) + " • " + assigned.Count + "/" + Capacity(save) +
            " • foco " + CampaignRules.TrainingName(save.nexusTrainingFocus) + " • sem EXP • " + save.trainingSupplies + " suprimentos";
    }

    static void Ensure(GameSaveData save)
    {
        if (save == null) return;
        if (save.nexusTrainingHeroIds == null) save.nexusTrainingHeroIds = new List<string>();
        if (save.nexusTrainingHeroIds.Count == 0 && !string.IsNullOrWhiteSpace(save.nexusTrainingHeroId))
            save.nexusTrainingHeroIds.Add(save.nexusTrainingHeroId);
        save.nexusTrainingHeroIds.RemoveAll(id => string.IsNullOrWhiteSpace(id) || save.heroes == null ||
            !save.heroes.Exists(hero => hero != null && hero.isAlive && hero.instanceId == id));
        while (save.nexusTrainingHeroIds.Count > Capacity(save)) save.nexusTrainingHeroIds.RemoveAt(save.nexusTrainingHeroIds.Count - 1);
    }
}
