using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// Current technical fixtures only, not new production hero art or historical baselines.
public sealed class V1211HeroFixtures : IDisposable
{
    readonly List<UnityEngine.Object> owned=new List<UnityEngine.Object>();
    public readonly ModularCharacterDefinition kit;
    public readonly Material first,second;
    public V1211HeroFixtures()
    {
        kit=Own(UnityEngine.Object.Instantiate(ModularCharacterFactory.Definition));
        kit.bodyVariants=Array.Empty<ModularBodyVariant>();kit.pieceMaterials=Array.Empty<ModularPieceMaterialBinding>();
        kit.defaultMaleBodyVariantId=kit.defaultFemaleBodyVariantId=null;
        kit.armorLightPrefab=kit.armorMediumPrefab=kit.armorHeavyPrefab=null;
        var shader=Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard");
        if(shader==null)throw new InvalidOperationException("Existing native shader missing");
        first=Own(new Material(shader){name="Fixture.Shared.Ivory"});second=Own(new Material(shader){name="Fixture.Shared.Teal"});
        SetColor(first,new Color(.88f,.77f,.52f));SetColor(second,new Color(.02f,.42f,.48f));
    }
    public T Own<T>(T value) where T:UnityEngine.Object {owned.Add(value);return value;}
    static void SetColor(Material material,Color color)
    {if(material.HasProperty("_BaseColor"))material.SetColor("_BaseColor",color);if(material.HasProperty("_Color"))material.SetColor("_Color",color);}
    Mesh TwoSubmeshes(Mesh source)
    {
        var mesh=Own(UnityEngine.Object.Instantiate(source));var triangles=mesh.triangles;
        int split=Math.Max(3,(triangles.Length/6)*3);
        mesh.subMeshCount=2;mesh.SetTriangles(triangles.Take(split).ToArray(),0);mesh.SetTriangles(triangles.Skip(split).ToArray(),1);
        return mesh;
    }
    public GameObject Body(bool female)
    {
        var root=Own(UnityEngine.Object.Instantiate(female?kit.female:kit.male));root.name="Fixture.Body";
        foreach(var animator in root.GetComponentsInChildren<Animator>(true))UnityEngine.Object.DestroyImmediate(animator);
        foreach(var animation in root.GetComponentsInChildren<Animation>(true))UnityEngine.Object.DestroyImmediate(animation);
        var renderers=root.GetComponentsInChildren<Renderer>(true);
        foreach(var renderer in renderers)
        {
            if(renderer is SkinnedMeshRenderer skin&&renderer.name.StartsWith("Body"))
            {skin.sharedMesh=TwoSubmeshes(skin.sharedMesh);renderer.sharedMaterials=new[]{first,second};}
            else renderer.sharedMaterials=Enumerable.Repeat(first,renderer is SkinnedMeshRenderer s?s.sharedMesh.subMeshCount:1).ToArray();
        }
        var group=root.GetComponent<LODGroup>()??root.AddComponent<LODGroup>();
        group.SetLODs(Enumerable.Range(0,3).Select(l=>new LOD(l==0?.24f:l==1?.10f:.025f,renderers.Where(r=>r.name.EndsWith("LOD"+l)).ToArray())).ToArray());
        root.SetActive(false);return root;
    }
    public GameObject Garment(bool female,string prefix="Top0")
    {
        var source=female?kit.female:kit.male;
        var piece=Own(new GameObject("Fixture."+prefix));var copied=new Dictionary<Transform,Transform>{{source.transform,piece.transform}};
        var renderers=new Renderer[3];
        for(int l=0;l<3;l++)
        {
            var original=source.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s=>s.name==prefix+"_LOD"+l);
            var child=new GameObject("Fixture."+prefix+"_LOD"+l);child.transform.SetParent(piece.transform,false);
            var relative=source.transform.worldToLocalMatrix*original.transform.localToWorldMatrix;
            child.transform.localPosition=relative.GetColumn(3);child.transform.localRotation=relative.rotation;child.transform.localScale=relative.lossyScale;
            var skin=child.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=TwoSubmeshes(original.sharedMesh);
            skin.sharedMaterials=new[]{first,second};skin.bones=original.bones.Select(b=>CopyBone(b,copied)).ToArray();
            skin.rootBone=CopyBone(original.rootBone,copied);skin.localBounds=original.localBounds;renderers[l]=skin;
        }
        piece.AddComponent<LODGroup>().SetLODs(new[]{new LOD(.24f,new[]{renderers[0]}),new LOD(.10f,new[]{renderers[1]}),new LOD(.025f,new[]{renderers[2]})});
        piece.SetActive(false);return piece;
    }
    static Transform CopyBone(Transform source,Dictionary<Transform,Transform> copied)
    {
        if(copied.TryGetValue(source,out var existing))return existing;
        var parent=CopyBone(source.parent,copied);var bone=new GameObject(source.name).transform;bone.SetParent(parent,false);
        bone.localPosition=source.localPosition;bone.localRotation=source.localRotation;bone.localScale=source.localScale;copied.Add(source,bone);return bone;
    }
    public ModularPieceMaterialBinding Admit(GameObject prefab,bool female)
    {
        var binding=new ModularPieceMaterialBinding{prefab=prefab,approvedForProduction=true,
            anatomies=female?ModularAnatomies.Female:ModularAnatomies.Male,bodyShapes=ModularBodyShapes.All};
        kit.pieceMaterials=kit.pieceMaterials.Concat(new[]{binding}).ToArray();return binding;
    }
    public ModularCharacterView Actor(CharacterVisualProfile profile)
    {
        var actor=Own(new GameObject("Fixture.Actor"));var view=actor.AddComponent<ModularCharacterView>();
        view.enabled=false;view.Initialize(kit,profile,0);return view;
    }
    public void Dispose()
    {
        for(int i=owned.Count-1;i>=0;i--)if(owned[i]!=null)UnityEngine.Object.DestroyImmediate(owned[i]);
        owned.Clear();
    }
}
