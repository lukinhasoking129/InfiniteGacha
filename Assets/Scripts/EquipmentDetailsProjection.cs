using System;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentDetailsSection { Overview, Attributes, Comparison, Condition, Origin }
public enum EquipmentOperation { Improve, Maintain, RankUp }
public sealed class EquipmentDetailsContext
{
    public bool readOnly;
    public string origin, heroId;
    public EquipmentSlot slot = EquipmentSlot.MainHand;
    public Action onReturn;
}

/// Detached consultation. Legacy condition initialization never receives the live item.
public sealed class EquipmentDetailsProjection
{
    public readonly EquipmentInstance Item;
    public readonly ItemCollectionRow Row;
    public readonly bool ReadOnly, LegacyCondition;
    public readonly int[] Stored, Effective;
    public EquipmentDetailsProjection(GameSaveData save, EquipmentInstance source, bool readOnly)
    {
        Item = JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(source));
        LegacyCondition = Item.conditionVersion < 1 || Item.maxDurability <= 0;
        EquipmentGachaRules.EnsureCondition(Item);
        Row = ItemInventoryProjection.Equipment(save).Find(r => r.source is EquipmentInstance item && item.instanceId == source.instanceId);
        if (Row == null) Row = new ItemCollectionRow { source=Item, name=Item.displayName,
            kind=Item.kind==EquipmentKind.Weapon?ItemCollectionKind.Weapon:ItemCollectionKind.Armor,
            family=(int)EquipmentTaxonomyRules.Family(Item.weapon), armorFamily=(int)EquipmentTaxonomyRules.Family(Item.armor) };
        ReadOnly = readOnly || Row.retained || GameSaveService.WriteProtected || EquipmentGachaRules.Find(save,source.instanceId) != source;
        Stored = new[] {Item.strengthBonus,Item.intelligenceBonus,Item.resistanceBonus,Item.agilityBonus};
        Effective = new[] {EquipmentGachaRules.StrengthBonus(Item),EquipmentGachaRules.IntelligenceBonus(Item),EquipmentGachaRules.ResistanceBonus(Item),EquipmentGachaRules.AgilityBonus(Item)};
    }
    public string Family => GameText.Get(Item.kind==EquipmentKind.Weapon ? "items88.weapon."+EquipmentTaxonomyRules.Family(Item.weapon) : "items88.armor."+EquipmentTaxonomyRules.Family(Item.armor));
    public string Type => GameText.LocalizeLiteral(Item.kind==EquipmentKind.Weapon?EquipmentTaxonomyRules.WeaponName(Item.weapon):EquipmentTaxonomyRules.ArmorName(Item.armor));
    public string Condition => GameText.LocalizeLiteral(EquipmentGachaRules.PhysicalConditionText(Item));
    public string Effect => EquipmentEffectPresentation.Describe(Item);
}

