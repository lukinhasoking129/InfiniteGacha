using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// Narrow banner regression only; does not enter the Nexus or a campaign.
public static class V0941DomainChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException(reason);}
    public static void RunBatch()
    {
        GameObject root=null;
        try
        {
            root=new GameObject("BannerFitFixture",typeof(RectTransform));
            var parent=root.GetComponent<RectTransform>();
            var child=new GameObject("HeroAltarIllustration",typeof(RectTransform));child.transform.SetParent(root.transform,false);
            var art=child.AddComponent<SummonBannerArt>();
            // Editor fixture: MonoBehaviour.Awake is normally invoked by PlayMode.
            art.SendMessage("Awake",SendMessageOptions.RequireReceiver);
            var image=child.GetComponent<RawImage>();var fit=child.GetComponent<AspectRatioFitter>();
            Check(image.texture!=null,"Original painting missing");
            Check(child.GetComponent<CanvasRenderer>()!=null,"RawImage renderer missing");
            Check(!image.raycastTarget,"Painting intercepts input");
            foreach(var size in new[]{new Vector2(800,350),new Vector2(480,700),new Vector2(1600,200),new Vector2(300,100),new Vector2(800,350)})
            {
                parent.sizeDelta=size;
                for(int tier=0;tier<3;tier++)
                {
                    art.SetTier(tier);Canvas.ForceUpdateCanvases();
                    var rect=child.GetComponent<RectTransform>().rect;
                    var uv=image.uvRect;
                    Check(Mathf.Abs(uv.x)<.0001f&&Mathf.Abs(uv.width-1)<.0001f,"Horizontal painting cropped");
                    Check(Mathf.Abs(uv.y-(2-tier)/3f)<.0001f&&Mathf.Abs(uv.height-1f/3)<.0001f,"Vertical painting cropped or wrong altar");
                    Check(fit.aspectMode==AspectRatioFitter.AspectMode.FitInParent,"Cover mode restored");
                    Check(Mathf.Abs(rect.width/rect.height-2)<.001f,"Painting distorted");
                    Check(rect.width<=size.x+.01f&&rect.height<=size.y+.01f,"Painting exceeds its slot");
                    Check(Mathf.Abs(rect.width-size.x)<.01f||Mathf.Abs(rect.height-size.y)<.01f,"Painting unnecessarily undersized");
                }
            }
            Directory.CreateDirectory("Docs/0.94.1");File.WriteAllText("Docs/0.94.1/banner-native-result.txt","PASS "+checks+"\nFull altar band, fit/resize, aspect ratio, renderer and input. No campaign loaded.\n");
            Debug.Log("V0941_BANNER_PASS "+checks);EditorApplication.Exit(0);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
        finally{if(root!=null)UnityEngine.Object.DestroyImmediate(root);}
    }
}
