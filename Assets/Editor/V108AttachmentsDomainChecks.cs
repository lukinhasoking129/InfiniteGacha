using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V108AttachmentsDomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        var folder="Docs/0.108.0/AttachmentsDomain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);checks=0;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                string before=JsonUtility.ToJson(GameSaveService.Current);var kit=ModularCharacterFactory.Definition;
                foreach(bool female in new[]{false,true})for(int body=0;body<3;body++)
                {
                    var p=CharacterVisualProfile.Create(10820,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);p.bodyShape=body;p.hair=10;p.top=0;
                    var root=new GameObject("AttachmentDomain");
                    try
                    {
                        var view=root.AddComponent<ModularCharacterView>();view.Initialize(kit,p,0);view.Sample("Run",.3f);
                        var prefab=Resources.Load<GameObject>("ModularAttachmentsV108/TopShared"+(female?"Female":"Male"));
                        Check(view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,prefab,out var reason),reason);
                        var piece=view.GetSkinnedAttachment(ModularAttachmentSlot.Top);var skins=piece.GetComponentsInChildren<SkinnedMeshRenderer>();
                        Check(skins.Length==3,"Three shared LOD skins expected");
                        var targets=view.Model.GetComponentsInChildren<Transform>(true).Where(t=>!t.IsChildOf(piece.transform)).GroupBy(t=>t.name).ToDictionary(g=>g.Key,g=>g.First());
                        Check(skins.All(s=>s.bones.All(b=>targets[b.name]==b)&&s.rootBone==targets[s.rootBone.name]),"Second skeleton used");
                        Check(piece.GetComponentsInChildren<Transform>(true).Length==4,"Reference rig cloned into runtime");
                        Check(view.Model.GetComponentsInChildren<Renderer>(true).Where(r=>r.name.StartsWith("Top0_")).All(r=>!r.gameObject.activeSelf),"Embedded top duplicates");
                        Check(view.Model.GetComponent<LODGroup>().GetLODs().All(l=>l.renderers.Any(r=>r.transform.IsChildOf(piece.transform))),"Attached skin missing from LOD");
                        for(int i=0;i<100;i++)view.RefreshEquipment(true);
                        Check(piece==view.GetSkinnedAttachment(ModularAttachmentSlot.Top),"Refresh replaced piece");
                        foreach(var clip in kit.motions)
                        {
                            view.Sample(clip.name,clip.length*.4f);
                            var a=new Mesh();var b=new Mesh();
                            try
                            {
                                var original=view.Model.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s=>s.name.StartsWith("Top0_")&&s.name.EndsWith("LOD0"));
                                original.BakeMesh(a);skins[0].BakeMesh(b);var av=a.vertices;var bv=b.vertices;
                                Check(av.Length==bv.Length&&av.Select((v,n)=>Vector3.Distance(original.transform.TransformPoint(v),skins[0].transform.TransformPoint(bv[n]))).All(d=>d<.001f),"Deformation differs from official top: "+clip.name);
                            }
                            finally{UnityEngine.Object.DestroyImmediate(a);UnityEngine.Object.DestroyImmediate(b);}
                        }
                        var invalid=UnityEngine.Object.Instantiate(prefab);
                        try
                        {
                            invalid.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0].bones[0].name="InvalidBone";
                            Check(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,invalid,out reason)&&(reason.Contains("Osso")||reason.Contains("rootBone")),"Invalid bone accepted: "+reason);
                            Check(piece==view.GetSkinnedAttachment(ModularAttachmentSlot.Top),"Failed attach destroyed good piece");
                        }
                        finally{UnityEngine.Object.DestroyImmediate(invalid);}
                        var wrong=UnityEngine.Object.Instantiate(prefab);var wrongMesh=UnityEngine.Object.Instantiate(wrong.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0].sharedMesh);
                        try
                        {
                            var poses=wrongMesh.bindposes;poses[0]=Matrix4x4.Translate(Vector3.up*5)*poses[0];wrongMesh.bindposes=poses;wrong.GetComponentsInChildren<SkinnedMeshRenderer>(true)[0].sharedMesh=wrongMesh;
                            Check(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,wrong,out reason)&&reason.Contains("Bind pose"),"Wrong bind accepted");
                        }
                        finally{UnityEngine.Object.DestroyImmediate(wrong);UnityEngine.Object.DestroyImmediate(wrongMesh);}
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,usingRustyWeapon=true});
                        view.DetachSkinnedPiece(ModularAttachmentSlot.Top);
                        Check(view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,prefab,out reason),reason);
                        piece=view.GetSkinnedAttachment(ModularAttachmentSlot.Top);
                        var block=new MaterialPropertyBlock();
                        foreach(var renderer in piece.GetComponentsInChildren<Renderer>()){renderer.GetPropertyBlock(block);Check(block.GetFloat("_Rust")==0,"Weapon rust leaked into attached clothes");}
                        view.SetHairStyle(2);view.SetHairStyle(10);
                        foreach(var renderer in view.HairAttachment.GetComponentsInChildren<Renderer>()){renderer.GetPropertyBlock(block);Check(block.GetFloat("_Rust")==0,"Weapon rust leaked into hair");}
                        var weaponRenderer=view.MainGrip.GetComponentInChildren<Renderer>();weaponRenderer.GetPropertyBlock(block);
                        Check(Mathf.Approximately(block.GetFloat("_Rust"),.85f),"Body palette reset weapon rust");
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100,armor=HeroArmor.Plate});
                        Check(!piece.activeSelf&&view.Model.GetComponentsInChildren<Renderer>(true).Any(r=>r.name.StartsWith("TopLining_")&&r.gameObject.activeSelf),"Armor lining policy changed");
                        view.Bind(null,new CombatUnit{hp=100,maxHp=100});Check(piece.activeSelf,"Piece not restored after armor");
                        view.DetachSkinnedPiece(ModularAttachmentSlot.Top);
                        Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Top)==null,"Detach retained piece");
                        Check(view.Model.GetComponentsInChildren<Renderer>(true).Count(r=>r.name.StartsWith("Top0_")&&r.gameObject.activeSelf)==3,"Legacy top not restored");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(root);}
                }
                foreach(bool female in new[]{false,true})
                {
                    var p=CharacterVisualProfile.Create(10822,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);
                    for(int variant=0;variant<12;variant++)
                    {
                        p.face=variant%6;p.top=variant;p.bottom=variant%6;p.boots=variant%3;p.hair=variant%10;
                        var root=new GameObject("LegacyModules");
                        try
                        {
                            var view=root.AddComponent<ModularCharacterView>();view.Initialize(kit,p,0);
                            foreach(var prefix in new[]{"Face"+p.face+"_","Top"+p.top+"_","Bottom"+p.bottom+"_","Boots"+p.boots+"_","Hair"+p.hair+"_"})
                                Check(view.Model.GetComponentsInChildren<Renderer>(true).Count(r=>r.name.StartsWith(prefix)&&r.gameObject.activeSelf)==3,"Legacy module missing: "+prefix);
                        }
                        finally{UnityEngine.Object.DestroyImmediate(root);}
                    }
                }
                Check(before==JsonUtility.ToJson(GameSaveService.Current),"Presentation mutated save/RNG");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nShared bones, cached bind pose, all authored motions, three body shapes, both genders, negative validation, old variants and save purity.");
            Debug.Log("V108_ATTACH_DOMAIN_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
