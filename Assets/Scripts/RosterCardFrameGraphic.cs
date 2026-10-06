using UnityEngine;
using UnityEngine.UI;

// Original, restrained metallic frame. No change to ceremonial cards elsewhere.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RosterCardFrameGraphic : MaskableGraphic
{
    bool selected;
    public bool Selected{get=>selected;set{if(selected==value)return;selected=value;SetVerticesDirty();}}
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();var r=rectTransform.rect;
        Fill(mesh,r,new Color(.023f,.03f,.046f,1));
        Border(mesh,r,selected ? 3 : 2,selected ? new Color(.83f,.95f,1) : color);
        var inner=new Rect(r.x+5,r.y+5,r.width-10,r.height-10);
        Border(mesh,inner,1,Color.Lerp(color,new Color(.04f,.05f,.07f),.45f));
        for(int corner=0;corner<4;corner++)
        {
            float x=corner%2==0 ? r.x+6 : r.xMax-28;
            float y=corner<2 ? r.y+6 : r.yMax-8;
            Fill(mesh,new Rect(x,y,22,2),Color.Lerp(color,Color.white,.2f));
        }
    }
    static void Border(VertexHelper mesh,Rect r,float size,Color tint)
    {
        Fill(mesh,new Rect(r.x,r.y,r.width,size),tint);Fill(mesh,new Rect(r.x,r.yMax-size,r.width,size),tint);
        Fill(mesh,new Rect(r.x,r.y,size,r.height),tint);Fill(mesh,new Rect(r.xMax-size,r.y,size,r.height),tint);
    }
    static void Fill(VertexHelper mesh,Rect r,Color tint)
    {
        int i=mesh.currentVertCount;
        mesh.AddVert(new Vector2(r.x,r.y),tint,Vector2.zero);mesh.AddVert(new Vector2(r.xMax,r.y),tint,Vector2.zero);
        mesh.AddVert(new Vector2(r.xMax,r.yMax),tint,Vector2.zero);mesh.AddVert(new Vector2(r.x,r.yMax),tint,Vector2.zero);
        mesh.AddTriangle(i,i+1,i+2);mesh.AddTriangle(i,i+2,i+3);
    }
}
