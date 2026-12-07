using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

/// New Editor-only review asset. No production catalog or protected art edits.
public static class V1211HeroCandidateBuilder
{
    public const string Root="Assets/Editor/HeroCandidatesV1211/FemalePantsR05";
    public const int ReviewIndex=201;
    [Serializable] sealed class Prepared { public string sha256; }
    static string Sources=>Path.GetFullPath("../AssetSources/Meshy-v0.121.0");
    public static void RunBatch()
    {
        string report="Docs/0.121.1/CandidateImport/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(report);
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
            if(Directory.Exists(Root))throw new InvalidOperationException("Candidate destination already exists; never overwrite");
            string prepared=Sources+"/Prepared/Kit42-r05/FemalePants";
            var receipt=JsonUtility.FromJson<Prepared>(File.ReadAllText(prepared+"/prepared.json"));
            string fbx=prepared+"/FemalePants_Kit42_3LOD.fbx";
            if(Hash(fbx)!=receipt.sha256)throw new InvalidOperationException("Prepared FBX changed");
            string raw=Sources+"/Raw/Meshy_AI_Teal_Tactical_Cargo_Pants_20261022_texture_1dac5450";
            Directory.CreateDirectory(Root);
            File.Copy(fbx,Root+"/FemalePants.fbx");
            File.Copy(Directory.GetFiles(raw,"*_texture.png").Single(),Root+"/BaseColor.png");
            File.Copy(raw+"/Meshy_AI_texture_0_normal.png",Root+"/Normal.png");
            Pack(raw,Root+"/MetallicSmoothness.png");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var model=(ModelImporter)AssetImporter.GetAtPath(Root+"/FemalePants.fbx");
            model.animationType=ModelImporterAnimationType.Generic;model.importAnimation=false;model.optimizeGameObjects=false;
            model.isReadable=true;model.materialImportMode=ModelImporterMaterialImportMode.None;model.meshCompression=ModelImporterMeshCompression.Off;
            model.importCameras=false;model.importLights=false;model.addCollider=false;model.SaveAndReimport();
            foreach(string name in new[]{"BaseColor","Normal","MetallicSmoothness"})
            {
                var texture=(TextureImporter)AssetImporter.GetAtPath(Root+"/"+name+".png");
                texture.textureType=name=="Normal"?TextureImporterType.NormalMap:TextureImporterType.Default;
                texture.sRGBTexture=name=="BaseColor";texture.alphaIsTransparency=false;texture.mipmapEnabled=true;
                texture.maxTextureSize=2048;texture.isReadable=false;texture.wrapMode=TextureWrapMode.Repeat;
                texture.filterMode=FilterMode.Trilinear;texture.anisoLevel=2;texture.textureCompression=TextureImporterCompression.Compressed;
                foreach(string platform in new[]{"Android","iPhone"})texture.SetPlatformTextureSettings(new TextureImporterPlatformSettings{
                    name=platform,overridden=true,maxTextureSize=2048,format=TextureImporterFormat.ASTC_6x6,compressionQuality=75});
                texture.SaveAndReimport();
            }
            var shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)throw new InvalidOperationException("Existing URP/Lit missing");
            var material=new Material(shader){name="FemalePants_ReviewPBR"};
            material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/BaseColor.png"));
            material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Normal.png"));
            material.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/MetallicSmoothness.png"));
            material.SetColor("_BaseColor",Color.white);material.SetFloat("_Metallic",1);material.SetFloat("_Smoothness",1);
            material.EnableKeyword("_NORMALMAP");material.EnableKeyword("_METALLICSPECGLOSSMAP");AssetDatabase.CreateAsset(material,Root+"/Surface.mat");
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/FemalePants.fbx");var root=UnityEngine.Object.Instantiate(source);
            try
            {
                root.name="FemalePants_Kit42_Review";
                foreach(var animator in root.GetComponentsInChildren<Animator>(true))UnityEngine.Object.DestroyImmediate(animator);
                foreach(var animation in root.GetComponentsInChildren<Animation>(true))UnityEngine.Object.DestroyImmediate(animation);
                foreach(var oldGroup in root.GetComponentsInChildren<LODGroup>(true))UnityEngine.Object.DestroyImmediate(oldGroup);
                var skins=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);if(skins.Length!=3)throw new InvalidOperationException("Expected three native skins");
                var lods=new LOD[3];
                for(int l=0;l<3;l++)
                {
                    var skin=skins.Single(s=>s.name.EndsWith("LOD"+l,StringComparison.Ordinal));skin.sharedMaterial=material;
                    lods[l]=new LOD(l==0?.24f:l==1?.10f:.025f,new Renderer[]{skin});
                }
                root.AddComponent<LODGroup>().SetLODs(lods);
                if(!ModularHeroContractRules.ValidateMaterials(root,out var reason)||!ModularHeroContractRules.ValidateThreeLods(root,out reason))throw new InvalidOperationException(reason);
                // Existing bind gate, no tolerance changes; review kit stays in memory only.
                using(var fixture=new V1211HeroFixtures())
                {
                    fixture.Admit(root,true);var p=CharacterVisualProfile.Create(121101,HeroGender.Feminino,HeroRole.Vanguard,2);p.bodyShape=0;
                    var view=fixture.Actor(p);if(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Bottom,root,out reason))throw new InvalidOperationException(reason);
                }
                PrefabUtility.SaveAsPrefabAsset(root,Root+"/FemalePants.prefab");
            }
            finally{UnityEngine.Object.DestroyImmediate(root);}
            File.WriteAllText(report+"/result.txt","PASS native candidate import/bind/material/three real LOD gates. Editor-only, not registered in production. Pending visual review. SHA256="+Hash(Root+"/FemalePants.fbx"));
            EditorApplication.Exit(0);
        }
        catch(Exception e){File.WriteAllText(report+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static string Hash(string path)
    {using(var sha=SHA256.Create())using(var input=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant();}
    static void Pack(string raw,string destination)
    {
        var metallic=new Texture2D(2,2,TextureFormat.RGBA32,false,true);var roughness=new Texture2D(2,2,TextureFormat.RGBA32,false,true);Texture2D packed=null;
        try
        {
            if(!metallic.LoadImage(File.ReadAllBytes(raw+"/Meshy_AI_texture_0_metallic.png"))||!roughness.LoadImage(File.ReadAllBytes(raw+"/Meshy_AI_texture_0_roughness.png")))throw new InvalidOperationException("Map decode failed");
            if(metallic.width!=2048||metallic.height!=2048||roughness.width!=2048||roughness.height!=2048)throw new InvalidOperationException("Unexpected map size");
            var m=metallic.GetPixels32();var r=roughness.GetPixels32();var values=new Color32[m.Length];
            for(int i=0;i<values.Length;i++)values[i]=new Color32(m[i].r,0,0,(byte)(255-r[i].r));
            packed=new Texture2D(2048,2048,TextureFormat.RGBA32,false,true);packed.SetPixels32(values);packed.Apply(false,false);
            File.WriteAllBytes(destination,packed.EncodeToPNG());
        }
        finally{UnityEngine.Object.DestroyImmediate(metallic);UnityEngine.Object.DestroyImmediate(roughness);if(packed!=null)UnityEngine.Object.DestroyImmediate(packed);}
    }
    public static ModularCharacterDefinition CreateIsolatedReviewKit()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Editor isolated review only");
        var candidate=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/FemalePants.prefab");if(candidate==null)throw new InvalidOperationException("Build native review candidate first");
        var kit=UnityEngine.Object.Instantiate(ModularCharacterFactory.Definition);
        kit.bottomPrefabs=new GameObject[ReviewIndex+1];kit.bottomPrefabs[ReviewIndex]=candidate;
        kit.pieceMaterials=new[]{new ModularPieceMaterialBinding{prefab=candidate,anatomies=ModularAnatomies.Female,
            bodyShapes=ModularBodyShapes.Balanced,approvedForProduction=true,requireThreeLods=true}};
        // Approval is local to an unsaved isolated fixture, not the production definition.
        return kit;
    }
}
