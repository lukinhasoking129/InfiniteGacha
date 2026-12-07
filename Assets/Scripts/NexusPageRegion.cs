using System;
using UnityEngine;

/// One shared content contract. Applies only on layout changes, never scans pages.
[DisallowMultipleComponent]
public sealed class NexusPageRegion : MonoBehaviour
{
    bool applying;
    public static float Top { get; private set; } = 78;
    public static float Bottom { get; private set; } = 84;
    public static event Action Changed;
    public static void SetInsets(float top,float bottom)
    {
        if (Mathf.Abs(Top-top)<.5f && Mathf.Abs(Bottom-bottom)<.5f) return;
        Top=top; Bottom=bottom; Changed?.Invoke();
    }
    public static void Bind(RectTransform rect)
    {
        if (rect.GetComponent<NexusPageRegion>()==null) rect.gameObject.AddComponent<NexusPageRegion>();
        rect.GetComponent<NexusPageRegion>().Apply();
    }
    public void Apply()
    {
        // RectTransform setters synchronously send DimensionsChange, including
        // intermediate geometry between offsetMin/offsetMax. Never re-enter.
        if(applying)return;
        var rect=transform as RectTransform;
        var parentCanvas=GetComponentInParent<Canvas>();
        if(rect==null || parentCanvas==null)return;
        // Inner SafeAreaInset components stretch inside this already-safe region.
        bool safeParent=transform.parent!=null && transform.parent.GetComponentInParent<SafeAreaInset>()!=null;
        var canvas=parentCanvas.rootCanvas;
        float scale=Mathf.Max(.1f,canvas.scaleFactor);
        var area=Screen.safeArea;
        var min=new Vector2(16+(safeParent?0:area.xMin/scale),Bottom+(safeParent?0:area.yMin/scale));
        var max=new Vector2(-16-(safeParent?0:(Screen.width-area.xMax)/scale),-Top-(safeParent?0:(Screen.height-area.yMax)/scale));
        applying=true;
        try
        {
            if(rect.anchorMin!=Vector2.zero)rect.anchorMin=Vector2.zero;
            if(rect.anchorMax!=Vector2.one)rect.anchorMax=Vector2.one;
            // Avoid marking the canvas dirty again for identical geometry.
            if((rect.offsetMin-min).sqrMagnitude>.0001f)rect.offsetMin=min;
            if((rect.offsetMax-max).sqrMagnitude>.0001f)rect.offsetMax=max;
        }
        finally { applying=false; }
    }
    void OnEnable() { Changed+=Apply; Apply(); }
    void OnDisable() { Changed-=Apply; }
    void OnRectTransformDimensionsChange() { if (!applying && isActiveAndEnabled) Apply(); }
}
