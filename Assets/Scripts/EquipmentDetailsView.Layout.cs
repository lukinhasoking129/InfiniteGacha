using UnityEngine;
using UnityEngine.UI;

public sealed partial class EquipmentDetailsView
{
    bool Ribbon=>GameInput.TouchMode||safe.rect.width<1450;
    static readonly Color QuietInk=new Color(.62f,.69f,.78f);
    static readonly Color LossInk=new Color(1,.66f,.49f);
    static readonly Color GainInk=new Color(.65f,.9f,.8f);
    static readonly string[] StatKeys={"strength","intelligence","resistance","agility"};
    Text Badge(Transform parent,string name)
    {
        var box=ui.Stack(name,parent,false,8);ui.Plate(box,new Color(.075f,.13f,.18f));
        return ui.Text("Label",box,"",0,true);
    }
    RectTransform ActionRow(Transform parent,string name)
    {
        var row=ui.Stack(name,parent,true);row.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth=false;
        return row;
    }
    Button InlineAction(Transform parent,string name,string text,UnityEngine.Events.UnityAction action,float width=300)
    {return ui.Button(name,ActionRow(parent,name+"Row"),text,action,width);}
    void ExplainVisual()
    {
        var content=OpenDialog(T("appearance"),true);
        Line(content,"EquipmentVisualExplanation",T(ModelVisible?(MeshyWeaponPresentation.IsExact(projection.Item.weapon)?"specificModel":"familyModel"):"illustration"));
    }
    static float Preferred(Text text,float width)
    {return text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(new Vector2(Mathf.Max(1,width),10000)))/text.pixelsPerUnit;}
    void LayoutRefinement()
    {
        ui=new RosterUiElements(ui.Font,GetComponentInParent<Canvas>().rootCanvas);
        foreach(var text in GetComponentsInChildren<Text>(true))
        {
            text.fontSize=text==title?ui.FontSize+10:text.name=="OfficialBonus"?ui.FontSize+7:ui.FontSize;
            text.resizeTextForBestFit=false;
            var element=text.GetComponent<LayoutElement>();if(element!=null){element.minHeight=text.fontSize*1.4f;element.preferredHeight=-1;}
        }
        foreach(var button in GetComponentsInChildren<Button>(true))
        {var element=button.GetComponent<LayoutElement>();if(element!=null){element.minHeight=Mathf.Max(ui.Target,ui.FontSize*1.5f+22);element.preferredHeight=-1;}}
        var size=safe.rect.size;bool ribbon=Ribbon;
        float headerHeight=Mathf.Max(ui.Target,ui.FontSize*2+20);
        headerHeight=Mathf.Max(headerHeight,Preferred(title,size.x-410)+16);
        headerHeight=Mathf.Max(headerHeight,Preferred(options.GetComponentInChildren<Text>(),179)+20);
        float bottom=warning.text.Length==0?0:Preferred(warning,size.x)+14;
        Place(header,0,0,size.x,headerHeight);Place(footer,0,size.y-bottom,size.x,bottom);
        float top=headerHeight+16,side=ribbon?size.x:Mathf.Clamp(size.x*.30f,340,470);
        foreach(var tab in tabs)tab.Value.gameObject.SetActive(!ribbon);
        sectionPicker.gameObject.SetActive(ribbon);
        modelButton.gameObject.SetActive(Section==EquipmentDetailsSection.Overview);
        float artWidth=ribbon?(ModelVisible?320:Mathf.Clamp(180+prefs.visualSize*35,180,250)):side-22;
        float artHeight=Section==EquipmentDetailsSection.Overview?(ribbon?(ModelVisible?235:105+prefs.visualSize*25):320+prefs.visualSize*65):(ribbon?86:190);
        RosterUiElements.Size(visual,artHeight);
        identity.anchorMin=new Vector2(0,1);identity.anchorMax=Vector2.one;identity.pivot=new Vector2(.5f,1);identity.offsetMin=identity.offsetMax=Vector2.zero;
        Place(identityArt,0,0,artWidth,1);LayoutRebuilder.ForceRebuildLayoutImmediate(identityArt);
        float artContentHeight=LayoutUtility.GetPreferredHeight(identityArt);Place(identityArt,0,0,artWidth,artContentHeight);
        float infoX=ribbon?artWidth+10:0,infoY=ribbon?0:artContentHeight+8;
        Place(identityInfo,infoX,infoY,(ribbon?size.x-22-infoX:side-22),1);LayoutRebuilder.ForceRebuildLayoutImmediate(identityInfo);
        float infoHeight=LayoutUtility.GetPreferredHeight(identityInfo);Place(identityInfo,infoX,infoY,identityInfo.rect.width,infoHeight);
        float identityHeight=ribbon?Mathf.Max(artContentHeight,infoHeight):infoY+infoHeight;
        identity.sizeDelta=new Vector2(0,identityHeight);
        float frameHeight=ribbon?Mathf.Min(identityHeight+8,Mathf.Max(180,size.y*.34f)):size.y-top-bottom-12;
        Place(identityFrame,0,top,side,frameHeight);
        float contentX=ribbon?0:side+20,contentY=ribbon?top+frameHeight+12:top,contentWidth=size.x-contentX;
        float navHeight=Mathf.Max(ui.Target,ui.FontSize*2.4f+16);
        Place(tabsRoot,contentX,contentY,contentWidth,navHeight);
        Place(body,contentX,contentY+navHeight+12,contentWidth,size.y-contentY-navHeight-bottom-24);
        foreach(var page in pages.Values)
        {
            var group=page.content.GetComponent<VerticalLayoutGroup>();
            int inset=Mathf.Max(10,Mathf.RoundToInt((page.viewport.rect.width-1120)*.5f));
            group.padding=new RectOffset(inset,inset,12,12);LayoutRebuilder.ForceRebuildLayoutImmediate(page.content);
        }
        LayoutDialog();
        lastSize=size;lastFont=PlayerAccessibility.FontPercent;lastTouch=GameInput.TouchMode;lastCanvasScale=GetComponentInParent<Canvas>().rootCanvas.scaleFactor;
    }
}
