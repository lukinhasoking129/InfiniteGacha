using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

public static partial class V1212HeroPlayModeChecks
{
    static void ActualFactoryReview(ModularCharacterDefinition kit,Camera camera,RenderTexture target,Texture2D pixels,string folder)
    {
        var cache=typeof(ModularCharacterFactory).GetField("cached",BindingFlags.Static|BindingFlags.NonPublic);var prior=cache.GetValue(null);
        var old=Object.Instantiate(kit);old.defaultMaleBodyVariantId=old.defaultFemaleBodyVariantId=null;
        var rows=new List<string>{"Sex,Weapon,Armor,LOD,Renderers,Triangles"};
        try{
            foreach(var weapon in new[]{HeroWeapon.Sword,HeroWeapon.Mace,HeroWeapon.Spear,HeroWeapon.Crossbow,HeroWeapon.Pistol,HeroWeapon.Wand}){
                var actors=new List<GameObject>();
                try{
                    foreach(bool female in new[]{false,true}){
                        var unit=V115DomainChecks.Sample(weapon);unit.gender=female?HeroGender.Feminino:HeroGender.Masculino;
                        unit.armor=female?HeroArmor.Leather:HeroArmor.None;unit.visualSeed=female?121212:121213;
                        unit.offHandWeapon=weapon==HeroWeapon.Sword?HeroWeapon.Shield:HeroWeapon.None;
                        string logical=JsonUtility.ToJson(unit);cache.SetValue(null,kit);
                        var actor=ProceduralAvatarFactory.Build(unit,null,0);actors.Add(actor);var view=actor.GetComponent<ModularCharacterView>();
                        view.enabled=false;actor.GetComponent<ProceduralAvatarMotion>().enabled=false;
                        Check(!string.IsNullOrEmpty(view.SelectedBodyVariantId),"Actual factory uses old body");
                        string motion=ModularCharacterView.AttackMotion(EquipmentTaxonomyRules.Family(weapon));view.Sample(motion,.20f);
                        foreach(var group in actor.GetComponentsInChildren<LODGroup>(true))if(group.enabled)group.ForceLOD(0);
                        for(int lod=0;lod<3;lod++){
                            var renderers=V1212HeroFactoryCosts.AtLod(actor,lod).ToArray();long tris=renderers.Sum(V1212HeroFactoryCosts.Triangles);
                            Check(tris<kit.maxLod0Triangles&&renderers.Length<=kit.maxActiveRenderers,"Actual equipped character exceeds budget: "+weapon+" "+tris);
                            rows.Add((female?"Female":"Male")+","+weapon+","+unit.armor+","+lod+","+renderers.Length+","+tris);
                        }
                        // Same approved rig, clip, proportions, sockets and real Meshy geometry.
                        // Compare its physical weapon transform, not the hidden placeholder.
                        cache.SetValue(null,old);var reference=ProceduralAvatarFactory.Build(unit,null,0);
                        try{
                            var legacy=reference.GetComponent<ModularCharacterView>();legacy.enabled=false;reference.GetComponent<ProceduralAvatarMotion>().enabled=false;legacy.Sample(motion,.20f);
                            var actual=actor.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Meshy."+weapon);
                            var expected=reference.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Meshy."+weapon);
                            Check(Vector3.Distance(actual.position,expected.position)<.002f&&Quaternion.Angle(actual.rotation,expected.rotation)<.01f,"Real equipped weapon orientation/aim/grip changed: "+weapon);
                        }finally{Object.DestroyImmediate(reference);}
                        cache.SetValue(null,kit);Check(logical==JsonUtility.ToJson(unit),"Factory changed official unit");
                        actor.transform.position=new Vector3(female?.72f:-.72f,0,0);
                    }
                    Capture(camera,target,pixels,folder+"/Factory-"+weapon+".png");
                }finally{foreach(var actor in actors)Object.DestroyImmediate(actor);}
            }
            File.WriteAllLines(folder+"/actual-factory-costs.csv",rows);
        }finally{cache.SetValue(null,prior);Object.DestroyImmediate(old);}
    }
    static void ArenaReviewIsolated(string folder)
    {
        var cache=typeof(ModularCharacterFactory).GetField("cached",BindingFlags.Static|BindingFlags.NonPublic);var prior=cache.GetValue(null);
        using(var scope=new V1212HeroAssetBuilder.KitScope())using(var arenaStore=GameSaveService.OpenIsolatedValidationStore())
        try{cache.SetValue(null,scope.kit);ArenaReview(scope.kit,folder);}finally{cache.SetValue(null,prior);}
    }
    static void ArenaReview(ModularCharacterDefinition kit,string folder)
    {
        var host=new GameObject("V1212 current real arena");var node=new GameObject("V1212 arena canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        var quality=GameQualityProfile.Current;
        try{
            V105DomainChecks.Quality(GameQualityTier.Low);
            var canvas=node.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var controller=host.AddComponent<ExpeditionController>();controller.enabled=false;
            var arena=host.AddComponent<ExpeditionArenaView>();arena.Initialize(controller,canvas,Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            typeof(ExpeditionController).GetField("arena",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(controller,arena);
            var run=(MissionRun)typeof(V120PlayModeChecks).GetMethod("Fixture",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
            for(int i=0;i<run.heroes.Count;i++){run.heroes[i].gender=i%2==0?HeroGender.Masculino:HeroGender.Feminino;run.heroes[i].visualSeed=121210+i;}
            string logical=JsonUtility.ToJson(run);int rng=GameSaveService.Current.randomState;
            arena.Open(run);arena.RenderState(run,true);
            foreach(var hero in run.heroes)Check(!string.IsNullOrEmpty(arena.PresentationActorForValidation(hero.id)?.SelectedBodyVariantId),"Arena did not select provided body");
            var sceneCamera=arena.AudioCamera;Vector3 focus=arena.PresentationPosition(run.heroes[2])+Vector3.up*.7f;
            sceneCamera.orthographic=true;sceneCamera.orthographicSize=5.0f;sceneCamera.transform.position=focus+new Vector3(2.5f,4,-8);sceneCamera.transform.LookAt(focus);
            sceneCamera.Render();var output=sceneCamera.targetTexture;Check(output!=null,"Arena target absent");
            var texture=new Texture2D(output.width,output.height,TextureFormat.RGB24,false);
            try{WorldTextureReadback.Into(output,texture);File.WriteAllBytes(folder+"/Actual-Arena.png",texture.EncodeToPNG());}finally{Object.DestroyImmediate(texture);}
            Check(logical==JsonUtility.ToJson(run)&&rng==GameSaveService.Current.randomState,"Arena presentation altered logical fixture/RNG");
            arena.Close();File.WriteAllText(folder+"/arena-scope.txt","Actual ExpeditionArenaView and ProceduralAvatarFactory, disposable existing v120 fixture, five new-body human allies. Paused static current-world capture, not a live fight, HUD audit, FPS or device certification. No original campaign loaded/written.");
        }finally{Object.DestroyImmediate(host);Object.DestroyImmediate(node);V105DomainChecks.Quality(quality);}
    }
}
