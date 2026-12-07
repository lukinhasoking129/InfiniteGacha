using System;
using UnityEngine;
using UnityEngine.UI;

/// Shared, read-only portrait row for entry review and receipts. Never captures a portrait.
public sealed class TowerHeroSummaryRow : MonoBehaviour,ILayoutElement
{
    RosterUiElements ui;RawImage portrait;Text initials,nameText,meta,notice;Button inspect;HeroInstance bound;
    RectTransform layoutRow;float measured;
    string portraitStamp;
    public void Initialize(RosterUiElements theme)
    {
        ui=theme;var row=ui.Stack("Identity",transform,true,8);layoutRow=row;RosterUiElements.Stretch(row);
        var image=RosterUiElements.Rect("PersistentPortrait",row);RosterUiElements.Size(image,72,58);
        var picture=RosterUiElements.Rect("Picture",image);RosterUiElements.Stretch(picture);
        portrait=picture.gameObject.AddComponent<RawImage>();portrait.raycastTarget=false;
        var fit=picture.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent;fit.aspectRatio=1;
        initials=ui.Text("PortraitUnavailable",image,"",ui.FontSize+8,true);RosterUiElements.Stretch(initials.rectTransform);initials.alignment=TextAnchor.MiddleCenter;
        var labels=ui.Stack("Summary",row);RosterUiElements.Size(labels,-1,-1,1);
        labels.GetComponent<LayoutElement>().minWidth=0;labels.GetComponent<LayoutElement>().preferredWidth=0;
        nameText=ui.Text("HeroName",labels,"",ui.FontSize,true);meta=ui.Text("HeroMeta",labels,"",ui.FontSize-3);
        notice=ui.Text("CriticalCondition",labels,"",ui.FontSize-3);notice.color=new Color(1,.73f,.47f);
        inspect=ui.Button("InspectHero",row,TowerMissionView.T("heroDetails"),()=>
        {if(bound!=null)HeroPreviewPanel.Instance?.ShowReadOnly(bound);},Mathf.Max(100,ui.FontSize*5));
        RosterUiElements.Size(transform,ui.FontSize*4+40);
    }
    public void Bind(HeroInstance hero,string name,string metadata,string important="",bool allowInspect=true)
    {
        string stamp=hero==null?"":hero.instanceId+"|"+hero.cardPortraitFileName+"|"+hero.starGrade+"|"+hero.cardPortraitStar;
        if(bound!=hero||portraitStamp!=stamp){portraitStamp=stamp;portrait.texture=hero==null?null:HeroCardPortraitService.LoadCurrent(hero);portrait.color=portrait.texture==null?Color.clear:Color.white;}
        bound=hero;nameText.text=name;meta.text=metadata;notice.text=important;notice.gameObject.SetActive(!string.IsNullOrEmpty(important));
        portrait.GetComponent<AspectRatioFitter>().aspectRatio=portrait.texture==null?1:portrait.texture.width/(float)portrait.texture.height;
        initials.text=string.IsNullOrEmpty(name)?"?":name.Substring(0,1);initials.gameObject.SetActive(portrait.texture==null);
        inspect.interactable=hero!=null&&hero.isAlive&&allowInspect;
    }
    public void CalculateLayoutInputHorizontal(){}
    public void CalculateLayoutInputVertical(){measured=ui==null?120:Mathf.Max(ui.FontSize*4+40,LayoutUtility.GetPreferredHeight(layoutRow)+16);}
    public float minWidth=>0;public float preferredWidth=>-1;public float flexibleWidth=>1;
    public float minHeight=>measured;public float preferredHeight=>measured;public float flexibleHeight=>0;public int layoutPriority=>3;
}
