using System;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ProgressionManagementView
{
    Font font;Text title,feedback;RectTransform rows;AnimeUiTheme theme;
    void Build()
    {
        theme=Resources.Load<AnimeUiTheme>("UI/AnimeUiThemeP22");Stretch((RectTransform)transform);
        var canvas=gameObject.AddComponent<Canvas>();canvas.overrideSorting=true;canvas.sortingOrder=930;
        gameObject.AddComponent<GraphicRaycaster>();gameObject.AddComponent<Image>().color=new Color(.012f,.02f,.038f,1);
        var safe=Node("ProgressionSafeArea",transform);Stretch(safe);safe.gameObject.AddComponent<SafeAreaInset>();
        var panel=Node("ProgressionPanel",safe);Stretch(panel,.035f,.025f,.965f,.975f);
        var layout=panel.gameObject.AddComponent<VerticalLayoutGroup>();layout.padding=new RectOffset(18,18,12,12);layout.spacing=10;layout.childControlHeight=true;layout.childControlWidth=true;layout.childForceExpandHeight=false;
        var header=Row("ProgressionHeader",84,panel);title=Description(header,ProgressionText.Get("title"));title.fontSize=28;
        Button(header,"CloseProgression","close",Hide);
        var scroller=Node("ProgressionScroll",panel);scroller.gameObject.AddComponent<LayoutElement>().flexibleHeight=1;
        var viewport=Node("ProgressionViewport",scroller);Stretch(viewport);viewport.gameObject.AddComponent<RectMask2D>();
        viewport.gameObject.AddComponent<Image>().color=new Color(.035f,.05f,.07f,.9f);
        rows=Node("ProgressionRows",viewport);rows.anchorMin=new Vector2(0,1);rows.anchorMax=Vector2.one;rows.pivot=new Vector2(.5f,1);rows.offsetMin=rows.offsetMax=Vector2.zero;
        var list=rows.gameObject.AddComponent<VerticalLayoutGroup>();list.spacing=10;list.padding=new RectOffset(12,12,12,12);list.childControlHeight=true;list.childControlWidth=true;list.childForceExpandHeight=false;
        rows.gameObject.AddComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;
        var scroll=scroller.gameObject.AddComponent<ScrollRect>();scroll.horizontal=false;scroll.viewport=viewport;scroll.content=rows;
        feedback=Label("ProgressionFeedback",panel,64);feedback.text="";
    }
    RectTransform Row(string name,float height,Transform parent=null)
    {
        var row=Node(name,parent??rows);var size=row.gameObject.AddComponent<LayoutElement>();size.layoutPriority=10;size.preferredHeight=size.minHeight=height;size.flexibleHeight=0;
        if(name.StartsWith("ClassOption-",StringComparison.Ordinal) || name.StartsWith("TrainingHero-",StringComparison.Ordinal) || name.StartsWith("ConversionHero-",StringComparison.Ordinal))
        {var card=row.gameObject.AddComponent<Image>();card.color=new Color(.045f,.08f,.11f,1);card.raycastTarget=false;}
        var group=row.gameObject.AddComponent<HorizontalLayoutGroup>();group.spacing=14;group.padding=new RectOffset(8,8,6,6);group.childControlWidth=true;group.childControlHeight=true;group.childForceExpandWidth=true;
        return row;
    }
    Text Label(string name,Transform parent,float height)
    {
        var node=Node(name,parent);var text=node.gameObject.AddComponent<Text>();text.font=font;text.color=theme!=null?theme.secondaryText:Color.white;
        text.fontSize=22;text.raycastTarget=false;text.alignment=TextAnchor.MiddleLeft;text.horizontalOverflow=HorizontalWrapMode.Wrap;text.verticalOverflow=VerticalWrapMode.Truncate;
        text.resizeTextForBestFit=true;text.resizeTextMinSize=17;text.resizeTextMaxSize=22;
        var size=node.gameObject.AddComponent<LayoutElement>();if(height>=0)size.preferredHeight=height;return text;
    }
    Text Description(Transform parent,string text)
    {var label=Label("Description",parent,-1);label.text=text;var size=label.GetComponent<LayoutElement>();size.flexibleWidth=3;size.minWidth=140;return label;}
    void TextRow(string text,float height=70){var label=Label("Hint",rows,height);label.text=text;}
    void Hint(string key,float height=70)=>TextRow(ProgressionText.Get(key),height);
    Button Button(Transform parent,string name,string key,Action action)
    {
        var node=Node(name,parent);var size=node.gameObject.AddComponent<LayoutElement>();size.minWidth=110;size.flexibleWidth=1;size.minHeight=72;
        var image=node.gameObject.AddComponent<Image>();image.color=new Color(.07f,.15f,.22f,1);
        var button=node.gameObject.AddComponent<Button>();button.targetGraphic=image;var colors=button.colors;colors.highlightedColor=new Color(.4f,.85f,1);colors.pressedColor=new Color(.2f,.5f,.7f);button.colors=colors;
        var border=node.gameObject.AddComponent<Outline>();border.effectColor=theme!=null?theme.nexusAccent:Color.cyan;border.effectDistance=new Vector2(1,-1);
        var label=Label("Caption",node,-1);Stretch(label.rectTransform,.05f,.05f,.95f,.95f);label.alignment=TextAnchor.MiddleCenter;label.text=ProgressionText.Get(key);
        button.onClick.AddListener(()=>{GameEventBus.Publish(new UiClick());action();});return button;
    }
    static RectTransform Node(string name,Transform parent){var go=new GameObject(name,typeof(RectTransform));go.transform.SetParent(parent,false);go.layer=parent.gameObject.layer;return(RectTransform)go.transform;}
    static void Stretch(RectTransform r,float x0=0,float y0=0,float x1=1,float y1=1){r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);r.offsetMin=r.offsetMax=Vector2.zero;}
}
