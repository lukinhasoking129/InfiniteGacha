using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    // Local references only, on language/context changes. No style polling or world rebuild.
    void RefreshBaseHudLanguage()
    {
        if (baseHud == null) return;
        RefreshHudContextLabels();
        HudCaption(baseHeroCardPanel,"Details","heroDetails");
        HudCaption(baseEditPanel,"Rotate","rotate");
        HudCaption(baseEditPanel,"Confirm","confirm");
        HudCaption(baseEditPanel,"Cancel","cancel");
        if (baseContextPanel != null && baseContextPanel.activeSelf)
            RefreshBaseContext(nexusWorldView.SelectedBuilding);
        if (baseHeroCardPanel != null && baseHeroCardPanel.activeSelf && selectedBaseHero != null)
            baseHeroSummary.text=NexusHudProjection.Resident(GameSaveService.Current,selectedBaseHero,nexusWorldView.ActivityForHero(selectedBaseHero));
        if (constructionCatalogPanel != null)
        {
            constructionCatalogPanel.transform.Find("ContextHeading/Title").GetComponent<Text>().text=NexusBaseHudView.T("catalog");
            if (constructionCatalogPanel.activeSelf)
            {
                float scroll=constructionCatalogScroll.verticalNormalizedPosition;
                RefreshHudCatalog(); constructionCatalogScroll.verticalNormalizedPosition=scroll;
            }
        }
        if (baseEditPanel != null && baseEditPanel.activeSelf)
            baseEditStatus.text=NexusBaseHudView.T(!nexusWorldView.PreviewPinned?"editPlace":nexusWorldView.PreviewValid?"editValid":"editInvalid");
    }
    void RefreshHudContextLabels()
    {
        HudCaption(baseContextPanel,"BuildingDetails","details");
        HudCaption(baseContextPanel,"BuildingMoreActions","moreActions");
        HudCaption(baseContextPanel,"OpenFunction","open");
        HudCaption(hudSecondaryActions,"GroundStyle","ground");
        HudCaption(hudSecondaryActions,"WallStyle","walls");
        // Disabled actions retain their precise existing unlock/restriction reason.
        foreach(var button in new[]{baseContextStaff,baseContextMove,baseContextDemolish,baseContextCollect})
            if(button!=null)button.GetComponentInChildren<Text>().text=GameText.LocalizeLiteral(button.GetComponentInChildren<Text>().text);
        if(baseContextStaff!=null && baseContextStaff.interactable)baseContextStaff.GetComponentInChildren<Text>().text=NexusBaseHudView.T("workers");
        if(baseContextMove!=null && baseContextMove.interactable && nexusWorldView.SelectedBuilding?.type!=NexusBuildingType.TowerGate)
            baseContextMove.GetComponentInChildren<Text>().text=NexusBaseHudView.T("move");
        if(baseContextDemolish!=null && baseContextDemolish.interactable)baseContextDemolish.GetComponentInChildren<Text>().text=NexusBaseHudView.T("demolish");
    }
    static void HudCaption(GameObject panel,string name,string key)
    {
        if(panel==null)return;
        foreach(var button in panel.GetComponentsInChildren<Button>(true))
            if(button.name==name){button.GetComponentInChildren<Text>().text=NexusBaseHudView.T(key);return;}
    }
}
