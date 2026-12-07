using UnityEngine;

public partial class PreviewRenderer
{
    GameQualityTier renderedTier;
    void LateUpdate()
    {
        if (renderedTier == GameQualityProfile.Current) return;
        renderedTier = GameQualityProfile.Current;
        foreach (var handle in activeHandles)
        {
            if (handle.rt == null || handle.cam == null) continue;
            var size = new Vector2Int(handle.rt.width,handle.rt.height);
            if (WorldRenderTarget.Matches(handle.rt,size)) continue;
            var previous = handle.rt;
            handle.rt = WorldRenderTarget.Create(size.x,size.y,previous.name,true);
            handle.cam.targetTexture = handle.rt;
            if (handle.targetRaw != null) handle.targetRaw.texture = handle.rt;
            previous.Release(); Destroy(previous);
        }
    }
}
