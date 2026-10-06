using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

// Existing functional suites use the selected-hero actions, not invisible compatibility buttons.
public static class HeroRosterTestAccess
{
    public static HeroRosterView Select(string id)
    {
        var view=UnityEngine.Object.FindObjectOfType<HeroRosterView>();
        if(view==null)throw new InvalidOperationException("Heroes collection is not open");
        var hero=GameSaveService.Current.heroes.Find(h=>h.instanceId==id);
        view.RevealHero(id);view.Select(hero);Canvas.ForceUpdateCanvases();return view;
    }
    public static Button Action(string heroId,string action)
    {
        var view=Select(heroId);
        if(action!="OpenFullHeroDetails" && action!="FlipSelectedHero")view.EnsureManagementActions();
        var button=view.GetComponentsInChildren<Button>().Single(b=>b.name==action);
        var scroll=button.GetComponentInParent<ScrollRect>();
        if(scroll!=null && button.transform.IsChildOf(scroll.content))
        {
            var rect=(RectTransform)button.transform;
            float delta=scroll.viewport.rect.center.y-scroll.viewport.InverseTransformPoint(rect.TransformPoint(rect.rect.center)).y;
            scroll.content.anchoredPosition=new Vector2(0,Mathf.Clamp(scroll.content.anchoredPosition.y+delta,0,Mathf.Max(0,scroll.content.rect.height-scroll.viewport.rect.height)));
            Canvas.ForceUpdateCanvases();
        }
        return button;
    }
}
