using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class V074ContentValidation : IPreprocessBuildWithReport
{
    public int callbackOrder=>95;
    public void OnPreprocessBuild(BuildReport report)=>Validate();
    public static void RunBatch()
    { try { Validate(); Debug.Log("V074_CONTENT_PASS"); EditorApplication.Exit(0); } catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); } }
    public static void Validate()
    {
        var d=CompositionContent.Data;
        if(d.schemaVersion!=1||d.generatorVersion!=1)throw new InvalidOperationException("Composition schema/version");
        var races=new HashSet<int>();
        foreach(var dialect in d.dialects)
        {
            if(!races.Add(dialect.race)||!Enum.IsDefined(typeof(HeroRace),dialect.race))throw new InvalidOperationException("Duplicate/orphan dialect");
            Bank(dialect.onsets);Bank(dialect.endings);
            foreach(string s in dialect.onsets.Concat(dialect.endings).Concat(d.vowels))
                if(s.Any(c=>!char.IsLetter(c)))throw new InvalidOperationException("Invalid phonetic fragment");
        }
        if(races.Count!=Enum.GetValues(typeof(HeroRace)).Length)throw new InvalidOperationException("Missing dialect");
        Bank(d.vowels);Bank(d.familyParticles,true);Bank(d.worldTitles);Bank(d.worldQualifiers);Bank(d.factionOrders);
        Bank(d.personalGoals);Bank(d.personalMethods);Bank(d.personalReasons);Bank(d.personalContexts);Bank(d.relicMarks);Bank(d.relicMemories);Bank(d.relicPromises);
        Bank(d.eventSubjects);Bank(d.eventVerbs);Bank(d.eventManners);Bank(d.skillForms);Bank(d.skillCadences);
        if(d.intensities==null||d.intensities.Distinct().Count()!=d.intensities.Length||d.intensities.Any(x=>x<1||x>4))throw new InvalidOperationException("Skill intensity budget");
        var ids=new HashSet<string>();
        foreach(var e in d.effectTags)
            if(!ids.Add(e.id)||string.IsNullOrEmpty(e.group)||e.attack<0||e.attack>1||e.defense<0||e.defense>1||e.focus<0||e.focus>1||e.range<0||e.range>.1f||e.speed<0||e.speed>.05f)throw new InvalidOperationException("Skill tag/budget "+e.id);
        var pt=JsonUtility.FromJson<StringTableDocument>(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Localization/Composition/pt-BR.json").text);
        var en=JsonUtility.FromJson<StringTableDocument>(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Localization/Composition/en.json").text);
        if(pt.entries.Select(x=>x.key).Distinct().Count()!=pt.entries.Length||!pt.entries.Select(x=>x.key).OrderBy(x=>x).SequenceEqual(en.entries.Select(x=>x.key).OrderBy(x=>x)))throw new InvalidOperationException("Composition locale parity");
        foreach(var bank in new[]{("title",d.worldTitles),("quality",d.worldQualifiers),("order",d.factionOrders),("goal",d.personalGoals),("method",d.personalMethods),("reason",d.personalReasons),("context",d.personalContexts),("mark",d.relicMarks),("memory",d.relicMemories),("promise",d.relicPromises),("subject",d.eventSubjects),("verb",d.eventVerbs),("manner",d.eventManners),("form",d.skillForms),("cadence",d.skillCadences)})
            foreach(string id in bank.Item2)if(!pt.entries.Any(x=>x.key=="compose74."+bank.Item1+"."+id))throw new InvalidOperationException("Orphan localization "+id);
        foreach(var tag in d.effectTags)if(!pt.entries.Any(x=>x.key=="compose74.tag."+tag.nameKey))throw new InvalidOperationException("Missing effect label "+tag.id);
    }
    static void Bank(string[] values,bool allowEmpty=false)
    {if(values==null||values.Length<2||values.Distinct().Count()!=values.Length||values.Any(x=>x==null||!allowEmpty&&x.Length==0))throw new InvalidOperationException("Invalid composition bank");}
}
