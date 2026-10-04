using System.Collections.Generic;

public static partial class NexusBaseRules
{
    /// <summary>An edge is shared footprint border, never a corner or an unrelated building.</summary>
    public static bool FacilitiesDirectlyLinked(NexusBuildingState first, NexusBuildingState second)
    {
        if (first == null || second == null || first == second) return false;
        bool compatible = IsAnnex(first.type) && SameAnnexNetwork(first.type, second.type) ||
            IsAnnex(second.type) && SameAnnexNetwork(second.type, first.type);
        if (!compatible) return false;
        var definition = NexusBuildingCatalog.Get(first);
        if (definition == null) return false;
        int rotation = NormalizeRotation(first.rotationQuarterTurns);
        return FootprintsTouch(first.gridX, first.gridZ,
            rotation % 2 == 0 ? definition.footprintWidth : definition.footprintDepth,
            rotation % 2 == 0 ? definition.footprintDepth : definition.footprintWidth, second);
    }

    static NexusBuildingState ConnectedFacility(GameSaveData save, NexusBuildingState root, NexusBuildingType type)
    {
        if (save?.nexusBuildings == null || root == null) return null;
        var nodes = ConnectedFacilities(save.nexusBuildings, root);
        return nodes.Find(node => node.type == type);
    }

    static List<NexusBuildingState> ConnectedFacilities(List<NexusBuildingState> buildings, NexusBuildingState root)
    {
        var result = new List<NexusBuildingState> { root };
        for (int i = 0; i < result.Count; i++)
            foreach (var other in buildings)
                if (other != null && !result.Contains(other) && FacilitiesDirectlyLinked(result[i], other)) result.Add(other);
        return result;
    }
}
