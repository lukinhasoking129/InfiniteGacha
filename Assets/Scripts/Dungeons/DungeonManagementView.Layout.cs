using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class DungeonManagementView
{
    Font font;Text title,feedback;RectTransform rows;
    public static float MobileSizing(float dpi,float canvasScale)=>Mathf.Max(1,48*Mathf.Max(160,dpi)/160/Mathf.Max(.1f,canvasScale)/72);
    float SizeFactor=>GameInput.TouchMode?MobileSizing(Screen.dpi>0?Screen.dpi:160,GetComponentInParent<Canvas>().rootCanvas.scaleFactor):1;
    void Build()
    {
        gameObject.AddComponent<SummonUiScope>();Stretch((RectTransform)transform);var canvas=gameObject.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=940;
        gameObject.AddComponent<GraphicRaycaster>();gameObject.AddComponent<Image>().color=new Color(.012f,.02f,.038f,1);
        var safe=Node("DungeonSafeArea",transform);Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        var panel=Node("DungeonPanel",safe);Stretch(panel,.035f,.025f,.965f,.975f);
        var layout=panel.gameObject.AddComponent<VerticalLayoutGroup>();layout.padding=new RectOffset(18,18,12,12);layout.spacing=10;layout.childControlHeight=true;layout.childControlWidth=true;layout.childForceExpandHeight=false;
        var header=Row("DungeonHeader",72,panel);title=Description(header,DungeonText.Get("title"));title.fontSize=Mathf.RoundToInt(26*PlayerAccessibility.FontPercent/100f);
        Button(header,"CloseDungeons","close",Hide);
        BuildFixedTabs(panel);
        var scroller=Node("DungeonScroll",panel);scroller.gameObject.AddComponent<LayoutElement>().flexibleHeight=1;
        var viewport=Node("DungeonViewport",scroller);Stretch(viewport);viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color=new Color(.035f,.05f,.07f,.9f);
        rows=Node("DungeonRows",viewport);rowHost=rows;rows.anchorMin=new Vector2(0,1);rows.anchorMax=Vector2.one;rows.pivot=new Vector2(.5f,1);rows.offsetMin=rows.offsetMax=Vector2.zero;
        var list=rows.gameObject.AddComponent<VerticalLayoutGroup>();list.spacing=10;list.padding=new RectOffset(12,12,12,12);list.childControlHeight=true;list.childControlWidth=true;list.childForceExpandHeight=false;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        var scroll=scroller.gameObject.AddComponent<ScrollRect>();pageScroll=scroll;scroll.horizontal=false;scroll.viewport=viewport;scroll.content=rows;scroll.movementType=ScrollRect.MovementType.Clamped;
        feedback=Label("DungeonFeedback",panel,64);
    }
    RectTransform Row(string name,float height,Transform parent=null)
    {
        var row=Node(name,parent??rows);var size=row.gameObject.AddComponent<LayoutElement>();size.layoutPriority=10;size.preferredHeight=size.minHeight=height*SizeFactor;size.flexibleHeight=0;
        var group=row.gameObject.AddComponent<HorizontalLayoutGroup>();group.spacing=14;group.padding=new RectOffset(8,8,6,6);group.childControlWidth=true;group.childControlHeight=true;group.childForceExpandWidth=true;
        var readable=row.gameObject.AddComponent<DungeonRowHeight>();readable.minimum=size.minHeight;return row;
    }
    Text Label(string name,Transform parent,float height)
    {
        var node=Node(name,parent);var text=node.gameObject.AddComponent<Text>();text.font=font;text.color=new Color(.8f,.9f,.98f);
        text.fontSize=Mathf.RoundToInt(22*PlayerAccessibility.FontPercent/100f);text.raycastTarget=false;text.alignment=TextAnchor.MiddleLeft;text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Overflow;
        text.resizeTextForBestFit=false;
        var size=node.gameObject.AddComponent<LayoutElement>();if(height>=0)size.minHeight=height*SizeFactor;return text;
    }
    Text Description(Transform parent,string value)
    {var label=Label("Description",parent,-1);label.text=value;var size=label.GetComponent<LayoutElement>();size.flexibleWidth=3;size.minWidth=140;return label;}
    void TextRow(string value,float height=70){var label=Label("Hint",rows,height);label.text=value;}
    Button Button(Transform parent,string name,string key,Action action)
    {
        var node=Node(name,parent);var size=node.gameObject.AddComponent<LayoutElement>();size.minWidth=110*SizeFactor;size.flexibleWidth=1;size.minHeight=72*SizeFactor;
        var image=node.gameObject.AddComponent<Image>();image.color=new Color(.07f,.15f,.22f,1);
        var button=node.gameObject.AddComponent<Button>();button.targetGraphic=image;
        var label=Label("Caption",node,-1);Stretch(label.rectTransform,.05f,.05f,.95f,.95f);label.alignment=TextAnchor.MiddleCenter;label.text=DungeonText.Get(key);
        node.gameObject.AddComponent<RosterButtonLabelSizer>().Caption=label;
        button.onClick.AddListener(()=>{GameEventBus.Publish(new UiClick());action();});return button;
    }
    static RectTransform Node(string name,Transform parent){var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);go.layer=parent.gameObject.layer;return(RectTransform)go.transform;}
    static void Stretch(RectTransform r,float x0=0,float y0=0,float x1=1,float y1=1){r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.offsetMin=r.offsetMax=Vector2.zero;}
}
