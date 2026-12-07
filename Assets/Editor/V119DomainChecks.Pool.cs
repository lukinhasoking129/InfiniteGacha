using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

public static partial class V119DomainChecks
{
    [Serializable] sealed class Progress
    {
        public HeroInstance[] heroes; public EquipmentInstance[] equipment; public PartyPresetState[] parties;
        public string[] party; public TowerFloorRecord[] tower; public MissionReplayRecord[] replays;
        public Progress(GameSaveData save) { heroes=save.heroes.ToArray(); equipment=save.equipmentInventory.ToArray();
            parties=save.partyPresets.ToArray(); party=save.partyHeroIds.ToArray(); tower=save.towerFloorRecords.ToArray(); replays=save.missionReplays.ToArray(); }
    }
    static void Pool()
    {
        var original = Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath); string sourceJson = JsonUtility.ToJson(original);
        var copy = UnityEngine.Object.Instantiate(original); foreach (var cue in copy.cues) cue.cooldown = 0;
        // In-memory clone only: no SetDirty/SaveAssets and no changes to the real catalogue.
        var node = new GameObject("V119 audio pool"); var manager = node.AddComponent<GameAudioManager>(); manager.Initialize(copy, 12);
        var listener = new GameObject("V119 listener position"); manager.SetListener(listener.transform);
        string before = JsonUtility.ToJson(GameSaveService.Current); int sources = node.GetComponentsInChildren<AudioSource>().Length;
        try
        {
            Check(sources == 15, "Fixed pool plus existing two music/one ambience sources");
            int first = -1;
            for (int i = 0; i < 16; i++)
            {
                manager.StopEffects(); Check(manager.TryPlay("weapon.sword"), "Variant cannot play");
                if (i > 0) Check(first != manager.LastVariant, "Immediate identical clip repetition"); first = manager.LastVariant;
            }
            manager.StopEffects();
            for (int i = 0; i < 200; i++) manager.TryPlay(new AudioCueRequested("step.stone", Vector3.zero, true, GameAudioRole.Footstep));
            Check(manager.ActiveVoices <= 2 && manager.DroppedByBudget > 0, "Footsteps saturated pool");
            for (int i = 0; i < 40; i++) manager.TryPlay("weapon.sword");
            Check(manager.ActiveVoices <= 10, "Ordinary voices consumed essential reserve");
            Check(manager.TryPlay("ui.confirm") && manager.TryPlay("combat.near-death"), "Essential voices not admitted during crowd");
            Check(manager.EssentialPlayed >= 1 && manager.BackgroundGain <= .5f, "Essential information has no mix space");
            manager.StopEffects();
            for(int i=0;i<10;i++)Check(manager.TryPlay(new AudioCueRequested("weapon.sword",role:GameAudioRole.Critical,emitter:"fill-"+i)),"Ordinary saturation");
            for(int i=0;i<2;i++)Check(manager.TryPlay(new AudioCueRequested("combat.near-death",emitter:"notice-"+i)),"Essential reserve saturation");
            Check(manager.TryPlay("combat.death") && manager.StolenVoices > 0, "Official death cannot preempt lower priority voice");
            manager.StopEffects();
            Check(!manager.TryPlay(new AudioCueRequested("weapon.sword", new Vector3(1000, 0, 0), true)) && manager.CulledByDistance == 1, "Inaudible distant source not culled");
            Check(!manager.TryPlay(new AudioCueRequested("weapon.sword", gain:float.NaN)), "Nonfinite request accepted");
            manager.SetCombatPaused(true); Check(!manager.TryPlay("weapon.sword") && manager.TryPlay("ui.confirm"), "Pause mutes UI or plays combat");
            manager.SetCombatPaused(false); Check(manager.TryPlay("weapon.sword"), "Resume did not release combat gate");
            manager.StopEffects(); int played = manager.PlayedCues; manager.TryPlay("voice.pain");
            Check(manager.PlayedCues == played, "Missing voice masquerades as speech");
            var request = new AudioCueRequested("weapon.sword");
            for (int i = 0; i < 128; i++) { manager.StopEffects(); manager.TryPlay(request); }
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) { manager.StopEffects(); manager.TryPlay(request); }
            allocated = GC.GetAllocatedBytesForCurrentThread() - allocated;
            Check(allocated == 0, "Warm active playback allocated managed bytes: " + allocated);
            Check(node.GetComponentsInChildren<AudioSource>().Length == sources, "Repeated playback grew sources");
            Check(before == JsonUtility.ToJson(GameSaveService.Current) && sourceJson == JsonUtility.ToJson(original), "Playback mutated campaign/RNG/catalogue");
            File.WriteAllText(folder + "/pool.txt", "12 pooled + 3 reserved loop sources; active <=12; footstep cap2; essential reserve2; priority preemption exercised; private no-repeat clip variation; distance culling; pause/UI; warm active managed allocation=" + allocated + "B/1000 requests. This is not native mixer CPU/FPS/audio latency/perceived intelligibility.");
            // Restore nonzero cooldown in the in-memory fixture, not in an imported asset.
            copy.cues.First(c => c.id == "weapon.sword").cooldown = .5f; manager.StopEffects();
            Check(manager.TryPlay(new AudioCueRequested("weapon.sword", emitter:"same")), "First emitter blocked");
            Check(!manager.TryPlay(new AudioCueRequested("weapon.sword", emitter:"same")) && manager.TryPlay(new AudioCueRequested("weapon.sword", emitter:"other")), "Cooldown incorrectly global or duplicate same emitter");
            typeof(GameAudioManager).GetMethod("AudioConfigurationChanged",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(manager,new object[]{true});
            Check(manager.TryPlay(new AudioCueRequested("weapon.sword",emitter:"same")),"Device reset retained stale DSP cooldown");
        }
        finally { ReleaseEditorFixture(node);UnityEngine.Object.DestroyImmediate(node); UnityEngine.Object.DestroyImmediate(listener); UnityEngine.Object.DestroyImmediate(copy); }
    }
    static void Determinism()
    {
        var node = new GameObject("V119 replay"); var fx = node.AddComponent<CombatPresentationController>(); fx.Initialize(null, Resources.Load<CombatFxProfile>("CombatPresentation/Profile"), false);
        var audio = node.AddComponent<GameAudioManager>(); audio.Initialize(Resources.Load<GameAudioCatalog>(GameAudioCatalog.ResourcePath));
        var router = node.AddComponent<GameAudioEventRouter>(); router.Initialize(null);
        var report = new StringBuilder("floor,steps_per_presented_batch,audio_off,audio_on,replay\n");
        try
        {
            foreach (int floor in new[] { 1, 2, 5, 20 }) foreach(int batch in new[]{1,2,3})
            {
                var off = AudioBattle(fx,router,floor,batch,false);
                var on = AudioBattle(fx,router,floor,batch,true);
                Check(off.Item1 == on.Item1 && off.Item2 == on.Item2 && off.Item3 == on.Item3, "Audio changed simulation/replay floor " + floor);
                report.AppendLine(floor + "," + batch + "," + off.Item1 + "," + on.Item1 + "," + on.Item3);
            }
            File.WriteAllText(folder + "/determinism.csv", report.ToString());
        }
        finally { ReleaseEditorFixture(node);UnityEngine.Object.DestroyImmediate(node); }
    }
    static Tuple<int,int,int> AudioBattle(CombatPresentationController fx,GameAudioEventRouter router,int floor,int batch,bool enabled)
    {
        var save=GameSaveService.Current;string previous=JsonUtility.ToJson(save);
        try
        {
            typeof(GameAudioEventRouter).GetMethod(enabled?"OnEnable":"OnDisable",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(router,null);
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new GameSaveData { tutorialCompleted=true,worldSeed=118053,worldName="Audio QA",worldDifficulty=WorldDifficulty.Standard,worldEnemyArchetype=WorldEnemyArchetype.Goblins }),save);
            GameAudioPreferences.Ensure(save);NexusBaseRules.InitializeNewLayout(save);
            var heroes=new System.Collections.Generic.List<HeroInstance>();
            for(int i=0;i<5;i++)
            {
                var hero=ModularCharacterChecks.ReviewHero(i%2==1);hero.instanceId="audio118-"+i;hero.starGrade=2;hero.level=8;
                hero.attack=12;hero.defense=8;hero.currentHealth=hero.maxHealth=90;hero.trust=hero.courage=hero.morale=80;
                heroes.Add(hero);save.heroes.Add(hero);
            }
            var run=MissionSimulation.Create(heroes,118000+floor*37,floor,save);run.briefingAcknowledged=true;save.activeMission=run;
            MissionSimulation.BeginBattle(run);MissionReplayRules.Begin(save,run);fx.ResetPresentation();fx.BindForValidation(null,run,null);
            int trace=17;
            for(int i=0;i<96&&run.phase==MissionPhase.Active;i++)
            {
                bool cast=i%29==0;MissionReplayRules.CaptureInput(save,run,0,0,false,cast,true);
                MissionSimulation.Step(run,.05f,0,0,false,cast,true);
                string logical=JsonUtility.ToJson(run);int rng=save.randomState;
                if((i+1)%batch==0){router.PumpCaptureForValidation();fx.TickForValidation(.05f*batch);}
                Check(logical==JsonUtility.ToJson(run)&&rng==save.randomState,"Presentation changed live unit/RNG");
                unchecked{trace=trace*31+MissionReplayRules.Checksum(run);}
            }
            router.PumpCaptureForValidation();
            if(run.phase==MissionPhase.Active){MissionReplayRules.RecordRetreat(save,run,true);MissionSimulation.Retreat(run,true);}
            var record=MissionReplayRules.Complete(save,run);Check(record!=null,"Replay missing");
            var playback=MissionReplayRules.CreatePlayback(record,out var cursor,out string message);Check(playback!=null,message);save.activeMission=playback;
            int guard=0;while(MissionReplayRules.StepPlayback(playback,cursor)&&guard++<200)router.PumpCaptureForValidation();router.PumpCaptureForValidation();
            Check(cursor.finished&&cursor.checksumMatches,"Replay audio path diverged");
            return Tuple.Create(MissionReplayRules.Checksum(run),trace,MissionReplayRules.Checksum(playback));
        }
        finally{JsonUtility.FromJsonOverwrite(previous,save);}
    }
    static void PreviousSave()
    {
        const string path = "Docs/0.115.0/SaveCompatibility/20261021-001442/previous-format46-fixture.json";
        if (!File.Exists(path)) { File.WriteAllText(folder + "/save.txt", "[pendente] Existing previous fixture missing; do not restore/recreate."); return; }
        string original = File.ReadAllText(path); var old = JsonUtility.FromJson<GameSaveData>(original);
        using (GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(old); GameSaveService.Reload(); var current = GameSaveService.Current;
            Check(current.saveVersion == 46 && current.gold == old.gold && current.gems == old.gems && current.randomState == old.randomState && current.equipmentRandomState == old.equipmentRandomState, "Disk load changed balances/RNG/version");
            Check(JsonUtility.ToJson(new Progress(current)) == JsonUtility.ToJson(new Progress(old)), "Disk load changed owned content/teams/Tower/replays");
            Check(current.highestTowerFloor == old.highestTowerFloor && current.missionReplays.Count == old.missionReplays.Count && current.partyPresets.Count == old.partyPresets.Count, "Disk load erased progress");
        }
        Check(File.ReadAllText(path) == original, "Existing fixture changed");
        File.WriteAllText(folder + "/save.txt", "[validado] Existing format46 fixture through real isolated disk store, no personal save/Docs restoration. Not a populated archive from0.117.0 or device migration certification.");
    }
}
