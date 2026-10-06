using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Called by the existing isolated PlayMode runner, including actual pointer controls.
public static class V0911PlayModeChecks
{
    public static int ValidateLayout(HeroRosterView view)
    {
        int checks=0;Action<bool,string> check=(value,message)=>{checks++;if(!value)throw new InvalidOperationException(message);};
        Canvas.ForceUpdateCanvases();view.RebuildLayoutNow();Canvas.ForceUpdateCanvases();
        var body=view.GetComponentsInChildren<RectTransform>().First(r=>r.name=="CollectionBody");
        var summary=view.GetComponentsInChildren<RectTransform>().FirstOrDefault(r=>r.name=="SelectedHeroPanel");
        if(summary!=null)check(summary.rect.width<=body.rect.width*.30f+2,"Selected panel dominates the collection");
        check(!view.GetComponentsInChildren<RectTransform>().Any(r=>r.name=="ScrollActions"),"Paging occupies a collection row");
        var cards=view.GetComponentsInChildren<HeroRosterCardView>();
        if(cards.Length==0)return checks;
        var viewport=view.CollectionScroll.viewport;
        float y=cards.Min(c=>-((RectTransform)c.transform).anchoredPosition.y);
        float offset=view.CollectionScroll.content.anchoredPosition.y;
        foreach(var card in cards)
        {
            check(card.GetComponent<CanvasRenderer>()!=null,"Pooled hero missing CanvasRenderer");
            var classMark=card.GetComponentInChildren<RosterMedallionGraphic>();
            check(classMark!=null && classMark.GetComponent<CanvasRenderer>()!=null,"Medallion missing CanvasRenderer");
            var rect=(RectTransform)card.transform;
            float top=-rect.anchoredPosition.y;
            if(Mathf.Abs(top-y)>1 || offset>1)continue;
            if(viewport.rect.height>=card.Metadata.rect.height+108+top)
                check(top+rect.rect.height<=viewport.rect.height+1,"First row cut at bottom");
            foreach(var text in card.Metadata.GetComponentsInChildren<Text>())
            {
                var corners=new Vector3[4];text.rectTransform.GetWorldCorners(corners);
                foreach(var corner in corners)check(rect.rect.Contains(rect.InverseTransformPoint(corner)),"Metadata outside card: "+text.name);
                float required=text.cachedTextGeneratorForLayout.GetPreferredHeight(text.text,text.GetGenerationSettings(text.rectTransform.rect.size))/text.pixelsPerUnit;
                check(required<=text.rectTransform.rect.height+2,"Truncated card text: "+text.name+" / "+text.text);
            }
            check(card.GetComponentsInChildren<Text>().All(t=>t.name!="ClassCode"),"Letter square still obscures portrait");
            var emblem=card.GetComponentInChildren<RosterMedallionGraphic>();check(emblem!=null,"Class medallion missing");
            check(emblem.rectTransform.anchorMax.x==0,"Class medallion sits over forehead");
        }
        return checks;
    }
}
