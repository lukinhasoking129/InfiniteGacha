using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// Presentation access only: no resident/path/placement/simulation modifications.
public sealed partial class NexusWorldView
{
    bool allHudLabels;
    public void SetHudBuildingLabels(bool all)
    {
        allHudLabels=all;
        UpdateScreenLabels();
    }
    public void SelectHudBuilding(string id)
    {
        if(NexusBaseRules.Find(currentSave,id)==null)return;
        selectedBuildingId=id;hudResidentId=null;RebuildBuildings();SetHudBuildingLabels(allHudLabels);SelectionChanged?.Invoke(SelectedBuilding);
    }
}
