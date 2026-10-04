using System;
using System.Collections.Generic;
using UnityEngine;

public enum FtueStep { Opening, Summon, Construction, Party, FirstFloor, Synthesis, Skill, Social, Climb, Hook, Complete }

[Serializable]
public sealed class FtueMetric
{
    public string step, outcome;
    public float seconds;
}

[Serializable]
public sealed class FtueState
{
    public int schemaVersion = 1;
    public FtueStep step;
    public bool skipped, starterClaimed, synthesisDeclined, skillReviewed, socialReviewed, metricsOptIn, wishlistSaved;
    public int openingSlide, baselineSyntheses;
    // Additive flow revision: absent in older saves, which keep their existing lesson.
    public int prologueVersion;
    public FtuePrologueState prologueState;
    public float activeSeconds, firstSummonSeconds = -1, firstCombatSeconds = -1;
    public List<string> initialSkills = new List<string>();
    public List<FtueMetric> metrics = new List<FtueMetric>();
}

[Serializable]
public sealed class FtueDefinition
{
    public int schemaVersion = 1;
    public int starterCompanions, starterGems, starterMaterials, starterSupplies, demoMaxFloor;
    public string wishlistUrl;
    public FtueLesson[] lessons;
    public FtueFloor[] starterFloors;
}

[Serializable]
public sealed class FtueFloor
{
    public int floor, phases;
    public MissionObjectiveType objective;
}

[Serializable]
public sealed class FtueLesson
{
    public string id, titleKey, bodyKey, actionKey, highlight;
    public int targetSeconds;
}

public static class FtueContent
{
    static FtueDefinition cached;
    public static FtueDefinition Definition => cached ?? (cached = JsonUtility.FromJson<FtueDefinition>(
        Resources.Load<TextAsset>("Onboarding/ftue-v1").text));
    public static FtueLesson Lesson(FtueStep step) => Definition.lessons[Math.Max(0, Math.Min(Definition.lessons.Length - 1, (int)step))];
}

public static class DemoBuildRules
{
    public static bool Enabled
    {
        get
        {
#if INFINITE_GACHA_DEMO
            return true;
#else
            return false;
#endif
        }
    }
    public static bool AllowsFloor(int floor, bool demo) => !demo || floor <= FtueContent.Definition.demoMaxFloor;
}
