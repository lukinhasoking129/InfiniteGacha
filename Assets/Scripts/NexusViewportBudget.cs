using UnityEngine;

/// Presentation-only resolution policy. Pixel and edge caps include ultrawide/tablet viewports.
public static class NexusViewportBudget
{
    public static Vector2Int Size(Vector2 viewport, GameQualityTier quality, bool mobile, int maximumTextureSize = 8192)
    {
        float width = Mathf.Max(1, viewport.x), height = Mathf.Max(1, viewport.y);
        int tier = Mathf.Clamp((int)quality, 0, 2);
        int edge = mobile ? tier == 0 ? 960 : tier == 1 ? 1280 : 1600 : tier == 0 ? 1280 : tier == 1 ? 1920 : 2560;
        int pixels = mobile ? tier == 0 ? 518400 : tier == 1 ? 921600 : 1440000 : tier == 0 ? 921600 : tier == 1 ? 2073600 : 3686400;
        float scale = Mathf.Min(Mathf.Min(1, edge / Mathf.Max(width, height)),
            Mathf.Min(Mathf.Sqrt(pixels / (width * height)), Mathf.Max(16, maximumTextureSize) / Mathf.Max(width, height)));
        return new Vector2Int(Mathf.Max(1, Mathf.RoundToInt(width * scale)), Mathf.Max(1, Mathf.RoundToInt(height * scale)));
    }
}
