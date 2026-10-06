using UnityEngine;
using UnityEngine.UI;

// Original code-native class marks. Shared UI material; no textures or imported symbols.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RosterMedallionGraphic : MaskableGraphic
{
    string code="N";
    public void SetCode(string value){if(code==value)return;code=value;SetVerticesDirty();}
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();var r=rectTransform.rect;Vector2 center=r.center;float radius=Mathf.Min(r.width,r.height)*.48f;
        Disc(mesh,center,radius,color);Disc(mesh,center,radius*.83f,new Color(.035f,.045f,.063f,.98f));
        float scale=radius*.55f;
        if(code=="M")
        {Line(mesh,center+Vector2.up*scale,center-Vector2.up*scale,2,color);Line(mesh,center+Vector2.left*scale,center-Vector2.left*scale,2,color);Disc(mesh,center,scale*.25f,color);}
        else if(code=="R")
        {Line(mesh,center+new Vector2(-scale,-scale),center+new Vector2(scale,scale),2,color);Line(mesh,center+new Vector2(0,scale),center+new Vector2(scale,scale),2,color);Line(mesh,center+new Vector2(scale,0),center+new Vector2(scale,scale),2,color);}
        else if(code=="G" || code=="+")
        {Line(mesh,center+Vector2.left*scale,center+Vector2.right*scale,3,color);Line(mesh,center+Vector2.up*scale,center+Vector2.down*scale,3,color);}
        else if(code=="C")
        {Line(mesh,center+new Vector2(-scale,-scale*.65f),center+new Vector2(scale,scale*.65f),3,color);Line(mesh,center+new Vector2(-scale,scale*.65f),center+new Vector2(scale,-scale*.65f),3,color);}
        else
        {Line(mesh,center+Vector2.down*scale,center+Vector2.up*scale,3,color);Line(mesh,center+new Vector2(-scale*.65f,-scale*.3f),center+new Vector2(scale*.65f,-scale*.3f),2,color);}
    }
    static void Disc(VertexHelper mesh,Vector2 center,float radius,Color tint)
    {
        int start=mesh.currentVertCount;mesh.AddVert(center,tint,Vector2.zero);
        const int steps=24;
        for(int i=0;i<=steps;i++){float angle=i*Mathf.PI*2/steps;mesh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius,tint,Vector2.zero);}
        for(int i=0;i<steps;i++)mesh.AddTriangle(start,start+i+1,start+i+2);
    }
    static void Line(VertexHelper mesh,Vector2 a,Vector2 b,float width,Color tint)
    {
        Vector2 side=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;int i=mesh.currentVertCount;
        mesh.AddVert(a-side,tint,Vector2.zero);mesh.AddVert(a+side,tint,Vector2.zero);mesh.AddVert(b+side,tint,Vector2.zero);mesh.AddVert(b-side,tint,Vector2.zero);
        mesh.AddTriangle(i,i+1,i+2);mesh.AddTriangle(i,i+2,i+3);
    }
}
