using System;

public static class MissionContentCatalog
{
    static readonly MissionContentDocument document = ContentCatalogLoader.Load<MissionContentDocument>(
        "Content/v1/mission-content", 1);

    public static BiomeContentRecord Biome(BattlefieldType field)
    {
        int index = (int)field;
        return index >= 0 && index < document.biomes.Length ? document.biomes[index] : null;
    }

    public static MissionObjectiveContentRecord Objective(MissionObjectiveType type)
    {
        int index = (int)type;
        return index >= 0 && index < document.objectives.Length ? document.objectives[index] : null;
    }

    public static NarrativeArcContentRecord Arc(int band)
    {
        return band >= 0 && band < document.arcs.Length ? document.arcs[band] : null;
    }

    public static SpecialFloorContentRecord SpecialFloor(int floor)
    {
        foreach (SpecialFloorContentRecord entry in document.specialFloors)
            if (entry.floor == floor) return entry;
        return null;
    }

    public static string[] OptionalObjectives => document.optionalObjectives;
    public static string[] Traps => document.traps;
    public static int BiomeCount => document.biomes.Length;
    public static int RandomObjectiveCount => Math.Min(12, document.objectives.Length);
}
