using UnityEngine;

/// <summary>The shared palette retains weapon rust between equipment refreshes; body pieces must not inherit it.</summary>
public static class ModularAttachmentPalette
{
    public static void ApplyUnrusted(Renderer renderer,MaterialPropertyBlock palette)
    {
        float rust=palette.GetFloat("_Rust");
        try{palette.SetFloat("_Rust",0);renderer.SetPropertyBlock(palette);}
        finally{palette.SetFloat("_Rust",rust);}
    }
}
