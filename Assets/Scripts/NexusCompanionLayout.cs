using UnityEngine;
using UnityEngine.UI;

/// Pixel density is presentation only; clamp preferences upward to a 48 dp/pt floor.
public static class NexusCompanionLayout
{
    public static float MinimumPixels(float dpi,bool touch,int percent) =>
        48 * (touch ? Mathf.Max(1,dpi/160f) : 1) * Mathf.Max(1,percent/100f);
    public static float HelpRow(float height,float dpi,bool touch,int percent) =>
        Mathf.Max(.14f,MinimumPixels(dpi,touch,percent)/Mathf.Max(1,height*(touch?.91f:.67f)));
    public static void Corners(float width,float height,float pixels,bool arena,bool touch,out Rect help,out Rect settings)
    {
        float w=Mathf.Max(.075f,pixels/Mathf.Max(1,width)),h=Mathf.Max(.08f,pixels/Mathf.Max(1,height));
        float top=arena ? touch ? .74f : .89f : .985f;
        float left=arena ? .015f : .987f-w*2-.012f;
        help=new Rect(left,top-h,w,h);settings=new Rect(left+w+.012f,top-h,w,h);
    }
    public static void Place(RectTransform rect,Rect area)
    {rect.anchorMin=area.min;rect.anchorMax=area.max;rect.offsetMin=rect.offsetMax=Vector2.zero;}
}

public sealed partial class NexusNavigationUI
{
    public void ReserveCompanionHeader(float right,bool denseTouch)
    {
        if (sharedNavigation != null) return;
        if(title!=null){var p=title.rectTransform.anchorMax;p.x=Mathf.Min(.81f,right);title.rectTransform.anchorMax=p;}
        if(navigationRoot!=null){var p=((RectTransform)navigationRoot.transform).anchorMax;p.x=denseTouch?Mathf.Min(.945f,right):.945f;((RectTransform)navigationRoot.transform).anchorMax=p;}
        if(nexusBasePanel==null)return;
        // Keep both touch camera actions outside the guide's reserved right column.
        var rotate=nexusBasePanel.transform.Find("RotateCamera") as RectTransform;
        var reset=nexusBasePanel.transform.Find("ResetCamera") as RectTransform;
        var hint=nexusBasePanel.transform.Find("Toast") as RectTransform;
        if(rotate!=null)NexusCompanionLayout.Place(rotate,denseTouch?new Rect(.48f,.91f,.10f,.075f):new Rect(.79f,.92f,.10f,.06f));
        if(reset!=null)NexusCompanionLayout.Place(reset,denseTouch?new Rect(.60f,.91f,.10f,.075f):new Rect(.90f,.92f,.075f,.06f));
        if(hint!=null)NexusCompanionLayout.Place(hint,denseTouch?new Rect(.025f,.81f,.40f,.075f):new Rect(GameInput.TouchMode?.42f:.29f,.875f,GameInput.TouchMode?.35f:.48f,.075f));
    }
}
