using System;
using System.Collections.Generic;
using UnityEngine;

/// Validation at selection time, never a second animation/material/LOD controller.
public static class ModularHeroContractRules
{
    public const float BindTolerance=.002f;
    public static bool Supports(ModularBodyShapes shapes,int bodyShape)
        =>bodyShape>=0&&bodyShape<=2&&((int)shapes&(1<<bodyShape))!=0;

    public static bool TryBody(ModularCharacterDefinition kit,GameObject fallback,CharacterVisualProfile profile,
        HeroRace race,bool mounted,out ModularBodyVariant variant,out string reason)
    {
        variant=null;reason=null;
        string id=profile.bodyVariantId;
        if(string.IsNullOrEmpty(id))id=profile.female?kit.defaultFemaleBodyVariantId:kit.defaultMaleBodyVariantId;
        if(string.IsNullOrEmpty(id))return false; // Legacy path, not a missing-asset error.
        foreach(var candidate in kit.bodyVariants??Array.Empty<ModularBodyVariant>())
            if(candidate!=null&&string.Equals(candidate.id,id,StringComparison.Ordinal))
            {
                if(variant!=null){variant=null;reason="ID de corpo duplicado.";return false;}
                variant=candidate;
            }
        if(variant==null){reason="Corpo solicitado não cadastrado.";return false;}
        if(!variant.approvedForProduction||variant.prefab==null){reason="Corpo ainda não admitido para produção.";variant=null;return false;}
        if(variant.female!=profile.female||variant.race!=race||mounted&&!variant.supportsMounted||!Supports(variant.bodyShapes,profile.bodyShape))
        {reason="Corpo incompatível com anatomia/raça/porte/montaria.";variant=null;return false;}
        if(!ValidateBody(fallback,variant.prefab,profile.bodyShape,variant.preserveAuthoredMaterials,out reason))
        {variant=null;return false;}
        if(!ModularHeroPresetRules.Validate(kit,variant,profile,race,mounted,out reason))
        {variant=null;return false;}
        return true;
    }

    public static bool TryMaterials(ModularCharacterDefinition kit,GameObject prefab,bool female,int bodyShape,
        HeroRace race,bool mounted,out bool preserve,out string reason)
    {
        preserve=false;reason=null;
        ModularPieceMaterialBinding selected=null;
        if(kit==null)return true;
        foreach(var binding in kit.pieceMaterials??Array.Empty<ModularPieceMaterialBinding>())
            if(binding!=null&&binding.prefab==prefab)
            {
                if(selected!=null){reason="Contrato de material duplicado.";return false;}
                selected=binding;
            }
        if(selected==null)return true; // Existing palette contract stays the default.
        if(!selected.approvedForProduction){reason="Peça ainda não admitida para produção.";return false;}
        var anatomy=female?ModularAnatomies.Female:ModularAnatomies.Male;
        if((selected.anatomies&anatomy)==0||selected.race!=race||mounted&&!selected.supportsMounted||!Supports(selected.bodyShapes,bodyShape))
        {reason="Peça incompatível com anatomia/raça/porte/montaria.";return false;}
        if(!Enum.IsDefined(typeof(ModularMaterialMode),selected.mode)){reason="Política de material desconhecida.";return false;}
        preserve=selected.mode==ModularMaterialMode.PreserveAuthored;
        if(preserve&&!ValidateMaterials(prefab,out reason))return false;
        if(selected.requireThreeLods&&!ValidateThreeLods(prefab,out reason))return false;
        return true;
    }

    public static bool ValidateMaterials(GameObject prefab,out string reason)
    {
        reason=null;if(prefab==null){reason="Prefab ausente.";return false;}
        var renderers=prefab.GetComponentsInChildren<Renderer>(true);
        if(renderers.Length==0){reason="Peça sem renderers.";return false;}
        foreach(var renderer in renderers)
        {
            Mesh mesh=renderer is SkinnedMeshRenderer skin?skin.sharedMesh:renderer.GetComponent<MeshFilter>()?.sharedMesh;
            var materials=renderer.sharedMaterials;
            if(mesh==null||materials.Length!=mesh.subMeshCount||materials.Length==0)
            {reason="Materiais/submeshes incompletos: "+renderer.name;return false;}
            foreach(var material in materials)if(material==null||material.shader==null)
            {reason="Material compartilhado ausente: "+renderer.name;return false;}
        }
        return true;
    }

