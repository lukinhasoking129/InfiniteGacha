using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed partial class EquipmentDetailsView
{
    int reviewFrame;
    int dialogRevision;
    public void ReviewOperation(EquipmentOperation operation)
    {
        projection=new EquipmentDetailsProjection(GameSaveService.Current,source,context.readOnly);
        if(projection.ReadOnly)return;
        var q=EquipmentOperationQuote.Create(GameSaveService.Current,source.instanceId,operation);
        reviewFrame=Time.frameCount;
        BuildOperationReview(q);
    }
    void ConfirmOperation(EquipmentOperationQuote q,int revision)
    {
        if(dialog==null||revision!=dialogRevision||projection.ReadOnly||GameSaveService.WriteProtected||Time.frameCount<=reviewFrame)return;
        var save=GameSaveService.Current;var live=EquipmentGachaRules.Find(save,source.instanceId);
        if(live!=source){CloseDialog();Line(OpenDialog(T("blocked")),"MissingEquipment",T("missing"));return;}
        projection=new EquipmentDetailsProjection(save,source,context.readOnly);
        if(projection.ReadOnly){CloseDialog();RefreshIdentity();Line(OpenDialog(T("blocked")),"ReadOnlyEquipment",T("readOnly"));return;}
        var current=EquipmentOperationQuote.Create(save,source.instanceId,q.Operation);
        if(!current.Allowed||!q.SameReview(current)){ReviewOperation(q.Operation);return;}
        CloseDialog();bool success=EquipmentOperationQuote.Execute(save,source.instanceId,q.Operation,out string message);
        save.nexusEventText=message;
        if(success){GameSaveService.Save();owner.NotifyChanged();projection=new EquipmentDetailsProjection(save,source,context.readOnly);RefreshIdentity();foreach(var p in pages)Fill(p.Key,p.Value.content);Layout();}
        var rows=OpenDialog(T(success?"done":"blocked"));Line(rows,"EquipmentOperationResult",GameText.LocalizeLiteral(message));
    }
    void Comparison(Transform rows)
    {
        var card=Card(rows,"EquipmentComparisonContext",T("comparisonContext"));Line(card,"CompareNotEquip",T("comparisonCaution"));
        if(GameSaveService.Current.activeMission!=null){Line(card,"ComparisonMissionLock",T("missionLock"));return;}
        if(!string.IsNullOrEmpty(context.heroId))
        {var hero=GameSaveService.Current.heroes?.Find(h=>h!=null&&h.instanceId==context.heroId);if(hero!=null){ui.Button("EquipmentCompareContext",card,hero.displayName+" · "+GameText.Get("items92.slot."+context.slot),()=>ShowComparison(hero,context.slot));}}
        ui.Button("EquipmentChooseComparisonHero",card,T("chooseHero"),ChooseComparisonHero);
        if(projection.Row.equipped&&!projection.ReadOnly&&Enum.TryParse<EquipmentSlot>(projection.Row.slotLabel,out var occupied))
        {
            var bearer=GameSaveService.Current.heroes?.Find(h=>h!=null&&h.instanceId==projection.Row.ownerId);
            if(bearer!=null)ui.Button("EquipmentReviewUnequip",card,T("remove"),()=>ShowComparison(bearer,occupied,true));
        }
    }
    void ChooseComparisonHero()
    {
        var rows=OpenDialog(T("chooseHero"));int count=0;var save=GameSaveService.Current;
        if(save.heroes!=null)foreach(var hero in save.heroes)
        {if(hero==null||!EquipmentChangePreview.CanEdit(save,hero.instanceId))continue;var target=hero;ui.Button("EquipmentCompareHero"+hero.instanceId,rows,hero.displayName+" · "+TeamPreparationProjection.TeamName(save,HeroRosterProjection.TeamIndex(save,hero.instanceId)),()=>ChooseComparisonSlot(target));count++;}
        if(count==0)Line(rows,"NoComparisonContext",GameText.Get("items70.teamRequired"));
    }
    void ChooseComparisonSlot(HeroInstance hero)
    {
        var rows=OpenDialog(hero.displayName+" · "+T("chooseSlot"));
        foreach(EquipmentSlot slot in Enum.GetValues(typeof(EquipmentSlot)))
        {
            if((projection.Item.kind==EquipmentKind.Armor)!=(slot==EquipmentSlot.Armor))continue;
            var target=slot;bool allowed=EquipmentChangePreview.TryCreate(GameSaveService.Current,hero.instanceId,source.instanceId,slot,out _,out string reason);
            var b=ui.Button("EquipmentCompareSlot"+slot,rows,GameText.Get("items92.slot."+slot)+(allowed?"":"\n"+GameText.LocalizeLiteral(reason)),()=>ShowComparison(hero,target));b.interactable=allowed;
        }
    }
    public void ShowComparison(HeroInstance hero,EquipmentSlot slot,bool remove=false)
    {
        if(!EquipmentChangePreview.TryCreate(GameSaveService.Current,hero.instanceId,remove?null:source.instanceId,slot,out var preview,out string reason))
        {var unavailable=OpenDialog(T("blocked"));Line(unavailable,"CompareBlocked",GameText.LocalizeLiteral(reason));return;}
        context.heroId=hero.instanceId;context.slot=slot;var rows=OpenDialog(T("compare"));
        Line(rows,"ComparisonHero",hero.displayName+" · "+GameText.Get("items92.slot."+slot),true);
        string id=slot==EquipmentSlot.Armor?preview.armorBefore:slot==EquipmentSlot.OffHand?preview.offBefore:slot==EquipmentSlot.StoredSecondary?preview.storedBefore:preview.mainBefore;
        var current=EquipmentGachaRules.Find(GameSaveService.Current,id);
        var identities=ui.Stack("EquipmentComparisonIdentities",rows,true);
        ComparisonIdentity(identities,"CurrentEquipment",T("current"),current);
        ComparisonIdentity(identities,"CandidateEquipment",T("candidate"),remove?null:projection.Item);
        ComparisonTable(rows,preview,current,remove?null:projection.Item);
        if(prefs.detailedComparison)
        {Line(rows,"CandidateEffect",T("candidate")+": "+(remove?T("noEffect"):projection.Effect));Line(rows,"CurrentEffect",T("current")+": "+(current==null?T("noEffect"):EquipmentEffectPresentation.Describe(current)));Line(rows,"ComparisonEffectContext",T(projection.Item.kind==EquipmentKind.Weapon?"mainEffect":"armorEffect"));Line(rows,"ComparisonPhysicalState",projection.Condition);Line(rows,"ComparisonRange",T("range",GameText.Arg("before",preview.beforeRange),GameText.Arg("after",preview.afterRange)));}
        if(preview.offhandReleased)Line(rows,"OffhandRelease",GameText.Get("items70.offhandReleased"),true);
        Line(rows,"ConditionalComparison",T("conditional"));
        string itemState=JsonUtility.ToJson(source),currentState=JsonUtility.ToJson(current);
        reviewFrame=Time.frameCount;
        int revision=dialogRevision;
        var button=DialogAction("EquipmentConfirmEquip",T("confirmEquip"),hero.displayName+" · "+GameText.Get("items92.slot."+slot),()=>
        {
            if(dialog==null||revision!=dialogRevision||projection.ReadOnly||GameSaveService.WriteProtected||Time.frameCount<=reviewFrame)return;
            var save=GameSaveService.Current;
            if(EquipmentGachaRules.Find(save,source.instanceId)!=source)return;
            projection=new EquipmentDetailsProjection(save,source,context.readOnly);if(projection.ReadOnly)return;
            if(itemState!=JsonUtility.ToJson(source)||currentState!=JsonUtility.ToJson(EquipmentGachaRules.Find(save,id))||
                !EquipmentChangePreview.TryCreate(save,hero.instanceId,remove?null:source.instanceId,slot,out var fresh,out _)||!preview.SameOutcome(fresh))
            {ShowComparison(hero,slot,remove);return;}
            var controller=FindObjectOfType<GachaUI>()?.Expedition;if(controller==null)return;
            CloseDialog();if(remove)controller.UnequipItem(hero.instanceId,slot);else controller.EquipItem(hero.instanceId,source.instanceId,slot);owner.NotifyChanged();
            projection=new EquipmentDetailsProjection(GameSaveService.Current,source,context.readOnly);RefreshIdentity();foreach(var p in pages)Fill(p.Key,p.Value.content);Layout();
        });button.interactable=!projection.ReadOnly&&FindObjectOfType<GachaUI>()?.Expedition!=null;
    }
}
