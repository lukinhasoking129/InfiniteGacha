using UnityEngine;
using UnityEngine.UI;

/// Original code-native family icons. Single UI mesh, no cameras/RenderTextures.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class ItemIconGraphic : MaskableGraphic
{
    ItemCollectionKind kind;
    int family,armorFamily,type;
    int illustration;
    static Texture2D atlas;
    static bool atlasLoaded;
    static Texture2D materialAtlas;
    static bool materialAtlasLoaded;
    public static Texture2D Atlas {get {if(!atlasLoaded){atlas=Resources.Load<Texture2D>("UI/ItemIllustrationsV0921");atlasLoaded=true;}return atlas;}}
    public static Texture2D MaterialAtlas {get {if(!materialAtlasLoaded){materialAtlas=Resources.Load<Texture2D>("UI/MaterialIllustrationsV0921");materialAtlasLoaded=true;}return materialAtlas;}}
    Texture2D IllustrationTexture=>illustration>=30?MaterialAtlas:Atlas;
    public override Texture mainTexture=>IllustrationTexture!=null?IllustrationTexture:base.mainTexture;
    Color accent;
    public void Configure(ItemCollectionRow row,Color tint)
    {kind=row.kind;family=row.family;armorFamily=row.armorFamily;type=row.type;accent=tint;int next=Illustration(row);if((illustration>=30)!=(next>=30))SetMaterialDirty();illustration=next;SetVerticesDirty();}
    public static int Illustration(ItemCollectionRow row)
    {
        if(row.kind==ItemCollectionKind.Weapon)
        {
            switch((WeaponFamily)row.family)
            {
                case WeaponFamily.Sword:return 0;case WeaponFamily.Dagger:return 1;case WeaponFamily.Polearm:return 2;
                case WeaponFamily.Axe:return 3;case WeaponFamily.Impact:return row.source is EquipmentInstance e&&e.weapon==HeroWeapon.Warhammer?5:4;
                case WeaponFamily.Bow:return 6;case WeaponFamily.Crossbow:return 7;case WeaponFamily.Staff:return 8;
                case WeaponFamily.Firearm:return 9;case WeaponFamily.Shield:return 10;case WeaponFamily.Thrown:return 11;
                default:return 0;
            }
        }
        if(row.kind==ItemCollectionKind.Armor)return Mathf.Clamp(row.armorFamily+11,12,22);
        if(row.kind==ItemCollectionKind.Cargo)return 23;
        if(row.kind==ItemCollectionKind.Consumable)return 24;
        switch(row.id)
        {
            case "material:Wood":return 25;case "material:RawMeat":return 30;
            case "material:DragonScale":return 31;case "material:LifeTreeWood":return 32;
            case "material:ArcaneFiber":return 33;case "material:essence":case "material:MonsterCore":return 34;
            case "material:AdventStone":return 35;case "material:UncutJewel":return 36;
            case "material:TemperedSteel":case "material:MoonSilver":case "material:StarMetal":return 37;
            case "material:LowFireAttributeStone":return 38;case "material:LowWaterAttributeStone":return 39;
            case "material:LowWindAttributeStone":return 40;case "material:LowEarthAttributeStone":return 41;
            case "material:SpiritStoneBasic":return 42;case "material:AdvancementStoneLow":return 43;
            case "material:EvolutionStoneIntermediate":case "material:AdvancementStoneMid":return 44;
            case "material:AdvancementStoneHigh":case "material:seals":case "material:cores":return 45;
            case "material:regeneration":return 42;
        }
        if(row.type==(int)MaterialStockType.Organic)return 26;
        if(row.type==(int)MaterialStockType.Metal)return 27;
        if(row.type==(int)MaterialStockType.Resource)return 29;
        return 28;
    }
    public static Rect IllustrationUv(int index)
    {
        if(index>=30){int cell=index-30;float insetLeft=index==31?.07f:.01f;return new Rect((cell%4+insetLeft)/4f,(3-cell/4+.01f)/4f,(.99f-insetLeft)/4f,.98f/4f);}
        float left=.015f,right=.015f,bottom=index==23?.065f:.015f,top=index==6?.065f:.015f;
        return new Rect((index%6+left)/6f,(4-index/6+bottom)/5f,(1-left-right)/6f,(1-bottom-top)/5f);
    }
    void PaintedIcon(VertexHelper vh)
    {
        var r=rectTransform.rect;float side=Mathf.Min(r.width,r.height);var c=r.center;var uv=IllustrationUv(illustration);
        vh.AddVert(new Vector3(c.x-side/2,c.y-side/2),Color.white,new Vector2(uv.xMin,uv.yMin));
        vh.AddVert(new Vector3(c.x-side/2,c.y+side/2),Color.white,new Vector2(uv.xMin,uv.yMax));
        vh.AddVert(new Vector3(c.x+side/2,c.y+side/2),Color.white,new Vector2(uv.xMax,uv.yMax));
        vh.AddVert(new Vector3(c.x+side/2,c.y-side/2),Color.white,new Vector2(uv.xMax,uv.yMin));
        vh.AddTriangle(0,1,2);vh.AddTriangle(2,3,0);
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();if(IllustrationTexture!=null){PaintedIcon(vh);return;}Color steel=new Color(.76f,.87f,.93f),leather=new Color(.58f,.37f,.20f);
        if(kind==ItemCollectionKind.Weapon)
        {
            switch((WeaponFamily)family)
            {
                case WeaponFamily.Sword:case WeaponFamily.Dagger:
                    Blade(vh,.5f,.20f,.5f,(WeaponFamily)family==WeaponFamily.Dagger ? .72f : .94f,steel);Line(vh,.31f,.25f,.69f,.25f,.055f,accent);Line(vh,.5f,.08f,.5f,.25f,.09f,leather);break;
                case WeaponFamily.Polearm:
                    Line(vh,.34f,.06f,.63f,.78f,.045f,leather);Poly(vh,steel,new Vector2(.52f,.75f),new Vector2(.65f,.98f),new Vector2(.70f,.78f));break;
                case WeaponFamily.Axe:
                    Line(vh,.42f,.06f,.56f,.9f,.06f,leather);Poly(vh,steel,new Vector2(.48f,.82f),new Vector2(.80f,.91f),new Vector2(.85f,.61f),new Vector2(.53f,.63f));break;
                case WeaponFamily.Impact:
                    Line(vh,.48f,.06f,.48f,.68f,.07f,leather);Box(vh,.25f,.67f,.72f,.89f,steel);Box(vh,.32f,.72f,.64f,.84f,accent);break;
                case WeaponFamily.Bow:
                    Arc(vh,.51f,.51f,.28f,.42f,-85,85,.05f,leather);Line(vh,.54f,.10f,.54f,.92f,.014f,steel);Line(vh,.20f,.48f,.83f,.48f,.025f,steel);break;
                case WeaponFamily.Crossbow:
                    Line(vh,.5f,.08f,.5f,.86f,.13f,leather);Arc(vh,.5f,.60f,.33f,.18f,0,180,.05f,steel);Line(vh,.17f,.60f,.83f,.60f,.012f,steel);break;
                case WeaponFamily.Staff:
                    Line(vh,.43f,.05f,.52f,.78f,.05f,leather);Arc(vh,.54f,.79f,.15f,.15f,0,330,.04f,accent);Diamond(vh,.54f,.8f,.08f,accent);break;
                case WeaponFamily.Firearm:
                    Box(vh,.19f,.57f,.85f,.73f,steel);Poly(vh,leather,new Vector2(.26f,.59f),new Vector2(.44f,.59f),new Vector2(.37f,.21f),new Vector2(.19f,.26f));Box(vh,.61f,.74f,.69f,.80f,accent);break;
                case WeaponFamily.Shield:Shield(vh,accent);break;
                case WeaponFamily.Thrown:Arc(vh,.5f,.5f,.33f,.33f,0,360,.065f,steel);Arc(vh,.5f,.5f,.25f,.25f,0,360,.015f,accent);break;
                default:Diamond(vh,.5f,.5f,.3f,accent);break;
            }
        }
        else if(kind==ItemCollectionKind.Armor)
        {
            Color fabric=armorFamily<4?leather:steel;
            Poly(vh,fabric,new Vector2(.15f,.76f),new Vector2(.35f,.91f),new Vector2(.43f,.81f),new Vector2(.57f,.81f),new Vector2(.65f,.91f),new Vector2(.85f,.76f),new Vector2(.69f,.6f),new Vector2(.67f,.16f),new Vector2(.33f,.16f),new Vector2(.31f,.6f));
            if(armorFamily>=4)for(int i=0;i<4;i++)Line(vh,.34f,.30f+i*.11f,.66f,.30f+i*.11f,.028f,accent);
            else Line(vh,.34f,.32f,.66f,.32f,.045f,accent);
        }
        else if(kind==ItemCollectionKind.Cargo)
        {Box(vh,.24f,.22f,.76f,.72f,leather);Poly(vh,accent,new Vector2(.24f,.72f),new Vector2(.76f,.72f),new Vector2(.5f,.46f));Arc(vh,.5f,.73f,.20f,.14f,0,180,.025f,leather);}
        else if(kind==ItemCollectionKind.Consumable)
        {Box(vh,.41f,.71f,.59f,.92f,leather);Poly(vh,steel,new Vector2(.42f,.76f),new Vector2(.58f,.76f),new Vector2(.76f,.40f),new Vector2(.67f,.16f),new Vector2(.33f,.16f),new Vector2(.24f,.40f));Box(vh,.34f,.23f,.66f,.47f,accent);}
        else if(type==(int)MaterialStockType.Organic)
        {Poly(vh,leather,new Vector2(.15f,.20f),new Vector2(.25f,.86f),new Vector2(.8f,.72f),new Vector2(.72f,.17f));Line(vh,.32f,.25f,.4f,.77f,.03f,accent);Line(vh,.57f,.23f,.64f,.72f,.03f,accent);}
        else if(type==(int)MaterialStockType.Metal)
        {Poly(vh,steel,new Vector2(.14f,.26f),new Vector2(.3f,.74f),new Vector2(.65f,.86f),new Vector2(.86f,.41f),new Vector2(.70f,.18f));Diamond(vh,.5f,.52f,.13f,accent);}
        else if(type==(int)MaterialStockType.Resource)
        {Box(vh,.18f,.22f,.78f,.72f,leather);Line(vh,.18f,.32f,.78f,.65f,.035f,accent);Line(vh,.18f,.65f,.78f,.32f,.035f,accent);}
        else {Diamond(vh,.5f,.52f,.35f,accent);Line(vh,.5f,.18f,.5f,.85f,.025f,steel);}
    }
    void Shield(VertexHelper v,Color c)=>Poly(v,c,new Vector2(.22f,.85f),new Vector2(.78f,.85f),new Vector2(.72f,.35f),new Vector2(.5f,.10f),new Vector2(.28f,.35f));
    void Blade(VertexHelper v,float x,float y,float tx,float ty,Color c)
    {Poly(v,c,new Vector2(x-.045f,y),new Vector2(x-.035f,ty-.12f),new Vector2(tx,ty),new Vector2(x+.045f,ty-.12f),new Vector2(x+.045f,y));}
    void Box(VertexHelper v,float x,float y,float xx,float yy,Color c)=>Poly(v,c,new Vector2(x,y),new Vector2(xx,y),new Vector2(xx,yy),new Vector2(x,yy));
    void Diamond(VertexHelper v,float x,float y,float r,Color c)=>Poly(v,c,new Vector2(x-r,y),new Vector2(x,y+r),new Vector2(x+r,y),new Vector2(x,y-r));
    void Arc(VertexHelper v,float x,float y,float rx,float ry,float a,float b,float w,Color c)
    {for(int i=0;i<24;i++){float t=Mathf.Lerp(a,b,i/24f)*Mathf.Deg2Rad,u=Mathf.Lerp(a,b,(i+1)/24f)*Mathf.Deg2Rad;Line(v,x+Mathf.Cos(t)*rx,y+Mathf.Sin(t)*ry,x+Mathf.Cos(u)*rx,y+Mathf.Sin(u)*ry,w,c);}}
    void Line(VertexHelper v,float x,float y,float xx,float yy,float width,Color c)
    {var d=new Vector2(xx-x,yy-y).normalized;var n=new Vector2(-d.y,d.x)*width*.5f;Poly(v,c,new Vector2(x,y)+n,new Vector2(xx,yy)+n,new Vector2(xx,yy)-n,new Vector2(x,y)-n);}
    void Poly(VertexHelper v,Color c,params Vector2[] points)
    {int start=v.currentVertCount;Rect r=rectTransform.rect;foreach(var point in points)v.AddVert(new Vector3(r.xMin+point.x*r.width,r.yMin+point.y*r.height),c,Vector2.zero);
        for(int i=1;i<points.Length-1;i++)v.AddTriangle(start,start+i,start+i+1);}
}