    public static bool ValidateThreeLods(GameObject prefab,out string reason)
    {
        reason=null;if(prefab==null){reason="Prefab ausente.";return false;}
        var groups=prefab.GetComponentsInChildren<LODGroup>(true);
        if(groups.Length!=1){reason="Exigido um único LODGroup de referência.";return false;}
        var lods=groups[0].GetLODs();
        if(lods.Length!=3){reason="Exigidos três LODs reais.";return false;}
        var seenRenderers=new HashSet<Renderer>();var seenMeshes=new HashSet<Mesh>();
        long previous=long.MaxValue;
        for(int l=0;l<3;l++)
        {
            if(lods[l].renderers==null||lods[l].renderers.Length==0){reason="LOD vazio.";return false;}
            long triangles=0;var levelMeshes=new HashSet<Mesh>();
            foreach(var renderer in lods[l].renderers)
            {
                if(renderer==null||!renderer.transform.IsChildOf(prefab.transform)||!seenRenderers.Add(renderer))
                {reason="Renderer LOD ausente/externo/reutilizado.";return false;}
                Mesh mesh=renderer is SkinnedMeshRenderer skin?skin.sharedMesh:renderer.GetComponent<MeshFilter>()?.sharedMesh;
                if(mesh==null||mesh.vertexCount==0||seenMeshes.Contains(mesh)){reason="LOD sem geometria própria.";return false;}
                levelMeshes.Add(mesh);
                for(int s=0;s<mesh.subMeshCount;s++)
                {
                    if(mesh.GetTopology(s)!=MeshTopology.Triangles){reason="LOD com topologia não triangular.";return false;}
                    triangles+=mesh.GetIndexCount(s)/3;
                }
            }
            if(triangles<=0||triangles>=previous){reason="LODs sem redução real de triângulos.";return false;}
            previous=triangles;seenMeshes.UnionWith(levelMeshes);
        }
        foreach(var renderer in prefab.GetComponentsInChildren<Renderer>(true))if(!seenRenderers.Contains(renderer))
        {reason="Renderer fora das listas LOD.";return false;}
        return true;
    }

