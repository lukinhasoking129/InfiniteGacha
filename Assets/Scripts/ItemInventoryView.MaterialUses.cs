using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class ItemInventoryView
{
    public void OpenMaterialUses(MaterialStockEntry stock)
    {
        CloseModal();var rows=Modal("MaterialUsesDialog",stock.name+" · "+T("recipes"),out modalRoot);
        Paragraph(rows,"StockDescription",GameText.Get(stock.recipeKey));
        if(stock.uses==MaterialUse.Future){Paragraph(rows,"NoMaterialConsumption",T("future"));return;}
        var save=GameSaveService.Current;
        if(Enum.TryParse<RankedMaterialKind>(stock.id,out var kind))
        {
            Paragraph(rows,"MaterialDescription",T("material."+kind));
            if(kind==RankedMaterialKind.Wood||kind==RankedMaterialKind.Leather)
            {
                Paragraph(rows,"BagRecipe",T("bagRecipe",GameText.Arg("gold",CargoItemRules.LeatherBagGoldCost)));
                Ingredient(rows,RankedMaterialKind.Wood,CargoItemRules.LeatherBagWoodCost);
                Ingredient(rows,RankedMaterialKind.Leather,CargoItemRules.LeatherBagLeatherCost);
                GateButton(rows,"BagRecipeRoute","craftBag",GatedFeature.Cargo,()=>{CloseModal();route("bagRecipe");});
            }
            if(kind==RankedMaterialKind.LowWindAttributeStone||kind==RankedMaterialKind.LowFireAttributeStone||kind==RankedMaterialKind.LowWaterAttributeStone)
            {
                Paragraph(rows,"LowStoneRecipe",T("lowRecipe"));
                Ingredient(rows,RankedMaterialKind.LowWindAttributeStone,1);Ingredient(rows,RankedMaterialKind.LowFireAttributeStone,1);Ingredient(rows,RankedMaterialKind.LowWaterAttributeStone,1);
                GateButton(rows,"AdvancementRecipeRoute","advancement",GatedFeature.Advancement,()=>{CloseModal();route("advancement");});
            }
            if(kind==RankedMaterialKind.AdvancementStoneLow||kind==RankedMaterialKind.SpiritStoneBasic)
            {
                Paragraph(rows,"IntermediateRecipe",T("intermediateRecipe"));
                Ingredient(rows,RankedMaterialKind.AdvancementStoneLow,1);Ingredient(rows,RankedMaterialKind.SpiritStoneBasic,1);
                GateButton(rows,"EvolutionRecipeRoute","advancement",GatedFeature.Advancement,()=>{CloseModal();route("advancement");});
            }
            if((stock.uses&MaterialUse.Equipment)!=0)
            {Paragraph(rows,"ConfigurableEquipmentRecipe",T("configurableEquipment"));GateButton(rows,"MaterialCraftRoute","craft",GatedFeature.Crafting,()=>{CloseModal();route("craft");});}
            if((stock.uses&MaterialUse.Alchemy)!=0)
            {Paragraph(rows,"ConfigurableAlchemyRecipe",T("configurableAlchemy"));GateButton(rows,"MaterialAlchemyRoute","alchemy",GatedFeature.Alchemy,()=>{CloseModal();route("alchemy");});}
            var origins=new HashSet<string>(StringComparer.Ordinal);
            if(save.rankedMaterials!=null)foreach(var item in save.rankedMaterials)
                if(item!=null&&item.kind==kind&&!string.IsNullOrWhiteSpace(item.origin))origins.Add(GameText.LocalizeLiteral(item.origin));
            if(origins.Count>0)Paragraph(rows,"RecordedOrigins",T("origins",GameText.Arg("value",string.Join(" · ",origins))));
        }
        else {Paragraph(rows,"ResourceUses",GameText.Get(stock.recipeKey));LocalButton("ResourceBaseRoute",rows,"base",()=>{CloseModal();route("base");});}
        Paragraph(rows,"NoAutomaticMaterialUse",T("readOnlyRecipes"));
    }
    void Ingredient(Transform rows,RankedMaterialKind kind,int required)
    {
        int have=RankedMaterialRules.Count(GameSaveService.Current,kind,RankedMaterialRules.FixedRank(kind));
        Paragraph(rows,"Ingredient_"+kind,T("ingredient",GameText.Arg("name",GameText.LocalizeLiteral(RankedMaterialRules.DisplayName(kind))),
            GameText.Arg("have",have),GameText.Arg("need",required),GameText.Arg("missing",Math.Max(0,required-have))));
    }
}
