using System;
using System.Collections.Generic;

[Serializable] public sealed class ProductionLimitDocument
{
    public int schemaVersion, workerSkillBase, workerSkillDivisor, materialHeadroom, foodQualityPerRank;
    public int[] facilities, withoutWorker, withWorker, manualWithoutWorker, manualWithWorker;
}

/// A hard ceiling, independent of RNG. Perfect play cannot bypass the workshop's means.
public static class ProductionRankRules
{
    public static readonly ProductionLimitDocument Data = ContentCatalogLoader.Load<ProductionLimitDocument>("Content/v1/production-limits", 1);
    public static EquipmentRank Ceiling(NexusBuildingType type, int level, bool worker, CraftingMode mode, CraftingDifficulty difficulty)
    {
        if (level < 1 || Array.IndexOf(Data.facilities, (int)type) < 0) return EquipmentRank.F;
        int rank = (worker ? Data.withWorker : Data.withoutWorker)[Math.Min(10, level) - 1];
        if (mode == CraftingMode.Manual)
            rank += (worker ? Data.manualWithWorker : Data.manualWithoutWorker)[Math.Max(0, Math.Min(4, (int)difficulty))];
        return (EquipmentRank)Math.Min((int)EquipmentRank.Z, rank);
    }
    public static EquipmentRank Limit(NexusBuildingState facility, int workerSkill, CraftingMode mode, CraftingDifficulty difficulty, int materialRank)
    {
        if (facility == null) return EquipmentRank.F;
        int cap = (int)Ceiling(facility.type, facility.level, workerSkill > 0, mode, difficulty);
        if (workerSkill > 0) cap = Math.Min(cap, Data.workerSkillBase + workerSkill / Data.workerSkillDivisor);
        if (materialRank >= 0) cap = Math.Min(cap, materialRank + Data.materialHeadroom);
        return (EquipmentRank)Math.Max(0, Math.Min((int)EquipmentRank.Z, cap));
    }
    public static NexusBuildingState EquipmentFacility(GameSaveData save, EquipmentCraftingRequest request) =>
        NexusBaseRules.FindFirst(save, NexusBuildingType.EquipmentWorkshop) ??
        NexusBaseRules.FindFirst(save, EquipmentAptitude(request) == HeroAptitudeType.Carpentry ? NexusBuildingType.Carpentry : NexusBuildingType.Smithy);
    public static HeroAptitudeType EquipmentAptitude(EquipmentCraftingRequest r) => r != null && r.kind == EquipmentKind.Weapon &&
        (r.weapon == HeroWeapon.Bow || r.weapon == HeroWeapon.Crossbow || r.weapon == HeroWeapon.Staff) ? HeroAptitudeType.Carpentry : HeroAptitudeType.Smithing;
    public static EquipmentRank EquipmentLimit(GameSaveData save, EquipmentCraftingRequest r)
    {
        var facility = EquipmentFacility(save, r);
        int worker = WorkerSkill(save, facility, EquipmentAptitude(r), out _);
        int material = ((int)RankedMaterialRules.FixedRank(r.primaryMaterialKind) * 2 +
            (int)RankedMaterialRules.FixedRank(r.useSecondaryMaterial ? r.secondaryMaterialKind : r.primaryMaterialKind)) / 3;
        return Limit(facility, worker, r.mode, r.difficulty, material);
    }
    public static int WorkerSkill(GameSaveData save, NexusBuildingState facility, HeroAptitudeType aptitude, out string name, WorkshopDepartment? requestedDepartment = null)
    {
        name = ""; if (facility == null || save?.heroes == null) return 0;
        var ids = new HashSet<string>();
        bool workshop = facility.type == NexusBuildingType.EquipmentWorkshop;
        WorkshopDepartment trade = requestedDepartment ?? (aptitude == HeroAptitudeType.Carpentry ? WorkshopDepartment.Carpentry :
            aptitude == HeroAptitudeType.Smithing ? WorkshopDepartment.Blacksmithing : WorkshopDepartment.Armory);
        if (!workshop) { ids.Add(facility.chiefWorkerId); if (facility.assistantWorkerIds != null) foreach (string id in facility.assistantWorkerIds) ids.Add(id); }
        if (facility.staffDepartments != null) foreach (var d in facility.staffDepartments)
        {
            if (d == null || workshop && d.department != trade && d.department != WorkshopDepartment.General) continue;
            ids.Add(d.chiefWorkerId); if (d.assistantWorkerIds != null) foreach (string id in d.assistantWorkerIds) ids.Add(id);
        }
        // Legacy general assignments remain valid in merged workshops.
        if (workshop) { ids.Add(facility.chiefWorkerId); if (facility.assistantWorkerIds != null) foreach (string id in facility.assistantWorkerIds) ids.Add(id); }
        int best = 0;
        foreach (var h in save.heroes)
        {
            if (h == null || !h.isAlive || !ids.Contains(h.instanceId) || DormitoryRules.IsDeployed(save, h.instanceId) ||
                DungeonActivityRules.IsReserved(save, h.instanceId)) continue;
            int skill = 0;
            if (h.aptitudes != null) foreach (var a in h.aptitudes)
                if (a != null && (a.type == aptitude || aptitude == HeroAptitudeType.Smithing && a.type == HeroAptitudeType.Crafting)) skill = Math.Max(skill, a.level);
            string job = (h.profession ?? "").ToLowerInvariant();
            if (aptitude == HeroAptitudeType.Herbalism && (job.Contains("alquim") || job.Contains("herbal") || job.Contains("farmac"))) skill = Math.Max(2, skill);
            if (aptitude == HeroAptitudeType.Cooking) skill = Math.Max(skill, DormitoryRules.CookingTalent(h));
            if (skill > best) { best = skill; name = h.displayName; }
        }
        return best;
    }
    public static int FoodQuality(NexusBuildingState cafe, int talent, int requested) => Math.Min(requested,
        1 + (int)Limit(cafe, talent, CraftingMode.Automatic, CraftingDifficulty.Normal, -1) * Data.foodQualityPerRank);
    public static EquipmentRank Clamp(EquipmentRank rank, EquipmentRank cap) => (EquipmentRank)Math.Min((int)rank, (int)cap);
}
