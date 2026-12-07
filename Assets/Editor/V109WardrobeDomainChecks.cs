using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V109WardrobeDomainChecks
{
    static int checks;
    static void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException(message);}
    public static void RunBatch()
    {
        var folder="Docs/0.109.0/WardrobeDomain/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);checks=0;
        try
        {
            Check(GameSaveService.IsValidationSession,"Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            Check(kit.topPrefabs.Length>=14&&kit.topPrefabs[12]!=null&&kit.topPrefabs[13]!=null,"Top catalogs missing");
            Check(kit.bottomPrefabs.Length>=8&&kit.bootsPrefabs.Length>=5,"Lower catalogs missing");
            Check(Enumerable.Range(0,12).All(i=>kit.topPrefabs[i]==null)&&Enumerable.Range(0,6).All(i=>kit.bottomPrefabs[i]==null)&&Enumerable.Range(0,3).All(i=>kit.bootsPrefabs[i]==null),"Original indices overridden");
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(V109FaceFixtures.Root+"/Top12TransferredPalette.fbx");
            var fbx=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().sharedMesh;
            var native=kit.topPrefabs[12].GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().sharedMesh;
            Check(native.vertices.SequenceEqual(fbx.vertices)&&native.normals.SequenceEqual(fbx.normals)&&native.uv.SequenceEqual(fbx.uv),"Prefab authoring changed geometry/normals/UV");
            Check(native.boneWeights.SequenceEqual(fbx.boneWeights)&&native.bindposes.SequenceEqual(fbx.bindposes),"Prefab authoring changed transferred weights/bind poses");
            Check(native.colors.SequenceEqual(fbx.colors),"Numeric palette masks were gamma/linear converted");
            Check(native.colors.Select(c=>Mathf.FloorToInt(c.r*16+.001f)).Distinct().OrderBy(c=>c).SequenceEqual(new[]{2,4,6,8}),"Original shirt category IDs changed");
            foreach(var rejected in new[]{"Assets/Resources/../Art/V109Unauthorized.prefab","Assets/Art/V109Unauthorized.prefab",V109FaceFixtures.Root+"/TopTransferredPaletteMale.prefab"})
            {
                bool blocked=false;try{ModularGarmentImporter.Create(source,rejected);}catch(InvalidOperationException){blocked=true;}
                Check(blocked,"Authoring allowed protected/traversal/collision destination: "+rejected);
            }
            var original=File.ReadAllText("Docs/0.109.0/Preservation/Originals/Assets/Scripts/Visuals/CharacterVisualProfile.cs");
            Check(original.Split(new[]{"    public string Describe"},StringSplitOptions.None)[0]==File.ReadAllText("Assets/Scripts/Visuals/CharacterVisualProfile.cs").Split(new[]{"    public string Describe"},StringSplitOptions.None)[0],"Default profile generation/signature changed");
            using(GameSaveService.OpenIsolatedValidationStore())
            {
                string before=JsonUtility.ToJson(GameSaveService.Current);
                for(int gender=0;gender<2;gender++)
                {
                    var p=CharacterVisualProfile.Create(10921,gender==1?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);
                    p.top=12+gender;p.bottom=6+gender;p.boots=3+gender;p.bodyShape=0;p.face=6+gender;p.hair=10;
                    var actor=new GameObject("WardrobeCatalogDomain");
                    try
                    {
                        var view=actor.AddComponent<ModularCharacterView>();view.Initialize(kit,p,0);view.enabled=false;
                        foreach(var slot in new[]{ModularAttachmentSlot.Top,ModularAttachmentSlot.Bottom,ModularAttachmentSlot.Boots})
                        {
                            var piece=view.GetSkinnedAttachment(slot);Check(piece!=null,"Catalog failed: "+slot);
                            var skins=piece.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                            Check(skins.All(s=>s.bones.All(b=>b.IsChildOf(view.Model)&&!b.IsChildOf(piece.transform))),"Second rig exists");
                            Check(piece.GetComponentsInChildren<Transform>(true).Length==skins.Length+1,"Reference bones cloned");
                            Check(view.Model.GetComponent<LODGroup>().GetLODs().All(l=>l.renderers.Any(r=>r.transform.IsChildOf(piece.transform))),"Missing LOD: "+slot);
                            for(int refresh=0;refresh<100;refresh++)view.RefreshEquipment(true);
                            Check(piece==view.GetSkinnedAttachment(slot),"Refresh recreated "+slot);
                        }
                        var state=new CombatUnit{hp=100,maxHp=100,armor=HeroArmor.Plate};view.Bind(null,state);
                        Check(!view.GetSkinnedAttachment(ModularAttachmentSlot.Top).activeSelf&&!view.GetSkinnedAttachment(ModularAttachmentSlot.Bottom).activeSelf&&!view.GetSkinnedAttachment(ModularAttachmentSlot.Boots).activeSelf,"Armor policy changed");
                        state.armor=HeroArmor.None;view.RefreshEquipment(true);
                        Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Top).activeSelf,"Top not restored after armor");
                        var manual=Resources.Load<GameObject>("ModularAttachmentsV108/TopShared"+(gender==0?"Male":"Female"));
                        Check(view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,manual,out var reason),reason);
                        var explicitPiece=view.GetSkinnedAttachment(ModularAttachmentSlot.Top);view.RefreshEquipment(true);
                        Check(explicitPiece==view.GetSkinnedAttachment(ModularAttachmentSlot.Top),"Catalog overrode manual attach");
                        view.DetachSkinnedPiece(ModularAttachmentSlot.Top);view.RefreshEquipment(true);
                        Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Top)==null,"Catalog resurrected deliberately detached piece");
                        view.SetWardrobeStyle(ModularAttachmentSlot.Top,p.top);
                        Check(view.GetSkinnedAttachment(ModularAttachmentSlot.Top)!=null,"Explicit catalog selection did not resume");
                        foreach(var slot in new[]{ModularAttachmentSlot.Top,ModularAttachmentSlot.Bottom,ModularAttachmentSlot.Boots})
                        {
                            int count=slot==ModularAttachmentSlot.Top?12:slot==ModularAttachmentSlot.Bottom?6:3;
                            for(int style=0;style<count;style++)
                            {
                                view.SetWardrobeStyle(slot,style);Check(view.GetSkinnedAttachment(slot)==null,"Original style still attached");
                                Check(view.Model.GetComponentsInChildren<Renderer>(true).Count(r=>r.name.StartsWith(slot.ToString()+style+"_")&&r.gameObject.activeSelf)==3,"Original style missing: "+slot+style);
                            }
                            view.SetWardrobeStyle(slot,999);Check(view.GetSkinnedAttachment(slot)==null,"Missing prefab did not fall back");
                            Check(view.Model.GetComponentsInChildren<Renderer>(true).Any(r=>r.name.StartsWith(slot.ToString()+(count-1)+"_")&&r.gameObject.activeSelf),"Fallback leaves holes");
                        }
                        Check(view.Profile.Describe().Contains("adicional"),"New index descriptions failed");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(actor);}
                }
                Check(before==JsonUtility.ToJson(GameSaveService.Current),"Presentation mutated campaign/RNG");
            }
            File.WriteAllText(folder+"/result.txt","PASS "+checks+"\nCatalog indices, originals, manual attach precedence, armor, missing-entry fallback, shared bones, reuse and pure campaign.");EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
