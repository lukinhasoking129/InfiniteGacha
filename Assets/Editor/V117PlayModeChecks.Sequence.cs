using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static partial class V117PlayModeChecks
{
    static readonly HeroWeapon[] Weapons={HeroWeapon.LongSword,HeroWeapon.Mace,HeroWeapon.Spear,HeroWeapon.Crossbow,HeroWeapon.Pistol,HeroWeapon.Staff};
    static IEnumerator Run()
    {
        var quality=GameQualityProfile.Current;V105DomainChecks.Quality(GameQualityTier.Medium);
        var host=new GameObject("V117 isolated arena");var canvasNode=new GameObject("V117 arena canvas",typeof(RectTransform),typeof(Canvas));var canvas=canvasNode.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var controller=host.AddComponent<ExpeditionController>();controller.enabled=false;var arena=host.AddComponent<ExpeditionArenaView>();
        var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");arena.Initialize(controller,canvas,font);
        typeof(ExpeditionController).GetField("arena",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(controller,arena);
        var fx=host.AddComponent<CombatPresentationController>();fx.Initialize(null,Resources.Load<CombatFxProfile>("CombatPresentation/Profile"),false);fx.BeginValidationSampling();
        CombatPresentationController.UsePreviousWeaponMotionForValidation=!Candidate;
        var save=GameSaveService.Current;CombatPresentationPreferences.Ensure(save);save.combatPresentation.enabled=true;save.combatPresentation.reduceFlashes=save.combatPresentation.reduceShake=false;
        var target=WorldRenderTarget.Create(1280,720,"V117ActualArenaReview");var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
        var audit=new System.Text.StringBuilder("weapon,motion,length,local_mesh_min,local_mesh_max,grip_to_hand_m,LOD_count\n");Directory.CreateDirectory(Folder+"/Frames");
        if(Candidate)Directory.CreateDirectory(Folder+"/CombatFrames");
        try
        {
            int first=UnityEditor.SessionState.GetInt(First,0),count=UnityEditor.SessionState.GetInt(Count,6);
            for(int weaponIndex=first;weaponIndex<Mathf.Min(Weapons.Length,first+count);weaponIndex++)
            {
                var weapon=Weapons[weaponIndex];var a=V115DomainChecks.Sample(weapon);a.id="V117-attacker";a.x=-.7f;a.z=0;a.hp=a.maxHp=500;a.flash=a.attackEffect=0;
                var b=V115DomainChecks.Sample(HeroWeapon.Sword);b.id="V117-target";b.x=-.7f;b.z=-2.1f;b.hp=b.maxHp=500;b.enemy=true;b.flash=b.attackEffect=0;
                // A separate known aligned ranged fixture, not a runtime aim/pose correction.
                if(weapon==HeroWeapon.Crossbow)b.z=-4.2f;
                var run=new MissionRun{floor=1,phase=MissionPhase.Active,briefingAcknowledged=true,weather=MissionWeather.Clear,timeOfDay=MissionTimeOfDay.Day,battlefield=BattlefieldType.OpenPlains};run.heroes.Add(a);run.enemies.Add(b);run.controlledId=a.id;save.activeMission=run;
                arena.Open(run);fx.ResetPresentation();fx.BindForValidation(arena,run,arena.AudioCamera);yield return Frame();yield return Frame();
                var view=arena.PresentationActorForValidation(a.id);Check(view!=null&&view.MainGrip!=null,"Real equipped modular view missing "+weapon);
                var mesh=view.MainGrip.GetComponentsInChildren<MeshFilter>(true).First(m=>m.name=="MeshyLOD0");var visual=mesh.transform.parent;var lod=visual.GetComponent<LODGroup>();
                Check(lod!=null&&lod.lodCount==3,"Three LODs missing");var rotations=visual.GetComponentsInChildren<MeshFilter>(true).Select(m=>m.transform.localRotation).ToArray();
                string motion=ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));var clip=ModularCharacterFactory.Definition.motions.First(c=>c.name==motion);
                audit.AppendLine(weapon+","+motion+","+clip.length+",\""+mesh.sharedMesh.bounds.min+"\",\""+mesh.sharedMesh.bounds.max+"\","+Vector3.Distance(view.MainGrip.position,view.MainGrip.parent.position)+","+lod.lodCount);
                for(int frame=0;frame<36;frame++)
                {
                    a.attackEffect=frame==4?.18f:Mathf.Max(0,a.attackEffect-.05f);
                    if(frame==4)GameEventBus.Publish(new HeroHit(1,a.id,b.id,7));
                    string logical=JsonUtility.ToJson(run);int rng=save.randomState;fx.TickForValidation(.05f);arena.RenderState(run,false);
                    var camera=arena.AudioCamera;Vector3 focus=arena.PresentationPosition(a)+Vector3.up*1.1f;
                    camera.orthographic=true;camera.orthographicSize=2.8f;camera.transform.position=focus+new Vector3(4.5f,1.5f,-6);camera.transform.LookAt(focus);
                    fx.CompleteWeaponMotionForValidation();
                    var previous=camera.targetTexture;try{camera.targetTexture=target;camera.aspect=1280f/720;camera.Render();WorldTextureReadback.Into(target,pixels);}finally{camera.targetTexture=previous;}
                    Check(logical==JsonUtility.ToJson(run)&&rng==save.randomState,"Display mutated logical fixture/RNG");
                    var current=visual.GetComponentsInChildren<MeshFilter>(true);for(int i=0;i<current.Length;i++)Check(current[i].transform.localRotation==rotations[i],"Effects changed weapon orientation");
                    File.WriteAllBytes(Folder+"/Frames/"+(weaponIndex*36+frame).ToString("D4")+".jpg",pixels.EncodeToJPG(85));
                    if(frame==12||frame==20)File.WriteAllBytes(Folder+"/"+weapon+"-"+frame+".png",pixels.EncodeToPNG());
                    if(Candidate)
                    {
                        // Same stable direction, actual default arena zoom. No hidden motion or enlarged FX.
                        camera.orthographicSize=9.4f;
                        try{camera.targetTexture=target;camera.Render();WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(Folder+"/CombatFrames/"+(weaponIndex*36+frame).ToString("D4")+".jpg",pixels.EncodeToJPG(85));}
                        finally{camera.targetTexture=previous;camera.orthographicSize=2.8f;}
                    }
                    yield return Frame();
                }
                // Close views expose hand contact without FX particles as a separate audit image.
                fx.ResetPresentation();var grip=view.MainGrip.position;var close=arena.AudioCamera;close.orthographicSize=.55f;close.transform.position=grip+new Vector3(3,.5f,-4);close.transform.LookAt(grip);
                var prior=close.targetTexture;try{close.targetTexture=target;close.Render();WorldTextureReadback.Into(target,pixels);File.WriteAllBytes(Folder+"/"+weapon+"-Grip.png",pixels.EncodeToPNG());}finally{close.targetTexture=prior;}
                arena.Close();yield return Frame();GC.Collect();var unload=Resources.UnloadUnusedAssets();while(!unload.isDone)yield return null;
            }
            File.WriteAllText(Folder+"/rig-audit.csv",audit.ToString());
            File.WriteAllText(Folder+"/capture.json",JsonUtility.ToJson(new CaptureReceipt{candidate=Candidate,first=first,count=count,frames=count*36,framing=2.8f},true));
            File.WriteAllText(Folder+"/scope.txt",count*36+"actual frames,"+count+"weapons,36frames each,20fps intended. Controlled actions, not simulation timing. Same camera/light/fixture before and after. No HUD/audio.\nBaseline mode retains previous runtime paths with editor-only switch; original-source audit also preserved separately.\nPeakParticles="+fx.PeakParticles+"; peakSpawn="+fx.PeakSpawnedPerFrame+"; bindings="+fx.WeaponBindings+"; trailSamples="+fx.WeaponTrailSamples+"; flashes="+fx.MuzzleFlashes+"; bolts="+fx.VisibleBolts+"; rejectedAim="+fx.RejectedAimReconstructions+"; strokePeak="+fx.PeakWeaponStrokes);
        }
        finally{CombatPresentationController.UsePreviousWeaponMotionForValidation=false;arena.Close();target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(pixels);UnityEngine.Object.DestroyImmediate(host);UnityEngine.Object.DestroyImmediate(canvasNode);V105DomainChecks.Quality(quality);}
    }
    [Serializable] sealed class CaptureReceipt {public bool candidate;public int first,count,frames;public float framing;}
}
