using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class EquipmentDetailsView
{
    void Fill(EquipmentDetailsSection section,RectTransform rows)
    {
        float scroll=rows.anchoredPosition.y;Clear(rows);
        switch(section)
        {
            case EquipmentDetailsSection.Overview:Overview(rows);break;
            case EquipmentDetailsSection.Attributes:Attributes(rows);break;
            case EquipmentDetailsSection.Comparison:Comparison(rows);break;
            case EquipmentDetailsSection.Condition:Condition(rows);break;
            case EquipmentDetailsSection.Origin:Origin(rows);break;
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(rows);rows.anchoredPosition=new Vector2(0,scroll);
    }
    void Overview(Transform rows)
    {
        var highlights=ui.Stack("EquipmentOverviewHighlights",rows,true);
        var stats=Card(highlights,"EquipmentOverviewStats",T("attributes"));StatTable(stats,false);
        var state=Card(highlights,"EquipmentOverviewCondition",T("condition"));Line(state,"CurrentPhysicalState",projection.Condition,true);DurabilityBar(state,projection.Item);
        if(projection.LegacyCondition)Line(state,"LegacyConditionWarning",T("legacyCondition"));
        if(!prefs.compactOverview)
        {
            var effect=Card(rows,"EquipmentOverviewEffect",T("effect"));if(!string.IsNullOrWhiteSpace(projection.Item.specialEffectName))Line(effect,"EquipmentEffectName",GameText.LocalizeLiteral(projection.Item.specialEffectName),true);Line(effect,"EquipmentEffectSummary",projection.Effect);
        }
        var actions=ActionRow(rows,"EquipmentOverviewActions");
        ui.Button("EquipmentOpenComparison",actions,T("compare"),()=>SelectSection(EquipmentDetailsSection.Comparison),350);
        if(projection.Row.equipped&&!string.IsNullOrEmpty(projection.Row.ownerId))
        {var b=ui.Button("EquipmentBearerDetails",actions,T("viewBearer"),OpenBearer,280);b.interactable=!projection.Row.retained;}
    }
    void Attributes(Transform rows)
    {
        var stats=Card(rows,"EquipmentAttributeTable",T("officialBonuses"));StatTable(stats,prefs.showSecondary);
        var effect=Card(rows,"EquipmentMechanics",T("effect"));
        if(!string.IsNullOrWhiteSpace(projection.Item.specialEffectName))Line(effect,"EquipmentEffectName",GameText.LocalizeLiteral(projection.Item.specialEffectName),true);Line(effect,"EquipmentMechanicalEffect",projection.Effect);
        InlineAction(effect,"EquipmentEffectHelp",T("effectHelp"),()=>{var help=OpenDialog(T("effect"),true);Line(help,"EquipmentEffectContext",T(projection.Item.kind==EquipmentKind.Weapon?"mainEffect":"armorEffect"));});
        if(!string.IsNullOrEmpty(projection.Item.specialEffectDescription))
            InlineAction(effect,"EquipmentHistoricalEffect",T("historicalEffect"),()=>{var content=OpenDialog(T("historicalEffect"),true);Line(content,"HistoricalEffectDescription",GameText.LocalizeLiteral(projection.Item.specialEffectDescription));Line(content,"MechanicalSourceWarning",T("historicalCaution"));},380);
        if(projection.Item.kind==EquipmentKind.Weapon){var grip=Card(rows,"EquipmentHandedness",T("handling"));Line(grip,"EquipmentHandednessText",GameText.LocalizeLiteral(EquipmentGachaRules.HandednessText(projection.Item.weapon)));Line(grip,"EquipmentHandlingContext",T("handlingContext"));}
    }
    void StatTable(Transform rows,bool detail)
    {
        if(detail)
        {
            var labels=ActionRow(rows,"EquipmentStatColumns");RosterUiElements.Size(Line(labels,"Attribute",T("attribute")).transform,-1,-1,1);
            foreach(string key in new[]{"stored","effective"}){var label=Line(labels,key,T(key));label.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(label.transform,-1,180);}
        }
        string[] keys=StatKeys;RectTransform pair=null;
        for(int i=0;i<4;i++)
        {
            if(!detail&&i%2==0)pair=ui.Stack("EquipmentStatPair"+i,rows,true);
            var line=ActionRow(detail?rows:pair,"EquipmentAttribute"+keys[i]);if(!detail)RosterUiElements.Size(line,-1,0,1).minWidth=0;
            var label=Line(line,"AttributeLabel",T("stat."+keys[i]));RosterUiElements.Size(label.transform,-1,-1,1);
            if(detail){var stored=Line(line,"StoredBonus",Signed(projection.Stored[i]));stored.alignment=TextAnchor.MiddleRight;RosterUiElements.Size(stored.transform,-1,180);}
            var value=Line(line,"OfficialBonus",Signed(projection.Effective[i]),true);value.color=projection.Effective[i]>0?GainInk:QuietInk;value.alignment=TextAnchor.MiddleRight;
            RosterUiElements.Size(value.transform,-1,detail?180:75);
        }
        InlineAction(rows,"EquipmentAttributeHelp",T("attributeHelp"),()=>{var content=OpenDialog(T("attributeHelp"),true);Line(content,"EquipmentBonusMeaning",T("bonusMeaning"));foreach(string key in keys){Line(content,"Meaning"+key,T("stat."+key),true);Line(content,"MeaningText"+key,T("help."+key));}},260);
    }
    static string Signed(int value)=>value>0?"+"+value:value.ToString();
    void Condition(Transform rows)
    {
        var item=projection.Item;var state=Card(rows,"EquipmentPhysicalCondition",T("condition"));
        Line(state,"PhysicalCondition",projection.Condition,true);
        Value(state,"durability",item.durability+" / "+item.maxDurability);
        DurabilityBar(state,item);
        if(item.kind==EquipmentKind.Weapon)Value(state,"edge",item.sharpness+" / 100");
        Value(state,"rust",item.rust+" / 100");
        InlineAction(state,"EquipmentConditionHelp",T("conditionHelp"),()=>{var help=OpenDialog(T("condition"),true);Line(help,"EdgeScope",T("edgeScope"));Line(help,"ConditionScope",T("conditionScope"));});
        if(projection.LegacyCondition)Line(state,"LegacyState",T("legacyCondition"));
        var work=Card(rows,"EquipmentExistingOperations",T("work"));
        var actions=ActionRow(work,"EquipmentWorkActions");
        foreach(EquipmentOperation op in Enum.GetValues(typeof(EquipmentOperation)))
        {var selected=op;var button=ui.Button(op==EquipmentOperation.Improve?"ImproveEquipment":op==EquipmentOperation.Maintain?"MaintainEquipment":"RankUpEquipment",actions,T("action."+op),()=>ReviewOperation(selected),270);button.interactable=!projection.ReadOnly&&GameSaveService.Current.activeMission==null;}
        if(projection.ReadOnly||GameSaveService.Current.activeMission!=null)Line(work,"WorkPermission",T(projection.ReadOnly?"readOnly":"missionLock"));
    }
    void Origin(Transform rows)
    {
        var item=projection.Item;var card=Card(rows,"EquipmentRecord",T("section.Origin"));
        Value(card,"origin",TextOrEmpty(item.origin));Value(card,"material",TextOrEmpty(item.material));
        InlineAction(card,"EquipmentExpandDescription",T(prefs.expandedOrigin?"collapse":"expand"),()=>{prefs.expandedOrigin=!prefs.expandedOrigin;prefs.Save();Fill(EquipmentDetailsSection.Origin,pages[EquipmentDetailsSection.Origin].content);});
        if(prefs.expandedOrigin){Line(card,"DescriptionHeading",T("description"),true);Line(card,"EquipmentDescription",TextOrEmpty(item.description));}
        if(prefs.showSecondary){Line(card,"AppearanceHeading",T("appearance"),true);Line(card,"EquipmentAppearanceDescription",TextOrEmpty(item.appearance));Value(card,"historicalCondition",TextOrEmpty(item.condition));Line(card,"HistoricalConditionScope",T("historicalConditionScope"));}
    }
    static string TextOrEmpty(string value)=>string.IsNullOrWhiteSpace(value)?T("noRecord"):GameText.LocalizeLiteral(value);
    void DurabilityBar(Transform rows,EquipmentInstance item)
    {
        var bar=RosterUiElements.Rect("EquipmentDurabilityBar",rows);RosterUiElements.Size(bar,8);ui.Plate(bar,new Color(.12f,.16f,.22f));
        var fill=RosterUiElements.Rect("EquipmentDurabilityFill",bar);fill.anchorMin=Vector2.zero;fill.anchorMax=new Vector2(Mathf.Clamp01((float)item.durability/Mathf.Max(1,item.maxDurability)),1);fill.offsetMin=fill.offsetMax=Vector2.zero;
        ui.Plate(fill,item.durability<=0?LossInk:GainInk);
    }
    void OpenBearer()
    {
        var hero=GameSaveService.Current.heroes?.Find(h=>h!=null&&h.isAlive&&h.instanceId==projection.Row.ownerId);
        if(hero!=null)HeroPreviewPanel.Instance?.ShowReadOnly(hero);
    }
}
