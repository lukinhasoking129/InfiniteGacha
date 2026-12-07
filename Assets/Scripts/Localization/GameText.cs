using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

[Serializable]
public sealed class StringTableDocument
{
    public int schemaVersion = 1;
    public string locale;
    public StringTableEntry[] entries;
}

[Serializable]
public sealed class StringTableEntry
{
    public string key;
    public string text;
    public string one;
    public string other;
}

public struct TextArgument
{
    public readonly string name;
    public readonly object value;
    public TextArgument(string name, object value) { this.name = name; this.value = value; }
}

/// <summary>Offline, presentation-only string tables. Never touches campaign RNG.</summary>
public static class GameText
{
    public const string SourceLocale = "pt-BR";
    public const string PseudoLocale = "qps-ploc";
    static readonly string[] Supported = { SourceLocale, "en", "es", "ja", PseudoLocale };
    static readonly Dictionary<string, Dictionary<string, StringTableEntry>> Tables =
        new Dictionary<string, Dictionary<string, StringTableEntry>>(StringComparer.Ordinal);
    static readonly Dictionary<string, string> SourceKeys = new Dictionary<string, string>(StringComparer.Ordinal);
    static readonly Regex ProtectedToken = new Regex(@"(<[^>]*>|\{[a-zA-Z][a-zA-Z0-9_]*\})", RegexOptions.Compiled);
    static string locale = SourceLocale;
    public static event Action Changed;
    public static string Locale => locale;
    public static IReadOnlyList<string> SupportedLocales => Supported;

    public static void Initialize(GameSaveData save)
    {
        Load(SourceLocale);
        Load("en");
        SetLocale(save == null ? SourceLocale : save.uiLanguage, false);
    }

    public static bool SetLocale(string requested, bool persist = true)
    {
        if (string.IsNullOrEmpty(requested)) requested = SourceLocale;
        bool supported = Array.IndexOf(Supported, requested) >= 0;
        if (!supported) requested = SourceLocale;
        if (locale == requested) return supported;
        locale = requested;
        if (persist)
        {
            GameSaveService.Current.uiLanguage = locale;
            GameSaveService.Save();
        }
        Changed?.Invoke();
        return supported;
    }

    public static TextArgument Arg(string name, object value) => new TextArgument(name, value);

    public static string Get(string key, params TextArgument[] arguments)
    {
        StringTableEntry entry = Find(key, locale) ?? Find(key, SourceLocale);
        string value = entry == null ? key : entry.text;
        if (locale == PseudoLocale) value = Pseudo(value);
        return ReplaceArguments(value, arguments);
    }
    // Persisted rule text must not depend on the current presentation locale.
    public static string GetSource(string key, params TextArgument[] arguments) =>
        ReplaceArguments(Find(key,SourceLocale)?.text ?? key,arguments);

    public static string Plural(string key, int count, params TextArgument[] arguments)
    {
        StringTableEntry entry = Find(key, locale) ?? Find(key, SourceLocale);
        string value = entry == null ? key : count == 1 && !string.IsNullOrEmpty(entry.one) ? entry.one :
            !string.IsNullOrEmpty(entry.other) ? entry.other : entry.text;
        if (locale == PseudoLocale) value = Pseudo(value);
        value = value.Replace("{count}", count.ToString(CultureInfo.InvariantCulture));
        return ReplaceArguments(value, arguments);
    }

    public static bool TryTranslateLiteral(string source, out string translated)
    {
        translated = source;
        if (string.IsNullOrEmpty(source) || locale == SourceLocale) return false;
        Load(SourceLocale);
        if (!SourceKeys.TryGetValue(source, out string key)) return false;
        translated = Get(key);
        return true;
    }

    public static string LocalizeLiteral(string source) =>
        TryTranslateLiteral(source, out string translated) ? translated : source;

    public static bool HasKey(string key, string requestedLocale)
    {
        return Find(key, requestedLocale) != null;
    }

