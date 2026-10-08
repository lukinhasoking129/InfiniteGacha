using System;
using UnityEngine;
using UnityEngine.UI;

/// Geometry/text measurements only. A null-device run does NOT produce or certify images.
public static class V0961LayoutChecks
{
    public static int Validate(GachaUI owner)
    {
        int checks=0;var canvas=owner.gemsText.GetComponentInParent<Canvas>();var hud=owner.NavigationUI.BaseHud;
        var scaler=canvas.GetComponent<CanvasScaler>();bool enabled=scaler.enabled,touch=GameInput.ForceTouchForTests;
        float scale=canvas.scaleFactor,distance=canvas.planeDistance;var mode=canvas.renderMode;var camera=canvas.worldCamera;
        string locale=GameText.Locale;int font=GameSaveService.Current.accessibilityFontPercent;
        var node=new GameObject("HudGeometryOnlyCamera");var geometryCamera=node.AddComponent<Camera>();
        RenderTexture descriptor=null;
        try
        {
            canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=geometryCamera;canvas.planeDistance=1;scaler.enabled=false;
            foreach(var size in new[]{new Vector2Int(1366,768),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2340,1080),new Vector2Int(2360,1640)})
            {
                // The descriptor sets the Canvas viewport. Never Create(), Render() or ReadPixels().
                descriptor=new RenderTexture(size.x,size.y,0);geometryCamera.targetTexture=descriptor;
                GameInput.ForceTouchForTests=size.x==2340||size.x==2360;
                canvas.scaleFactor=Mathf.Pow(size.x/scaler.referenceResolution.x,1-scaler.matchWidthOrHeight)*Mathf.Pow(size.y/scaler.referenceResolution.y,scaler.matchWidthOrHeight);
                foreach(int percent in new[]{100,150}) foreach(string language in new[]{"pt-BR","en",GameText.PseudoLocale})
                {
                    GameSaveService.Current.accessibilityFontPercent=percent;GameText.SetLocale(language,false);
                    Canvas.ForceUpdateCanvases();hud.Layout();Canvas.ForceUpdateCanvases();
                    foreach(var text in hud.GetComponentsInChildren<Text>())
                    {
                        if(string.IsNullOrEmpty(text.text))continue;
                        float required=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(text.rectTransform.rect.size))/text.pixelsPerUnit;
                        checks++;if(required>text.rectTransform.rect.height+2)throw new Exception("Layout truncation: "+text.transform.parent.name+" "+size+" "+language+" "+percent+" required="+required+" available="+text.rectTransform.rect.height);
                    }
                    foreach(var button in hud.GetComponentsInChildren<Button>())
                    {
                        checks++;if(((RectTransform)button.transform).rect.height<48)throw new Exception("Small HUD target "+button.name);
                    }
                }
                geometryCamera.targetTexture=null;UnityEngine.Object.DestroyImmediate(descriptor);descriptor=null;
            }
        }
        finally
        {
            geometryCamera.targetTexture=null;if(descriptor!=null)UnityEngine.Object.DestroyImmediate(descriptor);UnityEngine.Object.DestroyImmediate(node);
            canvas.renderMode=mode;canvas.worldCamera=camera;canvas.planeDistance=distance;canvas.scaleFactor=scale;scaler.enabled=enabled;
            GameInput.ForceTouchForTests=touch;GameSaveService.Current.accessibilityFontPercent=font;GameText.SetLocale(locale,false);hud.Layout();Canvas.ForceUpdateCanvases();
        }
        return checks;
    }
}
