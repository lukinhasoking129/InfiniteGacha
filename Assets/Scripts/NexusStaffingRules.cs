using System;
using System.Collections.Generic;

/// <summary>Persistent chief/assistant assignments for Nexus installations.</summary>
public static class NexusStaffingRules
{
    public static bool Unlocked(GameSaveData save) =>
        NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) != null;

    public static bool UnlockedFor(GameSaveData save, NexusBuildingState building) => building != null &&
        (NexusResearchRules.IsResearchFacility(building) || Unlocked(save));

    public static int AssistantCapacity(NexusBuildingState building)
    {
        if (building == null) return 0;
        return 2 + Math.Max(0, Math.Min(3, (Math.Max(1, building.level) - 1) / 3));
    }

    public static NexusBuildingState AssignedBuilding(GameSaveData save, string heroId)
    {
        if (save?.nexusBuildings == null || string.IsNullOrEmpty(heroId)) return null;
        foreach (NexusBuildingState building in save.nexusBuildings)
            if (building != null && (building.chiefWorkerId == heroId ||
                building.assistantWorkerIds != null && building.assistantWorkerIds.Contains(heroId) ||
                building.staffDepartments != null && building.staffDepartments.Exists(department => department != null &&
                    (department.chiefWorkerId == heroId || department.assistantWorkerIds != null && department.assistantWorkerIds.Contains(heroId))))) return building;
        return null;
    }

    public static bool IsCraftingWorker(GameSaveData save, string heroId)
    {
        NexusBuildingState building = AssignedBuilding(save, heroId);
        return building != null && (building.type == NexusBuildingType.Forge || building.type == NexusBuildingType.Smithy ||
            building.type == NexusBuildingType.Carpentry || building.type == NexusBuildingType.ReinforcementFacility ||
            building.type == NexusBuildingType.EquipmentWorkshop);
    }

    public static bool TryAssignChief(GameSaveData save, string buildingId, string heroId, out string message)
        => TryAssignChief(save, buildingId, heroId, WorkshopDepartment.General, out message);

    public static bool TryAssignChief(GameSaveData save, string buildingId, string heroId, WorkshopDepartment department, out string message)
    {
        if (!CanAssign(save, buildingId, heroId, out NexusBuildingState building, out HeroInstance hero, out message)) return false;
        RemoveFromAll(save, heroId);
        NexusStaffDepartmentState state = Department(building, department, true);
        state.chiefWorkerId = heroId;
        SyncLegacyGeneral(building, state);
        message = hero.displayName + " tornou-se " + ChiefTitle(department).ToLowerInvariant() + " de " + NexusBuildingCatalog.Get(building).name +
            ". A designação não impede combate ou treino; o jogador decide onde a pessoa será mais útil.";
        return true;
    }

    public static bool TryAssignAssistant(GameSaveData save, string buildingId, string heroId, out string message)
        => TryAssignAssistant(save, buildingId, heroId, WorkshopDepartment.General, out message);

    public static bool TryAssignAssistant(GameSaveData save, string buildingId, string heroId, WorkshopDepartment department, out string message)
    {
        if (!CanAssign(save, buildingId, heroId, out NexusBuildingState building, out HeroInstance hero, out message)) return false;
        NexusStaffDepartmentState state = Department(building, department, true);
        if (state.assistantWorkerIds.Count >= AssistantCapacity(building))
        { message = "Todas as vagas de assistente desta instalação estão ocupadas."; return false; }
        RemoveFromAll(save, heroId);
        state.assistantWorkerIds.Add(heroId);
        SyncLegacyGeneral(building, state);
        message = hero.displayName + " foi designado como assistente de " + DepartmentName(department).ToLowerInvariant() + " em " + NexusBuildingCatalog.Get(building).name +
            ". Ainda pode integrar uma equipe de missão ou treinar.";
        return true;
    }

    public static bool TryUnassign(GameSaveData save, string buildingId, string heroId, out string message)
        => TryUnassign(save, buildingId, heroId, WorkshopDepartment.General, out message);

    public static bool TryUnassign(GameSaveData save, string buildingId, string heroId, WorkshopDepartment department, out string message)
    {
        NexusBuildingState building = NexusBaseRules.Find(save, buildingId);
        if (building == null || string.IsNullOrEmpty(heroId)) { message = "Designação inválida."; return false; }
        NexusStaffDepartmentState state = Department(building, department, true);
        bool changed = state.chiefWorkerId == heroId;
        if (changed) state.chiefWorkerId = null;
        if (state.assistantWorkerIds != null) changed |= state.assistantWorkerIds.Remove(heroId);
        SyncLegacyGeneral(building, state);
        HeroInstance hero = save.heroes?.Find(item => item != null && item.instanceId == heroId);
        message = changed ? (hero?.displayName ?? "O trabalhador") + " deixou a instalação." : "Esse herói não trabalha nesta instalação.";
        return changed;
    }

    public static string Status(GameSaveData save, NexusBuildingState building)
        => Status(save, building, WorkshopDepartment.General);

    public static string Status(GameSaveData save, NexusBuildingState building, WorkshopDepartment department)
    {
        if (building == null) return "Sem instalação selecionada.";
        if (!UnlockedFor(save, building)) return "Equipe de trabalho bloqueada: funda a Oficina de Equipamentos.";
        NexusStaffDepartmentState state = Department(building, department, true);
        string chief = Name(save, state.chiefWorkerId) ?? "vaga";
        int assistants = state.assistantWorkerIds == null ? 0 : state.assistantWorkerIds.Count;
        return DepartmentName(department) + " • " + ChiefTitle(department) + ": " + chief + " • Assistentes: " + assistants + "/" + AssistantCapacity(building);
    }

    static bool CanAssign(GameSaveData save, string buildingId, string heroId, out NexusBuildingState building,
        out HeroInstance hero, out string message)
    {
        building = NexusBaseRules.Find(save, buildingId);
        hero = save?.heroes?.Find(item => item != null && item.instanceId == heroId);
        if (building == null) { message = "Selecione uma instalação válida."; return false; }
        if (!UnlockedFor(save, building)) { message = "Funda a Oficina de Equipamentos para organizar esta equipe de trabalho."; return false; }
        if (hero == null || !hero.isAlive) { message = "Escolha uma pessoa viva do Nexus."; return false; }
        if (!DormitoryRules.CanAccess(save, hero, building)) { message = SettlementText.Get("settlement.accessDenied"); return false; }
        message = "Designação disponível.";
        return true;
    }

    static void RemoveFromAll(GameSaveData save, string heroId)
    {
        if (save?.nexusBuildings == null) return;
        foreach (NexusBuildingState other in save.nexusBuildings)
        {
            if (other == null) continue;
            if (other.chiefWorkerId == heroId) other.chiefWorkerId = null;
            other.assistantWorkerIds?.Remove(heroId);
            if (other.staffDepartments != null) foreach (NexusStaffDepartmentState department in other.staffDepartments)
            {
                if (department == null) continue;
                if (department.chiefWorkerId == heroId) department.chiefWorkerId = null;
                department.assistantWorkerIds?.Remove(heroId);
            }
        }
    }

    public static NexusStaffDepartmentState Department(NexusBuildingState building, WorkshopDepartment requested, bool create)
    {
        if (building == null) return null;
        if (building.type != NexusBuildingType.EquipmentWorkshop) requested = WorkshopDepartment.General;
        if (building.staffDepartments == null) building.staffDepartments = new List<NexusStaffDepartmentState>();
        NexusStaffDepartmentState state = building.staffDepartments.Find(value => value != null && value.department == requested);
        if (state == null && create)
        {
            state = new NexusStaffDepartmentState { department = requested };
            if (requested == WorkshopDepartment.General)
            {
                state.chiefWorkerId = building.chiefWorkerId;
                if (building.assistantWorkerIds != null) state.assistantWorkerIds.AddRange(building.assistantWorkerIds);
            }
            building.staffDepartments.Add(state);
        }
        if (state != null && state.assistantWorkerIds == null) state.assistantWorkerIds = new List<string>();
        return state;
    }

    static void SyncLegacyGeneral(NexusBuildingState building, NexusStaffDepartmentState state)
    {
        if (building == null || state == null || state.department != WorkshopDepartment.General) return;
        building.chiefWorkerId = state.chiefWorkerId;
        building.assistantWorkerIds = new List<string>(state.assistantWorkerIds ?? new List<string>());
    }

    public static string DepartmentName(WorkshopDepartment department) => department == WorkshopDepartment.Blacksmithing ? "Ferraria" :
        department == WorkshopDepartment.Carpentry ? "Carpintaria" : department == WorkshopDepartment.Armory ? "Armaria" : "Equipe geral";

    public static string ChiefTitle(WorkshopDepartment department) => department == WorkshopDepartment.Blacksmithing ? "Chefe ferreiro" :
        department == WorkshopDepartment.Carpentry ? "Chefe carpinteiro" : department == WorkshopDepartment.Armory ? "Chefe armeiro" : "Chefe";

    public static bool IsProfessionCompatible(NexusBuildingState building, HeroInstance hero)
    {
        if (building == null || hero == null) return false;
        if (NexusResearchRules.IsResearchFacility(building)) return NexusResearchRules.IsEligibleResearcher(hero);
        string job = (hero.profession ?? "").ToLowerInvariant();
        switch (building.type)
        {
            case NexusBuildingType.Forge: case NexusBuildingType.Smithy: return job.Contains("ferre") || HasAptitude(hero, HeroAptitudeType.Smithing);
            case NexusBuildingType.Carpentry: return job.Contains("carp") || HasAptitude(hero, HeroAptitudeType.Carpentry);
            case NexusBuildingType.Refectory: return job.Contains("coz") || job.Contains("pade") || HasAptitude(hero, HeroAptitudeType.Cooking);
            case NexusBuildingType.Storage: return HasAptitude(hero, HeroAptitudeType.Logistics) || job.Contains("armeir");
            case NexusBuildingType.TrainingGround: return hero.isCombatant || hero.trainingSessions > 0;
            default: return hero.aptitudes != null && hero.aptitudes.Count > 0;
        }
    }

    static bool HasAptitude(HeroInstance hero, HeroAptitudeType type) => hero.aptitudes != null &&
        hero.aptitudes.Exists(value => value != null && value.type == type && value.level > 0);

    static string Name(GameSaveData save, string id) => string.IsNullOrEmpty(id) ? null :
        save?.heroes?.Find(hero => hero != null && hero.instanceId == id)?.displayName;
}
