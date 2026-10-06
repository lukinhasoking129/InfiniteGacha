using UnityEngine;
using UnityEngine.UI;

// Recycled 2D card. The stored photograph is only framed, never recaptured or edited here.
public sealed class HeroRosterCardView : MonoBehaviour
{
    public HeroInstance Hero { get; private set; }
    public RawImage Portrait { get; private set; }
    public RectTransform Metadata { get; private set; }
    RectTransform rect,portraitSlot,portraitRect,badge;
    Text nameLabel,rank,classLabel,duty,teamLabel,warning,favoriteMark;
    RosterCardFrameGraphic frame;
    RosterMedallionGraphic emblem;
    Image selection;
    HeroRosterView owner;
    bool compact;
    float metadataHeight;
    int lastLevel,lastStars,lastTeam,lastFont,lastFlags,lastDuty;
    bool lastFavorite,lastRefusal,lastCombatant,hasBinding;
    string lastName,lastClass,lastProfession,lastLocale,lastPortrait;
    float lastMeasuredWidth;
    public void Initialize(HeroRosterView view,RosterUiElements ui,bool list)
    {
        owner=view;compact=list;rect=(RectTransform)transform;
        frame=gameObject.AddComponent<RosterCardFrameGraphic>();frame.raycastTarget=true;
        var button=gameObject.AddComponent<Button>();button.targetGraphic=frame;button.onClick.AddListener(()=>owner.Select(Hero));
        gameObject.AddComponent<GameAudioUiEmitter>();
        var colors=button.colors;colors.highlightedColor=new Color(.87f,.96f,1);colors.pressedColor=new Color(.6f,.8f,.9f);
        colors.selectedColor=Color.white;colors.fadeDuration=.08f;button.colors=colors;
        var edge=RosterUiElements.Rect("Selected",rect);RosterUiElements.Stretch(edge,2);
        selection=edge.gameObject.AddComponent<Image>();selection.color=new Color(.30f,.65f,.83f,.14f);selection.raycastTarget=false;
        portraitSlot=RosterUiElements.Rect("PortraitSlot",rect);portraitSlot.gameObject.AddComponent<RectMask2D>();
        portraitRect=RosterUiElements.Rect("Portrait",portraitSlot);
        Portrait=portraitRect.gameObject.AddComponent<RawImage>();Portrait.raycastTarget=false;
        Metadata=ui.Stack("CardMetadata",rect,false,10);Metadata.GetComponent<VerticalLayoutGroup>().spacing=0;
        nameLabel=ui.Text("Name",Metadata,"",ui.FontSize,true);
        rank=ui.Text("StarsLevel",Metadata,"");classLabel=ui.Text("ClassEmblem",Metadata,"");
        duty=ui.Text("Duty",Metadata,"");teamLabel=ui.Text("Team",Metadata,"");
        foreach(var label in new[]{nameLabel,rank,classLabel,duty,teamLabel})
        {
            label.alignment=TextAnchor.MiddleLeft;
            label.GetComponent<LayoutElement>().minWidth=0;
            RosterUiElements.Size(label.transform,label==nameLabel ? ui.FontSize*2.5f : ui.FontSize*1.35f);
        }
        classLabel.color=teamLabel.color=new Color(.69f,.75f,.83f);duty.color=new Color(.65f,.83f,.91f);
        badge=RosterUiElements.Rect("ClassMedallion",rect);emblem=badge.gameObject.AddComponent<RosterMedallionGraphic>();emblem.raycastTarget=false;
        favoriteMark=ui.Text("FavoriteBadge",rect,"♥",ui.FontSize+3,true);favoriteMark.alignment=TextAnchor.MiddleCenter;favoriteMark.color=new Color(.96f,.76f,.48f);
        warning=ui.Text("Notice",rect,"!",ui.FontSize+2,true);warning.alignment=TextAnchor.MiddleCenter;warning.color=new Color(1,.69f,.4f);
    }
    public void Bind(HeroInstance hero,int team,bool selected,HeroRosterPreferences preferences,RosterUiElements ui)
    {
        frame.Selected=selected;selection.enabled=selected;
        int flags=(preferences.showClass ? 1 : 0)|(preferences.showDuty ? 2 : 0)|(preferences.showTeam ? 4 : 0);
        bool stable=hasBinding && Hero==hero && lastLevel==hero.level && lastStars==hero.starGrade && lastTeam==team &&
            lastFont==ui.FontSize && lastFlags==flags && lastDuty==(int)hero.squadDuty && lastFavorite==hero.isFavorite &&
            lastRefusal==hero.deploymentRefusalActive && lastCombatant==hero.isCombatant && lastName==hero.displayName &&
            lastClass==hero.heroClassName && lastProfession==hero.profession && lastLocale==GameText.Locale &&
            lastPortrait==hero.cardPortraitFileName && Mathf.Abs(lastMeasuredWidth-rect.rect.width)<.5f;
        if(stable)return; // Scroll/selection changes do not recreate text or remeasure identical metadata.
        hasBinding=true;lastLevel=hero.level;lastStars=hero.starGrade;lastTeam=team;lastFont=ui.FontSize;lastFlags=flags;
        lastDuty=(int)hero.squadDuty;lastFavorite=hero.isFavorite;lastRefusal=hero.deploymentRefusalActive;lastCombatant=hero.isCombatant;
        lastName=hero.displayName;lastClass=hero.heroClassName;lastProfession=hero.profession;lastLocale=GameText.Locale;
        lastPortrait=hero.cardPortraitFileName;lastMeasuredWidth=rect.rect.width;
        bool changed=Hero!=hero;Hero=hero;gameObject.name="Hero_"+hero.instanceId;
        frame.color=ui.Rarity(hero.starGrade);
        emblem.color=ui.Rarity(hero.starGrade);emblem.SetCode(HeroClassBadgeUI.Code(hero));
        nameLabel.text=hero.displayName;
        rank.text=GameText.Get("roster91.rank",GameText.Arg("stars",new string('★',Mathf.Clamp(hero.starGrade,1,7))),GameText.Arg("level",hero.level));
        rank.color=Color.Lerp(ui.Rarity(hero.starGrade),Color.white,.4f);
        classLabel.text=GameText.LocalizeLiteral(HeroRosterQuery.Class(hero));
        duty.text=team>=0 ? GameText.Get("roster68.duty."+hero.squadDuty) : "";
        teamLabel.text=team<0 ? owner.TeamLabel(team) : GameText.Get("roster91.teamNumber",GameText.Arg("number",team+1));
        classLabel.gameObject.SetActive(preferences.showClass);duty.gameObject.SetActive(preferences.showDuty && team>=0);teamLabel.gameObject.SetActive(preferences.showTeam);
        favoriteMark.gameObject.SetActive(hero.isFavorite);warning.gameObject.SetActive(hero.deploymentRefusalActive);
        metadataHeight=20;
        foreach(var label in new[]{nameLabel,rank,classLabel,duty,teamLabel})
        {
            if(!label.gameObject.activeSelf)continue;
            float height=MeasureLine(label,label.text,Mathf.Max(1,rect.rect.width-32),ui.FontSize,label==nameLabel);
            RosterUiElements.Size(label.transform,height);metadataHeight+=height;
        }
        if(changed || Portrait.texture==null)SetPortrait(HeroCardPortraitService.LoadCurrent(hero));
        LayoutCard();
    }
    void OnRectTransformDimensionsChange(){if(Metadata!=null)LayoutCard();}
    void LayoutCard()
    {
        if(compact)
        {
            portraitSlot.anchorMin=new Vector2(0,0);portraitSlot.anchorMax=new Vector2(0,1);
            portraitSlot.offsetMin=new Vector2(10,10);portraitSlot.offsetMax=new Vector2(rect.rect.height-10,-10);
            Metadata.anchorMin=Vector2.zero;Metadata.anchorMax=Vector2.one;
            Metadata.offsetMin=new Vector2(rect.rect.height+4,8);Metadata.offsetMax=new Vector2(-12,-8);
            Metadata.GetComponent<VerticalLayoutGroup>().enabled=false;
            Place(nameLabel.rectTransform,0,.55f,.60f,1);Place(rank.rectTransform,.63f,.55f,1,1);
            Place(classLabel.rectTransform,0,.05f,.32f,.55f);Place(duty.rectTransform,.34f,.05f,.66f,.55f);Place(teamLabel.rectTransform,.68f,.05f,1,.55f);
            badge.anchorMin=badge.anchorMax=new Vector2(0,1);badge.pivot=new Vector2(0,1);badge.anchoredPosition=new Vector2(12,-12);badge.sizeDelta=Vector2.one*30;
        }
        else
        {
            Metadata.anchorMin=Vector2.zero;Metadata.anchorMax=new Vector2(1,0);Metadata.offsetMin=new Vector2(6,6);Metadata.offsetMax=new Vector2(-6,metadataHeight+6);
            portraitSlot.anchorMin=Vector2.zero;portraitSlot.anchorMax=Vector2.one;
            portraitSlot.offsetMin=new Vector2(10,metadataHeight+8);portraitSlot.offsetMax=new Vector2(-10,-12);
            badge.anchorMin=badge.anchorMax=new Vector2(0,1);badge.pivot=new Vector2(0,1);badge.anchoredPosition=new Vector2(8,-8);badge.sizeDelta=Vector2.one*36;
        }
        favoriteMark.rectTransform.anchorMin=favoriteMark.rectTransform.anchorMax=new Vector2(1,1);
        favoriteMark.rectTransform.pivot=Vector2.one;favoriteMark.rectTransform.anchoredPosition=new Vector2(-10,-10);favoriteMark.rectTransform.sizeDelta=Vector2.one*32;
        warning.rectTransform.anchorMin=warning.rectTransform.anchorMax=new Vector2(1,1);
        warning.rectTransform.pivot=Vector2.one;warning.rectTransform.anchoredPosition=new Vector2(-10,-44);warning.rectTransform.sizeDelta=Vector2.one*30;
        float width=Mathf.Max(1,portraitSlot.rect.width);
        float aspect=Portrait.texture!=null ? (float)Portrait.texture.width/Portrait.texture.height : 1;
        portraitRect.anchorMin=portraitRect.anchorMax=new Vector2(.5f,1);portraitRect.pivot=new Vector2(.5f,1);
        portraitRect.anchoredPosition=Vector2.zero;portraitRect.sizeDelta=new Vector2(width,width/Mathf.Max(.1f,aspect));
    }
    static void Place(RectTransform target,float x,float y,float xx,float yy)
    {target.anchorMin=new Vector2(x,y);target.anchorMax=new Vector2(xx,yy);target.offsetMin=target.offsetMax=Vector2.zero;}
    public static float MeasureLine(Text probe,string value,float width,int font,bool bold=false)
    {
        var settings=probe.GetGenerationSettings(new Vector2(width,10000));settings.fontSize=font;settings.fontStyle=bold ? FontStyle.Bold : FontStyle.Normal;
        float needed=probe.cachedTextGeneratorForLayout.GetPreferredHeight(value,settings)/probe.pixelsPerUnit;
        return Mathf.Max(font*(bold ? 2.5f : 1.35f),needed+2);
    }
    public void SetPortrait(Texture2D texture)
    {Portrait.texture=texture;Portrait.color=texture==null ? new Color(.17f,.23f,.33f) : Color.white;LayoutCard();}
}
