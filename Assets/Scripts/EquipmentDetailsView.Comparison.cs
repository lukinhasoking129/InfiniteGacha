using UnityEngine;
using UnityEngine.UI;

public sealed partial class EquipmentDetailsView
{
    void ComparisonTable(Transform rows,EquipmentChangePreview preview,EquipmentInstance current,EquipmentInstance candidate)
    {
        var own=Card(rows,"EquipmentItemComparison",T("itemTotals"));
        ComparisonRow(own,T("attribute"),T("currentShort"),T("candidateShort"),"",true);
        // These are item bonuses, not additional hero deltas. Grip and stored
        // positions are resolved independently by the official preview below.
        int[] left=Bonuses(current),right=Bonuses(candidate);
        for(int i=0;i<4;i++)ComparisonRow(own,T("stat."+StatKeys[i]),Signed(left[i]),Signed(right[i]),"");
        var hero=Card(rows,"EquipmentHeroComparison",T("heroTotals"));
        ComparisonRow(hero,T("attribute"),T("before"),T("after"),T("delta"),true);
        int[] before={preview.before.strength,preview.before.intelligence,preview.before.resistance,preview.before.agility};
        int[] after={preview.after.strength,preview.after.intelligence,preview.after.resistance,preview.after.agility};
        string[] keys={"strength","intelligence","resistance","agility"};
        for(int i=0;i<4;i++)ComparisonRow(hero,T("stat."+keys[i]),before[i].ToString(),after[i].ToString(),Signed(after[i]-before[i]));
    }
    static int[] Bonuses(EquipmentInstance item)
    {
        if(item==null)return new int[4];
        var copy=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));
        return new[]{EquipmentGachaRules.StrengthBonus(copy),EquipmentGachaRules.IntelligenceBonus(copy),EquipmentGachaRules.ResistanceBonus(copy),EquipmentGachaRules.AgilityBonus(copy)};
    }
    void ComparisonRow(Transform rows,string label,string before,string after,string delta,bool heading=false)
    {
        var row=ActionRow(rows,"EquipmentComparisonRow");
        RosterUiElements.Size(Line(row,"Attribute",label,heading).transform,-1,-1,1);
        var a=Line(row,"Before",before,heading);a.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(a.transform,-1,180);
        var b=Line(row,"After",after,heading);b.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(b.transform,-1,180);
        var change=Line(row,"Delta",delta,true);change.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(change.transform,-1,180);
        if(!heading)change.color=delta.StartsWith("-")?LossInk:delta.StartsWith("+")?GainInk:QuietInk;
    }
    void ComparisonIdentity(Transform parent,string name,string heading,EquipmentInstance item)
    {
        var card=Card(parent,name,heading);
        if(item==null){Line(card,"ItemName",T("none"),true);return;}
        var projection=new EquipmentDetailsProjection(GameSaveService.Current,item,true);
        var row=ui.Stack("ItemIdentityRow",card,true);
        var image=RosterUiElements.Rect("ItemIllustration",row);RosterUiElements.Size(image,100,100);
        var icon=image.gameObject.AddComponent<ItemIconGraphic>();icon.raycastTarget=false;icon.Configure(projection.Row,EquipmentAppearanceView.RankColor(item.rank));
        if(item.kind==EquipmentKind.Weapon&&EquipmentDistinctIcon.Supports(item.weapon))
        {icon.enabled=false;var layer=RosterUiElements.Rect("TypeIllustration",image);RosterUiElements.Stretch(layer);var typeIcon=layer.gameObject.AddComponent<EquipmentDistinctIcon>();typeIcon.raycastTarget=false;typeIcon.Configure(item.weapon);}
        var text=ui.Stack("ItemIdentityText",row);Line(text,"ItemName",GameText.LocalizeLiteral(item.displayName),true);Line(text,"ItemType",projection.Type);
        Line(card,"ItemRank",T("rank",GameText.Arg("value",item.RankLabel))+" · "+T("improvement",GameText.Arg("value",item.enhancementLevel)));
    }
}
