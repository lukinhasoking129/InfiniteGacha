using System;
using System.Collections.Generic;
using UnityEngine;

public enum HeroDetailsSection { Overview, Attributes, Equipment, Skills, Profile, Condition, Records }

/// Owns one detached hero, not a second campaign. Legacy helpers may normalize
/// this projection; they never receive the live participant during consultation.
public sealed class HeroDetailsProjection
{
    public readonly HeroInstance Hero;
    public readonly int Team;
    public readonly bool Leader, ReadOnly;
    public readonly string TeamLabel, ClassLabel;
    public readonly int[] Attributes, Unpenalized;
    public HeroDetailsProjection(GameSaveData save, HeroInstance source, bool readOnly)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        Hero = JsonUtility.FromJson<HeroInstance>(JsonUtility.ToJson(source));
        Hero.definition = source.definition;
        // Do not UpgradeHero: it can generate an absent biography and reveal
        // growth in old records. Only official numeric fallback is needed here.
        HeroIdentityRules.EnsureCoreAttributes(Hero);
        ClassLabel = GameText.LocalizeLiteral(HeroClassRules.DisplayClass(Hero));
        Team = HeroRosterProjection.TeamIndex(save, source.instanceId);
        TeamLabel = Team < 0 ? HeroDetailsView.T("noTeam") : TeamPreparationProjection.TeamName(save, Team);
        var ids = Team < 0 ? null : save?.partyPresets?[Team]?.heroIds;
        Leader = ids != null && ids.Count > 0 && ids[0] == source.instanceId;
        ReadOnly = readOnly || !source.isAlive || GameSaveService.WriteProtected ||
            save?.heroes?.Find(h => h != null && h.instanceId == source.instanceId) != source;
        Attributes = new[] { HeroIdentityRules.TotalStrength(Hero), HeroIdentityRules.TotalIntelligence(Hero), HeroIdentityRules.TotalResistance(Hero), HeroIdentityRules.TotalAgility(Hero) };
        Unpenalized = new[] { HeroIdentityRules.MaximumStrength(Hero), HeroIdentityRules.MaximumIntelligence(Hero), HeroIdentityRules.MaximumResistance(Hero), HeroIdentityRules.MaximumAgility(Hero) };
    }
    public string Demand(GameSaveData save) => HeroDemandText.Full(save, Hero);
    public List<HeroSkillInstance> Skills(string search, string category)
    {
        var result = new List<HeroSkillInstance>(); string needle = HeroRosterQuery.Fold(search);
        if (Hero.abilities != null) foreach (var skill in Hero.abilities)
            if (skill != null && (string.IsNullOrEmpty(category) || skill.category == category) &&
                HeroRosterQuery.Fold(skill.displayName + " " + skill.category).Contains(needle)) result.Add(skill);
        return result;
    }
    public string Growth => Hero.growthRevealed ? GameText.LocalizeLiteral(HeroIdentityRules.GrowthName(Hero.growthType)) : HeroDetailsView.T("hidden");
    public string Potential => Hero.potentialRevealed ? Hero.potential.ToString() : HeroDetailsView.T("hidden");
}

[Serializable]
public sealed class HeroDetailsPreferences
{
    public int version = 1, portraitSize = 1;
    public bool compactOverview, compactSkills = true, showSecondary = true;
    static string Key => "InfiniteGacha.HeroDetails.v1" + (GameSaveService.IsValidationSession ? ".validation" : "");
    public static HeroDetailsPreferences Read()
    {
        HeroDetailsPreferences result = null;
        try { if (PlayerPrefs.HasKey(Key)) result = JsonUtility.FromJson<HeroDetailsPreferences>(PlayerPrefs.GetString(Key)); }
        catch (ArgumentException) { }
        if (result == null || result.version != 1) result = new HeroDetailsPreferences();
        result.portraitSize = Mathf.Clamp(result.portraitSize, 0, 2); return result;
    }
    public void Save() { PlayerPrefs.SetString(Key, JsonUtility.ToJson(this)); PlayerPrefs.Save(); }
    public static void Restore() { PlayerPrefs.DeleteKey(Key); PlayerPrefs.Save(); }
}
