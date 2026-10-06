using System;

/// Read-only recovery guidance: never revives a hero, waives consent or grants free currency/catalysts.
public static class CampaignRecoveryRules
{
    public static bool CanRecruit(GameSaveData s) => s!=null &&
        (s.gold>=GachaUI.StandardCost || s.gems>=GachaUI.AdvancedCost || s.gems>=GachaUI.PremiumCost);
    public static int Living(GameSaveData s)
    {
        int n=0;if(s?.heroes!=null)foreach(var h in s.heroes)if(h!=null&&h.isAlive)n++;return n;
    }
    public static string Hint(GameSaveData s)
    {
        if(s==null||s.activeMission!=null)return "";
        int living=Living(s);
        if(living==0)
        {
            if(CanRecruit(s))return GameText.Get("recovery90.recruit");
            return GameText.Get(ReturnRules.Unlocked(s)?"recovery90.login":"recovery90.ended");
        }
        int required=TowerChallengeRules.Enabled(s)&&TowerRules.SelectedFloor(s)==20?15:TowerRules.RequiresTwoTeams(TowerRules.SelectedFloor(s))?10:1;
        if(living<required)return GameText.Get("recovery90.team",GameText.Arg("current",living),GameText.Arg("target",required));
        bool allRefuse=true;foreach(var h in s.heroes)if(h!=null&&h.isAlive&&!h.deploymentRefusalActive){allRefuse=false;break;}
        if(allRefuse)return GameText.Get("recovery90.refusal")+"\n"+HeroDeploymentRules.DemandSummary(s,s.heroes);
        return "";
    }
}
