using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class MeshyBiomesBuilder
{
    public const string Root="Assets/Resources/BiomesMeshyV107";
    public static void RunBatch()
    {try{Build();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
    public static void SyncVersionBatch()
    {
        try
        {
            if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
            PlayerSettings.bundleVersion=GachaUI.UiVersion;AssetDatabase.SaveAssets();
            Debug.Log("V107_VERSION_SYNC "+PlayerSettings.bundleVersion);EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void Build()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated validation required");
        string target=Root+"/MeshyBiomeSet.asset";
        if(File.Exists(target))throw new InvalidOperationException("Never overwrite an admitted native set");
        var shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)throw new InvalidOperationException("Missing project URP/Lit");
        var set=ScriptableObject.CreateInstance<MeshyBiomeSet>();set.models=new MeshyBiomeSet.Model[8];
        var report=new StringBuilder("V107 native PBR, three LODs, zero colliders. Wolf reference pose only; gait provisional.\n");
        foreach(MeshyBiomeKind kind in Enum.GetValues(typeof(MeshyBiomeKind)))
        {
            string name=kind.ToString(),folder=Root+"/"+name;
            if(File.Exists(folder+"/Surface.mat")||File.Exists(folder+"/"+name+".prefab"))throw new InvalidOperationException("Partial import requires explicit repair, not overwrite "+name);
            AssetDatabase.ImportAsset(folder+"/"+name+".fbx",ImportAssetOptions.ForceUpdate);
            foreach(string map in new[]{"BaseColor","Normal","MetallicSmoothness"})AssetDatabase.ImportAsset(folder+"/"+map+".png",ImportAssetOptions.ForceUpdate);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(folder+"/"+name+".fbx");if(source==null)throw new InvalidOperationException("Missing native derivative "+name);
            var root=new GameObject("Meshy"+name);
            try
            {
                var visual=UnityEngine.Object.Instantiate(source,root.transform,false);visual.name=name+"_Model";
                foreach(var lod in visual.GetComponentsInChildren<LODGroup>(true))UnityEngine.Object.DestroyImmediate(lod);
                foreach(var animator in visual.GetComponentsInChildren<Animator>(true))UnityEngine.Object.DestroyImmediate(animator);
                var renderers=visual.GetComponentsInChildren<Renderer>(true);
                if(renderers.Length!=3)throw new InvalidOperationException("Expected three native LODs "+name);
                var material=new Material(shader){name=name+"_PBR"};
                material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/BaseColor.png"));
                material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/Normal.png"));
                material.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"/MetallicSmoothness.png"));
                material.EnableKeyword("_NORMALMAP");material.EnableKeyword("_METALLICSPECGLOSSMAP");
                material.SetFloat("_Smoothness",.65f);material.SetColor("_BaseColor",Color.white);
                AssetDatabase.CreateAsset(material,folder+"/Surface.mat");
                var levels=new LOD[3];
                for(int n=0;n<3;n++)
                {
                    int index=n;var renderer=renderers.Single(r=>r.name.EndsWith("_LOD"+index,StringComparison.Ordinal));
                    if(kind==MeshyBiomeKind.WolfMount)
                    {
                        var skin=renderer as SkinnedMeshRenderer;
                        if(skin==null||skin.bones.Length!=51||skin.sharedMesh.bindposes.Length!=51)throw new InvalidOperationException("Wolf skin joint mismatch");
                        skin.updateWhenOffscreen=false;skin.quality=SkinQuality.Bone4;
                    }
                    renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.On;renderer.receiveShadows=true;
                    levels[n]=new LOD(n==0?.25f:n==1?.075f:.004f,new[]{renderer});
                }
                var reference=renderers.Single(r=>r.name.EndsWith("_LOD0",StringComparison.Ordinal));
                var bounds=Geometry(reference);visual.transform.localPosition+=Vector3.up*-bounds.min.y;
                bounds=Geometry(reference);
                var group=root.AddComponent<LODGroup>();group.fadeMode=LODFadeMode.None;group.SetLODs(levels);group.RecalculateBounds();
                var prefab=PrefabUtility.SaveAsPrefabAsset(root,folder+"/"+name+".prefab");
                set.models[(int)kind]=new MeshyBiomeSet.Model{kind=kind,prefab=prefab,surface=material,geometryBounds=bounds,
                    sourceBoneCount=kind==MeshyBiomeKind.WolfMount?51:0,
                    gaitBones=kind==MeshyBiomeKind.WolfMount?new[]{"Bone_038","Bone_044","Bone_014","Bone_019"}:Array.Empty<string>()};
                report.AppendLine(name+"; bounds="+bounds+"; triangles="+string.Join(",",renderers.Select(r=>Mesh(r).triangles.Length/3)));
            }
            finally{UnityEngine.Object.DestroyImmediate(root);}
        }
        AssetDatabase.CreateAsset(set,target);AssetDatabase.SaveAssets();
        Directory.CreateDirectory("Docs/0.107.0/Native");File.WriteAllText("Docs/0.107.0/Native/import-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".txt",report.ToString());
    }
    public static Mesh Mesh(Renderer renderer)=>renderer is SkinnedMeshRenderer skin?skin.sharedMesh:renderer.GetComponent<MeshFilter>().sharedMesh;
    static Bounds Geometry(Renderer renderer)
    {
        Mesh baked=null;var mesh=Mesh(renderer);
        if(renderer is SkinnedMeshRenderer skin){baked=new Mesh();skin.BakeMesh(baked);mesh=baked;}
        try
        {
            var vertices=mesh.vertices;if(vertices.Length==0)throw new InvalidOperationException("Empty geometry");
            var bounds=new Bounds(renderer.transform.TransformPoint(vertices[0]),Vector3.zero);
            foreach(var vertex in vertices)bounds.Encapsulate(renderer.transform.TransformPoint(vertex));return bounds;
        }
        finally{if(baked!=null)UnityEngine.Object.DestroyImmediate(baked);}
    }
}
