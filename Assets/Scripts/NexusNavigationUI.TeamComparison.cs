using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    Text comparisonCurrent, comparisonCandidate;
    ItemIconGraphic comparisonCurrentIcon, comparisonCandidateIcon;
    void BuildComparisonIdentities(Transform parent)
    {
        var pair=gearUi.Stack("ComparedItems",parent,true); gearUi.RowSize(pair);
        BuildComparedItem(pair,"CurrentItem","comparisonCurrent",out comparisonCurrent,out comparisonCurrentIcon);
        BuildComparedItem(pair,"CandidateItem","comparisonCandidate",out comparisonCandidate,out comparisonCandidateIcon);
    }
    void BuildComparedItem(Transform parent,string name,string label,out Text text,out ItemIconGraphic icon)
    {
        var card=gearUi.Stack(name,parent,false,12); RosterUiElements.Size(card,-1,0,1);
        gearUi.Plate(card,new Color(.04f,.066f,.093f));
        gearUi.Text("Label",card,TeamPreparationView.T(label),gearUi.FontSize-3,true).color=gearUi.Accent;
        var row=gearUi.Stack("Identity",card,true); gearUi.RowSize(row);
        var image=RosterUiElements.Rect("Icon",row); RosterUiElements.Size(image,70,70);
        icon=image.gameObject.AddComponent<ItemIconGraphic>(); icon.raycastTarget=false;
        text=gearUi.Text("Equipment",row,"",gearUi.FontSize-1,true); RosterUiElements.Size(text.transform,-1,0,1);
    }
    void RefreshComparisonIdentities(EquipmentChangePreview preview)
    {
        if(comparisonCurrent==null || preview==null)return;
        string before=equipmentSelectionSlot==EquipmentSlot.MainHand?preview.mainBefore:equipmentSelectionSlot==EquipmentSlot.OffHand?preview.offBefore:equipmentSelectionSlot==EquipmentSlot.StoredSecondary?preview.storedBefore:preview.armorBefore;
        string after=equipmentSelectionSlot==EquipmentSlot.MainHand?preview.mainAfter:equipmentSelectionSlot==EquipmentSlot.OffHand?preview.offAfter:equipmentSelectionSlot==EquipmentSlot.StoredSecondary?preview.storedAfter:preview.armorAfter;
        BindComparedItem(comparisonCurrent,comparisonCurrentIcon,EquipmentGachaRules.Find(GameSaveService.Current,before));
        BindComparedItem(comparisonCandidate,comparisonCandidateIcon,EquipmentGachaRules.Find(GameSaveService.Current,after));
    }
    void BindComparedItem(Text text,ItemIconGraphic icon,EquipmentInstance item)
    {
        text.text=item==null?TeamPreparationView.T("emptySlot"):item.displayName+"\n"+item.RankLabel;
        icon.gameObject.SetActive(item!=null);
        if(item!=null)icon.Configure(new ItemCollectionRow{kind=item.kind==EquipmentKind.Weapon?ItemCollectionKind.Weapon:ItemCollectionKind.Armor,source=item,family=(int)EquipmentTaxonomyRules.Family(item.weapon),armorFamily=(int)EquipmentTaxonomyRules.Family(item.armor)},EquipmentAppearanceView.RankColor(item.rank));
    }
}
