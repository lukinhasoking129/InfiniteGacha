using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Plays an immutable result list. Never generates heroes, saves rewards or reads campaign RNG.
public sealed partial class SummonCeremony : MonoBehaviour
{
    Canvas canvas;
    GameObject root, cardObject;
    RectTransform stage;
    RawImage silhouette;
    Text heading, subtitle, position;
    Button next;
    SummonPortalGraphic portal;
    SummonPresentationAudio audioHooks;
    PreviewRenderer.PreviewHandle preview;
    IReadOnlyList<HeroInstance> heroes;
    Action closed;
    Action repeat;
    CeremonyFrame frame;
    int index;
    float elapsed;
    Vector3 cameraStart;
    bool revealed, summary;
    public bool Busy => root != null;
    public bool ManualClock { get; set; }
    public int CurrentIndex => index;
    public float Duration => CeremonyFrame.Duration(Busy ? heroes[index].starGrade : 1, false, PlayerAccessibility.ReduceMotion || SummonPresentationPreferences.Read(GameSaveService.Current).quick);
    public bool Summary => summary;
    public int ResultCount => Busy && heroes != null ? heroes.Count : 0;

    public void Initialize(Canvas target)
    {
        canvas=target;
        audioHooks=gameObject.AddComponent<SummonPresentationAudio>();
    }
    public void Begin(IReadOnlyList<HeroInstance> results, Action onClosed = null, Action onRepeat = null)
    {
        Close();
        if(results==null||results.Count==0)return;
        heroes=results; closed=onClosed; repeat=onRepeat; index=0; summary=false;
        frame=CeremonyFrame.Create(canvas,"SummonCeremony",Next,SkipAll);
        root=frame.Root; stage=frame.Stage; portal=frame.Portal;
        heading=frame.Heading; subtitle=frame.Subtitle; position=frame.Position; next=frame.Next;
        silhouette=SummonUiElements.Rect("Silhouette",stage,new Vector2(.19f,.02f),new Vector2(.81f,.98f)).gameObject.AddComponent<RawImage>();
        var aspect=silhouette.gameObject.AddComponent<AspectRatioFitter>();aspect.aspectMode=AspectRatioFitter.AspectMode.FitInParent;aspect.aspectRatio=1;
        silhouette.raycastTarget=false;
        if(SummonPresentationPreferences.Read(GameSaveService.Current).skip)SkipAll();else ShowHero();
    }
    void ShowHero()
    {
        ReleasePreview();
        if(cardObject!=null){cardObject.SetActive(false);Destroy(cardObject);cardObject=null;}
        elapsed=0;revealed=false;
        next.GetComponentInChildren<Text>().text=GameText.Get("summon.ceremony.reveal");
        HeroInstance hero=heroes[index];
        portal.gameObject.SetActive(true);silhouette.gameObject.SetActive(true);
        portal.Stars=hero.starGrade;portal.HeroId=hero.instanceId;portal.Reduced=PlayerAccessibility.ReduceMotion;
        portal.ResetReveal();
        portal.color=PlayerAccessibility.AdaptColor(ResultSlot.RarityColor(hero.starGrade));
        heading.text=GameText.Get("summon.ceremony.call");
        subtitle.text=GameText.Get("summon.ceremony.arrival");
        position.text=(index+1)+" / "+heroes.Count;
        if(PreviewRenderer.Instance!=null)
        {
            preview=PreviewRenderer.Instance.CreateHeroPreview(hero,silhouette,512,1,new Color(.012f,.02f,.045f,0));
            if(preview!=null)
            {
                cameraStart=preview.cam.transform.position;preview.cam.allowMSAA=true;
                var rotator=preview.instance.GetComponent<PreviewRotator>();if(rotator!=null)rotator.enabled=false;
            }
        }
        silhouette.color=new Color(.06f,.07f,.10f,1);
    }
    void Update()
    {
        if(!Busy||summary||ManualClock||HeroPreviewPanel.Instance!=null&&HeroPreviewPanel.Instance.Visible)return;
        elapsed+=Time.unscaledDeltaTime;
        Evaluate(elapsed/Duration);
        if(elapsed>=Duration+.65f)Next();
    }
    public void Evaluate(float progress)
    {
        if(!Busy||summary)return;
        progress=Mathf.Clamp01(progress);
        int grade=heroes[index].starGrade;
        float revealAt=CeremonyFrame.RevealPoint(grade,PlayerAccessibility.ReduceMotion);
        float cardAt=Mathf.Max(.76f,revealAt+.17f);
        frame.Animate(progress*Duration,progress,grade);
        if(preview!=null&&!PlayerAccessibility.ReduceMotion)
            preview.cam.transform.position=cameraStart+preview.cam.transform.forward*(-.65f*(1-Mathf.SmoothStep(0,1,progress)));
        if(progress>=revealAt&&!revealed)
        {
            revealed=true;
            HeroInstance hero=heroes[index];
            heading.text=hero.displayName;
            subtitle.text=GameText.LocalizeLiteral(HeroClassRules.DisplayClass(hero))+"  •  "+hero.Stars;
            audioHooks.Reveal(hero);
            next.GetComponentInChildren<Text>().text=GameText.Get("summon.ceremony.next");
        }
        silhouette.color=progress<revealAt?new Color(.025f,.03f,.045f,1):Color.white;
        if(progress>=cardAt&&cardObject==null)
        {
            ReleasePreview();silhouette.gameObject.SetActive(false);
            var card=SummonHeroCard.Create(stage,heroes[index],false,false,ShowDetails);
            cardObject=card.gameObject;
            SummonResultsView.Stretch(card.transform as RectTransform,new Vector2(.24f,0),new Vector2(.76f,1));
        }
        if(cardObject!=null)
            cardObject.transform.localScale=PlayerAccessibility.ReduceMotion?Vector3.one:
                new Vector3(Mathf.Max(.02f,Mathf.Sin(Mathf.Clamp01((progress-cardAt)/(1-cardAt))*Mathf.PI/2)),1,1);
    }
    public void Next()
    {
        if(!Busy)return;
        if(summary){Close();return;}
        if(!revealed){Evaluate(1);elapsed=Duration;return;}
        if(index+1<heroes.Count){index++;ShowHero();}else SkipAll();
    }
    public void SkipAll()
    {
        if(!Busy||summary)return;
        summary=true;ReleasePreview();
        portal.gameObject.SetActive(false);silhouette.gameObject.SetActive(false);
        if(cardObject!=null){cardObject.SetActive(false);Destroy(cardObject);cardObject=null;}
        BuildSummary();
    }
    public void Close()
    {
        HeroPreviewPanel.Instance?.HideSummonDetails();
        ReleasePreview();
        if(root!=null){root.SetActive(false);Destroy(root);root=null;}
        heroes=null;cardObject=null;repeat=null;
        Action callback=closed;closed=null;callback?.Invoke();
    }
    public void ReportRepeatUnavailable(string message) { if (Busy && subtitle != null) subtitle.text = message; }
    void ShowDetails(HeroInstance hero)=>HeroPreviewPanel.Instance?.ShowFromSummon(hero);
    void ReleasePreview()
    { if(preview!=null)PreviewRenderer.Instance?.ReleasePreview(preview);preview=null; }
    void OnDisable()=>Close();
}
