using UnityEngine;

/// <summary>One bounded render target per world/explicit preview. No campaign state.</summary>
public static class WorldRenderTarget
{
    public static bool BaselineComparison;
    public static int Samples => GameQualityProfile.Current == GameQualityTier.High ? 4 : GameQualityProfile.Current == GameQualityTier.Medium ? 2 : 1;
    public static bool Hdr => GameRenderPipeline.IsUrp && GameQualityProfile.Current != GameQualityTier.Low && !BaselineComparison;
    static RenderTextureDescriptor Descriptor(int width, int height)
    {
        var format = Hdr && SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf) ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
        var descriptor = new RenderTextureDescriptor(width,height,format,24) { msaaSamples = BaselineComparison ? 1 : Samples,
            useMipMap = false, autoGenerateMips = false };
        descriptor.msaaSamples = Mathf.Max(1,SystemInfo.GetRenderTextureSupportedMSAASampleCount(descriptor));
        return descriptor;
    }
    public static RenderTexture Create(int width, int height, string name, bool transparent = false)
    {
        var target = new RenderTexture(Descriptor(width,height)) { name = name, filterMode = FilterMode.Bilinear };
        target.Create(); return target;
    }
    public static bool Matches(RenderTexture target, Vector2Int size) => target != null && target.width == size.x && target.height == size.y &&
        target.antiAliasing == Descriptor(size.x,size.y).msaaSamples && (target.format == RenderTextureFormat.ARGBHalf) ==
        (Hdr && SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf));
}
