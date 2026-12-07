using UnityEngine;
using UnityEngine.UI;

/// Sprite-independent geometry for existing resource tracks. Never changes the resource.
public sealed class CombatResourceReadout
{
    readonly Image image;readonly Vector2 min,max;
    public CombatResourceReadout(Image source)
    {image=source;min=source.rectTransform.anchorMin;max=source.rectTransform.anchorMax;image.type=Image.Type.Simple;image.raycastTarget=false;}
    public static float Ratio(float value,float maximum)
    {return maximum<=0||float.IsNaN(value)||float.IsNaN(maximum)||float.IsInfinity(maximum)?0:Mathf.Clamp01(value/maximum);}
    public void Sample(float value,float maximum)
    {
        float ratio=Ratio(value,maximum);var r=image.rectTransform;
        r.anchorMin=min;r.anchorMax=new Vector2(Mathf.Lerp(min.x,max.x,ratio),max.y);r.offsetMin=r.offsetMax=Vector2.zero;image.fillAmount=ratio;
    }
}
