using UnityEngine;
using UnityEngine.UI;

/// Original vector illustrations. No third-party art, textures, models or RTs.
[RequireComponent(typeof(RectTransform), typeof(CanvasRenderer))]
public sealed class CombatShopGlyph : MaskableGraphic
{
    public int Variant; public bool Gift;
    public void Bind(CombatShopProduct product)
    {
        bool gift=product.IsGift; int variant=gift ? GiftIndex(product.Id) : CombatShopRules.All.IndexOfBook(product.Id);
        if(Gift==gift && Variant==variant) return; Gift=gift; Variant=variant; SetVerticesDirty();
    }
    static int GiftIndex(string id)
    { for(int i=0;i<CombatShopRules.Gifts.Count;i++) if(CombatShopRules.Gifts[i].id==id) return i; return 0; }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var m=new CombatShopIconMesh(vh,rectTransform.rect);
        Color ink=new Color(.04f,.07f,.11f), paper=new Color(.87f,.86f,.76f), gold=new Color(.91f,.72f,.42f);
        if(Gift) DrawGift(m,Variant,color,paper,gold,ink);
        else
        {
            m.Polygon(Color.Lerp(ink,color,.42f),new Vector2(.15f,.12f),new Vector2(.82f,.08f),new Vector2(.89f,.84f),new Vector2(.23f,.92f));
            m.Line(.22f,.15f,.29f,.84f,.055f,gold); m.Line(.29f,.86f,.83f,.79f,.035f,paper); m.Line(.25f,.12f,.78f,.10f,.028f,paper);
            DrawBook(m,Variant,paper,ink,gold); m.Line(.36f,.24f,.74f,.20f,.02f,gold);
        }
    }
    static void DrawBook(CombatShopIconMesh m,int n,Color c,Color ink,Color gold)
    {
        switch(n)
        {
            case 0: // Horse profile.
                m.Polygon(c,new Vector2(.42f,.35f),new Vector2(.45f,.62f),new Vector2(.54f,.72f),new Vector2(.52f,.81f),new Vector2(.64f,.76f),new Vector2(.71f,.66f),new Vector2(.78f,.52f),new Vector2(.67f,.48f),new Vector2(.59f,.55f),new Vector2(.66f,.35f)); m.Disc(.64f,.65f,.018f,ink); break;
            case 1: // First aid.
                m.Quad(.39f,.40f,.35f,.31f,ink); m.Quad(.52f,.43f,.09f,.25f,c); m.Quad(.44f,.51f,.25f,.09f,c); break;
            case 2: // Folded map and route.
                m.Polygon(c,new Vector2(.36f,.40f),new Vector2(.49f,.36f),new Vector2(.61f,.42f),new Vector2(.75f,.37f),new Vector2(.74f,.70f),new Vector2(.61f,.75f),new Vector2(.49f,.68f),new Vector2(.36f,.73f));
                m.Line(.49f,.39f,.49f,.67f,.015f,ink); m.Line(.61f,.43f,.61f,.71f,.015f,ink); m.Disc(.64f,.58f,.04f,gold); m.Line(.43f,.49f,.62f,.57f,.024f,ink); break;
            case 3: // Swimmer.
                m.Disc(.68f,.67f,.055f,c); m.Line(.46f,.53f,.64f,.63f,.065f,c); m.Line(.45f,.55f,.51f,.70f,.05f,c); m.Line(.51f,.70f,.63f,.73f,.05f,c);
                for(int j=0;j<2;j++) for(int i=0;i<4;i++) m.Line(.35f+i*.1f,.4f+j*.1f,.45f+i*.1f,.4f+j*.1f+(i%2==0?.03f:-.03f),.022f,c); break;
            case 4: // Cooking pot.
                m.Polygon(c,new Vector2(.36f,.56f),new Vector2(.75f,.56f),new Vector2(.68f,.38f),new Vector2(.43f,.38f)); m.Line(.34f,.59f,.77f,.59f,.035f,gold); m.Line(.45f,.65f,.48f,.74f,.02f,c); m.Line(.61f,.65f,.64f,.75f,.02f,c); break;
            case 5: // Signalling hand.
                m.Quad(.46f,.37f,.21f,.20f,c); for(int i=0;i<4;i++) m.Line(.46f+i*.065f,.54f,.44f+i*.075f,.73f-Mathf.Abs(i-1)*.04f,.04f,c); m.Line(.46f,.41f,.36f,.54f,.05f,c); break;
            case 6: // Rope knot.
                m.Ring(.50f,.55f,.13f,.035f,c); m.Ring(.64f,.55f,.13f,.035f,gold); m.Line(.39f,.45f,.34f,.36f,.034f,c); m.Line(.74f,.65f,.80f,.72f,.034f,gold); break;
            case 7: // Balanced scales.
                m.Line(.57f,.36f,.57f,.74f,.035f,c); m.Line(.37f,.63f,.77f,.63f,.035f,c);
                m.Polygon(gold,new Vector2(.34f,.46f),new Vector2(.48f,.46f),new Vector2(.41f,.57f)); m.Polygon(gold,new Vector2(.65f,.46f),new Vector2(.79f,.46f),new Vector2(.72f,.57f)); m.Line(.46f,.35f,.68f,.35f,.03f,c); break;
            case 8: // Shield and pulse.
                m.Polygon(c,new Vector2(.38f,.70f),new Vector2(.74f,.70f),new Vector2(.71f,.46f),new Vector2(.56f,.34f),new Vector2(.41f,.46f));
                m.Line(.44f,.55f,.53f,.55f,.025f,ink); m.Line(.53f,.55f,.56f,.62f,.025f,ink); m.Line(.56f,.62f,.60f,.49f,.025f,ink); m.Line(.60f,.49f,.68f,.56f,.025f,ink); break;
            case 9: // Arrow and target.
                m.Ring(.62f,.56f,.15f,.025f,c); m.Ring(.62f,.56f,.08f,.025f,c); m.Line(.37f,.35f,.69f,.65f,.035f,gold); m.Polygon(gold,new Vector2(.69f,.65f),new Vector2(.64f,.56f),new Vector2(.59f,.65f)); break;
            default: // Pick and ore.
                m.Line(.48f,.34f,.65f,.70f,.05f,gold); m.Line(.43f,.72f,.76f,.62f,.05f,c); m.Polygon(c,new Vector2(.35f,.34f),new Vector2(.37f,.47f),new Vector2(.48f,.50f),new Vector2(.56f,.34f)); break;
        }
    }
    static void DrawGift(CombatShopIconMesh m,int n,Color c,Color paper,Color gold,Color ink)
    {
        switch(n)
        {
            case 0: // Flower bouquet.
                m.Polygon(paper,new Vector2(.47f,.10f),new Vector2(.76f,.43f),new Vector2(.29f,.48f));
                for(int i=0;i<3;i++) { float x=.31f+i*.19f,y=.62f+(i%2)*.14f; m.Line(.5f,.23f,x,y,.025f,new Color(.35f,.64f,.50f));
                    for(int p=0;p<5;p++) { float a=p*Mathf.PI*.4f; m.Disc(x+Mathf.Cos(a)*.075f,y+Mathf.Sin(a)*.075f,.068f,c); } m.Disc(x,y,.04f,gold); }
                m.Line(.41f,.30f,.63f,.28f,.04f,gold); break;
            case 1: // Meal platter.
                m.Disc(.50f,.32f,.32f,paper); m.Disc(.50f,.33f,.25f,gold); m.Polygon(c,new Vector2(.24f,.37f),new Vector2(.29f,.60f),new Vector2(.48f,.72f),new Vector2(.68f,.62f),new Vector2(.77f,.38f)); m.Disc(.5f,.76f,.035f,gold); m.Line(.27f,.42f,.72f,.42f,.025f,gold); break;
            case 2: // Field journal.
                m.Quad(.23f,.12f,.55f,.77f,c); m.Quad(.23f,.12f,.06f,.77f,gold); m.Quad(.36f,.52f,.31f,.21f,paper); m.Line(.41f,.65f,.61f,.65f,.018f,ink); m.Line(.41f,.59f,.56f,.59f,.018f,ink); m.Quad(.61f,.08f,.06f,.31f,gold); break;
            case 3: // Care case and brush.
                m.Quad(.17f,.20f,.60f,.39f,c); m.Quad(.23f,.60f,.47f,.08f,gold); m.Ring(.47f,.65f,.11f,.04f,gold); m.Line(.71f,.23f,.83f,.70f,.055f,paper); m.Quad(.74f,.68f,.17f,.16f,gold); break;
            case 4: // Brooch.
                m.Ring(.50f,.50f,.29f,.06f,gold); m.Polygon(c,new Vector2(.5f,.77f),new Vector2(.70f,.50f),new Vector2(.5f,.24f),new Vector2(.30f,.50f)); m.Line(.40f,.55f,.52f,.69f,.03f,paper); break;
            case 5: // Compass.
                m.Ring(.50f,.49f,.32f,.045f,gold); m.Ring(.50f,.85f,.055f,.025f,gold); m.Polygon(c,new Vector2(.39f,.42f),new Vector2(.63f,.76f),new Vector2(.59f,.54f)); m.Polygon(paper,new Vector2(.39f,.42f),new Vector2(.36f,.22f),new Vector2(.59f,.54f)); break;
            case 6: // Artisan hammer and wrench, distinct from care kit.
                m.Line(.27f,.15f,.65f,.76f,.085f,c); m.Polygon(gold,new Vector2(.43f,.76f),new Vector2(.60f,.92f),new Vector2(.84f,.69f),new Vector2(.68f,.55f)); m.Line(.74f,.14f,.37f,.71f,.055f,paper); m.Ring(.33f,.75f,.105f,.045f,paper); break;
            default: // Pendant.
                m.Line(.23f,.91f,.43f,.54f,.025f,gold); m.Line(.77f,.91f,.57f,.54f,.025f,gold); m.Polygon(gold,new Vector2(.5f,.63f),new Vector2(.72f,.35f),new Vector2(.5f,.10f),new Vector2(.28f,.35f)); m.Polygon(c,new Vector2(.5f,.52f),new Vector2(.62f,.35f),new Vector2(.5f,.21f),new Vector2(.38f,.35f)); break;
        }
    }
}
public static class CombatShopGlyphCatalog
{
    public static int IndexOfBook(this System.Collections.Generic.IReadOnlyList<CombatShopBook> books,string id)
    { for(int i=0;i<books.Count;i++) if(books[i].id==id) return i; return 0; }
}
