using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Exercise native Unity components, not a mock of CanvasRenderer or Unity null.
public static class V0912DomainChecks
{
    public static int Checks { get; private set; }
    static int legacyExceptions, fakeNullCases;
    static void Check(bool ok,string reason)
    {Checks++;if(!ok)throw new InvalidOperationException(reason);}

    public static void RunChecks()
    {
        if(!GameSaveService.IsValidationSession)throw new InvalidOperationException("Isolated save required");
        Checks=legacyExceptions=fakeNullCases=0;
        string before=JsonUtility.ToJson(GameSaveService.Current);
        var root=new GameObject("V0912RendererDependencies",typeof(RectTransform),typeof(Canvas));
        try
        {
            root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            ReproduceLegacy(root.transform);
            var types=typeof(RosterCardFrameGraphic).Assembly.GetTypes()
                .Where(t=>!t.IsAbstract && typeof(MaskableGraphic).IsAssignableFrom(t)).ToArray();
            Check(types.Length>=7,"Custom graphics audit lost coverage");
            foreach(var type in types)
            {
                var dependencies=type.GetCustomAttributes(typeof(RequireComponent),true).Cast<RequireComponent>();
                Check(dependencies.Any(d=>d.m_Type0==typeof(CanvasRenderer) || d.m_Type1==typeof(CanvasRenderer) || d.m_Type2==typeof(CanvasRenderer)),
                    "Undeclared CanvasRenderer: "+type.Name);
                foreach(bool active in new[]{false,true})
                {
                    var child=Child(type.Name,root.transform);child.SetActive(active);
                    var graphic=(MaskableGraphic)child.AddComponent(type);
                    Check(child.GetComponent<CanvasRenderer>()!=null,"Renderer missing immediately after AddComponent: "+type.Name);
                    Check(child.activeSelf==active,"Dependency changed visibility");
                    ValidateClip(graphic);
                    child.SetActive(true);Canvas.ForceUpdateCanvases();ValidateClip(graphic);
                    Check(child.GetComponents<CanvasRenderer>().Length==1,"Renderer duplicated: "+type.Name);
                    UnityEngine.Object.DestroyImmediate(child);
                }
            }
            Check(JsonUtility.ToJson(GameSaveService.Current)==before,"UI changed save or RNG");
            Directory.CreateDirectory("Docs/0.91.2");
            File.WriteAllText("Docs/0.91.2/renderer-domain.txt","PASS "+Checks+
                "\nCustom types: "+types.Length+"; legacy fake-null cases: "+fakeNullCases+"; legacy exceptions: "+legacyExceptions+
                "\nNative active/inactive creation and direct clipping. Not visual acceptance or player build.\n");
            Debug.Log("V0912_DOMAIN_PASS "+Checks);
        }
        finally{UnityEngine.Object.DestroyImmediate(root);}
    }

    static void ReproduceLegacy(Transform parent)
    {
        // Match the former card root: RectTransform only, no required renderer.
        var old=Child("LegacyPooledHero",parent);old.SetActive(false);
        try
        {
            var graphic=old.AddComponent<V0912LegacyUnrequiredGraphic>();
            CanvasRenderer missing=old.GetComponent<CanvasRenderer>();
            Check(missing==null,"Legacy fixture unexpectedly has a renderer");
            if(!ReferenceEquals(missing,null))fakeNullCases++;
            try{graphic.SetClipRect(new Rect(0,0,100,100),true);}
            catch(MissingComponentException){legacyExceptions++;}
            // This Editor reports true CLR-null as NullReferenceException instead.
            // Catch only the deliberately invalid legacy fixture, never real graphics.
            catch(NullReferenceException){legacyExceptions++;}
            // Some Unity revisions repair true CLR null lazily. Record that honestly.
            Check(fakeNullCases==0 || legacyExceptions==1,"Legacy fake-null case did not reproduce the exception");
        }
        finally{UnityEngine.Object.DestroyImmediate(old);}
    }

    public static void ValidateClip(MaskableGraphic graphic)
    {
        var renderer=graphic.GetComponent<CanvasRenderer>();
        Check(renderer!=null && graphic.canvasRenderer==renderer,"Missing/cached invalid renderer: "+graphic.name);
        graphic.SetClipRect(new Rect(-100,-100,200,200),true);
        graphic.SetClipSoftness(new Vector2(1,1));
        Check(renderer.hasRectClipping,"Clipping not enabled: "+graphic.name);
        graphic.SetClipRect(default(Rect),false);
        Check(!renderer.hasRectClipping,"Clipping not disabled: "+graphic.name);
        Check(graphic.GetComponents<CanvasRenderer>().Length==1,"Duplicate renderer: "+graphic.name);
    }

    public static GameObject Child(string name,Transform parent)
    {
        var node=new GameObject(name,typeof(RectTransform));node.transform.SetParent(parent,false);
        var rect=(RectTransform)node.transform;rect.sizeDelta=new Vector2(180,260);return node;
    }
    public static void RunBatch()
    {try{RunChecks();EditorApplication.Exit(0);}catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}}
}
