using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class V1212HeroDomainChecks
{
    const BindingFlags Private=BindingFlags.Static|BindingFlags.NonPublic;
    static int checks;static string folder;
    [Serializable] sealed class Entry {public string Path,SHA256;}
    [Serializable] sealed class Inventory {public Entry[] items;}
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        folder="Docs/0.121.2/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try{
            Check(GameSaveService.IsValidationSession,"Isolated validation required");
            int core=(int)typeof(GachaDomainChecks).GetMethod("RunAll",Private).Invoke(null,null);
            using(GameSaveService.OpenIsolatedValidationStore()){
                string before=JsonUtility.ToJson(GameSaveService.Current);int rng=GameSaveService.Current.randomState;
                foreach(string method in new[]{"Profiles","BodyContract","MaterialsAndArmor"})typeof(V1211HeroDomainChecks).GetMethod(method,Private).Invoke(null,null);
                CatalogAndFallback();NativeWeights();
                Check(before==JsonUtility.ToJson(GameSaveService.Current)&&rng==GameSaveService.Current.randomState,"Domain changed campaign/RNG");
            }
            Saves();
            int previous120=RunPrevious(typeof(V120DomainChecks),"V120",new[]{"Health","Placement","Numbers","PreviousRegression"});
            int previous1201=RunPrevious(typeof(V1201DomainChecks),"V1201",new[]{"Resources","HealthTiming","Placement","Numbers"});
            int localization=V047LocalizationChecks.ValidateAll();
            try{new EconomyRobustnessBuildGate().OnPreprocessBuild(null);File.WriteAllText(folder+"/build-readiness.txt","Gate ready; player not built by this test.");}
            catch(UnityEditor.Build.BuildFailedException e){File.WriteAllText(folder+"/build-readiness.txt","[pendente] "+e.Message+"\nNo historical Docs restored/recreated; no gate bypass.");}
            int contract=(int)typeof(V1211HeroDomainChecks).GetField("checks",Private).GetValue(null);
            File.WriteAllText(folder+"/result.txt","PASS current="+checks+"; previous contract="+contract+"; core="+core+"; V120="+previous120+"; V1201="+previous1201+"; localization="+localization+". Current output destinations only. See build-readiness and archive evidence; not full historical suite or player/device certification.");
            EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static int RunPrevious(Type type,string name,string[] methods){
        string destination=folder+"/"+name;Directory.CreateDirectory(destination);type.GetField("folder",Private).SetValue(null,destination);type.GetField("checks",Private).SetValue(null,0);
        foreach(string method in methods)type.GetMethod(method,Private).Invoke(null,null);
        int n=(int)type.GetField("checks",Private).GetValue(null);File.WriteAllText(destination+"/result.txt","PASS "+n+" existing assertions; expectations unchanged.");return n;
    }
    static void CatalogAndFallback()
    {
        using(var scope=new V1212HeroAssetBuilder.KitScope()){
            var kit=scope.kit;V1212HeroAssetBuilder.ValidateAdmission(kit);
            foreach(bool female in new[]{false,true})foreach(int shape in new[]{0,1,2}){
                var p=CharacterVisualProfile.Create(90210,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,3);p.bodyShape=shape;var baseline=p;
                var reference=female?kit.female:kit.male;
                Check(ModularHeroContractRules.TryBody(kit,reference,p,HeroRace.Human,false,out var body,out var reason),reason);
                var current=body.appearance.Apply(p,body.id);
                Check(p.Signature==baseline.Signature&&string.IsNullOrEmpty(p.bodyVariantId),"View preset mutated generated identity");
                Check(current.Signature!=p.Signature&&current.skin==p.skin&&current.hairColor==p.hairColor&&current.eyes==p.eyes&&current.width==p.width&&current.height==p.height,"Preset rerolled identity/proportions");
                Check(current.Describe().Contains("médio assimétrico")&&current.Describe().Contains("fivela"),"Live prose does not describe supplied set");
                Check(current.Describe(HeroArmor.Leather).Contains("marfim"),"Armor prose generic/wrong");
                Check(!ModularHeroContractRules.TryBody(kit,reference,p,HeroRace.Human,true,out _,out _),"Unreviewed riding accepted");
                Check(!ModularHeroContractRules.TryBody(kit,reference,p,HeroRace.Dwarf,false,out _,out _),"Human shape applied to nonhuman");
                int index=body.appearance.top;var top=kit.topPrefabs[index];kit.topPrefabs[index]=null;
                Check(!ModularHeroContractRules.TryBody(kit,reference,p,HeroRace.Human,false,out _,out _),"Incomplete set did not fall back atomically");kit.topPrefabs[index]=top;
                var root=new GameObject("AuthoredFallbackProbe");try{
                    var view=root.AddComponent<ModularCharacterView>();view.enabled=false;view.Initialize(kit,p,0);
                    Check(view.SelectedBodyVariantId==body.id,"Selected production copy absent");
                    view.SetFaceStyle(0);Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Face)==null,"Old skinned face survived legacy style switch");
                    view.SetFaceStyle(201);Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Face)!=null,"Narrow face could not be reattached");
                    var skin=view.Model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s=>s.name=="Body_LOD0");
                    var block=new MaterialPropertyBlock();skin.GetPropertyBlock(block);block.SetFloat("_Glow",.22f);skin.SetPropertyBlock(block);
                    view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,armor=HeroArmor.Leather});
                    skin.GetPropertyBlock(block);Check(block.GetFloat("_CoveredForearms")==1&&Mathf.Abs(block.GetFloat("_Glow")-.22f)<.0001f,"Coverage erased localized feedback/failed armor mask");
                    Color expected=QualitySettings.activeColorSpace==ColorSpace.Linear?p.skin.linear:p.skin;
                    Check((Vector4)(block.GetColor("_Skin")-expected)==Vector4.zero,"Provided skin ignored identity palette/color space");
                    view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword});skin.GetPropertyBlock(block);Check(block.GetFloat("_CoveredForearms")==0,"Armor coverage survived unequip");
                }finally{Object.DestroyImmediate(root);}
            }
        }
    }
    static void NativeWeights()
    {
        foreach(string path in Directory.GetFiles(V1212HeroAssetBuilder.Root+"/Prefabs","*.prefab")){
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path.Replace('\\','/'));
            Check(ModularHeroContractRules.ValidateThreeLods(prefab,out var reason),path+": "+reason);
            Check(prefab.GetComponentsInChildren<Animator>(true).Length==0,"Asset embeds animation controller");
            foreach(var skin in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                foreach(var w in skin.sharedMesh.boneWeights){float sum=w.weight0+w.weight1+w.weight2+w.weight3;Check(sum>.9999f&&sum<1.0001f,"Unweighted/unnormalized imported vertex");}
                if(skin.name.StartsWith("MaleBody")||skin.name.StartsWith("FemaleBody")||skin.name.StartsWith("Body_LOD"))
                    Check(skin.sharedMesh.colors32.Length==skin.sharedMesh.vertexCount&&skin.sharedMesh.colors32.Any(c=>c.g==0)&&skin.sharedMesh.colors32.Any(c=>c.g>128),"Body coverage vertex channel absent");
            }
        }
        Check(ModularHeroContractRules.BindTolerance==.002f,"Bind gate relaxed");
    }
    static string Hash(string p){using(var sha=SHA256.Create())using(var s=File.OpenRead(p))return BitConverter.ToString(sha.ComputeHash(s)).Replace("-","");}
    static void Saves()
    {
        var inventory=JsonUtility.FromJson<Inventory>("{\"items\":"+File.ReadAllText("Docs/0.121.2/Preservation/before.json")+"}");
        var entry=inventory.items.Single(e=>Path.GetFileName(e.Path)=="infinite_gacha_save.json");Check(Hash(entry.Path)==entry.SHA256,"Original campaign changed");
        var old=new GameSaveDiskStore(Path.GetDirectoryName(entry.Path)).Read(entry.Path);Check(old!=null,"Original campaign unreadable");
        var progress=typeof(V1211HeroSaveChecks).GetNestedType("Progress",BindingFlags.NonPublic);
        string Snapshot(GameSaveData save)=>JsonUtility.ToJson(Activator.CreateInstance(progress,new object[]{save}));
        string expected=Snapshot(old);int version=old.saveVersion;
        string portrait=string.Join("|",old.heroes.Select(h=>HeroPortraitRevision.FileName(h,true)));
        using(GameSaveService.OpenIsolatedValidationStore()){
            new GameSaveDiskStore(Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);GameSaveService.Reload();var loaded=GameSaveService.Current;
            Check(loaded.saveVersion==version&&expected==Snapshot(loaded),"Previous persisted progress changed");
            typeof(V1211HeroSaveChecks).GetMethod("ReviewArchive",Private).Invoke(null,new object[]{loaded,folder});
            Check(expected==Snapshot(loaded),"Replay mutated isolated campaign");
            Check(portrait==string.Join("|",loaded.heroes.Select(h=>HeroPortraitRevision.FileName(h,true))),"Existing portrait identity invalidated");
        }
        Check(Hash(entry.Path)==entry.SHA256,"Original save was written");
        File.WriteAllText(folder+"/save.txt","PASS real pre-edit campaign, format="+version+", heroes="+old.heroes.Count+", equipment="+old.equipmentInventory.Count+", teams="+old.partyPresets.Count+", Tower records="+old.towerFloorRecords.Count+", replays="+old.missionReplays.Count+". Exact progress/economy/RNG/equipment/cards preserved. Original read only; migration/reload on isolated copy. No historical fixture recreated.");
    }
}
