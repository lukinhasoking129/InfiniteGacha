public static class SummonHubStatus
{
    // Compact explanation only: the official gate still authorizes every request.
    public static string Short(GameSaveData save,GachaSystem gacha,bool equipment,SummonTier tier,int count)
    {
        if(!SummonSelectionProjection.ValidQuantity(equipment,tier,count))return "";
        string reason=SummonSelectionProjection.Unavailable(save,gacha,equipment,tier,count);
        if(save==null)return reason;
        if(reason==null)return SummonHubView.P(count==10?equipment?"itemBatch":"heroBatch":"singleHint");
        bool tutorial=TutorialNavigationRules.AllowsAction(save,equipment?"ItemSummon":"HeroSummon")&&(equipment||(tier==SummonTier.Standard?TutorialRules.CanUseStandardSummon(save):TutorialRules.CanUseAdvancedSummon(save)));
        if(save!=null&&save.activeMission==null&&tutorial)
        {
            int available=System.Math.Max(0,NexusEconomyRules.HeroCapacity(save)-NexusHousingRules.LivingCount(save));
            if(!equipment&&available<count)return SummonHubView.P("slots",GameText.Arg("available",available),GameText.Arg("need",count));
            bool gems=SummonSelectionProjection.Gems(equipment,tier);int cost=SummonSelectionProjection.Cost(equipment,tier,count),balance=gems?save.gems:save.gold;
            if(balance<cost)return SummonHubView.P("missing",GameText.Arg("amount",cost-balance),GameText.Arg("currency",GameText.Get(gems?"summon.repeat.gems":"summon.repeat.gold")));
        }
        return reason;
    }
}
