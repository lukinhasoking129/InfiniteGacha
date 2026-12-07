using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class V109FaceFixtures
{
    public const string Root="Assets/Resources/ModularAttachmentsV109";
    public static void RepairNormalsBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            foreach(bool female in new[]{false,true})
            {
                var source=UnityEngine.Object.Instantiate(female?kit.female:kit.male);
                try
                {
                    for(int l=0;l<3;l++)
                    {
                        var skin=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Face4_LOD"+l);
                        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+"/FaceSocket"+(female?"Female":"Male")+"LOD"+l+".asset");
                        var baked=new Mesh();skin.BakeMesh(baked);
                        var relative=source.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
                        mesh.normals=baked.normals.Select(n=>relative.inverse.transpose.MultiplyVector(n).normalized).ToArray();
                        var tangents=baked.tangents;
                        mesh.tangents=tangents.Select(t=>{var v=relative.MultiplyVector(new Vector3(t.x,t.y,t.z)).normalized;return new Vector4(v.x,v.y,v.z,t.w);}).ToArray();
                        EditorUtility.SetDirty(mesh);UnityEngine.Object.DestroyImmediate(baked);
                    }
                }
                finally{UnityEngine.Object.DestroyImmediate(source);}
            }
            AssetDatabase.SaveAssets();EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void BuildBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            Directory.CreateDirectory(Root);AssetDatabase.Refresh();
            var catalog=new GameObject[Math.Max(8,kit.facePrefabs.Length)];Array.Copy(kit.facePrefabs,catalog,kit.facePrefabs.Length);
            for(int gender=0;gender<2;gender++)
            {
                string name="FaceSocket"+(gender==0?"Male":"Female"),path=Root+"/"+name+".prefab";
                if(File.Exists(path)||catalog[6+gender]!=null)throw new InvalidOperationException("Do not overwrite native examples or indices");
                var source=UnityEngine.Object.Instantiate(gender==0?kit.male:kit.female);var piece=new GameObject(name);
                try
                {
                    var renderers=new Renderer[3];
                    for(int level=0;level<3;level++)
                    {
                        var skin=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name=="Face4_LOD"+level);
                        var mesh=new Mesh{name=name+"LOD"+level};skin.BakeMesh(mesh);
                        var vertices=mesh.vertices;
                        for(int v=0;v<vertices.Length;v++)vertices[v]=source.transform.InverseTransformPoint(skin.transform.TransformPoint(vertices[v]))-ModularCharacterView.FaceAnchor;
                        mesh.vertices=vertices;mesh.RecalculateBounds();
                        var relative=source.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
                        mesh.normals=mesh.normals.Select(n=>relative.inverse.transpose.MultiplyVector(n).normalized).ToArray();
                        AssetDatabase.CreateAsset(mesh,Root+"/"+mesh.name+".asset");
                        var child=new GameObject(name+"_LOD"+level);child.transform.SetParent(piece.transform,false);
                        child.AddComponent<MeshFilter>().sharedMesh=mesh;renderers[level]=child.AddComponent<MeshRenderer>();renderers[level].sharedMaterial=kit.surface;
                    }
                    piece.AddComponent<LODGroup>().SetLODs(new[]{new LOD(.24f,new[]{renderers[0]}),new LOD(.10f,new[]{renderers[1]}),new LOD(.025f,new[]{renderers[2]})});
                    catalog[6+gender]=PrefabUtility.SaveAsPrefabAsset(piece,path);
                }
                finally{UnityEngine.Object.DestroyImmediate(piece);UnityEngine.Object.DestroyImmediate(source);}
            }
            kit.facePrefabs=catalog;EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void AuditBatch()
    {
        var report=new StringBuilder();
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            foreach(var prefab in new[]{kit.male,kit.female})
            {
                var source=UnityEngine.Object.Instantiate(prefab);
                try
                {
                    foreach(var skin in source.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r=>r.name.StartsWith("Face")))
                    {
                        var weights=skin.sharedMesh.boneWeights;var bs=skin.bones;int other=0;
                        foreach(var w in weights)
                        {
                            var indices=new[]{w.boneIndex0,w.boneIndex1,w.boneIndex2,w.boneIndex3};
                            var values=new[]{w.weight0,w.weight1,w.weight2,w.weight3};
                            for(int j=0;j<4;j++)if(values[j]>.00001f&&bs[indices[j]].name!="Head")other++;
                        }
                        report.AppendLine(prefab.name+"/"+skin.name+" vertices="+weights.Length+" nonHeadInfluences="+other+" shapes="+string.Join(",",Enumerable.Range(0,skin.sharedMesh.blendShapeCount).Select(s=>skin.sharedMesh.GetBlendShapeName(s))));
                    }
                }
                finally{UnityEngine.Object.DestroyImmediate(source);}
            }
            var folder="Docs/0.109.0/FaceAudit/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);
            File.WriteAllText(folder+"/result.txt",report.ToString());Debug.Log(report);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