    public static StringTableDocument ReadDocument(string requestedLocale)
    {
        TextAsset asset = Resources.Load<TextAsset>("Localization/" + requestedLocale);
        StringTableDocument document = asset == null ? null : JsonUtility.FromJson<StringTableDocument>(asset.text);
        TextAsset mortality = Resources.Load<TextAsset>("Localization/Mortality/" + requestedLocale);
        if (document != null && mortality != null)
        {
            StringTableDocument extra = JsonUtility.FromJson<StringTableDocument>(mortality.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset lifecycle = Resources.Load<TextAsset>("Localization/HeroLifecycle/" + requestedLocale);
        if (document != null && lifecycle != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(lifecycle.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset tower = Resources.Load<TextAsset>("Localization/TowerChallenges/" + requestedLocale);
        if (document != null && tower != null)
        {
            StringTableDocument extra = JsonUtility.FromJson<StringTableDocument>(tower.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset settlement = Resources.Load<TextAsset>("Localization/Settlement/" + requestedLocale);
        if (document != null && settlement != null)
        {
            StringTableDocument extra = JsonUtility.FromJson<StringTableDocument>(settlement.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset progression = Resources.Load<TextAsset>("Localization/Progression/" + requestedLocale);
        if (document != null && progression != null)
        {
            StringTableDocument extra = JsonUtility.FromJson<StringTableDocument>(progression.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset dungeon = Resources.Load<TextAsset>("Localization/Dungeons/" + requestedLocale);
        if (document != null && dungeon != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(dungeon.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset campaign = Resources.Load<TextAsset>("Localization/Campaign/" + requestedLocale);
        if (document != null && campaign != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(campaign.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset tutorial = Resources.Load<TextAsset>("Localization/TutorialGate/" + requestedLocale);
        if (document != null && tutorial != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(tutorial.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset roster = Resources.Load<TextAsset>("Localization/HeroRoster/" + requestedLocale);
        if (document != null && roster != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(roster.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset preparation = Resources.Load<TextAsset>("Localization/Preparation/" + requestedLocale);
        if (document != null && preparation != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(preparation.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset items = Resources.Load<TextAsset>("Localization/Items/" + requestedLocale);
        if (document != null && items != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(items.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset production = Resources.Load<TextAsset>("Localization/Production/" + requestedLocale);
        if (document != null && production != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(production.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset composition = Resources.Load<TextAsset>("Localization/Composition/" + requestedLocale);
        if (document != null && composition != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(composition.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset living = Resources.Load<TextAsset>("Localization/LivingNexus/" + requestedLocale);
        if (document != null && living != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(living.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset returns = Resources.Load<TextAsset>("Localization/ReturnLoop/" + requestedLocale);
        if (document != null && returns != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(returns.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset encounters = Resources.Load<TextAsset>("Localization/WorldEncounters/" + requestedLocale);
        if (document != null && encounters != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(encounters.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset missionReturns = Resources.Load<TextAsset>("Localization/MissionReturn/" + requestedLocale);
        if (document != null && missionReturns != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(missionReturns.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset heroRemake = Resources.Load<TextAsset>("Localization/HeroRosterRemake/" + requestedLocale);
        if (document != null && heroRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(heroRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset itemRemake = Resources.Load<TextAsset>("Localization/ItemInventoryRemake/" + requestedLocale);
        if (document != null && itemRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(itemRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries);
            document.entries = entries.ToArray();
        }
        TextAsset summonRemake = Resources.Load<TextAsset>("Localization/SummonRemake/" + requestedLocale);
        if(document!=null&&summonRemake!=null)
        {
            var extra=JsonUtility.FromJson<StringTableDocument>(summonRemake.text);
            var entries=new List<StringTableEntry>(document.entries);
            if(extra.entries!=null)entries.AddRange(extra.entries);document.entries=entries.ToArray();
        }
        TextAsset synthesisRemake = Resources.Load<TextAsset>("Localization/SynthesisRemake/" + requestedLocale);
        if (document != null && synthesisRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(synthesisRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset baseRemake = Resources.Load<TextAsset>("Localization/BaseHudRemake/" + requestedLocale);
        if (document != null && baseRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(baseRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset shopRemake = Resources.Load<TextAsset>("Localization/CombatShopRemake/" + requestedLocale);
        if (document != null && shopRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(shopRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset teamRemake = Resources.Load<TextAsset>("Localization/TeamRemake/" + requestedLocale);
        if (document != null && teamRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(teamRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset towerRemake = Resources.Load<TextAsset>("Localization/TowerRemake/" + requestedLocale);
        if (document != null && towerRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(towerRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset navigationRemake = Resources.Load<TextAsset>("Localization/NavigationRemake/" + requestedLocale);
        if (document != null && navigationRemake != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(navigationRemake.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset heroDetails = Resources.Load<TextAsset>("Localization/HeroDetails/" + requestedLocale);
        if (document != null && heroDetails != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(heroDetails.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset combatHud = Resources.Load<TextAsset>("Localization/CombatHud/" + requestedLocale);
        if (document != null && combatHud != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(combatHud.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        TextAsset equipmentDetails = Resources.Load<TextAsset>("Localization/EquipmentDetails/" + requestedLocale);
        if (document != null && equipmentDetails != null)
        {
            var extra = JsonUtility.FromJson<StringTableDocument>(equipmentDetails.text);
            var entries = new List<StringTableEntry>(document.entries);
            if (extra.entries != null) entries.AddRange(extra.entries); document.entries = entries.ToArray();
        }
        return document;
    }

    static StringTableEntry Find(string key, string requestedLocale)
    {
        if (requestedLocale == PseudoLocale) requestedLocale = SourceLocale;
        Load(requestedLocale);
        return Tables.TryGetValue(requestedLocale, out var table) && table.TryGetValue(key, out var entry) ? entry : null;
    }

    static void Load(string requestedLocale)
    {
        if (Tables.ContainsKey(requestedLocale)) return;
        var table = new Dictionary<string, StringTableEntry>(StringComparer.Ordinal);
        StringTableDocument document = ReadDocument(requestedLocale);
        if (document != null && document.entries != null)
            foreach (StringTableEntry entry in document.entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.key) || table.ContainsKey(entry.key)) continue;
                table.Add(entry.key, entry);
                if (requestedLocale == SourceLocale && !string.IsNullOrEmpty(entry.text) && !SourceKeys.ContainsKey(entry.text))
                    SourceKeys.Add(entry.text, entry.key);
            }
        Tables[requestedLocale] = table;
    }

    static string ReplaceArguments(string value, TextArgument[] arguments)
    {
        if (string.IsNullOrEmpty(value) || arguments == null) return value;
        foreach (TextArgument argument in arguments)
            if (!string.IsNullOrEmpty(argument.name))
                value = value.Replace("{" + argument.name + "}", Convert.ToString(argument.value, CultureInfo.InvariantCulture) ?? string.Empty);
        return value;
    }

    static string Pseudo(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        string[] pieces = ProtectedToken.Split(value);
        var builder = new StringBuilder(value.Length * 2 + 4);
        builder.Append("[[");
        foreach (string piece in pieces)
        {
            if (ProtectedToken.IsMatch(piece) && ProtectedToken.Match(piece).Length == piece.Length)
            { builder.Append(piece); continue; }
            int added = 0;
            foreach (char character in piece)
            {
                builder.Append(character);
                if (char.IsLetter(character) && (++added % 2 == 0)) builder.Append('~');
            }
        }
        builder.Append("]]");
        return builder.ToString();
    }
}
