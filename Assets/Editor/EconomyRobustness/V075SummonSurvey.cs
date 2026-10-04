using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>P21's isolated real GachaSystem, paired old/new streams, bounded batches.</summary>
public static class V075SummonSurvey
{
    public static void Run()
    {
        using (var context = new SimulationContext())
        using (var csv = new SimulationCsv("Docs/0.75.0/summon-coherence.csv", "altar", "samples", "incoherent_before", "incoherent_after", "rarity_changes", "rng_changes", "pity_changes", "point_budget_changes", "skill_count_changes", "magic_changes", "starting_item_count_changes", "featured"))
        using (var examples = new SimulationCsv("Docs/0.75.0/examples.csv", "altar", "seed", "stars", "role", "class_before", "class_after", "weapon_before", "weapon_after", "skills_before", "skills_after", "violations_before", "violations_after"))
        using (var bins = new SimulationCsv("Docs/0.75.0/rarity-bins.csv", "altar", "stars", "before", "after"))
        using (var groups = new SimulationCsv("Docs/0.75.0/archetype-coverage.csv", "altar", "role", "race", "samples", "incoherent"))
        foreach (SummonTier altar in Enum.GetValues(typeof(SummonTier)))
        {
            int beforeErrors=0, afterErrors=0, rarity=0, rng=0, pity=0, points=0, counts=0, magic=0, items=0, featured=0;
            int[] oldBins = new int[5], newBins = new int[5];
            var coverage = new Dictionary<string,int[]>(); int exampleCount=0;
            for (int n=0; n<1000; n++)
            {
                int seed=750100+n*997+(int)altar*101;
                var a=SimulationContext.Fresh(seed); a.highestTowerFloor=n%10*10;
                // Half grandfathered worlds, half current account-generated worlds,
                // including the actual P17 named banners rather than just legacy labels.
                if(n%2==0)WorldIdentityRules.InitializeNew(a,true);
                a.advancedPullsSinceLegendary=n%25==0?299:n%300;
                var b=UnityEngine.JsonUtility.FromJson<GameSaveData>(UnityEngine.JsonUtility.ToJson(a));
                context.Use(a,true,false); var old=context.Gacha.Pull(10,altar);
                context.Use(b,true,true); var current=context.Gacha.Pull(10,altar);
                V075DomainChecks.Check(old.Count==10 && current.Count==10,"Missing paired summon");
                for (int i=0;i<10;i++)
                {
                    var l=old[i];var r=current[i];var left=SummonCoherenceRules.Violations(l,altar,a);var right=SummonCoherenceRules.Violations(r,altar,b);
                    if(left.Count>0)beforeErrors++;if(right.Count>0)afterErrors++;
                    V075DomainChecks.Check(right.Count==0,"Incoherent "+altar+" seed="+seed+" "+r.role+" "+string.Join(";",right));
                    oldBins[l.starGrade-1]++;newBins[r.starGrade-1]++;
                    if(l.starGrade!=r.starGrade)rarity++;
                    if(l.strength+l.intelligence+l.resistance+l.agility!=r.strength+r.intelligence+r.resistance+r.agility)points++;
                    if(l.abilities.Count!=r.abilities.Count)counts++;
                    if((l.role==HeroRole.Arcanist)!=(r.role==HeroRole.Arcanist))magic++;
                    if(!string.IsNullOrEmpty(r.namedRoleId))featured++;
                    string key=r.role+"/"+r.race;if(!coverage.ContainsKey(key))coverage[key]=new int[2];coverage[key][0]++;if(right.Count>0)coverage[key][1]++;
                    if(exampleCount<12 && left.Count>0 && l.starGrade>=3)
                    {examples.Row(altar,seed,l.starGrade,l.role,l.heroClassName,r.heroClassName,l.weapon,r.weapon,string.Join(";",l.skills),string.Join(";",r.skills),string.Join(";",left),string.Join(";",right));exampleCount++;}
                }
                if(a.randomState!=b.randomState)rng++;if(a.advancedPullsSinceLegendary!=b.advancedPullsSinceLegendary || a.pullsSinceLastLegendary!=b.pullsSinceLastLegendary)pity++;
                if(a.equipmentInventory.Count!=b.equipmentInventory.Count)items++;
            }
            csv.Row(altar,10000,beforeErrors,afterErrors,rarity,rng,pity,points,counts,magic,items,featured);
            for(int i=0;i<5;i++)bins.Row(altar,i+1,oldBins[i],newBins[i]);
            foreach(var entry in coverage.OrderBy(x=>x.Key)) {var key=entry.Key.Split('/');groups.Row(altar,key[0],key[1],entry.Value[0],entry.Value[1]);}
            V075DomainChecks.Check(afterErrors+rarity+rng+pity+points+counts+magic+items==0,"Paired invariants changed "+altar);
            if(altar!=SummonTier.Standard)V075DomainChecks.Check(featured>0,"Named banners not sampled "+altar);
        }
    }
}
