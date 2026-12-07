using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class MeshyCreaturesBuilder
{
    public const string Root="Assets/Resources/CreaturesMeshyV106";
    public static readonly string[] Names={"Goblin","Werewolf","Mantis","Beetle","Ogre","Horse"};
    public static readonly int[] Bones={45,45,42,53,69,55};
    static readonly int[][] Gaits={new[]{9,14,20,25},new[]{10,15,22,27},new[]{12,17,22,27},new[]{9,14,19,24,29,37},new[]{10,15,22,27},new[]{16,22,26,24}};
    public static void RunBatch()
    {
        try{Build();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void Build()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        string target=Root+"/MeshyCreatureSet.asset";
        if(File.Exists(target))throw new InvalidOperationException("Never overwrite an admitted native set");
        var shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)throw new InvalidOperationException("Missing project URP/Lit");
        var set=ScriptableObject.CreateInstance<MeshyCreatureSet>();set.models=new MeshyCreatureSet.Model[6];
        var report=new StringBuilder("Native generic rig/PBR; original clips absent; provisional gait via existing presentation clock.\n");
        for(int i=0;i<Names.Length;i++)
        {
            string name=Names[i],folder=Root+"/"+name;
            AssetDatabase.ImportAsset(folder+"/"+name+".fbx",ImportAssetOptions.ForceUpdate);
            foreach(string map in new[]{"BaseColor","Normal","MetallicSmoothness"})AssetDatabase.ImportAsset(folder+"/"+map+".png",ImportAssetOptions.ForceUpdate);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(folder+"/"+name+".fbx");
            if(source==null)throw new InvalidOperationException("Missing canonical derivative "+name);
            var root=new GameObject("Meshy"+name);
            try
            {
                var visual=UnityEngine.Object.Instantiate(source,root.transform,false);visual.name=name+"_Model";
                foreach(var importedLod in visual.GetComponentsInChildren<LODGroup>(true))UnityEngine.Object.DestroyImmediate(importedLod);
                visual.transform.localRotation=i==3?Quaternion.Euler(90,180,0):Quaternion.identity;
                var animator=visual.GetComponent<Animator>();if(animator!=null)UnityEngine.Object.DestroyImmediate(animator);
                var material=new Material(shader){name=name+"_PBR"};
                material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/BaseColor.png"));
                material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/Normal.png"));
                material.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/MetallicSmoothness.png"));
                material.EnableKeyword("_NORMALMAP");material.EnableKeyword("_METALLICSPECGLOSSMAP");
                material.SetFloat("_Smoothness",.65f);material.SetColor("_BaseColor",Color.white);
                AssetDatabase.CreateAsset(material,folder+"/Surface.mat");
                var renderers=visual.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                if(renderers.Length!=3)throw new InvalidOperationException("Expected three skinned LODs "+name);
                var levels=new LOD[3];
                for(int lod=0;lod<3;lod++)
                {
                    int index=lod;var r=renderers.Single(x=>x.name.EndsWith("_LOD"+index,StringComparison.Ordinal));
                    if(r.sharedMesh==null||r.bones.Length!=Bones[i]||r.sharedMesh.bindposes.Length!=r.bones.Length)
                        throw new InvalidOperationException("Native bindposes/joints differ "+name+" "+lod);
                    r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.On;r.receiveShadows=true;
                    r.updateWhenOffscreen=false;r.quality=SkinQuality.Bone4;
                    levels[lod]=new LOD(lod==0?.25f:lod==1?.075f:.004f,new Renderer[]{r});
                }
                visual.transform.localPosition+=Vector3.up*-BakedMinimumY(renderers);
                var group=root.AddComponent<LODGroup>();group.fadeMode=LODFadeMode.None;group.SetLODs(levels);group.RecalculateBounds();
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,folder+"/"+name+".prefab");
                set.models[i]=new MeshyCreatureSet.Model{kind=(MeshyCreatureKind)i,prefab=prefab,surface=material,sourceBoneCount=Bones[i],
                    gaitBones=Gaits[i].Select(n=>"Bone_"+n.ToString("000")).ToArray()};
                AssignGrip(set.models[i],renderers.Single(r=>r.name.EndsWith("_LOD0",StringComparison.Ordinal)));
                report.AppendLine(name+": renderers="+renderers.Length+"; bones="+Bones[i]+"; triangles="+
                    string.Join(",",renderers.Select(r=>r.sharedMesh.triangles.Length/3)));
            }
            finally{UnityEngine.Object.DestroyImmediate(root);}
        }
        AssetDatabase.CreateAsset(set,target);PlayerSettings.bundleVersion=GachaUI.UiVersion;AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.106.0");File.WriteAllText("Docs/0.106.0/native-import.txt",report.ToString());
    }
    static float BakedMinimumY(SkinnedMeshRenderer[] renderers)
    {
        float minimum=float.PositiveInfinity;
        foreach(var renderer in renderers)
        {
            var mesh=new Mesh();
            try{renderer.BakeMesh(mesh);foreach(var vertex in mesh.vertices)minimum=Mathf.Min(minimum,renderer.transform.TransformPoint(vertex).y);}
            finally{UnityEngine.Object.DestroyImmediate(mesh);}
        }
        if(float.IsInfinity(minimum)||float.IsNaN(minimum))throw new InvalidOperationException("Invalid baked grounding");
        return minimum;
    }
    static void AssignGrip(MeshyCreatureSet.Model model,SkinnedMeshRenderer renderer)
    {
        if(model.kind!=MeshyCreatureKind.Goblin&&model.kind!=MeshyCreatureKind.Ogre)return;
        model.rightGripBone=model.kind==MeshyCreatureKind.Goblin?"Bone_017":"Bone_024";
        int bone=Array.FindIndex(renderer.bones,t=>t.name==model.rightGripBone);
        if(bone<0)throw new InvalidOperationException("Missing source palm");
        var baked=new Mesh();
        try
        {
            renderer.BakeMesh(baked);var vertices=baked.vertices;var weights=renderer.sharedMesh.boneWeights;
            Vector3 point=Vector3.zero;float total=0;
            var hand=renderer.bones[bone];var handBones=renderer.bones.Select(t=>t==hand||t.IsChildOf(hand)).ToArray();
            // A wrist may have no direct weights. Include its actual palm/finger
            // subtree, not a weighted forearm ancestor that displaces the grip.
            for(int i=0;i<weights.Length;i++)
            {
                var w=weights[i];float influence=(handBones[w.boneIndex0]?w.weight0:0)+(handBones[w.boneIndex1]?w.weight1:0)+
                    (handBones[w.boneIndex2]?w.weight2:0)+(handBones[w.boneIndex3]?w.weight3:0);
                if(influence<.2f)continue;point+=renderer.transform.TransformPoint(vertices[i])*influence;total+=influence;
            }
            if(total<.01f)throw new InvalidOperationException("Source palm/fingers have no weighted surface");
            model.rightGripOffset=renderer.bones[bone].InverseTransformPoint(point/total);
        }
        finally{UnityEngine.Object.DestroyImmediate(baked);}
    }
    public static void RepairLodBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            var set=AssetDatabase.LoadAssetAtPath<MeshyCreatureSet>(Root+"/MeshyCreatureSet.asset");
            if(set==null)throw new InvalidOperationException("No owned V106 set to repair");
            foreach(var model in set.models)
            {
                string path=AssetDatabase.GetAssetPath(model.prefab);
                if(!path.StartsWith(Root+"/",StringComparison.Ordinal))throw new InvalidOperationException("Not an owned V106 prefab");
                var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    foreach(var group in root.GetComponentsInChildren<LODGroup>(true))if(group.gameObject!=root)UnityEngine.Object.DestroyImmediate(group);
                    var visual=root.transform.GetChild(0);visual.localRotation=model.kind==MeshyCreatureKind.Beetle?Quaternion.Euler(90,180,0):Quaternion.identity;
                    visual.localPosition=Vector3.zero;var renderers=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                    visual.localPosition+=Vector3.up*-BakedMinimumY(renderers);
                    model.gaitBones=Gaits[(int)model.kind].Select(n=>"Bone_"+n.ToString("000")).ToArray();
                    AssignGrip(model,renderers.Single(r=>r.name.EndsWith("_LOD0",StringComparison.Ordinal)));
                    if(root.GetComponentsInChildren<LODGroup>(true).Length!=1)throw new InvalidOperationException("LOD owner count");
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            EditorUtility.SetDirty(set);AssetDatabase.SaveAssets();File.WriteAllText("Docs/0.106.0/lod-repair-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".txt","Single LOD owner, actual forward/ground plane and gait roots per six V106 prefabs; prior assets untouched.");EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
