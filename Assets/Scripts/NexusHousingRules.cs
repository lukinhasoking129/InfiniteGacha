using System;

/// <summary>Turns lodging capacity into persistent morale, stress and fatigue consequences.</summary>
public static class NexusHousingRules
{
    public const int HomelessStressPerDay = 8;
    public const int HomelessFatiguePerDay = 6;
    public const int HomelessMoraleLossPerDay = 4;

    public static int LivingCount(GameSaveData save)
    {
        if (save == null || save.heroes == null) return 0;
        return save.heroes.FindAll(hero => hero != null && hero.isAlive).Count;
    }

    public static bool IsHoused(GameSaveData save, HeroInstance hero)
    {
        if (save == null || hero == null || save.heroes == null || !hero.isAlive) return false;
        if (SettlementRules.Enabled(save)) return DormitoryRules.Floor(save, DormitoryRules.Resident(save, hero.instanceId)?.buildingId,
            DormitoryRules.Resident(save, hero.instanceId)?.floor ?? 0) != null;
        int capacity = NexusEconomyRules.HeroCapacity(save);
        int occupied = 0;
        foreach (HeroInstance candidate in save.heroes)
        {
            if (candidate == null || !candidate.isAlive) continue;
            if (candidate == hero) return occupied < capacity;
            occupied++;
        }
        return false;
    }

    public static bool ApplyDailyNeeds(GameSaveData save, out string message)
    {
        if (SettlementRules.Enabled(save)) return DormitoryRules.ApplyDailyNeeds(save, out message);
        message = "";
        if (save == null || save.heroes == null || save.lastHousingEvaluationDay >= save.campaignDay) return false;
        save.lastHousingEvaluationDay = save.campaignDay;
        int homeless = 0;
        NexusBuildingState cafeteria = NexusBaseRules.FindFirst(save, NexusBuildingType.Refectory);
        int foodQuality = cafeteria == null ? 0 : Math.Max(1, cafeteria.level);
        foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null || !hero.isAlive) continue;
            if (IsHoused(save, hero))
            {
                hero.morale = Math.Min(100, hero.morale + 1 + foodQuality / 2);
                hero.stress = Math.Max(0, hero.stress - 2 - foodQuality);
                hero.fatigue = Math.Max(0, hero.fatigue - 2 - foodQuality / 2);
            }
            else
            {
                homeless++;
                hero.morale = Math.Max(0, hero.morale - HomelessMoraleLossPerDay);
                hero.stress = Math.Min(100, hero.stress + HomelessStressPerDay);
                hero.fatigue = Math.Min(100, hero.fatigue + HomelessFatiguePerDay);
            }
            MentalStateRules.Refresh(hero);
        }
        string meal = foodQuality > 0 ? " A Cafeteria Nível " + foodQuality + " melhorou a alimentação e a recuperação mental." : "";
        message = homeless == 0 ? "Todos os heróis descansaram sob um teto." + meal :
            homeless + " herói(s) ficaram sem alojamento: estresse +" + HomelessStressPerDay +
            ", fadiga +" + HomelessFatiguePerDay + " e moral -" + HomelessMoraleLossPerDay + "." + meal;
        return true;
    }

    public static string Status(GameSaveData save)
    {
        int living = LivingCount(save);
        int capacity = NexusEconomyRules.HeroCapacity(save);
        int homeless = Math.Max(0, living - capacity);
        return living + "/" + capacity + " vagas ocupadas" +
            (homeless == 0 ? " • todos possuem abrigo" : " • " + homeless + " sem teto, acumulando estresse e fadiga");
    }

    public static string HeroStatus(GameSaveData save, HeroInstance hero)
    {
        return IsHoused(save, hero) ? "Alojado • descanso protegido" : "Sem alojamento • estresse e fadiga diários";
    }
}
