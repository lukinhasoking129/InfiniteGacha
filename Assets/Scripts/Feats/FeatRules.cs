using System;
using System.Collections.Generic;

public static partial class FeatRules
{
    public const int CurrentVersion = 2;
    static readonly FeatCatalogDocument catalog = ContentCatalogLoader.Load<FeatCatalogDocument>("Content/v1/feats", 1);
    static readonly string legacyEmptyFeat = LegacyEmptyFeat();
    public static IReadOnlyList<FeatDefinition> All => catalog.feats;
    public static IReadOnlyList<AwakeningDefinition> Awakenings => catalog.awakenings;

    public static void UpgradeSave(GameSaveData save, int loadedVersion)
    {
        if (save == null) return;
        if (save.accountFeats == null) save.accountFeats = new List<FeatProgress>();
        if (save.heroes != null) foreach (HeroInstance hero in save.heroes)
        {
            if (hero == null) continue;
            if (hero.feats == null) hero.feats = new List<FeatProgress>();
            if (hero.equippedTitleIds == null) hero.equippedTitleIds = new List<string>();
            // Retained only for historical missions/replays. Unlock progress is
            // authoritative for all missions created under permanent-title rules.
        }
        // All historical campaigns opt in on migration. Golden fixtures use
        // the current save schema but explicitly keep featRulesVersion=0.
        // An in-flight mission retains its own old rules version.
        bool hasProgress = save.accountFeats.Count > 0;
        if (save.heroes != null) foreach (HeroInstance hero in save.heroes)
            if (hero != null && (hero.feats.Count > 0 || hero.equippedTitleIds.Count > 0)) hasProgress = true;
        if (loadedVersion <= 45 || save.featRulesVersion == 1 || save.featRulesVersion <= 0 && hasProgress)
            save.featRulesVersion = CurrentVersion;
    }

    static string LegacyEmptyFeat()
    {
        // JsonUtility serializes a null nested class as a zero-valued object.
        // Derive its exact legacy fragment once rather than guessing its fields.
        string json = UnityEngine.JsonUtility.ToJson(new CombatUnit());
        int start = json.LastIndexOf(",\"feat\":", StringComparison.Ordinal);
        return start < 0 ? "" : json.Substring(start, json.Length - start - 1);
    }

    public static string LegacyChecksumJson(string json) => json
        .Replace("\"featRulesVersion\":0,", "")
        .Replace(legacyEmptyFeat, "");

    public static FeatDefinition Find(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        foreach (FeatDefinition feat in catalog.feats) if (feat.id == id) return feat;
        return null;
    }

    public static FeatProgress Progress(GameSaveData save, HeroInstance hero, FeatDefinition definition)
    {
        if (definition == null) return null;
        List<FeatProgress> source = definition.scope == "account" ? save?.accountFeats : hero?.feats;
        FeatProgress result = null;
        if (source != null) foreach (FeatProgress progress in source)
            if (progress != null && progress.id == definition.id && (result == null ||
                progress.unlocked && !result.unlocked || progress.unlocked == result.unlocked && progress.count > result.count))
                result = progress;
        return result;
    }

    public static bool Unlocked(GameSaveData save, HeroInstance hero, string id)
    {
        FeatDefinition definition = Find(id);
        return definition != null && Progress(save, hero, definition)?.unlocked == true;
    }

    public static int ActiveTitleCount(GameSaveData save, HeroInstance hero)
    { int count = 0; foreach (FeatDefinition title in catalog.feats) if (Unlocked(save, hero, title.id)) count++; return count; }

    public static int PermanentValue(FeatDefinition title) => title.permanentValue > 0 ? title.permanentValue : title.value;

    static bool ActiveTitle(GameSaveData save, HeroInstance hero, FeatDefinition title, int version) =>
        Unlocked(save, hero, title.id) && (version >= 2 || hero.equippedTitleIds != null && hero.equippedTitleIds.Contains(title.id));

    public static string Record(GameSaveData save, HeroInstance hero, string eventKey, int amount, int seed)
    {
        if (save == null || save.featRulesVersion <= 0 || string.IsNullOrEmpty(eventKey) || amount <= 0) return "";
        string notices = "";
        foreach (FeatDefinition definition in catalog.feats)
        {
            if (definition.eventKey != eventKey) continue;
            List<FeatProgress> source = definition.scope == "account" ? save.accountFeats : hero?.feats;
            if (source == null) continue;
            FeatProgress state = source.Find(item => item != null && item.id == definition.id);
            if (state == null) { state = new FeatProgress { id = definition.id }; source.Add(state); }
            state.count = (int)Math.Min((long)int.MaxValue, (long)Math.Max(0, state.count) + amount);
            if (state.unlocked || state.count < Math.Max(1, definition.target)) continue;
            state.unlocked = true;
            int gemReward = GemIncomeRules.FeatReward(definition);
            save.gems += gemReward;
            GameEventBus.Publish(new AchievementUnlocked(definition.id));
            notices += " Feito desbloqueado: " + definition.name + ".";
            if (gemReward > 0) notices += " " + GameText.Get("production71.featReward", GameText.Arg("gems", gemReward));
            if (hero != null) notices += TryAwaken(hero, "feat:" + definition.id, seed);
        }
        if (hero != null) notices += TryAwaken(hero, eventKey, seed);
        return notices.Trim();
    }
}
