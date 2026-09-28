using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V051DomainChecks
{
    static int checks;
    static readonly FieldInfo Current=typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic);
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation flag required");
        GameSaveData old=GameSaveService.Current;
        try
        {
            Verify();SummonEconomyProjection.Generate();
            Debug.Log("[V051 Domain] PASSOU: "+checks+" verificações de invocação/journal/migração.");EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
        finally{Current.SetValue(null,old);}
    }
    static GameSaveData Fresh(int seed,int pity=0)
    {
        var save=new GameSaveData { randomState=seed,worldSeed=seed,totalPulls=0,advancedPullsSinceLegendary=pity,
            tutorialCompleted=true,gems=12345,gold=6789 };
        NexusBaseRules.InitializeNewLayout(save);return save;
    }
    static GachaSystem Gacha(GameSaveData save)
    {
        Current.SetValue(null,save);
        var go=new GameObject("P23DomainGacha");var gacha=go.AddComponent<GachaSystem>();
        gacha.pool=AssetDatabase.LoadAssetAtPath<GachaPool>("Assets/Data/GachaPool.asset");
        typeof(GachaSystem).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(gacha,null);
        return gacha;
    }
    static void Verify()
    {
        V051SummonContentValidation.Validate();Check(true,"Content validation");
        int[][] expected={new[]{8230,1500,270,0,0},new[]{0,8700,1255,40,5},new[]{0,2800,6400,700,100}};
        for(int t=0;t<3;t++)
        {
            int[] actual=SummonTransparencyRules.RarityCounts((SummonTier)t,1);
            Check(actual.SequenceEqual(expected[t]),"Rates changed for tier "+t);
            Check(actual.Sum()==10000,"Odds do not sum to 100%");
            Check(SummonTransparencyRules.RarityCounts((SummonTier)t,10).Sum()==10000,"Portal rates invalid");
        }
        Check(ProceduralHeroGenerator.MagicChancePerTenThousand(SummonTier.Standard)==0,"Common magic forbidden");
        Check(GachaUI.PremiumCost==1000,"Premium cost changed");
        var legacy=Fresh(515100,298);legacy.partyHeroIds.Add("preserved");legacy.totalPulls=42;
        string json=JsonUtility.ToJson(legacy).Replace("\"summonHistory\":[],","").Replace("\"collectionJournal\":[],","");
        var migrated=JsonUtility.FromJson<GameSaveData>(json);migrated.Upgrade();
        Check(migrated.advancedPullsSinceLegendary==298&&migrated.gems==12345&&migrated.gold==6789,"Migration reset assets/pity");
        Check(migrated.saveVersion==GameSaveData.LatestVersion&&migrated.randomState==legacy.randomState,"Migration changed format/RNG");
        Check(migrated.summonHistory.Count==0,"Fabricated old history");
        var g=Gacha(Fresh(515105,299));
        var guaranteed=g.Pull(1,SummonTier.Premium);
        Check(guaranteed.Count==1&&guaranteed[0].starGrade==5,"Premium shared pity did not fire");
        Check(g.AdvancedPullsSinceLastLegendary==0,"Pity not reset");
        Check(GameSaveService.Current.summonHistory[0].pityAfter==0,"History pity mismatch");
        UnityEngine.Object.DestroyImmediate(g.gameObject);
        g=Gacha(Fresh(515109,299));
        Check(g.Pull(1,SummonTier.Advanced)[0].starGrade==5,"Advanced guarantee missing");
        UnityEngine.Object.DestroyImmediate(g.gameObject);
        var a=Fresh(515115);g=Gacha(a);var first=g.Pull(10);
        string heroes=JsonUtility.ToJson(new HeroList{heroes=first});int state=a.randomState;
        Check(first.Any(h=>h.starGrade>=2),"Common x10 guarantee missing");
        Check(first.All(h=>h.role!=HeroRole.Arcanist),"Common magic detected");
        UnityEngine.Object.DestroyImmediate(g.gameObject);
        var b=Fresh(515115);g=Gacha(b);
        GameEventBus.Subscribe<SummonStarted>(ObserveStart);GameEventBus.Subscribe<SummonRevealed>(ObserveReveal);
        var second=g.Pull(10);
        GameEventBus.Unsubscribe<SummonStarted>(ObserveStart);GameEventBus.Unsubscribe<SummonRevealed>(ObserveReveal);
        Check(heroes==JsonUtility.ToJson(new HeroList{heroes=second})&&state==b.randomState,"Listeners altered results/RNG");
        UnityEngine.Object.DestroyImmediate(g.gameObject);
        g=Gacha(Fresh(515117));g.Pull(140,SummonTier.Advanced);
        var journal=GameSaveService.Current;
        Check(journal.summonHistory.Count==100&&journal.summonHistory[0].sequence==41,"History cap/order invalid");
        Check(journal.summonHistory[99].sequence==140,"Latest history missing");
        int pity=g.AdvancedPullsSinceLastLegendary;
        var roundtrip=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(journal));roundtrip.Upgrade();
        Check(roundtrip.advancedPullsSinceLegendary==pity&&roundtrip.summonHistory.Count==100,"Journal persistence failed");
        Check(journal.collectionJournal.Count>0,"Album discovery not recorded");
        UnityEngine.Object.DestroyImmediate(g.gameObject);
        Check(SummonBannerRules.Definitions.Select(x=>x.id).Distinct().Count()==SummonBannerRules.Definitions.Length,"Duplicate banner ids");
        Check(SummonBannerRules.Definitions.All(x=>x.percentWithinRarity>0&&x.percentWithinRarity<=100&&x.stars>=2&&x.stars<=5),"Invalid banner range");
        var bannerSave=Fresh(515118);string firstBanner=SummonBannerRules.Current(bannerSave).id;bannerSave.highestTowerFloor=10;
        Check(firstBanner!=SummonBannerRules.Current(bannerSave).id,"Banner did not rotate with arc");
        var featured=SummonBannerRules.Current(bannerSave);int chance=featured.percentWithinRarity;
        int rng=bannerSave.randomState;featured.percentWithinRarity=100;
        try
        {
            var identity=ModularCharacterChecks.ReviewHero(false);identity.starGrade=featured.stars;
            int strength=identity.strength,level=identity.level;HeroRole role=identity.role;
            SummonBannerRules.Apply(bannerSave,identity,99);
            Check(identity.displayName==featured.name&&SummonBannerRules.IsFeatured(identity),"Named banner not applied");
            Check(identity.strength==strength&&identity.level==level&&identity.role==role&&bannerSave.randomState==rng,"Banner altered stats/class/RNG");
            identity=ModularCharacterChecks.ReviewHero(false);identity.starGrade=1;string name=identity.displayName;
            SummonBannerRules.Apply(bannerSave,identity,100);
            Check(identity.displayName==name&&!SummonBannerRules.IsFeatured(identity),"Banner altered another rarity");
        }
        finally{featured.percentWithinRarity=chance;}
        var collectionSave=Fresh(515120);var evolving=ModularCharacterChecks.ReviewHero(false);
        evolving.starGrade=1;HeroClassRules.Refresh(evolving);collectionSave.heroes.Add(evolving);
        SummonJournalRules.Upgrade(collectionSave);evolving.starGrade=3;HeroClassRules.Refresh(evolving);
        SummonJournalRules.Upgrade(collectionSave);
        Check(collectionSave.collectionJournal.Count==1,"Star advancement duplicated the seen hero");
        Check(collectionSave.collectionJournal[0].rarity==3&&collectionSave.collectionJournal[0].className==evolving.heroClassName,
            "Album kept obsolete class after star advancement");
    }
    static void ObserveStart(SummonStarted value){}
    static void ObserveReveal(SummonRevealed value){}
    [Serializable] sealed class HeroList{public System.Collections.Generic.List<HeroInstance> heroes;}
}
