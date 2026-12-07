using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static partial class V105PlayModeChecks
{
    static IEnumerator CheckPreviews(GameObject parent,StringBuilder metrics)
    {
        var renderer=new GameObject("PreviewFixture").AddComponent<PreviewRenderer>(); renderer.transform.SetParent(parent.transform); renderer.rotationSpeed=0;
        var target=new GameObject("TransparentPortrait",typeof(RectTransform),typeof(CanvasRenderer),typeof(RawImage)).GetComponent<RawImage>(); target.transform.SetParent(parent.transform);
        var hero=ModularCharacterChecks.ReviewHero(false);
        var handle=renderer.CreateHeroPreview(hero,target,384);
        Check(handle!=null,"Preview did not open");
        handle.cam.enabled=false;
        var frame=Frame(); while(frame.MoveNext()) yield return null;
        Check(!handle.cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing,"Transparent preview uses alpha-destroying postprocessing");
        handle.cam.Render(); var image=Read(handle.rt);
        var corner=image.GetPixel(0,0); UnityEngine.Object.DestroyImmediate(image);
        Check(corner.a<.01f,"Transparent preview background became opaque");
        foreach(var tier in new[]{GameQualityTier.Low,GameQualityTier.High,GameQualityTier.Medium})
        {
            V105DomainChecks.Quality(tier); frame=Frame(); while(frame.MoveNext()) yield return null;
            Check(WorldRenderTarget.Matches(handle.rt,new Vector2Int(384,384)),"Preview RT not resized on quality change");
            Check(!handle.cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing,"Quality reactivates transparent postprocess");
            handle.cam.Render(); image=Read(handle.rt); corner=image.GetPixel(0,0); UnityEngine.Object.DestroyImmediate(image);
            Check(corner.a<.01f,"Quality/SSAO made transparent preview opaque: "+tier);
        }
        Capture(handle.cam,"Preview-Transparent",metrics); renderer.ReleasePreview(handle);
        frame=Frame(); while(frame.MoveNext()) yield return null;
        handle=renderer.CreateHeroPreview(hero,target,384,bg:new Color(.02f,.035f,.06f,1)); handle.cam.enabled=false;
        frame=Frame(); while(frame.MoveNext()) yield return null;
        Check(handle.cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing,"Opaque preview misses tone mapping");
        Capture(handle.cam,"Preview-Opaque",metrics); renderer.ReleasePreview(handle);
        frame=Frame(); while(frame.MoveNext()) yield return null;
    }
}
