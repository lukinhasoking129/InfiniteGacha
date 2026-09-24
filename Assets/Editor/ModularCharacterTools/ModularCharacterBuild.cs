using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class ModularCharacterBuild
{
    const string DefinitionPath="Assets/Resources/VisualDefinitions/ManhwaSlice.asset";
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
}
