using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class HeroRosterView
{
    struct Token
    { public HeroInstance hero; public string title; public int group; public float x,y,width,height; }
    RectTransform content;
    readonly List<Token> tokens=new List<Token>();
    readonly List<HeroRosterCardView> cards=new List<HeroRosterCardView>();
    readonly List<Text> headers=new List<Text>();
    bool poolCompact;
    int portraitCursor;
    readonly HashSet<string> portraitAttempts=new HashSet<string>();
    void BuildTokens()
    {
        tokens.Clear(); int lastGroup=-999;
        foreach(var hero in query.Results)
        {
            int group=query.Group(hero);
            if(preferences.grouping!=RosterGrouping.None && group!=lastGroup)
            {
                lastGroup=group; string heading=preferences.grouping==RosterGrouping.Team ? TeamLabel(query.Team(hero)) : new string('★',Mathf.Clamp(hero.starGrade,1,7));
                tokens.Add(new Token {title=heading,group=group});
            }
            tokens.Add(new Token {hero=hero,group=group});
        }
    }
    void Reflow()
    {
        float width=Mathf.Max(180,scroll.viewport.rect.width-16),gap=14;
        int columns=HeroRosterLayout.Columns(width,preferences.size,ui.FontSize,preferences.compact);
        float itemWidth=(width-gap*(columns-1))/columns;
        float headerHeight=Mathf.Max(38,ui.FontSize*2);
        float maxMetadata=0;
        if(!preferences.compact)foreach(var hero in query.Results)
        {
            float measured=20+HeroRosterCardView.MeasureLine(count,hero.displayName,itemWidth-32,ui.FontSize,true);
            measured+=HeroRosterCardView.MeasureLine(count,T("rank",GameText.Arg("stars",new string('★',Mathf.Clamp(hero.starGrade,1,7))),GameText.Arg("level",hero.level)),itemWidth-32,ui.FontSize);
            if(preferences.showClass)measured+=HeroRosterCardView.MeasureLine(count,GameText.LocalizeLiteral(HeroRosterQuery.Class(hero)),itemWidth-32,ui.FontSize);
            if(preferences.showDuty && query.Team(hero)>=0)measured+=HeroRosterCardView.MeasureLine(count,GameText.Get("roster68.duty."+hero.squadDuty),itemWidth-32,ui.FontSize);
            if(preferences.showTeam)measured+=HeroRosterCardView.MeasureLine(count,query.Team(hero)<0 ? T("free") : T("teamNumber",GameText.Arg("number",query.Team(hero)+1)),itemWidth-32,ui.FontSize);
            maxMetadata=Mathf.Max(maxMetadata,measured);
        }
        float height=HeroRosterLayout.CardHeight(itemWidth,scroll.viewport.rect.height,preferences.grouping==RosterGrouping.None ? 0 : headerHeight+8,ui.FontSize,preferences,maxMetadata);
        float y=8; int col=0;
        for(int i=0;i<tokens.Count;i++)
        {
            var token=tokens[i];
            if(token.hero==null)
            {
                if(col!=0){y+=height+gap;col=0;}
                token.x=8;token.y=y;token.width=width;token.height=headerHeight;y+=token.height+8;
            }
            else
            {
                token.x=8+col*(itemWidth+gap);token.y=y;token.width=itemWidth;token.height=height;
                if(++col==columns){col=0;y+=height+gap;}
            }
            tokens[i]=token;
        }
        if(col!=0)y+=height+gap;
        content.sizeDelta=new Vector2(0,Mathf.Max(1,y));
        content.anchoredPosition=new Vector2(0,Mathf.Clamp(content.anchoredPosition.y,0,Mathf.Max(0,y-scroll.viewport.rect.height)));
        if(poolCompact!=preferences.compact)
        {
            foreach(var card in cards){card.gameObject.SetActive(false);Destroy(card.gameObject);}cards.Clear(); poolCompact=preferences.compact;
        }
    }
    static void Position(RectTransform rect, Token token)
    {
        rect.anchorMin=rect.anchorMax=new Vector2(0,1);rect.pivot=new Vector2(0,1);
        rect.anchoredPosition=new Vector2(token.x,-token.y);rect.sizeDelta=new Vector2(token.width,token.height);
    }
    void Reconcile()
    {
        if(!initialized)return;
        float top=content.anchoredPosition.y, bottom=top+scroll.viewport.rect.height;
        int cardIndex=0,headerIndex=0;
        foreach(var token in tokens)
        {
            if(token.y+token.height<top-64 || token.y>bottom+64)continue;
            if(token.hero==null)
            {
                if(headerIndex>=headers.Count) headers.Add(ui.Text("RosterSection",content,"",ui.FontSize+2,true));
                var header=headers[headerIndex++];header.gameObject.SetActive(true);header.text=token.title;header.color=new Color(.77f,.84f,.92f);Position(header.rectTransform,token);
            }
            else
            {
                if(cardIndex>=cards.Count)
                { var root=RosterUiElements.Rect("PooledHero",content);var card=root.gameObject.AddComponent<HeroRosterCardView>();card.Initialize(this,ui,preferences.compact);cards.Add(card); }
                var item=cards[cardIndex++];item.gameObject.SetActive(true);Position((RectTransform)item.transform,token);
                item.Bind(token.hero,query.Team(token.hero),selected==token.hero,preferences,ui);
            }
        }
        for(int i=cardIndex;i<cards.Count;i++)cards[i].gameObject.SetActive(false);
        for(int i=headerIndex;i<headers.Count;i++)headers[i].gameObject.SetActive(false);
    }
    void CaptureOneMissingPortrait()
    {
        if(cards.Count==0 || UnityEngine.SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null || PreviewRenderer.Instance==null)return;
        for(int step=0;step<cards.Count;step++)
        {
            var card=cards[portraitCursor++%cards.Count];
            if(!card.gameObject.activeInHierarchy || card.Hero==null || card.Portrait.texture!=null)continue;
            string key=card.Hero.instanceId+":"+card.Hero.starGrade+":"+card.Hero.cardPortraitFileName;
            if(!portraitAttempts.Add(key))continue;
            var texture=HeroCardPortraitService.GetOrCapture(card.Hero,card.Portrait,320,1);card.SetPortrait(texture);
            if(card.Hero==selected && liveModel==null && selectedPortrait!=null && texture!=null){selectedPortrait.texture=texture;selectedPortrait.color=Color.white;}
            break;
        }
    }
    void RefreshTags()
    {
        foreach(Transform child in tokensRoot){child.gameObject.SetActive(false);Destroy(child.gameObject);}
        var f=preferences.filter;
        var tags=new List<string>(); var clears=new List<UnityEngine.Events.UnityAction>();
        // Scope is already explicit in the quick tab, not repeated as a third toolbar row.
        if(!string.IsNullOrEmpty(f.search)){tags.Add(T("searchTag",GameText.Arg("text",f.search)));clears.Add(()=>f.search="");}
        if(f.team>=0){tags.Add(TeamLabel(f.team));clears.Add(()=>f.team=-1);}
        if(f.stars>=0){tags.Add(f.stars+"★");clears.Add(()=>f.stars=-1);}
        if(f.duty>=0){tags.Add(GameText.Get("roster68.duty."+(HeroSquadDuty)f.duty));clears.Add(()=>f.duty=-1);}
        if(f.race>=0){tags.Add(GameText.Get("roster68.race."+(HeroRace)f.race));clears.Add(()=>f.race=-1);}
        if(f.heroClass.Length!=0){tags.Add(GameText.LocalizeLiteral(f.heroClass));clears.Add(()=>f.heroClass="");}
        if(f.family>=0){tags.Add(T("family."+(WeaponFamily)f.family));clears.Add(()=>f.family=-1);}
        if(f.condition>=0){tags.Add(T("condition."+f.condition));clears.Add(()=>f.condition=-1);}
        // Horizontal scroll keeps every tag directly removable without wrapping into the collection.
        for(int i=0;i<tags.Count;i++){int index=i;ui.Button("RemoveFilter"+i,tokensRoot,tags[i]+" ×",()=>{clears[index]();ChangeQuery();},Mathf.Clamp(tags[i].Length*ui.FontSize*.6f+60,150,540));}
        tagsRow.gameObject.SetActive(tags.Count>0);
    }
}
