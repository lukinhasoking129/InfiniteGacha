using UnityEngine;

public sealed partial class NexusWorldView
{
    float nextViewportCheck;
    public Vector2Int ViewportResolution => renderTexture == null ? Vector2Int.zero : new Vector2Int(renderTexture.width, renderTexture.height);
    public int ViewportReallocations { get; private set; }
#if UNITY_EDITOR
    public void RenderHudValidationFrame() { RefreshViewport(); worldCamera.Render(); UpdateScreenLabels(); }
#endif
    public void RefreshViewport()
    {
        if (target == null || worldCamera == null) return;
        var canvas = target.canvas;
        Vector2 viewport = target.rectTransform.rect.size * (canvas == null ? 1 : canvas.rootCanvas.scaleFactor);
        var size = NexusViewportBudget.Size(viewport, GameQualityProfile.Current, Application.isMobilePlatform, SystemInfo.maxTextureSize);
        // No churn while a Canvas is being constructed; the settled layout is retried later.
        if (viewport.x < 32 || viewport.y < 32) return;
        if (renderTexture != null && renderTexture.width == size.x && renderTexture.height == size.y) return;
        var replacement = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32)
        { name = "NexusLivingBaseRT", useMipMap = false, autoGenerateMips = false, filterMode = FilterMode.Bilinear };
        replacement.Create();
        if (!replacement.IsCreated()) { Destroy(replacement); return; }
        var previous = renderTexture;
        renderTexture = replacement; worldCamera.targetTexture = replacement;
        worldCamera.aspect = (float)size.x / size.y;
        target.texture = replacement; target.uvRect = new Rect(0, 0, 1, 1); target.color = Color.white; target.material = null;
        ViewportReallocations++;
        if (previous != null) { previous.Release(); Destroy(previous); }
    }
    void LateUpdate()
    {
        if (worldCamera == null || !worldCamera.enabled) return;
        if (Time.unscaledTime >= nextViewportCheck) { nextViewportCheck = Time.unscaledTime + .5f; RefreshViewport(); }
        UpdateScreenLabels();
    }
}
