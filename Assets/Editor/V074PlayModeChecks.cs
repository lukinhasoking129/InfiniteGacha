using System;
using System.IO;
using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V074PlayModeChecks
{
    const string Flag="V074.Play.Active";static bool started,finished;static int exit,checks;static double deadline;
    static V074PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
        SessionState.SetBool(Flag,true);EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);Subscribe();EditorApplication.EnterPlaymode();
    }
    static void Subscribe(){started=finished=false;checks=0;deadline=EditorApplication.timeSinceStartup+150;EditorApplication.update-=Tick;EditorApplication.update+=Tick;}
    static void Tick()
    {
        if(finished&&!EditorApplication.isPlaying){SessionState.EraseBool(Flag);EditorApplication.update-=Tick;EditorApplication.Exit(exit);return;}
        if(EditorApplication.timeSinceStartup>deadline){Finish(false,"Timeout");return;}
        if(started||!EditorApplication.isPlaying)return;started=true;
        try
        {
            using(var context=new SimulationContext())
            {
                var save=SimulationContext.Fresh(74017);save.gold=100000;save.gems=100000;
                context.Use(save,true);var results=context.Gacha.Pull(10,SummonTier.Standard);
                Check(results.Count==10&&results.TrueForAll(h=>h.compositionVersion==1),"Live summon path not compositional");
                for(int i=0;i<results.Count;i++)for(int j=i+1;j<results.Count;j++)Check(results[i].displayName!=results[j].displayName,"Batch duplicate");
                string previous=results[0].displayName;int rng=save.randomState;
                HeroIdentityRules.UpgradeHero(results[0]);Check(results[0].displayName==previous&&save.randomState==rng,"Presentation rerolled person");
                Check(EquipmentGachaRules.Pull(save,10,out var gear,out _,true)&&gear.TrueForAll(x=>x.compositionVersion==1),"Equipment entry");
                var h=V074DomainChecks.Hero(74021,true);HeroSkillRules.Ensure(h);h.abilities.Clear();h.skills.Clear();
                HeroSkillRules.AddAbility(h,"Proficiência em espada básica","Técnica","");HeroSkillRules.AddAbility(h,"Proficiência em escudo básica","Técnica","");
                Check(SkillCombinationRules.TryCombineAll(h,out _),"Live fusion");
                var run=MissionSimulation.Create(new System.Collections.Generic.List<HeroInstance>{h},74021,1,save);
                var unit=run.heroes[0];Check(unit.attack>h.strength&&unit.defense>h.resistance,"Effects not applied to mission unit");
                string snapshot=JsonUtility.ToJson(save);CampaignEventText.Present(save,null,save.nexusEventText);
                Check(snapshot==JsonUtility.ToJson(save),"Event presentation mutated gameplay");
            }
            Finish(true,"Live GachaSystem, equipment, fusion, mission snapshot; no renderer/UI/captures tested");
        }
        catch(Exception e){Debug.LogException(e);Finish(false,e.Message);}
    }
    static void Check(bool condition,string reason){checks++;if(!condition)throw new InvalidOperationException(reason);}
    static void Finish(bool passed,string reason)
    {finished=true;exit=passed?0:1;Directory.CreateDirectory("Docs/0.74.0");File.WriteAllText("Docs/0.74.0/playmode-result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);Debug.Log("V074_PLAY_"+(passed?"PASS ":"FAIL ")+checks);EditorApplication.ExitPlaymode();}
}
