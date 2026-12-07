using UnityEngine;
using UnityEngine.UI;

/// One owned readout per existing track; no Update, camera, material or global controller.
public sealed class CombatHealthReadout
{
    readonly Image primary;readonly CombatHealthLossGraphic band;readonly Vector2 min,max;
    public readonly CombatHealthLossState State=new CombatHealthLossState();
    public CombatHealthReadout(Image image)
    {
        primary=image;min=image.rectTransform.anchorMin;max=image.rectTransform.anchorMax;
        var node=new GameObject("RecentLifeLost",typeof(RectTransform),typeof(CanvasRenderer));node.layer=image.gameObject.layer;node.transform.SetParent(image.transform.parent,false);
        band=node.AddComponent<CombatHealthLossGraphic>();band.raycastTarget=false;band.color=new Color(.91f,.74f,.48f,.8f);
        band.rectTransform.SetSiblingIndex(image.transform.GetSiblingIndex());
        primary.type=Image.Type.Simple;primary.raycastTarget=false;
    }
    public void Sample(CombatUnit unit,float clock,bool animate)
    {
        State.Sample(unit,unit.hp,unit.maxHp,unit.dead,clock,animate);
        var r=primary.rectTransform;r.anchorMin=min;r.anchorMax=new Vector2(Mathf.Lerp(min.x,max.x,State.Current),max.y);r.offsetMin=r.offsetMax=Vector2.zero;
        // fillAmount is kept factual for existing diagnostics; geometry does not depend on a sprite.
        primary.fillAmount=State.Current;
        var b=band.rectTransform;b.anchorMin=new Vector2(Mathf.Lerp(min.x,max.x,State.Current),min.y);b.anchorMax=new Vector2(Mathf.Lerp(min.x,max.x,State.Trail),max.y);b.offsetMin=b.offsetMax=Vector2.zero;
        band.enabled=State.Visible;
    }
}
