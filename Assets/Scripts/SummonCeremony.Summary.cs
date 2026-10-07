using UnityEngine;
using UnityEngine.UI;

public sealed partial class SummonCeremony
{
    void BuildSummary()
    {
        Transform previous=stage.parent.Find("ResultsRow");
        if(previous!=null){previous.gameObject.SetActive(false);Destroy(previous.gameObject);}
        heading.text=GameText.Get("summon.ceremony.complete");
        bool linked=SummonSelectionProjection.Linked(heroes);
        int best=0;
        for(int i=0;i<heroes.Count;i++)
        {
            if(heroes[i].starGrade>heroes[best].starGrade)best=i;
        }
        subtitle.text=linked?GameText.Get("summon.ceremony.linked"):GameText.Get("summon.ceremony.welcome");
        position.text=heroes.Count.ToString();
        frame.Complete(repeat);
        RectTransform content=frame.SummaryRow(out ScrollRect scroll,heroes.Count==1);
        var order=SummonResultLayout.Order(heroes.Count,i=>heroes[i].starGrade);
        for(int n=0;n<order.Length;n++)
        {
            int i=order[n];
            var card=SummonHeroCard.Create(content,heroes[i],heroes.Count>1&&i==best,true,ShowDetails);
            var item=card.gameObject.AddComponent<LayoutElement>();item.minWidth=240;item.preferredWidth=heroes.Count==1?400:280;
        }
        Canvas.ForceUpdateCanvases();scroll.horizontalNormalizedPosition=0;
        frame.FocusButton(scroll,System.Array.IndexOf(order,best));
    }
}
