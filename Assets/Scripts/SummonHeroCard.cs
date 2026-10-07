using UnityEngine;
using UnityEngine.UI;
using System;

/// Actual fixed portrait on the front; preview renderer exclusively owns the live back.
public sealed class SummonHeroCard : MonoBehaviour
{
    public HeroInstance Hero { get; private set; }
    public bool ShowingModel { get; private set; }
    RawImage image;
    Texture portrait;
    Text flipLabel;
    PreviewRenderer.PreviewHandle handle;
    Action<HeroInstance> details;
    static SummonHeroCard activeModel;

    public static SummonHeroCard Create(Transform parent, HeroInstance hero, bool best, bool compact = false, Action<HeroInstance> onDetails = null)
    {
        Color rarity = ResultSlot.RarityColor(hero.starGrade);
        RectTransform frame = SummonUiElements.Rect("CeremonyCard",parent,Vector2.zero,Vector2.one);
        var decoration=frame.gameObject.AddComponent<SummonCardFrameGraphic>();decoration.color=rarity;decoration.raycastTarget=false;
        var card = frame.gameObject.AddComponent<SummonHeroCard>(); card.Hero = hero;card.details=onDetails;
        Transform body = SummonUiElements.Rect("CardContents",frame.transform,new Vector2(.04f,.025f),new Vector2(.96f,.975f));
        RectTransform portraitArea=SummonUiElements.Rect("PortraitArea",body,new Vector2(.025f,.35f),new Vector2(.975f,.90f));
        card.image = SummonUiElements.Rect("Portrait",portraitArea,Vector2.zero,Vector2.one).gameObject.AddComponent<RawImage>();
        var aspect=card.image.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        card.image.raycastTarget = true;
        card.image.gameObject.AddComponent<SummonCardPortraitClick>().owner=card;
        card.portrait = HeroCardPortraitService.GetOrCapture(hero,card.image,384,1);
        card.image.texture = card.portrait;
        var badge=SummonUiElements.Rect("ClassEmblem",body,new Vector2(.43f,.91f),new Vector2(.57f,.99f)).gameObject.AddComponent<RosterMedallionGraphic>();
        badge.color=rarity;badge.raycastTarget=false;badge.SetCode(HeroClassBadgeUI.Code(hero));
        SummonUiElements.Label("Identity",body,new Vector2(.03f,.22f),new Vector2(.97f,.35f),
            hero.displayName + "\n" + GameText.LocalizeLiteral(HeroClassRules.DisplayClass(hero))+" · "+SummonHubView.T("level",GameText.Arg("level",hero.level)),compact?17:25);
        SummonUiElements.Label("Stars",body,new Vector2(.05f,.15f),new Vector2(.95f,.22f),hero.Stars,compact?18:25).color=rarity;
        Button flip = SummonUiElements.Button("Flip",body,new Vector2(.02f,.01f),new Vector2(onDetails==null?.98f:.49f,.145f),
            GameText.Get("summon.ceremony.flip"),card.Flip);
        card.flipLabel = flip.GetComponentInChildren<Text>();
        if(onDetails!=null)SummonUiElements.Button("HeroDetails",body,new Vector2(.51f,.01f),new Vector2(.98f,.145f),GameText.Get("summon.ceremony.details"),card.ShowDetails);
        if (best) SummonUiElements.Label("Best",body,new Vector2(.025f,.855f),new Vector2(.975f,.905f),GameText.Get("summon.ceremony.best"),compact?15:19).color=rarity;
        return card;
    }
    public void ShowDetails(){if(ShowingModel){Release();image.texture=portrait;flipLabel.text=GameText.Get("summon.ceremony.flip");}details?.Invoke(Hero);}

    public void Flip()
    {
        if (ShowingModel) { Release(); image.texture = portrait; }
        else if (PreviewRenderer.Instance != null)
        {
            if(activeModel!=null&&activeModel!=this){var previous=activeModel;previous.Release();previous.image.texture=previous.portrait;previous.flipLabel.text=GameText.Get("summon.ceremony.flip");}
            handle = PreviewRenderer.Instance.CreateHeroPreview(Hero,image,384,1,new Color(.02f,.03f,.055f));
            ShowingModel = handle != null;
            if(ShowingModel)activeModel=this;
        }
        flipLabel.text = GameText.Get(ShowingModel ? "summon.ceremony.front" : "summon.ceremony.flip");
    }
    void Release()
    {
        if (handle != null) PreviewRenderer.Instance?.ReleasePreview(handle);
        handle = null; ShowingModel = false;
        if(activeModel==this)activeModel=null;
    }
    void OnDisable() { Release(); if (image != null) image.texture = portrait; }
    void OnDestroy() => Release();
}
