using UnityEngine;
using UnityEngine.UI;

/// Representative original painting; never a generated result or a persisted hero portrait.
[RequireComponent(typeof(RawImage),typeof(AspectRatioFitter))]
public sealed class SummonBannerArt : MonoBehaviour
{
    RawImage artwork;
    AspectRatioFitter fit;
    int tier;
    void Awake()
    {
        artwork=GetComponent<RawImage>();fit=GetComponent<AspectRatioFitter>();
        artwork.texture=Resources.Load<Texture2D>("UI/Summon94/HeroAltarIllustrations");artwork.raycastTarget=false;
        RefreshCrop();
    }
    public void SetTier(int value){tier=Mathf.Clamp(value,0,2);RefreshCrop();}
    public void RefreshCrop()
    {
        if(artwork==null||artwork.texture==null)return;
        artwork.uvRect=Crop(tier,0,0);
        fit.aspectRatio=artwork.texture.width/(artwork.texture.height/3f);
        fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
    }
    public static Rect Crop(int tier,float width,float height,float textureWidth=1024,float textureHeight=1536)
    {
        // Keep the existing API, but select the FULL altar band. FitInParent handles
        // available space without stretching or cropping any part of the painting.
        tier=Mathf.Clamp(tier,0,2);
        return new Rect(0,(2-tier)/3f,1,1f/3f);
    }
    void OnRectTransformDimensionsChange(){RefreshCrop();}
}
