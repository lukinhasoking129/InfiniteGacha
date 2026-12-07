using UnityEngine;
using UnityEngine.UI;

/// Responsive layout, measured by the Canvas layout pass, not by a polling scan.
public sealed class TowerCardGridLayout : LayoutGroup
{
    public bool compact;
    public float minimumWidth=270;
    int columns;float width,height;
    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();
        float available=Mathf.Max(1,rectTransform.rect.width-padding.horizontal);
        columns=compact?1:Mathf.Clamp(Mathf.FloorToInt((available+12)/(minimumWidth+12)),1,3);
        width=Mathf.Max(1,(available-(columns-1)*12)/columns);
        SetLayoutInputForAxis(0,0,1,0);
    }
    public override void CalculateLayoutInputVertical()
    {
        height=0;foreach(var child in rectChildren)height=Mathf.Max(height,LayoutUtility.GetPreferredHeight(child));
        int rowCount=Mathf.CeilToInt(rectChildren.Count/(float)Mathf.Max(1,columns));
        float total=padding.vertical+rowCount*height+Mathf.Max(0,rowCount-1)*12;
        SetLayoutInputForAxis(total,total,0,1);
    }
    public override void SetLayoutHorizontal()
    {for(int i=0;i<rectChildren.Count;i++)SetChildAlongAxis(rectChildren[i],0,padding.left+i%Mathf.Max(1,columns)*(width+12),width);}
    public override void SetLayoutVertical()
    {for(int i=0;i<rectChildren.Count;i++)SetChildAlongAxis(rectChildren[i],1,padding.top+i/Mathf.Max(1,columns)*(height+12),height);}
}
