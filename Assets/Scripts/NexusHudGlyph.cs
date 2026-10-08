using UnityEngine;
using UnityEngine.UI;

/// Small original code-native navigation marks, paired with explicit labels.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class NexusHudGlyph : MaskableGraphic
{
    public int Code;
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        switch(Code)
        {
            case 0: Line(vh,.2f,.2f,.2f,.6f);Line(vh,.8f,.2f,.8f,.6f);Line(vh,.2f,.6f,.5f,.9f);Line(vh,.5f,.9f,.8f,.6f);Line(vh,.2f,.2f,.8f,.2f);break;
            case 1: Diamond(vh,.5f,.5f,.37f);break;
            case 2: Diamond(vh,.32f,.5f,.2f);Diamond(vh,.68f,.5f,.2f);break;
            case 3: Diamond(vh,.5f,.75f,.15f);Line(vh,.22f,.2f,.32f,.5f);Line(vh,.32f,.5f,.68f,.5f);Line(vh,.68f,.5f,.78f,.2f);Line(vh,.22f,.2f,.78f,.2f);break;
            case 4: Line(vh,.2f,.2f,.8f,.2f);Line(vh,.8f,.2f,.8f,.8f);Line(vh,.8f,.8f,.2f,.8f);Line(vh,.2f,.8f,.2f,.2f);Line(vh,.2f,.58f,.8f,.58f);break;
            case 5: Line(vh,.2f,.2f,.8f,.2f);Line(vh,.2f,.2f,.2f,.7f);Line(vh,.8f,.2f,.8f,.7f);Line(vh,.1f,.7f,.9f,.7f);Line(vh,.1f,.7f,.25f,.9f);Line(vh,.25f,.9f,.75f,.9f);Line(vh,.75f,.9f,.9f,.7f);break;
            case 6: Line(vh,.2f,.2f,.8f,.8f);Line(vh,.2f,.8f,.8f,.2f);Line(vh,.16f,.4f,.4f,.16f);Line(vh,.6f,.16f,.84f,.4f);break;
            default: Line(vh,.22f,.2f,.78f,.2f);Line(vh,.22f,.2f,.22f,.9f);Line(vh,.78f,.2f,.78f,.9f);Line(vh,.22f,.9f,.78f,.9f);Line(vh,.22f,.55f,.78f,.55f);break;
        }
    }
    void Diamond(VertexHelper vh,float x,float y,float r)
    {Line(vh,x-r,y,x,y+r);Line(vh,x,y+r,x+r,y);Line(vh,x+r,y,x,y-r);Line(vh,x,y-r,x-r,y);}
    void Line(VertexHelper vh,float x1,float y1,float x2,float y2)
    {
        var rect=rectTransform.rect;var a=new Vector2(rect.xMin+x1*rect.width,rect.yMin+y1*rect.height);var b=new Vector2(rect.xMin+x2*rect.width,rect.yMin+y2*rect.height);
        var n=new Vector2(-(b-a).y,(b-a).x).normalized*1.2f;int start=vh.currentVertCount;
        vh.AddVert(a+n,color,Vector2.zero);vh.AddVert(b+n,color,Vector2.zero);vh.AddVert(b-n,color,Vector2.zero);vh.AddVert(a-n,color,Vector2.zero);vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
    }
}
