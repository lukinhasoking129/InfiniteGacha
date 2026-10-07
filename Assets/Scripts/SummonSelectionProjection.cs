using System;
using System.Collections.Generic;

/// Read-only projection over official costs, roll tables and tutorial/housing rules.
public static class SummonSelectionProjection
{
    static readonly int[][] equipmentRates=new int[2][];
    public static int Cost(bool equipment, SummonTier tier,int count)=>equipment?EquipmentGachaRules.CostPerPull*count:
        tier==SummonTier.Standard?GachaUI.StandardCost*count:tier==SummonTier.Premium?GachaUI.PremiumCost:GachaUI.AdvancedCost;
    public static bool Gems(bool equipment,SummonTier tier)=>!equipment&&tier!=SummonTier.Standard;
    public static int[] Quantities(bool equipment,SummonTier tier)=>equipment||tier==SummonTier.Standard?new[]{1,10}:new[]{1};
    public static bool ValidQuantity(bool equipment,SummonTier tier,int count)=>count==1||count==10&&(equipment||tier==SummonTier.Standard);
    public static string Unavailable(GameSaveData save,GachaSystem gacha,bool equipment,SummonTier tier,int count)
    {
        if(save==null||!ValidQuantity(equipment,tier,count))return GameText.Get("summon.repeat.unavailable");
        if(save.activeMission!=null)return GameText.Get("summon93.mission");
        if(!TutorialNavigationRules.AllowsAction(save,equipment?"ItemSummon":"HeroSummon")||(!equipment&&(tier==SummonTier.Standard?!TutorialRules.CanUseStandardSummon(save):!TutorialRules.CanUseAdvancedSummon(save))))
            return GameText.LocalizeLiteral(TutorialRules.Guidance(save));
        if(!equipment&&!NexusEconomyRules.CanReceiveHeroes(save,count,out string housing))return GameText.LocalizeLiteral(housing);
        int cost=Cost(equipment,tier,count);
        if((Gems(equipment,tier)?save.gems:save.gold)<cost)return GameText.Get("summon93.insufficient",GameText.Arg("cost",cost),GameText.Arg("currency",GameText.Get(Gems(equipment,tier)?"summon.repeat.gems":"summon.repeat.gold")));
        return !equipment&&(gacha==null||!gacha.CanPull(count))?GameText.Get("summon.repeat.unavailable"):null;
    }
    public static int[] EquipmentRates(bool nextGuaranteed)
    {
        int index=nextGuaranteed?1:0;if(equipmentRates[index]!=null)return equipmentRates[index];
        var counts=new int[(int)EquipmentGachaRules.MaxGachaRank+1];
        for(int roll=0;roll<100000;roll++)
        {int rank=(int)BalanceCatalog.EquipmentRankForRoll(roll);if(nextGuaranteed)rank=Math.Max(rank,(int)EquipmentRank.B);counts[rank]++;}
        equipmentRates[index]=counts;return counts;
    }
    public static bool Linked(IReadOnlyList<HeroInstance> heroes)
    {
        for(int i=0;i<heroes.Count;i++)if(!string.IsNullOrEmpty(heroes[i].relationshipCircleId))
            for(int j=i+1;j<heroes.Count;j++)if(heroes[i].relationshipCircleId==heroes[j].relationshipCircleId)return true;
        return false;
    }
}
