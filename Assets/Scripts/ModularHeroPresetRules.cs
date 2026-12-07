using System;
using UnityEngine;

/// Atomic set admission: a broken catalog must fall back to the complete old kit.
public static class ModularHeroPresetRules
{
    public static bool Validate(ModularCharacterDefinition kit,ModularBodyVariant body,CharacterVisualProfile profile,HeroRace race,bool mounted,out string reason)
    {
        reason=null;var p=body.appearance;if(p==null)return true;
        GameObject Resolve(GameObject[] catalog,int index)=>catalog!=null&&index>=0&&index<catalog.Length?catalog[index]:null;
        var hair=Resolve(kit.hairPrefabs,p.hair);
        var pieces=new[]{hair,Resolve(kit.facePrefabs,p.faceEven),Resolve(kit.facePrefabs,p.faceOdd),Resolve(kit.topPrefabs,p.top),Resolve(kit.bottomPrefabs,p.bottom),Resolve(kit.bootsPrefabs,p.boots),body.armorLightPrefab};
        if(hair==null||!ModularSocketPiece.IsRigid(hair)){reason="Conjunto sem cabelo rígido válido.";return false;}
        foreach(var piece in pieces){
            if(piece==null){reason="Conjunto fornecido incompleto; preservado kit anterior.";return false;}
            bool registered=false;
            foreach(var binding in kit.pieceMaterials??Array.Empty<ModularPieceMaterialBinding>())if(binding!=null&&binding.prefab==piece)registered=true;
            if(!registered){reason="Conjunto sem política explícita de material.";return false;}
            if(!ModularHeroContractRules.TryMaterials(kit,piece,profile.female,profile.bodyShape,race,mounted,out _,out reason))return false;
        }
        return true;
    }
}
