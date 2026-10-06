using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    RectTransform drawerRows;
    void ClearSummary(Transform rows){foreach(Transform child in rows){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
    void RefreshSummary()
    {
        ClearSummary(summaryRows);
        if(selected==null){summary.gameObject.SetActive(false);CloseDrawer();return;}
        Summary(summaryRows,selected);
        if(drawerRows!=null)
        {
            drawerRoot.GetComponentInChildren<Text>().text=selected.name;
            float offset=drawerRows.anchoredPosition.y;var scroller=drawerRows.GetComponentInParent<ScrollRect>();
            ClearSummary(drawerRows);Summary(drawerRows,selected);Canvas.ForceUpdateCanvases();
            drawerRows.anchoredPosition=new Vector2(0,Mathf.Clamp(offset,0,Mathf.Max(0,drawerRows.rect.height-scroller.viewport.rect.height)));
        }
        RosterUiElements.Size(summary,-1,Mathf.Clamp(layout.rect.width*.28f,300,400));
    }
    void OpenDrawer()
    {
        if(selected==null)return;
        if(!ItemCollectionLayout.Drawer(layout.rect.width,ui.FontSize,GameInput.TouchMode)&&!Current.hideSummary)
        {summary.gameObject.SetActive(true);drawer=false;geometry=true;return;}
        CloseDrawer();drawerRows=Modal("ItemSummaryDrawer",selected.name,out drawerRoot,true);Summary(drawerRows,selected);
    }
    void Paragraph(Transform parent,string name,string text,bool heading=false)
    {var label=ui.Text(name,parent,text,heading?ui.FontSize+2:ui.FontSize,heading);var e=RosterUiElements.Size(label.transform);e.minHeight=ui.FontSize*1.6f;}
    void Summary(Transform rows,ItemCollectionRow row)
    {
        Paragraph(rows,"SelectedName",row.name,true);
        var icon=RosterUiElements.Rect("SelectedItemIcon",rows);RosterUiElements.Size(icon,140);icon.gameObject.AddComponent<ItemIconGraphic>().Configure(row,row.rank<0?ui.Accent:EquipmentAppearanceView.RankColor((EquipmentRank)row.rank));
        Paragraph(rows,"SelectedIdentity",T("category."+row.kind)+(row.rank<0?"":" · "+row.rankLabel)+(row.enhancement>0?" +"+row.enhancement:""));
        if(row.kind==ItemCollectionKind.Material){MaterialSummary(rows,row);return;}
        Paragraph(rows,"SelectedLocation",Location(row));
        if(row.team>=0)Paragraph(rows,"SelectedTeam",T("team",GameText.Arg("number",row.team+1))+" · "+GameSaveService.Current.partyPresets[row.team].name);
        if(row.kind==ItemCollectionKind.Consumable)
        {
            var potion=(PotionInstance)row.source;
            Paragraph(rows,"PotionStock",T("potionStock",GameText.Arg("total",row.quantity),GameText.Arg("free",row.availableQuantity)));
            if(row.carriers!=null)foreach(var carrier in row.carriers)
                Paragraph(rows,"PotionCarrier",T("carrier",GameText.Arg("hero",carrier.name),GameText.Arg("count",carrier.quantity),GameText.Arg("team",carrier.team<0?T("noTeam"):T("team",GameText.Arg("number",carrier.team+1)))));
            Paragraph(rows,"PotionState",T("potion",GameText.Arg("effect",GameText.LocalizeLiteral(MagicFacilityRules.PotionName(potion.type))),GameText.Arg("power",potion.potency),GameText.Arg("duration",potion.durationSeconds)));
            if(row.retained)GateButton(rows,"RecoverMemorialPotion","memorial",GatedFeature.Memorial,()=>route("memorial"));
            else LocalButton("PrepareConsumables",rows,"prepare",()=>route("prepare"));return;
        }
        if(row.kind==ItemCollectionKind.Cargo)
        {
            var cargo=(CargoItemInstance)row.source;
            Paragraph(rows,"CargoCapacity",T("cargo",GameText.Arg("small",cargo.smallConsumableCapacity),GameText.Arg("medium",cargo.mediumConsumableCapacity),GameText.Arg("general",cargo.generalItemCapacity),GameText.Arg("protection",cargo.protectionPercent)));
            if(row.retained)GateButton(rows,"RecoverMemorialCargo","memorial",GatedFeature.Memorial,()=>route("memorial"));
            else LocalButton("PrepareCargo",rows,"prepare",()=>route("prepare"));return;
        }
        var item=(EquipmentInstance)row.source;
        string family=item.kind==EquipmentKind.Weapon?GameText.Get("items88.weapon."+(WeaponFamily)row.family):GameText.Get("items88.armor."+(ArmorFamily)row.armorFamily);
        Paragraph(rows,"SelectedFamily",family+" · "+GameText.LocalizeLiteral(item.kind==EquipmentKind.Weapon?EquipmentTaxonomyRules.WeaponName(item.weapon):EquipmentTaxonomyRules.ArmorName(item.armor)));
        Paragraph(rows,"SelectedBonuses",T("bonuses",GameText.Arg("strength",Signed(item.strengthBonus)),GameText.Arg("intelligence",Signed(item.intelligenceBonus)),GameText.Arg("resistance",Signed(item.resistanceBonus)),GameText.Arg("agility",Signed(item.agilityBonus))));
        Paragraph(rows,"SelectedCondition",T("durability",GameText.Arg("current",item.durability),GameText.Arg("max",item.maxDurability),GameText.Arg("rust",item.rust),GameText.Arg("edge",item.sharpness)));
        if(!string.IsNullOrEmpty(item.specialEffectId))
        {Paragraph(rows,"EffectName",GameText.LocalizeLiteral(item.specialEffectName),true);Paragraph(rows,"EffectCondition",GameText.LocalizeLiteral(item.specialEffectDescription));}
        LocalButton("ItemFullDetails",rows,"details",()=>{CloseDrawer();details(item);});
        if(row.retained){GateButton(rows,"RecoverMemorial","memorial",GatedFeature.Memorial,()=>route("memorial"));return;}
        LocalButton("CompareItem",rows,"compare",()=>ChooseHero(item));
        if(!string.IsNullOrEmpty(row.ownerId))
        {
            var hero=GameSaveService.Current.heroes.Find(h=>h!=null&&h.instanceId==row.ownerId);
            if(hero!=null&&hero.isAlive)LocalButton("ItemOwnerDetails",rows,"hero",()=>{CloseDrawer();heroDetails(hero);});
            if(row.equipped&&hero!=null&&System.Enum.TryParse<EquipmentSlot>(row.slotLabel,out var slot))
                LocalButton("UnequipInventoryItem",rows,"unequip",()=>Preview(hero,item,slot,true));
        }
        GateButton(rows,"ItemMaintenance","maintain",GatedFeature.Reinforcement,()=>{CloseDrawer();details(item);});
        GateButton(rows,"ItemImprove","improve",GatedFeature.Reinforcement,()=>{CloseDrawer();details(item);});
    }
    static string Signed(int value)=>value>0?"+"+value:value.ToString();
    void GateButton(Transform rows,string id,string key,GatedFeature feature,UnityEngine.Events.UnityAction action)
    {
        var gate=FeatureAvailabilityRules.For(GameSaveService.Current,feature);
        var b=ui.Button(id,rows,gate.Caption(T(key)),action);b.interactable=gate.available&&GameSaveService.Current.activeMission==null;
    }
    void MaterialSummary(Transform rows,ItemCollectionRow row)
    {
        var stock=(MaterialStockEntry)row.source;
        Paragraph(rows,"MaterialQuantity",T("stock",GameText.Arg("count",row.quantity)));
        if(System.Enum.TryParse<RankedMaterialKind>(stock.id,out var kind))Paragraph(rows,"MaterialDescription",T("material."+kind));
        Paragraph(rows,"MaterialSpecificUse",GameText.Get(stock.recipeKey));
        foreach(var use in MaterialInventoryProjection.Uses)if((stock.uses&use)!=0)Paragraph(rows,"MaterialUse",GameText.Get("items70.use."+use));
        LocalButton("MaterialRecipes",rows,"recipes",()=>OpenMaterialUses(stock));
        if(stock.uses==MaterialUse.Future)Paragraph(rows,"FutureMaterial",T("future"));
    }
}
