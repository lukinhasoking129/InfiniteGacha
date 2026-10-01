using UnityEngine;

public sealed partial class NexusWorldView
{
    // Presentation-only deep link; never upgrades, builds or collects implicitly.
    public void FocusResourceBuilding(string id)
    {
        var building = NexusBaseRules.Find(currentSave, id); if (building == null || IsEditing) return;
        selectedBuildingId = id;
        cameraFocus = new Vector3(building.gridX * 2.05f, 0, building.gridZ * 2.05f);
        RebuildBuildings(); ApplyCameraPose(); SelectionChanged?.Invoke(building);
    }
}
