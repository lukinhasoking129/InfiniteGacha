using UnityEngine;

/// Identity channels only, on opt-in materials. No clones, clock or gameplay state.
public static class ModularAuthoredPalette
{
    public static void Apply(Renderer renderer,MaterialPropertyBlock palette)
    {
        bool identity=false;
        foreach(var material in renderer.sharedMaterials)
            if(material!=null&&material.HasProperty("_IdentityKind")&&material.GetFloat("_IdentityKind")>0)identity=true;
        if(!identity)return;
        var current=new MaterialPropertyBlock();renderer.GetPropertyBlock(current);
        Color Linear(Color c)=>QualitySettings.activeColorSpace==ColorSpace.Linear?c.linear:c;
        current.SetColor("_Skin",Linear(palette.GetColor("_Skin")));
        current.SetColor("_Hair",Linear(palette.GetColor("_Hair")));
        current.SetColor("_Eyes",Linear(palette.GetColor("_Eyes")));renderer.SetPropertyBlock(current);
    }
    public static void CoverForearms(Renderer renderer,bool covered)
    {
        var material=renderer.sharedMaterial;
        if(material==null||!material.HasProperty("_UsesForearmMask")||material.GetFloat("_UsesForearmMask")<.5f)return;
        var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);block.SetFloat("_CoveredForearms",covered?1:0);renderer.SetPropertyBlock(block);
    }
}
