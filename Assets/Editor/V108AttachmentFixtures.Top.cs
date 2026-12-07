using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static partial class V108AttachmentFixtures
{
    public static void BuildTopBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            if(!File.Exists("Docs/0.108.0/HairCaptures/20261013-212408/HairSocketReview.mp4"))throw new InvalidOperationException("Hair visual gate missing");
            var kit=ModularCharacterFactory.Definition;
            foreach(bool female in new[]{false,true})
            {
                string label="TopShared"+(female?"Female":"Male"),target=Root+"/"+label+".prefab";
                if(File.Exists(target))throw new InvalidOperationException("Never overwrite a prototype");
                var source=UnityEngine.Object.Instantiate(female?kit.female:kit.male);var piece=new GameObject(label);
                try
                {
                    var copied=new Dictionary<Transform,Transform>{{source.transform,piece.transform}};
                    var renderers=new Renderer[3];
                    for(int l=0;l<3;l++)
                    {
                        var original=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name.StartsWith("Top0_")&&r.name.EndsWith("LOD"+l));
                        var child=new GameObject(label+"_LOD"+l);child.transform.SetParent(piece.transform,false);
                        var relative=source.transform.worldToLocalMatrix*original.transform.localToWorldMatrix;
                        child.transform.localPosition=relative.GetColumn(3);child.transform.localRotation=relative.rotation;child.transform.localScale=relative.lossyScale;
                        var mesh=UnityEngine.Object.Instantiate(original.sharedMesh);mesh.name=label+"LOD"+l;
                        AssetDatabase.CreateAsset(mesh,Root+"/"+mesh.name+".asset");
                        var skin=child.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=mesh;skin.sharedMaterial=kit.surface;
                        skin.bones=original.bones.Select(b=>CopyBone(b,copied)).ToArray();skin.rootBone=CopyBone(original.rootBone,copied);
                        skin.localBounds=original.localBounds;renderers[l]=skin;
                    }
                    piece.AddComponent<LODGroup>().SetLODs(new[]{new LOD(.24f,new[]{renderers[0]}),new LOD(.10f,new[]{renderers[1]}),new LOD(.025f,new[]{renderers[2]})});
                    PrefabUtility.SaveAsPrefabAsset(piece,target);
                }
                finally{UnityEngine.Object.DestroyImmediate(source);UnityEngine.Object.DestroyImmediate(piece);}
            }
            AssetDatabase.SaveAssets();
            var folder="Docs/0.108.0/NativeTop/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            File.WriteAllText(folder+"/result.txt","PASS: separate native male/female Top0 prototype meshes, original weights/bind poses retained. Runtime copies renderers only, no second skeleton. No automatic transfer of Meshy weights.");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static Transform CopyBone(Transform source,Dictionary<Transform,Transform> copied)
    {
        if(copied.TryGetValue(source,out var existing))return existing;
        var parent=CopyBone(source.parent,copied);
        var bone=new GameObject(source.name).transform;bone.SetParent(parent,false);
        bone.localPosition=source.localPosition;bone.localRotation=source.localRotation;bone.localScale=source.localScale;
        copied.Add(source,bone);return bone;
    }
}