    public static bool ValidateBody(GameObject reference,GameObject candidate,int bodyShape,bool preserveMaterials,out string reason)
    {
        reason=null;if(reference==null||candidate==null){reason="Corpo de referência/candidato ausente.";return false;}
        foreach(var component in candidate.GetComponentsInChildren<Component>(true))
            if(!(component is Transform)&&!(component is SkinnedMeshRenderer)&&!(component is MeshFilter)&&
                !(component is MeshRenderer)&&!(component is LODGroup))
            {reason="Corpo contém componente não permitido.";return false;}
        var referenceBones=new Dictionary<string,Transform>();
        foreach(var skin in reference.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            foreach(var bone in skin.bones)
            {
                if(bone==null){reason="Referência com osso ausente.";return false;}
                if(referenceBones.TryGetValue(bone.name,out var prior)&&prior!=bone){reason="Referência ambígua.";return false;}
                referenceBones[bone.name]=bone;
            }
        if(referenceBones.Count==0){reason="Referência sem esqueleto.";return false;}
        var bones=new Dictionary<string,Transform>();
        foreach(var node in candidate.GetComponentsInChildren<Transform>(true))if(referenceBones.ContainsKey(node.name))
        {
            if(bones.ContainsKey(node.name)){reason="Osso duplicado no corpo.";return false;}
            bones.Add(node.name,node);
        }
        if(bones.Count!=referenceBones.Count){reason="Corpo não fornece o esqueleto completo do kit.";return false;}
        foreach(var entry in referenceBones)
        {
            var target=bones[entry.Key];
            if(Path(entry.Value,reference.transform)!=Path(target,candidate.transform))
            {reason="Caminho de animação incompatível: "+entry.Key;return false;}
            var a=reference.transform.worldToLocalMatrix*entry.Value.localToWorldMatrix;
            var b=candidate.transform.worldToLocalMatrix*target.localToWorldMatrix;
            if(!Same(a,b)){reason="Repouso incompatível: "+entry.Key;return false;}
        }
        var skins=candidate.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if(skins.Length==0){reason="Corpo sem skins.";return false;}
        if(candidate.GetComponent<LODGroup>()==null){reason="LODGroup do corpo deve estar na raiz.";return false;}
        foreach(var skin in skins)
        {
            var mesh=skin.sharedMesh;var skinBones=skin.bones;
            if(mesh==null||skinBones.Length==0||skinBones.Length!=mesh.bindposes.Length||skin.rootBone==null||
                !bones.TryGetValue(skin.rootBone.name,out var root)||root!=skin.rootBone)
            {reason="Binding do corpo incompleto.";return false;}
            var relative=candidate.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
            var scale=relative.lossyScale;
            if(scale.x<=0||scale.y<=0||scale.z<=0||relative.determinant<=0||
                !Same(relative,Matrix4x4.TRS(relative.GetColumn(3),relative.rotation,scale)))
            {reason="Corpo com espelhamento ou shear.";return false;}
            // Facial identity and rigid hair keep their authored proportions.
            // Body/wardrobe still require real shape support, never a scaled rig.
            if(bodyShape>0&&!skin.name.StartsWith("Face",StringComparison.Ordinal)&&!skin.name.StartsWith("Hair",StringComparison.Ordinal))
            {
                bool shape=false;string suffix=bodyShape==1?"Slender":"Powerful";
                for(int s=0;s<mesh.blendShapeCount;s++)if(mesh.GetBlendShapeName(s).EndsWith(suffix,StringComparison.Ordinal))shape=true;
                if(!shape){reason="Porte declarado sem morph correspondente: "+skin.name;return false;}
            }
            var poses=mesh.bindposes;var names=new HashSet<string>();
            for(int i=0;i<skinBones.Length;i++)
            {
                var bone=skinBones[i];
                if(bone==null||!names.Add(bone.name)||!bones.TryGetValue(bone.name,out var mapped)||bone!=mapped||
                    !Same(poses[i],bone.worldToLocalMatrix*skin.transform.localToWorldMatrix))
                {reason="Bind pose do corpo incompatível: "+skin.name;return false;}
            }
        }
        if(preserveMaterials&&!ValidateMaterials(candidate,out reason))return false;
        if(!ValidateThreeLods(candidate,out reason))return false;
        // ConfigureModules rebuilds lists by these authored suffixes, not the
        // source LODGroup order. Reject bodies that would pass bind then vanish.
        var bodyLods=candidate.GetComponent<LODGroup>().GetLODs();
        for(int l=0;l<3;l++)
        {
            bool body=false;
            foreach(var renderer in bodyLods[l].renderers)
            {
                if(!renderer.name.EndsWith("_LOD"+l,StringComparison.Ordinal))
                {reason="Sufixo do módulo não corresponde ao LOD de origem.";return false;}
                if(renderer.name.StartsWith("Body",StringComparison.Ordinal))body=true;
            }
            if(!body){reason="Corpo sem módulo Body visível no LOD"+l;return false;}
        }
        return true;
    }
    static string Path(Transform node,Transform root)
    {
        string path=node.name;
        while(node.parent!=null&&node.parent!=root){node=node.parent;path=node.name+"/"+path;}
        return path;
    }
    static bool Same(Matrix4x4 a,Matrix4x4 b)
    {
        for(int i=0;i<16;i++)if(float.IsNaN(a[i])||float.IsInfinity(a[i])||float.IsNaN(b[i])||float.IsInfinity(b[i])||Mathf.Abs(a[i]-b[i])>BindTolerance)return false;
        return true;
    }
}
