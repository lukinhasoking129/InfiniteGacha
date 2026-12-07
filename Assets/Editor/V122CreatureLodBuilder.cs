using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

/// <summary>Rebuilds only lower meshes, sharing original LOD0/rig/materials.</summary>
public static partial class V122CreatureLodBuilder
{
    public const string Root="Assets/Resources/CreatureLodsV122",Evidence="Docs/0.122.0";
    public static readonly string[] Names={"Goblin","Werewolf","Mantis","Beetle","Ogre","Horse","WolfMount"};
    [Serializable] public sealed class Geometry
    {
        public string name,sourceHash;public int level;
        public Vector3[] vertices,normals;public Vector2[] uv;
        public int[] triangles,joints;public float[] weights;
    }
    public static string Original(string name)=>(name=="WolfMount"?MeshyBiomesBuilder.Root:MeshyCreaturesBuilder.Root)+"/"+name+"/"+name+".prefab";
    public static SkinnedMeshRenderer Skin(GameObject root,int level)=>root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Single(r=>r.name.EndsWith("_LOD"+level,StringComparison.Ordinal));
    public static string MeshHash(Mesh mesh)
    {
        using(var stream=new MemoryStream())using(var writer=new BinaryWriter(stream)){
            foreach(var v in mesh.vertices){writer.Write(v.x);writer.Write(v.y);writer.Write(v.z);}
            foreach(int i in mesh.triangles)writer.Write(i);
            foreach(var v in mesh.uv){writer.Write(v.x);writer.Write(v.y);}
            foreach(var v in mesh.normals){writer.Write(v.x);writer.Write(v.y);writer.Write(v.z);}
            foreach(var v in mesh.tangents){writer.Write(v.x);writer.Write(v.y);writer.Write(v.z);writer.Write(v.w);}
            foreach(var w in mesh.boneWeights){writer.Write(w.boneIndex0);writer.Write(w.boneIndex1);writer.Write(w.boneIndex2);writer.Write(w.boneIndex3);writer.Write(w.weight0);writer.Write(w.weight1);writer.Write(w.weight2);writer.Write(w.weight3);}
            foreach(var b in mesh.bindposes)for(int i=0;i<16;i++)writer.Write(b[i]);
            writer.Flush();using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream.ToArray())).Replace("-","");
        }
    }
    public static void ExportBatch()
    {
        try{
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string folder=Evidence+"/SourceGeometry";
            if(Directory.Exists(folder))throw new InvalidOperationException("Never overwrite exported source evidence");
            Directory.CreateDirectory(folder);
            foreach(string name in Names){
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Original(name));
                if(prefab==null)throw new InvalidOperationException("Missing original "+name);
                for(int level=0;level<3;level++){
                    var mesh=Skin(prefab,level).sharedMesh;var bw=mesh.boneWeights;
                    var data=new Geometry{name=name,level=level,sourceHash=MeshHash(mesh),vertices=mesh.vertices,normals=mesh.normals,uv=mesh.uv,triangles=mesh.triangles,joints=new int[bw.Length*4],weights=new float[bw.Length*4]};
                    for(int v=0;v<bw.Length;v++){
                        var w=bw[v];data.joints[v*4]=w.boneIndex0;data.joints[v*4+1]=w.boneIndex1;data.joints[v*4+2]=w.boneIndex2;data.joints[v*4+3]=w.boneIndex3;
                        data.weights[v*4]=w.weight0;data.weights[v*4+1]=w.weight1;data.weights[v*4+2]=w.weight2;data.weights[v*4+3]=w.weight3;
                    }
                    File.WriteAllText(folder+"/"+name+"-LOD"+level+".json",JsonUtility.ToJson(data));
                }
            }
            File.WriteAllText(folder+"/scope.txt","Exact current Unity local-space mesh channels and original bone indices. Read-only exports; no bone, animation, LOD0, material or gameplay change.");
            Debug.Log("V122_SOURCE_EXPORT_PASS");EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static Mesh FromGeometry(Geometry data,Mesh source)
    {
        if(data.vertices.Length!=data.uv.Length||data.vertices.Length!=data.normals.Length||data.weights.Length!=data.vertices.Length*4||data.joints.Length!=data.weights.Length)
            throw new InvalidOperationException("Invalid derivative channel lengths");
        var mesh=new Mesh{name=data.name+"_LOD"+data.level+"_V122",indexFormat=UnityEngine.Rendering.IndexFormat.UInt16};
        mesh.vertices=data.vertices;mesh.triangles=data.triangles;mesh.uv=data.uv;mesh.normals=data.normals;
        var bw=new BoneWeight[data.vertices.Length];
        for(int i=0;i<bw.Length;i++)bw[i]=new BoneWeight{boneIndex0=data.joints[i*4],boneIndex1=data.joints[i*4+1],boneIndex2=data.joints[i*4+2],boneIndex3=data.joints[i*4+3],weight0=data.weights[i*4],weight1=data.weights[i*4+1],weight2=data.weights[i*4+2],weight3=data.weights[i*4+3]};
        mesh.boneWeights=bw;mesh.bindposes=source.bindposes;mesh.RecalculateBounds();mesh.RecalculateTangents();return mesh;
    }
    public static void ImportBatch()
    {
        try{
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            string prepared=Evidence+"/Prepared-r01";
            if(Directory.Exists(Root))throw new InvalidOperationException("Never overwrite admitted derivatives");
            Directory.CreateDirectory(Root);AssetDatabase.Refresh();
            foreach(string name in Names){
                string folder=Root+"/"+name;Directory.CreateDirectory(folder);AssetDatabase.Refresh();
                var root=PrefabUtility.LoadPrefabContents(Original(name));
                try{
                    var source=Skin(root,0).sharedMesh;
                    foreach(int level in new[]{1,2}){
                        if(!Skin(root,0).bones.Select(b=>b.name).SequenceEqual(Skin(root,level).bones.Select(b=>b.name)))throw new InvalidOperationException("Original LOD bone indices need an explicit mapping: "+name);
                        var data=JsonUtility.FromJson<Geometry>(File.ReadAllText(prepared+"/"+name+"-LOD"+level+".json"));
                        if(data.sourceHash!=MeshHash(source))throw new InvalidOperationException("Derivative was made for a different LOD0: "+name);
                        var mesh=FromGeometry(data,source);AssetDatabase.CreateAsset(mesh,folder+"/"+name+"_LOD"+level+".asset");
                        Skin(root,level).sharedMesh=mesh;
                    }
                    // Keep original renderer bounds/LOD thresholds/grounding/bones and paths.
                    PrefabUtility.SaveAsPrefabAsset(root,folder+"/"+name+".prefab");
                }finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();File.WriteAllText(Evidence+"/import.txt","Imported 14 lower meshes and 7 candidate prefabs. Original LOD0, rigs, bounds, thresholds, materials and catalogs unchanged. Admission still requires tests/visual review.");
            EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void ActivateBatch()
    {
        try{
            if(!GameSaveService.IsValidationSession||!File.Exists(Evidence+"/Domain/result.txt")||!File.ReadAllText(Evidence+"/Domain/result.txt").StartsWith("PASS"))throw new InvalidOperationException("Candidate domain validation required");
            var set=AssetDatabase.LoadAssetAtPath<MeshyCreatureSet>(MeshyCreaturesBuilder.Root+"/MeshyCreatureSet.asset");
            foreach(var model in set.models)model.prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/"+model.kind+"/"+model.kind+".prefab")??throw new InvalidOperationException("Candidate absent");
            var biomes=AssetDatabase.LoadAssetAtPath<MeshyBiomeSet>(MeshyBiomesBuilder.Root+"/MeshyBiomeSet.asset");
            biomes.Find(MeshyBiomeKind.WolfMount).prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/WolfMount/WolfMount.prefab");
            EditorUtility.SetDirty(set);EditorUtility.SetDirty(biomes);PlayerSettings.bundleVersion=GachaUI.UiVersion;AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/activation.txt","Seven catalog prefab references activated. Original prefabs/FBXs/LODs/materials/animations preserved. No runtime controller or second skeleton.");EditorApplication.Exit(0);
        }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
