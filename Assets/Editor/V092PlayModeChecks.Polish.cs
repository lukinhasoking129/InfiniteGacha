using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V092PlayModeChecks
{
    static bool IsPolish=>SessionState.GetBool("V092.Polish",false);
    static string OutputFolder=>IsPolish?"Docs/0.92.1":"Docs/0.92.0";
    public static void RunPolishHeadlessBatch(){SessionState.SetBool("V092.Polish",true);Begin(false);}
    public static void RunPolishBatch(){SessionState.SetBool("V092.Polish",true);Begin(true);}
    static void ValidatePolish(ItemInventoryView view)
    {
        ValidateNativeNavigationCleanup();
        Check(ItemIconGraphic.Atlas!=null,"Painted atlas not in Resources");
        var importer=AssetImporter.GetAtPath("Assets/Resources/UI/ItemIllustrationsV0921.png") as TextureImporter;
        Check(importer!=null&&importer.DoesSourceTextureHaveAlpha()&&!importer.isReadable,"Atlas transparency/readability");
        Check(ItemIconGraphic.Atlas.format!=TextureFormat.Alpha8,"Atlas lost painted RGB");
        var originalOrder=view.Preferences.equipment.order;
        view.Preferences.equipment.order=ItemCollectionOrder.Durability;view.RefreshData();
        view.SelectId("equipment:items92_1");view.RebuildLayoutNow();Canvas.ForceUpdateCanvases();
        Check(view.GetComponentsInChildren<Transform>(true).All(t=>t.name!="__VisibleFrame"&&t.name!="__ActionAccent"),"Global chrome invaded inventory");
        var selected=view.GetComponentsInChildren<ItemCollectionCell>().Single(c=>c.name=="ItemCell_equipment:items92_1");
        Check(selected.GetComponent<Outline>().enabled,"Selected cell not distinguished");
        Check(view.GetComponentsInChildren<ItemCollectionCell>().Count(c=>c.GetComponent<Outline>().enabled)==1,"Multiple selected frames");
        float height=((RectTransform)selected.transform).rect.height;
        var item=GameSaveService.Current.equipmentInventory[1];string original=item.displayName;
        item.displayName=new string('M',260)+" «Nome completo muito longo»";
        view.RefreshData();view.RebuildLayoutNow();Canvas.ForceUpdateCanvases();
        selected=view.GetComponentsInChildren<ItemCollectionCell>().Single(c=>c.name=="ItemCell_equipment:items92_1");
        Check(Mathf.Abs(((RectTransform)selected.transform).rect.height-height)<.1f,"One outlier inflated all cells");
        Check(view.Selected.name==item.displayName,"Full identity lost");
        Check(selected.GetComponentsInChildren<Text>().Single(t=>t.name=="ItemName").text.EndsWith("…"),"Long grid label not explicitly abbreviated");
        item.displayName=original;view.RefreshData();view.RebuildLayoutNow();Canvas.ForceUpdateCanvases();
        var button=GameObject.Find("ItemFullDetails").GetComponent<Button>();var footer=button.transform.parent as RectTransform;
        var scroller=footer.parent.GetComponentsInChildren<ScrollRect>().Single(s=>s.name=="ItemSummaryScroll");
        Check(!footer.IsChildOf(scroller.content),"Primary action scrolls away with summary");
        Check(view.GetComponentsInChildren<Text>().All(t=>!t.text.Contains("Equipe 1 · Equipe 1")),"Duplicated team label");
        Check(!GameObject.Find("ItemScopes"),"Third permanent control band remains");
        Check(Mathf.Abs(GameObject.Find("ItemTools").GetComponent<LayoutElement>().minHeight-GameObject.Find("ItemFilters").GetComponent<LayoutElement>().minHeight)<.1f,"Stale creation-scale toolbar minimum");
        Check(view.GetComponentsInChildren<ItemIconGraphic>().All(g=>g.mainTexture==ItemIconGraphic.Atlas),"Icons do not share atlas");
        Check(view.GetComponentsInChildren<ItemCollectionCell>().All(c=>c.GetComponent<CanvasRenderer>()!=null),"Pooled cell lacks renderer");
        view.Preferences.equipment.order=originalOrder;view.RefreshData();view.RebuildLayoutNow();
        var save=GameSaveService.Current;int font=save.accessibilityFontPercent;string locale=GameText.Locale;
        try
        {
            PlayerAccessibility.SetFontPercent(150);GameText.SetLocale(GameText.PseudoLocale,false);view.RebuildLayoutNow();
            view.GetComponentInParent<Canvas>().GetComponent<LocalizedCanvas>().Refresh(true);
            Check(GameObject.Find("ItemsScrollUp").GetComponentInChildren<Text>().text=="↑","Symbol was pseudo-translated");
            Check(view.GetComponentsInChildren<ItemCollectionCell>().First().GetComponentsInChildren<Text>().Single(t=>t.name=="ItemName").fontSize==Mathf.RoundToInt(21*1.5f),"Owned UI font scaled twice");
        }
        finally{PlayerAccessibility.SetFontPercent(font);GameText.SetLocale(locale,false);view.RebuildLayoutNow();}
        Check(GameObject.Find("SelectedName").GetComponent<Text>().fontSize==Mathf.RoundToInt(21*font/100f)+2,"Summary font did not restore through settings");
        Check(GameObject.Find("CompareItem").GetComponentInChildren<Text>().fontSize==Mathf.RoundToInt(21*font/100f),"Primary action font did not restore through settings");
    }
    static void ValidateNativeNavigationCleanup()
    {
        var field=typeof(TacticalNavMeshRuntime).GetField("active",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
        var prior=field.GetValue(null);GameObject oldRoot=null,newRoot=null;
        try
        {
            Check(Application.isPlaying&&prior==null,"Native navigation lifecycle requires isolated PlayMode");
            oldRoot=new GameObject("InventoryRegression_OldNavigation");oldRoot.AddComponent<TacticalNavMeshRuntime>();
            newRoot=new GameObject("InventoryRegression_ActiveNavigation");var replacement=newRoot.AddComponent<TacticalNavMeshRuntime>();
            field.SetValue(null,replacement);
            UnityEngine.Object.DestroyImmediate(oldRoot);oldRoot=null;
            Check(ReferenceEquals(field.GetValue(null),replacement),"Native old surface cleared replacement");
            UnityEngine.Object.DestroyImmediate(newRoot);newRoot=null;
            Check(field.GetValue(null)==null&&!TacticalNavMeshRuntime.ActiveReady,"Native active surface did not clear on destruction");
        }
        finally
        {
            if(oldRoot!=null)UnityEngine.Object.DestroyImmediate(oldRoot);
            if(newRoot!=null)UnityEngine.Object.DestroyImmediate(newRoot);
            field.SetValue(null,prior);
        }
    }
}
