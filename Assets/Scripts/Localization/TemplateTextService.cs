using System;
using System.Collections.Generic;

/// Shared P17 context resolver. Formatting has no save writes or random calls.
/// Source is invariant PT-BR for persisted rules; Get is presentation-localized.
public static class TemplateTextService
{
    public static string Get(GameSaveData save, string key, HeroInstance hero = null, params TextArgument[] variables)
        => Resolve(save, key, hero, false, variables);
    public static string Source(GameSaveData save, string key, HeroInstance hero = null, params TextArgument[] variables)
        => Resolve(save, key, hero, true, variables);

    static string Resolve(GameSaveData save, string key, HeroInstance hero, bool source, TextArgument[] variables)
    {
        var world = save == null ? null : save.worldIdentity;
        // Explicit variables take precedence. Never generate/upgrade identity while formatting.
        var values = new List<TextArgument>();
        if (variables != null) values.AddRange(variables);
        Add(values, "world", world == null ? save == null ? "" : save.worldName : world.worldName);
        Add(values, "city", world == null ? GameText.GetSource("demand66.cityFallback") : world.city);
        Add(values, "bridge", world == null ? "" : world.bridge);
        Add(values, "kingdom", world == null ? "" : world.kingdom);
        Add(values, "pantheon", world == null ? "" : world.pantheon);
        Add(values, "faction", world == null || world.factions == null || world.factions.Length == 0 || world.factions[0] == null ? "" : world.factions[0].name);
        Add(values, "hero", hero == null ? "" : hero.displayName);
        Add(values, "floor", hero == null ? save == null ? 0 : save.highestTowerFloor : hero.deathFloor);
        Add(values, "plaza", world == null ? "" : world.plaza);
        Add(values, "title", world == null ? "" : world.nobleTitle);
        Add(values, "profession", hero == null ? "" : hero.profession);
        return source ? GameText.GetSource(key, values.ToArray()) : GameText.Get(key, values.ToArray());
    }
    static void Add(List<TextArgument> values, string name, object value)
    {
        foreach (var entry in values) if (entry.name == name) return;
        values.Add(GameText.Arg(name, value));
    }
}
