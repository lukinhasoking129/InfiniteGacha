using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class V092PlayModeChecks
{
    static void Capture(GachaUI ui,string state)
    {
        if(!SessionState.GetBool(Graphics,false))return;
        foreach(string locale in new[]{"pt-BR","en",GameText.PseudoLocale})
            foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2340,1080),new Vector2Int(2556,1179),new Vector2Int(2360,1640)})
                CaptureAt(ui,state,locale,size);
    }
    static void CaptureAt(GachaUI ui,string state,string locale,Vector2Int size)
    {
        GameText.SetLocale(locale,false);var view=ui.NavigationUI.ItemCollection;var canvas=ui.gemsText.GetComponentInParent<Canvas>();
        var mode=canvas.renderMode;var previous=canvas.worldCamera;float distance=canvas.planeDistance;bool oldTouch=GameInput.ForceTouchForTests;
        var active=RenderTexture.active;var node=new GameObject("ItemsAcceptanceCamera");var camera=node.AddComponent<Camera>();
        var target=new RenderTexture(size.x,size.y,24);var frame=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
        try
        {
            GameInput.ForceTouchForTests=size.x==2340||size.x==2556||size.x==2360;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;Canvas.ForceUpdateCanvases();view.RebuildLayoutNow();
            // Locale changes intentionally close transient dialogs; reopen the requested state.
            if(state=="Filters")view.OpenFilters();if(state=="Personalization")view.OpenView();
            if(state=="Comparison")view.Preview(GameSaveService.Current.heroes[0],GameSaveService.Current.equipmentInventory[3],EquipmentSlot.MainHand);
            if(state=="MaterialUses"&&view.Selected?.source is MaterialStockEntry material)view.OpenMaterialUses(material);
            Canvas.ForceUpdateCanvases();ValidateText(view);
            if(IsPolish&&state=="Equipment"&&locale=="pt-BR"&&size.x==1920)
            {
                var diagnostic=new System.Collections.Generic.List<string>{"atlas="+ItemIconGraphic.Atlas.format};
                foreach(var rect in view.GetComponentsInChildren<RectTransform>())
                    if(rect.name=="ItemsHeading"||rect.name=="ItemTools"||rect.name=="ItemSearch"||rect.name=="ItemBody"||rect.name=="ItemSummaryScroll")
                        diagnostic.Add(rect.name+" size="+rect.rect.size+" min="+LayoutUtility.GetMinHeight(rect)+" preferred="+LayoutUtility.GetPreferredHeight(rect)+" flex="+LayoutUtility.GetFlexibleHeight(rect));
                Directory.CreateDirectory(OutputFolder);File.WriteAllLines(OutputFolder+"/render-diagnostic.txt",diagnostic);
            }
            camera.Render();RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,size.x,size.y),0,0);frame.Apply();
            Directory.CreateDirectory(OutputFolder+"/Captures");File.WriteAllBytes(OutputFolder+"/Captures/"+state+"-"+locale+"-"+size.x+"x"+size.y+".png",frame.EncodeToPNG());
        }
        finally
        {
            GameInput.ForceTouchForTests=oldTouch;canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;RenderTexture.active=active;
            camera.targetTexture=null;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(frame);UnityEngine.Object.DestroyImmediate(node);view.RebuildLayoutNow();
        }
    }
    static void ValidateText(ItemInventoryView view)
    {
        foreach(var text in view.GetComponentsInChildren<Text>())
        {
            if(string.IsNullOrEmpty(text.text))continue;
            float required=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(text.rectTransform.rect.size))/text.pixelsPerUnit;
            Check(required<=text.rectTransform.rect.height+2,"Truncated "+text.name+" "+GameText.Locale);
        }
        foreach(var button in view.GetComponentsInChildren<Button>())Check(((RectTransform)button.transform).rect.height>=48,"Touch target "+button.name);
        // Sibling toolbar/body rectangles must not overlap (children are intentionally nested).
        var layout=view.transform.Find("ItemSafeArea/ItemsCollectionLayout");if(layout==null)return;
        Rect previous=new Rect();bool first=true;
        foreach(Transform child in layout)
        {if(!child.gameObject.activeSelf)continue;var r=(RectTransform)child;var corners=new Vector3[4];r.GetWorldCorners(corners);var bounds=new Rect(corners[0],corners[2]-corners[0]);
            if(!first)Check(!previous.Overlaps(bounds,true),"Overlapping layout rows "+child.name);previous=bounds;first=false;}
    }
}
