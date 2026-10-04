using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;

/// Duplicate draws/N and same-result pairs in non-overlapping groups of ten.
/// No hero ids, owner names or seeds are counted as visible variety.
public static class V074CollisionSurvey
{
    const int N=5000;
    public static void Run()
    {
        using(var csv=new SimulationCsv("Docs/0.74.0/collisions.csv","system","cohort","samples","unique","repeat_draws_percent","neighbor_pairs_percent","neighbors"))
        {
            foreach(HeroRace race in Enum.GetValues(typeof(HeroRace)))
            {
                var culture=WorldContent.Culture(race);var rng=ComposedIdentityRules.Channel(74001,"survey-names/"+race);
                Measure(csv,"person/"+race,"v1",Enumerable.Range(0,N).Select(i=>rng.Pick(culture.givenNames)+" "+rng.Pick(culture.familyNames)));
                Measure(csv,"person/"+race,"v2",Enumerable.Range(0,N).Select(i=>ComposedIdentityRules.Name(unchecked(74001+i*104729),race)));
            }
            foreach(bool compose in new[]{false,true})
            {
                string cohort=compose?"v2":"v1";
                Measure(csv,"world",cohort,Enumerable.Range(0,N).Select(i=>WorldIdentityRules.Generate(74001+i*97,compose).worldName));
                Measure(csv,"place",cohort,Enumerable.Range(0,N).Select(i=>WorldIdentityRules.Generate(74001+i*97,compose).city));
                Measure(csv,"faction",cohort,Enumerable.Range(0,N).Select(i=>WorldIdentityRules.Generate(74001+i*97,compose).factions[0].name));
                Measure(csv,"pantheon",cohort,Enumerable.Range(0,N).Select(i=>WorldIdentityRules.Generate(74001+i*97,compose).pantheon));
                Measure(csv,"floor20-boss-name",cohort,Enumerable.Range(0,N).Select(i=>TowerChallengeRules.GenerateBoss(74001+i*97,compose).name));
                // Same profession/owner/weapon in every trial, not fake uniqueness from names.
                var records=new List<HeroMemorialRecord>();
                for(int i=0;i<N;i++){var h=V074DomainChecks.Hero(74001+i*97,compose);h.displayName="Fixed owner";var r=new HeroMemorialRecord{name=h.displayName};MemorialRelicRules.Generate(r,h);records.Add(r);}
                Measure(csv,"relic-name",cohort,records.Select(r=>r.relicName));
                Measure(csv,"relic-full-text",cohort,records.Select(r=>r.relicName+"/"+r.relicDescription));
                Measure(csv,"event-structure",cohort,Enumerable.Range(0,N).Select(i=>compose?ComposedEventText.Wrap(74001+i*97,"Fixed semantic core",true):"Fixed semantic core"));
            }
            // Existing kit: measure both exact and coarser silhouette/palette keys.
            var profiles=Enumerable.Range(0,N).Select(i=>CharacterVisualProfile.Create(74001+i*97,HeroGender.Masculino,HeroRole.Vanguard,2)).ToArray();
            Measure(csv,"appearance-full","unchanged",profiles.Select(p=>p.Signature));
            Measure(csv,"appearance-coarse","unchanged",profiles.Select(p=>p.face+"/"+p.bodyShape+"/"+p.hair+"/"+p.top+"/"+p.bottom+"/"+p.boots+"/"+p.skinIndex+"/"+p.hairIndex));
            Measure(csv,"appearance-modules-no-palette","unchanged",profiles.Select(p=>p.face+"/"+p.bodyShape+"/"+p.hair+"/"+p.top+"/"+p.bottom+"/"+p.boots));
            var recipes=SkillCombinationRules.All.ToArray();
            var recipeRng=ComposedIdentityRules.Channel(74001,"survey-recipes");
            var oldNames=new List<string>();var names=new List<string>();var mechanics=new List<string>();var effectiveStats=new List<string>();
            for(int i=0;i<N;i++)
            {
                var recipe=recipeRng.Pick(recipes);oldNames.Add(recipe.resultName);
                string[] tags=new[]{recipe.firstTag,recipe.secondTag}.Distinct().OrderBy(t=>t,StringComparer.Ordinal).ToArray();
                var e=ComposedSkillRules.Generate(74001+i*97,recipe.id,tags,false);names.Add(ComposedSkillRules.Name(e));mechanics.Add(ComposedSkillRules.MechanicalSignature(e));
                // Cosmetic/element tags need not imply different numerical gameplay.
                // Hold level/action constant; compare ONLY applied stats and weapon requirements.
                var projection=JsonUtility.FromJson<ComposedSkillEffect>(JsonUtility.ToJson(e));
                projection.tags=e.tags.Where(t=>new[]{"sword","spear","dagger","axe","impact","staff","ranged","shield"}.Contains(t)).ToArray();
                effectiveStats.Add(ComposedSkillRules.MechanicalSignature(projection));
            }
            Measure(csv,"skill-visible","v1",oldNames);Measure(csv,"skill-visible","v2",names);Measure(csv,"skill-mechanical","v2",mechanics);
            Measure(csv,"skill-stats-requirements","v2",effectiveStats);
            // Constant raw pair: its finite, honest collision rate is also published.
            Measure(csv,"skill-sword-shield","v2",Enumerable.Range(0,N).Select(i=>ComposedSkillRules.Name(ComposedSkillRules.Generate(74001+i*97,"sword-shield",new[]{"sword","shield"},false))));
            PeopleAndItems(csv);
        }
        Inventory();
    }
    static void PeopleAndItems(SimulationCsv csv)
    {
        var definition=ScriptableObject.CreateInstance<CharacterData>();definition.characterId="survey-civil";definition.rarity=Rarity.Uncommon;
        var oldPeople=new List<HeroInstance>();var people=new List<HeroInstance>();
        for(int i=0;i<N;i++)
        {
            int seed=74001+i*97;
            oldPeople.Add(new ProceduralHeroGenerator(new DeterministicRandom(seed)).Generate(definition,i));
            people.Add(new ProceduralHeroGenerator(new DeterministicRandom(seed)).Generate(definition,i,SummonTier.Standard,true));
        }
        foreach(string part in new[]{"goal","habit","fear","motivation","background"})
        {
            Measure(csv,"personality/"+part,"v1",oldPeople.Select(h=>ComposedIdentityRules.Prose(h,part,true)));
            Measure(csv,"personality/"+part,"v2",people.Select(h=>ComposedIdentityRules.Prose(h,part,true)));
        }
        UnityEngine.Object.DestroyImmediate(definition);
        var circles=new[]{"Sobreviventes da mesma noite","Companheiros de origem","Juramento antigo","Laços antes do Nexus","Caravana perdida"};
        var circleRng=ComposedIdentityRules.Channel(74001,"survey-circle");var drawn=Enumerable.Range(0,N).Select(i=>circleRng.Pick(circles)).ToArray();
        Measure(csv,"relationship-circle","v1",drawn);
        Measure(csv,"relationship-circle","v2",Enumerable.Range(0,N).Select(i=>ComposedIdentityRules.CircleName(drawn[i],74001+i*97,HeroRace.Human)));
        var oldItems=new List<EquipmentInstance>();var items=new List<EquipmentInstance>();
        var a=V059DomainChecks.Fixture();var b=V059DomainChecks.Fixture();
        for(int i=0;i<N;i++)
        {
            int seed=74001+i*97;
            oldItems.Add(EquipmentGachaRules.CreateCraftedItem(a,EquipmentKind.Weapon,HeroWeapon.Sword,HeroArmor.None,EquipmentRank.D,EquipmentRankModifier.Standard,seed,"Fixed artisan","Good"));
            items.Add(EquipmentGachaRules.CreateCraftedItem(b,EquipmentKind.Weapon,HeroWeapon.Sword,HeroArmor.None,EquipmentRank.D,EquipmentRankModifier.Standard,seed,"Fixed artisan","Good",compose:true));
        }
        Measure(csv,"crafted-sword-D/name","v1",oldItems.Select(i=>i.displayName));Measure(csv,"crafted-sword-D/name","v2",items.Select(i=>i.displayName));
        Measure(csv,"crafted-sword-D/text","v1",oldItems.Select(i=>i.displayName+"/"+i.description));Measure(csv,"crafted-sword-D/text","v2",items.Select(i=>i.displayName+"/"+i.description));
    }
    static void Measure(SimulationCsv csv,string system,string cohort,IEnumerable<string> sequence)
    {
        var values=sequence.ToArray();int unique=values.Distinct(StringComparer.Ordinal).Count(),same=0,pairs=0;
        for(int start=0;start<values.Length;start+=10)for(int i=start;i<Math.Min(values.Length,start+10);i++)for(int j=i+1;j<Math.Min(values.Length,start+10);j++){pairs++;if(values[i]==values[j])same++;}
        csv.Row(system,cohort,values.Length,unique,100d*(values.Length-unique)/values.Length,100d*same/pairs,10);
        V074DomainChecks.Check(values.Length==N&&unique>0,"Empty collision sample "+system);
        if(cohort=="v2")V074DomainChecks.Check(100d*same/pairs<=.5,"Local collision budget exceeded "+system);
    }
    static void Inventory()
    {
        using(var csv=new SimulationCsv("Docs/0.74.0/bank-inventory.csv","system","old_size","new_cartesian_upper_bound","classification","source"))
        {
            var d=CompositionContent.Data;var w=WorldContent.Generation;
            foreach(var culture in w.cultures)
            {
                var phonetics=Array.Find(d.dialects,x=>x.race==(int)culture.race);long words=(long)phonetics.onsets.Length*d.vowels.Length*phonetics.endings.Length;
                csv.Row("names/"+culture.id,culture.givenNames.Length*culture.familyNames.Length,words*words*d.familyParticles.Length,"expanded; upper bound before phonetic collisions","WorldIdentityRules/ComposedIdentityRules");
            }
            csv.Row("legacy-person-name",40*40+40*40+24*40,720L*720*8,"expanded new people only","ProceduralHeroGenerator");
            csv.Row("world",w.worldPrefixes.Length*w.worldSuffixes.Length,720L*d.worldTitles.Length*d.worldQualifiers.Length,"expanded","world-generation-v1/composition");
            csv.Row("place",w.placePrefixes.Length*w.placeSuffixes.Length,720L*720,"expanded","WorldIdentityRules");
            csv.Row("faction",w.factionPrefixes.Length*w.factionSuffixes.Length,720L*720*d.factionOrders.Length,"expanded","WorldIdentityRules");
            csv.Row("pantheon",w.pantheons.Length,720L*720*w.pantheons.Length,"expanded title/place","WorldIdentityRules");
            csv.Row("floor20-boss-name",TowerChallengeContent.Data.bossPrefixes.Length*TowerChallengeContent.Data.bossEpithets.Length,720L*720*TowerChallengeContent.Data.bossEpithets.Length,"expanded; forms/skills/weaknesses unchanged","TowerChallengeRules");
            csv.Row("motivation",6,8*8*8,"expanded constrained prose","HeroIdentityRules/ComposedIdentityRules");
            csv.Row("personal-goal",6,8*8*8,"expanded constrained prose","HeroIdentityRules/ComposedIdentityRules");
            csv.Row("habit",8,8*8*8,"expanded base habit/context/method","HeroIdentityRules/ComposedIdentityRules");
            csv.Row("fear",6,6*8*8,"expanded base fear/context/method","HeroIdentityRules/ComposedIdentityRules");
            csv.Row("relationship-circle",5,5L*720*720*8,"expanded; circle identity and synergy unchanged","HeroRelationshipRules");
            csv.Row("relic",8,8L*720*8*8*8,"expanded symbolic text; 3D relic models not added","MemorialRelicRules");
            csv.Row("skill-named-recipes",SkillCombinationRules.All.Count,(long)SkillCombinationRules.All.Count*d.intensities.Length*d.skillForms.Length*d.skillCadences.Length,"upper bound per named pair; many mechanical equivalences","SkillCombinationRules/ComposedSkillRules");
            csv.Row("skill-tags",d.effectTags.Length,Math.Pow(2,d.effectTags.Length),"not all subsets legal/reachable; depth and opposition bounds retained","skill-tags/composition");
            csv.Row("event-structure-per-template",1,8*8*8,"presentation-only; coherent core remains fixed","CampaignEventText/ComposedEventText");
            csv.Row("appearance-discrete-per-cohort",6L*8*6*10*6*3*6*6*3,6L*8*6*10*6*3*6*6*3,"already compositional; no art changes; role/gender/rarity held constant","CharacterVisualProfile");
            csv.Row("item-name-per-base",10,10L*720*720,"expanded two-word identity; material/model/effect unchanged","EquipmentGachaRules");
            foreach(string file in new[]{"materials","equipment-taxonomy","hero-classes","mission-content","balance","buildings"})
            {
                var asset=UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Content/v1/"+file+".json");
                csv.Row(file,"see catalog-bank-counts.csv","unchanged ontology","mechanical categories are not interchangeable cosmetic variations",asset.name);
            }
        }
    }
}
