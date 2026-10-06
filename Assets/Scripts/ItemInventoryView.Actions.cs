using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ItemInventoryView
{
    public void OpenBagConfirmation()
    {
        CloseModal();var rows=Modal("BagCraftConfirmation",T("craftBag"),out modalRoot);
        Paragraph(rows,"BagCost",T("bagRecipe",GameText.Arg("gold",CargoItemRules.LeatherBagGoldCost)));
        Ingredient(rows,RankedMaterialKind.Wood,CargoItemRules.LeatherBagWoodCost);
        Ingredient(rows,RankedMaterialKind.Leather,CargoItemRules.LeatherBagLeatherCost);
        GateButton(rows,"ConfirmBagCraft","confirm",GatedFeature.Cargo,()=>{CloseModal();route("bagCommit");});
    }
    public void OpenActions()
    {
        CloseModal();var rows=Modal("ItemsActionsDialog",T("actions"),out modalRoot);
        GateButton(rows,"OpenCrafting","craft",GatedFeature.Crafting,()=>{CloseModal();route("craft");});
        GateButton(rows,"CraftCargo","craftBag",GatedFeature.Cargo,()=>{CloseModal();route("bag");});
        GateButton(rows,"OpenItemAlchemy","alchemy",GatedFeature.Alchemy,()=>{CloseModal();route("alchemy");});
        LocalButton("OpenPreparationItems",rows,"prepare",()=>{CloseModal();route("prepare");});
        LocalButton("OpenItemBase",rows,"base",()=>{CloseModal();route("base");});
    }
    public void ChooseHero(EquipmentInstance item)
    {
        CloseDrawer();CloseModal();var rows=Modal("ItemHeroPicker",T("chooseHero"),out modalRoot);int count=0;
        var save=GameSaveService.Current;
        if(save.heroes!=null)foreach(var hero in save.heroes)
        {
            if(hero==null||!hero.isAlive||!EquipmentChangePreview.CanEdit(save,hero.instanceId))continue;
            var target=hero;ui.Button("ItemHero_"+hero.instanceId,rows,hero.displayName+" · "+T("team",GameText.Arg("number",HeroRosterProjection.TeamIndex(save,hero.instanceId)+1)),()=>ChooseSlot(target,item));count++;
        }
        if(count==0)Paragraph(rows,"NoItemRecipient",GameText.Get("items70.teamRequired"));
    }
    void ChooseSlot(HeroInstance hero,EquipmentInstance item)
    {
        CloseModal();var rows=Modal("ItemSlotPicker",hero.displayName+" · "+T("chooseSlot"),out modalRoot);
        foreach(EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
        {
            if(item.kind==EquipmentKind.Armor&&slot!=EquipmentSlot.Armor||item.kind==EquipmentKind.Weapon&&slot==EquipmentSlot.Armor)continue;
            var choice=slot;bool valid=EquipmentChangePreview.TryCreate(GameSaveService.Current,hero.instanceId,item.instanceId,slot,out _,out string reason);
            var b=ui.Button("ItemSlot_"+slot,rows,T("slot."+slot)+(valid?"":"\n"+GameText.LocalizeLiteral(reason)),()=>Preview(hero,item,choice,false));
            b.interactable=valid;
        }
    }
    public void Preview(HeroInstance hero,EquipmentInstance item,EquipmentSlot slot,bool remove=false)
    {
        CloseModal();CloseDrawer();
        if(!EquipmentChangePreview.TryCreate(GameSaveService.Current,hero.instanceId,remove?null:item.instanceId,slot,out var preview,out string reason))
        {SetMessage(reason);return;}
        var rows=Modal("ItemComparison",T("comparison"),out modalRoot);
        Paragraph(rows,"ComparisonHero",hero.displayName+" · "+T("slot."+slot),true);
        string oldId=slot==EquipmentSlot.Armor?preview.armorBefore:slot==EquipmentSlot.OffHand?preview.offBefore:
            slot==EquipmentSlot.StoredSecondary?preview.storedBefore:preview.mainBefore;
        var old=EquipmentGachaRules.Find(GameSaveService.Current,oldId);
        Paragraph(rows,"ComparisonItems",T("change",GameText.Arg("old",old?.displayName??T("none")),GameText.Arg("next",remove?T("none"):item.displayName)));
        var comparison=ui.Text("ComparisonDeltas",rows,preview.ComparisonText());comparison.supportRichText=true;
        Paragraph(rows,"ComparisonRange",T("rangeChange",GameText.Arg("before",preview.beforeRange),GameText.Arg("after",preview.afterRange)));
        Paragraph(rows,"ComparisonCaution",T("conditional"));
        if(old!=null)Paragraph(rows,"CurrentPhysicalState",Physical(old));
        if(!remove)Paragraph(rows,"CandidatePhysicalState",Physical(item));
        if(preview.offhandReleased)Paragraph(rows,"OffhandRelease",GameText.Get("items70.offhandReleased"));
        string fingerprint=JsonUtility.ToJson(item)+"|"+JsonUtility.ToJson(old);
        var buttons=ui.Stack("ComparisonActions",rows,true);ui.RowSize(buttons);
        LocalButton("CancelItemComparison",buttons,"cancel",CloseModal);
        LocalButton("ConfirmItemComparison",buttons,"confirm",()=>
        {
            var live=EquipmentGachaRules.Find(GameSaveService.Current,item.instanceId);
            var previous=EquipmentGachaRules.Find(GameSaveService.Current,oldId);
            if(!EquipmentChangePreview.TryCreate(GameSaveService.Current,hero.instanceId,remove?null:item.instanceId,slot,out var fresh,out string error))
            {SetMessage(error);CloseModal();return;}
            if(!preview.SameOutcome(fresh)||fingerprint!=JsonUtility.ToJson(live)+"|"+JsonUtility.ToJson(previous))
            {SetMessage(T("changed"));Preview(hero,live??item,slot,remove);return;}
            CloseModal();if(remove)commitUnequip(hero.instanceId,slot);else commitEquipment(hero.instanceId,item.instanceId,slot);
            RefreshData();
        });
    }
    string Physical(EquipmentInstance item)=>item.displayName+" · "+item.RankLabel+" · "+
        T("durability",GameText.Arg("current",item.durability),GameText.Arg("max",item.maxDurability),GameText.Arg("rust",item.rust),GameText.Arg("edge",item.sharpness))+
        (string.IsNullOrEmpty(item.specialEffectDescription)?"":"\n"+GameText.LocalizeLiteral(item.specialEffectDescription));
}
