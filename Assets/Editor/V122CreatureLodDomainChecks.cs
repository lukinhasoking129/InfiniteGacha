using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static class V122CreatureLodDomainChecks
{
    static int checks;
    static readonly BindingFlags Private=BindingFlags.Static|BindingFlags.NonPublic;
    static void Check(bool ok,string reason){checks++;if(!ok)throw new InvalidOperationException(reason);}
    public sealed class Topology
    {
        public int components,boundary,nonManifold,zeroArea;
        public override string ToString()=>components+","+boundary+","+nonManifold+","+zeroArea;
    }
    public static Topology Measure(Mesh mesh,float tolerance)
    {
        var positions=mesh.vertices;var triangles=mesh.triangles;
        var points=new Dictionary<Vector3Int,int>();var ids=new int[positions.Length];
        for(int i=0;i<positions.Length;i++){
            var p=positions[i];var key=new Vector3Int(Mathf.RoundToInt(p.x/tolerance),Mathf.RoundToInt(p.y/tolerance),Mathf.RoundToInt(p.z/tolerance));
            if(!points.TryGetValue(key,out int index)){index=points.Count;points.Add(key,index);}ids[i]=index;
        }
        var parents=Enumerable.Range(0,points.Count).ToArray();var used=new HashSet<int>();var edges=new Dictionary<long,int>();
        int Find(int n){while(parents[n]!=n){parents[n]=parents[parents[n]];n=parents[n];}return n;}
        void Edge(int a,int b){if(a==b)return;int lo=Math.Min(a,b),hi=Math.Max(a,b);long key=((long)lo<<32)|(uint)hi;edges.TryGetValue(key,out int count);edges[key]=count+1;parents[Find(a)]=Find(b);}
        var result=new Topology();
        for(int i=0;i<triangles.Length;i+=3){
            int a=triangles[i],b=triangles[i+1],c=triangles[i+2];
            if(Vector3.Cross(positions[b]-positions[a],positions[c]-positions[a]).sqrMagnitude<tolerance*tolerance*tolerance*tolerance*1e-6f)result.zeroArea++;
            a=ids[a];b=ids[b];c=ids[c];used.Add(a);used.Add(b);used.Add(c);Edge(a,b);Edge(b,c);Edge(c,a);
        }
        result.components=used.Select(Find).Distinct().Count();result.boundary=edges.Count(e=>e.Value==1);result.nonManifold=edges.Count(e=>e.Value>2);return result;
    }
    public static void RunBatch()
    {
        string folder=V122CreatureLodBuilder.Evidence+"/Domain";Directory.CreateDirectory(folder);checks=0;
        try{
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Validation session required");
            var rows=new List<string>{"Name,LOD,OldTriangles,NewTriangles,OldComponents,OldBoundary,OldNonManifold,OldDegenerate,NewComponents,NewBoundary,NewNonManifold,NewDegenerate"};
            using(GameSaveService.OpenIsolatedValidationStore()){
                string untouched=JsonUtility.ToJson(GameSaveService.Current);float timeScale=Time.timeScale;
                foreach(string name in V122CreatureLodBuilder.Names){
                    var original=AssetDatabase.LoadAssetAtPath<GameObject>(V122CreatureLodBuilder.Original(name));
                    var candidate=AssetDatabase.LoadAssetAtPath<GameObject>(V122CreatureLodBuilder.Root+"/"+name+"/"+name+".prefab");
                    Check(original!=null&&candidate!=null,"Missing original/candidate "+name);
                    var oldLod0=V122CreatureLodBuilder.Skin(original,0);var newLod0=V122CreatureLodBuilder.Skin(candidate,0);
                    Check(oldLod0.sharedMesh==newLod0.sharedMesh,"LOD0 replaced "+name);
                    Check(V122CreatureLodBuilder.MeshHash(oldLod0.sharedMesh)==V122CreatureLodBuilder.MeshHash(newLod0.sharedMesh),"LOD0 channel drift");
                    Check(candidate.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==3,"Renderer count");
                    Check(candidate.GetComponentsInChildren<Animator>(true).Length==0&&candidate.GetComponentsInChildren<Collider>(true).Length==0&&candidate.GetComponentsInChildren<Camera>(true).Length==0,"Controller/physics/camera added");
                    var oldNodes=original.GetComponentsInChildren<Transform>(true);var newNodes=candidate.GetComponentsInChildren<Transform>(true);
                    Check(oldNodes.Length==newNodes.Length,"Hierarchy count changed");
                    for(int i=0;i<oldNodes.Length;i++)Check(oldNodes[i].name==newNodes[i].name&&(oldNodes[i].localPosition-newNodes[i].localPosition).sqrMagnitude<1e-12f&&Quaternion.Angle(oldNodes[i].localRotation,newNodes[i].localRotation)<.001f&&(oldNodes[i].localScale-newNodes[i].localScale).sqrMagnitude<1e-12f,"Rig/rest transform changed: "+name+"/"+oldNodes[i].name);
                    var oldGroup=original.GetComponentsInChildren<LODGroup>(true);var newGroup=candidate.GetComponentsInChildren<LODGroup>(true);
                    Check(oldGroup.Length==1&&newGroup.Length==1&&newGroup[0].lodCount==3,"LOD owner changed");
                    float epsilon=oldLod0.sharedMesh.bounds.size.magnitude*1e-6f;var sourceTopology=Measure(oldLod0.sharedMesh,epsilon);int previous=int.MaxValue,total=0;
                    for(int level=0;level<3;level++){
                        var oldSkin=V122CreatureLodBuilder.Skin(original,level);var skin=V122CreatureLodBuilder.Skin(candidate,level);var mesh=skin.sharedMesh;
                        Check(oldSkin.localBounds.Equals(skin.localBounds),"Culling bounds changed");
                        Check(oldSkin.sharedMaterial==skin.sharedMaterial,"Material replaced");
                        Check(oldGroup[0].GetLODs()[level].screenRelativeTransitionHeight==newGroup[0].GetLODs()[level].screenRelativeTransitionHeight,"Threshold changed");
                        Check(mesh.bindposes.SequenceEqual(oldLod0.sharedMesh.bindposes),"Bindposes changed");
                        Check(skin.bones.Length==oldSkin.bones.Length&&skin.bones.Select(b=>b.name).SequenceEqual(oldSkin.bones.Select(b=>b.name)),"Bone order changed");
                        int tris=mesh.triangles.Length/3;Check(tris>0&&tris<previous,"LOD fails to reduce");previous=tris;total+=tris;
                        Check(mesh.vertices.Length==mesh.uv.Length&&mesh.normals.Length==mesh.vertexCount&&mesh.tangents.Length==mesh.vertexCount,"Vertex channels absent");
                        Check(mesh.vertices.All(v=>Finite(v.x)&&Finite(v.y)&&Finite(v.z))&&mesh.uv.All(v=>Finite(v.x)&&Finite(v.y))&&mesh.normals.All(v=>Finite(v.x)&&Finite(v.y)&&Finite(v.z)&&v.sqrMagnitude>.5f)&&mesh.tangents.All(v=>Finite(v.x)&&Finite(v.y)&&Finite(v.z)&&Finite(v.w)),"Invalid vertex channels");
                        foreach(var w in mesh.boneWeights){Check(Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)<1e-5f,"Unnormalized weight");Check(w.weight0>=0&&w.weight1>=0&&w.weight2>=0&&w.weight3>=0&&w.boneIndex0>=0&&w.boneIndex0<skin.bones.Length&&w.boneIndex1>=0&&w.boneIndex1<skin.bones.Length&&w.boneIndex2>=0&&w.boneIndex2<skin.bones.Length&&w.boneIndex3>=0&&w.boneIndex3<skin.bones.Length,"Invalid skin index/weight");}
                        var topology=Measure(mesh,epsilon);var oldTopology=Measure(oldSkin.sharedMesh,epsilon);
                        Check(topology.components<=sourceTopology.components&&topology.boundary<=sourceTopology.boundary&&topology.nonManifold==0&&topology.zeroArea==0,"New holes/components: "+name+" LOD"+level+" "+topology);
                        rows.Add(name+","+level+","+(oldSkin.sharedMesh.triangles.Length/3)+","+tris+","+oldTopology+","+topology);
                    }
                    Check(total<=8000,"Existing package budget exceeded");
                }
                Check(untouched==JsonUtility.ToJson(GameSaveService.Current)&&Time.timeScale==timeScale,"Asset checks mutate state");
                int core=(int)typeof(GachaDomainChecks).GetMethod("RunAll",Private).Invoke(null,null);Check(core>=505,"Core checks missing");
                File.WriteAllText(folder+"/core.txt","PASS existing core assertions="+core);
            }
            SaveCheck(folder);
            File.WriteAllLines(folder+"/topology.csv",rows);
            File.WriteAllText(folder+"/result.txt","PASS "+checks+" current assertions; unchanged LOD0/rig/bindposes/materials/thresholds, connected lower meshes/weights/UVs and core. Not visual/device/full historical suite approval.");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText(folder+"/result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
    [Serializable] sealed class Entry{public string Path,SHA256;}
    [Serializable] sealed class Inventory{public Entry[] items;}
    static void SaveCheck(string folder)
    {
        var inventory=JsonUtility.FromJson<Inventory>("{\"items\":"+File.ReadAllText(V122CreatureLodBuilder.Evidence+"/Preservation/before.json")+"}");
        var entry=inventory.items.Single(e=>System.IO.Path.GetFileName(e.Path)=="infinite_gacha_save.json");
        string Hash(){using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(entry.Path))).Replace("-","");}
        Check(Hash()==entry.SHA256,"Current pre-edit save changed");var old=new GameSaveDiskStore(System.IO.Path.GetDirectoryName(entry.Path)).Read(entry.Path);Check(old!=null,"Original save unreadable");
        var progress=typeof(V1211HeroSaveChecks).GetNestedType("Progress",BindingFlags.NonPublic);
        string Snapshot(GameSaveData s)=>JsonUtility.ToJson(Activator.CreateInstance(progress,new object[]{s}));
        string before=Snapshot(old);int version=old.saveVersion;
        using(GameSaveService.OpenIsolatedValidationStore()){
            new GameSaveDiskStore(System.IO.Path.GetDirectoryName(GameSaveService.SavePath)).Write(old);GameSaveService.Reload();
            Check(version==GameSaveService.Current.saveVersion&&before==Snapshot(GameSaveService.Current),"Save format/progress/RNG changed");
            typeof(V1211HeroSaveChecks).GetMethod("ReviewArchive",Private).Invoke(null,new object[]{GameSaveService.Current,folder});
            Check(before==Snapshot(GameSaveService.Current),"Playback changed campaign");
        }
        Check(Hash()==entry.SHA256,"Original save written");File.WriteAllText(folder+"/save.txt","PASS pre-edit persisted campaign loaded in isolated store; format="+version+", heroes="+old.heroes.Count+", replays="+old.missionReplays.Count+". Exact progress/economy/RNG/equipment/Tower/teams preserved. Original read only; no historical expectation generated.");
    }
}
