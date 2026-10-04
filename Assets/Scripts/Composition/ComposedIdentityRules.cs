using System;
using System.Collections.Generic;

public static class ComposedIdentityRules
{
    public const int Version = 1;
    public static DeterministicRandom Channel(int seed, string domain)
        => new DeterministicRandom(unchecked(seed ^ WorldIdentityRules.Hash("composition-v1/" + domain)));
    public static string Word(DeterministicRandom rng, HeroRace race)
    {
        var d = Array.Find(CompositionContent.Data.dialects, x => x.race == (int)race);
        if (d == null) throw new InvalidOperationException("Missing phonetic dialect " + race);
        string value = rng.Pick(d.onsets) + rng.Pick(CompositionContent.Data.vowels) + rng.Pick(d.endings);
        return char.ToUpperInvariant(value[0]) + value.Substring(1);
    }
    public static string Name(int seed, HeroRace race, int attempt = 0)
    {
        var rng = Channel(unchecked(seed + attempt * 104729), "person/" + (int)race);
        return Word(rng, race) + " " + Word(rng, race) + rng.Pick(CompositionContent.Data.familyParticles);
    }
    public static void Install(HeroInstance hero, GameSaveData save)
    {
        if (hero == null || hero.compositionVersion != 0) return;
        hero.compositionVersion = Version;
        int seed = unchecked(hero.visualSeed ^ WorldIdentityRules.Hash(hero.instanceId) ^ (save?.worldSeed ?? 0));
        if(string.IsNullOrEmpty(hero.namedRoleId))hero.displayName = Name(seed, hero.race);
        var rng = Channel(seed, "personality"); var d = CompositionContent.Data;
        hero.composedPersonality=new ComposedPersonality {version=1,goal=rng.Pick(d.personalGoals),method=rng.Pick(d.personalMethods),reason=rng.Pick(d.personalReasons),
            goalMethod=rng.Pick(d.personalMethods),goalReason=rng.Pick(d.personalReasons),habit=hero.quirk??"",fear=hero.fear??"",
            habitContext=rng.Pick(d.personalContexts),habitMethod=rng.Pick(d.personalMethods),fearContext=rng.Pick(d.personalContexts),fearMethod=rng.Pick(d.personalMethods)};
        hero.motivation=Prose(hero,"motivation",true);hero.personalGoal=Prose(hero,"goal",true);
        hero.quirk=Prose(hero,"habit",true);hero.fear=Prose(hero,"fear",true);
        if(string.IsNullOrEmpty(hero.namedRoleId))hero.background=Prose(hero,"background",true);
        // Physical description remains sourced from the actual modular profile.
        hero.appearance = HeroIdentityRules.AppearanceFor(hero);
    }
    public static string Prose(HeroInstance hero,string part,bool source=false)
    {
        var p=hero.composedPersonality;
        Func<string,string> literal=s=>source?s:GameText.LocalizeLiteral(s??"");
        if(part=="background"&&!string.IsNullOrEmpty(hero.namedRoleId))return literal(hero.background);
        if(p==null||p.version<=0)return literal(part=="goal"?hero.personalGoal:part=="habit"?hero.quirk:part=="fear"?hero.fear:part=="background"?hero.background:hero.motivation);
        Func<string,string,string> label=(kind,id)=>CompositionContent.Text(kind+"."+id,source);
        if(part=="background")return CompositionContent.Text(part,source,GameText.Arg("profession",literal(hero.profession)),GameText.Arg("origin",literal(hero.origin)),GameText.Arg("motivation",Prose(hero,"motivation",source)));
        if(part=="habit"||part=="fear")return CompositionContent.Text(part,source,GameText.Arg(part,literal(part=="habit"?p.habit:p.fear)),
            GameText.Arg("context",label("context",part=="habit"?p.habitContext:p.fearContext)),GameText.Arg("method",label("method",part=="habit"?p.habitMethod:p.fearMethod)));
        return CompositionContent.Text(part,source,GameText.Arg("goal",label("goal",p.goal)),GameText.Arg("method",label("method",part=="goal"?p.goalMethod:p.method)),GameText.Arg("reason",label("reason",part=="goal"?p.goalReason:p.reason)));
    }
    public static string CircleName(string basis,int seed,HeroRace race)
    {
        var rng=Channel(seed,"circle");
        return CompositionContent.Text("circle",true,GameText.Arg("base",basis),GameText.Arg("place",Word(rng,race)+" "+Word(rng,race)),
            GameText.Arg("promise",CompositionContent.Text("promise."+rng.Pick(CompositionContent.Data.relicPromises))));
    }
    public static void AvoidRepeatedName(HeroInstance hero, IList<HeroInstance> roster, int worldSeed)
    {
        int seed = unchecked(hero.visualSeed ^ WorldIdentityRules.Hash(hero.instanceId) ^ worldSeed);
        for (int attempt = 0; attempt < 8192; attempt++)
        {
            string name = Name(seed, hero.race, attempt); bool used = false;
            foreach (var other in roster) if (other != null && string.Equals(other.displayName,name,StringComparison.OrdinalIgnoreCase)) { used=true; break; }
            if (!used) { hero.displayName=name; return; }
        }
        // Explicit failure beats silent duplicate/numeric suffixes; capacity is far above roster limits.
        throw new InvalidOperationException("Phonetic name space exhausted");
    }
    public static void ComposeWorld(WorldIdentity world)
    {
        var rng = Channel(world.seed, "world"); var d = CompositionContent.Data;
        world.generatorVersion = 2;
        world.worldName = CompositionContent.Text("world", true, GameText.Arg("title", CompositionContent.Text("title."+rng.Pick(d.worldTitles))),
            GameText.Arg("place", Word(rng,HeroRace.Human)), GameText.Arg("quality", CompositionContent.Text("quality."+rng.Pick(d.worldQualifiers))));
        var used = new HashSet<string>(StringComparer.Ordinal);
        Func<string> place = () => { for(int i=0;i<8192;i++) { string n=Word(rng,HeroRace.Human)+" "+Word(rng,HeroRace.Human); if(used.Add(n))return n; } throw new InvalidOperationException("Place bank exhausted"); };
        world.city=place(); world.bridge=place(); world.kingdom=place(); world.plaza=place();
        world.pantheon=CompositionContent.Text("pantheon",true,GameText.Arg("base",world.pantheon),GameText.Arg("place",place()));
        foreach(var faction in world.factions) faction.name=CompositionContent.Text("faction",true,
            GameText.Arg("order",CompositionContent.Text("order."+rng.Pick(d.factionOrders))), GameText.Arg("place",place()));
    }
    public static string BossName(int seed,string epithet)
    {
        var rng=Channel(seed,"boss");
        return Word(rng,HeroRace.Draconid)+" "+Word(rng,HeroRace.Draconid)+", "+epithet;
    }
}
