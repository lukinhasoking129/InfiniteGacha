using System;
using System.Collections.Generic;
using UnityEditor.Build;

public static class WorldEncounterContentValidator
{
    static void Require(bool ok, string why) { if (!ok) throw new BuildFailedException("World encounters: " + why); }
    public static void Validate()
    {
        WorldEncounterRules.Reload();
        var data = WorldEncounterRules.Data;
        var ids = new HashSet<string>(); var kinds = new HashSet<WorldEnemyArchetype>();
        Require(data.schemaVersion == 1 && data.creatures != null && data.biomes != null, "schema/banks");
        foreach (var creature in data.creatures)
        {
            Require(creature != null && !string.IsNullOrWhiteSpace(creature.id) && ids.Add(creature.id), "duplicate/empty creature id");
            Require(Enum.IsDefined(typeof(WorldEnemyArchetype), creature.archetype) && kinds.Add(creature.archetype) && creature.weight > 0, "archetype/weight");
            Require(GameText.HasKey(creature.labelKey, "pt-BR") && GameText.HasKey(creature.labelKey, "en"), "missing label " + creature.labelKey);
            Require(creature.worldThemes != null && creature.worldThemes.Length > 0, "empty compatible worlds");
            var seen = new HashSet<string>();
            foreach (string theme in creature.worldThemes)
                Require(seen.Add(theme) && Array.Exists(WorldContent.Generation.themes, t => t.id == theme), "orphan/duplicate world theme " + theme);
        }
        Require(kinds.Count == Enum.GetValues(typeof(WorldEnemyArchetype)).Length, "missing creature family");
        foreach (var world in WorldContent.Generation.themes)
            Require(Array.Exists(data.creatures, c => Array.IndexOf(c.worldThemes, world.id) >= 0), "world without encounter bank");
        var biomes = new HashSet<BattlefieldType>();
        foreach (var biome in data.biomes)
        {
            Require(Enum.IsDefined(typeof(BattlefieldType), biome.biome) && biomes.Add(biome.biome), "orphan/duplicate biome");
            Require(biome.visitors != null && biome.visitors.Length > 0, "empty visitor bank");
            var seen = new HashSet<WorldEnemyArchetype>();
            foreach (var kind in biome.visitors) Require(seen.Add(kind) && kinds.Contains(kind), "orphan/duplicate visitor");
        }
        Require(biomes.Count == Enum.GetValues(typeof(BattlefieldType)).Length, "missing biome");
    }
}
