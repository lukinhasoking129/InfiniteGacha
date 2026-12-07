using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V111DomainChecks
{
    static int checks;
    static void Check(bool ok,string text){checks++;if(!ok)throw new InvalidOperationException(text);}
    public static GameSaveData Fixture()
    {
        var save=V070DomainChecks.Fixture();save.gold=100000;save.nexusMaterials=10000;
        save.activeMission=null;
        if(save.nexusBuildings!=null)foreach(var facility in save.nexusBuildings)if(facility!=null)facility.level=10;
        save.nexusBuildings.Add(new NexusBuildingState {instanceId="gear111-reinforcement",type=NexusBuildingType.ReinforcementFacility,level=10});
        RankedMaterialRules.Add(save,RankedMaterialKind.TemperedSteel,EquipmentRank.D,3,"Fixture isolada v111");
        var item=new EquipmentInstance {instanceId="gear111",displayName="Espada do Horizonte «Arven»",kind=EquipmentKind.Weapon,
            weapon=HeroWeapon.LongSword,rankVersion=1,rank=EquipmentRank.E,rankModifier=EquipmentRankModifier.PlusPlus,enhancementLevel=3,
            strengthBonus=9,agilityBonus=3,conditionVersion=1,durability=42,maxDurability=106,sharpness=22,rust=47,
            specialEffectId="lightning",specialEffectName="Eco do Trovão",specialEffectPower=6,specialEffectDescription="Descrição antiga com benefícios não auditados.",
            material="Aço e couro",origin="Registro de fabricação disponível",condition="Conservado",appearance="Guarda de bronze e empunhadura escura.",description="Peça criada para uma empunhadura firme. Registro disponível, sem histórico de missões por item."};
        save.equipmentInventory.Add(item);return save;
    }
    public static void RunBatch()
    {
        string folder="Docs/"+GachaUI.UiVersion+"/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated session required");GameText.Initialize(GameSaveService.Current);
            var save=Fixture();var item=save.equipmentInventory.Last();string before=JsonUtility.ToJson(save);
            foreach(bool readOnly in new[]{false,true})for(int i=0;i<20;i++)
            {
                var p=new EquipmentDetailsProjection(save,item,readOnly);
                Check(p.ReadOnly==readOnly,"Permission mismatch");Check(p.Effective[0]==EquipmentGachaRules.StrengthBonus(item),"Official strength changed");
                Check(p.Effective[0]==12&&p.Stored[0]==9,"Enhancement duplicated or omitted");Check(p.Effective[1]==0,"Zero bonus invented");
                Check(p.Effect.Contains("6")&&!p.Effect.Contains("não auditados"),"Historical effect trusted");Check(JsonUtility.ToJson(save)==before,"Consultation mutated campaign");
            }
            var legacy=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));legacy.conditionVersion=0;legacy.maxDurability=0;string old=JsonUtility.ToJson(legacy);
            var legacyProjection=new EquipmentDetailsProjection(save,legacy,false);Check(legacyProjection.LegacyCondition&&legacyProjection.ReadOnly,"Detached legacy edit exposed");Check(JsonUtility.ToJson(legacy)==old,"Legacy consultation normalized source");
            foreach(EquipmentOperation op in Enum.GetValues(typeof(EquipmentOperation)))
            {
                var q=EquipmentOperationQuote.Create(save,item.instanceId,op);Check(JsonUtility.ToJson(save)==before,"Quote mutated source");
                Check(q.Allowed,"Valid operation fixture blocked: "+op+" "+q.Message);
                var expected=JsonUtility.FromJson<GameSaveData>(before);expected.activeMission=null;bool ok=EquipmentOperationQuote.Execute(expected,item.instanceId,op,out string message);
                Check(q.Allowed==ok&&q.Message==message,"Quote differs from official operation");Check(q.Gold==save.gold-expected.gold&&q.Materials==save.nexusMaterials-expected.nexusMaterials,"Costs diverged");
                Check(JsonUtility.ToJson(q.After)==JsonUtility.ToJson(EquipmentGachaRules.Find(expected,item.instanceId)),"Outcome diverged");
            }
            var poor=Fixture();poor.gold=0;string poorBefore=JsonUtility.ToJson(poor);
            foreach(EquipmentOperation op in Enum.GetValues(typeof(EquipmentOperation)))
            {var quote=EquipmentOperationQuote.Create(poor,"gear111",op);Check(!quote.Allowed&&!string.IsNullOrEmpty(quote.Message),"Insufficient resources not explained");Check(JsonUtility.ToJson(poor)==poorBefore,"Blocked quote mutated campaign");}
            var review=EquipmentOperationQuote.Create(save,item.instanceId,EquipmentOperation.Maintain);save.gold++;
            Check(review.SameReview(EquipmentOperationQuote.Create(save,item.instanceId,EquipmentOperation.Maintain)),"Unrelated sufficient balance forces a new review");
            item.rust++;Check(!review.SameReview(EquipmentOperationQuote.Create(save,item.instanceId,EquipmentOperation.Maintain)),"Changed condition/cost not revalidated");item.rust--;save.gold--;
            foreach(HeroWeapon weapon in Enum.GetValues(typeof(HeroWeapon)))
            {
                item.weapon=weapon;var p=new EquipmentDetailsProjection(save,item,true);Check(p.Type!=null&&p.Family!=null,"Type/family missing");
            }
            item.weapon=HeroWeapon.LongSword;
            Check(EquipmentChangePreview.TryCreate(save,save.heroes[2].instanceId,item.instanceId,EquipmentSlot.MainHand,out var preview,out _),"Official comparison blocked fixture");
            Check(EquipmentGachaRules.Equip(save,save.heroes[2].instanceId,item.instanceId,EquipmentSlot.MainHand,out _),"Official equip failed");
            Check(preview.after.Equals(EquipmentChangePreview.Attributes.Read(save.heroes[2])),"Comparison outcome mismatch");
            var detached=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));Check(new EquipmentDetailsProjection(save,detached,false).ReadOnly,"Detached item edits exposed");
            foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale}){GameText.SetLocale(locale,false);Check(!EquipmentDetailsView.T("section.Overview").Contains("gear111."),"Missing locale");Check(EquipmentDetailsView.T("rank",GameText.Arg("value","E++")).Contains("E++"),"Rank lost");}
            Check(GameSaveData.LatestVersion==46,"Save format changed");File.WriteAllText(folder+"/result.txt","PASS "+checks+" checks; projection, official quotes, comparison, locale and permissions. Not visual/device evidence.");EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+" "+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
