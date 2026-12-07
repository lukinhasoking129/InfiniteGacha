using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static partial class V099DomainChecks
{
    static string outputVersion="0.99.0";
    public static void RunPolishBatch(){outputVersion="0.99.1";RunBatch();}
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation session required");
            GameText.Initialize(null);var s=V069DomainChecks.Fixture();s.highestTowerFloor=9;s.selectedTowerFloor=2;
            var floors=new List<int>();string before=JsonUtility.ToJson(s);
            for(int decade=0;decade<10;decade++)for(int filter=0;filter<4;filter++)
            {
                TowerPresentationProjection.FillFloors(floors,s,decade,filter,false);
                Check(floors.Count<=10 && floors.Distinct().Count()==floors.Count,"Floor pool bound/duplicates");
                foreach(int floor in floors)Check(floor>decade*10 && floor<=decade*10+10,"Wrong range");
                var original=floors.ToArray();TowerPresentationProjection.FillFloors(floors,s,decade,filter,true);
                Check(original.Reverse().SequenceEqual(floors),"Unstable order");
            }
            Check(before==JsonUtility.ToJson(s),"Range query changed campaign");
            Check(TowerPresentationProjection.Visibility(s,9)==TowerFloorVisibility.Cleared&&TowerPresentationProjection.Visibility(s,10)==TowerFloorVisibility.Next&&
                TowerPresentationProjection.Visibility(s,11)==TowerFloorVisibility.Locked,"Progress states wrong");
            foreach(int floor in new[]{1,5,10,20,100})
            {
                TowerPresentationProjection.Dossier(s,floor);TowerPresentationProjection.Rewards(s,floor);TowerPresentationProjection.EntryBlock(s,floor);TowerPresentationProjection.EntryStamp(s,floor);
                Check(before==JsonUtility.ToJson(s),"Dossier/reward/preflight normalized save or used RNG");
            }
            foreach(int seed in new[]{123,456,98765})
            {
                var world=TowerPresentationProjection.Detached(s);world.worldSeed=seed;world.towerFloorRecords.Clear();string state=JsonUtility.ToJson(world);
                string first=TowerPresentationProjection.Dossier(world,5);string second=TowerPresentationProjection.Dossier(world,5);
                Check(first==second && state==JsonUtility.ToJson(world),"Dossier nondeterministic/mutating for seed "+seed);
            }
            string stamp=TowerPresentationProjection.EntryStamp(s,2);s.heroes[0].fatigue++;
            Check(stamp!=TowerPresentationProjection.EntryStamp(s,2),"Stale hero admission not invalidated");s.heroes[0].fatigue--;
            s.partyHeroIds.Add("missing-id");Check(!string.IsNullOrEmpty(TowerPresentationProjection.EntryBlock(s,2)),"Missing hero called ready");s.partyHeroIds.Remove("missing-id");
            s.partyHeroIds.Add(s.partyHeroIds[0]);Check(!string.IsNullOrEmpty(TowerPresentationProjection.EntryBlock(s,2)),"Duplicate hero called ready");s.partyHeroIds.RemoveAt(s.partyHeroIds.Count-1);
            s.heroes[0].isAlive=false;Check(!string.IsNullOrEmpty(TowerPresentationProjection.EntryBlock(s,2)),"Dead hero called ready");s.heroes[0].isAlive=true;
            Check(TowerPresentationProjection.RequiredTeams(s,10).Length==2,"Floor 10 lost second group");
            var clock=new V061DomainChecks.Clock();before=JsonUtility.ToJson(s);
            using(DungeonActivityRules.UseValidationClock(clock))
            {
                long first=TowerPresentationProjection.DungeonNow(s);clock.now=clock.now.AddDays(8);
                Check(TowerPresentationProjection.DungeonNow(s)>first&&TowerPresentationProjection.DungeonRotation(s,true)==DungeonActivityRules.Week(clock.now.Ticks),"Display uses a different calendar");
                Check(before==JsonUtility.ToJson(s),"Countdown wrote high-water/ticked rewards");
            }
            var encounterSave=V058DomainChecks.Fixture();var encounter=V058DomainChecks.Begin(encounterSave);string encounterBefore=JsonUtility.ToJson(encounter);
            TowerDeploymentPresentation.Description(encounter,1);TowerDeploymentPresentation.Description(encounter,2);
            Check(encounterBefore==JsonUtility.ToJson(encounter),"Deploy consultation changed encounter");
            var receiptSave=TowerPresentationProjection.Detached(s);var snapshot=MissionReturnSummaryRules.Capture(receiptSave,new[]{receiptSave.heroes[0].instanceId});
            receiptSave.heroes[0].currentHealth--;int rewardGold=receiptSave.gold;
            var receipt=MissionReturnSummaryRules.Complete(receiptSave,snapshot,"tower",2,true);
            Check(receipt.heroes.Count==1&&receipt.heroes[0].conditionCaptured&&receipt.heroes[0].newHealth==receipt.heroes[0].oldHealth-1,"Actual health loss absent from receipt");
            Check(receiptSave.gold==rewardGold&&receipt.gold==0,"Receipt credited rewards");
            AdditionalScenarios();
            s.towerPresentation=null;before=JsonUtility.ToJson(s);var defaults=TowerPresentationPreferences.Read(s);
            Check(defaults.version==1 && defaults.showConditions&&defaults.cards && before==JsonUtility.ToJson(s),"Absent preference defaults mutate save");
            string old=Regex.Replace(before,"\"towerPresentation\":(?:null|\\{[^{}]*\\}),?","").Replace(",}","}");
            Check(!old.Contains("\"towerPresentation\""),"Previous-save fixture still contains the new field");
            var restored=JsonUtility.FromJson<GameSaveData>(old);string unchanged=JsonUtility.ToJson(restored);TowerPresentationPreferences.Read(restored);
            Check(unchanged==JsonUtility.ToJson(restored)&&GameSaveData.LatestVersion==46,"Previous schema resets/migrates on view");
            var reference=TowerPresentationProjection.Detached(s);reference.towerPresentation=restored.towerPresentation=null;
            Check(JsonUtility.ToJson(reference)==JsonUtility.ToJson(restored),"Previous save loses a campaign field");
            s.towerPresentation=new TowerPresentationPreferences {cards=true,descending=true,showDossier=true};
            var roundtrip=TowerPresentationProjection.Detached(s);Check(roundtrip.towerPresentation.cards&&roundtrip.towerPresentation.descending&&roundtrip.randomState==s.randomState,"Preferences changed generation or failed persistence");
            string initial=JsonUtility.ToJson(new MissionRun {heroes=new List<CombatUnit>{new CombatUnit {id="fixture",hp=10}}});
            var partial=new MissionReplayRecord {replayId="partial",initialRunJson=initial,completed=false};var historical=new MissionReplayRecord {replayId="old",initialRunJson=initial,completed=true,integrityVersion=0};
            Check(!TowerPresentationProjection.ReadableReplay(new MissionReplayRecord {initialRunJson="{}"}),"Malformed recording enabled watch");
            string archive=JsonUtility.ToJson(historical);Check(TowerPresentationProjection.ReplayEvidence(partial)==TowerMissionView.T("replayPartial"),"Partial replay falsely certified");
            Check(TowerPresentationProjection.ReplayEvidence(historical)==GameText.Get("replay90.LegacyUnverifiable")&&archive==JsonUtility.ToJson(historical),"Historic replay rebaselined");
            foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
            {
                GameText.SetLocale(locale,false);
                foreach(var e in GameText.ReadDocument("pt-BR").entries.Where(e=>e.key.StartsWith("tower99.")))
                    Check(GameText.HasKey(e.key,"en")&&!GameText.Get(e.key).StartsWith("tower99."),"Missing localization "+e.key);
            }
            GameText.SetLocale("pt-BR",false);Directory.CreateDirectory("Docs/"+outputVersion);
            File.WriteAllText("Docs/"+outputVersion+"/domain-result.txt","PASS "+checks+"\nRead-only dossiers, 100 floors, stable filters, admission stamps, previous schema, replay evidence and localization. No rendering/performance certification.\n");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Directory.CreateDirectory("Docs/"+outputVersion);File.WriteAllText("Docs/"+outputVersion+"/domain-result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
