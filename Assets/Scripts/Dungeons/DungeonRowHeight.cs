using UnityEngine;
using UnityEngine.UI;

/// Per-row layout, not a periodic theme scanner. Captions wrap at the chosen
/// accessibility size; a locked feature cannot shrink back to tiny text.
[RequireComponent(typeof(RectTransform))]
public sealed class DungeonRowHeight : MonoBehaviour, ILayoutElement
{
    public float minimum;
    float measured;
    public void CalculateLayoutInputHorizontal() { }
    public void CalculateLayoutInputVertical()
    {
        measured=minimum;
        foreach(var text in GetComponentsInChildren<Text>())
        {
            text.resizeTextForBestFit=false;
            float width=Mathf.Max(1,text.rectTransform.rect.width);
            float height=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(width,10000)))/text.pixelsPerUnit;
            measured=Mathf.Max(measured,height+30);
        }
    }
    public float minWidth=>-1;
    public float preferredWidth=>-1;
    public float flexibleWidth=>-1;
    public float minHeight=>measured;
    public float preferredHeight=>measured;
    public float flexibleHeight=>0;
    public int layoutPriority=>20;
}
