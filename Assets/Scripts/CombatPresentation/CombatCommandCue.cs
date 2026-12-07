using UnityEngine;
using UnityEngine.UI;

/// Owned by an existing button; no input, listeners, Update or gameplay effects.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class CombatCommandCue : MaskableGraphic
{
    public bool Accepted {get;private set;}
    public void Show(bool accepted,float opacity)
    {Accepted=accepted;color=accepted?new Color(.43f,.9f,.76f,opacity):new Color(1,.62f,.43f,opacity);enabled=opacity>0;SetVerticesDirty();}
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();var r=rectTransform.rect;float t=2;
        // A quiet single bracket for acknowledgement, opposed brackets for refusal. Text
        // explanation remains in the existing feedback area; no overlay on labels.
        Quad(mesh,new Rect(r.xMin+1,r.yMin+1,t,r.height-2));
        Quad(mesh,new Rect(r.xMin+1,r.yMin+1,12,t));
        Quad(mesh,new Rect(r.xMin+1,r.yMax-3,12,t));
        if(!Accepted)Quad(mesh,new Rect(r.xMax-3,r.yMin+1,t,r.height-2));
    }
    void Quad(VertexHelper mesh,Rect r)
    {int n=mesh.currentVertCount;mesh.AddVert(new Vector3(r.xMin,r.yMin),color,Vector2.zero);mesh.AddVert(new Vector3(r.xMin,r.yMax),color,Vector2.zero);mesh.AddVert(new Vector3(r.xMax,r.yMax),color,Vector2.zero);mesh.AddVert(new Vector3(r.xMax,r.yMin),color,Vector2.zero);mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);}
}
