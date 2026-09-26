using UnityEngine;
using UnityEngine.UI;

/// Anonymous album portrait; it deliberately reveals neither identity nor profession.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SummonSilhouetteGraphic : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();Rect r=rectTransform.rect;Vector2 c=r.center;
        float w=Mathf.Min(r.width,r.height*.72f),h=r.height;
        for(int i=0;i<24;i++)
        {
            float a=i*Mathf.PI*2/24,b=(i+1)*Mathf.PI*2/24;
            Triangle(vh,c+Vector2.up*h*.22f,c+new Vector2(Mathf.Cos(a)*w*.19f,Mathf.Sin(a)*h*.19f+h*.22f),
                c+new Vector2(Mathf.Cos(b)*w*.19f,Mathf.Sin(b)*h*.19f+h*.22f));
        }
        Vector2[] body={new Vector2(-.10f,.05f),new Vector2(-.36f,-.02f),new Vector2(-.47f,-.46f),
            new Vector2(.47f,-.46f),new Vector2(.36f,-.02f),new Vector2(.10f,.05f)};
        for(int i=0;i<body.Length;i++)Triangle(vh,c-Vector2.up*h*.18f,c+Vector2.Scale(body[i],new Vector2(w,h)),
            c+Vector2.Scale(body[(i+1)%body.Length],new Vector2(w,h)));
    }
    void Triangle(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c)
    {int n=vh.currentVertCount;vh.AddVert(a,color,Vector2.zero);vh.AddVert(b,color,Vector2.zero);vh.AddVert(c,color,Vector2.zero);vh.AddTriangle(n,n+1,n+2);}
}
