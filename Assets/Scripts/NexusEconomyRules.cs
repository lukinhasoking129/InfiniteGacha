using System;

/// <summary>Deterministic offline production and storage rules for the Nexus.</summary>
public static class NexusEconomyRules
{
    public static int BaseGoldCapacity => BalanceCatalog.Economy.baseGoldCapacity;
    // Enough room to save the first expedition rewards even before the Arsenal
    // is expanded. Structured storage now lives in the Arsenal/Workshop instead
    // of the retired generic warehouse.
    public static int BaseMaterialsCapacity => BalanceCatalog.Economy.baseMaterialsCapacity;
    public static int BaseHeroCapacity => BalanceCatalog.Economy.baseHeroCapacity;
    public static int MaximumOfflineHours => BalanceCatalog.Economy.maximumOfflineHours;

    public static int GoldCapacity(GameSaveData save)
    {
        int capacity = BaseGoldCapacity;
        if (save == null || save.nexusBuildings == null) return capacity;
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            NexusBuildingDefinition definition = building == null ? null : NexusBuildingCatalog.Get(building);
            if (definition != null) capacity += definition.globalGoldCapacityPerLevel * Math.Max(1, building.level);
        }
        return capacity;
    }

    public static int MaterialsCapacity(GameSaveData save)
    {
        int capacity = BaseMaterialsCapacity;
        if (save == null || save.nexusBuildings == null) return capacity;
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            NexusBuildingDefinition definition = building == null ? null : NexusBuildingCatalog.Get(building);
            if (definition != null) capacity += definition.globalMaterialsCapacityPerLevel * Math.Max(1, building.level);
        }
        return capacity;
    }

    public static int HeroCapacity(GameSaveData save)
    {
        int capacity = BaseHeroCapacity;
        if (save == null || save.nexusBuildings == null) return capacity;
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            NexusBuildingDefinition definition = building == null ? null : NexusBuildingCatalog.Get(building);
            if (definition != null) capacity += SettlementRules.Enabled(save) && DormitoryRules.IsDormitory(building) ?
                DormitoryRules.Capacity(building) : definition.heroCapacityPerLevel * Math.Max(1, building.level);
        }
        return capacity;
    }

    public static int HeroSlotsAvailable(GameSaveData save)
    {
        return Math.Max(0, HeroCapacity(save) - NexusHousingRules.LivingCount(save));
    }

    public static bool CanReceiveHeroes(GameSaveData save, int amount, out string message)
    {
        int available = HeroSlotsAvailable(save);
        if (amount <= available) { message = available + " vaga(s) disponível(is)."; return true; }
        message = "Dormitórios insuficientes: a invocação exige " + amount + " vaga(s), mas existem " + available +
            ". Melhore ou construa outro Dormitório.";
        return false;
    }

    public static bool Accrue(GameSaveData save, long utcTicks)
    {
        if (save == null || save.nexusBuildings == null || utcTicks <= 0) return false;
        bool changed = false;
        foreach (NexusBuildingState building in save.nexusBuildings)
        {
            if (building == null) continue;
            NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
            if (building.lastProductionUtcTicks <= 0 || building.lastProductionUtcTicks > utcTicks)
            {
                building.lastProductionUtcTicks = utcTicks;
                changed = true;
                continue;
            }
            long elapsedTicks = utcTicks - building.lastProductionUtcTicks;
            double hours = Math.Min(MaximumOfflineHours, elapsedTicks / (double)TimeSpan.TicksPerHour);
            if (hours <= 0) continue;
            int level = Math.Max(1, building.level);
            int goldLabor = CivilLaborBonus(save, true);
            int materialLabor = CivilLaborBonus(save, false);
            int research = NexusResearchRules.FacilityPerformancePercent(save);
            if (definition != null && definition.goldPerHour > 0)
            {
                float capacity = definition.localGoldCapacity * level;
                float before = building.storedGold;
                building.storedGold = Math.Min(capacity, before + (float)(definition.goldPerHour * level * hours * (100 + goldLabor + research) / 100d));
                changed |= building.storedGold > before;
            }
            if (definition != null && definition.materialsPerHour > 0)
            {
                float capacity = definition.localMaterialsCapacity * level;
                float before = building.storedMaterials;
                building.storedMaterials = Math.Min(capacity, before + (float)(definition.materialsPerHour * level * hours * (100 + materialLabor + research) / 100d));
                changed |= building.storedMaterials > before;
            }
            building.lastProductionUtcTicks = utcTicks;
        }
        return changed;
    }

    public static bool TryCollect(GameSaveData save, string buildingId, out string message)
    {
        NexusBuildingState building = NexusBaseRules.Find(save, buildingId);
        if (building == null) { message = "Selecione uma construção produtora."; return false; }
        int availableGold = Math.Max(0, (int)Math.Floor(building.storedGold));
        int availableMaterials = Math.Max(0, (int)Math.Floor(building.storedMaterials));
        if (availableGold == 0 && availableMaterials == 0)
        {
            message = "Ainda não há recursos prontos para coletar.";
            return false;
        }
        int gold = Math.Min(availableGold, Math.Max(0, GoldCapacity(save) - save.gold));
        int materials = Math.Min(availableMaterials, Math.Max(0, MaterialsCapacity(save) - save.nexusMaterials));
        if (gold == 0 && materials == 0)
        {
            message = "Armazenamento cheio. Melhore o Arsenal ou a Oficina de Equipamentos.";
            return false;
        }
        save.gold += gold;
        save.nexusMaterials += materials;
        building.storedGold -= gold;
        building.storedMaterials -= materials;
        message = "Coletado: " + gold + " ouro e " + materials + " materiais.";
        if (gold < availableGold || materials < availableMaterials)
            message += " Parte da produção ficou aguardando espaço.";
        return true;
    }

    public static string ProductionStatus(GameSaveData save, NexusBuildingState building)
    {
        if (building == null) return "";
        NexusBuildingDefinition definition = NexusBuildingCatalog.Get(building);
        if (definition == null || definition.goldPerHour == 0 && definition.materialsPerHour == 0)
            return "Esta construção não produz recursos coletáveis.";
        int level = Math.Max(1, building.level);
        int goldBonus = CivilLaborBonus(save, true);
        int materialBonus = CivilLaborBonus(save, false);
        int research = NexusResearchRules.FacilityPerformancePercent(save);
        return "Produção-base: " + definition.goldPerHour * level + " ouro/h • " + definition.materialsPerHour * level +
            " materiais/h\nAptidões civis: ouro +" + goldBonus + "% • materiais +" + materialBonus + "%" +
            " • pesquisa +" + research + "%" +
            "\nDisponível: " + (int)Math.Floor(building.storedGold) + " ouro • " +
            (int)Math.Floor(building.storedMaterials) + " materiais";
    }

    public static int CivilLaborBonus(GameSaveData save, bool gold)
    {
        if (save == null || save.heroes == null) return 0;
        int total = 0;
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null || !hero.isAlive) continue;
            HeroIdentityRules.UpgradeHero(hero);
            foreach (HeroAptitudeInstance aptitude in hero.aptitudes)
            {
                if (aptitude == null) continue;
                bool contributes = gold ? aptitude.type == HeroAptitudeType.Cooking || aptitude.type == HeroAptitudeType.Farming || aptitude.type == HeroAptitudeType.Logistics :
                    aptitude.type == HeroAptitudeType.Carpentry || aptitude.type == HeroAptitudeType.Smithing || aptitude.type == HeroAptitudeType.Mining ||
                    aptitude.type == HeroAptitudeType.Hunting || aptitude.type == HeroAptitudeType.Butchery;
                if (contributes) total += Math.Min(20, 3 + Math.Max(1, aptitude.level) * 3);
            }
        }
        return Math.Min(60, total);
    }

    public static bool TryCookMeal(GameSaveData save, out string message)
    {
        if (SettlementRules.Enabled(save))
        {
            DormitoryRules.Normalize(save);
            foreach (var floor in save.settlement.floors)
                if (DormitoryRules.TryCook(save, floor.buildingId, floor.floor, true, out message)) return true;
            message = SettlementText.Get("settlement.cookRequired"); return false;
        }
        if (save == null || NexusBaseRules.FindFirst(save, NexusBuildingType.Refectory) == null)
        { message = "Construa uma Cafeteria anexa ao Dormitório para cozinhar carne."; return false; }
        HeroInstance target = null;
        if (save.heroes != null)
            foreach (HeroInstance hero in save.heroes)
                if (hero != null && hero.isAlive && (target == null || hero.stress + hero.fatigue - hero.morale >
                    target.stress + target.fatigue - target.morale)) target = hero;
        if (target == null) { message = "Não há heróis vivos para receber a refeição."; return false; }
        if (!RankedMaterialRules.TryConsume(save, RankedMaterialKind.RawMeat, EquipmentRank.F, 1, out _))
        { message = "É necessária Carne Fresca(F), obtida ao caçar fauna nas dungeons diárias."; return false; }
        int cooking = 0;
        if (target.aptitudes != null)
            foreach (HeroAptitudeInstance aptitude in target.aptitudes)
                if (aptitude != null && aptitude.type == HeroAptitudeType.Cooking) cooking = Math.Max(cooking, aptitude.level);
        int quality = Math.Max(1, NexusRules.FacilityLevel(save, NexusFacility.Refectory)) + cooking;
        var cafeteria = NexusBaseRules.FindFirst(save, NexusBuildingType.Refectory);
        int artisan = ProductionRankRules.WorkerSkill(save, cafeteria, HeroAptitudeType.Cooking, out _);
        quality = ProductionRankRules.FoodQuality(cafeteria, artisan, quality);
        target.morale = Math.Min(100, target.morale + 8 + quality * 2);
        target.fatigue = Math.Max(0, target.fatigue - 14 - quality * 2);
        target.stress = Math.Max(0, target.stress - 8 - quality * 2);
        MentalStateRules.Refresh(target);
        message = "Refeição preparada para " + target.displayName + ": moral +" + (8 + quality * 2) +
            ", fadiga -" + (14 + quality * 2) + " e estresse -" + (8 + quality * 2) + ".";
        return true;
    }
}
