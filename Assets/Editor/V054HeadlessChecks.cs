using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEditor;

/// Domain playtest with real commands, no camera, UI, GPU or forced outcomes.
public static class V054HeadlessChecks
{
    static int checks;
    static void Check(bool ok, string message) { checks++; if (!ok) throw new InvalidOperationException(message); }
    static void AwakeAgain(object target) => target.GetType().GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(target,null);
    public static void RunBatch() => Run(false);
    public static void RunSettlementBatch() => Run(true);
    public static void RunProgressionBatch() => Run(true,true);
    static void Run(bool settlement,bool progression=false)
    {
        GameObject objects = null;
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            var save = V054DomainChecks.NewFixture(810);
            bool newMortality=Array.IndexOf(Environment.GetCommandLineArgs(),"-v057MortalityFtue")>=0;
            if(newMortality || settlement)save.mortalityRulesVersion=MortalityRules.CurrentVersion;
            if(settlement)
            {
                var plaza=NexusBaseRules.FindFirst(save,NexusBuildingType.NexusCore); plaza.gridX=plaza.gridZ=0;
                SettlementRules.Install(save);
            }
            if(progression)HeroProgressionRules.Install(save);
            typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,save);
            objects = new GameObject("HeadlessFtueBot");
            InventoryManager inventory = objects.AddComponent<InventoryManager>(); AwakeAgain(inventory);
            GachaSystem gacha = objects.AddComponent<GachaSystem>();
            gacha.pool = AssetDatabase.LoadAssetAtPath<GachaPool>("Assets/Data/GachaPool.asset"); AwakeAgain(gacha);
            FtueRules.Advance(save);
            Check(FtueRules.ClaimStarter(save,gacha,inventory),"Headless first summon unavailable");
            Check(!FtueRules.ClaimStarter(save,gacha,inventory),"Reward duplicated");
            FtueRules.Advance(save);
            Check(NexusBaseRules.TryPlace(save,NexusBuildingType.Temple,-3,3,1,out _,out _),"Headless real construction failed");
            FtueRules.Tick(save,0); Check(save.ftue.step == FtueStep.Party,"Construction not observed");
            PartyManager party = objects.AddComponent<PartyManager>(); party.Initialize(inventory);
            if (!party.Contains(save.heroes[0].instanceId)) Check(party.Toggle(save.heroes[0].instanceId,out _),"Cannot choose survivor");
            Check(party.Toggle(save.heroes[1].instanceId,out _),"Cannot choose companion");
            Check(FtueRules.ConfirmParty(save),"Cannot confirm team");
            int simulationTicks = 0;
            for(int floor=1;floor<=4;floor++)
            {
                Check(CampaignRules.Rest(save,out _),"Cannot rest"); save.selectedTowerFloor=floor;
                string fixedDefinition=JsonUtility.ToJson(TowerRules.Record(save,floor,true));
                Check(CampaignRules.StartMission(save,out string message),"Cannot enter floor: "+message);
                MissionRun run=save.activeMission; run.briefingAcknowledged=true;
                MissionReplayRules.Begin(save,run);
                int ticks=0;
                while(run.phase==MissionPhase.Active && ticks++<10000)
                { MissionReplayRules.CaptureInput(save,run,0,0,false,false,true); MissionSimulation.Step(run,.05f,0,0,false,false,true); }
                simulationTicks+=ticks;
                Check(run.phase==MissionPhase.Victory,"Headless starter defeat/stall at floor "+floor+": "+run.phase);
                MissionReplayRules.Complete(save,run);
                Check(CampaignRules.SettleMission(save,out message),"Cannot settle: "+message);
                TowerFloorRecord expected=JsonUtility.FromJson<TowerFloorRecord>(fixedDefinition);
                TowerFloorRecord actual=JsonUtility.FromJson<TowerFloorRecord>(JsonUtility.ToJson(TowerRules.Record(save,floor,true)));
                actual.clears=expected.clears; actual.knownConditionMask=expected.knownConditionMask; actual.knownEnemyMask=expected.knownEnemyMask;
                Check(JsonUtility.ToJson(actual)==fixedDefinition,"Immutable introductory definition changed");
                FtueRules.Tick(save,0);
                if(floor!=1)continue;
                Check(save.ftue.step==FtueStep.Synthesis,"Missing real synthesis lesson");
                string donor=save.heroes[2].instanceId;
                Check(NexusRules.Synthesize(save,save.heroes[0].instanceId,donor,out message),"Real synthesis failed: "+message);
                FtueRules.Tick(save,0); Check(save.ftue.step==FtueStep.Skill,"Synthesis not observed");
                for(int session=0;session<24 && FtueRules.DiscoveredSkill(save,out _)==null;session++)
                {
                    if(session%4==0)CampaignRules.Rest(save,out _);
                    HeroInstance hero=save.heroes[0];
                    if(!NexusTrainingRules.IsAssigned(save,hero))NexusTrainingRules.Assign(save,hero.instanceId,0,out _);
                    save.nexusTrainingFocus=TrainingFocus.WeaponUse;
                    NexusTrainingRules.TrainAssigned(save,hero.instanceId,out _);
                }
                Check(FtueRules.DiscoveredSkill(save,out _)!=null,"No genuine skill discovered");
                save.ftue.skillReviewed=true; FtueRules.Tick(save,0);
                Check(save.ftue.step==FtueStep.Social,"Discovery not reviewable");
                save.ftue.socialReviewed=true; FtueRules.Tick(save,0);
            }
            Check(save.ftue.step==FtueStep.Hook,"Floor 5 hook missing"); FtueRules.Advance(save);
            Check(save.ftue.step==FtueStep.Complete && save.missionReplays.Count==4,"FTUE/replay recording incomplete");
            Check(save.ftue.metrics.Count==0,"Headless bot collected metrics without consent");
            string evidenceFolder=progression?"Docs/0.60.0":settlement?"Docs/0.59.0":newMortality?"Docs/0.57.0":"Docs/0.54.0";
            Directory.CreateDirectory(evidenceFolder);
            File.WriteAllText(evidenceFolder+"/headless-results.txt","PASS "+checks+"\nSeed: 810\nFloors: 1-4\nMortality rules: "+save.mortalityRulesVersion+"\nSimulation ticks: "+simulationTicks+"\nNo graphics, fake rewards, forced victories or fake skills.\n");
            Debug.Log("V054_HEADLESS_PASS "+checks); EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
        finally{if(objects!=null)UnityEngine.Object.DestroyImmediate(objects);}
    }
}
