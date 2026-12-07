using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

/// New derived assets only. Source masters and protected authoring tools are read-only.
public static class V1212HeroAssetBuilder
{
    public const string Root="Assets/Vendor/HeroModulesV1212";
    const string Prepared="../AssetSources/Meshy-v0.121.0/Prepared/HeroSet-r05/Pieces-r11";
    [Serializable] public sealed class Manifest {public Part[] parts;public Failure[] failures;}
    [Serializable] public sealed class Failure {public string name,error;}
    [Serializable] public sealed class Part {public string name,kind,sex,fbx,sha256,textureFolder;public UVRect[] eyeUVRects;}
    [Serializable] public sealed class UVRect {public float x,y,w,h;}
    [Serializable] sealed class FallbackSet {public Fallback Male,Female;}
    [Serializable] sealed class Fallback {public string fbx,sha256,source,sourceSha256;}
    public static void RunBatch()
    {
        const string report="Docs/0.121.2/AssetImport";Directory.CreateDirectory(report);
        try{
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
            if(Directory.Exists(Root+"/Models"))throw new InvalidOperationException("New asset destination required; do not overwrite");
            var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText(Prepared+"/prepared.json"));
            if(manifest.parts.Length!=13||manifest.failures.Length!=0)throw new InvalidOperationException("Incomplete prepared set");
            Directory.CreateDirectory(Root+"/Models");Directory.CreateDirectory(Root+"/Surfaces");Directory.CreateDirectory(Root+"/Prefabs");
            var materials=new Dictionary<string,Material>();
            foreach(var part in manifest.parts){
                if(Hash(part.fbx)!=part.sha256)throw new InvalidOperationException("Prepared hash changed: "+part.name);
                string modelPath=Root+"/Models/"+part.name+".fbx";File.Copy(part.fbx,modelPath);
                AssetDatabase.ImportAsset(modelPath,ImportAssetOptions.ForceSynchronousImport);
                var importer=(ModelImporter)AssetImporter.GetAtPath(modelPath);
                importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=false;
                importer.optimizeGameObjects=false;importer.isReadable=true;importer.meshCompression=ModelImporterMeshCompression.Off;
                importer.materialImportMode=ModelImporterMaterialImportMode.None;importer.importCameras=false;importer.importLights=false;
                importer.addCollider=false;importer.SaveAndReimport();
                if(!materials.TryGetValue(part.textureFolder,out var material)){
                    material=CreateMaterial(part);materials.Add(part.textureFolder,material);
                }
                var instance=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(modelPath));
                try{
                    instance.name=part.name;StripControllers(instance);
                    var renderers=instance.GetComponentsInChildren<Renderer>(true);
                    if(renderers.Length!=3)throw new InvalidOperationException("Expected three actual LODs: "+part.name);
                    foreach(var renderer in renderers)renderer.sharedMaterials=Enumerable.Repeat(material,MeshOf(renderer).subMeshCount).ToArray();
                    SetLods(instance,renderers);
                    if(!ModularHeroContractRules.ValidateMaterials(instance,out var why)||!ModularHeroContractRules.ValidateThreeLods(instance,out why))throw new InvalidOperationException(part.name+": "+why);
                    if(part.kind=="Hair"&&!ModularSocketPiece.IsRigid(instance))throw new InvalidOperationException("Hair is not rigid");
                    PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/"+part.name+".prefab");
                }finally{Object.DestroyImmediate(instance);}
            }
            foreach(bool female in new[]{false,true})CreateBody(female);
            AssetDatabase.SaveAssets();
            using(var trial=new KitScope())ValidateAdmission(trial.kit);
            File.WriteAllText(report+"/result.txt","PASS 13 supplied-derived parts; two full game42 body prefabs; shared native surfaces; bind tolerance unchanged. Isolated catalog only: production not yet activated. Pending native whole-character fit review.");
            EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(report+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static string Hash(string p){using(var sha=SHA256.Create())using(var stream=File.OpenRead(p))return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
    public static void ImportFallbacksBatch()
    {
        string folder="Docs/0.121.2/AssetImport/Fallbacks-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
        try{
            var set=JsonUtility.FromJson<FallbackSet>(File.ReadAllText("../AssetSources/Meshy-v0.121.0/Prepared/HeroFallbacks-r01/prepared.json"));
            foreach(bool female in new[]{false,true}){
                var item=female?set.Female:set.Male;string path=Root+"/Models/"+(female?"Female":"Male")+"Fallbacks.fbx";
                if(File.Exists(path)||Hash(item.fbx)!=item.sha256||Hash(item.source)!=item.sourceSha256)throw new InvalidOperationException("Fallback source/destination mismatch");
                File.Copy(item.fbx,path);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                var importer=(ModelImporter)AssetImporter.GetAtPath(path);importer.animationType=ModelImporterAnimationType.Generic;importer.importAnimation=false;importer.optimizeGameObjects=false;
                importer.isReadable=true;importer.meshCompression=ModelImporterMeshCompression.Off;importer.materialImportMode=ModelImporterMaterialImportMode.None;importer.importCameras=false;importer.importLights=false;importer.SaveAndReimport();
                CreateBody(female);
            }
            using(var scope=new KitScope())ValidateAdmission(scope.kit);
            AssetDatabase.SaveAssets();File.WriteAllText(folder+"/result.txt","PASS six lighter LOD0 fallback modules per anatomy; original protected kit and original LOD1/2 untouched. Original morph deltas interpolated on copied surfaces, strict bind/three LOD checks passed. Actual factory budget still requires remeasurement.");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void RefreshPreparedBatch()
    {
        string report="Docs/0.121.2/AssetImport/Refit-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(report);
        try{
            var old=JsonUtility.FromJson<Manifest>(File.ReadAllText(Prepared.Replace("Pieces-r11","Pieces-r10")+"/prepared.json"));
            var next=JsonUtility.FromJson<Manifest>(File.ReadAllText(Prepared+"/prepared.json"));
            if(next.parts.Length!=13||next.failures.Length!=0)throw new InvalidOperationException("Refit incomplete");
            var rows=new List<string>{"Part,PreviousImportedSHA256,RefittedSHA256"};
            foreach(var part in next.parts){
                string path=Root+"/Models/"+part.name+".fbx";string previous=old.parts.Single(p=>p.name==part.name).sha256;
                if(Hash(path)!=previous||Hash(part.fbx)!=part.sha256)throw new InvalidOperationException("Unexpected derived/source changes: "+part.name);
                rows.Add(part.name+","+previous+","+part.sha256);File.Copy(part.fbx,path,true);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                var saved=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+part.name+".prefab");var material=saved.GetComponentInChildren<Renderer>(true).sharedMaterial;
                material.SetFloat("_BumpScale",.4f);material.SetFloat("_MetallicScale",part.kind=="Armor"?.65f:part.kind=="Hair"||part.kind=="Face"||part.kind=="Body"?0:.3f);
                material.SetFloat("_SmoothnessScale",part.kind=="Face"||part.kind=="Body"?.32f:part.kind=="Hair"?.4f:.45f);
                material.SetFloat("_UsesForearmMask",part.kind=="Body"?1:0);
                if(material.GetTag("HeroCalibration",false,"")!="1212-r02"){
                    material.SetColor("_SkinReference",material.GetColor("_SkinReference").linear);material.SetOverrideTag("HeroCalibration","1212-r02");
                }
                EditorUtility.SetDirty(material);
                var instance=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                try{instance.name=part.name;StripControllers(instance);var renderers=instance.GetComponentsInChildren<Renderer>(true);foreach(var renderer in renderers)renderer.sharedMaterials=Enumerable.Repeat(material,MeshOf(renderer).subMeshCount).ToArray();SetLods(instance,renderers);PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/"+part.name+".prefab");}finally{Object.DestroyImmediate(instance);}
            }
            foreach(bool female in new[]{false,true})CreateBody(female);
            using(var trial=new KitScope())ValidateAdmission(trial.kit);
            AssetDatabase.SaveAssets();File.WriteAllLines(report+"/derived-hashes.csv",rows);File.WriteAllText(report+"/result.txt","PASS local working derived assets updated from preserved r10 to r11; high-detail authoring versions preserved, budgeted for actual Meshy loadouts. New visual review required.");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(report+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void FinishBodiesBatch()
    {
        string report="Docs/0.121.2/AssetImport/Finish-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(report);
        try{
            var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText(Prepared+"/prepared.json"));
            foreach(var p in manifest.parts){
                if(Hash(p.fbx)!=p.sha256||Hash(Root+"/Models/"+p.name+".fbx")!=p.sha256)throw new InvalidOperationException("Import no longer matches prepared source");
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+p.name+".prefab");
                if(!ModularHeroContractRules.ValidateThreeLods(prefab,out var why))throw new InvalidOperationException(why);
            }
            foreach(bool female in new[]{false,true}){
                string path=Root+"/Prefabs/"+(female?"Female":"Male")+"Hero.prefab";
                if(File.Exists(path))throw new InvalidOperationException("Body destination already exists: "+path);
                CreateBody(female);
            }
            using(var trial=new KitScope())ValidateAdmission(trial.kit);
            AssetDatabase.SaveAssets();File.WriteAllText(report+"/result.txt","PASS all 13 imported parts and two production-compatible body copies. Isolated trial only; activation awaits visual review.");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(report+"/result.txt","FAIL\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static Mesh MeshOf(Renderer r)=>r is SkinnedMeshRenderer skin?skin.sharedMesh:r.GetComponent<MeshFilter>().sharedMesh;
    static void StripControllers(GameObject root){
        foreach(var c in root.GetComponentsInChildren<Animator>(true))Object.DestroyImmediate(c);
        foreach(var c in root.GetComponentsInChildren<Animation>(true))Object.DestroyImmediate(c);
        foreach(var c in root.GetComponentsInChildren<LODGroup>(true))Object.DestroyImmediate(c);
    }
    static void SetLods(GameObject root,Renderer[] renderers){
        root.AddComponent<LODGroup>().SetLODs(Enumerable.Range(0,3).Select(l=>new LOD(l==0?.24f:l==1?.10f:.025f,renderers.Where(r=>r.name.EndsWith("LOD"+l,StringComparison.Ordinal)).ToArray())).ToArray());
    }
    static Texture2D Read(string path,bool linear){var t=new Texture2D(2,2,TextureFormat.RGBA32,false,linear);if(!t.LoadImage(File.ReadAllBytes(path)))throw new InvalidOperationException(path);return t;}
    static void SavePixels(string path,int width,int height,Color32[] pixels){
        var t=new Texture2D(width,height,TextureFormat.RGBA32,false,true);
        try{t.SetPixels32(pixels);t.Apply(false,false);File.WriteAllBytes(path,t.EncodeToPNG());}finally{Object.DestroyImmediate(t);}
    }
    static Material CreateMaterial(Part part)
    {
        string key=part.kind=="Body"?part.sex+"Base":part.kind=="Face"?part.name:part.kind;
        string folder=Root+"/Surfaces/"+key;Directory.CreateDirectory(folder);
        string basePath=Directory.GetFiles(part.textureFolder,"*_texture.png").SingleOrDefault()??part.textureFolder+"/Meshy_AI_texture_0.png";
        File.Copy(basePath,folder+"/BaseColor.png");File.Copy(part.textureFolder+"/Meshy_AI_texture_0_normal.png",folder+"/Normal.png");
        var color=Read(basePath,false);var metallic=Read(part.textureFolder+"/Meshy_AI_texture_0_metallic.png",true);var rough=Read(part.textureFolder+"/Meshy_AI_texture_0_roughness.png",true);
        var c=color.GetPixels32();var m=metallic.GetPixels32();var r=rough.GetPixels32();var packed=new Color32[m.Length];var mask=new Color32[c.Length];
        Color skin=Color.black;int skinCount=0;double hairLuma=0;int hairCount=0;int width=color.width,height=color.height;
        try{
            if(m.Length!=r.Length||m.Length!=c.Length)throw new InvalidOperationException("PBR map dimensions differ");
            for(int i=0;i<c.Length;i++){
                packed[i]=new Color32(m[i].r,0,0,(byte)(255-r[i].r));
                float red=c[i].r/255f,green=c[i].g/255f,blue=c[i].b/255f;
                bool warm=red>green*1.08f&&green>blue*1.035f&&red>.20f&&green>.12f;
                bool iris=false;
                if(part.kind=="Face"&&red<.48f&&green<.38f&&blue<.32f&&red>green*1.12f){
                    float u=(i%width+.5f)/width,v=(i/width+.5f)/height;
                    foreach(var rect in part.eyeUVRects??Array.Empty<UVRect>())if(u>=rect.x&&u<=rect.x+rect.w&&v>=rect.y&&v<=rect.y+rect.h){iris=true;break;}
                }
                bool skinPixel=(part.kind=="Face"||part.kind=="Body")&&warm&&!iris;
                mask[i]=new Color32(skinPixel?(byte)255:(byte)0,0,iris?(byte)255:(byte)0,255);
                if(skinPixel){skin+=(Color)c[i];skinCount++;}
                if(part.kind=="Hair"&&Mathf.Max(red,green,blue)-Mathf.Min(red,green,blue)<.13f&&red<.5f){hairLuma+=((Color)c[i]).linear.grayscale;hairCount++;}
            }
            SavePixels(folder+"/MetallicSmoothness.png",width,height,packed);SavePixels(folder+"/PaletteMask.png",width,height,mask);
        }finally{Object.DestroyImmediate(color);Object.DestroyImmediate(metallic);Object.DestroyImmediate(rough);}
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        foreach(string name in new[]{"BaseColor","Normal","MetallicSmoothness","PaletteMask"}){
            var t=(TextureImporter)AssetImporter.GetAtPath(folder+"/"+name+".png");
            t.textureType=name=="Normal"?TextureImporterType.NormalMap:TextureImporterType.Default;t.sRGBTexture=name=="BaseColor";
            t.maxTextureSize=part.kind=="Face"&&name=="BaseColor"?2048:1024;t.mipmapEnabled=true;t.isReadable=false;
            t.wrapMode=TextureWrapMode.Repeat;t.filterMode=FilterMode.Trilinear;t.anisoLevel=2;t.alphaIsTransparency=false;t.textureCompression=TextureImporterCompression.Compressed;
            foreach(string platform in new[]{"Android","iPhone"})t.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name=platform,overridden=true,maxTextureSize=t.maxTextureSize,format=TextureImporterFormat.ASTC_6x6,compressionQuality=75});
            t.SaveAndReimport();
        }
        var shader=Shader.Find("InfiniteGacha/HeroAuthoredSurface");if(shader==null)throw new InvalidOperationException("New local shader missing");
        var material=new Material(shader){name="HeroProvided_"+key};
        foreach(var pair in new[]{("_BaseMap","BaseColor"),("_BumpMap","Normal"),("_MetallicGlossMap","MetallicSmoothness"),("_PaletteMask","PaletteMask")})material.SetTexture(pair.Item1,AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/"+pair.Item2+".png"));
        material.SetFloat("_IdentityKind",part.kind=="Hair"?2:part.kind=="Body"||part.kind=="Face"?1:0);
        material.SetColor("_SkinReference",(skinCount==0?new Color(.7f,.5f,.4f):skin/skinCount).linear);
        material.SetOverrideTag("HeroCalibration","1212-r02");
        material.SetFloat("_HairReference",hairCount==0?.06f:(float)(hairLuma/hairCount));
        AssetDatabase.CreateAsset(material,folder+"/Surface.mat");return material;
    }
    static void CreateBody(bool female)
    {
        string sex=female?"Female":"Male";var definition=ModularCharacterFactory.Definition;
        var reference=female?definition.female:definition.male;var body=Object.Instantiate(reference);
        try{
            body.name=sex+"HeroGame42";StripControllers(body);
            var map=body.GetComponentsInChildren<Transform>(true).ToDictionary(t=>t.name,t=>t);
            foreach(var renderer in body.GetComponentsInChildren<Renderer>(true))renderer.sharedMaterial=definition.surface;
            foreach(var old in body.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(s=>s.name.StartsWith("Body",StringComparison.Ordinal)))Object.DestroyImmediate(old.gameObject);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+sex+"Body.prefab");
            foreach(var original in source.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                var relative=source.transform.worldToLocalMatrix*original.transform.localToWorldMatrix;
                var child=new GameObject("Body_LOD"+original.name.Last());child.transform.SetParent(body.transform,false);
                child.transform.localPosition=relative.GetColumn(3);child.transform.localRotation=relative.rotation;child.transform.localScale=relative.lossyScale;
                var skinRenderer=child.AddComponent<SkinnedMeshRenderer>();skinRenderer.sharedMesh=original.sharedMesh;
                skinRenderer.sharedMaterials=original.sharedMaterials;skinRenderer.bones=original.bones.Select(b=>map[b.name]).ToArray();skinRenderer.rootBone=map[original.rootBone.name];skinRenderer.localBounds=original.localBounds;
            }
            var fallback=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Models/"+sex+"Fallbacks.fbx");
            if(fallback!=null)foreach(var original in fallback.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
                var target=body.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(s=>s.name==original.name);
                var relative=fallback.transform.worldToLocalMatrix*original.transform.localToWorldMatrix;target.transform.SetParent(body.transform,false);
                target.transform.localPosition=relative.GetColumn(3);target.transform.localRotation=relative.rotation;target.transform.localScale=relative.lossyScale;
                target.sharedMesh=original.sharedMesh;target.bones=original.bones.Select(b=>map[b.name]).ToArray();target.rootBone=map[original.rootBone.name];target.localBounds=original.localBounds;
            }
            SetLods(body,body.GetComponentsInChildren<Renderer>(true));
            for(int shape=0;shape<3;shape++)if(!ModularHeroContractRules.ValidateBody(reference,body,shape,true,out var reason))throw new InvalidOperationException(sex+" body: "+reason);
            PrefabUtility.SaveAsPrefabAsset(body,Root+"/Prefabs/"+sex+"Hero.prefab");
        }finally{Object.DestroyImmediate(body);}
    }
    public sealed class KitScope:IDisposable
    {
        public readonly ModularCharacterDefinition kit;
        public KitScope(){kit=Object.Instantiate(ModularCharacterFactory.Definition);Configure(kit);}
        public void Dispose()=>Object.DestroyImmediate(kit);
    }
    public static void Configure(ModularCharacterDefinition kit)
    {
        GameObject P(string name)=>AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/"+name+".prefab")??throw new InvalidOperationException("Prefab absent: "+name);
        void Add(ref GameObject[] catalog,int index,GameObject prefab){if(catalog.Length<=index)Array.Resize(ref catalog,index+1);catalog[index]=prefab;}
        Add(ref kit.hairPrefabs,200,P("HairAsymmetric"));Add(ref kit.facePrefabs,200,P("FaceOval"));Add(ref kit.facePrefabs,201,P("FaceNarrow"));
        var policies=(kit.pieceMaterials??Array.Empty<ModularPieceMaterialBinding>()).Where(b=>b!=null&&!AssetDatabase.GetAssetPath(b.prefab).StartsWith(Root,StringComparison.Ordinal)).ToList();
        foreach(string name in new[]{"HairAsymmetric","FaceOval","FaceNarrow"})policies.Add(new ModularPieceMaterialBinding{prefab=P(name),approvedForProduction=true,anatomies=ModularAnatomies.Both,bodyShapes=ModularBodyShapes.All});
        var variants=(kit.bodyVariants??Array.Empty<ModularBodyVariant>()).Where(v=>v!=null&&!v.id.StartsWith("hero1212.",StringComparison.Ordinal)).ToList();
        foreach(bool female in new[]{false,true}){
            string sex=female?"Female":"Male",id="hero1212."+(female?"female":"male");int index=female?202:201;
            Add(ref kit.topPrefabs,index,P(sex+"Top"));Add(ref kit.bottomPrefabs,index,P(sex+"Pants"));Add(ref kit.bootsPrefabs,index,P(sex+"Boots"));
            foreach(string kind in new[]{"Top","Pants","Boots","Armor"})policies.Add(new ModularPieceMaterialBinding{prefab=P(sex+kind),approvedForProduction=true,anatomies=female?ModularAnatomies.Female:ModularAnatomies.Male,bodyShapes=ModularBodyShapes.All});
            variants.Add(new ModularBodyVariant{id=id,prefab=P(sex+"Hero"),female=female,approvedForProduction=true,bodyShapes=ModularBodyShapes.All,armorLightPrefab=P(sex+"Armor"),armorLightIncludesLining=true,appearance=new ModularAppearancePreset{
                hair=200,faceEven=200,faceOdd=201,top=index,bottom=index,boots=index,hairName="médio assimétrico",faceEvenName="oval",faceOddName="estreito",topName="camisa e colete azul-petróleo",bottomName="calças ajustadas com joelheiras",bootsName="botas curtas de couro com fivela",armorLightName="armadura leve acolchoada marfim"}});
            if(female)kit.defaultFemaleBodyVariantId=id;else kit.defaultMaleBodyVariantId=id;
        }
        kit.bodyVariants=variants.ToArray();kit.pieceMaterials=policies.ToArray();kit.revision="0.121.2-provided-hero-set";
    }
    public static void ValidateAdmission(ModularCharacterDefinition kit)
    {
        foreach(var variant in kit.bodyVariants.Where(v=>v.id.StartsWith("hero1212.",StringComparison.Ordinal)))
            for(int shape=0;shape<3;shape++){
                var profile=CharacterVisualProfile.Create(1212,variant.female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);profile.bodyShape=shape;
                var root=new GameObject("WholeSetBindProbe");
                try{
                    var view=root.AddComponent<ModularCharacterView>();view.enabled=false;view.Initialize(kit,profile,0);
                    if(view.SelectedBodyVariantId!=variant.id)throw new InvalidOperationException("Body fallback: "+view.BodyVariantFallbackReason);
                    foreach(var slot in new[]{ModularAttachmentSlot.Face,ModularAttachmentSlot.Top,ModularAttachmentSlot.Bottom,ModularAttachmentSlot.Boots})if(view.GetSkinnedAttachment(slot)==null)throw new InvalidOperationException("Absent "+slot);
                    view.Bind(null,new CombatUnit{hp=100,maxHp=100,weapon=HeroWeapon.Sword,armor=HeroArmor.Leather});
                    if(view.GetSkinnedAttachment(ModularAttachmentSlot.Armor)==null)throw new InvalidOperationException("Absent light armor");
                }finally{Object.DestroyImmediate(root);}
            }
    }
}
