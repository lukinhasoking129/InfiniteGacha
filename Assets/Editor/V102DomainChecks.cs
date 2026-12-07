using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V102DomainChecks
{
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated session required");
            int count=0;Action<bool,string> check=(value,message)=>{count++;if(!value)throw new InvalidOperationException(message);};
            var save=V069DomainChecks.Fixture();var run=new MissionRun{phase=MissionPhase.Active};
            string initial=JsonUtility.ToJson(save);int rng=save.randomState;
            foreach(SquadOrder order in Enum.GetValues(typeof(SquadOrder)))
                foreach(int level in new[]{0,1,2,4,6,10})
                {
                    var copy=JsonUtility.FromJson<GameSaveData>(initial);copy.tacticsResearchLevel=level;string before=JsonUtility.ToJson(copy);
                    string blocked=CombatHudState.OrderBlock(copy,run,false,order);
                    check((blocked==null)==(TacticsResearchRules.IsOrderUnlocked(copy,order)&&(order!=SquadOrder.Retreat||DailyDungeonRules.AllowsVoluntaryExit(run))),"Availability differs from rules");
                    check(CombatHudState.OrderBlock(copy,run,true,order)=="replayBlock","Replay not protected");
                    check(before==JsonUtility.ToJson(copy),"Availability mutated save");
                }
            foreach(SquadFormation f in Enum.GetValues(typeof(SquadFormation)))check((CombatHudState.FormationBlock(save,run,false,f)==null)==TacticsResearchRules.IsFormationUnlocked(save,f),"Formation projection differs");
            var p=new CombatHudPreferences{shortcuts=new[]{7,7,-1,99,2},size=999};p.Sanitize();
            check(p.shortcuts.Length==4&&p.shortcuts.Distinct().Count()==4&&p.size==130,"Preferences not sanitized");
            p.Save(true);check(CombatHudPreferences.Load(true).shortcuts.SequenceEqual(p.shortcuts),"Touch preferences not persisted");
            check(initial==JsonUtility.ToJson(save)&&save.randomState==rng,"Preferences changed campaign");
            foreach(var entry in GameText.ReadDocument("pt-BR").entries.Where(e=>e.key.StartsWith("combat102.")))
                check(GameText.HasKey(entry.key,"en"),"Missing EN: "+entry.key);
            string previousLocale=GameText.Locale;GameText.SetLocale("en",false);
            foreach(SquadOrder order in Enum.GetValues(typeof(SquadOrder)))
                check(GameText.LocalizeLiteral(MissionSimulation.OrderName(order))!=MissionSimulation.OrderName(order),"Untranslated order: "+order);
            check(CombatHudState.ObjectiveStatus(null).Contains("Objective"),"Null objective must remain safe and localized");
            check(initial==JsonUtility.ToJson(save)&&save.randomState==rng,"Localization changed campaign");
            GameText.SetLocale(previousLocale,false);
            check(CombatHudState.Condition(new CombatUnit{hp=0,nearDeath=true,dead=false})=="nearDeath","Zero HP treated as death");
            check(CombatHudState.Condition(new CombatUnit{hp=0,dead=true})=="dead","Death hidden");
            check(GameSaveData.LatestVersion==46,"Unnecessary schema bump");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(save,false);GameSaveService.Reload();var loaded=GameSaveService.Current;
                check(loaded.gold==save.gold&&loaded.gems==save.gems&&loaded.randomState==save.randomState,"Previous envelope lost balances/RNG");
                check(loaded.heroes.Select(h=>h.instanceId).SequenceEqual(save.heroes.Select(h=>h.instanceId)),"Prior hero IDs changed");
                check(loaded.equipmentInventory.Select(e=>e.instanceId).SequenceEqual(save.equipmentInventory.Select(e=>e.instanceId)),"Prior equipment IDs changed");
            }
            Directory.CreateDirectory("Docs/0.102.0");File.WriteAllText("Docs/0.102.0/domain-results.txt","PASS "+count+" checks: pure availability, official unlocks, replay blocking, independent preferences, prior envelope46 reload and localization.");
            Debug.Log("V102_DOMAIN_PASS "+count);EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
