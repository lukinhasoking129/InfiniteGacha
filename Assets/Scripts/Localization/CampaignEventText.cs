using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

/// Versioned source/display pairs preserve replay bytes while presenting contextual dialogue.
/// Old saves require no rewrite: known persisted messages resolve through the same templates.
public static class CampaignEventText
{
    sealed class Template
    {
        public string key;
        public Regex pattern;
        public string[] names;
        public string signature;
        public bool ambiguous;
    }
    static readonly List<Template> templates = new List<Template>();
    static readonly Dictionary<string, TextArgument[]> sourceVariables = new Dictionary<string, TextArgument[]>(StringComparer.Ordinal);
    static readonly Dictionary<string, string> sourceKeys = new Dictionary<string, string>(StringComparer.Ordinal);
    static readonly Queue<string> sourceOrder = new Queue<string>();
    static bool loaded;
    static string previousInput, previousLocale, previousOutput;
    static GameSaveData previousSave;
    static MissionRun previousRun;
    static object previousWorld;
    static int previousFloor;
    static string previousWorldName;

    public static string Source(string id, GameSaveData save = null, HeroInstance hero = null, params TextArgument[] variables)
    {
        string key = "campaign66." + id;
        string value = TemplateTextService.Source(save, key + ".source", hero, variables);
        var args = new List<TextArgument>(variables);
        if (hero != null && !args.Exists(arg => arg.name == "hero")) args.Add(GameText.Arg("hero", hero.displayName));
        if (!sourceKeys.ContainsKey(value)) sourceOrder.Enqueue(value);
        sourceKeys[value] = key + ".display"; sourceVariables[value] = args.ToArray();
        while (sourceOrder.Count > 128) { string oldest = sourceOrder.Dequeue(); sourceKeys.Remove(oldest); sourceVariables.Remove(oldest); }
        previousInput = null;
        return value;
    }

    public static string Present(GameSaveData save, MissionRun run, string persisted)
    {
        if (persisted == null) return "";
        int floor = run == null ? save == null ? 0 : save.highestTowerFloor : run.floor;
        if (persisted == previousInput && save == previousSave && run == previousRun && GameText.Locale == previousLocale &&
            previousWorld == save?.worldIdentity && previousWorldName == save?.worldName && previousFloor == floor) return previousOutput;
        previousOutput = ComposedEventText.Present(save,run,persisted,Resolve(save, run, persisted, 0));
        previousInput = persisted; previousSave = save; previousRun = run; previousLocale = GameText.Locale;
        previousWorld = save?.worldIdentity; previousWorldName = save?.worldName; previousFloor = floor;
        return previousOutput;
    }
    static string Resolve(GameSaveData save, MissionRun run, string persisted, int depth)
    {
        Load();
        if (string.IsNullOrEmpty(persisted) || depth > 3) return persisted;
        if (sourceKeys.TryGetValue(persisted, out string key))
        {
            var args = new List<TextArgument>(sourceVariables[persisted]);
            for (int i = 0; i < args.Count; i++)
                if (Nested(args[i].name))
                    args[i] = GameText.Arg(args[i].name, Resolve(save, run, Convert.ToString(args[i].value).Trim(), depth + 1));
            if (run != null && !args.Exists(arg => arg.name == "floor")) args.Add(GameText.Arg("floor", run.floor));
            return TemplateTextService.Get(save, key, null, args.ToArray());
        }
        foreach (var template in templates)
        {
            Match match;
            try { match = template.pattern.Match(persisted); }
            catch (RegexMatchTimeoutException) { continue; }
            if (!match.Success) continue;
            if (template.ambiguous)
                return TemplateTextService.Get(save, "campaign66.legacyAction.display", null,
                    GameText.Arg("hero", match.Groups["hero"].Value),
                    GameText.Arg("action", match.Groups[template.names[template.names.Length - 1]].Value));
            var args = new List<TextArgument>();
            foreach (string name in template.names)
            {
                string value = match.Groups[name].Value;
                if (Nested(name)) value = Resolve(save, run, value.Trim(), depth + 1);
                args.Add(GameText.Arg(name, value));
            }
            if (template.key == "campaign66.memorial.display" && run == null)
            {
                string name = match.Groups["hero"].Value;
                var dead = save?.heroes?.Find(hero => hero != null && !hero.isAlive && hero.displayName == name);
                args.Add(GameText.Arg("floor", dead != null && dead.deathFloor > 0 ? (object)dead.deathFloor : GameText.Get("demand66.unrecorded")));
            }
            if (run != null && !Array.Exists(template.names, name => name == "floor")) args.Add(GameText.Arg("floor", run.floor));
            return TemplateTextService.Get(save, template.key, null, args.ToArray());
        }
        return GameText.LocalizeLiteral(persisted);
    }
    static bool Nested(string name) => name == "event" || name == "consequences" || name == "need" ||
        name == "briefing" || name == "conclusion" || name == "elimination" || name == "mental";

    static void Load()
    {
        if (loaded) return;
        loaded = true;
        var document = GameText.ReadDocument(GameText.SourceLocale);
        if (document == null || document.entries == null) return;
        var token = new Regex(@"\{([A-Za-z][A-Za-z0-9_]*)\}");
        foreach (var entry in document.entries)
        {
            if (entry == null || !entry.key.StartsWith("campaign66.", StringComparison.Ordinal) || !entry.key.EndsWith(".source", StringComparison.Ordinal)) continue;
            // Generic room prose has no unique marker: resolve explicit source projections only.
            if (token.Replace(entry.text, "").Trim().Length < 8 &&
                !entry.text.StartsWith("{hero} usou ", StringComparison.Ordinal)) continue;
            var names = new List<string>(); int offset = 0;
            var pattern = new System.Text.StringBuilder(@"\A");
            foreach (Match variable in token.Matches(entry.text))
            {
                pattern.Append(Regex.Escape(entry.text.Substring(offset, variable.Index - offset)));
                string name = variable.Groups[1].Value;
                if (names.Contains(name)) pattern.Append(@"\k<" + name + ">");
                else { names.Add(name); pattern.Append("(?<" + name + ">.*?)"); }
                offset = variable.Index + variable.Length;
            }
            pattern.Append(Regex.Escape(entry.text.Substring(offset))).Append(@"\z");
            string signature = token.Replace(entry.text, "{}");
            var duplicate = templates.Find(value => value.signature == signature);
            if (duplicate != null) duplicate.ambiguous = true;
            templates.Add(new Template { key = entry.key.Substring(0, entry.key.Length - 7) + ".display",
                signature = signature, ambiguous = duplicate != null, names = names.ToArray(),
                pattern = new Regex(pattern.ToString(), RegexOptions.Singleline | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(20)) });
        }
    }
}
