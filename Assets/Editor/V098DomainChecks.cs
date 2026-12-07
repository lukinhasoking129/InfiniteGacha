using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V098DomainChecks
{
    static int checks;
    static void Check(bool value,string why) { checks++; if (!value) throw new InvalidOperationException(why); }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated save required");
            GameText.Initialize(null); var s = V069DomainChecks.Fixture(); var members = new List<HeroInstance>();
            ConsentQueries();
            string original = JsonUtility.ToJson(s);
            for (int i = 0; i < PartyManager.TeamCount; i++)
            {
                TeamPreparationProjection.Fill(members,s,i);
                Check(members.Select(h=>h.instanceId).SequenceEqual(s.partyPresets[i].heroIds),"Persisted order changed");
                TeamPreparationProjection.TeamName(s,i);
                foreach (var h in members)
                { var copy = TeamPreparationProjection.Detached(h); HeroDemandText.Full(s,h); HeroDemandText.Progress(s,h); Check(copy != h,"Live normalization"); }
                Check(original == JsonUtility.ToJson(s),"Team query mutated save/RNG");
            }
            s.heroes[1].isAlive=false; TeamPreparationProjection.Fill(members,s,0);
            Check(members.Count == 1 && !members.Contains(s.heroes[1]),"Dead member visible"); s.heroes[1].isAlive=true;
            Check(TeamPreparationProjection.Find(s,"missing")==null,"Missing fallback");
            s.partyPresets[0].name="Equipe 1";
            Check(TeamPreparationProjection.TeamName(s,0)==GameText.Get("roster91.teamNumber",GameText.Arg("number",1)),"Duplicate default name");
            s.partyPresets[0].name="Guardiões"; Check(TeamPreparationProjection.TeamName(s,0).Contains("Guardiões"),"Custom name lost");
            s.teamPresentation=null; original=JsonUtility.ToJson(s); var p = new TeamPresentationPreferences(); p.Normalize();
            Check(original==JsonUtility.ToJson(s) && GameSaveData.LatestVersion==46,"Presentation read/schema mutates old save");
            string oldJson=WithoutPresentation(original);
            Check(!oldJson.Contains("\"teamPresentation\":"),"Old-schema fixture still contains the new field");
            GameSaveData previous;
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                File.WriteAllText(GameSaveService.SavePath,oldJson);
                var store=new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath));
                previous=store.Read(GameSaveService.SavePath);
                Check(previous!=null && store.LastReadIssue==null,"Actual disk reader rejected previous schema");
            }
            string beforeRead=JsonUtility.ToJson(previous); var defaults=TeamPresentationPreferences.Read(previous);
            Check(beforeRead==JsonUtility.ToJson(previous),"Old preference read repairs/mutates save");
            Check(defaults.version==1 && defaults.size==1 && defaults.showSummary && defaults.showCondition && defaults.candidates.compact && defaults.candidates.filter.team==-1,"Absent preferences lose presentation defaults");
            // Canonicalize both sides through the same serializer. Preserve every
            // campaign field; exclude ONLY the additive presentation field.
            var reference=JsonUtility.FromJson<GameSaveData>(original);
            var preserved=JsonUtility.FromJson<GameSaveData>(beforeRead);
            reference.teamPresentation=preserved.teamPresentation=null;
            Check(JsonUtility.ToJson(reference)==JsonUtility.ToJson(preserved),"Previous schema loses a campaign field");
            s.teamPresentation=new TeamPresentationPreferences {version=0}; beforeRead=JsonUtility.ToJson(s);
            defaults=TeamPresentationPreferences.Read(s);
            Check(defaults.showSummary && defaults.size==1 && beforeRead==JsonUtility.ToJson(s),"Inline zero object is not read-only/defaulted");
            p.compact=true; p.candidates.filter.search="integrante"; p.availableCandidatesOnly=true; s.teamPresentation=p;
            var loaded=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));
            Check(loaded.gold==s.gold && loaded.gems==s.gems && loaded.randomState==s.randomState && loaded.equipmentRandomState==s.equipmentRandomState,"Preferences corrupt progress");
            Check(loaded.teamPresentation.compact && loaded.teamPresentation.availableCandidatesOnly && loaded.teamPresentation.candidates.filter.search=="integrante","Preferences not persistent");
            Check(loaded.partyPresets.SelectMany(t=>t.heroIds).SequenceEqual(s.partyPresets.SelectMany(t=>t.heroIds)),"Teams lost on old-save roundtrip");
            foreach (string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
            {
                GameText.SetLocale(locale,false);
                foreach (var entry in GameText.ReadDocument("pt-BR").entries.Where(e=>e.key.StartsWith("team98.")))
                    Check(GameText.HasKey(entry.key,"en") && !GameText.Get(entry.key).StartsWith("team98."),"Missing translation "+entry.key);
            }
            GameText.SetLocale("pt-BR",false);
            var query = new HeroRosterQuery(); var pref = new HeroRosterPreferences(); var report = new List<string>{"heroes,repetitions,query_total_ms,managed_memory_delta_bytes,scope"};
            foreach (int n in new[]{10,50,200,500})
            {
                var test=V060DomainChecks.Fixture(n); for(int i=0;i<n;i++) {test.heroes[i].displayName="Ária "+i; test.heroes[i].isAlive=true;}
                long memory=GC.GetTotalMemory(false); var watch=Stopwatch.StartNew();
                for(int i=0;i<30;i++) query.Fill(test.heroes,test,pref); watch.Stop();
                Check(query.Results.Count==n,"Collection scale incorrect");
                string before=JsonUtility.ToJson(test); pref.filter.search="ARIA"; query.Fill(test.heroes,test,pref);
                Check(query.Results.Count==n && before==JsonUtility.ToJson(test),"Accent query mutates/excludes"); pref.filter.search="";
                report.Add(n+",30,"+watch.Elapsed.TotalMilliseconds.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+","+(GC.GetTotalMemory(false)-memory)+",domain query only; no rendering baseline");
            }
            Directory.CreateDirectory("Docs/"+GachaUI.UiVersion); File.WriteAllLines("Docs/"+GachaUI.UiVersion+"/query-metrics.csv",report);
            File.WriteAllText("Docs/"+GachaUI.UiVersion+"/domain-result.txt","PASS "+checks+"\nPure projections, persisted order, dead exclusion, null preferences/previous schema, locales, accent query 10/50/200/500. Golden unchanged; run separately.\n");
            EditorApplication.Exit(0);
        }
        catch(Exception e) {Directory.CreateDirectory("Docs/"+GachaUI.UiVersion); File.WriteAllText("Docs/"+GachaUI.UiVersion+"/domain-result.txt","FAIL "+checks+"\n"+e); UnityEngine.Debug.LogException(e); EditorApplication.Exit(1);}
    }
    static void ConsentQueries()
    {
        foreach(string type in new[]{"Rest","Training","Trust","Rival"})
        foreach(bool met in new[]{false,true})
        {
            var save=V069DomainChecks.Fixture();var h=save.heroes[0];var team=save.partyPresets[0];
            h.deploymentRefusalActive=true;h.deploymentDemandType=type;
            h.deploymentDemandTarget=type=="Training"?3:type=="Rest"?45:53;
            h.fatigue=met?10:60;h.stress=met?10:70;h.trauma=0;
            h.trainingSessions=met?3:2;h.masterApproval=met?53:31;
            h.deploymentDemandHeroId=save.heroes[met?2:1].instanceId;
            team.outOfControl=true;team.outOfControlHeroIds=new List<string>{h.instanceId};
            string before=JsonUtility.ToJson(save);var copy=JsonUtility.FromJson<GameSaveData>(before);
            bool locked=HeroDeploymentRules.IsTeamLocked(copy,0,out _);
            Check(locked==!met,"Official consent fixture incorrect "+type+" "+met);
            Check(HeroDeploymentRules.IsTeamLockedReadOnly(save,0)==locked,"Read-only lock differs from command "+type);
            Check(TeamPreparationProjection.Editable(save,0)==!locked,"UI eligibility differs from command "+type);
            Check(before==JsonUtility.ToJson(save) && h.deploymentRefusalActive && team.outOfControl,"Consultation clears fulfilled/unfulfilled consent "+type);
        }
        var missing=V069DomainChecks.Fixture();var p=missing.partyPresets[0];
        p.outOfControl=true;p.outOfControlHeroIds=new List<string>{missing.heroes[0].instanceId,"missing-member"};
        string original=JsonUtility.ToJson(missing);
        Check(!HeroDeploymentRules.IsTeamLockedReadOnly(missing,0) && original==JsonUtility.ToJson(missing),"Missing member projection mutates rebellion");
        var command=JsonUtility.FromJson<GameSaveData>(original);HeroDeploymentRules.IsTeamLocked(command,0,out _);
        Check(command.partyPresets[0].outOfControlReason.Contains("Síntese"),"Missing member no longer takes precedence over met demand");
        p.outOfControlHeroIds=null;original=JsonUtility.ToJson(missing);
        Check(HeroDeploymentRules.IsTeamLockedReadOnly(missing,0) && original==JsonUtility.ToJson(missing) && p.outOfControlHeroIds==null,"Null rebellion list is repaired by query");
    }
    static string WithoutPresentation(string json)
    {
        const string key="\"teamPresentation\":";
        int start=json.IndexOf(key,StringComparison.Ordinal), depth=0; bool quoted=false,escaped=false;
        if(start<0)throw new InvalidOperationException("Fixture preference field absent before removal");
        for(int i=start+key.Length;i<json.Length;i++)
        {
            char c=json[i];
            if(quoted) {if(escaped)escaped=false;else if(c=='\\')escaped=true;else if(c=='\"')quoted=false;continue;}
            if(c=='\"')quoted=true;
            else if(c=='{' || c=='[')depth++;
            else if(c=='}' || c==']')depth--;
            else if(c==',' && depth==0)return json.Remove(start,i-start+1);
        }
        throw new InvalidOperationException("Unexpected fixture field position");
    }
}
