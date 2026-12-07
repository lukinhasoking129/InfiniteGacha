using UnityEngine;
using UnityEngine.UI;

/// Original code-native pictograms; no textures, cameras or gameplay state.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class CombatOrderIcon : MaskableGraphic
{
    int order; bool locked;
    public void Bind(int value,bool unavailable){if(order==value&&locked==unavailable)return;order=value;locked=unavailable;SetVerticesDirty();}
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if(locked){Line(mesh,.30f,.42f,.70f,.42f);Line(mesh,.30f,.42f,.30f,.16f);Line(mesh,.70f,.42f,.70f,.16f);Line(mesh,.30f,.16f,.70f,.16f);
            Line(mesh,.37f,.42f,.37f,.70f);Line(mesh,.37f,.70f,.63f,.70f);Line(mesh,.63f,.70f,.63f,.42f);return;}
        switch(order)
        {
            case 0: Arrow(mesh,.22f,.25f,.22f,.78f);Arrow(mesh,.70f,.25f,.70f,.78f);break;
            case 1: Line(mesh,.15f,.5f,.85f,.5f);Line(mesh,.5f,.15f,.5f,.85f);Diamond(mesh,.5f,.5f,.20f);break;
            case 2: Shield(mesh);Line(mesh,.38f,.5f,.62f,.5f);Line(mesh,.5f,.37f,.5f,.65f);break;
            case 3: Arrow(mesh,.22f,.78f,.22f,.25f);Arrow(mesh,.70f,.78f,.70f,.25f);break;
            case 4: Shield(mesh);Line(mesh,.17f,.12f,.83f,.12f);break;
            case 5: Arrow(mesh,.5f,.28f,.16f,.75f);Arrow(mesh,.5f,.28f,.84f,.75f);break;
            case 6: Line(mesh,.62f,.86f,.32f,.48f);Line(mesh,.32f,.48f,.66f,.48f);Line(mesh,.66f,.48f,.38f,.14f);break;
            default: Shield(mesh);Line(mesh,.28f,.66f,.5f,.38f);Line(mesh,.5f,.38f,.72f,.66f);break;
        }
    }
    void Shield(VertexHelper m){Line(m,.20f,.79f,.80f,.79f);Line(m,.20f,.79f,.24f,.38f);Line(m,.24f,.38f,.5f,.15f);Line(m,.5f,.15f,.76f,.38f);Line(m,.76f,.38f,.80f,.79f);}
    void Diamond(VertexHelper m,float x,float y,float r){Line(m,x-r,y,x,y+r);Line(m,x,y+r,x+r,y);Line(m,x+r,y,x,y-r);Line(m,x,y-r,x-r,y);}
    void Arrow(VertexHelper m,float ax,float ay,float bx,float by){Line(m,ax,ay,bx,by);Vector2 d=new Vector2(bx-ax,by-ay).normalized,n=new Vector2(-d.y,d.x);Vector2 end=new Vector2(bx,by),back=end-d*.18f;Line(m,bx,by,back.x+n.x*.14f,back.y+n.y*.14f);Line(m,bx,by,back.x-n.x*.14f,back.y-n.y*.14f);}
    void Line(VertexHelper m,float ax,float ay,float bx,float by)
    {
        Rect r=rectTransform.rect;Vector2 a=new Vector2(r.x+ax*r.width,r.y+ay*r.height),b=new Vector2(r.x+bx*r.width,r.y+by*r.height);
        Vector2 normal=new Vector2(-(b-a).y,(b-a).x).normalized*Mathf.Max(1.2f,Mathf.Min(r.width,r.height)*.045f);int start=m.currentVertCount;
        m.AddVert(a-normal,color,Vector2.zero);m.AddVert(a+normal,color,Vector2.zero);m.AddVert(b+normal,color,Vector2.zero);m.AddVert(b-normal,color,Vector2.zero);m.AddTriangle(start,start+1,start+2);m.AddTriangle(start,start+2,start+3);
    }
}
