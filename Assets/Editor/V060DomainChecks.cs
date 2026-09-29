using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static partial class V060DomainChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static GameSaveData Fixture(int heroes=6)
    {
        var s=V059DomainChecks.Fixture(heroes);
        NexusBaseRules.FindFirst(s,NexusBuildingType.NexusCore).level=3;
        NexusBaseRules.FindFirst(s,NexusBuildingType.Temple).level=2;
        V059DomainChecks.Add(s,NexusBuildingType.AdvancementHall,3,3,2);
        V059DomainChecks.Add(s,NexusBuildingType.ConversionChamber,3,4);
        NexusBaseRules.FindFirst(s,NexusBuildingType.TrainingGround).level=3;
        s.partyHeroIds.Clear();foreach(var p in s.partyPresets)p.heroIds.Clear();
        HeroProgressionRules.Install(s);return s;
    }
    public static HeroInstance Reference(string id,int str=9,int intel=9,int vit=9,int agi=9)
    {
        var h=new HeroInstance {instanceId=id,displayName="Referência "+id,starGrade=1,level=1,visualSeed=60001,
            maxHealth=74,currentHealth=74,strength=str,intelligence=intel,resistance=vit,agility=agi,
            attack=str,defense=vit,focus=intel,potential=90,growthType=HeroGrowthType.Constant,
            identityVersion=HeroIdentityRules.CurrentIdentityVersion,personProfileVersion=HeroIdentityRules.CurrentPersonProfileVersion,
            skillGenerationVersion=1,heroClassName=HeroClassRules.NoviceName,heroClassVersion=HeroClassRules.CurrentVersion,
            masterApproval=90,summoningAcceptance=90,courage=70};
        HeroIdentityRules.UpgradeHero(h);return h;
    }
    static void LevelTo(HeroInstance h,int target)
    {
        for(int i=h.level;i<target;i++)
        {int before=h.level;CampaignRules.AddExperience(h,CampaignRules.ExperienceRequired(h));Check(h.level==before+1,"XP did not advance exactly one level");}
    }
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolation flag required");
            checks=0;V060ContentBuildGate.Validate();Migration();Calibration();Conversion();ClassChoices();Training();Notifications();Edges();
            Directory.CreateDirectory("Docs/0.60.0");File.WriteAllText("Docs/0.60.0/domain-checks.txt","PASS "+checks+"\nConversion, choices, calibration, training, migration, event isolation.\n");
            Debug.Log("V060_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static string Protected(GameSaveData s)
    {
        var clone=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));clone.progression=null;clone.progressionRulesVersion=0;
        foreach(var h in clone.heroes){h.progression=null;h.progressionRulesVersion=0;}
        return JsonUtility.ToJson(clone);
    }
    static void Migration()
    {
        var old=V059DomainChecks.Fixture();old.heroes[0].starGrade=2;old.heroes[0].level=15;old.heroes[0].experience=37;
        string before=Protected(old);HeroProgressionRules.Install(old);
        Check(before==Protected(old),"Existing two-star migration changed campaign, stats, coins, teams or replays");
        string installed=JsonUtility.ToJson(old);HeroProgressionRules.Install(old);Check(installed==JsonUtility.ToJson(old),"Install not idempotent");
        var restored=JsonUtility.FromJson<GameSaveData>(installed);restored.Upgrade();
        Check(restored.heroes[0].level==15 && restored.heroes[0].experience==37 && HeroProgressionRules.Enabled(restored),"Reload changed two-star progress");
        var future=JsonUtility.FromJson<GameSaveData>(installed);future.progressionRulesVersion=2;before=JsonUtility.ToJson(future);
        HeroProgressionRules.Install(future);Check(before==JsonUtility.ToJson(future),"Future cohort was downgraded");
        string root=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"Low/DefaultCompany/InfiniteGacha/";
        var report=new List<string>();
        foreach(string name in new[]{"infinite_gacha_save.json","infinite_gacha_save.backup.json"})
        {
            string path=Path.Combine(root,name);if(!File.Exists(path))continue;
            var personal=JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));personal.Upgrade();before=Protected(personal);
            HeroProgressionRules.Install(personal);Check(before==Protected(personal),"Personal read-only clone lost progress");
            report.Add(name+": all campaign fields preserved; only progression metadata installed (read-only).");
        }
        Directory.CreateDirectory("Docs/0.60.0");File.WriteAllText("Docs/0.60.0/migration-readonly.txt",string.Join("\n",report));
    }
    static void Calibration()
    {
        var s=Fixture();var h=Reference("one-star");s.heroes.Add(h);HeroProgressionRules.Register(s,h);LevelTo(h,9);
        Check(h.heroClassName==HeroClassRules.NoviceName && h.strength==23 && h.intelligence==11 && h.resistance==21 && h.agility==21,"One-star level 9 calibration drift");
        LevelTo(h,10);CampaignRules.AddExperience(h,5000);Check(h.level==10,"One-star cap bypassed");
        s=Fixture();h=Reference("two-star",7,7,8,8);s.heroes.Add(h);HeroProgressionRules.Register(s,h);LevelTo(h,10);
        RankedMaterialRules.Add(s,RankedMaterialKind.AdvancementStoneLow,EquipmentRank.D,1,"Calibration");
        Check(NexusRules.Promote(s,h.instanceId,out string m),"Promotion calibration: "+m);Check(h.level==10,"Promotion reset level");LevelTo(h,15);
        Check(h.strength==35 && h.resistance==32 && h.intelligence==10 && h.agility==30 && h.experience==0 &&
            h.heroClassName==HeroClassRules.NoviceName && CampaignRules.ExperienceRequired(h)==120,"Strong two-star level 15 calibration drift");
        string[] names={"Compostura","Resistência à Dor","Sangue Frio","Instinto de Sobrevivência","Determinação Implacável","Leitura de terreno básica","Controle de distância básico"};
        h.abilities.Clear();h.skills.Clear();
        for(int i=0;i<names.Length;i++){HeroSkillRules.AddAbility(h,names[i],"Passiva","Calibration");h.abilities[h.abilities.Count-1].level=HeroBalanceRules.StrongTwoStarSkillLevels[i];}
        Check(HeroBalanceRules.MatchesStrongTwoStarReference(h),"Authored seven-skill reference snapshot not accepted");
        var report=new List<string>{"case,level,stars,str,int,vit,dex,xpRequired","novice,9,1,23,11,21,21,"+HeroBalanceRules.ExperienceRequired(9,1),"strong,15,2,35,10,32,30,120"};
        for(int level=10;level<19;level++)
        {
            var good=Reference("trained-"+level);good.starGrade=2;good.level=level;s.heroes.Add(good);HeroProgressionRules.Register(s,good);
            good.growthBiasStrength=20;int value=good.strength;CampaignRules.AddExperience(good,CampaignRules.ExperienceRequired(good));
            Check(good.strength-value>=5 && good.strength-value<=6,"Talented trained two-star should gain 5–6 in primary direction");
            good=Reference("untalented-"+level);good.starGrade=2;good.level=level;good.potential=20;s.heroes.Add(good);HeroProgressionRules.Register(s,good);
            good.growthBiasStrength=20;
            value=good.strength;CampaignRules.AddExperience(good,CampaignRules.ExperienceRequired(good));Check(good.strength-value>=0 && good.strength-value<=3,"Untalented growth exceeds 0–3");
        }
        LevelTo(h,20);CampaignRules.AddExperience(h,9999);Check(h.level==20,"Two-star cap bypassed");
        h.starGrade=7;h.level=98;h.experience=0;CampaignRules.AddExperience(h,999999);Check(h.level==99,"Maximum hero level is not 99");
        for(int stars=2;stars<=7;stars++)Check(HeroBalanceRules.ExperienceRequired(15,stars)>HeroBalanceRules.ExperienceRequired(15,stars-1),"Stars do not increase XP cost");
        Directory.CreateDirectory("Docs/0.60.0");File.WriteAllText("Docs/0.60.0/calibration.csv",string.Join("\n",report));
    }
    static void Conversion()
    {
        var s=Fixture();var h=s.heroes[0];h.equippedMainHandId=null;h.equippedOffHandId=null;h.equippedArmorId=null;h.storedSecondaryWeaponId=null;
        Check(!ConversionRules.Convert(s,h,false,out _),"Conversion without explicit confirmation");
        h.isFavorite=true;Check(!ConversionRules.Convert(s,h,true,out _),"Favorite converted");h.isFavorite=false;
        s.partyHeroIds.Add(h.instanceId);Check(!ConversionRules.Convert(s,h,true,out _),"Squad member converted");s.partyHeroIds.Clear();
        h.equippedMainHandId="sword";Check(!ConversionRules.Convert(s,h,true,out _),"Equipped hero converted");h.equippedMainHandId=null;
        int rng=s.randomState;Check(ConversionRules.Convert(s,h,true,out string m),"Conversion failed: "+m);
        Check(!s.heroes.Contains(h) && RankedMaterialRules.Count(s,RankedMaterialKind.SpiritStoneBasic,EquipmentRank.D)>0 && s.randomState==rng,"Conversion yield/RNG/removal incorrect");
        string before=JsonUtility.ToJson(s);Check(!ConversionRules.SynthesizeIntermediate(s,out _),"Incomplete recipe succeeded");Check(before==JsonUtility.ToJson(s),"Incomplete recipe partially consumed ingredients");
        RankedMaterialRules.Add(s,RankedMaterialKind.AdvancementStoneLow,EquipmentRank.D,1,"Test");
        Check(ConversionRules.SynthesizeIntermediate(s,out m),"Intermediate recipe: "+m);
        Check(RankedMaterialRules.Count(s,RankedMaterialKind.EvolutionStoneIntermediate,EquipmentRank.E)==1 &&
            RankedMaterialRules.Count(s,RankedMaterialKind.AdvancementStoneLow,EquipmentRank.F)==0,"Intermediate recipe did not consume/create exactly once");
        h=s.heroes[0];h.level=20;h.starGrade=2;h.potential=100;
        Check(NexusRules.Promote(s,h.instanceId,out m) && h.starGrade==3 && h.level==20 && HeroProgressionRules.ClassPending(h),"Two-to-three advancement failed: "+m);
        Check(RankedMaterialRules.Count(s,RankedMaterialKind.EvolutionStoneIntermediate,EquipmentRank.F)==0,"Promotion did not consume intermediate catalyst");
    }
}
