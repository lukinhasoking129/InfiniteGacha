using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V091DomainChecks
{
    static int checks;
    static string reportFolder="Docs/0.91.0";
    public static void RunPolishBatch(){reportFolder="Docs/0.91.1/LegacyRoster";RunBatch();}
    static void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
    public static GameSaveData Fixture(int count=50)
    {
        var save=V068DomainChecks.RosterFixture();save.heroes.Clear();foreach(var p in save.partyPresets)p.heroIds.Clear();
        var duties=(HeroSquadDuty[])Enum.GetValues(typeof(HeroSquadDuty));var races=(HeroRace[])Enum.GetValues(typeof(HeroRace));
        for(int i=0;i<count;i++)
        {
            var hero=V068DomainChecks.Hero("remake91_"+i,duties[i%duties.Length],races[i%races.Length]);
            hero.displayName=i==0 ? "Álvaro" : i==1 ? "CÉLIA" : "Herói "+i.ToString("D3");hero.level=i%40+1;hero.starGrade=i%7+1;
            hero.strength=10+i;hero.intelligence=11+i;hero.resistance=12+i;hero.agility=13+i;hero.maxHealth=hero.currentHealth=100;
            hero.weapon=i%2==0 ? HeroWeapon.Katana : HeroWeapon.Bow;hero.isFavorite=i%3==0;save.heroes.Add(hero);
            if(i<25)save.partyPresets[i/5].heroIds.Add(hero.instanceId);
        }
        save.partyHeroIds=save.partyPresets[0].heroIds;save.heroRosterPreferences=null;return save;
    }
    public static void RunBatch()
    {
        try
        {
            checks=0;var save=Fixture();var prefs=new HeroRosterPreferences();var query=new HeroRosterQuery();
            var dead=V068DomainChecks.Hero("dead",HeroSquadDuty.Support);dead.isAlive=false;save.heroes.Add(dead);
            string before=JsonUtility.ToJson(save);query.Fill(save.heroes,save,prefs);
            Check(query.LivingCount==50 && query.Results.Count==50 && !query.Results.Contains(dead),"Dead hero shown/living count");
            Check(query.Results.Take(25).All(h=>query.Team(h)>=0) && query.Results.Skip(25).All(h=>query.Team(h)<0),"Team grouping mixed");
            prefs.filter.search=" alvaro ";query.Fill(save.heroes,save,prefs);Check(query.Results.Single().displayName=="Álvaro","Accent/case search");
            prefs.filter.search="celia";query.Fill(save.heroes,save,prefs);Check(query.Results.Single().displayName=="CÉLIA","Uppercase accent search");prefs.filter.Clear();
            foreach(HeroSquadDuty duty in Enum.GetValues(typeof(HeroSquadDuty)))
            {prefs.filter.duty=(int)duty;query.Fill(save.heroes,save,prefs);Check(query.Results.Count>0 && query.Results.All(h=>h.squadDuty==duty && query.Team(h)>=0),"Duty "+duty);}
            prefs.filter.Clear();
            foreach(HeroRace race in Enum.GetValues(typeof(HeroRace)))
            {prefs.filter.race=(int)race;query.Fill(save.heroes,save,prefs);Check(query.Results.Count>0 && query.Results.All(h=>h.race==race),"Race "+race);}
            prefs.filter.Clear();prefs.filter.scope=RosterScope.Favorites;prefs.filter.family=(int)WeaponFamily.Sword;prefs.filter.team=0;
            query.Fill(save.heroes,save,prefs);Check(query.Results.Count>0 && query.Results.All(h=>h.isFavorite && query.Team(h)==0 && EquipmentTaxonomyRules.Family(h.weapon)==WeaponFamily.Sword),"Combined favorites/team/family");
            prefs.filter.Clear();prefs.grouping=RosterGrouping.None;
            foreach(RosterOrder order in Enum.GetValues(typeof(RosterOrder)))foreach(bool descending in new[]{false,true})
            {
                prefs.order=order;prefs.descending=descending;query.Fill(save.heroes,save,prefs);
                for(int i=1;i<query.Results.Count;i++)Check(query.Compare(query.Results[i-1],query.Results[i])<=0,"Order "+order);
            }
            var ill=save.heroes[2];ill.currentHealth=40;ill.fatigue=70;ill.deploymentRefusalActive=true;
            foreach(int condition in new[]{0,1,2}){prefs.filter.condition=condition;query.Fill(save.heroes,save,prefs);Check(query.Results.Contains(ill),"Condition filter");}
            ill.currentHealth=100;ill.fatigue=0;ill.deploymentRefusalActive=false;prefs.filter.Clear();
            Check(JsonUtility.ToJson(save)==before,"Query changed heroes/save/RNG");
            prefs.filter.heroClass="Novato";prefs.filter.stars=2;prefs.compact=true;prefs.size=2;
            Check(prefs.SaveView(" Minha equipe "),"Save view failed");prefs.RestoreDefault();prefs.LoadView(prefs.savedViews[0]);
            Check(prefs.filter.heroClass=="Novato" && prefs.filter.stars==2 && prefs.compact && prefs.size==2,"Saved view loses settings");
            Check(prefs.SaveView("Minha equipe") && prefs.savedViews.Count==1,"Same view name duplicates");
            var roundtrip=JsonUtility.FromJson<HeroRosterPreferences>(JsonUtility.ToJson(prefs));roundtrip.Normalize();Check(roundtrip.savedViews.Count==1 && roundtrip.filter.stars==2,"Preferences roundtrip");
            var old=JsonUtility.FromJson<GameSaveData>(before);Check(old.saveVersion==46 && old.heroes.Count==51 && old.gold==save.gold && old.randomState==save.randomState,"Previous save lost progress");
            old.heroRosterPreferences=roundtrip;var restored=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(old));
            Check(restored.heroRosterPreferences.filter.stars==2 && restored.heroes[0].instanceId==old.heroes[0].instanceId && restored.partyPresets[4].heroIds.SequenceEqual(old.partyPresets[4].heroIds),"Additive save roundtrip");
            var shell=JsonUtility.FromJson<HeroRosterPreferences>("{}");shell.Normalize();Check(shell.filter.team==-1 && shell.size==1 && shell.showClass,"Missing preference defaults");
            foreach(var entry in GameText.ReadDocument("pt-BR").entries.Where(e=>e.key.StartsWith("roster91.")))Check(GameText.HasKey(entry.key,"en"),"Missing EN "+entry.key);
            foreach(var hero in save.heroes.Where(h=>h.isAlive))
            {string portrait=HeroPortraitRevision.FileName(hero,true);hero.weapon=HeroWeapon.Crossbow;Check(HeroPortraitRevision.FileName(hero,true)==portrait,"Gear changed fixed portrait");}
            Benchmarks();
            Directory.CreateDirectory(reportFolder);File.WriteAllText(reportFolder+"/domain-result.txt","PASS "+checks+"\nRead-only query/preferences; not visual acceptance or player performance.");
            UnityEngine.Debug.Log("V091_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){UnityEngine.Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Benchmarks()
    {
        var csv=new List<string>{"heroes,implementation,iterations,elapsed_ms,allocated_bytes,scope"};
        foreach(int n in new[]{10,50,200,500})
        {
            var fixture=Fixture(n);var p=new HeroRosterPreferences();var q=new HeroRosterQuery();var rows=new List<HeroInstance>();
            for(int warm=0;warm<10;warm++){HeroRosterProjection.Fill(rows,fixture.heroes,fixture,-1,-1,2,"");q.Fill(fixture.heroes,fixture,p);}
            string before=JsonUtility.ToJson(fixture);
            foreach(bool current in new[]{false,true})
            {
                long probeStart=GC.GetAllocatedBytesForCurrentThread();var probe=new byte[4096];GC.KeepAlive(probe);
                bool allocationCounter=GC.GetAllocatedBytesForCurrentThread()-probeStart>=4096;
                long start=GC.GetAllocatedBytesForCurrentThread();var watch=Stopwatch.StartNew();
                for(int i=0;i<100;i++)if(current)q.Fill(fixture.heroes,fixture,p);else HeroRosterProjection.Fill(rows,fixture.heroes,fixture,-1,-1,2,"");
                watch.Stop();long bytes=GC.GetAllocatedBytesForCurrentThread()-start;
                csv.Add(n+","+(current ? "new" : "legacy")+",100,"+watch.Elapsed.TotalMilliseconds.ToString("F4",System.Globalization.CultureInfo.InvariantCulture)+","+(allocationCounter ? bytes.ToString() : "unavailable")+",query_only_not_UI");
            }
            Check(JsonUtility.ToJson(fixture)==before,"Benchmark fixture mutated");Check(rows.Count==q.Results.Count,"Lost heroes at "+n);
        }
        Directory.CreateDirectory(reportFolder);File.WriteAllLines(reportFolder+"/query-benchmark.csv",csv.ToArray());
    }
}
