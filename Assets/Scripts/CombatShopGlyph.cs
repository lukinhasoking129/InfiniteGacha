using UnityEngine;
using UnityEngine.UI;

/// Original vector glyphs. No third-party art, textures, models or RenderTextures.
[RequireComponent(typeof(RectTransform), typeof(CanvasRenderer))]
public sealed class CombatShopGlyph : MaskableGraphic
{
    public int Variant;
    public bool Gift;
    public void Bind(CombatShopProduct product)
    {
        bool gift = product.IsGift; int variant = gift ? (int)product.Gift.theme : CombatShopRules.All.IndexOfBook(product.Id);
        if (Gift == gift && Variant == variant) return;
        Gift = gift; Variant = variant; SetVerticesDirty();
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect;
        void Quad(float x, float y, float w, float h, Color c)
        {
            int start = vh.currentVertCount; var v = UIVertex.simpleVert; v.color = c;
            v.position = new Vector3(r.xMin + x * r.width, r.yMin + y * r.height); vh.AddVert(v);
            v.position = new Vector3(r.xMin + x * r.width, r.yMin + (y + h) * r.height); vh.AddVert(v);
            v.position = new Vector3(r.xMin + (x + w) * r.width, r.yMin + (y + h) * r.height); vh.AddVert(v);
            v.position = new Vector3(r.xMin + (x + w) * r.width, r.yMin + y * r.height); vh.AddVert(v);
            vh.AddTriangle(start, start + 1, start + 2); vh.AddTriangle(start, start + 2, start + 3);
        }
        if (Gift)
        {
            Quad(.16f, .12f, .68f, .53f, color); Quad(.10f, .65f, .80f, .12f, color);
            Quad(.45f, .12f, .10f, .65f, new Color(.08f, .12f, .19f));
            // Theme-specific ribbon/contents silhouette.
            for (int i = 0; i <= Variant % 4; i++) Quad(.22f + .14f * i, .80f, .09f, .12f, color);
            if (Variant >= 4) Quad(.24f, .30f, .50f, .07f, new Color(.08f, .12f, .19f));
        }
        else
        {
            Quad(.12f, .10f, .76f, .78f, Color.Lerp(new Color(.05f, .1f, .15f), color, .27f)); Quad(.19f, .16f, .05f, .66f, color);
            // Discipline symbols: distinct silhouettes, not just a different tint.
            switch (Variant)
            {
                case 0: // Hoof / mobility.
                    Quad(.34f, .30f, .09f, .36f, color); Quad(.66f, .30f, .09f, .36f, color); Quad(.36f, .64f, .37f, .09f, color); break;
                case 1: // First aid cross.
                    Quad(.49f, .28f, .11f, .43f, color); Quad(.34f, .44f, .42f, .11f, color); break;
                case 2: // Map coordinates.
                    Quad(.35f, .27f, .38f, .05f, color); Quad(.35f, .27f, .05f, .43f, color); Quad(.49f, .40f, .25f, .07f, color); Quad(.66f, .41f, .07f, .27f, color); break;
                case 3: // Water lanes.
                    for (int i = 0; i < 3; i++) Quad(.32f + i * .04f, .31f + i * .14f, .39f, .05f, color); break;
                case 4: // Bowl / cooking.
                    Quad(.34f, .34f, .42f, .07f, color); Quad(.40f, .27f, .30f, .07f, color); Quad(.43f, .54f, .06f, .15f, color); Quad(.60f, .51f, .06f, .17f, color); break;
                case 5: // Raised fingers / signals.
                    for (int i = 0; i < 3; i++) Quad(.36f + i * .13f, .35f, .08f, .22f + i * .07f, color); Quad(.36f, .28f, .34f, .10f, color); break;
                case 6: // Interlinked rope.
                    Quad(.34f, .43f, .20f, .07f, color); Quad(.51f, .43f, .07f, .21f, color); Quad(.51f, .59f, .22f, .07f, color); Quad(.34f, .28f, .07f, .22f, color); break;
                case 7: // Centered balance / composure.
                    Quad(.52f, .27f, .06f, .44f, color); Quad(.34f, .53f, .42f, .06f, color); Quad(.33f, .40f, .17f, .06f, color); Quad(.60f, .40f, .17f, .06f, color); break;
                case 8: // Shield / pain resistance.
                    Quad(.35f, .40f, .40f, .28f, color); Quad(.41f, .32f, .28f, .08f, color); Quad(.48f, .26f, .14f, .07f, color); break;
                case 9: // Target / hunting.
                    Quad(.35f, .31f, .39f, .05f, color); Quad(.35f, .64f, .39f, .05f, color); Quad(.35f, .31f, .05f, .37f, color); Quad(.69f, .31f, .05f, .37f, color); Quad(.52f, .47f, .06f, .06f, color); break;
                default: // Pick / gathering.
                    Quad(.51f, .27f, .07f, .43f, color); Quad(.32f, .65f, .43f, .07f, color); Quad(.69f, .54f, .06f, .12f, color); break;
            }
        }
    }
}
public static class CombatShopGlyphCatalog
{
    public static int IndexOfBook(this System.Collections.Generic.IReadOnlyList<CombatShopBook> books, string id)
    { for (int i = 0; i < books.Count; i++) if (books[i].id == id) return i; return 0; }
}
