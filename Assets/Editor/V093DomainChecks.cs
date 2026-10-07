using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V093DomainChecks
{
    static int checks;
    static string output="Docs/0.93.0";
    public static void RunPolishBatch(){output="Docs/0.94.0";RunBatch();}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var save=GameSaveService.Current;string before=JsonUtility.ToJson(save);
            foreach(bool equipment in new[]{false,true})foreach(SummonTier tier in Enum.GetValues(typeof(SummonTier)))
            {
                var counts=SummonSelectionProjection.Quantities(equipment,tier);
                Check(counts.Contains(1),"Single quantity missing");Check(counts.Contains(10)==(equipment||tier==SummonTier.Standard),"Offered invalid quantity");
                foreach(int n in counts)Check(SummonSelectionProjection.Cost(equipment,tier,n)==(equipment?EquipmentGachaRules.CostPerPull*n:tier==SummonTier.Standard?GachaUI.StandardCost*n:tier==SummonTier.Advanced?GachaUI.AdvancedCost:GachaUI.PremiumCost),"Cost differs from source");
                Check(SummonSelectionProjection.Gems(equipment,tier)==(!equipment&&tier!=SummonTier.Standard),"Currency mismatch");
            }
            foreach(int level in new[]{0,1,5,10})foreach(SummonTier tier in Enum.GetValues(typeof(SummonTier)))
            {var rates=SummonTransparencyRules.RarityCounts(tier,level);Check(rates.Sum()==10000,"Hero rates not 100%");for(int roll=0;roll<10000;roll+=31)Check(rates[(int)BalanceCatalog.Summon(tier==SummonTier.Standard?"standard":tier==SummonTier.Advanced?"advanced":"premium",roll,false,level)]>0,"Live rate band absent");}
            foreach(bool guaranteed in new[]{false,true})
            {var rates=SummonSelectionProjection.EquipmentRates(guaranteed);Check(rates.Sum()==100000,"Equipment rates not 100%");for(int roll=0;roll<100000;roll+=113){int rank=(int)BalanceCatalog.EquipmentRankForRoll(roll);if(guaranteed)rank=Math.Max(rank,(int)EquipmentRank.B);Check(rates[rank]>0,"Equipment rate band absent");}}
            Check(before==JsonUtility.ToJson(save),"Selection/rates consumed or modified campaign state");
            var prefs=new SummonPresentationPreferences{altar=2,equipment=true,quick=true,skip=true,list=true,size=2,rarityOrder=true,hideSecondary=true};
            var copy=JsonUtility.FromJson<SummonPresentationPreferences>(JsonUtility.ToJson(prefs));copy.Normalize();Check(JsonUtility.ToJson(copy)==JsonUtility.ToJson(prefs),"Preferences roundtrip");
            var legacy=JsonUtility.FromJson<GameSaveData>("{\"saveVersion\":46,\"gems\":412,\"gold\":8123,\"advancedPullsSinceLegendary\":299}");
            Check(SummonPresentationPreferences.Read(legacy).altar==0&&legacy.gold==8123&&legacy.gems==412&&legacy.advancedPullsSinceLegendary==299,"Additive legacy state reset");
            Check(GameSaveData.LatestVersion==46,"Unnecessary save format increment");
            Check(!SummonSelectionProjection.Linked(new[]{new HeroInstance{relationshipCircleId="one"}}),"False relationship notice");
            Check(SummonSelectionProjection.Linked(new[]{new HeroInstance{relationshipCircleId="one"},new HeroInstance{relationshipCircleId="one"}}),"Real relationship missing");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                var old=GameSaveService.Current;old.summonPresentation=null;old.testMode=false;old.gold=8123;old.gems=412;old.advancedPullsSinceLegendary=299;old.saveVersion=46;
                int heroes=old.heroes.Count,items=old.equipmentInventory.Count,replays=old.missionReplays.Count;
                new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);GameSaveService.Reload();var loaded=GameSaveService.Current;
                Check(loaded.gold==8123&&loaded.gems==412&&loaded.advancedPullsSinceLegendary==299,"Legacy disk migration changed balances/pity");
                Check(loaded.heroes.Count==heroes&&loaded.equipmentInventory.Count==items&&loaded.missionReplays.Count==replays,"Legacy migration lost inventory/replays");
                loaded.summonPresentation=copy;GameSaveService.Save();GameSaveService.Reload();loaded=GameSaveService.Current;
                Check(loaded.summonPresentation.quick&&loaded.summonPresentation.altar==2&&loaded.summonPresentation.list&&loaded.summonPresentation.equipment,"Presentation preferences lost on restart");
                Check(loaded.advancedPullsSinceLegendary==299&&loaded.gold==8123&&loaded.gems==412,"UI preference save changed pity/resources");
            }
            foreach(string language in new[]{"pt-BR","en",GameText.PseudoLocale})
            {GameText.SetLocale(language,false);foreach(string key in new[]{"heroes","equipment","rates","history","presentation","ready","equipmentHistoryGap"})Check(!SummonHubView.T(key).StartsWith("summon93."),"Missing localization "+key);}
            GameText.SetLocale("pt-BR",false);Directory.CreateDirectory(output);File.WriteAllText(output+(output=="Docs/0.93.0"?"/domain-result.txt":"/v093-domain-result.txt"),"PASS "+checks+"\nOfficial costs/rates, quantities, additive preferences, linked results, locales.\n");Debug.Log("V093_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
    }
}
