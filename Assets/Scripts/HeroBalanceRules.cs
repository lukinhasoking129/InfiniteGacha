using System;
using System.Collections.Generic;

/// <summary>
/// Explicit progression anchors. They are design references, never a visible
/// aggregate "power" statistic and never force every hero into the same build.
/// </summary>
public static class HeroBalanceRules
{
    public static int StrongTwoStarLevel => BalanceCatalog.Hero.strongTwoStarLevel;
    public static int StrongTwoStarExperienceRequired => BalanceCatalog.Hero.strongTwoStarExperienceRequired;
    public static int StrongTwoStarStrength => BalanceCatalog.Hero.strongTwoStarStrength;
    public static int StrongTwoStarResistance => BalanceCatalog.Hero.strongTwoStarResistance;
    public static int StrongTwoStarIntelligence => BalanceCatalog.Hero.strongTwoStarIntelligence;
    public static int StrongTwoStarAgility => BalanceCatalog.Hero.strongTwoStarAgility;
    public static readonly int[] StrongTwoStarSkillLevels = BalanceCatalog.Hero.strongTwoStarSkillLevels;

    public static int ExperienceRequired(int level, int stars)
    {
        level = Math.Max(1, level);
        stars = Math.Max(1, Math.Min(HeroIdentityRules.MaxHeroStars, stars));
        // ★2 at level 15 is the authored 120 XP reference. Each promotion
        // keeps the current level but makes subsequent levels meaningfully
        // more demanding.
        int twoStarBase = level * BalanceCatalog.Hero.experiencePerLevelAtTwoStars;
        return Math.Max(BalanceCatalog.Hero.minimumExperienceRequired,
            twoStarBase * BalanceCatalog.Hero.experiencePercentOfTwoStar[stars - 1] / 100);
    }

    public static bool MatchesStrongTwoStarReference(HeroInstance hero)
    {
        if (hero == null || hero.starGrade != 2 || hero.level != StrongTwoStarLevel ||
            hero.strength != StrongTwoStarStrength || hero.resistance != StrongTwoStarResistance ||
            hero.intelligence != StrongTwoStarIntelligence || hero.agility != StrongTwoStarAgility ||
            hero.abilities == null || hero.abilities.Count != StrongTwoStarSkillLevels.Length) return false;
        var levels = new List<int>();
        foreach (HeroSkillInstance skill in hero.abilities) levels.Add(skill == null ? 0 : Math.Max(1, skill.level));
        levels.Sort((a, b) => b.CompareTo(a));
        for (int i = 0; i < levels.Count; i++)
            if (levels[i] != StrongTwoStarSkillLevels[i]) return false;
        return true;
    }
}
