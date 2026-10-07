using UnityEngine;
using UnityEngine.UI;

/// Representative original painting; never a generated result or a persisted hero portrait.
[RequireComponent(typeof(RawImage))]
public sealed class SummonBannerArt : MonoBehaviour
{
    RawImage artwork;
    int tier;
    void Awake(){artwork=GetComponent<RawImage>();artwork.texture=Resources.Load<Texture2D>("UI/Summon94/HeroAltarIllustrations");artwork.raycastTarget=false;}
    public void SetTier(int value){tier=Mathf.Clamp(value,0,2);RefreshCrop();}
    public void RefreshCrop()
    {if(artwork==null||artwork.texture==null)return;var rect=(RectTransform)transform;artwork.uvRect=Crop(tier,rect.rect.width,rect.rect.height,artwork.texture.width,artwork.texture.height);}
    public static Rect Crop(int tier,float width,float height,float textureWidth=1024,float textureHeight=1536)
    {
        tier=Mathf.Clamp(tier,0,2);float band=1f/3f,source=textureWidth/(textureHeight*band),aspect=Mathf.Max(.01f,width/Mathf.Max(1,height));
        float w=Mathf.Min(1,aspect/source),h=Mathf.Min(band,band*source/aspect);
        return new Rect(1-w,(3-tier)*band-h,w,h);
    }
    void OnRectTransformDimensionsChange(){RefreshCrop();}
}
