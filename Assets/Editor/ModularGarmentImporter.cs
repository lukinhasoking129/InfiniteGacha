using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Authoring helper: mechanical prefab creation, NOT automatic artistic acceptance.</summary>
public static class ModularGarmentImporter
{
    [MenuItem("Assets/Infinite Gacha/Peça modular/Criar prefab skinned validado",true)]
    static bool CanCreate()=>Selection.activeObject is GameObject&&AssetDatabase.GetAssetPath(Selection.activeObject).EndsWith(".fbx",StringComparison.OrdinalIgnoreCase);
    [MenuItem("Assets/Infinite Gacha/Peça modular/Criar prefab skinned validado")]
    static void CreateSelected()
    {
        var source=(GameObject)Selection.activeObject;
        string path=EditorUtility.SaveFilePanelInProject("Novo prefab de roupa",source.name+"Shared","prefab","Escolha destino novo fora das pastas protegidas. Validação mecânica não garante encaixe artístico.","Assets/Resources/ModularGarments");
        if(string.IsNullOrEmpty(path))return;
        try{Selection.activeObject=Create(source,path);}
        catch(Exception e){Debug.LogException(e);EditorUtility.DisplayDialog("Peça não admitida",e.Message,"Fechar");}
    }
    public static GameObject Create(GameObject source,string destination,bool female=false)
    {
        string resourcesRoot=Path.GetFullPath("Assets/Resources")+Path.DirectorySeparatorChar;
        string resolved=string.IsNullOrWhiteSpace(destination)?string.Empty:Path.GetFullPath(destination);
        if(source==null||string.IsNullOrEmpty(destination)||!destination.StartsWith("Assets/Resources/",StringComparison.Ordinal)||
            !resolved.StartsWith(resourcesRoot,StringComparison.OrdinalIgnoreCase)||!destination.EndsWith(".prefab",StringComparison.OrdinalIgnoreCase)||File.Exists(resolved))
            throw new InvalidOperationException("Destino deve ser um NOVO prefab em Assets/Resources, sem sobrescrita.");
        Directory.CreateDirectory(Path.GetDirectoryName(destination));AssetDatabase.Refresh();
        var preview=EditorSceneManager.NewPreviewScene();
        var root=UnityEngine.Object.Instantiate(source);root.name=Path.GetFileNameWithoutExtension(destination);
        var actor=new GameObject("GarmentBindValidation");
        SceneManager.MoveGameObjectToScene(root,preview);SceneManager.MoveGameObjectToScene(actor,preview);
        try
        {
            foreach(var animator in root.GetComponentsInChildren<Animator>(true))UnityEngine.Object.DestroyImmediate(animator);
            foreach(var animation in root.GetComponentsInChildren<Animation>(true))UnityEngine.Object.DestroyImmediate(animation);
            var skins=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if(skins.Length==0||root.GetComponentsInChildren<MeshRenderer>(true).Length!=0)throw new InvalidOperationException("Exporte somente a roupa skinned e seu rig de referência, sem corpo ou partes rígidas.");
            var kit=ModularCharacterFactory.Definition;
            foreach(var skin in skins)skin.sharedMaterial=kit.surface;
            // One mesh is a valid prototype; production LODs must be authored/reviewed separately.
            if(root.GetComponentInChildren<LODGroup>(true)==null)root.AddComponent<LODGroup>().SetLODs(new[]{new LOD(.24f,skins),new LOD(.10f,skins),new LOD(.025f,skins)});
            var p=CharacterVisualProfile.Create(10912,female?HeroGender.Feminino:HeroGender.Masculino,HeroRole.Vanguard,2);p.bodyShape=0;
            var view=actor.AddComponent<ModularCharacterView>();view.Initialize(kit,p,0);
            if(!view.TryAttachSkinnedPiece(ModularAttachmentSlot.Top,root,out var reason))throw new InvalidOperationException(reason);
            return PrefabUtility.SaveAsPrefabAsset(root,destination);
        }
        finally{UnityEngine.Object.DestroyImmediate(actor);UnityEngine.Object.DestroyImmediate(root);EditorSceneManager.ClosePreviewScene(preview);}
    }
}
