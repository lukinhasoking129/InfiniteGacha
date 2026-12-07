using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class V1211HeroDomainChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        string folder="Docs/0.121.1/Domain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try
        {
            Check(GameSaveService.IsValidationSession,"Validation store required");
            int core=(int)typeof(GachaDomainChecks).GetMethod("RunAll",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                string before=JsonUtility.ToJson(GameSaveService.Current);int rng=GameSaveService.Current.randomState;float time=Time.timeScale;
                Profiles();BodyContract();MaterialsAndArmor();
                Check(before==JsonUtility.ToJson(GameSaveService.Current)&&rng==GameSaveService.Current.randomState,"Presentation changed save/RNG");
                Check(time==Time.timeScale,"Presentation changed global time");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+" current contract assertions; core="+core+". Current BEFORE profile reference, no recovered goldens. Fixtures use existing authored geometry, not admission of new Meshy heroes. Not full historical suite/build/devices.");
            try{new EconomyRobustnessBuildGate().OnPreprocessBuild(null);File.WriteAllText(folder+"/build-readiness.txt","Gate ready; player not built by this test.");}
            catch(UnityEditor.Build.BuildFailedException e){File.WriteAllText(folder+"/build-readiness.txt","[pendente] "+e.Message+"\nNo historical Docs restored.");}
            Debug.Log("V1211_HERO_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void Profiles()
    {
        foreach(int seed in new[]{0,1,-1,int.MaxValue,int.MinValue,10921,12110,8821})
        foreach(HeroGender gender in new[]{HeroGender.Masculino,HeroGender.Feminino})
        foreach(HeroRole role in Enum.GetValues(typeof(HeroRole)))foreach(int stars in new[]{1,3,5})
        {
            var old=V1211ProfileReference.Create(seed,gender,role,stars);var current=CharacterVisualProfile.Create(seed,gender,role,stars);
            Check(current.Signature==V1211ProfileReference.Signature(old),"Legacy signature/stream drift");
            Check(current.skin==old.skin&&current.hairColor==old.hairColor&&current.cloth==old.cloth&&current.eyes==old.eyes,"Legacy palette drift");
            Check(string.IsNullOrEmpty(current.bodyVariantId),"Generated profile opted into body catalog");
            current.bodyVariantId="technical.female";Check(current.Signature!=V1211ProfileReference.Signature(old),"Explicit body has stale cache key");
        }
        Check((int)ModularAttachmentSlot.Face==0&&(int)ModularAttachmentSlot.Top==1&&(int)ModularAttachmentSlot.Bottom==2&&(int)ModularAttachmentSlot.Boots==3,"Existing slot IDs changed");
        Check(!ModularHeroContractRules.Supports(ModularBodyShapes.All,-1)&&!ModularHeroContractRules.Supports(ModularBodyShapes.All,33),"Invalid shape wraps bit shift");
    }
    static void BodyContract()
    {
        using(var fixture=new V1211HeroFixtures())
        {
            var p=CharacterVisualProfile.Create(12111,HeroGender.Feminino,HeroRole.Vanguard,2);p.bodyShape=0;
            var candidate=fixture.Body(true);
            Check(ModularHeroContractRules.ValidateBody(fixture.kit.female,candidate,0,true,out var reason),reason);
            var entry=new ModularBodyVariant{id="technical.female",prefab=candidate,female=true,approvedForProduction=true,bodyShapes=ModularBodyShapes.All};
            fixture.kit.bodyVariants=new[]{entry};p.bodyVariantId=entry.id;
            Check(ModularHeroContractRules.TryBody(fixture.kit,fixture.kit.female,p,HeroRace.Human,false,out var selected,out reason)&&selected==entry,reason);
            var view=fixture.Actor(p);var bodyRenderers=view.Model.GetComponentsInChildren<Renderer>(true);
            view.Bind(null,new CombatUnit{hp=100,maxHp=100});
            Check(view.SelectedBodyVariantId==entry.id,"Explicit body not selected");
            Check(bodyRenderers.All(r=>r.sharedMaterials.All(m=>m==fixture.first||m==fixture.second)),"Body materials replaced/cloned");
            for(int i=0;i<20;i++)view.RefreshEquipment(true);
            Check(bodyRenderers.All(r=>r.sharedMaterials.All(m=>m==fixture.first||m==fixture.second)),"Body palette refresh overwrote native materials");
            entry.approvedForProduction=false;
            Check(!ModularHeroContractRules.TryBody(fixture.kit,fixture.kit.female,p,HeroRace.Human,false,out _,out reason),"Unapproved body accepted");entry.approvedForProduction=true;
            p.bodyShape=1;entry.bodyShapes=ModularBodyShapes.Balanced;
            Check(!ModularHeroContractRules.TryBody(fixture.kit,fixture.kit.female,p,HeroRace.Human,false,out _,out reason),"Unsupported shape accepted");p.bodyShape=0;entry.bodyShapes=ModularBodyShapes.All;
            Check(!ModularHeroContractRules.TryBody(fixture.kit,fixture.kit.female,p,HeroRace.Human,true,out _,out reason),"Unsupported riding accepted");
            Check(!ModularHeroContractRules.TryBody(fixture.kit,fixture.kit.female,p,HeroRace.Dwarf,false,out _,out reason),"Wrong species accepted");
            var hip=candidate.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Hips");var local=hip.localPosition;
            hip.localPosition+=Vector3.up*.03f;Check(!ModularHeroContractRules.ValidateBody(fixture.kit.female,candidate,0,true,out reason),"Different rest pose accepted");hip.localPosition=local;
            hip.name="Bone_001";Check(!ModularHeroContractRules.ValidateBody(fixture.kit.female,candidate,0,true,out reason),"Foreign skeleton accepted");hip.name="Hips";
            var bodySkins=candidate.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var high=bodySkins.First(s=>s.name=="Body_LOD0");var lower=bodySkins.First(s=>s.name=="Body_LOD1");
            var originalLower=lower.sharedMesh;lower.sharedMesh=high.sharedMesh;
            Check(!ModularHeroContractRules.ValidateBody(fixture.kit.female,candidate,0,true,out reason),"Repeated LOD0 geometry accepted");lower.sharedMesh=originalLower;
            string highName=high.name;high.name="Unrecognized_LOD0";
            Check(!ModularHeroContractRules.ValidateBody(fixture.kit.female,candidate,0,true,out reason),"Invisible body module accepted");high.name=highName;
            string lowerName=lower.name;lower.name="Body_LOD2";
            Check(!ModularHeroContractRules.ValidateBody(fixture.kit.female,candidate,0,true,out reason),"Source LOD/suffix disagreement accepted");lower.name=lowerName;
            fixture.kit.bodyVariants=new[]{entry,entry};Check(!ModularHeroContractRules.TryBody(fixture.kit,fixture.kit.female,p,HeroRace.Human,false,out _,out reason),"Duplicate body ID accepted");
            fixture.kit.bodyVariants=new[]{entry};p.bodyVariantId="missing";var fallback=fixture.Actor(p);
            Check(fallback.SelectedBodyVariantId==""&&!string.IsNullOrEmpty(fallback.BodyVariantFallbackReason),"Missing body did not fall back");
            Check(fallback.Model.GetComponentsInChildren<Renderer>(true).All(r=>r.sharedMaterial==fixture.kit.surface),"Fallback lost kit palette");
        }
    }
    static void MaterialsAndArmor()
    {
        using(var fixture=new V1211HeroFixtures())
        {
            var p=CharacterVisualProfile.Create(12112,HeroGender.Feminino,HeroRole.Vanguard,2);p.bodyShape=0;p.top=200;
            var garment=fixture.Garment(true);var binding=fixture.Admit(garment,true);
            fixture.kit.topPrefabs=new GameObject[201];fixture.kit.topPrefabs[200]=garment;
            var view=fixture.Actor(p);var unit=new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword};view.Bind(null,unit);
            var attached=view.GetSkinnedAttachment(ModularAttachmentSlot.Top);Check(attached!=null,"Native material garment absent");
            var skins=attached.GetComponentsInChildren<SkinnedMeshRenderer>(true);Check(skins.Length==3,"Garment levels missing");
            foreach(var skin in skins)Check(skin.sharedMaterials.SequenceEqual(new[]{fixture.first,fixture.second}),"Submesh material references lost");
            var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Color.magenta);foreach(var skin in skins)skin.SetPropertyBlock(block);
            for(int i=0;i<40;i++)view.RefreshEquipment(true);
            Check(attached==view.GetSkinnedAttachment(ModularAttachmentSlot.Top),"Refresh recreated native garment");
            foreach(var skin in skins){skin.GetPropertyBlock(block);Check(block.GetColor("_BaseColor")==Color.magenta,"Refresh erased native property block");}
            foreach(var clip in fixture.kit.motions)
            {
                view.Sample(clip.name,clip.length*.4f);
                var original=view.Model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s=>s.name=="Top0_LOD0");
                var a=new Mesh();var b=new Mesh();
                try
                {
                    original.BakeMesh(a);skins[0].BakeMesh(b);var av=a.vertices;var bv=b.vertices;
                    Check(av.Length==bv.Length&&av.Select((v,i)=>Vector3.Distance(original.transform.TransformPoint(v),skins[0].transform.TransformPoint(bv[i]))).All(d=>d<.001f),"Shared rig skin drift: "+clip.name);
                }
                finally{UnityEngine.Object.DestroyImmediate(a);UnityEngine.Object.DestroyImmediate(b);}
            }
            binding.approvedForProduction=false;
            Check(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,garment,out var reason),"Withdrawn approval accepted");
            Check(attached==view.GetSkinnedAttachment(ModularAttachmentSlot.Top),"Failed explicit attach lost old valid selection");binding.approvedForProduction=true;
            binding.anatomies=ModularAnatomies.Male;
            Check(!ModularHeroContractRules.TryMaterials(fixture.kit,garment,true,0,HeroRace.Human,false,out _,out reason),"Wrong piece anatomy accepted");binding.anatomies=ModularAnatomies.Female;
            fixture.kit.pieceMaterials=new[]{binding,binding};Check(!ModularHeroContractRules.TryMaterials(fixture.kit,garment,true,0,HeroRace.Human,false,out _,out reason),"Duplicate piece policy accepted");fixture.kit.pieceMaterials=new[]{binding};
            var source=garment.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0];var materials=source.sharedMaterials;source.sharedMaterials=new[]{fixture.first,(Material)null};
            Check(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,garment,out reason),"Missing submesh material accepted");source.sharedMaterials=materials;
            var armor=fixture.Garment(true,"ArmorLight");fixture.Admit(armor,true);fixture.kit.armorLightPrefab=armor;
            unit.armor=HeroArmor.Leather;view.RefreshEquipment(true);
            var shell=view.GetSkinnedAttachment(ModularAttachmentSlot.Armor);Check(shell!=null&&shell.activeSelf,"Official light armor did not select external shell");
            Check(!attached.activeSelf,"Armor did not retain lining policy");
            Check(view.Model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("ArmorLight_")).All(r=>!r.gameObject.activeSelf),"Armor duplicated embedded shell");
            Check(view.Model.GetComponent<LODGroup>().GetLODs().All(l=>l.renderers.Any(r=>r.transform.IsChildOf(shell.transform))),"Armor absent from shared LODGroup");
            view.DetachSkinnedPiece(ModularAttachmentSlot.Armor);Check(shell==view.GetSkinnedAttachment(ModularAttachmentSlot.Armor),"Manual API hid officially equipped armor");
            unit.armor=HeroArmor.Plate;view.RefreshEquipment(true);Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Armor)==null,"Wrong-family external armor survived");
            unit.armor=HeroArmor.None;view.RefreshEquipment(true);Check(attached.activeSelf,"Garment not restored after armor");
            Check(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Armor,armor,out reason),"Manual armor bypass accepted");
            Check(view.Model.GetComponentsInChildren<LODGroup>(true).Count(g=>g.enabled)==1,"Competing LOD controller");
        }
    }
}
