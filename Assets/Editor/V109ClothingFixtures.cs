using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class V109ClothingFixtures
{
    public const string Root=V109FaceFixtures.Root;
    public static void ArchiveRejectedPaletteBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            if(AssetDatabase.GetAssetPath(ModularCharacterFactory.Definition.topPrefabs[12])!=Root+"/TopTransferredPaletteMale.prefab")
                throw new InvalidOperationException("Corrected palette must be admitted first");
            string archive="Assets/Editor/V109Rejected";Directory.CreateDirectory(archive);AssetDatabase.Refresh();
            foreach(var name in new[]{"Top12TransferredUnits.fbx","TopTransferredMale.prefab","TopTransferredLinearPalette.asset"})
            {
                string from=Root+"/"+name,to=archive+"/"+name;
                if(!File.Exists(from)||File.Exists(to))throw new InvalidOperationException("Archive missing source or destination collision: "+name);
                string error=AssetDatabase.MoveAsset(from,to);if(!string.IsNullOrEmpty(error))throw new InvalidOperationException(error);
            }
            AssetDatabase.SaveAssets();EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void AdmitPaletteFixedBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string source="Docs/0.109.0/Pipeline/Output-PaletteFix/Top12_LOD0.fbx";
            string path=Root+"/Top12TransferredPalette.fbx",prefabPath=Root+"/TopTransferredPaletteMale.prefab";
            if(!File.Exists(source)||File.Exists(path)||File.Exists(prefabPath))throw new InvalidOperationException("Source missing or destination collision");
            File.Copy(source,path);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=false;
            importer.optimizeGameObjects=false;importer.isReadable=true;importer.materialImportMode=ModelImporterMaterialImportMode.None;
            importer.meshCompression=ModelImporterMeshCompression.Off;importer.SaveAndReimport();
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var colors=model.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().sharedMesh.colors;
            var categories=colors.Select(c=>Mathf.FloorToInt(c.r*16+.001f)).Distinct().OrderBy(c=>c).ToArray();
            if(!categories.SequenceEqual(new[]{2,4,6,8}))throw new InvalidOperationException("Palette category masks changed: "+string.Join(",",categories));
            var prefab=ModularGarmentImporter.Create(model,prefabPath);
            var kit=ModularCharacterFactory.Definition;kit.topPrefabs[12]=prefab;EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
            string folder="Docs/0.109.0/PaletteAdmission/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            File.WriteAllText(folder+"/result.txt","PASS: corrected LINEAR import/export preserves category IDs2,4,6,8. Native prefab helper exercised with original bind validator. All older derivatives retained, no shader or source edits.");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void AuditPaletteBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            var original=kit.male.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s=>s.name=="Top0_LOD0").sharedMesh;
            string importedPath=File.Exists(Root+"/Top12TransferredUnits.fbx")?Root+"/Top12TransferredUnits.fbx":"Assets/Editor/V109Rejected/Top12TransferredUnits.fbx";
            var imported=AssetDatabase.LoadAssetAtPath<GameObject>(importedPath).GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().sharedMesh;
            var native=kit.topPrefabs[12].GetComponentsInChildren<SkinnedMeshRenderer>(true).Single().sharedMesh;
            string folder="Docs/0.109.0/PaletteAudit/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            var lines=new List<string>();
            foreach(var entry in new[]{new{Label="Original",Mesh=original},new{Label="Imported",Mesh=imported},new{Label="Native",Mesh=native}})
            {
                lines.Add(entry.Label+" colors="+entry.Mesh.colors.Length);
                foreach(var group in entry.Mesh.colors.GroupBy(c=>c.r).OrderBy(g=>g.Key))
                    lines.Add(group.Key.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+" count="+group.Count()+" shaderCategory="+Mathf.FloorToInt(group.Key*16+.001f)+" linearCategory="+Mathf.FloorToInt(new Color(group.Key,0,0).linear.r*16+.001f)+" gammaCategory="+Mathf.FloorToInt(new Color(group.Key,0,0).gamma.r*16+.001f));
            }
            File.WriteAllLines(folder+"/result.txt",lines);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void RepairPrototypePaletteBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string path=Root+"/TopTransferredMale.prefab",meshPath=Root+"/TopTransferredLinearPalette.asset";
            if(File.Exists(meshPath))throw new InvalidOperationException("Never overwrite a native palette derivative");
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var skin=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
                var mesh=UnityEngine.Object.Instantiate(skin.sharedMesh);mesh.name="TopTransferredLinearPalette";
                // The FIRST raw fixture used Blender's SRGB color export; its vertex
                // category masks must be decoded once. Future raw exports explicitly
                // use LINEAR and must NOT be decoded again. Weight/bind/UV data unchanged.
                mesh.colors=mesh.colors.Select(c=>c.linear).ToArray();AssetDatabase.CreateAsset(mesh,meshPath);skin.sharedMesh=mesh;
                PrefabUtility.SaveAsPrefabAsset(root,path);AssetDatabase.SaveAssets();
                var folder="Docs/0.109.0/PaletteRepair/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
                File.WriteAllText(folder+"/result.txt","Original raw fixture exported SRGB palette categories. Decoded once in native mesh clone; transferred weights/bindposes/normals/UV unchanged. Source FBX and prior captures preserved. Future raw helper/export uses LINEAR, no automatic double decoding.");
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void AuditBindBatch()
    {
        try
        {
            var kit=ModularCharacterFactory.Definition;
            var main=UnityEngine.Object.Instantiate(kit.male);
            var imported=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Top12Transferred.fbx"));
            try
            {
                var targetBones=main.GetComponentsInChildren<SkinnedMeshRenderer>(true).SelectMany(s=>s.bones).Distinct().ToDictionary(t=>t.name);
                var skin=imported.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single();
                var relative=imported.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
                var lines=new List<string>{"Mesh relative "+relative,"SourceRoot "+imported.transform.localToWorldMatrix};
                for(int i=0;i<skin.bones.Length;i++)
                {
                    var bone=skin.bones[i];var target=targetBones[bone.name];
                    var expected=target.worldToLocalMatrix*main.transform.localToWorldMatrix*relative;
                    float max=Enumerable.Range(0,16).Max(n=>Mathf.Abs(expected[n]-skin.sharedMesh.bindposes[i][n]));
                    lines.Add(bone.name+" maxBindDelta="+max+" sourcePos="+imported.transform.InverseTransformPoint(bone.position)+" targetPos="+main.transform.InverseTransformPoint(target.position));
                    if(bone.name=="Root"||bone.name=="Chest")lines.Add("Expected "+expected+" Actual "+skin.sharedMesh.bindposes[i]+" SourceBone "+(imported.transform.worldToLocalMatrix*bone.localToWorldMatrix));
                }
                var folder="Docs/0.109.0/BindAudit/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);File.WriteAllLines(folder+"/result.txt",lines);
            }
            finally{UnityEngine.Object.DestroyImmediate(main);UnityEngine.Object.DestroyImmediate(imported);}
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void ImportUnitsFixedBatch(){Import("Docs/0.109.0/Pipeline/Output-UnitsFix/Top12_LOD0.fbx",Root+"/Top12TransferredUnits.fbx");}
    public static void ImportBatch(){Import("Docs/0.109.0/Pipeline/Output/Top12_LOD0.fbx",Root+"/Top12Transferred.fbx");}
    static void Import(string source,string path)
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string target=Root+"/TopTransferredMale.prefab";
            if(!File.Exists(source)||File.Exists(path)||File.Exists(target))throw new InvalidOperationException("Source missing or destination collision");
            File.Copy(source,path);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=false;
            importer.optimizeGameObjects=false;importer.isReadable=true;importer.materialImportMode=ModelImporterMaterialImportMode.None;
            importer.meshCompression=ModelImporterMeshCompression.Off;importer.SaveAndReimport();
            var root=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));root.name="TopTransferredMale";
            var actor=new GameObject("ImportCompatibilityCheck");
            try
            {
                foreach(var animator in root.GetComponentsInChildren<Animator>(true))UnityEngine.Object.DestroyImmediate(animator);
                var skins=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                if(skins.Length!=1)throw new InvalidOperationException("Export should contain exactly one garment, not body variants: "+skins.Length);
                foreach(var skin in skins)skin.sharedMaterial=ModularCharacterFactory.Definition.surface;
                root.AddComponent<LODGroup>().SetLODs(new[]{new LOD(.24f,skins),new LOD(.10f,skins),new LOD(.025f,skins)});
                var p=CharacterVisualProfile.Create(10912,HeroGender.Masculino,HeroRole.Vanguard,2);p.bodyShape=0;
                var view=actor.AddComponent<ModularCharacterView>();view.Initialize(ModularCharacterFactory.Definition,p,0);
                if(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,root,out var reason))throw new InvalidOperationException(reason);
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,target);
                var kit=ModularCharacterFactory.Definition;
                var tops=new GameObject[Math.Max(14,kit.topPrefabs.Length)];Array.Copy(kit.topPrefabs,tops,kit.topPrefabs.Length);
                if(tops[12]!=null||tops[13]!=null)throw new InvalidOperationException("Existing top index must be preserved");
                tops[12]=prefab;tops[13]=Resources.Load<GameObject>("ModularAttachmentsV108/TopSharedFemale");kit.topPrefabs=tops;
                EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
                var folder="Docs/0.109.0/NativeClothing/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
                File.WriteAllText(folder+"/result.txt","PASS: actual Blender-transferred unweighted shirt imports and passes the ORIGINAL bind-pose validator. One source LOD reused at all distances; not LOD optimization or new Meshy art. Female Top13 retains the previous preweighted P50 prototype.");
            }
            finally{UnityEngine.Object.DestroyImmediate(actor);UnityEngine.Object.DestroyImmediate(root);}
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void BuildLowerExamplesBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            foreach(var slot in new[]{ModularAttachmentSlot.Bottom,ModularAttachmentSlot.Boots})
            {
                var previous=slot==ModularAttachmentSlot.Bottom?kit.bottomPrefabs:kit.bootsPrefabs;
                int start=slot==ModularAttachmentSlot.Bottom?6:3;
                var catalog=new GameObject[Math.Max(start+2,previous.Length)];Array.Copy(previous,catalog,previous.Length);
                for(int gender=0;gender<2;gender++)
                {
                    string label=slot+"Shared"+(gender==0?"Male":"Female"),path=Root+"/"+label+".prefab";
                    if(File.Exists(path)||catalog[start+gender]!=null)throw new InvalidOperationException("Do not overwrite examples or catalog indices");
                    var source=UnityEngine.Object.Instantiate(gender==0?kit.male:kit.female);var piece=new GameObject(label);
                    try
                    {
                        var copied=new Dictionary<Transform,Transform>{{source.transform,piece.transform}};var renderers=new Renderer[3];
                        for(int l=0;l<3;l++)
                        {
                            var original=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name==slot+"0_LOD"+l);
                            var child=new GameObject(label+"_LOD"+l);child.transform.SetParent(piece.transform,false);
                            var relative=source.transform.worldToLocalMatrix*original.transform.localToWorldMatrix;
                            child.transform.localPosition=relative.GetColumn(3);child.transform.localRotation=relative.rotation;child.transform.localScale=relative.lossyScale;
                            var skin=child.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=original.sharedMesh;skin.sharedMaterial=kit.surface;
                            skin.bones=original.bones.Select(b=>CopyBone(b,copied)).ToArray();skin.rootBone=CopyBone(original.rootBone,copied);
                            skin.localBounds=original.localBounds;renderers[l]=skin;
                        }
                        piece.AddComponent<LODGroup>().SetLODs(new[]{new LOD(.24f,new[]{renderers[0]}),new LOD(.10f,new[]{renderers[1]}),new LOD(.025f,new[]{renderers[2]})});
                        catalog[start+gender]=PrefabUtility.SaveAsPrefabAsset(piece,path);
                    }
                    finally{UnityEngine.Object.DestroyImmediate(piece);UnityEngine.Object.DestroyImmediate(source);}
                }
                if(slot==ModularAttachmentSlot.Bottom)kit.bottomPrefabs=catalog;else kit.bootsPrefabs=catalog;
            }
            EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static Transform CopyBone(Transform source,Dictionary<Transform,Transform> copied)
    {
        if(copied.TryGetValue(source,out var existing))return existing;
        var parent=CopyBone(source.parent,copied);var t=new GameObject(source.name).transform;t.SetParent(parent,false);
        t.localPosition=source.localPosition;t.localRotation=source.localRotation;t.localScale=source.localScale;copied.Add(source,t);return t;
    }
}
