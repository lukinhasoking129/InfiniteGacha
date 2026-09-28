using System.Collections.Generic;
using UnityEngine;

public sealed partial class NexusWorldView
{
    struct BuildingVisualStamp
    {
        public string id;
        public NexusBuildingType type;
        public int level, x, z, rotation;
        public bool Matches(NexusBuildingState value) => value != null && id == value.instanceId &&
            type == value.type && level == value.level && x == value.gridX && z == value.gridZ &&
            rotation == value.rotationQuarterTurns;
    }
    readonly List<BuildingVisualStamp> visualStamps = new List<BuildingVisualStamp>();
    readonly List<Material> buildingPresentationMaterials = new List<Material>();
    GameSaveData visualSave;
    string visualSelection;
    int visualSections;
    public int BuildingPresentationRevision { get; private set; }

    bool BuildingPresentationChanged()
    {
        var buildings = currentSave == null ? null : currentSave.nexusBuildings;
        int count = buildings == null ? 0 : buildings.Count;
        bool changed = visualSave != currentSave || visualSelection != selectedBuildingId ||
            visualStamps.Count != count || buildingRoot.childCount == 0 || visualSections != SettlementRules.SectionCount(currentSave);
        if (!changed)
            for (int i = 0; i < count; i++)
                if (!visualStamps[i].Matches(buildings[i])) { changed = true; break; }
        if (!changed) return false;
        visualSave = currentSave; visualSelection = selectedBuildingId; visualSections = SettlementRules.SectionCount(currentSave); visualStamps.Clear();
        for (int i = 0; i < count; i++)
        {
            var b = buildings[i];
            visualStamps.Add(b == null ? default : new BuildingVisualStamp { id = b.instanceId,
                type = b.type, level = b.level, x = b.gridX, z = b.gridZ, rotation = b.rotationQuarterTurns });
        }
        return true;
    }

    void ReleaseBuildingPresentationMaterials()
    {
        // Destroy is deferred: hide the old visuals before releasing their materials.
        for (int i = 0; i < buildingRoot.childCount; i++) buildingRoot.GetChild(i).gameObject.SetActive(false);
        buildingColorMaterials.Clear();
        foreach (Material material in buildingPresentationMaterials)
        {
            materials.Remove(material);
            if (material != null) Destroy(material);
        }
        buildingPresentationMaterials.Clear();
    }

    void RememberBuildingPresentationMaterials(int start)
    {
        for (int i = start; i < materials.Count; i++) buildingPresentationMaterials.Add(materials[i]);
        BuildingPresentationRevision++;
    }
}
