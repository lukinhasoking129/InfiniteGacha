using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static partial class V117DomainChecks
{
    [Serializable] sealed class Progress
    {
        public HeroInstance[] heroes;public EquipmentInstance[] equipment;public PartyPresetState[] parties;public string[] party;
        public TowerFloorRecord[] tower;public MissionReplayRecord[] replays;public int floor;
        public Progress(GameSaveData s){heroes=s.heroes.ToArray();equipment=s.equipmentInventory.ToArray();parties=s.partyPresets.ToArray();party=s.partyHeroIds.ToArray();tower=s.towerFloorRecords.ToArray();replays=s.missionReplays.ToArray();floor=s.highestTowerFloor;}
    }
    static int checks;static string folder;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
    public static void RunBatch()
    {
        folder="Docs/0.117.0/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        var save=GameSaveService.Current;string before=JsonUtility.ToJson(save);float scale=Time.timeScale;GameObject node=null;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");CombatFxProfileEditor.Validate();
            int baseline=(int)typeof(GachaDomainChecks).GetMethod("RunAll",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
            Check(baseline>=505,"Original domain suite count");File.WriteAllText(folder+"/original-domain.txt","PASS "+baseline+" existing checks; invoked pure RunAll, no historical Docs restored.");
            var prefs=CombatPresentationPreferences.Ensure(save);prefs.enabled=true;prefs.reduceFlashes=prefs.reduceShake=prefs.noBlood=false;
            node=new GameObject("V117 domain display");var fx=node.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);
            Profiles();GeometryAndMotion(fx,prefs);Replay(fx);PreviousSave();MobileBudgets();
            Check(Time.timeScale==scale,"Presentation changed global time scale");
            File.WriteAllText(folder+"/result.txt","PASS "+checks+" new checks plus"+baseline+" existing core checks. No device/FPS or full historical-suite certification.");Debug.Log("V117_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
        finally{if(node!=null)UnityEngine.Object.DestroyImmediate(node);JsonUtility.FromJsonOverwrite(before,save);}
    }
    static void Profiles()
    {
        foreach(var weapon in new[]{HeroWeapon.LongSword,HeroWeapon.Mace,HeroWeapon.Spear,HeroWeapon.Crossbow,HeroWeapon.Pistol,HeroWeapon.Staff,HeroWeapon.ShortSword,HeroWeapon.Dagger})
        {var p=WeaponMotionProfile.For(weapon);Check(p.enabled&&p.Active((p.from+p.to)*.5f)&&!p.Active(0)&&!p.Active(.99f),"Phase policy "+weapon);}
        Check(WeaponMotionProfile.For(HeroWeapon.LongSword).life>WeaponMotionProfile.For(HeroWeapon.ShortSword).life,"Short/long identity collapsed");
        foreach(var weapon in new[]{HeroWeapon.Shield,HeroWeapon.Chakram,HeroWeapon.Bow,HeroWeapon.Flail,HeroWeapon.Musket,HeroWeapon.Nodachi,HeroWeapon.Grimoire})Check(!WeaponMotionProfile.For(weapon).enabled,"Unaudited variant silently expanded "+weapon);
    }
    static void GeometryAndMotion(CombatPresentationController fx,CombatPresentationPreferences prefs)
    {
        foreach(var weapon in new[]{HeroWeapon.Sword,HeroWeapon.LongSword,HeroWeapon.Mace,HeroWeapon.Spear,HeroWeapon.Crossbow,HeroWeapon.Pistol,HeroWeapon.Staff,HeroWeapon.ShortSword,HeroWeapon.Dagger})foreach(bool female in new[]{false,true})
        {
            var unit=V115DomainChecks.Sample(weapon);unit.id="V117-unit";unit.gender=female?HeroGender.Feminino:HeroGender.Masculino;unit.flash=unit.attackEffect=0;unit.hp=unit.maxHp=500;
            var avatar=ProceduralAvatarFactory.Build(unit,null,29);var view=avatar.GetComponent<ModularCharacterView>();view.enabled=false;avatar.GetComponent<ProceduralAvatarMotion>().enabled=false;
            try
            {
                foreach(var binding in avatar.GetComponentsInChildren<MeshyWeaponSocket>(true))binding.RefreshNow();
                var anchor=WeaponMotionAnchor.Bind(view,weapon);Check(anchor!=null,"Native anchor absent "+weapon);
                var visual=anchor.mesh.transform.parent;var meshes=visual.GetComponentsInChildren<MeshFilter>(true);var rotations=meshes.Select(m=>m.transform.localRotation).ToArray();var scales=meshes.Select(m=>m.transform.localScale).ToArray();
                Check(visual.GetComponent<LODGroup>().lodCount==3,"LOD changed");
                var run=new MissionRun();run.heroes.Add(unit);var victim=new CombatUnit{id="V117-victim",enemy=true,hp=500,maxHp=500};run.enemies.Add(victim);fx.BindForValidation(null,run,null);fx.ResetPresentation();
                string campaign=JsonUtility.ToJson(GameSaveService.Current);int trails=fx.WeaponTrailSamples,flashes=fx.MuzzleFlashes,bolts=fx.VisibleBolts;
                for(int i=0;i<44;i++)
                {
                    unit.attackEffect=i==3?.18f:Mathf.Max(0,unit.attackEffect-.05f);
                    // Align the known resolved target with the real held frame, not the reverse.
                    Vector3 fact=anchor.Tip+anchor.Forward*2;victim.x=fact.x;victim.z=fact.z;victim.elevation=fact.y-1.15f;
                    if(i==(weapon==HeroWeapon.Crossbow?10:3))GameEventBus.Publish(new HeroHit(1,unit.id,victim.id,7));
                    string state=JsonUtility.ToJson(run);fx.TickForValidation(.05f);view.Apply(unit,fx.TimeSource.Clock);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);fx.CompleteWeaponMotionForValidation();
                    Check(state==JsonUtility.ToJson(run),"FX changed simulation/unit");
                    for(int m=0;m<meshes.Length;m++)Check(meshes[m].transform.localRotation==rotations[m]&&meshes[m].transform.localScale==scales[m],"FX changed grip/edge/scale");
                    Check(fx.ActiveWeaponStrokes<=128&&fx.SpawnedThisFrame<=fx.FrameSpawnLimit,"Unbounded stroke budget");
                }
                if(WeaponMotionProfile.For(weapon).Trail)Check(fx.WeaponTrailSamples>trails,"No observed trail samples "+weapon);
                if(weapon==HeroWeapon.Pistol)Check(fx.MuzzleFlashes==flashes+1,"One confirmed pistol action should flash once");
                if(weapon==HeroWeapon.Crossbow)Check(fx.VisibleBolts==bolts+1,"Confirmed aligned crossbow action has no bolt");
                Check(campaign==JsonUtility.ToJson(GameSaveService.Current),"Read-only sampling changed campaign/RNG");
                int bindings=fx.WeaponBindings;float clock=fx.TimeSource.Clock;fx.TickForValidation(.1f,true);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);fx.CompleteWeaponMotionForValidation();
                Check(fx.TimeSource.Clock==clock&&fx.WeaponBindings==bindings,"Pause advanced/rebound weapon");
                prefs.enabled=false;fx.TickForValidation(.05f);fx.CompleteWeaponMotionForValidation();Check(fx.ActiveWeaponStrokes==0&&fx.ActiveParticles==0,"Effects off retained trails");prefs.enabled=true;
                fx.ResetPresentation();prefs.reduceFlashes=true;GameSaveService.Current.accessibilityReduceMotion=true;
                int reducedTrails=fx.WeaponTrailSamples,reducedFlashes=fx.MuzzleFlashes;
                for(int i=0;i<36;i++)
                {
                    unit.attackEffect=i==2?.18f:Mathf.Max(0,unit.attackEffect-.05f);
                    if(i==2)GameEventBus.Publish(new HeroHit(1,unit.id,victim.id,7));
                    fx.TickForValidation(.05f);view.Apply(unit,fx.TimeSource.Clock);fx.SampleWeaponMotion(view,unit,fx.TimeSource.Clock);fx.CompleteWeaponMotionForValidation();
                }
                Check(fx.WeaponTrailSamples==reducedTrails&&fx.MuzzleFlashes==reducedFlashes,"Reduced motion/flashes ignored");
                prefs.reduceFlashes=false;GameSaveService.Current.accessibilityReduceMotion=false;
                for(int i=0;i<20;i++)fx.ResetPresentation();Check(fx.GetComponentsInChildren<MeshRenderer>(true).Length==2,"Motion allocated renderers per weapon/reset");
            }
            finally{UnityEngine.Object.DestroyImmediate(avatar);fx.ResetPresentation();}
        }
    }
    static void Replay(CombatPresentationController fx)
    {
        var method=typeof(V053DomainChecks).GetMethod("RunFloor",BindingFlags.Static|BindingFlags.NonPublic);var report=new System.Text.StringBuilder("floor,off,on,replay\n");
        foreach(int floor in new[]{1,2,5,20})
        {
            var off=(Tuple<int,int,int>)method.Invoke(null,new object[]{fx,floor,false});var on=(Tuple<int,int,int>)method.Invoke(null,new object[]{fx,floor,true});
            Check(off.Item1==on.Item1&&off.Item2==on.Item2&&off.Item3==on.Item3,"Effects changed replay/simulation "+floor);report.AppendLine(floor+","+off.Item1+","+on.Item1+","+on.Item3);
        }
        File.WriteAllText(folder+"/determinism.csv",report.ToString());
    }
    static void PreviousSave()
    {
        const string path="Docs/0.115.0/SaveCompatibility/20261021-001442/previous-format46-fixture.json";
        if(!File.Exists(path)){File.WriteAllText(folder+"/save.txt","[pendente] Existing previous fixture missing; do not restore/recreate.");return;}
        string original=File.ReadAllText(path);var old=JsonUtility.FromJson<GameSaveData>(original);
        using(GameSaveService.OpenIsolatedValidationStore())
        {
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);GameSaveService.Reload();var current=GameSaveService.Current;
            Check(current.saveVersion==46&&current.gold==old.gold&&current.gems==old.gems&&current.randomState==old.randomState&&current.equipmentRandomState==old.equipmentRandomState,"Disk load changed balances/RNG/version");
            Check(JsonUtility.ToJson(new Progress(current))==JsonUtility.ToJson(new Progress(old)),"Disk load changed hero/equipment/team/Tower/replay progress");
        }
        Check(File.ReadAllText(path)==original,"Existing fixture changed");File.WriteAllText(folder+"/save.txt","[validado] Existing format46 fixture (also used by0.115.1) through real isolated disk store. No personal save or restored Docs. Not a populated replay-archive test.");
    }
}
