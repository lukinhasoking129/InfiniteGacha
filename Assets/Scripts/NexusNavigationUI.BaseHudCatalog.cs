using UnityEngine;
using UnityEngine.UI;

public sealed partial class NexusNavigationUI
{
    void RefreshHudCatalog()
    {
        ClearRows(constructionCatalogRows);
        var save=GameSaveService.Current;
        foreach(var definition in NexusBuildingCatalog.All)
        {
            if(definition.buildCost<=0 || definition.catalogHidden)continue;
            var captured=definition;
            var row=hudUi.Stack("Build_"+definition.id,constructionCatalogRows,false,10);hudUi.Plate(row);
            hudUi.Text("Name",row,GameText.LocalizeLiteral(definition.name),hudUi.FontSize,true);
            hudUi.Text("Function",row,GameText.LocalizeLiteral(definition.function),hudUi.FontSize-2);
            hudUi.Text("Cost",row,NexusBaseHudView.T("buildCost",GameText.Arg("materials",definition.buildCost),GameText.Arg("gems",definition.buildGemCost)),hudUi.FontSize-2);
            bool available=NexusBaseRules.CanStartBuild(save,definition.id,out var reason);
            if(!available)hudUi.Text("UnlockCondition",row,GameText.LocalizeLiteral(reason));
            var button=hudUi.Button("Choose",row,NexusBaseHudView.T("build"),()=>BeginCatalogPlacement(captured.id));button.interactable=available;
        }
        Canvas.ForceUpdateCanvases();LayoutRebuilder.ForceRebuildLayoutImmediate(constructionCatalogRows);
    }
}
