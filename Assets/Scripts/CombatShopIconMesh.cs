using UnityEngine;
using UnityEngine.UI;

/// Creation-time vector tessellation. No Update, texture or runtime dependency.
public readonly struct CombatShopIconMesh
{
    readonly VertexHelper mesh; readonly Rect rect;
    public CombatShopIconMesh(VertexHelper mesh, Rect rect) { this.mesh=mesh; this.rect=rect; }
    void Vertex(Vector2 point,Color color)
    { var v=UIVertex.simpleVert; v.color=color; v.position=new Vector3(rect.xMin+point.x*rect.width,rect.yMin+point.y*rect.height); mesh.AddVert(v); }
    public void Polygon(Color color,params Vector2[] points)
    { int start=mesh.currentVertCount; foreach(var p in points) Vertex(p,color); for(int i=1;i<points.Length-1;i++) mesh.AddTriangle(start,start+i,start+i+1); }
    public void Quad(float x,float y,float w,float h,Color c)
    { Polygon(c,new Vector2(x,y),new Vector2(x+w,y),new Vector2(x+w,y+h),new Vector2(x,y+h)); }
    public void Line(float x,float y,float a,float b,float width,Color c)
    { Vector2 from=new Vector2(x,y),to=new Vector2(a,b),o=new Vector2(-(b-y),a-x).normalized*width*.5f; Polygon(c,from-o,to-o,to+o,from+o); }
    public void Disc(float x,float y,float radius,Color c)
    {
        int start=mesh.currentVertCount; Vertex(new Vector2(x,y),c);
        for(int i=0;i<=16;i++) { float a=i*Mathf.PI/8; Vertex(new Vector2(x+Mathf.Cos(a)*radius,y+Mathf.Sin(a)*radius),c); }
        for(int i=0;i<16;i++) mesh.AddTriangle(start,start+i+1,start+i+2);
    }
    public void Ring(float x,float y,float radius,float thickness,Color c)
    {
        int start=mesh.currentVertCount;
        for(int i=0;i<=20;i++) { float a=i*Mathf.PI/10; var d=new Vector2(Mathf.Cos(a),Mathf.Sin(a)); Vertex(new Vector2(x,y)+d*radius,c); Vertex(new Vector2(x,y)+d*(radius-thickness),c); }
        for(int i=0;i<20;i++) { int a=start+i*2; mesh.AddTriangle(a,a+2,a+1);mesh.AddTriangle(a+1,a+2,a+3); }
    }
}
