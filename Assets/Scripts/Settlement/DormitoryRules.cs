using System;
using System.Collections.Generic;

/// <summary>Room assignment, food and privileges. Allocation never removes party or worker membership.</summary>
public static class DormitoryRules
{
    public static bool IsDormitory(NexusBuildingState building) => building != null &&
        (building.type == NexusBuildingType.Inn || building.type == NexusBuildingType.Residence);
    public static int Capacity(NexusBuildingState building) => !IsDormitory(building) ? 0 :
        SettlementContent.Data.dormitoryCapacity[Math.Max(0, Math.Min(9, building.level - 1))];
    public static int FloorCount(NexusBuildingState building) => !IsDormitory(building) ? 0 :
        SettlementContent.Data.dormitoryFloors[Math.Max(0, Math.Min(9, building.level - 1))];
    public static DormitoryFloorState Floor(GameSaveData save, string buildingId, int index) =>
        save?.settlement?.floors?.Find(x => x != null && x.buildingId == buildingId && x.floor == index);
    public static SettlementResidentState Resident(GameSaveData save, string heroId) =>
        save?.settlement?.residents?.Find(x => x != null && x.heroId == heroId);
    public static int Occupancy(GameSaveData save, string buildingId, int floor = -1)
    {
        int count = 0;
        if (save?.settlement?.residents == null) return count;
        foreach (var x in save.settlement.residents)
            if (x != null && x.buildingId == buildingId && (floor < 0 || x.floor == floor) && Alive(save, x.heroId) != null) count++;
        return count;
    }
    static HeroInstance Alive(GameSaveData save, string id) => save?.heroes?.Find(x => x != null && x.isAlive && x.instanceId == id);
    public static void Normalize(GameSaveData save)
    {
        if (!SettlementRules.Enabled(save)) return;
        var state = save.settlement;
        var floorKeys = new HashSet<string>(StringComparer.Ordinal);
        for (int i = state.floors.Count - 1; i >= 0; i--)
        {
            var x = state.floors[i]; var building = x == null ? null : NexusBaseRules.Find(save, x.buildingId);
            if (!IsDormitory(building) || x.floor < 0 || x.floor >= FloorCount(building) || !floorKeys.Add(x.buildingId + ":" + x.floor))
            { state.floors.RemoveAt(i); continue; }
            x.bedQuality = Math.Max(0, Math.Min(3, x.bedQuality)); x.sofaQuality = Math.Max(0, Math.Min(3, x.sofaQuality));
            x.food = (x.food & (SettlementFood.Basics | SettlementFood.Meat | SettlementFood.Wheat)) | SettlementFood.Basics;
            if (Alive(save, x.cookHeroId) == null) x.cookHeroId = null;
        }
        foreach (var building in save.nexusBuildings)
            for (int floor = 0; floor < FloorCount(building); floor++)
                if (Floor(save, building.instanceId, floor) == null) state.floors.Add(new DormitoryFloorState { buildingId = building.instanceId, floor = floor,
                    bedQuality = Math.Min(3, 1 + floor), sofaQuality = floor > 0 ? 1 : 0 });
        var heroes = new HashSet<string>(StringComparer.Ordinal);
        for (int i = state.residents.Count - 1; i >= 0; i--)
        {
            var x = state.residents[i]; var hero = x == null ? null : Alive(save, x.heroId);
            if (hero == null || !heroes.Add(x.heroId)) { state.residents.RemoveAt(i); continue; }
            if (Floor(save, x.buildingId, x.floor) == null) { x.buildingId = null; x.floor = 0; }
        }
        foreach (var hero in save.heroes)
        {
            if (hero == null || !hero.isAlive) continue;
            var resident = Resident(save, hero.instanceId);
            if (resident == null) { resident = new SettlementResidentState { heroId = hero.instanceId, noble = IsNobleOrigin(hero) }; state.residents.Add(resident); }
            if (!string.IsNullOrEmpty(resident.buildingId)) continue;
            // Initial allocation balances open floors. Manual concentration is not silently undone.
            DormitoryFloorState best = null; float density = float.MaxValue;
            foreach (var floor in state.floors)
            {
                var building = NexusBaseRules.Find(save, floor.buildingId);
                if (Occupancy(save, floor.buildingId) >= Capacity(building) || !Allows(floor.access, resident.noble) || !CanAccess(save, hero, building)) continue;
                float current = Occupancy(save, floor.buildingId, floor.floor) / (float)Capacity(building);
                if (current < density) { best = floor; density = current; }
            }
            if (best != null) { resident.buildingId = best.buildingId; resident.floor = best.floor; }
        }
    }
    static bool IsNobleOrigin(HeroInstance hero)
    {
        string text = (hero.origin + " " + hero.profession + " " + hero.background).ToLowerInvariant();
        foreach (string term in SettlementContent.Data.nobleTerms) if (text.Contains(term)) return true;
        return false;
    }
    public static bool Allows(SettlementAccess access, bool noble) => access == SettlementAccess.Everyone ||
        (access == SettlementAccess.Nobles ? noble : !noble);
    public static bool CanAccess(GameSaveData save, HeroInstance hero, NexusBuildingState building)
    {
        if (!SettlementRules.Enabled(save) || hero == null || building == null) return true;
        bool noble = Resident(save, hero.instanceId)?.noble ?? IsNobleOrigin(hero);
        var policy = save.settlement.policies.Find(x => x != null && x.buildingId == building.instanceId);
        if (policy != null && !Allows(policy.access, noble)) return false;
        int section = SettlementRules.SectionAt(save, building.gridX, building.gridZ);
        var restriction = save.settlement.sections.Find(x => x != null && x.section == section);
        return restriction == null || Allows(restriction.access, noble);
    }
    static bool CanEdit(GameSaveData save, out string message)
    {
        message = SettlementText.Get("settlement.inMission");
        return SettlementRules.Enabled(save) && save.activeMission == null;
    }
    public static bool TryAssign(GameSaveData save, string heroId, string buildingId, int floor, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        Normalize(save);
        var target = Floor(save, buildingId, floor); var resident = Resident(save, heroId);
        var building = NexusBaseRules.Find(save, buildingId); var hero = Alive(save, heroId);
        if (target == null || resident == null || hero == null) { message = SettlementText.Get("settlement.invalidRoom"); return false; }
        if (!Allows(target.access, resident.noble) || !CanAccess(save, hero, building)) { message = SettlementText.Get("settlement.accessDenied"); return false; }
        if (resident.buildingId != buildingId && Occupancy(save, buildingId) >= Capacity(building))
        { message = SettlementText.Get("settlement.roomFull"); return false; }
        resident.buildingId = buildingId; resident.floor = floor;
        message = SettlementText.Get("settlement.assigned"); return true;
    }
    public static bool TrySetFood(GameSaveData save, string id, int index, SettlementFood food, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        var floor = Floor(save, id, index); if (floor == null) return false;
        floor.food = food | SettlementFood.Basics; message = SettlementText.Get("settlement.saved"); return true;
    }
    public static bool TrySetFloorAccess(GameSaveData save, string id, int index, SettlementAccess access, out string message)
    {
        if (!CanEdit(save, out message) || !Enum.IsDefined(typeof(SettlementAccess), access)) return false;
        var floor = Floor(save, id, index); if (floor == null) return false;
        floor.access = access; message = SettlementText.Get("settlement.saved"); return true;
    }
    public static bool TrySetAccess(GameSaveData save, string id, int section, SettlementAccess access, out string message)
    {
        if (!CanEdit(save, out message) || !Enum.IsDefined(typeof(SettlementAccess), access)) return false;
        if (id != null)
        {
            if (NexusBaseRules.Find(save, id) == null) return false;
            var p = save.settlement.policies.Find(x => x != null && x.buildingId == id);
            if (p == null) { p = new SettlementPolicy { buildingId = id }; save.settlement.policies.Add(p); } p.access = access;
        }
        else
        {
            if (section < 0 || section >= SettlementRules.SectionCount(save)) return false;
            var p = save.settlement.sections.Find(x => x != null && x.section == section);
            if (p == null) { p = new SettlementSectionPolicy { section = section }; save.settlement.sections.Add(p); } p.access = access;
        }
        message = SettlementText.Get("settlement.saved"); return true;
    }
    public static bool TrySetFurniture(GameSaveData save, string id, int index, bool beds, int quality, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        var floor = Floor(save, id, index); if (floor == null || quality < 0 || quality > 3) return false;
        int previous = beds ? floor.bedQuality : floor.sofaQuality;
        int cost = Math.Max(0, quality - previous) * SettlementContent.Data.furnitureMaterials;
        if (save.nexusMaterials < cost) { message = SettlementText.Get("settlement.materialsMissing"); return false; }
        save.nexusMaterials -= cost;
        if (beds) floor.bedQuality = quality; else floor.sofaQuality = quality;
        message = SettlementText.Get("settlement.saved"); return true;
    }
    public static bool TryAssignCook(GameSaveData save, string id, int index, string heroId, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        var floor = Floor(save, id, index); var hero = Alive(save, heroId);
        if (floor == null || !NexusStaffingRules.Unlocked(save)) { message = SettlementText.Get("settlement.workshopRequired"); return false; }
        if (heroId != null && (hero == null || CookingTalent(hero) == 0)) { message = SettlementText.Get("settlement.cookRequired"); return false; }
        if (hero != null && (!CanAccess(save, hero, NexusBaseRules.Find(save, id)) || !CanAccess(save, hero, Cafeteria(save, floor))))
        { message = SettlementText.Get("settlement.accessDenied"); return false; }
        foreach (var other in save.settlement.floors) if (heroId != null && other.cookHeroId == heroId) other.cookHeroId = null;
        floor.cookHeroId = heroId; message = SettlementText.Get("settlement.saved"); return true;
    }
    public static int CookingTalent(HeroInstance hero)
    {
        if (hero == null) return 0;
        int talent = 0;
        if (hero.aptitudes != null) foreach (var a in hero.aptitudes) if (a != null && (a.type == HeroAptitudeType.Cooking || a.type == HeroAptitudeType.Butchery)) talent += a.level;
        string job = (hero.profession ?? "").ToLowerInvariant();
        return talent + (job.Contains("coz") || job.Contains("pade") || job.Contains("açou") || job.Contains("butcher") || job.Contains("baker") ? 2 : 0);
    }
    public static int Discomfort(GameSaveData save, SettlementResidentState resident)
    {
        if (resident == null) return 10;
        var floor = Floor(save, resident.buildingId, resident.floor);
        var building = NexusBaseRules.Find(save, resident.buildingId);
        if (floor == null || building == null) return 10;
        int expected = Math.Max(1, Capacity(building) / FloorCount(building));
        int crowding = Math.Max(0, Occupancy(save, building.instanceId, floor.floor) - expected);
        bool excluded = !Allows(floor.access, resident.noble) || !CanAccess(save, Alive(save, resident.heroId), building);
        return Math.Min(16, Math.Max(0, 4 - floor.bedQuality * 2 - floor.sofaQuality) + crowding * 8 / expected + (excluded ? 6 : 0));
    }
    public static bool ApplyDailyNeeds(GameSaveData save, out string message)
    {
        message = "";
        if (!SettlementRules.Enabled(save) || save.settlement.lastNeedsDay >= save.campaignDay) return false;
        Normalize(save); save.settlement.lastNeedsDay = save.campaignDay; save.lastHousingEvaluationDay = save.campaignDay;
        int protests = 0, efforts = 0;
        foreach (var resident in save.settlement.residents)
        {
            var hero = Alive(save, resident.heroId); if (hero == null) continue;
            var floor = Floor(save, resident.buildingId, resident.floor);
            if (floor == null)
            { hero.stress = Math.Min(100, hero.stress + 8); hero.fatigue = Math.Min(100, hero.fatigue + 6); hero.morale = Math.Max(0, hero.morale - 4); continue; }
            int discomfort = Discomfort(save, resident), food = FoodQuality(save, hero, floor);
            int bath = AccessibleLevel(save, hero, NexusBuildingType.BathHouse), lounge = AccessibleLevel(save, hero, NexusBuildingType.Lounge);
            var content = SettlementContent.Data;
            int bathBonus = bath > 0 ? content.bathMoraleBase + (bath - 1) / content.wellbeingLevelsPerStep : 0;
            int loungeBonus = lounge > 0 ? content.loungeStressBase + (lounge - 1) / content.wellbeingLevelsPerStep : 0;
            hero.morale = Math.Min(100, Math.Max(0, hero.morale + 1 + food / 2 + bathBonus - discomfort / 3));
            hero.stress = Math.Min(100, Math.Max(0, hero.stress + discomfort - 2 - food - loungeBonus));
            hero.fatigue = Math.Max(0, hero.fatigue - 2 - food / 2);
            if (discomfort >= 4)
            {
                var random = new DeterministicRandom(unchecked(hero.visualSeed ^ save.campaignDay * 193 ^ hero.starGrade * 31));
                int acceptance = Math.Min(95, 20 + hero.starGrade * 9 + hero.masterApproval / 4 + hero.summoningAcceptance / 5);
                if (random.Range(0, 100) >= acceptance)
                { protests++; hero.masterApproval = Math.Max(0, hero.masterApproval - 2); resident.reactionKey = "settlement.protest"; hero.lastMasterDecision = GameText.GetSource(resident.reactionKey); }
                else
                { efforts++; resident.effort = Math.Min(10, resident.effort + 1); hero.growthBiasResistance = Math.Min(20, hero.growthBiasResistance + 1); resident.reactionKey = "settlement.effort"; }
            }
            else resident.reactionKey = "settlement.content";
            MentalStateRules.Refresh(hero);
        }
        message = GameText.Get("settlement.dailyResult", new TextArgument("protests", protests), new TextArgument("efforts", efforts));
        return true;
    }
    static int AccessibleLevel(GameSaveData save, HeroInstance hero, NexusBuildingType type)
    {
        int level = 0;
        foreach (var b in save.nexusBuildings)
            if (b != null && b.type == type && CanAccess(save, hero, b) && NexusBaseRules.AnnexConnected(save, b)) level = Math.Max(level, Math.Min(10, b.level));
        return level;
    }
    public static int FoodQuality(GameSaveData save, HeroInstance hero, DormitoryFloorState floor)
    {
        NexusBuildingState cafeteria = Cafeteria(save, floor);
        if (!Allows(floor.access, Resident(save, hero.instanceId)?.noble ?? false) || !CanAccess(save, hero, cafeteria)) return 0;
        if (cafeteria == null) return 0;
        int quality = Math.Max(1, cafeteria.level);
        var cook = Alive(save, floor.cookHeroId) ?? Alive(save, cafeteria.chiefWorkerId);
        bool present = cook != null && !IsDeployed(save, cook.instanceId) && !DungeonActivityRules.IsReserved(save, cook.instanceId) && CanAccess(save, cook, cafeteria) &&
            CanAccess(save, cook, NexusBaseRules.Find(save, floor.buildingId));
        if (present) quality += Math.Min(5, CookingTalent(cook));
        return ProductionRankRules.FoodQuality(cafeteria, present ? CookingTalent(cook) : 0, quality);
    }
    static NexusBuildingState Cafeteria(GameSaveData save, DormitoryFloorState floor)
    {
        var dorm = NexusBaseRules.Find(save, floor.buildingId);
        foreach (var b in NexusBaseRules.AttachedComplex(save, dorm)) if (b.type == NexusBuildingType.Refectory && NexusBaseRules.AnnexConnected(save, b)) return b;
        return null;
    }
    public static bool IsDeployed(GameSaveData save, string id) => save.activeMission?.heroes?.Exists(x => x != null && x.id == id) ?? false;
    public static bool TryCook(GameSaveData save, string buildingId, int index, bool meat, out string message)
    {
        if (!CanEdit(save, out message)) return false;
        var floor = Floor(save, buildingId, index);
        if (floor == null || (floor.food & (meat ? SettlementFood.Meat : SettlementFood.Wheat)) == 0)
        { message = SettlementText.Get("settlement.foodDenied"); return false; }
        var cook = Alive(save, floor.cookHeroId);
        if (cook == null)
        { var cafe = Cafeteria(save, floor); cook = Alive(save, cafe?.chiefWorkerId); }
        if (CookingTalent(cook) == 0 || IsDeployed(save, cook.instanceId) || DungeonActivityRules.IsReserved(save, cook.instanceId)) { message = SettlementText.Get("settlement.cookRequired"); return false; }
        if (!CanAccess(save, cook, NexusBaseRules.Find(save, buildingId)) || !CanAccess(save, cook, Cafeteria(save, floor)))
        { message = SettlementText.Get("settlement.accessDenied"); return false; }
        bool served = false;
        foreach (var resident in save.settlement.residents)
            if (resident.buildingId == buildingId && resident.floor == index && Alive(save, resident.heroId) is HeroInstance person && FoodQuality(save, person, floor) > 0) { served = true; break; }
        if (!served) { message = SettlementText.Get("settlement.foodDenied"); return false; }
        if (Occupancy(save, buildingId, index) == 0) { message = SettlementText.Get("settlement.invalidRoom"); return false; }
        if (meat ? !RankedMaterialRules.TryConsume(save, RankedMaterialKind.RawMeat, EquipmentRank.F, 1, out _) : save.settlement.wheatStock <= 0)
        { message = SettlementText.Get("settlement.foodMissing"); return false; }
        if (!meat) save.settlement.wheatStock--;
        foreach (var resident in save.settlement.residents)
        {
            if (resident.buildingId != buildingId || resident.floor != index) continue;
            var hero = Alive(save, resident.heroId); if (hero == null) continue;
            int quality = FoodQuality(save, hero, floor);
            if (quality <= 0) continue;
            string job = (cook.profession ?? "").ToLowerInvariant();
            if (meat ? job.Contains("açou") || job.Contains("butcher") : job.Contains("pade") || job.Contains("baker")) quality += 2;
            quality = ProductionRankRules.FoodQuality(Cafeteria(save, floor), CookingTalent(cook), quality);
            hero.morale = Math.Min(100, hero.morale + 4 + quality);
            hero.stress = Math.Max(0, hero.stress - 3 - quality); hero.fatigue = Math.Max(0, hero.fatigue - 5 - quality);
            MentalStateRules.Refresh(hero);
        }
        message = SettlementText.Get(meat ? "settlement.meatDish" : "settlement.wheatDish"); return true;
    }
}
