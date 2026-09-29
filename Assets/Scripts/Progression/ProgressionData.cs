using System;
using System.Collections.Generic;

[Serializable] public sealed class HeroProgressionState
{
    public bool classPending;
    public int choiceDay, choiceEpoch, deferredDay;
    public List<HeroClassOption> options = new List<HeroClassOption>();
    public int[] dutyActions = new int[7];
    public int chosenGrowthAxis = -1;
}
[Serializable] public sealed class HeroClassOption
{
    public string id, name;
    public HeroWeapon weapon;
    public HeroSquadDuty duty;
    public int growthAxis;
}
[Serializable] public sealed class ProgressionAccountState
{
    public string instructorId;
    public int convertedHeroes, lastSynthesisDay;
    public int trainingWeights;
    public List<PhysicalTrainingSession> physicalSessions = new List<PhysicalTrainingSession>();
}
[Serializable] public sealed class PhysicalTrainingSession
{
    public string heroId;
    public long startedTicks, endsTicks;
    public int intensity;
}
[Serializable] public sealed class ProgressionContentDocument
{
    public int schemaVersion;
    public int classChoiceCount, classChangeDays, classChangeChance;
    public int instructorLevel, instructorMinHeroLevel, instructorPracticeBonus;
    public int physicalSeconds, weightCost, talentedPotential, trainedBonus;
    public int synthesisDivisor, synthesisCap, synthesisXpPerStar;
    public int[] oneStarGrowth, twoStarGrowth;
    public int oneStarDenominator, twoStarDenominator;
}
public static class ProgressionContent
{
    static ProgressionContentDocument data;
    public static ProgressionContentDocument Data
    {
        get{if(data==null){var loaded=ContentCatalogLoader.Load<ProgressionContentDocument>("Content/v1/progression",1);Validate(loaded);data=loaded;}return data;}
    }
    public static void Validate(ProgressionContentDocument v)
    {
        if (v == null || v.schemaVersion != 1 || v.classChoiceCount != 3 || v.classChangeDays < 1 ||
            v.classChangeChance < 1 || v.classChangeChance > 100 || v.instructorLevel != 3 ||
            v.instructorMinHeroLevel < 1 || v.instructorMinHeroLevel>99 || v.instructorPracticeBonus<0 || v.instructorPracticeBonus>10 || v.physicalSeconds < 1 || v.weightCost < 1 ||
            v.talentedPotential < 1 || v.talentedPotential > 100 || v.trainedBonus < 0 ||
            v.synthesisDivisor < 1 || v.synthesisCap < 1 || v.synthesisXpPerStar < 1 ||
            v.oneStarGrowth == null || v.oneStarGrowth.Length != 4 || v.twoStarGrowth == null ||
            v.twoStarGrowth.Length != 4 || v.oneStarDenominator < 1 || v.twoStarDenominator < 1)
            throw new InvalidOperationException("Progression: invalid schema or ranges.");
        foreach (int n in v.oneStarGrowth) if (n < 0 || n > 30) throw new InvalidOperationException("Progression: invalid growth.");
        foreach (int n in v.twoStarGrowth) if (n < 0 || n > 30) throw new InvalidOperationException("Progression: invalid growth.");
    }
}
public static class ProgressionText
{
    public static string Get(string key) => GameText.Get("progression." + key);
    public static string Format(string key, params TextArgument[] args) => GameText.Get("progression." + key, args);
}
