using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    void RefreshFeatureLocks(NexusBuildingState building,bool canEdit,bool equipmentPart,bool magicPart,
        bool equipmentReady,bool magicReady,string equipmentReason,string magicReason)
    {
        var save=GameSaveService.Current;
        int maxLevel=NexusBuildingCatalog.Get(building)?.maxLevel ?? NexusBaseRules.MaxBuildingLevel;
        if(building.type!=NexusBuildingType.NexusCore && building.level<maxLevel && building.level>=SettlementRules.MaximumInstallationLevel(save))
            FeatureAvailabilityUI.Apply(baseContextUpgrade,"MELHORAR",new FeatureAvailability(false,baseContextUpgrade.GetComponentInChildren<Text>().text));
        FeatureAvailabilityUI.Apply(baseContextStaff,"EQUIPE DE TRABALHO",FeatureAvailabilityRules.For(save,GatedFeature.Staffing,building),canEdit);
        FeatureAvailabilityUI.Apply(baseContextMove,baseContextMove.GetComponentInChildren<Text>().text,FeatureAvailabilityRules.For(save,GatedFeature.Customizer),canEdit);
        if(equipmentPart)
            FeatureAvailabilityUI.Apply(baseContextCollect,"FUNDIR OFICINA",new FeatureAvailability(equipmentReady,GameText.LocalizeLiteral(equipmentReason)));
        else if(magicPart)
            FeatureAvailabilityUI.Apply(baseContextCollect,"FUNDIR SALÃO MÁGICO",new FeatureAvailability(magicReady,GameText.LocalizeLiteral(magicReason)));
        else FeatureAvailabilityUI.Apply(baseContextCollect,baseContextCollect.GetComponentInChildren<Text>().text,new FeatureAvailability(true),baseContextCollect.interactable);
    }
}
