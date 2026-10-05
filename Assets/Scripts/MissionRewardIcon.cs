using UnityEngine;
using UnityEngine.UI;

/// Small original vector pictograms, no raster/third-party assets required.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class MissionRewardIcon : MaskableGraphic
{
    public enum Kind { Gold, Gem, Material, Item }
    public Kind kind;
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear(); var rect = GetPixelAdjustedRect();
        Vector2 center = rect.center; float size = Mathf.Min(rect.width, rect.height) * .38f;
        if (kind == Kind.Gold)
        {
            for (int i = 0; i < 12; i++) Triangle(mesh, center,
                center + new Vector2(Mathf.Cos(i*Mathf.PI/6),Mathf.Sin(i*Mathf.PI/6))*size,
                center + new Vector2(Mathf.Cos((i+1)*Mathf.PI/6),Mathf.Sin((i+1)*Mathf.PI/6))*size, color);
            Quad(mesh, center, size*.13f, size*.60f, new Color(.28f,.20f,.08f,1));
        }
        else if (kind == Kind.Gem)
        {
            Triangle(mesh,center+new Vector2(-size,0),center+new Vector2(0,size),center+new Vector2(size,0),color);
            Triangle(mesh,center+new Vector2(-size,0),center+new Vector2(size,0),center+new Vector2(0,-size),color*.8f);
        }
        else if (kind == Kind.Material)
        {
            Quad(mesh,center,size,size*.8f,color); Quad(mesh,center,size*.12f,size*.8f,new Color(.10f,.22f,.29f,1));
            Quad(mesh,center,size,size*.12f,new Color(.10f,.22f,.29f,1));
        }
        else
        {
            Quad(mesh,center+Vector2.up*size*.25f,size*.14f,size*.8f,color);
            Quad(mesh,center-Vector2.up*size*.5f,size*.6f,size*.12f,color);
            Quad(mesh,center-Vector2.up*size*.8f,size*.12f,size*.22f,color);
        }
    }
    static void Quad(VertexHelper mesh, Vector2 c, float x, float y, Color shade)
    { Triangle(mesh,c+new Vector2(-x,-y),c+new Vector2(-x,y),c+new Vector2(x,y),shade);
      Triangle(mesh,c+new Vector2(-x,-y),c+new Vector2(x,y),c+new Vector2(x,-y),shade); }
    static void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color shade)
    {
        int start=mesh.currentVertCount;
        mesh.AddVert(a,shade,Vector2.zero);mesh.AddVert(b,shade,Vector2.zero);mesh.AddVert(c,shade,Vector2.zero);
        mesh.AddTriangle(start,start+1,start+2);
    }
}
