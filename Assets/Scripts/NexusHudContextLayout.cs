using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Local change-time layout for contextual panels; never decorates the whole canvas.
public sealed class NexusHudContextLayout : MonoBehaviour
{
    readonly Dictionary<Text,int> fonts=new Dictionary<Text,int>();
    readonly List<Text> staleFonts=new List<Text>();
    Vector2 size;float scale;int percent,children;bool touch;
    void OnEnable()=>Apply();
    void Update()
    {
        var rect=(RectTransform)transform;var canvas=GetComponentInParent<Canvas>();
        if(rect.rect.size!=size || canvas.scaleFactor!=scale || percent!=PlayerAccessibility.FontPercent || touch!=GameInput.TouchMode || children!=transform.childCount)Apply();
    }
    public void Apply()
    {
        var rect=(RectTransform)transform;var canvas=GetComponentInParent<Canvas>();if(canvas==null)return;
        int next=PlayerAccessibility.FontPercent;
        staleFonts.Clear();foreach(var entry in fonts)if(entry.Key==null)staleFonts.Add(entry.Key);
        foreach(var text in staleFonts)fonts.Remove(text);
        foreach(var text in GetComponentsInChildren<Text>(true))
        {
            if(!fonts.TryGetValue(text,out var baseline)){baseline=Mathf.RoundToInt(text.fontSize*100f/(percent==0?next:percent));fonts[text]=baseline;}
            text.fontSize=Mathf.RoundToInt(baseline*next/100f);
        }
        float target=Mathf.Max(50,48*(GameInput.TouchMode&&Screen.dpi>0?Mathf.Max(1,Screen.dpi/160f):1)/Mathf.Max(.1f,canvas.scaleFactor))*Mathf.Clamp(PlayerAccessibility.TouchButtonPercent,100,150)/100f;
        foreach(var button in GetComponentsInChildren<Button>(true))
        {
            var element=button.GetComponent<LayoutElement>();if(element!=null)element.minHeight=element.preferredHeight=target;
            if(button.name=="Close" && element!=null)element.minWidth=element.preferredWidth=target;
        }
        foreach(var group in GetComponentsInChildren<HorizontalLayoutGroup>(true))
            if(group.name=="ContextHeading"){group.childForceExpandWidth=false;RosterUiElements.Size(group.transform,target);}
        if(name=="ConstructionCatalog") {rect.anchorMin=new Vector2(.015f,.15f);rect.anchorMax=new Vector2(GameInput.TouchMode?.55f:.40f,.88f);rect.offsetMin=rect.offsetMax=Vector2.zero;}
        else if(name=="HeroCard")
        {
            rect.anchorMin=new Vector2(GameInput.TouchMode?.62f:.71f,.82f);rect.anchorMax=new Vector2(.985f,.82f);
            rect.offsetMax=Vector2.zero;rect.offsetMin=new Vector2(0,-Mathf.Max(340*next/100f,target*2+180));
        }
        else if(name=="BuildingContext")
        {
            NexusBaseHudView.ContextGeometry(rect,target,next);
            FitBuildingContext(rect);
        }
        else if(name=="EditControls")
        {rect.anchorMin=new Vector2(.27f,0);rect.anchorMax=new Vector2(.73f,0);rect.offsetMin=new Vector2(0,120);rect.offsetMax=new Vector2(0,120+Mathf.Max(160,next*1.8f));}
        size=rect.rect.size;scale=canvas.scaleFactor;percent=next;touch=GameInput.TouchMode;children=transform.childCount;
    }
    static void FitBuildingContext(RectTransform rect)
    {
        // Only recompute on selection, language, expansion or layout changes.
        // The scroll body gets its preferred content height, capped to the viewport.
        LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
        var group=rect.GetComponent<VerticalLayoutGroup>();float height=group.padding.vertical;int visible=0;
        for(int i=0;i<rect.childCount;i++)
        {
            var child=(RectTransform)rect.GetChild(i);if(!child.gameObject.activeSelf)continue;
            var scroll=child.GetComponent<ScrollRect>();
            if(scroll!=null)LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
            height+=scroll!=null?LayoutUtility.GetPreferredHeight(scroll.content):LayoutUtility.GetPreferredHeight(child);visible++;
        }
        height+=Mathf.Max(0,visible-1)*group.spacing;
        height=Mathf.Min(height,((RectTransform)rect.parent).rect.height*.68f);
        rect.anchorMin=new Vector2(rect.anchorMin.x,.82f);rect.anchorMax=new Vector2(rect.anchorMax.x,.82f);
        rect.offsetMin=new Vector2(0,-height);rect.offsetMax=Vector2.zero;
        LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
    }
}
