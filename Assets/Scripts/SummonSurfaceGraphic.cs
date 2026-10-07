using UnityEngine;
using UnityEngine.UI;

public enum SummonSurfaceKind { BannerShade,Selection,Action,Coin,Gem }
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SummonSurfaceGraphic : MaskableGraphic
{
    public SummonSurfaceKind Kind;
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();Rect r=GetPixelAdjustedRect();
        if(Kind==SummonSurfaceKind.BannerShade)
        {Quad(mesh,r,0,0,.22f,1,new Color(0,0,0,.98f),new Color(0,0,0,.92f));Quad(mesh,r,.22f,0,.59f,1,new Color(0,0,0,.92f),Color.clear);}
        else if(Kind==SummonSurfaceKind.Selection)Quad(mesh,r,0,0,1,.04f,color,color);
        else if(Kind==SummonSurfaceKind.Action){Quad(mesh,r,0,0,1,.025f,color,color);Quad(mesh,r,0,.975f,1,1,color,color);}
        else if(Kind==SummonSurfaceKind.Gem)
        {Polygon(mesh,r,new Vector2(.5f,0),new Vector2(1,.52f),new Vector2(.75f,1),new Vector2(.25f,1),new Vector2(0,.52f));}
        else
        {
            mesh.AddVert(r.center,color,Vector2.zero);for(int i=0;i<=20;i++){float a=i*Mathf.PI*.1f;mesh.AddVert(r.center+new Vector2(Mathf.Cos(a)*r.width*.45f,Mathf.Sin(a)*r.height*.45f),color,Vector2.zero);if(i>0)mesh.AddTriangle(0,i,i+1);}
            Quad(mesh,r,.44f,.21f,.56f,.79f,new Color(.06f,.08f,.12f,.7f),new Color(.06f,.08f,.12f,.7f));
        }
    }
    static void Quad(VertexHelper mesh,Rect r,float x,float y,float x2,float y2,Color left,Color right)
    {
        int start=mesh.currentVertCount;mesh.AddVert(new Vector2(r.x+r.width*x,r.y+r.height*y),left,Vector2.zero);mesh.AddVert(new Vector2(r.x+r.width*x,r.y+r.height*y2),left,Vector2.zero);
        mesh.AddVert(new Vector2(r.x+r.width*x2,r.y+r.height*y2),right,Vector2.zero);mesh.AddVert(new Vector2(r.x+r.width*x2,r.y+r.height*y),right,Vector2.zero);mesh.AddTriangle(start,start+1,start+2);mesh.AddTriangle(start,start+2,start+3);
    }
    void Polygon(VertexHelper mesh,Rect r,params Vector2[] points)
    {int start=mesh.currentVertCount;foreach(var p in points)mesh.AddVert(new Vector2(r.x+r.width*p.x,r.y+r.height*p.y),color,Vector2.zero);for(int i=1;i<points.Length-1;i++)mesh.AddTriangle(start,start+i,start+i+1);}
}
