using System;

public enum MentalState { Stable, Anxious, Shaken, Panic, Despair, Fury }

/// <summary>Mental conditions reduce effective values; base attributes are never destroyed.</summary>
public static class MentalStateRules
{
    public const int CurrentVersion = 2;

    public static void UpgradeHero(HeroInstance hero)
    {
        if (hero == null) return;
        if (hero.mentalStateVersion <= 0) Refresh(hero);
        hero.mentalStateVersion = CurrentVersion;
        hero.mentalPenaltyPercent = PenaltyPercent(hero);
        hero.mentalSeverity = Severity(hero.mentalState);
    }

    public static bool Refresh(HeroInstance hero)
    {
        if (hero == null) return false;
        MentalState before = hero.mentalState;
        int stress = Math.Max(0, Math.Min(100, hero.stress + hero.trauma / 2));
        hero.mentalState = stress >= 90 ? MentalState.Despair : stress >= 70 ? MentalState.Panic :
            stress >= 55 ? MentalState.Shaken : stress >= 35 ? MentalState.Anxious : MentalState.Stable;
        hero.mentalPenaltyPercent = PenaltyPercent(hero);
        hero.mentalSeverity = Severity(hero.mentalState);
        hero.mentalStateVersion = CurrentVersion;
        return before != hero.mentalState;
    }

    public static string ResolveAfterMission(HeroInstance hero)
    {
        if (hero == null || !hero.isAlive) return "";
        bool changed = Refresh(hero);
        return changed && hero.mentalState != MentalState.Stable ? StatusMessage(hero) : "";
    }

    public static int Apply(HeroInstance hero, int value)
    {
        if (hero == null) return value;
        UpgradeHero(hero);
        return Math.Max(1, value * (100 - hero.mentalPenaltyPercent) / 100);
    }

    public static int EffectiveSkillLevel(HeroInstance hero)
    {
        if (hero == null) return 0;
        return Apply(hero, Math.Max(1, hero.primarySkillLevel));
    }

    public static int PenaltyPercent(MentalState state)
    {
        switch (state)
        {
            case MentalState.Anxious: return 10;
            case MentalState.Shaken: return 20;
            case MentalState.Panic: return 30;
            case MentalState.Despair: return 50;
            case MentalState.Fury: return 0;
            default: return 0;
        }
    }

    public static int PenaltyPercent(HeroInstance hero)
    {
        if (hero == null) return 0;
        if (hero.mentalState != MentalState.Despair) return PenaltyPercent(hero.mentalState);
        int pressure = Math.Max(90, Math.Min(100, hero.stress + hero.trauma / 2));
        return Math.Min(80, 50 + (pressure - 90) * 3);
    }

    public static int Severity(MentalState state) => state == MentalState.Stable ? 0 : (int)state;

    public static string StateName(MentalState state)
    {
        switch (state)
        {
            case MentalState.Anxious: return "ansioso";
            case MentalState.Shaken: return "abalado";
            case MentalState.Panic: return "em pânico";
            case MentalState.Despair: return "em desespero";
            case MentalState.Fury: return "em fúria";
            default: return "estável";
        }
    }

    public static string StatusMessage(HeroInstance hero)
    {
        if (hero == null || hero.mentalState == MentalState.Stable) return "Estado mental estável.";
        string marks = new string('\u2605', Math.Max(1, hero.starGrade));
        return hero.displayName + " está " + StateName(hero.mentalState) + "(" + marks + ").\nTodos os atributos reduzidos em " +
            hero.mentalPenaltyPercent + "%.";
    }

    public static string TraumaName(int trauma)
    {
        return trauma >= 75 ? "trauma severo" : trauma >= 45 ? "trauma persistente" :
            trauma >= 20 ? "marcas emocionais" : trauma > 0 ? "tensão residual" : "sem trauma";
    }
}
