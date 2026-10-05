using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class V087PlayModeChecks
{
    static void Capture(GachaUI ui,string name)
    {
        if(!SessionState.GetBool(Graphics,false))return;
        string folder="Docs/0.87.0/Captures";Directory.CreateDirectory(folder);
        foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2520,1080),new Vector2Int(2556,1179)})
        {
            var canvas=ui.gemsText.GetComponentInParent<Canvas>();var mode=canvas.renderMode;
            var previous=canvas.worldCamera;float distance=canvas.planeDistance;var active=RenderTexture.active;
            var go=new GameObject("MissionSummaryAcceptanceCamera");var camera=go.AddComponent<Camera>();
            var target=new RenderTexture(size.x,size.y,24);var frame=new Texture2D(size.x,size.y,TextureFormat.RGB24,false);
            try
            {
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.black;
                camera.cullingMask=1<<canvas.gameObject.layer;camera.targetTexture=target;target.Create();
                canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
                Canvas.ForceUpdateCanvases(); CheckLayout(ui.Expedition.ReturnSummaryView);
                camera.Render();RenderTexture.active=target;
                frame.ReadPixels(new Rect(0,0,size.x,size.y),0,0);frame.Apply();
                File.WriteAllBytes(Path.Combine(folder,name+"-"+size.x+"x"+size.y+".png"),frame.EncodeToPNG());
            }
            finally
            {
                canvas.renderMode=mode;canvas.worldCamera=previous;canvas.planeDistance=distance;
                Canvas.ForceUpdateCanvases();RenderTexture.active=active;camera.targetTexture=null;target.Release();
                Object.DestroyImmediate(target);Object.DestroyImmediate(frame);Object.DestroyImmediate(go);
            }
        }
    }
    static void CheckLayout(MissionReturnSummaryView view)
    {
        foreach (var text in view.GetComponentsInChildren<UnityEngine.UI.Text>())
        {
            Check(!text.text.StartsWith("missionReturn."), "Orphan localization key");
            if (text.name == "Label") continue;
            var settings = text.GetGenerationSettings(text.rectTransform.rect.size);
            float height = text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,settings) / text.pixelsPerUnit;
            Check(height <= text.rectTransform.rect.height + 3, "Text overflows row: " + text.name);
        }
        var button=view.GetComponentsInChildren<UnityEngine.UI.Button>()[0];
        Check(((RectTransform)button.transform).rect.height >= 48, "Continue target below minimum");
    }
}
