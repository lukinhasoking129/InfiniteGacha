using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class NexusWorldView
{
    static readonly NexusBuildingType[] residentRoutine={NexusBuildingType.Inn,NexusBuildingType.Garden,NexusBuildingType.Storage,
        NexusBuildingType.Altar,NexusBuildingType.Temple,NexusBuildingType.Forge,NexusBuildingType.Refectory,NexusBuildingType.Smithy,
        NexusBuildingType.Carpentry,NexusBuildingType.ReinforcementFacility,NexusBuildingType.EquipmentWorkshop,
        NexusBuildingType.MagicResearchLaboratory,NexusBuildingType.AlchemyLaboratory,NexusBuildingType.Library,
        NexusBuildingType.MagicHall,NexusBuildingType.TacticsRoom};
    readonly ResidentGridPathfinder residentPaths=new ResidentGridPathfinder();
    readonly List<Vector3> residentExitScratch=new List<Vector3>();
    readonly List<Renderer> residentVisibilityScratch=new List<Renderer>(64);
    Func<Vector2Int,bool> residentPathAllowed;
    Resident pathMovingResident;
    bool CanBuildResidentPathCell(Vector2Int cell) => residentTerrainCells.Contains(cell)&&CanResidentEnterSection(pathMovingResident,cell);
}
