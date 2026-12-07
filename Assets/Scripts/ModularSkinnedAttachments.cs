using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum ModularAttachmentSlot { Face, Top, Bottom, Boots, Armor }

/// <summary>Presentation-only, validated against the main rig's ORIGINAL bind pose, never its current animation.</summary>
public sealed class ModularSkinnedAttachments
{
    sealed class Piece
    {
        public GameObject root,source;
        public SkinnedMeshRenderer[] skins;
        public bool preserveMaterials;
        public string armorSlot;
        public readonly List<Renderer>[] levels={new List<Renderer>(),new List<Renderer>(),new List<Renderer>()};
    }
    readonly Transform model;
    readonly Dictionary<string,Transform> bones;
    readonly Dictionary<string,Matrix4x4> bind=new Dictionary<string,Matrix4x4>();
    readonly HashSet<string> ambiguous=new HashSet<string>();
    readonly Dictionary<ModularAttachmentSlot,Piece> pieces=new Dictionary<ModularAttachmentSlot,Piece>();
    readonly Material material;readonly MaterialPropertyBlock palette;readonly int layer,bodyShape;
    readonly ModularCharacterDefinition materialDefinition;readonly bool female,mounted;readonly HeroRace race;
    public ModularSkinnedAttachments(Transform model,Dictionary<string,Transform> bones,Material material,MaterialPropertyBlock palette,int layer,int bodyShape,
        ModularCharacterDefinition materialDefinition=null,bool female=false,HeroRace race=HeroRace.Human,bool mounted=false)
    {
        this.model=model;this.bones=bones;this.material=material;this.palette=palette;this.layer=layer;this.bodyShape=bodyShape;
        this.materialDefinition=materialDefinition;this.female=female;this.race=race;this.mounted=mounted;
        // Called before any Sample/Apply. Cache once; animation can then move every bone safely.
        var seen=new HashSet<Transform>();
        foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            foreach(var bone in skin.bones)
            {
                if(bone==null||!seen.Add(bone))continue;
                if(bind.ContainsKey(bone.name))ambiguous.Add(bone.name);
                else bind.Add(bone.name,bone.worldToLocalMatrix*model.localToWorldMatrix);
            }
    }
    public GameObject Get(ModularAttachmentSlot slot)=>pieces.TryGetValue(slot,out var piece)?piece.root:null;
    public bool Uses(ModularAttachmentSlot slot,string armorSlot)
    {
        if(slot==ModularAttachmentSlot.Armor)return pieces.TryGetValue(slot,out var armor)&&armor.armorSlot==armorSlot;
        // Preserve fitted lining and bottom/boots already required by armor presentation.
        return pieces.ContainsKey(slot)&&!(slot==ModularAttachmentSlot.Top&&armorSlot!=null)&&
            !((slot==ModularAttachmentSlot.Bottom||slot==ModularAttachmentSlot.Boots)&&(armorSlot=="ArmorMedium"||armorSlot=="ArmorHeavy"));
    }
    public bool TryAttach(ModularAttachmentSlot slot,GameObject prefab,out string reason,string requiredArmorSlot=null)
    {
        reason=null;
        if(!Enum.IsDefined(typeof(ModularAttachmentSlot),slot)){reason="Slot desconhecido.";return false;}
        if(prefab==null){reason="Prefab ausente.";return false;}
        if(slot==ModularAttachmentSlot.Armor&&requiredArmorSlot!="ArmorLight"&&requiredArmorSlot!="ArmorMedium"&&requiredArmorSlot!="ArmorHeavy")
        {reason="Família oficial de armadura ausente.";return false;}
        if(!ModularHeroContractRules.TryMaterials(materialDefinition,prefab,female,bodyShape,race,mounted,out bool preserve,out reason))return false;
        if(pieces.TryGetValue(slot,out var existing)&&existing.source==prefab&&existing.armorSlot==requiredArmorSlot&&existing.preserveMaterials==preserve)return true;
        var source=prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if(source.Length==0){reason="Peça precisa de SkinnedMeshRenderer.";return false;}
        if(prefab.GetComponentsInChildren<MeshRenderer>(true).Length>0||prefab.GetComponentsInChildren<Animator>(true).Length>0)
        {reason="Use somente skins e rig de referência, sem Animator ou renderers rígidos.";return false;}
        var transforms=new Matrix4x4[source.Length];
        for(int i=0;i<source.Length;i++)
        {
            var skin=source[i];var mesh=skin.sharedMesh;var skinBones=skin.bones;
            if(mesh==null||mesh.vertexCount==0||skinBones.Length==0||mesh.bindposes.Length!=skinBones.Length)
            {reason="Mesh, bones e bindposes incompletos: "+skin.name;return false;}
            if(skin.rootBone==null||!bones.ContainsKey(skin.rootBone.name)||ambiguous.Contains(skin.rootBone.name))
            {reason="rootBone incompatível: "+skin.name;return false;}
            var relative=prefab.transform.worldToLocalMatrix*skin.transform.localToWorldMatrix;
            Vector3 scale=relative.lossyScale;
            if(scale.x<=0||scale.y<=0||scale.z<=0||!Same(relative,Matrix4x4.TRS(relative.GetColumn(3),relative.rotation,scale)))
            {reason="Transformação com espelhamento ou shear: "+skin.name;return false;}
            transforms[i]=relative;var poses=mesh.bindposes;var names=new HashSet<string>();
            for(int b=0;b<skinBones.Length;b++)
            {
                var bone=skinBones[b];
                if(bone==null||!names.Add(bone.name)||ambiguous.Contains(bone.name)||!bind.TryGetValue(bone.name,out var targetPose))
                {reason="Osso ausente/ambíguo: "+(bone==null?"null":bone.name);return false;}
                if(!Same(poses[b],targetPose*relative))
                {reason="Bind pose incompatível em "+bone.name+". Transfira pesos no rig/pose de referência corretos.";return false;}
            }
        }
        var piece=new Piece{root=new GameObject("Attached."+slot),source=prefab,skins=new SkinnedMeshRenderer[source.Length],preserveMaterials=preserve,armorSlot=requiredArmorSlot};
        piece.root.SetActive(false);piece.root.layer=layer;piece.root.transform.SetParent(model,false);
        try
        {
            var remap=new Dictionary<Renderer,Renderer>();
            for(int i=0;i<source.Length;i++)
            {
                var original=source[i];var relative=transforms[i];
                var child=new GameObject(original.name);child.layer=layer;child.transform.SetParent(piece.root.transform,false);
                child.transform.localPosition=relative.GetColumn(3);child.transform.localRotation=relative.rotation;child.transform.localScale=relative.lossyScale;
                var skin=child.AddComponent<SkinnedMeshRenderer>();piece.skins[i]=skin;remap.Add(original,skin);
                skin.sharedMesh=original.sharedMesh;
                var mapped=new Transform[original.bones.Length];for(int b=0;b<mapped.Length;b++)mapped[b]=bones[original.bones[b].name];
                skin.bones=mapped;skin.rootBone=bones[original.rootBone.name];skin.localBounds=original.localBounds;
                skin.quality=original.quality;skin.updateWhenOffscreen=true;skin.forceMatrixRecalculationPerRender=true;
                if(preserve){skin.sharedMaterials=original.sharedMaterials;ModularAuthoredPalette.Apply(skin,palette);}
                else{
                    var materials=new Material[Math.Max(1,skin.sharedMesh.subMeshCount)];for(int m=0;m<materials.Length;m++)materials[m]=material;
                    skin.sharedMaterials=materials;ModularAttachmentPalette.ApplyUnrusted(skin,palette);
                }
                skin.shadowCastingMode=ShadowCastingMode.On;
                for(int s=0;s<skin.sharedMesh.blendShapeCount;s++)
                {
                    string name=skin.sharedMesh.GetBlendShapeName(s);
                    skin.SetBlendShapeWeight(s,(bodyShape==1&&name.EndsWith("Slender")||bodyShape==2&&name.EndsWith("Powerful"))?100:0);
                }
            }
            var group=prefab.GetComponentInChildren<LODGroup>(true);
            var lods=group==null?Array.Empty<LOD>():group.GetLODs();
            for(int l=0;l<3;l++)
            {
                if(lods.Length==0)piece.levels[l].AddRange(piece.skins);
                else foreach(var renderer in lods[Math.Min(l,lods.Length-1)].renderers)
                {
                    if(renderer==null||!remap.TryGetValue(renderer,out var mapped))throw new InvalidOperationException("LOD contém renderer fora da peça.");
                    piece.levels[l].Add(mapped);
                }
                if(piece.levels[l].Count==0)throw new InvalidOperationException("LOD vazio.");
            }
        }
        catch(Exception e){Dispose(piece.root);reason=e.Message;return false;}
        if(existing!=null)Dispose(existing.root);pieces[slot]=piece;return true;
    }
    public void Detach(ModularAttachmentSlot slot)
    {if(pieces.TryGetValue(slot,out var piece)){pieces.Remove(slot);Dispose(piece.root);}}
    public void Configure(string armorSlot,List<Renderer>[] levels)
    {
        foreach(var entry in pieces)
        {
            bool visible=Uses(entry.Key,armorSlot);entry.Value.root.SetActive(visible);
            if(visible)for(int l=0;l<3;l++)levels[l].AddRange(entry.Value.levels[l]);
        }
    }
    public void RefreshPalette(){foreach(var piece in pieces.Values)foreach(var skin in piece.skins)if(!piece.preserveMaterials)ModularAttachmentPalette.ApplyUnrusted(skin,palette);else ModularAuthoredPalette.Apply(skin,palette);}
    static bool Same(Matrix4x4 a,Matrix4x4 b)
    {for(int i=0;i<16;i++)if(float.IsNaN(a[i])||float.IsInfinity(a[i])||Mathf.Abs(a[i]-b[i])>.002f)return false;return true;}
    static void Dispose(GameObject root)
    {root.SetActive(false);if(Application.isPlaying)UnityEngine.Object.Destroy(root);else UnityEngine.Object.DestroyImmediate(root);}
}
