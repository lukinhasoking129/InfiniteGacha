using UnityEngine;
using UnityEngine.UI;

/// Hatched, non-interactive lost-life band; standard UI clipping/CanvasRenderer lifecycle.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class CombatHealthLossGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();Rect r=rectTransform.rect;if(r.width<=0||r.height<=0)return;
        Quad(mesh,new Rect(r.xMin,r.yMin,r.width,r.height),color);
        Color hatch=new Color(.12f,.095f,.06f,.65f*color.a);
        // Marks are anchored to the parent track, not the changing left edge of the
        // loss interval. They do not crawl as HP changes; no textures/materials.
        float origin=rectTransform.localPosition.x,left=origin+r.xMin;
        for(float x=Mathf.Floor((left-3)/12)*12+3;x<origin+r.xMax;x+=12)
        {float a=Mathf.Max(r.xMin,x-origin),b=Mathf.Min(r.xMax,x-origin+1.5f);if(b>a)Quad(mesh,new Rect(a,r.yMin,b-a,r.height),hatch);}
    }
    static void Quad(VertexHelper mesh,Rect r,Color tint)
    {
        int n=mesh.currentVertCount;mesh.AddVert(new Vector3(r.xMin,r.yMin),tint,Vector2.zero);mesh.AddVert(new Vector3(r.xMin,r.yMax),tint,Vector2.zero);
        mesh.AddVert(new Vector3(r.xMax,r.yMax),tint,Vector2.zero);mesh.AddVert(new Vector3(r.xMax,r.yMin),tint,Vector2.zero);mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
    }
}
