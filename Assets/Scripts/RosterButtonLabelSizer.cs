using UnityEngine;
using UnityEngine.UI;

// Participates in Unity layout rebuilds only; no Update, timer or hierarchy scan.
public sealed class RosterButtonLabelSizer : MonoBehaviour,ILayoutElement
{
    public Text Caption;
    public float VerticalInset=16;
    public float HorizontalInset=16;
    public bool ProtectMinimumHeight;
    float measured;
    public float minWidth=>-1;
    public float preferredWidth=>-1;
    public float flexibleWidth=>-1;
    public float minHeight=>ProtectMinimumHeight ? measured : -1;
    public float preferredHeight=>measured;
    public float flexibleHeight=>-1;
    public int layoutPriority=>1;
    public void CalculateLayoutInputHorizontal(){}
    public void CalculateLayoutInputVertical()
    {
        var rect=(RectTransform)transform;
        float minimum=GetComponent<LayoutElement>()?.minHeight ?? 48;
        if(Caption==null || rect.rect.width<=HorizontalInset){measured=minimum;return;}
        var settings=Caption.GetGenerationSettings(new Vector2(rect.rect.width-HorizontalInset,10000));
        float needed=Caption.cachedTextGeneratorForLayout.GetPreferredHeight(Caption.text,settings)/Caption.pixelsPerUnit;
        measured=Mathf.Max(minimum,needed+VerticalInset);
    }
}
