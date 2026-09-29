using System;
using System.Collections.Generic;

public static partial class FeatRules
{
    public const int CurrentVersion = 1;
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
            var seenTitles = new HashSet<string>(StringComparer.Ordinal);
            hero.equippedTitleIds.RemoveAll(id => !Unlocked(save, hero, id) || !seenTitles.Add(id));
            while (hero.equippedTitleIds.Count > TitleSlots(hero)) hero.equippedTitleIds.RemoveAt(hero.equippedTitleIds.Count - 1);
        }
        // All historical campaigns opt in on migration. Golden fixtures use
        // the current save schema but explicitly keep featRulesVersion=0.
        // An in-flight mission retains its own old rules version.
        if (loadedVersion <= 45) save.featRulesVersion = CurrentVersion;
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
        return source?.Find(progress => progress != null && progress.id == definition.id);
    }

    public static bool Unlocked(GameSaveData save, HeroInstance hero, string id)
    {
        FeatDefinition definition = Find(id);
        return definition != null && Progress(save, hero, definition)?.unlocked == true;
    }

    public static int TitleSlots(HeroInstance hero) => hero == null ? 0 : Math.Max(1, Math.Min(4, (Math.Max(1, hero.starGrade) + 1) / 2));

    public static bool EquipTitle(GameSaveData save, HeroInstance hero, string id, out string message)
    {
        FeatDefinition definition = Find(id);
        if (save == null || hero == null || !hero.isAlive || definition == null || !Unlocked(save, hero, id))
        { message = "Título indisponível para este herói."; return false; }
        if (save.activeMission != null) { message = "Altere títulos entre missões."; return false; }
        if (hero.equippedTitleIds == null) hero.equippedTitleIds = new List<string>();
        if (hero.equippedTitleIds.Remove(id)) { message = definition.name + " removido."; return true; }
        if (hero.equippedTitleIds.Count >= TitleSlots(hero))
        { message = "Limite de títulos atingido para " + hero.Stars + "."; return false; }
        hero.equippedTitleIds.Add(id);
        message = definition.name + " equipado.";
        return true;
    }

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
            GameEventBus.Publish(new AchievementUnlocked(definition.id));
            notices += " Feito desbloqueado: " + definition.name + ".";
            if (hero != null) notices += TryAwaken(hero, "feat:" + definition.id, seed);
        }
        if (hero != null) notices += TryAwaken(hero, eventKey, seed);
        return notices.Trim();
    }
}
