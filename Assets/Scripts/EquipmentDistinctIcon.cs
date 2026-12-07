using UnityEngine;
using UnityEngine.UI;

/// Code-native fallback for types that must not look like a bow or a staff.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class EquipmentDistinctIcon : MaskableGraphic
{
    HeroWeapon weapon;
    public static bool Supports(HeroWeapon w)=>w==HeroWeapon.Grimoire||w==HeroWeapon.Wand||w==HeroWeapon.Sling||w==HeroWeapon.Blowgun;
    public void Configure(HeroWeapon w){weapon=w;SetVerticesDirty();}
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();Color steel=new Color(.77f,.86f,.96f),cloth=new Color(.28f,.38f,.57f),gold=new Color(.83f,.64f,.32f);
        if(weapon==HeroWeapon.Grimoire)
        {Box(vh,.17f,.16f,.83f,.84f,cloth);Box(vh,.21f,.20f,.79f,.80f,steel);Box(vh,.24f,.24f,.76f,.78f,cloth);Box(vh,.17f,.16f,.27f,.84f,gold);Box(vh,.48f,.36f,.59f,.60f,gold);}
        else if(weapon==HeroWeapon.Sling)
        {Box(vh,.35f,.13f,.40f,.85f,gold);Box(vh,.65f,.13f,.70f,.85f,gold);Box(vh,.35f,.64f,.70f,.80f,cloth);Box(vh,.44f,.68f,.61f,.75f,steel);}
        else if(weapon==HeroWeapon.Blowgun)
        {Box(vh,.18f,.43f,.84f,.59f,gold);Box(vh,.75f,.42f,.84f,.60f,cloth);Box(vh,.21f,.45f,.72f,.48f,steel);}
        else {Box(vh,.45f,.16f,.53f,.79f,gold);Box(vh,.42f,.75f,.56f,.87f,steel);Box(vh,.45f,.16f,.53f,.31f,cloth);}
    }
    void Box(VertexHelper vh,float x,float y,float xx,float yy,Color tint)
    {
        Rect r=rectTransform.rect;float side=Mathf.Min(r.width,r.height);Vector2 c=r.center;int start=vh.currentVertCount;
        foreach(var p in new[]{new Vector2(x,y),new Vector2(x,yy),new Vector2(xx,yy),new Vector2(xx,y)})vh.AddVert(new Vector3(c.x+(p.x-.5f)*side,c.y+(p.y-.5f)*side),tint,Vector2.zero);
        vh.AddTriangle(start,start+1,start+2);vh.AddTriangle(start,start+2,start+3);
    }
}
