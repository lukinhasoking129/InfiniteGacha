using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V090DomainChecks
{
    public static void DoorsBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");checks=0;
            var save=new GameSaveData{navigationRulesVersion=1};
            save.nexusBuildings.Clear();
            var core=new NexusBuildingState{instanceId="plaza",type=NexusBuildingType.NexusCore,gridX=-5,gridZ=0,level=1};
            var room=new NexusBuildingState{instanceId="room",type=NexusBuildingType.Inn,gridX=3,gridZ=0,level=1};
            save.nexusBuildings.Add(core);save.nexusBuildings.Add(room);
            var definition=NexusBuildingCatalog.Get(NexusBuildingType.Storage);
            for(int rotation=0;rotation<4;rotation++)
            {
                room.rotationQuarterTurns=rotation;
                Require(NexusDoorAccessRules.Accessible(save,room),"Open door inaccessible: "+rotation);
                var door=NexusDoorAccessRules.Door(room);
                Require(!NexusBaseRules.OccupiesCell(room,door.x,door.y),"Door inside footprint");
                int gold=save.gold,gems=save.gems;
                Require(!NexusDoorAccessRules.ValidatePosition(save,null,definition,door.x,door.y,0,out string message),"Covered door accepted");
                Require(!string.IsNullOrEmpty(message)&&save.gold==gold&&save.gems==gems,"Preview changed balances/no explanation");
            }
            room.rotationQuarterTurns=0;
            var blocked=NexusDoorAccessRules.Door(room);
            var oldBlocker=new NexusBuildingState{instanceId="legacy",type=NexusBuildingType.Garden,gridX=blocked.x,gridZ=blocked.y,level=1};
            save.nexusBuildings.Add(oldBlocker);
            Require(!NexusDoorAccessRules.Accessible(save,room),"Legacy blocked fixture incorrect");
            Require(NexusDoorAccessRules.ValidatePosition(save,null,definition,-2,-3,0,out _),"Unrelated edit must grandfather old blocked door");
            Require(!NexusDoorAccessRules.ValidatePosition(save,room,NexusBuildingCatalog.Get(room),room.gridX,room.gridZ,0,out _),"Editing blocked room must restore access");
            Require(NexusDoorAccessRules.ValidatePosition(save,room,NexusBuildingCatalog.Get(room),room.gridX,room.gridZ,2,out _),"Corrective rotation rejected");
            save.nexusBuildings.Remove(oldBlocker);
            var root=new NexusBuildingState{instanceId="root",type=NexusBuildingType.Forge,gridX=-2,gridZ=2,level=2};
            save.nexusBuildings.Add(root);
            var proposed=new List<NexusBuildingState>(save.nexusBuildings);
            Require(NexusDoorAccessRules.ValidateFusion(save,root,NexusBuildingType.EquipmentWorkshop,new[]{root},out _),"Free fusion door rejected");
            proposed.Add(new NexusBuildingState{instanceId="wall",type=NexusBuildingType.Garden,gridX=blocked.x,gridZ=blocked.y,level=1});
            Require(!NexusDoorAccessRules.Validate(save,proposed,new HashSet<string>{"wall"},out _),"Complex edit did not protect unrelated door");
            save.navigationRulesVersion=0;
            Require(NexusDoorAccessRules.Validate(save,proposed,new HashSet<string>{"wall"},out _),"Historical construction cohort changed");
            Directory.CreateDirectory("Docs/0.90.0");File.WriteAllText("Docs/0.90.0/doors-result.txt","PASS "+checks+" checks; 4 rotations, blockage, migration, correction and fusion preview.\n");
            Debug.Log("V090_DOORS_PASS "+checks);Done();
        }
        catch(Exception e){Fail(e);}
    }
}
