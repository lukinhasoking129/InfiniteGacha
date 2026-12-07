using UnityEngine;
using UnityEngine.UI;

public sealed partial class ExpeditionArenaView
{
    float viewportCheckAt;
    public Vector2Int ViewportResolution => texture == null ? Vector2Int.zero : new Vector2Int(texture.width,texture.height);
    void RefreshArenaViewport()
    {
        if (image == null || arenaCamera == null) return;
        var frame = image.rectTransform.parent as RectTransform;
        if (frame == null || frame.rect.width < 32 || frame.rect.height < 32) return;
        float scale = image.canvas == null ? 1 : image.canvas.rootCanvas.scaleFactor;
        var size = WorldRenderTarget.BaselineComparison ? new Vector2Int(1024,640) :
            NexusViewportBudget.Size(frame.rect.size*scale,GameQualityProfile.Current,Application.isMobilePlatform,SystemInfo.maxTextureSize);
        if (WorldRenderTarget.Matches(texture,size)) return;
        var next = WorldRenderTarget.Create(size.x,size.y,"ExpeditionArenaRT");
        if (!next.IsCreated()) { Destroy(next); return; }
        var old = texture; texture = next; arenaCamera.targetTexture = next; arenaCamera.aspect = (float)size.x/size.y;
        image.texture = next;
        var fitter = image.GetComponent<AspectRatioFitter>(); if (fitter != null) fitter.aspectRatio = arenaCamera.aspect;
        if (old != null) { old.Release(); Destroy(old); }
    }
    void LateUpdate()
    {
        if (arenaCamera == null || screen == null || !screen.activeInHierarchy) return;
        if (Time.unscaledTime < viewportCheckAt) return;
        viewportCheckAt = Time.unscaledTime+.5f; RefreshArenaViewport();
    }
}
