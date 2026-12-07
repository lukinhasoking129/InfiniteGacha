using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V1111DomainChecks
{
    static int checks;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        string folder="Docs/"+GachaUI.UiVersion+"/RefinementDomain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");GameText.Initialize(GameSaveService.Current);
            var save=V111DomainChecks.Fixture();var item=save.equipmentInventory.Last();string original=JsonUtility.ToJson(save);
            var quote=EquipmentOperationQuote.Create(save,item.instanceId,EquipmentOperation.RankUp);
            Check(quote.Allowed,"Rank-up fixture blocked");Check(quote.Before.enhancementLevel==3&&quote.After.enhancementLevel==0,"Reset lost from review");
            Check(EquipmentGachaRules.StrengthBonus(quote.After)<EquipmentGachaRules.StrengthBonus(quote.Before),"Fixture must demonstrate a real bonus decrease");
            Check(quote.CatalystCosts.Count>0,"Consumed catalyst not projected");
            foreach(var cost in quote.CatalystCosts)
            {
                var owned=save.rankedMaterials.Find(m=>m.instanceId==cost.Id);
                Check(owned!=null&&owned.quantity==cost.Available,"Catalyst stock must belong to the same stable instance");
                Check(cost.Consumed>0&&cost.Consumed<=cost.Available,"Invalid catalyst consumption");
            }
            Check(JsonUtility.ToJson(save)==original,"Presentation quote changed source campaign/RNG");
            foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
            {
                GameText.SetLocale(locale,false);
                foreach(string key in new[]{"shortSection.Overview","readOnlyShort","familyModelShort","bonusLossWarning","available","consumed","action.RankUp","enabled","effectHelp","conditionHelp"})
                    Check(!EquipmentDetailsView.T(key).Contains("gear111."),"Missing localized refinement: "+key);
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"; official loss fixture, structured stock/consumption, pure query, locales. Not visual evidence.");EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+" "+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
