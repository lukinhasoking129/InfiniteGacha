using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    RectTransform drawerRows,drawerActions;
    void ClearSummary(Transform rows){foreach(Transform child in rows){child.gameObject.SetActive(false);Destroy(child.gameObject);}}
    void RefreshSummary()
    {
        ClearSummary(summaryRows);
        ClearSummary(summaryActions);
        if(selected==null){summary.gameObject.SetActive(false);CloseDrawer();return;}
        Summary(summaryRows,selected);
        SummaryButtons(summaryActions,selected);
        if(drawerRows!=null)
        {
            drawerRoot.GetComponentInChildren<Text>().text=T("summary");
            float offset=drawerRows.anchoredPosition.y;var scroller=drawerRows.GetComponentInParent<ScrollRect>();
            ClearSummary(drawerRows);ClearSummary(drawerActions);Summary(drawerRows,selected);SummaryButtons(drawerActions,selected);Canvas.ForceUpdateCanvases();
            drawerRows.anchoredPosition=new Vector2(0,Mathf.Clamp(offset,0,Mathf.Max(0,drawerRows.rect.height-scroller.viewport.rect.height)));
        }
        RosterUiElements.Size(summary,-1,ItemCollectionLayout.SummaryWidth(layout.rect.width));
    }
    void OpenDrawer()
    {
        if(selected==null)return;
        if(!ItemCollectionLayout.Drawer(layout.rect.width,ui.FontSize,GameInput.TouchMode)&&!Current.hideSummary)
        {summary.gameObject.SetActive(true);drawer=false;geometry=true;return;}
        CloseDrawer();drawerRows=Modal("ItemSummaryDrawer",T("summary"),out drawerRoot,true);Summary(drawerRows,selected);
        drawerActions=ui.Stack("DrawerItemActions",drawerRows.GetComponentInParent<ScrollRect>().transform.parent,true);ui.RowSize(drawerActions);
        SummaryButtons(drawerActions,selected);
    }
    void Paragraph(Transform parent,string name,string text,bool heading=false)
    {var label=ui.Text(name,parent,text,heading?ui.FontSize+2:ui.FontSize,heading);var e=RosterUiElements.Size(label.transform);e.minHeight=ui.FontSize*1.6f;}
    void Summary(Transform rows,ItemCollectionRow row)
    {
        Paragraph(rows,"SelectedName",row.name,true);
        var icon=RosterUiElements.Rect("SelectedItemIcon",rows);RosterUiElements.Size(icon,110);icon.gameObject.AddComponent<ItemIconGraphic>().Configure(row,row.rank<0?ui.Accent:EquipmentAppearanceView.RankColor((EquipmentRank)row.rank));
        var illustration=ui.Text("ItemIllustrationNote",rows,T("illustration"),ui.FontSize-4);illustration.color=new Color(.56f,.65f,.74f);
        Paragraph(rows,"SelectedIdentity",T("category."+row.kind)+(row.rank<0?"":" · "+row.rankLabel)+(row.enhancement>0?" +"+row.enhancement:""));
        if(row.kind==ItemCollectionKind.Material){MaterialSummary(rows,row);return;}
        Paragraph(rows,"SelectedLocation",Location(row));
        if(row.team>=0)Paragraph(rows,"SelectedTeam",TeamLabel(row.team));
        if(row.kind==ItemCollectionKind.Consumable)
        {
            var potion=(PotionInstance)row.source;
            Paragraph(rows,"PotionStock",T("potionStock",GameText.Arg("total",row.quantity),GameText.Arg("free",row.availableQuantity)));
            if(row.carriers!=null)foreach(var carrier in row.carriers)
                Paragraph(rows,"PotionCarrier",T("carrier",GameText.Arg("hero",carrier.name),GameText.Arg("count",carrier.quantity),GameText.Arg("team",carrier.team<0?T("noTeam"):T("team",GameText.Arg("number",carrier.team+1)))));
            Paragraph(rows,"PotionState",T("potion",GameText.Arg("effect",GameText.LocalizeLiteral(MagicFacilityRules.PotionName(potion.type))),GameText.Arg("power",potion.potency),GameText.Arg("duration",potion.durationSeconds)));
            return;
        }
        if(row.kind==ItemCollectionKind.Cargo)
        {
            var cargo=(CargoItemInstance)row.source;
            Paragraph(rows,"CargoCapacity",T("cargo",GameText.Arg("small",cargo.smallConsumableCapacity),GameText.Arg("medium",cargo.mediumConsumableCapacity),GameText.Arg("general",cargo.generalItemCapacity),GameText.Arg("protection",cargo.protectionPercent)));
            return;
        }
        var item=(EquipmentInstance)row.source;
        string family=item.kind==EquipmentKind.Weapon?GameText.Get("items88.weapon."+(WeaponFamily)row.family):GameText.Get("items88.armor."+(ArmorFamily)row.armorFamily);
        Paragraph(rows,"SelectedFamily",family+" · "+GameText.LocalizeLiteral(item.kind==EquipmentKind.Weapon?EquipmentTaxonomyRules.WeaponName(item.weapon):EquipmentTaxonomyRules.ArmorName(item.armor)));
        AttributeTiles(rows,item);
        Paragraph(rows,"ConditionHeading",T("condition"),true);
        Paragraph(rows,"SelectedCondition",T("durabilityShort",GameText.Arg("current",item.durability),GameText.Arg("max",item.maxDurability)));
        if(item.rust>0)Paragraph(rows,"Rust",T("rust",GameText.Arg("value",item.rust)));
        if(item.kind==EquipmentKind.Weapon)Paragraph(rows,"Edge",T("edge",GameText.Arg("value",item.sharpness)));
        if(!string.IsNullOrEmpty(item.specialEffectId))
        {Paragraph(rows,"EffectName",GameText.LocalizeLiteral(item.specialEffectName),true);LocalButton("ItemEffectMore",rows,"effectMore",()=>{CloseModal();var more=Modal("ItemEffectDialog",GameText.LocalizeLiteral(item.specialEffectName),out modalRoot);Paragraph(more,"EffectCondition",GameText.LocalizeLiteral(item.specialEffectDescription));});}
        if(!row.retained)LocalButton("ItemContextActions",rows,"actions",()=>OpenItemActions(row));
    }
    void SummaryButtons(Transform rows,ItemCollectionRow row)
    {
        if(row.kind==ItemCollectionKind.Material){LocalButton("MaterialRecipes",rows,"recipes",()=>OpenMaterialUses((MaterialStockEntry)row.source));return;}
        if(row.retained){GateButton(rows,"RecoverMemorial","memorial",GatedFeature.Memorial,()=>route("memorial"));return;}
        if(row.kind==ItemCollectionKind.Cargo||row.kind==ItemCollectionKind.Consumable){LocalButton("PrepareConsumables",rows,"prepare",()=>route("prepare"));return;}
        var item=(EquipmentInstance)row.source;
        LocalButton("ItemFullDetails",rows,"details",()=>{CloseDrawer();details(item);});
        LocalButton("CompareItem",rows,"compare",()=>ChooseHero(item));
    }
    void OpenItemActions(ItemCollectionRow row)
    {
        CloseModal();var rows=Modal("SelectedItemOptions",row.name,out modalRoot);var item=(EquipmentInstance)row.source;
        if(!string.IsNullOrEmpty(row.ownerId))
        {
            var hero=GameSaveService.Current.heroes.Find(h=>h!=null&&h.instanceId==row.ownerId);
            if(hero!=null&&hero.isAlive)LocalButton("ItemOwnerDetails",rows,"hero",()=>{CloseModal();CloseDrawer();heroDetails(hero);});
            if(row.equipped&&hero!=null&&System.Enum.TryParse<EquipmentSlot>(row.slotLabel,out var slot))
                LocalButton("UnequipInventoryItem",rows,"unequip",()=>Preview(hero,item,slot,true));
        }
        GateButton(rows,"ItemMaintenance","maintain",GatedFeature.Reinforcement,()=>{CloseModal();CloseDrawer();details(item);});
        GateButton(rows,"ItemImprove","improve",GatedFeature.Reinforcement,()=>{CloseModal();CloseDrawer();details(item);});
    }
    string TeamLabel(int index)
    {
        string label=T("team",GameText.Arg("number",index+1));var presets=GameSaveService.Current.partyPresets;
        string name=presets!=null&&index<presets.Count?presets[index].name:"";
        return string.IsNullOrWhiteSpace(name)||HeroRosterLayout.IsDefaultTeamName(name,index+1)?label:label+" · "+name;
    }
    void AttributeTiles(Transform rows,EquipmentInstance item)
    {
        var values=new[]{item.strengthBonus,item.intelligenceBonus,item.resistanceBonus,item.agilityBonus};var keys=new[]{"strength","intelligence","resistance","agility"};
        RectTransform line=null;int n=0;
        for(int i=0;i<values.Length;i++)
        {
            if(values[i]==0)continue;if(n++%2==0)line=ui.Stack("SelectedAttributeRow",rows,true);
            var tile=ui.Stack("Attribute_"+keys[i],line,false,8);ui.Plate(tile,new Color(.075f,.10f,.15f));RosterUiElements.Size(tile,-1,0,1);
            var key=ui.Text("AttributeLabel",tile,T("attr."+keys[i]),ui.FontSize-3);key.color=new Color(.65f,.74f,.82f);
            var value=ui.Text("AttributeValue",tile,Signed(values[i]),ui.FontSize+3,true);value.color=values[i]>0?new Color(.73f,.90f,.78f):new Color(1,.67f,.60f);
        }
        if(n==0)Paragraph(rows,"NoStatBonus",T("noStatBonus"));
    }
    static string Signed(int value)=>value>0?"+"+value:value.ToString();
    void GateButton(Transform rows,string id,string key,GatedFeature feature,UnityEngine.Events.UnityAction action)
    {
        var gate=FeatureAvailabilityRules.For(GameSaveService.Current,feature);
        var b=ui.Button(id,rows,T(key),action);
        FeatureAvailabilityUI.Apply(b,T(key),gate,GameSaveService.Current.activeMission==null);
        b.GetComponentInChildren<Text>().resizeTextForBestFit=false;
        if(!gate.available)RosterUiElements.Size(b.transform,Mathf.Max(ui.Target,ui.FontSize*3+16));
    }
    void MaterialSummary(Transform rows,ItemCollectionRow row)
    {
        var stock=(MaterialStockEntry)row.source;
        Paragraph(rows,"MaterialQuantity",T("stock",GameText.Arg("count",row.quantity)));
        if(System.Enum.TryParse<RankedMaterialKind>(stock.id,out var kind))Paragraph(rows,"MaterialDescription",T("material."+kind));
        Paragraph(rows,"MaterialSpecificUse",GameText.Get(stock.recipeKey));
        foreach(var use in MaterialInventoryProjection.Uses)if((stock.uses&use)!=0)Paragraph(rows,"MaterialUse",GameText.Get("items70.use."+use));
        if(stock.uses==MaterialUse.Future)Paragraph(rows,"FutureMaterial",T("future"));
    }
}
