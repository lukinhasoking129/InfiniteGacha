using UnityEngine;
using UnityEngine.UI;

// Width-aware paired cards; normal Unity layout callbacks, not a polling scanner.
public sealed class HeroDetailsAdaptiveGrid : LayoutGroup
{
    public float MinimumColumnWidth = 320, Gap = 12;
    int Columns => rectTransform.rect.width >= MinimumColumnWidth * 2 + Gap ? 2 : 1;
    float CellWidth => Mathf.Max(1, (rectTransform.rect.width - padding.horizontal - (Columns - 1) * Gap) / Columns);
    float RowHeight(int start)
    {
        float height = 0;
        for (int i = start; i < Mathf.Min(start + Columns, rectChildren.Count); i++)
            height = Mathf.Max(height, LayoutUtility.GetPreferredHeight(rectChildren[i]), LayoutUtility.GetMinHeight(rectChildren[i]));
        return height;
    }
    public override void CalculateLayoutInputHorizontal()
    { base.CalculateLayoutInputHorizontal(); SetLayoutInputForAxis(0, MinimumColumnWidth * 2 + Gap, 1, 0); }
    public override void CalculateLayoutInputVertical()
    {
        float height = padding.vertical;
        for (int i = 0; i < rectChildren.Count; i += Columns) height += RowHeight(i) + (i == 0 ? 0 : Gap);
        SetLayoutInputForAxis(height, height, 0, 1);
    }
    public override void SetLayoutHorizontal()
    { for (int i = 0; i < rectChildren.Count; i++) SetChildAlongAxis(rectChildren[i], 0, padding.left + (i % Columns) * (CellWidth + Gap), CellWidth); }
    public override void SetLayoutVertical()
    {
        float y = padding.top;
        for (int i = 0; i < rectChildren.Count; i += Columns)
        {
            float height = RowHeight(i);
            for (int j = i; j < Mathf.Min(i + Columns, rectChildren.Count); j++) SetChildAlongAxis(rectChildren[j], 1, y, height);
            y += height + Gap;
        }
    }
}
