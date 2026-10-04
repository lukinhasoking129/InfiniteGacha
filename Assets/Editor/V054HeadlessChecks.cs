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
    public static void RunFreshBatch() => Run(true,true,true);
    static void Run(bool settlement,bool progression=false,bool fresh=false)
    {
        GameObject objects = null;
        IDisposable freshStore = null;
        try
        {
            if (!GameSaveService.IsValidationSession) throw new InvalidOperationException("Validation flag required");
            GameSaveData save;
            if(fresh)
            {
                freshStore=GameSaveService.OpenFreshAccountValidationStore(810);
                Check(!GameSaveService.HasSaveOnDisk,"Fresh account slot not empty");
                GameSaveService.StartNewGame(); save=GameSaveService.Current;
                Check(save.ftue.step==FtueStep.Opening && TutorialNavigationRules.Pending(save),"Normal new game skips opening");
                Check(!TutorialNavigationRules.Allows(save,NexusPage.Mission),"New game can enter Tower");
            }
            else save = V054DomainChecks.NewFixture(810);
            bool newMortality=Array.IndexOf(Environment.GetCommandLineArgs(),"-v057MortalityFtue")>=0;
            if(newMortality || settlement)save.mortalityRulesVersion=MortalityRules.CurrentVersion;
            if(settlement && !fresh)
            {
                var plaza=NexusBaseRules.FindFirst(save,NexusBuildingType.NexusCore); plaza.gridX=plaza.gridZ=0;
                SettlementRules.Install(save);
            }
            if(progression && !fresh)HeroProgressionRules.Install(save);
            if(!fresh)typeof(GameSaveService).GetField("current",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,save);
            objects = new GameObject("HeadlessFtueBot");
            InventoryManager inventory = objects.AddComponent<InventoryManager>(); AwakeAgain(inventory);
            GachaSystem gacha = objects.AddComponent<GachaSystem>();
            gacha.pool = AssetDatabase.LoadAssetAtPath<GachaPool>("Assets/Data/GachaPool.asset"); AwakeAgain(gacha);
            if(fresh)
            {
                Check(!FtuePlayerCommands.CompleteStarterReveal(save),"Reveal command advances wrong lesson");
                Check(!FtuePlayerCommands.NextOpening(save),"Opening only had one slide");
                Check(FtuePlayerCommands.NextOpening(save),"Opening command cannot complete");
                V077DomainChecks.CompletePrologue(save); // Default new-account encounter, not a shortcut to Tower.
            }
            else FtueRules.Advance(save);
            Check(FtueRules.ClaimStarter(save,gacha,inventory),"Headless first summon unavailable");
            Check(!FtueRules.ClaimStarter(save,gacha,inventory),"Reward duplicated");
            if(fresh)Check(FtuePlayerCommands.CompleteStarterReveal(save),"Real reveal cannot complete");
            else FtueRules.Advance(save);
            Check(NexusBaseRules.TryPlace(save,NexusBuildingType.Temple,-3,3,1,out _,out _),"Headless real construction failed");
            FtueRules.Tick(save,0); Check(save.ftue.step == FtueStep.Party,"Construction not observed");
            PartyManager party = objects.AddComponent<PartyManager>(); party.Initialize(inventory);
            if (!party.Contains(save.heroes[0].instanceId)) Check(party.Toggle(save.heroes[0].instanceId,out _),"Cannot choose survivor");
            Check(party.Toggle(save.heroes[1].instanceId,out _),"Cannot choose companion");
            if(fresh)Check(!TutorialNavigationRules.Allows(save,NexusPage.Mission),"Tower unlocks without confirming team");
            Check(FtueRules.ConfirmParty(save),"Cannot confirm team");
            if(fresh)Check(TutorialNavigationRules.Allows(save,NexusPage.Mission),"Confirmed team leaves Tower locked");
            int simulationTicks = 0;
            for(int floor=1;floor<=4;floor++)
            {
                if(fresh && floor==4)
                {
                    // Spend actual earlier-floor rewards and reinforce the team, as the Climb lesson recommends.
                    var currency=objects.AddComponent<CurrencyManager>();currency.RefreshFromSave();
                    for(int recruit=0;recruit<2;recruit++)
                    {
                        Check(TutorialNavigationRules.AllowsAction(save,"HeroSummon") && NexusEconomyRules.CanReceiveHeroes(save,1,out _),"Cannot reinforce before defense");
                        Check(currency.SpendGold(GachaUI.StandardCost),"Earlier floors cannot fund reinforcements");
                        var result=gacha.Pull(1,SummonTier.Standard);Check(result.Count==1 && inventory.Add(result[0]),"Paid reinforcement not received");
                        Check(party.Toggle(result[0].instanceId,out _),"Cannot assign reinforcement");
                    }
                }
                Check(CampaignRules.Rest(save,out _),"Cannot rest"); save.selectedTowerFloor=floor;
                string fixedDefinition=JsonUtility.ToJson(TowerRules.Record(save,floor,true));
                Check(CampaignRules.StartMission(save,out string message),"Cannot enter floor: "+message);
                MissionRun run=save.activeMission; run.briefingAcknowledged=true;
                MissionReplayRules.Begin(save,run);
                int ticks=0;
                while(run.phase==MissionPhase.Active && ticks++<10000)
                { MissionReplayRules.CaptureInput(save,run,0,0,false,false,true); MissionSimulation.Step(run,.05f,0,0,false,false,true); }
                simulationTicks+=ticks;
                if(fresh)
                {
                    Directory.CreateDirectory("Docs/0.67.0");
                    File.AppendAllText("Docs/0.67.0/fresh-floor-attempts.csv",DateTime.UtcNow.ToString("O")+","+floor+","+ticks+","+run.phase+","+save.worldDifficulty+","+run.objectiveIntegrity+"\n");
                    if(run.phase!=MissionPhase.Victory)File.WriteAllText("Docs/0.67.0/fresh-defeat-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".json",JsonUtility.ToJson(run,true));
                }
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
                if(fresh)Check(FtuePlayerCommands.ReviewSkill(save),"Genuine skill review failed");
                else {save.ftue.skillReviewed=true; FtueRules.Tick(save,0);}
                Check(save.ftue.step==FtueStep.Social,"Discovery not reviewable");
                if(fresh)Check(FtuePlayerCommands.ReviewSocial(save),"Social review failed");
                else {save.ftue.socialReviewed=true; FtueRules.Tick(save,0);}
            }
            Check(save.ftue.step==FtueStep.Hook,"Floor 5 hook missing");
            if(fresh)Check(FtuePlayerCommands.CompleteHook(save),"Cannot conclude hook"); else FtueRules.Advance(save);
            Check(save.ftue.step==FtueStep.Complete && save.missionReplays.Count==(fresh?5:4),"FTUE/replay recording incomplete");
            Check(save.ftue.metrics.Count==0,"Headless bot collected metrics without consent");
            if(fresh)
            {
                Check(!TutorialNavigationRules.Pending(save),"Completed tutorial leaves navigation locked");
                foreach(var record in save.missionReplays)
                {
                    var playback=MissionReplayRules.CreatePlayback(record,out var cursor,out var replayMessage);
                    Check(playback!=null,"Fresh replay unavailable: "+replayMessage);
                    int replayGuard=0;while(MissionReplayRules.StepPlayback(playback,cursor) && replayGuard++<10000) { }
                    Check(cursor.finished && cursor.checksumMatches,"Fresh-account replay diverged");
                }
                GameSaveService.Save(); var json=JsonUtility.ToJson(save);GameSaveService.Reload();
                Check(JsonUtility.ToJson(GameSaveService.Current)==json,"Production FTUE/replays lost on reload");
            }
            string evidenceFolder=fresh?"Docs/0.67.0":progression?"Docs/0.60.0":settlement?"Docs/0.59.0":newMortality?"Docs/0.57.0":"Docs/0.54.0";
            Directory.CreateDirectory(evidenceFolder);
            File.WriteAllText(evidenceFolder+"/headless-results.txt","PASS "+checks+"\nSeed: 810\nFloors: 1-4\nMortality rules: "+save.mortalityRulesVersion+"\nSimulation ticks: "+simulationTicks+"\nNo graphics, fake rewards, forced victories or fake skills.\n"+(fresh?"Production initialization; real v077 prologue before summons; 2 paid reinforcements before defense; 5 replay checksums verified; no direct step assignment.\n":""));
            Debug.Log("V054_HEADLESS_PASS "+checks); EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
        finally{if(objects!=null)UnityEngine.Object.DestroyImmediate(objects);freshStore?.Dispose();}
    }
}
