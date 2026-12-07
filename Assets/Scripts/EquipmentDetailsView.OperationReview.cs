using UnityEngine;
using UnityEngine.UI;

public sealed partial class EquipmentDetailsView
{
    void BuildOperationReview(EquipmentOperationQuote quote)
    {
        var rows=OpenDialog(T("operation."+quote.Operation));Line(rows,"ReviewedEquipment",source.displayName,true);
        if(!quote.Allowed)
        {
            Line(rows,"OperationUnavailable",GameText.LocalizeLiteral(quote.Message)).color=LossInk;
            Value(rows,"goldAvailable",GameSaveService.Current.gold.ToString());Value(rows,"materialsAvailable",GameSaveService.Current.nexusMaterials.ToString());return;
        }
        var result=Card(rows,"EquipmentOperationResultPreview",T("knownResult"));
        Value(result,"rankChange",quote.Before.RankLabel+" → "+quote.After.RankLabel);
        Value(result,"improvementChange","+"+quote.Before.enhancementLevel+" → +"+quote.After.enhancementLevel);
        int[] previous=Bonuses(quote.Before),next=Bonuses(quote.After);bool decreases=false;
        for(int i=0;i<4;i++)if(next[i]<previous[i])decreases=true;
        if(decreases)Line(result,"EquipmentBonusLossWarning",T("bonusLossWarning"),true).color=LossInk;
        Line(result,"OperationConsequences",T("consequence."+quote.Operation));
        var costs=Card(rows,"EquipmentOperationCosts",T("costs"));
        CostRow(costs,T("resource"),T("available"),T("consumed"),true);
        CostRow(costs,GameText.LocalizeLiteral("Ouro"),GameSaveService.Current.gold.ToString(),quote.Gold.ToString());
        CostRow(costs,T("materialsCost"),GameSaveService.Current.nexusMaterials.ToString(),quote.Materials.ToString());
        foreach(var catalyst in quote.CatalystCosts)CostRow(costs,catalyst.Name,catalyst.Available.ToString(),catalyst.Consumed.ToString());
        var bonuses=Card(rows,"OperationBonusChanges",T("officialBonuses"));
        ComparisonRow(bonuses,T("attribute"),T("before"),T("after"),T("delta"),true);
        for(int i=0;i<4;i++)ComparisonRow(bonuses,T("stat."+StatKeys[i]),Signed(previous[i]),Signed(next[i]),Signed(next[i]-previous[i]));
        var condition=Card(rows,"EquipmentOperationCondition",T("condition"));
        Value(condition,"durabilityChange",quote.Before.durability+"/"+quote.Before.maxDurability+" → "+quote.After.durability+"/"+quote.After.maxDurability);
        Value(condition,"edge",quote.Before.sharpness+" → "+quote.After.sharpness);Value(condition,"rust",quote.Before.rust+" → "+quote.After.rust);
        if(quote.Before.specialEffectId!=quote.After.specialEffectId||quote.Before.specialEffectPower!=quote.After.specialEffectPower)
            Line(rows,"OperationEffectChange",T("effect")+": "+EquipmentEffectPresentation.Describe(quote.After));
        int revision=dialogRevision;
        string summary=T("costSummary",GameText.Arg("gold",quote.Gold),GameText.Arg("materials",quote.Materials));
        if(quote.Catalysts.Count>0)summary+="\n"+string.Join(" · ",quote.Catalysts);
        DialogAction("EquipmentConfirmOperation",T("confirm"),summary,()=>ConfirmOperation(quote,revision));
    }
    void CostRow(Transform parent,string resource,string available,string consumed,bool heading=false)
    {
        var row=ActionRow(parent,"EquipmentCostRow");
        RosterUiElements.Size(Line(row,"CostResource",resource,heading).transform,-1,-1,1);
        var stock=Line(row,"CostAvailable",available,heading);stock.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(stock.transform,-1,170);
        var cost=Line(row,"CostConsumed",consumed,heading);cost.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(cost.transform,-1,170);if(!heading)cost.color=new Color(1,.85f,.59f);
    }
}
