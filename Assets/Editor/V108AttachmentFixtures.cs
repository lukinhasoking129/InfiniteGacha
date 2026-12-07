using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Project-authored validation prototype; never edits the master FBX or player save.</summary>
public static partial class V108AttachmentFixtures
{
    public const string Root="Assets/Resources/ModularAttachmentsV108";
    public static void BuildHairBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var kit=ModularCharacterFactory.Definition;
            string target=Root+"/HairSocketDemo.prefab";
            if(File.Exists(target))throw new InvalidOperationException("Never overwrite an existing prototype");
            Directory.CreateDirectory(Root);AssetDatabase.Refresh();
            var source=UnityEngine.Object.Instantiate(kit.male);
            var piece=new GameObject("HairSocketDemo");
            try
            {
                var renderers=new Renderer[3];
                for(int level=0;level<3;level++)
                {
                    var skin=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.name.StartsWith("Hair8_")&&r.name.EndsWith("LOD"+level));
                    var mesh=new Mesh{name="HairSocketDemoLOD"+level};skin.BakeMesh(mesh);
                    var vertices=mesh.vertices;
                    for(int i=0;i<vertices.Length;i++)vertices[i]=source.transform.InverseTransformPoint(skin.transform.TransformPoint(vertices[i]));
                    float top=vertices.Max(v=>v.y),bottom=vertices.Min(v=>v.y),middle=(top+bottom)*.5f;
                    for(int i=0;i<vertices.Length;i++)
                    {
                        var v=vertices[i];
                        if(v.y>middle){v.y+=(v.y-middle)*.24f;v.x+=(v.y-middle)*.18f;}
                        vertices[i]=v-ModularCharacterView.HairAnchor;
                    }
                    mesh.vertices=vertices;mesh.RecalculateNormals();mesh.RecalculateBounds();
                    AssetDatabase.CreateAsset(mesh,Root+"/HairSocketDemoLOD"+level+".asset");
                    var child=new GameObject("HairSocketDemo_LOD"+level);child.transform.SetParent(piece.transform,false);
                    child.AddComponent<MeshFilter>().sharedMesh=mesh;
                    var renderer=child.AddComponent<MeshRenderer>();renderer.sharedMaterial=kit.surface;renderers[level]=renderer;
                }
                var group=piece.AddComponent<LODGroup>();
                group.SetLODs(new[]{new LOD(.24f,new[]{renderers[0]}),new LOD(.10f,new[]{renderers[1]}),new LOD(.025f,new[]{renderers[2]})});group.RecalculateBounds();
                var prefab=PrefabUtility.SaveAsPrefabAsset(piece,target);
                var prefabs=new GameObject[Math.Max(11,kit.hairPrefabs?.Length??0)];
                if(kit.hairPrefabs!=null)Array.Copy(kit.hairPrefabs,prefabs,kit.hairPrefabs.Length);
                if(prefabs[10]!=null)throw new InvalidOperationException("Do not replace an existing hair index");
                prefabs[10]=prefab;kit.hairPrefabs=prefabs;EditorUtility.SetDirty(kit);AssetDatabase.SaveAssets();
                var evidence="Docs/0.108.0/Native/"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(evidence);
                File.WriteAllText(evidence+"/hair-prototype.txt","Hair index10, rigid MeshRenderers, three LODs, new raised asymmetric quiff derived from project-owned Hair8 geometry. Not Meshy/final artwork. Master FBX unchanged.");
                File.WriteAllLines(evidence+"/bones.txt",source.GetComponentsInChildren<SkinnedMeshRenderer>(true).SelectMany(r=>r.bones).Where(t=>t!=null).Select(t=>t.name).Distinct().OrderBy(n=>n));
            }
            finally{UnityEngine.Object.DestroyImmediate(piece);UnityEngine.Object.DestroyImmediate(source);}
            Debug.Log("V108_HAIR_PROTOTYPE_PASS");EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
    }
}
