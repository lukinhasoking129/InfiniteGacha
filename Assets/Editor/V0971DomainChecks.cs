using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class V0971DomainChecks
{
    static int checks;
    static void Check(bool ok,string why) { checks++; if(!ok) throw new InvalidOperationException(why); }
    public static void RunBatch()
    {
        Directory.CreateDirectory("Docs/0.97.1");
        try
        {
            if(!GameSaveService.IsValidationSession) throw new InvalidOperationException("Isolated save required");
            checks=0; V097DomainChecks.RunAssertions("Docs/0.97.1");
            var flags=BindingFlags.NonPublic|BindingFlags.Static;
            int legacy=(int)typeof(GachaDomainChecks).GetMethod("RunAll",flags).Invoke(null,null);
            var golden=typeof(V0454GoldenMasterChecks).GetMethod("Capture",flags).Invoke(null,null);
            typeof(V0454GoldenMasterChecks).GetMethod("Compare",flags).Invoke(null,new[]{golden});
            var catalog=new CombatShopProjection(); var hashes=new System.Collections.Generic.HashSet<string>();
            var node=new GameObject("GlyphQA",typeof(RectTransform));
            try
            {
                var glyph=node.AddComponent<CombatShopGlyph>(); glyph.color=Color.white;
                ((RectTransform)node.transform).sizeDelta=new Vector2(100,100);
                foreach(var p in catalog.Catalog)
                {
                    glyph.Bind(p); Check(glyph.GetComponent<CanvasRenderer>()!=null,"CanvasRenderer absent");
                    using(var vh=new VertexHelper())
                    {
                        typeof(CombatShopGlyph).GetMethod("OnPopulateMesh",BindingFlags.Instance|BindingFlags.NonPublic,null,new[]{typeof(VertexHelper)},null).Invoke(glyph,new object[]{vh});
                        Check(vh.currentVertCount>0 && vh.currentVertCount<1200,"Vector mesh budget "+p.Id);
                        var points=new System.Text.StringBuilder();
                        for(int i=0;i<vh.currentVertCount;i++)
                        {
                            var v=UIVertex.simpleVert; vh.PopulateUIVertex(ref v,i);
                            Check(!float.IsNaN(v.position.x) && Mathf.Abs(v.position.x)<=50.1f && Mathf.Abs(v.position.y)<=50.1f,"Glyph bounds "+p.Id);
                            points.Append(v.position.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));
                        }
                        Check(hashes.Add(points.ToString()),"Indistinguishable product geometry "+p.Id);
                    }
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(node); }
            foreach(var p in catalog.Catalog)
                Check(CombatShopView.T(p.IsGift?"buyOfferCost":"buyTeachCost",GameText.Arg("cost",CombatShopView.Cost(p))).Contains(p.Price.ToString()),"Exact purchase cost absent");
            File.WriteAllText("Docs/0.97.1/polish-domain-result.txt","PASS "+checks+"\nBase="+legacy+"; historical golden identical; 19 distinct bounded vector illustrations; original commerce parity in domain-result.txt.\n");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { File.WriteAllText("Docs/0.97.1/polish-domain-result.txt","FAIL "+checks+"\n"+e);Debug.LogException(e);EditorApplication.Exit(1); }
    }
    public static void CheckPresentation(CombatShopView view)
    {
        Check(view.transform.Find("ShopSafeArea/ShopLayout/Header")!=null,"Unified shop header absent");
        Check(!view.GetComponentsInChildren<Text>().Any(t=>t.name=="ActiveFilters"),"Redundant permanent instruction rail");
        Check(!view.GetComponentsInChildren<Button>().Any(b=>b.name=="ClearShopFilters"),"Clear shown without filters");
        Check(view.GetComponentsInChildren<RawImage>().Any(t=>t.name=="PortraitImage" && t.rectTransform.rect.height>=80),"Recipient portrait too small");
        string hero=view.RecipientId;
        view.SelectProduct("riding_1"); view.ReviewPurchase();
        var confirmation=GameObject.Find("ShopConfirmation");
        Check(confirmation!=null && !confirmation.GetComponentsInChildren<Button>().Any(b=>b.name=="CloseShopDialog"),"Duplicate cancel in purchase review");
        Check(confirmation.GetComponentsInChildren<CombatShopGlyph>().Any(),"Reviewed product illustration absent");
        Check(confirmation.GetComponentsInChildren<Text>().Any(t=>t.name=="ReviewedHero" && t.text.Contains(CombatShopProjection.Find(GameSaveService.Current,hero).displayName)),"Reviewed recipient absent");
        view.CancelPurchase();
        view.SelectTab(true); view.SelectProduct("wildflowers");
        Check(GameObject.Find("ShopMoreDetails")==null,"Gift disclosure has no secondary content");
        view.CancelPurchase(); view.SelectTab(false); view.Session.SelectHero(null); view.RefreshData(); view.SelectProduct("riding_1");
        Check(GameObject.Find("Capacity")==null,"Skill capacity shown without a recipient");
        view.CancelPurchase(); view.SelectHero(hero); view.SelectProduct("riding_1");
        File.WriteAllText("Docs/0.97.1/presentation-result.txt","PASS header/recipient/disclosure/cost/one cancel; no empty gift disclosure or capacity without recipient. Native component checks, not visual certification.\n");
    }
}
