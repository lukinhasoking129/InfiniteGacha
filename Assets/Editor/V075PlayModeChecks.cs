using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class V075PlayModeChecks
{
    const string Flag="V075.Play.Active";
    static bool started,finished;static int exit,checks;static double deadline;
    static V075PlayModeChecks(){if(SessionState.GetBool(Flag,false))Subscribe();}
    public static void RunHeadlessBatch()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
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
                var save=SimulationContext.Fresh(75073);WorldIdentityRules.InitializeNew(save,true);
                context.Use(save,true,true);
                for(int n=0;n<3;n++)
                {
                    var heroes=context.Gacha.Pull(10,(SummonTier)n);
                    Check(heroes.Count==10,"Live summon count");
                    foreach(var h in heroes)
                    {
                        Check(h.summonCoherenceVersion==1&&SummonCoherenceRules.Violations(h,(SummonTier)n,save).Count==0,"Live incoherent birth");
                        save.heroes.Add(h);
                        EquipmentGachaRules.RefreshHeroBonuses(save,h);
                        string cls=h.heroClassName;HeroIdentityRules.UpgradeHero(h);
                        Check(cls==h.heroClassName,"Roster registration changed class");
                    }
                }
                var serialized=JsonUtility.ToJson(save);var reload=JsonUtility.FromJson<GameSaveData>(serialized);reload.Upgrade();
                Check(reload.heroes.Count==save.heroes.Count&&reload.heroes.All(h=>h.summonCoherenceVersion==1),"Reload lost heroes/cohort");
                for(int i=0;i<save.heroes.Count;i++)Check(save.heroes[i].heroClassName==reload.heroes[i].heroClassName&&
                    save.heroes[i].summonArchetypeWeapon==reload.heroes[i].summonArchetypeWeapon,"Reload changed birth identity");
                var party=save.heroes.Take(5).ToList();var run=MissionSimulation.Create(party,75073,1,save);
                for(int i=0;i<party.Count;i++)
                    Check(run.heroes[i].weapon==(party[i].weapon==HeroWeapon.None?HeroWeapon.Sword:party[i].weapon),"Mission ignored loadout/rusty loan");
            }
            Finish(true,"Real GachaSystem -> roster -> equipment bonuses -> reload -> mission; no renderer/UI tested");
        }
        catch(Exception e){Debug.LogException(e);Finish(false,e.Message);}
    }
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    static void Finish(bool passed,string reason)
    {
        finished=true;exit=passed?0:1;Directory.CreateDirectory("Docs/0.75.0");
        File.WriteAllText("Docs/0.75.0/playmode-result.txt",(passed?"PASS ":"FAIL ")+checks+"\n"+reason);
        Debug.Log("V075_PLAY_"+(passed?"PASS ":"FAIL ")+checks);EditorApplication.ExitPlaymode();
    }
}
