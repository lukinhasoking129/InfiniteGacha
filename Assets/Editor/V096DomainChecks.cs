using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class V096DomainChecks
{
    static int count;
    static void Check(bool value,string reason){count++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            GameText.Initialize(null);
            for(int seed=1;seed<=100;seed++)
            {
                var s=V095DomainChecks.Fixture(seed);s.highestTowerFloor=seed%20;s.waitingRoomName=null;
                var rows=new List<NexusHudActivity>();var before=JsonUtility.ToJson(s);
                for(int i=0;i<10;i++)
                {
                    NexusHudPreferences.Read(s);NexusHudProjection.Identity(s);NexusHudProjection.Progress(s);
                    NexusHudProjection.Building(s,s.nexusBuildings[0]);NexusHudProjection.Resident(s,s.heroes[0],"Fixture");
                    NexusHudProjection.Activities(s,new DateTime(2026,10,7).Ticks,rows);
                    Check(before==JsonUtility.ToJson(s),"HUD read changed state/RNG/name "+seed);
                }
                s.nexusHudPreferences=new NexusHudPreferences {shortcuts=new[]{7,7,-1,99,2},showActivities=true};
                var prefs=NexusHudPreferences.Read(s);var used=new HashSet<int>(prefs.shortcuts);
                Check(prefs.shortcuts.Length==8 && used.Count==8 && prefs.shortcuts[0]==7,"Invalid order loses destinations");
                var loaded=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(s));
                Check(loaded.saveVersion==46 && loaded.nexusHudPreferences.showActivities && loaded.heroes.Count==2 && loaded.randomState==s.randomState,"Additive preferences lose old progress");
            }
            var legacy=JsonUtility.FromJson<GameSaveData>("{\"saveVersion\":46,\"gold\":15000,\"gems\":37,\"randomState\":912}");
            Check(!NexusHudPreferences.Read(legacy).expanded && legacy.gold==15000 && legacy.gems==37,"Legacy preference defaults/reset");
            Check(NexusHudPreferences.Read(legacy).showObjectives,"Legacy missing preference hides objectives by default");
            var emptyPreferences=JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(new GameSaveData()));
            Check(NexusHudPreferences.Read(emptyPreferences).showObjectives,"Inline empty preference hides default objectives");
            var timed=V095DomainChecks.Fixture();timed.dungeons=new DungeonAccountState {farm=new DailyFarmState {active=true,teamIndex=2,cycles=4,nextTicks=1000}};
            var activities=new List<NexusHudActivity>();NexusHudProjection.Activities(timed,500,activities);
            Check(activities.Count==1 && activities[0].body.Contains("3"),"Farm projection wrong team");
            Check(timed.dungeons.farm.cycles==4,"Widget executes farm");
            Directory.CreateDirectory("Docs/0.96.0");File.WriteAllText("Docs/0.96.0/domain-result.txt","PASS "+count+"\nPure projections, deterministic reads, preferences, additive legacy schema, official activity sources.");EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