/// A bounded, explicit review runs the unchanged official operation on one
/// detached campaign. Costs are actual consumption, not UI copies of formulas.
public sealed class EquipmentOperationQuote
{
    public EquipmentOperation Operation;
    public EquipmentInstance Before, After;
    public bool Allowed;
    public string Message, Fingerprint;
    public int Gold, Materials;
    public readonly List<string> Catalysts = new List<string>();
    public readonly List<CatalystCost> CatalystCosts = new List<CatalystCost>();
    public sealed class CatalystCost { public string Id,Name; public int Available,Consumed; }
    public bool SameReview(EquipmentOperationQuote other)
    {
        if(other==null||Operation!=other.Operation||Allowed!=other.Allowed||Gold!=other.Gold||Materials!=other.Materials||Catalysts.Count!=other.Catalysts.Count||
            JsonUtility.ToJson(Before)!=JsonUtility.ToJson(other.Before)||JsonUtility.ToJson(After)!=JsonUtility.ToJson(other.After))return false;
        for(int i=0;i<Catalysts.Count;i++)if(Catalysts[i]!=other.Catalysts[i])return false;
        return true;
    }
    public static EquipmentOperationQuote Create(GameSaveData save,string id,EquipmentOperation operation)
    {
        var q = new EquipmentOperationQuote { Operation=operation, Fingerprint=JsonUtility.ToJson(save) };
        var copy=JsonUtility.FromJson<GameSaveData>(q.Fingerprint);
        // JsonUtility expands inline null MissionRun; retain the real absence.
        if(save.activeMission==null)copy.activeMission=null;
        var item=EquipmentGachaRules.Find(copy,id);
        if(item==null){q.Message=EquipmentDetailsView.T("missing");return q;}
        q.Before=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));
        var stock=save.rankedMaterials;
        q.Allowed=Execute(copy,id,operation,out q.Message);
        q.Gold=save.gold-copy.gold;q.Materials=save.nexusMaterials-copy.nexusMaterials;
        q.After=JsonUtility.FromJson<EquipmentInstance>(JsonUtility.ToJson(item));
        if(stock!=null)foreach(var prior in stock)
        {
            var current=copy.rankedMaterials?.Find(m=>m!=null&&m.instanceId==prior.instanceId);
            int used=prior.quantity-(current?.quantity??0);
            if(used>0)
            {
                string name=GameText.LocalizeLiteral(prior.displayName)+" · "+prior.rank;
                q.Catalysts.Add(name+" · ×"+used);
                q.CatalystCosts.Add(new CatalystCost{Id=prior.instanceId,Name=name,Available=prior.quantity,Consumed=used});
            }
        }
        return q;
    }
    public static bool Execute(GameSaveData save,string id,EquipmentOperation op,out string message)
    {
        if(op==EquipmentOperation.Improve)return EquipmentGachaRules.TryImprove(save,id,out message);
        if(op==EquipmentOperation.Maintain)return EquipmentGachaRules.TryMaintain(save,id,out message);
        return EquipmentGachaRules.TryRankUp(save,id,out message);
    }
}

[Serializable]
public sealed class EquipmentDetailsPreferences
{
    public int version=1, visualSize=1;
    public bool compactOverview, showSecondary=true, detailedComparison=true, expandedOrigin;
    static string Key=>"InfiniteGacha.EquipmentDetails.v1"+(GameSaveService.IsValidationSession?".validation":"");
    public static EquipmentDetailsPreferences Read()
    {
        EquipmentDetailsPreferences p=null;
        try{if(PlayerPrefs.HasKey(Key))p=JsonUtility.FromJson<EquipmentDetailsPreferences>(PlayerPrefs.GetString(Key));}catch(ArgumentException){}
        if(p==null||p.version!=1)p=new EquipmentDetailsPreferences();p.visualSize=Mathf.Clamp(p.visualSize,0,2);return p;
    }
    public void Save(){PlayerPrefs.SetString(Key,JsonUtility.ToJson(this));PlayerPrefs.Save();}
    public static void Restore(){PlayerPrefs.DeleteKey(Key);PlayerPrefs.Save();}
}

/// Describes the implemented combat branches, never the item's marketing text.
public static class EquipmentEffectPresentation
{
    public static string Describe(EquipmentInstance item)
    {
        string id=item.specialEffectId;
        switch(id)
        {
            case "flame":case "frost":return EquipmentDetailsView.T("effect.power",GameText.Arg("power",Math.Max(1,item.specialEffectPower)));
            case "lightning":return EquipmentDetailsView.T("effect.chain",GameText.Arg("power",Math.Max(1,item.specialEffectPower)),GameText.Arg("chain",Math.Max(2,item.specialEffectPower)));
            case "vampiric":return EquipmentDetailsView.T("effect.vampiric");
            case "returning":return EquipmentDetailsView.T("effect.returning");
            case "ember_ward":case "frost_ward":return EquipmentDetailsView.T("effect.ward",GameText.Arg("power",Math.Max(1,item.specialEffectPower)));
            case "storm_ward":return EquipmentDetailsView.T("effect.storm",GameText.Arg("power",Math.Max(1,item.specialEffectPower/2)));
            case "regeneration":return EquipmentDetailsView.T("effect.regeneration",GameText.Arg("power",Math.Max(1,item.specialEffectPower)));
            default:return EquipmentDetailsView.T(string.IsNullOrEmpty(id)?"noEffect":"effect.unknown");
        }
    }
}
