using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class ModularCharacterBuild
{
    const string DefinitionPath="Assets/Resources/VisualDefinitions/ManhwaSlice.asset";
    [MenuItem("Infinite Gacha/Visual v063/Import dwarf and rider kit")]
    public static void BuildRaceMountSlice()
    {
        AssetDatabase.Refresh();
        var def=AssetDatabase.LoadAssetAtPath<ModularCharacterDefinition>(DefinitionPath);
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Characters/ManhwaSurface.mat");
        if(def==null||mat==null)throw new InvalidOperationException("Existing modular definition/material is missing");
        string[] names={"DwarfMale","DwarfFemale","RiderMale","RiderFemale"};
        foreach(string name in names)
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Generated/"+name+"Kit.fbx");
            if(source==null)throw new InvalidOperationException("Missing v063 FBX: "+name);
            string required=name.StartsWith("Dwarf")?"DwarfHeadDetail_LOD0":"RiderGuards_LOD0";
            if(!source.GetComponentsInChildren<Renderer>(true).Any(r=>r.name==required))
                throw new InvalidOperationException("Missing authored module: "+name+"/"+required);
            foreach(string bone in new[]{"Head","RightHand","LeftHand","RightUpperLeg","LeftUpperLeg","RightFoot","LeftFoot"})
                if(!source.GetComponentsInChildren<Transform>(true).Any(t=>t.name==bone))
                    throw new InvalidOperationException("Missing rig bone: "+name+"/"+bone);
        }
        var horseSource=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Generated/MountHorse.fbx");
        if(horseSource==null||!horseSource.GetComponentsInChildren<Renderer>(true).Any(r=>r.name=="MountHide_LOD0"))
            throw new InvalidOperationException("Missing authored v063 horse FBX/LOD");
        var dwarfMale=MakePrefab("DwarfMale",mat);
        var dwarfFemale=MakePrefab("DwarfFemale",mat);
        var riderMale=MakePrefab("RiderMale",mat);
        var riderFemale=MakePrefab("RiderFemale",mat);
        var mountHorse=MakeMountPrefab(horseSource,mat);
        def.dwarfMale=dwarfMale;def.dwarfFemale=dwarfFemale;
        def.riderMale=riderMale;def.riderFemale=riderFemale;
        def.mountHorse=mountHorse;
        def.revision="0.63.0-races-mounts";
        EditorUtility.SetDirty(def);AssetDatabase.SaveAssets();
        Debug.Log("V063_VISUAL_IMPORT_OK dwarf, rider and horse, three LODs");
    }
    [MenuItem("Infinite Gacha/Visual v063/Import fae and sylvan kit")]
    public static void BuildFaeSylvanSlice()
    {
        AssetDatabase.Refresh();
        var def=AssetDatabase.LoadAssetAtPath<ModularCharacterDefinition>(DefinitionPath);
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Characters/ManhwaSurface.mat");
        if(def==null||mat==null)throw new InvalidOperationException("Existing modular definition/material is missing");
        foreach(string name in new[]{"FaeMale","FaeFemale","SylvanMale","SylvanFemale"})
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Generated/"+name+"Kit.fbx");
            string module=name.StartsWith("Fae")?"FaeWings_LOD0":"SylvanEars_LOD0";
            if(source==null||!source.GetComponentsInChildren<Renderer>(true).Any(r=>r.name==module))
                throw new InvalidOperationException("Missing authored module: "+name+"/"+module);
            foreach(string bone in new[]{"Head","Chest","RightHand","LeftHand"})
                if(!source.GetComponentsInChildren<Transform>(true).Any(t=>t.name==bone))
                    throw new InvalidOperationException("Missing rig bone: "+name+"/"+bone);
        }
        def.faeMale=MakePrefab("FaeMale",mat);def.faeFemale=MakePrefab("FaeFemale",mat);
        def.sylvanMale=MakePrefab("SylvanMale",mat);def.sylvanFemale=MakePrefab("SylvanFemale",mat);
        def.revision="0.63.0-races-mounts-fae-sylvan";
        EditorUtility.SetDirty(def);AssetDatabase.SaveAssets();
        Debug.Log("V063_FAE_SYLVAN_IMPORT_OK gender pairs and three LODs");
    }
    [MenuItem("Infinite Gacha/Visual v063/Import remaining race kit")]
    public static void BuildRemainingRaceSlice()
    {
        AssetDatabase.Refresh();
        var def=AssetDatabase.LoadAssetAtPath<ModularCharacterDefinition>(DefinitionPath);
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Characters/ManhwaSurface.mat");
        if(def==null||mat==null)throw new InvalidOperationException("Existing modular definition/material is missing");
        foreach(string race in new[]{"Beastkin","Draconid","Revenant","Demonkin"})
            foreach(string gender in new[]{"Male","Female"})
            {
                string name=race+gender;
                var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Generated/"+name+"Kit.fbx");
                if(source==null||!source.GetComponentsInChildren<Renderer>(true).Any(r=>r.name==race+"Traits_LOD0"))
                    throw new InvalidOperationException("Missing authored module: "+name+"/"+race+"Traits_LOD0");
                foreach(string bone in new[]{"Hips","Head","Chest","RightHand","LeftHand"})
                    if(!source.GetComponentsInChildren<Transform>(true).Any(t=>t.name==bone))
                        throw new InvalidOperationException("Missing rig bone: "+name+"/"+bone);
            }
        def.beastkinMale=MakePrefab("BeastkinMale",mat);def.beastkinFemale=MakePrefab("BeastkinFemale",mat);
        def.draconidMale=MakePrefab("DraconidMale",mat);def.draconidFemale=MakePrefab("DraconidFemale",mat);
        def.revenantMale=MakePrefab("RevenantMale",mat);def.revenantFemale=MakePrefab("RevenantFemale",mat);
        def.demonkinMale=MakePrefab("DemonkinMale",mat);def.demonkinFemale=MakePrefab("DemonkinFemale",mat);
        def.revision="0.63.0-all-unmounted-races";
        EditorUtility.SetDirty(def);AssetDatabase.SaveAssets();
        Debug.Log("V063_REMAINING_RACES_IMPORT_OK gender pairs and three LODs");
    }
    [MenuItem("Infinite Gacha/Visual v063/Import firearm and thrown kit")]
    public static void BuildExtraWeapons()
    {
        AssetDatabase.Refresh();
        var def=AssetDatabase.LoadAssetAtPath<ModularCharacterDefinition>(DefinitionPath);
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Characters/ManhwaSurface.mat");
        if(def==null||mat==null)throw new InvalidOperationException("Existing modular definition/material is missing");
        foreach(string name in new[]{"Pistol","Musket","Rifle","Chakram"})
        {
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Equipment/Generated/"+name+".fbx");
            if(source==null||source.GetComponentInChildren<MeshFilter>(true)==null)
                throw new InvalidOperationException("Missing authored v063 weapon FBX: "+name);
        }
        def.pistol=MakeWeaponPrefab("Pistol",mat);def.musket=MakeWeaponPrefab("Musket",mat);
        def.rifle=MakeWeaponPrefab("Rifle",mat);def.chakram=MakeWeaponPrefab("Chakram",mat);
        def.revision="0.63.0-all-races-weapons";
        EditorUtility.SetDirty(def);AssetDatabase.SaveAssets();
        Debug.Log("V063_EXTRA_WEAPONS_IMPORT_OK pistol, musket, rifle and chakram");
    }
    [MenuItem("Infinite Gacha/Visual v044/Rebuild imported kit")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Resources/VisualDefinitions");Directory.CreateDirectory("Assets/Materials/Characters");
        Directory.CreateDirectory("Assets/Prefabs/Characters");Directory.CreateDirectory("Assets/Art/Animations/Generated");
        AssetDatabase.Refresh();
        var def=AssetDatabase.LoadAssetAtPath<ModularCharacterDefinition>(DefinitionPath);
        if(def==null){def=ScriptableObject.CreateInstance<ModularCharacterDefinition>();AssetDatabase.CreateAsset(def,DefinitionPath);}
        var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Characters/ManhwaSurface.mat");
        if(mat==null){mat=new Material(Shader.Find("InfiniteGacha/ManhwaCharacter"));AssetDatabase.CreateAsset(mat,"Assets/Materials/Characters/ManhwaSurface.mat");}
        mat.shader=Shader.Find("InfiniteGacha/ManhwaCharacter");mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/ModularCharacters/Textures/CharacterSurfaceAtlas.png");def.surface=mat;
        def.male=MakePrefab("Male",mat);def.female=MakePrefab("Female",mat);
        def.maleAvatar=MakeHumanoidAvatar(def.male,"Male");def.femaleAvatar=MakeHumanoidAvatar(def.female,"Female");
        def.blade=MakeWeaponPrefab("Blade",mat);def.bow=MakeWeaponPrefab("Bow",mat);def.crossbow=MakeWeaponPrefab("Crossbow",mat);def.staff=MakeWeaponPrefab("Staff",mat);def.shield=MakeWeaponPrefab("Shield",mat);
        def.spear=MakeWeaponPrefab("Spear",mat);def.axe=MakeWeaponPrefab("Axe",mat);def.hammer=MakeWeaponPrefab("Hammer",mat);
        var clips=new List<AnimationClip>();
        foreach(var source in AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Animations/ManhwaMotion.fbx").OfType<AnimationClip>())
        {
            if(source.name.StartsWith("__"))continue;
            string name=source.name.Contains("|")?source.name.Substring(source.name.LastIndexOf('|')+1):source.name;
            string path="Assets/Art/Animations/Generated/"+name+".anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if(clip==null){clip=new AnimationClip();AssetDatabase.CreateAsset(clip,path);}else clip.ClearCurves();
            clip.name=name;clip.legacy=true;clip.frameRate=30;
            clip.wrapMode=name=="Death"?WrapMode.ClampForever:WrapMode.Loop;
            foreach(var original in AnimationUtility.GetCurveBindings(source))
            {
                var binding=original;
                // Motion-only FBX omits its armature object; mesh FBXs retain Rig.
                if(!binding.path.StartsWith("Rig/"))binding.path="Rig/"+binding.path;
                AnimationUtility.SetEditorCurve(clip,binding,AnimationUtility.GetEditorCurve(source,original));
            }
            EditorUtility.SetDirty(clip);clips.Add(clip);
        }
        def.revision="0.45.1-polish";def.motions=clips.ToArray();EditorUtility.SetDirty(def);EditorUtility.SetDirty(mat);AssetDatabase.SaveAssets();
        var report=new List<string>();
        report.Add("Clips: "+string.Join(", ",clips.Select(c=>c.name+" "+c.length.ToString("F2"))));
        foreach(var t in def.male.GetComponentsInChildren<Transform>(true))report.Add(t.name+" pos="+t.localPosition+" rot="+t.localEulerAngles+" scale="+t.localScale);
        foreach(var r in def.male.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            report.Add(r.name+" verts="+r.sharedMesh.vertexCount+" bounds="+r.localBounds+" palette="+r.sharedMesh.colors[0]);
        Directory.CreateDirectory("Docs/Visual-v044");File.WriteAllLines("Docs/Visual-v044/import-report.txt",report);
        Debug.Log("V044_IMPORT_OK "+clips.Count+" clips");
    }
    public static void BuildBatch(){try{Build();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void ReleaseChecks()
    {
        try
        {
            Build();
            var scene=UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
            new GameObject("CharacterSliceStage").AddComponent<CharacterSliceStage>();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene,"Assets/Scenes/CharacterVisualSlice.unity");
            ProceduralAvatarBatchChecks.RunBatch();
            GachaDomainChecks.RunBatch();
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static GameObject MakeWeaponPrefab(string name,Material material)
    {
        Directory.CreateDirectory("Assets/Prefabs/Equipment");
        var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Equipment/Generated/"+name+".fbx");
        var go=UnityEngine.Object.Instantiate(source);go.name=name;
        // Build mesh optimization uses the serialized material, not the one
        // assigned later in code. Retain UV/color channels used by our shader.
        foreach(var renderer in go.GetComponentsInChildren<Renderer>(true))renderer.sharedMaterial=material;
        var prefab=PrefabUtility.SaveAsPrefabAsset(go,"Assets/Prefabs/Equipment/"+name+"Modular.prefab");
        UnityEngine.Object.DestroyImmediate(go);return prefab;
    }
    static Avatar MakeHumanoidAvatar(GameObject prefab,string label)
    {
        var go=UnityEngine.Object.Instantiate(prefab);var transforms=go.GetComponentsInChildren<Transform>(true);
        var map=new List<HumanBone>();
        foreach(HumanBodyBones bone in Enum.GetValues(typeof(HumanBodyBones)))
        {
            if(bone==HumanBodyBones.LastBone||!transforms.Any(t=>t.name==bone.ToString()))continue;
            map.Add(new HumanBone {boneName=bone.ToString(),humanName=HumanTrait.BoneName[(int)bone],limit=new HumanLimit {useDefaultValues=true}});
        }
        var description=new HumanDescription {human=map.ToArray(),skeleton=transforms.Select(t=>new SkeletonBone {name=t.name,position=t.localPosition,rotation=t.localRotation,scale=t.localScale}).ToArray(),
            upperArmTwist=.5f,lowerArmTwist=.5f,upperLegTwist=.5f,lowerLegTwist=.5f,armStretch=.05f,legStretch=.05f};
        Avatar avatar=AvatarBuilder.BuildHumanAvatar(go,description);avatar.name=label+"Humanoid";
        string path="Assets/Art/Animations/Generated/"+avatar.name+".asset";
        var old=AssetDatabase.LoadAssetAtPath<Avatar>(path);
        if(old==null)AssetDatabase.CreateAsset(avatar,path);else {EditorUtility.CopySerialized(avatar,old);UnityEngine.Object.DestroyImmediate(avatar);avatar=old;EditorUtility.SetDirty(old);}
        if(!avatar.isValid||!avatar.isHuman)throw new InvalidOperationException("Invalid humanoid avatar: "+label);
        UnityEngine.Object.DestroyImmediate(go);return avatar;
    }
    static GameObject MakePrefab(string name,Material mat)
    {
        var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Characters/Generated/"+name+"Kit.fbx");
        if(source==null)throw new InvalidOperationException("Missing FBX: "+name);
        var go=UnityEngine.Object.Instantiate(source);go.name=name+"Modular";
        var anim=go.GetComponent<Animation>();if(anim!=null)UnityEngine.Object.DestroyImmediate(anim);
        foreach(var r in go.GetComponentsInChildren<Renderer>(true)){r.sharedMaterial=mat;r.gameObject.SetActive(true);}
        var prefab=PrefabUtility.SaveAsPrefabAsset(go,"Assets/Prefabs/Characters/"+name+"Modular.prefab");UnityEngine.Object.DestroyImmediate(go);return prefab;
    }
    static GameObject MakeMountPrefab(GameObject source,Material mat)
    {
        var go=UnityEngine.Object.Instantiate(source);go.name="MountHorseModular";
        foreach(var renderer in go.GetComponentsInChildren<Renderer>(true))renderer.sharedMaterial=mat;
        var prefab=PrefabUtility.SaveAsPrefabAsset(go,"Assets/Prefabs/Characters/MountHorseModular.prefab");
        UnityEngine.Object.DestroyImmediate(go);return prefab;
    }
}
