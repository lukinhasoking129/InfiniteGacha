using UnityEngine;

/// <summary>
/// Lightweight final-color pass for the two runtime 3D worlds.  It keeps the
/// project on the Built-in Render Pipeline while giving the procedural art a
/// cohesive anime finish: cleaner contrast, restrained saturation, colored
/// shadows and a soft cinematic vignette.
/// </summary>
[RequireComponent(typeof(Camera))]
public sealed class AnimePostProcess : MonoBehaviour
{
    Material material;
    Color shadowTint = new Color(0.12f, 0.16f, 0.30f, 1f);
    Color highlightTint = new Color(0.95f, 0.90f, 1f, 1f);
    float saturation = 1.12f;
    float contrast = 1.08f;
    float vignette = 0.18f;

    public void Configure(Color accent, bool nexus)
    {
        shadowTint = Color.Lerp(new Color(0.09f, 0.12f, 0.24f, 1f), accent, nexus ? 0.16f : 0.09f);
        highlightTint = Color.Lerp(Color.white, accent, nexus ? 0.10f : 0.06f);
        saturation = nexus ? 1.10f : 1.16f;
        contrast = nexus ? 1.08f : 1.11f;
        vignette = nexus ? 0.15f : 0.20f;
        ApplyProperties();
    }

    void EnsureMaterial()
    {
        if (material != null) return;
        Shader shader = Resources.Load<Shader>("AnimePost");
        if (shader == null) shader = Shader.Find("Hidden/InfiniteGacha/AnimePost");
        if (shader == null || !shader.isSupported) return;
        material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        ApplyProperties();
    }

    void ApplyProperties()
    {
        if (material == null) return;
        material.SetColor("_ShadowTint", shadowTint);
        material.SetColor("_HighlightTint", highlightTint);
        material.SetFloat("_Saturation", saturation);
        material.SetFloat("_Contrast", contrast);
        material.SetFloat("_Vignette", vignette);
    }

    void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (GameRenderPipeline.IsUrp) { Graphics.Blit(source, destination); return; }
        EnsureMaterial();
        if (material == null) Graphics.Blit(source, destination);
        else Graphics.Blit(source, destination, material);
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
    }
}
