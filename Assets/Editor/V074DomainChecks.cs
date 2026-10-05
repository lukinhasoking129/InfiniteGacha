using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEditor;

public static class V074DomainChecks
{
    static int checks;
    public static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static HeroInstance Hero(int seed,bool compose=false)=>new HeroInstance{instanceId="test-"+seed,displayName="Reference",visualSeed=seed,
        compositionVersion=compose?1:0,starGrade=2,gender=HeroGender.Masculino,role=HeroRole.Vanguard,weapon=HeroWeapon.Sword,offHandWeapon=HeroWeapon.Shield,
        profession="Carpinteiro",isAlive=true,strength=20,intelligence=10,resistance=15,agility=15,currentHealth=100,maxHealth=100,skillGenerationVersion=HeroSkillRules.CurrentVersion};
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated session required");
            checks=0;Directory.CreateDirectory("Docs/0.74.0");V074ContentValidation.Validate();
            Identity();Skills();Keepsakes();LegacyAndPresentation();
            ProductionRolls();
            V074CollisionSurvey.Run();
            File.WriteAllText("Docs/0.74.0/domain-result.txt","PASS "+checks+"\nNo GPU used. Collision survey is seeded, not a human perception study.\n");
            Debug.Log("V074_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Identity()
    {
        for(int seed=1;seed<=120;seed++)
        {
            var old=WorldIdentityRules.Generate(seed);var world=WorldIdentityRules.Generate(seed,true);
            Check(world.generatorVersion==2&&JsonUtility.ToJson(world)==JsonUtility.ToJson(WorldIdentityRules.Generate(seed,true)),"World determinism");
            Check(old.generatorVersion==1&&old.themeId==world.themeId&&old.difficulty==world.difficulty&&old.specialCadence==world.specialCadence,"Mechanics reshuffled by names");
            Check(new[]{world.city,world.bridge,world.plaza,world.kingdom}.Distinct().Count()==4&&world.factions.Select(f=>f.name).Distinct().Count()==3,"Local place duplication");
            Check(WorldStoryRules.MissionIdentity("world-v1/"+seed+"/test").worldName==old.worldName&&WorldStoryRules.MissionIdentity("world-v2/"+seed+"/test").worldName==world.worldName,"Versioned replay world cache");
            var oldBoss=TowerChallengeRules.GenerateBoss(seed);var boss=TowerChallengeRules.GenerateBoss(seed,true);
            Check(oldBoss.health==boss.health&&oldBoss.attack==boss.attack&&oldBoss.visualSeed==boss.visualSeed&&oldBoss.formId==boss.formId&&oldBoss.skillId==boss.skillId,"Boss mechanics changed by name");
        }
        var names=new List<HeroInstance>();
        for(int i=0;i<1000;i++){var h=Hero(i,true);ComposedIdentityRules.AvoidRepeatedName(h,names,771);names.Add(h);}
        Check(names.Select(h=>h.displayName).Distinct().Count()==1000,"Repeated roster name");
        var a=Hero(7);ComposedIdentityRules.Install(a,null);string frozen=JsonUtility.ToJson(a);ComposedIdentityRules.Install(a,null);
        Check(frozen==JsonUtility.ToJson(a)&&a.background.Contains(a.profession)&&a.appearance.Contains("Rosto"),"Identity/appearance consistency or reinstall");
        var featured=Hero(8);featured.namedRoleId="test-role";featured.displayName="Canonical banner";featured.background="Authored role story";ComposedIdentityRules.Install(featured,null);
        Check(featured.displayName=="Canonical banner"&&ComposedIdentityRules.Prose(featured,"background",true)=="Authored role story","Featured role overwritten");
        GameText.SetLocale("en",false);Check(ComposedIdentityRules.Prose(a,"motivation").StartsWith("Wants"),"Composed personality localization");GameText.SetLocale("pt-BR",false);
        var definition=ScriptableObject.CreateInstance<CharacterData>();definition.characterId="composition-test";definition.rarity=Rarity.Uncommon;
        for(int seed=1;seed<=100;seed++)
        {
            var left=new DeterministicRandom(seed);var right=new DeterministicRandom(seed);
            var legacy=new ProceduralHeroGenerator(left).Generate(definition,seed);var composed=new ProceduralHeroGenerator(right).Generate(definition,seed,SummonTier.Standard,true);
            Check(left.State==right.State&&legacy.strength==composed.strength&&legacy.potential==composed.potential&&legacy.visualSeed==composed.visualSeed,"Composition consumed RNG or changed rolls");
        }
        UnityEngine.Object.DestroyImmediate(definition);
    }
    static void Skills()
    {
        Check(!ComposedSkillRules.Compatible(new[]{"fire"},new[]{"water"})&&!ComposedSkillRules.Compatible(new[]{"fury"},new[]{"sanity"}),"Opposites combined");
        Check(ComposedSkillRules.Compatible(new[]{"sword"},new[]{"shield"})&&ComposedSkillRules.Compatible(new[]{"hunting"},new[]{"gathering"})&&ComposedSkillRules.Compatible(new[]{"arcane"},new[]{"leadership"}),"General effect-group synergy missing");
        Check(!ComposedSkillRules.Compatible(new[]{"axe"},new[]{"sword"}),"Mutually exclusive weapons combined");
        var sword=ComposedSkillRules.Generate(1,"requirement-test",new[]{"sword"},true);
        Check(ComposedSkillRules.Requirements(sword,HeroWeapon.None,HeroWeapon.None)&&!ComposedSkillRules.Requirements(sword,HeroWeapon.None,HeroWeapon.None,false),"Emergency unarmed treated as mission-loaned sword");
        for(int seed=1;seed<=80;seed++)
        {
            var h=Hero(seed,true);HeroSkillRules.Ensure(h);h.abilities.Clear();h.skills.Clear();
            HeroSkillRules.AddAbility(h,"Proficiência em espada básica","Técnica","");HeroSkillRules.AddAbility(h,"Proficiência em escudo básica","Técnica","");
            Check(SkillCombinationRules.TryCombineAll(h,out _),"New composition failed");var s=h.abilities.Single();
            Check(s.composition?.version==1&&s.fusionDepth==1&&HeroSkillRules.HasLearnedAbility(h,"Proficiência em espada básica"),"Sources not consumed/remembered");
            var baseStats=new HeroCombatStats{attack=10,defense=10,focus=10,range=2,speed=3,attackInterval=1};var improved=baseStats;
            HeroSkillRules.ApplyPassiveCombatEffects(h,ref improved);Check(improved.attack>10&&improved.defense>10,"No real passive effect");
            h.offHandWeapon=HeroWeapon.None;improved=baseStats;HeroSkillRules.ApplyPassiveCombatEffects(h,ref improved);Check(improved.attack==10&&improved.defense==10,"Requirement ignored");h.offHandWeapon=HeroWeapon.Shield;
            string before=JsonUtility.ToJson(h);HeroSkillRules.Ensure(h);Check(before==JsonUtility.ToJson(h),"Ensure rerolled composed skill");
            var restored=JsonUtility.FromJson<HeroInstance>(before);Check(restored.abilities[0].composition.version==1&&!SkillCombinationRules.TryCombineAll(restored,out _),"Reload/refusion loop");
            Check(s.description.Contains("ataque +")&&s.description.Contains("defesa +"),"Generic description");
        }
        var deep=Hero(74089,true);HeroSkillRules.Ensure(deep);deep.abilities.Clear();deep.skills.Clear();
        HeroSkillRules.AddAbility(deep,"Proficiência em espada básica","Técnica","");HeroSkillRules.AddAbility(deep,"Proficiência em escudo básica","Técnica","");
        Check(SkillCombinationRules.TryCombineAll(deep,out _),"Depth 1 fusion");
        foreach(string basis in new[]{"Esgrima de duelo básica","Mobilidade básica"})
        {HeroSkillRules.AddAbility(deep,basis,"Técnica","");Check(SkillCombinationRules.TryCombineAll(deep,out _)&&deep.abilities.Count==1&&HeroSkillRules.HasLearnedAbility(deep,basis),"Multi-tag composition consumed/remembered sources");}
        Check(deep.abilities[0].fusionDepth==3&&deep.abilities[0].composition.tags.Length>=4,"Generic composition did not grow beyond pairs");
        HeroSkillRules.AddAbility(deep,"Precisão básica","Técnica","");Check(!SkillCombinationRules.TryCombineAll(deep,out _),"Depth budget ignored");
        ActiveEffect();
    }
    static void ActiveEffect()
    {
        var original=MissionSimulation.Create(new List<HeroInstance>{Hero(74091)},74091,1,V059DomainChecks.Fixture());
        var variant=JsonUtility.FromJson<MissionRun>(JsonUtility.ToJson(original));
        foreach(var run in new[]{original,variant})
        {run.heroes[0].role=HeroRole.Duelist;run.heroes[0].hasAbility=true;run.heroes[0].mana=100;run.heroes[0].energy=100;run.heroes[0].skillCooldown=0;run.enemies[0].hp=run.enemies[0].maxHp=10000;run.enemies[0].defense=0;run.enemies[0].x=run.heroes[0].x;run.enemies[0].z=run.heroes[0].z;}
        var caster=variant.heroes[0];int attack=caster.attack,focus=caster.focus;
        caster.composedAbility=ComposedSkillRules.Generate(74091,"active-test",new[]{"sword","precision"},true);caster.composedAbilityLevel=1;
        var method=typeof(MissionSimulation).GetMethod("UseSkill",BindingFlags.Static|BindingFlags.NonPublic);
        method.Invoke(null,new object[]{original,original.heroes[0],original.enemies[0]});method.Invoke(null,new object[]{variant,caster,variant.enemies[0]});
        Check(variant.enemies[0].hp<original.enemies[0].hp,"Composed active did not increase actual damage");
        Check(caster.attack==attack&&caster.focus==focus&&caster.skillCooldown>0,"Active modifiers leaked beyond execution or skipped resource");
        int hash=MissionReplayRules.Checksum(variant);caster.composedAbility.attack++;
        Check(hash!=MissionReplayRules.Checksum(variant),"New payload omitted from replay checksum");
    }
    static void Keepsakes()
    {
        var h=Hero(17,true);var record=new HeroMemorialRecord{name="Fixed owner"};MemorialRelicRules.Generate(record,h);
        var duplicate=new HeroMemorialRecord{name="Fixed owner"};MemorialRelicRules.Generate(duplicate,h);
        Check(JsonUtility.ToJson(record)==JsonUtility.ToJson(duplicate)&&record.relicCompositionVersion==1,"Relic not deterministic");
        var old=new HeroMemorialRecord{name="Fixed owner"};MemorialRelicRules.Generate(old,Hero(17));Check(old.relicCompositionVersion==0,"Legacy relic rewritten");
        GameText.SetLocale("en",false);Check(ComposedKeepsakeRules.Name(record).Contains("mark"),"Relic localization");GameText.SetLocale("pt-BR",false);
        var a=V059DomainChecks.Fixture();var b=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(a));a.gold=b.gold=100000;
        Check(EquipmentGachaRules.Pull(a,10,out var oldItems,out _),"Legacy item pulls");Check(EquipmentGachaRules.Pull(b,10,out var newItems,out _,true),"New item pulls");
        for(int i=0;i<10;i++)Check(oldItems[i].rank==newItems[i].rank&&oldItems[i].appearanceSeed==newItems[i].appearanceSeed&&newItems[i].compositionVersion==1&&newItems[i].displayName!=oldItems[i].displayName,"Item composition changed quality/seed");
        Check(a.equipmentRandomState==b.equipmentRandomState&&a.gold==b.gold,"Equipment RNG changed");
    }
    static void ProductionRolls()
    {
        using(var context=new SimulationContext())
        using(var csv=new SimulationCsv("Docs/0.74.0/summon-rolls.csv","altar","pulls","stats_changed","rarities_changed","rng_changed","gold_changed","gems_changed"))
        foreach(SummonTier altar in new[]{SummonTier.Standard,SummonTier.Advanced,SummonTier.Premium})
        {
            int changed=0,rarities=0,rngChanged=0,gold=0,gems=0;
            for(int seed=1;seed<=100;seed++)
            {
                var a=SimulationContext.Fresh(74001+seed);a.gold=a.gems=100000;var b=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(a));
                context.Use(a,false);var old=context.Gacha.Pull(10,altar);context.Use(b,true);var current=context.Gacha.Pull(10,altar);
                Check(old.Count==current.Count&&current.Count==10,"Summon amount changed");
                for(int i=0;i<old.Count;i++)
                {
                    var left=old[i];var right=current[i];if(left.starGrade!=right.starGrade)rarities++;
                    if(left.strength!=right.strength||left.intelligence!=right.intelligence||left.resistance!=right.resistance||left.agility!=right.agility||left.potential!=right.potential)changed++;
                }
                if(a.randomState!=b.randomState)rngChanged++;if(a.gold!=b.gold)gold++;if(a.gems!=b.gems)gems++;
            }
            csv.Row(altar,1000,changed,rarities,rngChanged,gold,gems);
            Check(changed+rarities+rngChanged+gold+gems==0,"Production altar rolls/cost changed "+altar);
        }
    }
    static void LegacyAndPresentation()
    {
        string raw=JsonUtility.ToJson(new MissionRun{heroes=new List<CombatUnit>{new CombatUnit()}});
        string canonical=MissionSimulation.LegacyCompositionJson(raw);
        Check(!canonical.Contains("composedAbility"),"Legacy fields not stripped");
        var save=V059DomainChecks.Fixture();int rng=save.randomState;string before=JsonUtility.ToJson(save);
        CampaignEventText.Present(save,null,CampaignEventText.Source("found",save,Hero(9),GameText.Arg("count",2)));
        Check(before==JsonUtility.ToJson(save)&&save.randomState==rng,"Presentation changed state");
        string path=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+"Low/DefaultCompany/InfiniteGacha/infinite_gacha_save.json";
        if(File.Exists(path))
        {
            string bytes=File.ReadAllText(path);var personal=JsonUtility.FromJson<GameSaveData>(bytes);
            var names=personal.heroes.Select(h=>h.displayName).ToArray();var equipment=personal.equipmentInventory.Select(i=>i.displayName).ToArray();
            var cohorts=personal.heroes.Select(h=>h.compositionVersion).ToArray();int generatorVersion=personal.worldIdentity?.generatorVersion??0;
            personal.Upgrade();Check(names.SequenceEqual(personal.heroes.Select(h=>h.displayName))&&equipment.SequenceEqual(personal.equipmentInventory.Select(i=>i.displayName)),"Migration renamed saved content");
            Check(cohorts.SequenceEqual(personal.heroes.Select(h=>h.compositionVersion))&&(generatorVersion==0||personal.worldIdentity.generatorVersion==generatorVersion)&&GameSaveData.LatestVersion==46,"Saved cohorts/schema changed");
            using(var csv=new SimulationCsv("Docs/0.74.0/personal-replays.csv","id","finished","matches_recorded","expected","actual","ticks"))
            foreach(var replay in personal.missionReplays)
            {
                var playback=MissionReplayRules.CreatePlayback(replay,out var cursor,out _);if(playback==null)continue;int ticks=0;
                while(MissionReplayRules.StepPlayback(playback,cursor)&&ticks++<100000){}
                csv.Row(replay.replayId,cursor.finished,cursor.checksumMatches,replay.finalChecksum,MissionReplayRules.Checksum(playback),ticks);
                Check(cursor.finished,"Personal replay did not finish "+replay.replayId);
            }
            Check(File.ReadAllText(path)==bytes,"Personal save modified");
        }
    }
}
