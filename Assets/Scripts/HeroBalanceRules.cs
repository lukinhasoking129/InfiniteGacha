using System;
using System.Collections.Generic;

/// <summary>
/// Explicit progression anchors. They are design references, never a visible
/// aggregate "power" statistic and never force every hero into the same build.
/// </summary>
public static class HeroBalanceRules
{
    public const int StrongTwoStarLevel = 15;
    public const int StrongTwoStarExperienceRequired = 120;
    public const int StrongTwoStarStrength = 35;
    public const int StrongTwoStarResistance = 32;
    public const int StrongTwoStarIntelligence = 10;
    public const int StrongTwoStarAgility = 30;
    public static readonly int[] StrongTwoStarSkillLevels = { 7, 4, 4, 4, 3, 2, 1 };

    public static int ExperienceRequired(int level, int stars)
    {
        level = Math.Max(1, level);
        stars = Math.Max(1, Math.Min(HeroIdentityRules.MaxHeroStars, stars));
        // ★2 at level 15 is the authored 120 XP reference. Each promotion
        // keeps the current level but makes subsequent levels meaningfully
        // more demanding.
        int twoStarBase = level * 8;
        int[] percentOfTwoStar = { 80, 100, 140, 195, 270, 370, 500 };
        return Math.Max(10, twoStarBase * percentOfTwoStar[stars - 1] / 100);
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
