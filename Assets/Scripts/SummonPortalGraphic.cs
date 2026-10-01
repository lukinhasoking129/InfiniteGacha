using UnityEngine;
using UnityEngine.UI;

/// Own generated portal ribbons and motes in one UI mesh; no Unity primitives or assets.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SummonPortalGraphic : MaskableGraphic
{
    public float Phase;
    public int Stars = 1;
    public bool Reduced;
    public string HeroId;
    float revealPhase=-100;
    protected override void OnEnable(){base.OnEnable();GameEventBus.Subscribe<SummonPresentationCue>(OnReveal);GameEventBus.Subscribe<EquipmentSummonPresentationCue>(OnItemReveal);}
    protected override void OnDisable(){GameEventBus.Unsubscribe<SummonPresentationCue>(OnReveal);GameEventBus.Unsubscribe<EquipmentSummonPresentationCue>(OnItemReveal);base.OnDisable();}
    void OnReveal(SummonPresentationCue cue)
    {if(cue.heroId==HeroId){revealPhase=Phase;Reduced=cue.reducedFlashes;SetVerticesDirty();}}
    void OnItemReveal(EquipmentSummonPresentationCue cue)
    {if(cue.itemId==HeroId){revealPhase=Phase;Reduced=cue.reducedFlashes;SetVerticesDirty();}}
    public void ResetReveal(){revealPhase=-100;Phase=0;SetVerticesDirty();}
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Vector2 center = rectTransform.rect.center;
        float radius = Mathf.Min(rectTransform.rect.width,rectTransform.rect.height)*.43f;
        for(int ring=0;ring<3;ring++) for(int i=0;i<96;i++)
        {
            float turn = (Reduced ? 0 : Phase*.12f)*(ring%2==0?1:-1);
            float a=(i/96f+turn)*Mathf.PI*2, b=((i+1)/96f+turn)*Mathf.PI*2;
            float reveal=Reduced?0:Mathf.Max(0,1-(Phase-revealPhase)/1.2f);
            float r=radius*(1+ring*.12f), w=(ring==0?3:1.5f)+reveal*1.5f;
            Color c=color; c.a=ring==0?.85f:.28f;
            Quad(vh,center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(r-w),
                center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(r+w),
                center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*(r+w),
                center+new Vector2(Mathf.Cos(b),Mathf.Sin(b))*(r-w),c);
        }
        int motes=Reduced?12:24+Stars*8;
        for(int i=0;i<motes;i++)
        {
            float a=i*2.39996f+(Reduced?0:Phase*.4f);
            float r=radius*(.65f+.65f*((i*17%43)/43f));
            Vector2 p=center+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r;
            float s=1.5f+(i%3); Color c=color; c.a=.2f+.45f*(i%5)/5f;
            Quad(vh,p+Vector2.up*s,p+Vector2.right*s,p+Vector2.down*s,p+Vector2.left*s,c);
        }
    }
    static void Quad(VertexHelper vh,Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color color)
    {
        int start=vh.currentVertCount;
        vh.AddVert(a,color,Vector2.zero);vh.AddVert(b,color,Vector2.zero);
        vh.AddVert(c,color,Vector2.zero);vh.AddVert(d,color,Vector2.zero);
        vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
    }
    public void Animate(float phase) { Phase=phase; SetVerticesDirty(); }
}
