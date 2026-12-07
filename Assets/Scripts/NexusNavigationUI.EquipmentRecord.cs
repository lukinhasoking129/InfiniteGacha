using UnityEngine;

public sealed partial class NexusNavigationUI
{
    EquipmentDetailsUI selectionEquipmentRecord;
    void OpenSelectionEquipmentRecord(string id)
    {
        var item=EquipmentGachaRules.Find(GameSaveService.Current,id);
        if(item==null||equipmentSelectionPanel==null||!equipmentSelectionPanel.activeInHierarchy)return;
        if(selectionEquipmentRecord==null)
        {
            selectionEquipmentRecord=gameObject.AddComponent<EquipmentDetailsUI>();
            selectionEquipmentRecord.Initialize(equipmentSelectionPanel.GetComponentInParent<Canvas>().rootCanvas,font,"SelectionEquipmentRecord",RefreshModernEquipmentPicker);
        }
        // Keep the picker, search, scroll and pending preparation alive below
        // the shared sheet. Choosing context never activates a different team.
        selectionEquipmentRecord.Show(item,new EquipmentDetailsContext {origin="selection",heroId=equipmentSelectionHeroId,slot=equipmentSelectionSlot,readOnly=!CanSelectEquipment(equipmentSelectionHeroId)});
    }
}
