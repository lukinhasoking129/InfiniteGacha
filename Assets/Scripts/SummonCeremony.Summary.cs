using UnityEngine;
using UnityEngine.UI;

public sealed partial class SummonCeremony
{
    void BuildSummary()
    {
        Transform previous=stage.parent.Find("ResultsRow");
        if(previous!=null){previous.gameObject.SetActive(false);Destroy(previous.gameObject);}
        heading.text=GameText.Get("summon.ceremony.complete");
        bool linked=false;
        int best=0;
        for(int i=0;i<heroes.Count;i++)
        {
            if(heroes[i].starGrade>heroes[best].starGrade)best=i;
            if(!string.IsNullOrEmpty(heroes[i].relationshipCircleId))linked=true;
        }
        subtitle.text=linked?GameText.Get("summon.ceremony.linked"):GameText.Get("summon.ceremony.welcome");
        position.text=heroes.Count.ToString();
        next.GetComponentInChildren<Text>().text=GameText.Get("summon.ceremony.done");
        RectTransform row=SummonUiElements.Rect("ResultsRow",stage.parent,new Vector2(.04f,.23f),new Vector2(.96f,.83f));
        ScrollRect scroll=row.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal=true;scroll.vertical=false;scroll.movementType=ScrollRect.MovementType.Clamped;
        RectTransform viewport=SummonUiElements.Rect("Viewport",row,Vector2.zero,Vector2.one);
        viewport.gameObject.AddComponent<RectMask2D>();
        var hit=viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;
        RectTransform content=SummonUiElements.Rect("Cards",viewport,Vector2.zero,new Vector2(0,1));
        content.pivot=new Vector2(0,.5f);
        var layout=content.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing=22;layout.padding=new RectOffset(12,12,12,12);
        layout.childControlWidth=layout.childControlHeight=true;
        layout.childForceExpandWidth=false;layout.childForceExpandHeight=true;
        var fitter=content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit=ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport=viewport;scroll.content=content;
        for(int i=0;i<heroes.Count;i++)
        {
            var card=SummonHeroCard.Create(content,heroes[i],i==best,true);
            var item=card.gameObject.AddComponent<LayoutElement>();item.minWidth=240;item.preferredWidth=280;
        }
        Canvas.ForceUpdateCanvases();scroll.horizontalNormalizedPosition=0;
        int bestIndex=best;
        SummonUiElements.Button("FocusBest",stage.parent,new Vector2(.30f,.02f),new Vector2(.70f,.10f),
            GameText.Get("summon.ceremony.best"),()=>
            {
                Canvas.ForceUpdateCanvases();
                float maximum=Mathf.Max(1,content.rect.width-viewport.rect.width);
                var selected=content.GetChild(bestIndex) as RectTransform;
                scroll.horizontalNormalizedPosition=Mathf.Clamp01((selected.anchoredPosition.x-viewport.rect.width*.5f)/maximum);
            });
    }
}
