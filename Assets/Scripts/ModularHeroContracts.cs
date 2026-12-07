using System;
using UnityEngine;

[Flags] public enum ModularBodyShapes { None=0, Balanced=1, Slender=2, Powerful=4, All=7 }
[Flags] public enum ModularAnatomies { None=0, Male=1, Female=2, Both=3 }
public enum ModularMaterialMode { KitPalette=0, PreserveAuthored=1 }

/// Explicit, opt-in production data. Empty catalogs preserve every legacy choice.
[Serializable] public sealed class ModularBodyVariant
{
    public string id;
    public GameObject prefab;
    public bool female;
    public HeroRace race=HeroRace.Human;
    public bool supportsMounted;
    public ModularBodyShapes bodyShapes=ModularBodyShapes.Balanced;
    public bool approvedForProduction;
    public bool preserveAuthoredMaterials=true;
    public ModularAppearancePreset appearance;
    public GameObject armorLightPrefab;
    public bool armorLightIncludesLining;
}

/// A view-local authored set. Never written to heroes, cards, saves or RNG.
[Serializable] public sealed class ModularAppearancePreset
{
    public int hair,faceEven,faceOdd,top,bottom,boots;
    public string hairName,faceEvenName,faceOddName,topName,bottomName,bootsName,armorLightName;
    public CharacterVisualProfile Apply(CharacterVisualProfile p,string bodyId)
    {
        int oldFace=p.face;p.bodyVariantId=bodyId;p.appearancePreset=this;
        p.hair=hair;p.face=(oldFace&1)==0?faceEven:faceOdd;
        p.top=top;p.bottom=bottom;p.boots=boots;return p;
    }
}

/// Materials already assigned to each renderer/submesh are shared, never cloned.
[Serializable] public sealed class ModularPieceMaterialBinding
{
    public GameObject prefab;
    public ModularMaterialMode mode=ModularMaterialMode.PreserveAuthored;
    public ModularAnatomies anatomies=ModularAnatomies.None;
    public HeroRace race=HeroRace.Human;
    public ModularBodyShapes bodyShapes=ModularBodyShapes.Balanced;
    public bool supportsMounted;
    public bool approvedForProduction;
    public bool requireThreeLods=true;
}
