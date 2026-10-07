using UnityEngine;
using UnityEngine.UI;

// Wrapping labels report height at the final width/locale/font. No Update or hierarchy loop.
public sealed class SummonTextLayout : MonoBehaviour, ILayoutElement
{
    Text text;
    float measured;
    public float minWidth=>-1;
    public float preferredWidth=>-1;
    public float flexibleWidth=>-1;
    public float minHeight=>-1;
    public float preferredHeight=>measured;
    public float flexibleHeight=>-1;
    public int layoutPriority=>2;
    public void CalculateLayoutInputHorizontal(){}
    public void CalculateLayoutInputVertical()
    {
        if(text==null)text=GetComponent<Text>();
        var size=text.rectTransform.rect.size;size.y=10000;
        measured=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(size))/text.pixelsPerUnit+8;
    }
}
