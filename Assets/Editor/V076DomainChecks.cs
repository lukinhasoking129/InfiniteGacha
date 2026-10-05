using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V076DomainChecks
{
    static int checks;
    public sealed class Clock : IDungeonClock { public DateTime time = new DateTime(2026,10,5,0,0,0,DateTimeKind.Utc); public DateTime UtcNow => time; }
    static void Check(bool value,string reason) { checks++; if (!value) throw new InvalidOperationException(reason); }
    public static GameSaveData Fixture(Clock c)
    {
        var s = V059DomainChecks.Fixture(1); s.highestTowerFloor = 8; s.gold = s.nexusMaterials = 0; s.gems = 100;
        s.tutorialCompleted = true; s.ftue = null; s.returnLoop = null; s.dungeons = null;
        ReturnRules.Install(s,c); return s;
    }
    public static void RunBatch()
    {
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation isolation required");
            V076ContentValidation.Validate(); checks = 0; Rotation(); Missions(); EventsAndCodex(); Telemetry(); Migration();
            Directory.CreateDirectory("Docs/0.76.0"); File.WriteAllText("Docs/0.76.0/domain-result.txt","PASS " + checks + "\nUTC rotation, streak, arc events, claims, export, migration, determinism.\n");
            Debug.Log("V076_DOMAIN_PASS " + checks); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static string Selected(GameSaveData s) => string.Join("|",s.returnLoop.daily.Select(p => p.id)) + ":" + string.Join("|",s.returnLoop.weekly.Select(p => p.id));
    static void Rotation()
    {
        var c = new Clock(); var s = Fixture(c); var other = Fixture(c); int rng = s.randomState;
        Check(Selected(s) == Selected(other),"Same date/seed differs"); Check(!DailyMissionRules.CompletedToday(s,c),"New contract already used");
        Check(ReturnRules.ClaimLogin(s,c) && s.returnLoop.streak == 1,"First visit"); Check(!ReturnRules.ClaimLogin(s,c),"Duplicate login paid");
        string oldWeekly = Selected(s).Split(':')[1]; int first = s.returnLoop.day;
        for (int i = 1; i < 7; i++)
        {
            c.time = c.time.AddDays(1); s.gold = s.nexusMaterials = 0; ReturnRules.Refresh(s,c); ReturnRules.Refresh(other,c);
            Check(ReturnRules.ClaimLogin(s,c) && s.returnLoop.streak == i + 1,"Consecutive visit " + i);
            Check(Selected(s) == Selected(other) && s.returnLoop.day == first+i,"Rotation differs");
            Check(Selected(s).Split(':')[1] == oldWeekly,"Weekly changed inside UTC week");
        }
        Check(s.gems == 105,"Seven visits reward not five gems");
        c.time = c.time.AddDays(1); ReturnRules.Refresh(s,c); Check(s.returnLoop.week == other.returnLoop.week + 1,"Monday boundary");
        c.time = c.time.AddDays(2); s.gold = s.nexusMaterials = 0; Check(ReturnRules.ClaimLogin(s,c) && s.returnLoop.streak == 1,"Gap does not reset sequence");
        int day = s.returnLoop.day; c.time = c.time.AddDays(-12); ReturnRules.Refresh(s,c);
        Check(s.returnLoop.day == day && !ReturnRules.ClaimLogin(s,c),"Rollback grants a login");
        Check(s.randomState == rng,"Rotation consumed campaign RNG");
        s.highestTowerFloor = 4; Check(!ReturnRules.ClaimLogin(s,c),"Login below floor5");
        s.highestTowerFloor = 8; s.nexusMaterials = NexusEconomyRules.MaterialsCapacity(s); c.time = c.time.AddDays(30);
        Check(!ReturnRules.ClaimLogin(s,c) && !s.returnLoop.loginClaimed,"Full storage loses reward");
    }
    static void Finish(GameSaveData s,Clock c,string type,bool won = true)
    {
        var run = new MissionRun { floor = 8, seed = 10, isDailyMission = type == "contract", isDailyDungeon = type == "gather" };
        s.activeMission = run; s.missionsStarted++; ReturnRules.BeginMission(s,c); ReturnRules.SettleMission(s,run,won,c);
        var before = JsonUtility.ToJson(s.returnLoop); ReturnRules.SettleMission(s,run,won,c);
        Check(before == JsonUtility.ToJson(s.returnLoop),"Double settlement changed progress"); s.activeMission = null;
    }
    static void Missions()
    {
        var c = new Clock(); var s = Fixture(c);
        Finish(s,c,"tower",false); Check(s.returnLoop.daily.All(p=>p.count == 0),"Defeat advances mission");
        foreach (var t in new[]{"tower","contract","gather"}) for(int i=0;i<5;i++) Finish(s,c,t);
        foreach (bool weekly in new[]{false,true})
        foreach (var p in (weekly?s.returnLoop.weekly:s.returnLoop.daily).ToArray())
        {
            s.gold=s.nexusMaterials=0;
            Check(p.count == ReturnRules.Task(p.id,weekly).target,"Task count incorrect");
            Check(ReturnRules.ClaimTask(s,p.id,weekly,c) && !ReturnRules.ClaimTask(s,p.id,weekly,c),"Task claim idempotence");
        }
        Check(DailyMissionRules.CompletedToday(s,c),"UTC contract completion absent");
        s.campaignDay += 10; Check(DailyMissionRules.CompletedToday(s,c),"Rest bypasses UTC contract");
        c.time=c.time.AddDays(1); Check(!DailyMissionRules.CompletedToday(s,c),"Tomorrow contract locked"); ReturnRules.Refresh(s,c);
        int floor = s.returnLoop.contractFloor; s.highestTowerFloor=19; ReturnRules.Refresh(s,c); Check(s.returnLoop.contractFloor == floor,"Same-day contract changed with progress");
        var run = new MissionRun { floor=8 }; s.activeMission=run;s.missionsStarted++;ReturnRules.BeginMission(s,c);
        c.time=c.time.AddDays(1); ReturnRules.SettleMission(s,run,true,c); Check(s.returnLoop.daily.All(p=>p.count == 0),"Overnight mission paid tomorrow board");
        s.activeMission=null; Check(!ReturnRules.ClaimTask(s,"invalid",false,c),"Orphan claim");
    }
    static void EventsAndCodex()
    {
        var c=new Clock();var s=Fixture(c);var e=ReturnRules.Data.events[0];
        s.highestTowerFloor=4;Check(!ReturnRules.EventActive(s,e),"Event before start");
        s.highestTowerFloor=5;Check(ReturnRules.EventActive(s,e),"Event start");
        for(int i=0;i<3;i++)Finish(s,c,"tower");
        s.highestTowerFloor=11;Check(!ReturnRules.EventActive(s,e),"Event after end");s.gold=s.nexusMaterials=0;
        Check(ReturnRules.ClaimEvent(s,e.id) && !ReturnRules.ClaimEvent(s,e.id),"Completed arc reward expires/duplicates");
        foreach(var m in ReturnRules.Data.codex)
        {
            for(int i=0;i<m.target;i++)s.collectionJournal.Add(new CollectionEntry {id=m.category+":test"+i,category=m.category,name="test"});
            s.gold=s.nexusMaterials=0;
            Check(ReturnCodex.Claim(s,m.id) && !ReturnCodex.Claim(s,m.id),"Codex claim "+m.id);
        }
        int count=ReturnCodex.Count(s,"material"); s.rankedMaterials.Clear();ReturnCodex.Observe(s);
        Check(ReturnCodex.Count(s,"material")>=count,"Consumed materials forgotten");
        int monsters=ReturnCodex.Count(s,"monster");var run=new MissionRun();run.enemies.Add(new CombatUnit {enemy=true,enemyArchetype=WorldEnemyArchetype.Goblins});
        ReturnCodex.ObserveMission(s,run);ReturnCodex.ObserveMission(s,run);Check(ReturnCodex.Count(s,"monster")==monsters+1,"Monster duplicated");
    }
    static void Telemetry()
    {
        var c=new Clock();var s=Fixture(c);
        LocalReturnTelemetry.Record(s,"death",8,1,"x",c);Check(s.returnLoop.telemetry.Count==0,"Telemetry without consent");
        LocalReturnTelemetry.SetConsent(s,true);
        for(int i=0;i<LocalReturnTelemetry.Limit+7;i++)LocalReturnTelemetry.Record(s,"gems_spent",8,i,"=unsafe,\"quoted\"\nvalue",c);
        Check(s.returnLoop.telemetry.Count==LocalReturnTelemetry.Limit && s.returnLoop.telemetry[0].value==7,"Ledger limit");
        string csv=LocalReturnTelemetry.Csv(s);Check(csv.Contains("\"'=unsafe,\"\"quoted\"\"") && csv.StartsWith("utc,kind"),"Unsafe/broken CSV");
        int rng=s.randomState;string directory=Path.Combine(Path.GetTempPath(),"InfiniteGacha-Return-"+Guid.NewGuid().ToString("N"));
        try
        {
            Check(LocalReturnTelemetry.Export(s,directory,out string a) && File.ReadAllText(a)==csv,"Export differs");
            Check(LocalReturnTelemetry.Export(s,directory,out string b) && a!=b,"Export overwritten");
            LocalReturnTelemetry.SetConsent(s,false);Check(s.returnLoop.telemetry.Count==0 && !LocalReturnTelemetry.Export(s,directory,out _),"Consent revoke");
            Check(File.Exists(a),"Revoke deleted exported user artifact");
        }
        finally { if(Directory.Exists(directory))Directory.Delete(directory,true); } // Own nonce sandbox only.
        Check(s.randomState==rng,"Telemetry changes RNG");
    }
    static void Migration()
    {
        var c=new Clock();var s=Fixture(c);s.returnLoop=null;
        string original=JsonUtility.ToJson(s);var clone=JsonUtility.FromJson<GameSaveData>(original);
        int gold=clone.gold,gems=clone.gems,rng=clone.randomState;var heroes=JsonUtility.ToJson(new Heroes {items=clone.heroes.ToArray()});
        ReturnRules.Install(clone,c);clone.Upgrade();
        Check(clone.gold==gold && clone.gems==gems && clone.randomState==rng && clone.saveVersion==46,"Migration mutates resources/schema");
        Check(heroes==JsonUtility.ToJson(new Heroes {items=clone.heroes.ToArray()}),"Migration changed heroes");
        string migrated=JsonUtility.ToJson(clone);var loaded=JsonUtility.FromJson<GameSaveData>(migrated);ReturnRules.Install(loaded,c);
        Check(JsonUtility.ToJson(loaded)==migrated,"Install not idempotent");
        foreach(string path in new[]{GameSaveService.SavePath,GameSaveService.BackupPath})
        {
            if(!File.Exists(path))continue;
            var before=File.ReadAllBytes(path);var store=new GameSaveDiskStore(Path.GetDirectoryName(path));var real=store.Read(path);
            Check(real!=null,"Previous save unreadable");var preserved=JsonUtility.ToJson(real);real.Upgrade();ReturnRules.Install(real,c);
            Check(real.gems>=0 && real.gold>=0 && real.missionReplays.Count==JsonUtility.FromJson<GameSaveData>(preserved).missionReplays.Count,"Previous save loses progress");
            Check(before.SequenceEqual(File.ReadAllBytes(path)),"Personal save changed");
        }
    }
    [Serializable] sealed class Heroes { public HeroInstance[] items; }
}
