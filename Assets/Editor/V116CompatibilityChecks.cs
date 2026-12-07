using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V116CompatibilityChecks
{
    [Serializable] sealed class Progress
    {
        public int gold,gems,random,equipmentRandom,floor;
        public HeroInstance[] heroes;public EquipmentInstance[] equipment;public PartyPresetState[] parties;
        public string[] party;public TowerFloorRecord[] records;public MissionReplayRecord[] replays;
        public Progress(GameSaveData s){gold=s.gold;gems=s.gems;random=s.randomState;equipmentRandom=s.equipmentRandomState;floor=s.highestTowerFloor;
            heroes=s.heroes.ToArray();equipment=s.equipmentInventory.ToArray();parties=s.partyPresets.ToArray();party=s.partyHeroIds.ToArray();records=s.towerFloorRecords.ToArray();replays=s.missionReplays.ToArray();}
    }
    static int checks;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        string folder="Docs/0.116.0/Compatibility/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        GameObject node=null;var current=GameSaveService.Current;string original=JsonUtility.ToJson(current);
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated campaign required");
            // Existing, never restored. This exact preserved fixture was also tested in release0.115.1.
            const string previous="Docs/0.115.0/SaveCompatibility/20261021-001442/previous-format46-fixture.json";
            Check(File.Exists(previous),"Preserved previous fixture absent; do not regenerate");
            string source=File.ReadAllText(previous);var old=JsonUtility.FromJson<GameSaveData>(source);string expected=JsonUtility.ToJson(new Progress(old));
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);GameSaveService.Reload();
                Check(GameSaveService.Current.saveVersion==46&&expected==JsonUtility.ToJson(new Progress(GameSaveService.Current)),"Real disk load changed progress");
            }
            Check(source==File.ReadAllText(previous),"Existing fixture changed");
            File.WriteAllText(folder+"/save-scope.txt","Existing fixture, also used by0.115.1: "+previous+"\nSHA256-equivalent project hash="+GameSaveDiskStore.Hash(source)+
                "\nFormat46 unchanged. Empty history collections do not certify a populated replay archive. No personal save used or historical Docs restored.\n");
            var prefs=CombatPresentationPreferences.Ensure(current);prefs.enabled=true;prefs.reduceFlashes=prefs.reduceShake=false;
            node=new GameObject("V116 mobile/display-rate budgets");var fx=node.AddComponent<CombatPresentationController>();
            fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),true);
            var run=new MissionRun();var a=new CombatUnit{id="a",hp=100,maxHp=100,weapon=HeroWeapon.Mace};run.heroes.Add(a);
            for(int i=0;i<20;i++)run.enemies.Add(new CombatUnit{id="victim-"+i,enemy=true,hp=100,maxHp=100});fx.BindForValidation(null,run,null);
            int renderers=node.GetComponentsInChildren<Renderer>(true).Length,cameras=UnityEngine.Object.FindObjectsOfType<Camera>().Length;
            int textures=Resources.FindObjectsOfTypeAll<RenderTexture>().Length;var watch=System.Diagnostics.Stopwatch.StartNew();
            long memoryBefore=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
            foreach(float dt in new[]{.016667f,.033333f,.05f,.1f,.2f})
            {
                fx.ResetPresentation();int flashes=fx.ContactFlashes,numbers=fx.ProducedNumbers;
                foreach(var v in run.enemies){GameEventBus.Publish(new HeroHit(1,a.id,v.id,7));GameEventBus.Publish(new CriticalHit(1,a.id,v.id,7));}
                fx.TickForValidation(dt);Check(fx.ContactFlashes-flashes<=6,"Mobile contact batch cap");
                Check(fx.ProducedNumbers-numbers<=16&&fx.ActiveNumbers<=16,"Mobile number cap");
                for(int i=0;i<24;i++){fx.StressParticlesForValidation(4000);fx.TickForValidation(dt);Check(fx.PeakSpawnedPerFrame<=32&&fx.ActiveParticles<=256,"Mobile particle cap");}
            }
            for(int i=0;i<100;i++){fx.ResetPresentation();fx.enabled=false;fx.enabled=true;}
            Check(node.GetComponentsInChildren<Renderer>(true).Length==renderers,"Reset grew renderer objects");
            Check(UnityEngine.Object.FindObjectsOfType<Camera>().Length==cameras&&Resources.FindObjectsOfTypeAll<RenderTexture>().Length==textures,"FX created camera/RT resources");
            watch.Stop();File.WriteAllText(folder+"/budget.txt","Mobile logical-budget simulation on Windows, NOT device certification.\nPeakParticles="+fx.PeakParticles+"; PeakSpawn="+fx.PeakSpawnedPerFrame+
                "\n100reset/enable cycles; renderers="+renderers+"; cameras before/after="+cameras+"; RenderTextures before/after="+textures+
                "\nMeasured batch ms="+watch.Elapsed.TotalMilliseconds+"; managed bytes before="+memoryBefore+"; after="+UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()+
                "\nIncludes test assertions/stress, not per-impact cost or GC allocation metric. Rates are display dt probes, not certification of a speed selector.\n");
            File.WriteAllText(folder+"/result.txt","PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{if(node!=null)UnityEngine.Object.DestroyImmediate(node);JsonUtility.FromJsonOverwrite(original,current);}
    }
}
