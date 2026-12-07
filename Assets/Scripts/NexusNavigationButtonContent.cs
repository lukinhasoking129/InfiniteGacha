using UnityEngine;
using UnityEngine.UI;

/// Centers a glyph+label as one unit. Reflows only on actual size/content changes.
public sealed class NexusNavigationButtonContent : MonoBehaviour
{
    public Text Label;
    public RectTransform Glyph;
    bool applying;
    public void Apply()
    {
        if(applying || Label==null)return;
        var rect=transform as RectTransform;if(rect==null)return;
        applying=true;
        try
        {
            float icon=Glyph!=null?24:0,gap=Glyph!=null?8:0;
            float width=Mathf.Max(1,rect.rect.width-24-icon-gap);
            // Text generation rounds glyph advances differently at fractional scale.
            // Leave four UI units beyond preferredWidth to avoid phantom wrapping.
            float labelWidth=Mathf.Min(width,Label.preferredWidth+4);
            float left=Mathf.Max(12,(rect.rect.width-labelWidth-icon-gap)/2);
            Label.alignment=TextAnchor.MiddleLeft;
            Put(Label.rectTransform,new Vector2(left+icon+gap,0),new Vector2(labelWidth,Mathf.Max(1,rect.rect.height-16)));
            if(Glyph!=null)Put(Glyph,new Vector2(left,0),new Vector2(icon,icon));
        }
        finally{applying=false;}
    }
    static void Put(RectTransform rect,Vector2 position,Vector2 size)
    {
        var anchor=new Vector2(0,.5f);
        if(rect.anchorMin!=anchor)rect.anchorMin=anchor;
        if(rect.anchorMax!=anchor)rect.anchorMax=anchor;
        if(rect.pivot!=anchor)rect.pivot=anchor;
        if((rect.sizeDelta-size).sqrMagnitude>.0001f)rect.sizeDelta=size;
        if((rect.anchoredPosition-position).sqrMagnitude>.0001f)rect.anchoredPosition=position;
    }
    void OnRectTransformDimensionsChange(){if(!applying && isActiveAndEnabled)Apply();}
    void OnEnable(){Apply();}
}
